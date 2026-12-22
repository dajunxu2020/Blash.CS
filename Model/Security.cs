using System;
using System.Collections.Generic;
using System.Data;
using Stock;
using WPSNET.Common;

namespace Blash
{
    public enum Cache { Day = 0, Intraday = 1, Live = 2 }

    public delegate void ProcessCacheQuotes(string Symbol, bool Intraday);

    public class Security : IDisposable
    {
        private bool         m_Disposed   = false;
        private SecurityInfo m_SecurityInfo = new SecurityInfo();
        private int          m_ID;
        private int          m_IndustryID;
        private DateTime     m_EarnDate;
        private DateTime     m_IntraBeg;
        private DateTime     m_IntraEnd;
        private DateTime     m_DailyBeg;
        private DateTime     m_DailyEnd;
        private int          m_LargeDB;
        private bool         m_HasIntraday;
        private bool         m_EvenVolume;
        private MarketInfo   m_Market;
        private DateTime     m_LiveQuotesFetchTime;
        private Dictionary<Cache, QuoteSeries> m_QuotesCache;
        private TimeFrameValue m_CacheFreq;
        private bool           m_AutoSync = false;

        #region Construction / Destruction

        public void Refresh(DataRow dr = null)
        {
            if (dr == null) dr = MasterDB.GetSecurityProps(m_SecurityInfo.Symbol);
            m_SecurityInfo.Initialize(m_SecurityInfo.Symbol,
                dr.GetString("name"), dr.GetString("industry"), dr.GetString("sector"));
            m_ID          = dr.GetInt("id");
            m_IndustryID  = dr.GetInt("industry_num");
            m_Market      = dr.GetInt("market_id") == 1 ? Markets.GetMarket("PRC") : Markets.GetMarket("USA");
            m_EarnDate    = dr.Value<DateTime>("earndate",  m_Market.Calendar.MinDate);
            m_IntraBeg    = dr.Value<DateTime>("intrabeg",  m_Market.Calendar.MinDate);
            m_IntraEnd    = dr.Value<DateTime>("intraend",  m_Market.Calendar.MinDate);
            m_DailyBeg    = dr.Value<DateTime>("dailybeg",  m_Market.Calendar.MinDate);
            m_DailyEnd    = dr.Value<DateTime>("dailyend",  m_Market.Calendar.MinDate);
            m_LargeDB     = dr.GetInt("largedb");
            m_HasIntraday = !dr.GetBool("dailyonly");
            m_EvenVolume  = dr.GetBool("evenvolume");
        }

        private void _initializeData(string Symbol)
        {
            m_SecurityInfo.Initialize(Symbol);
            Refresh();
        }

        public Security() { }
        public Security(string Symbol) => _initializeData(Symbol);
        public Security(DataRow dr)    => Refresh(dr);

        #endregion

        #region IDisposable

        protected virtual void Dispose(bool disposing)
        {
            if (!m_Disposed) m_Disposed = true;
        }

        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        #endregion

        #region General Properties

        public string Symbol
        {
            get => m_SecurityInfo.Symbol;
            set => _initializeData(value);
        }

        public int        Id           => m_ID;
        public int        IndustryID   => m_IndustryID;
        public string     Name         => m_SecurityInfo.Name;
        public string     IndustryName => m_SecurityInfo.IndustryName;
        public string     SectorName   => m_SecurityInfo.SectorName;
        public DateTime   EarnDate     => m_EarnDate;
        public DateTime   IntraBeg     => m_IntraBeg;
        public DateTime   IntraEnd     => m_IntraEnd;
        public DateTime   DailyBeg     => m_DailyBeg;
        public DateTime   DailyEnd     => m_DailyEnd;
        public int        LargeDb      => m_LargeDB;
        public bool       HasIntraday  => m_HasIntraday;
        public bool       EvenVolume   => m_EvenVolume;
        public MarketInfo Market       => m_Market;

        public SecurityInfo GetSecurityInfo() => m_SecurityInfo;

        #endregion

        #region Cache Support

        private Dictionary<Cache, QuoteSeries> _cache =>
            m_QuotesCache ??= new Dictionary<Cache, QuoteSeries>();

        public void CacheLiveQuotes(QuoteSeries liveQuotes)
        {
            if (liveQuotes == null || liveQuotes.Count == 0) return;

            QuoteSeries quotes;
            if (_cache.TryGetValue(Cache.Live, out var cachedQuotes) && cachedQuotes.Count > 0)
            {
                DateTime liveTime = liveQuotes[0].T;
                if (liveTime <= cachedQuotes[0].T)
                {
                    quotes = liveQuotes;
                }
                else
                {
                    quotes = new QuoteSeries();
                    for (int i = 0; i < cachedQuotes.Count; i++)
                    {
                        var q = cachedQuotes[i];
                        if (q.T < liveTime) quotes.AddQuote((SingleQuote)q.Clone());
                        else break;
                    }
                    quotes.AppendQuotes(liveQuotes);
                }
                _cache.Remove(Cache.Live);
            }
            else
            {
                quotes = liveQuotes;
            }
            _cache[Cache.Live] = quotes;
        }

        private void _cacheHistoryQuotes(Cache cacheMode, QuoteSeries quotes)
        {
            if (_cache.TryGetValue(cacheMode, out var cachedQuotes) && cachedQuotes != null)
            {
                if (cachedQuotes[0].T.Date < quotes[0].T.Date) return;
                _cache.Remove(cacheMode);
            }
            _cache[cacheMode] = quotes;
        }

        private void _processSnapshotQuotes(SessionRequest request)
        {
            var col            = (Dictionary<string, object>)request.Result;
            var quotes         = (QuoteSeries)col["Quotes"];
            var freq           = (TimeFrameValue)request.GetData("TimeFrame");
            var sessionData    = (object[])request.GetData("SessionData");
            var cacheProcessor = (ProcessCacheQuotes)sessionData[0];
            var cacheMode      = (Cache)sessionData[1];

            if (quotes != null && quotes.Count > 0)
            {
                if (cacheMode == Cache.Live) CacheLiveQuotes(quotes);
                else _cacheHistoryQuotes(cacheMode, quotes);
            }

            cacheProcessor.Invoke(m_SecurityInfo.Symbol, MBlash.IsIntradayTimeFrame(freq));
        }

        public static Cache TimeframeToCacheMode(TimeFrameValue freq)
        {
            if ((TimeFrame)freq == TimeFrame.Tick)  return Cache.Live;
            if (MBlash.IsIntradayTimeFrame(freq))   return Cache.Intraday;
            return Cache.Day;
        }

        public void SetCacheQuotes(TimeFrameValue freq, DateTime begDate, ProcessCacheQuotes cacheProcessor)
        {
            DateTime endDate = m_Market.Calendar.MaxHistoryDate();
            Cache cacheMode  = TimeframeToCacheMode(freq);

            m_QuotesCache?.Remove(cacheMode);

            QuoteSeries quotes = null;
            if (cacheMode == Cache.Intraday)
            {
                m_CacheFreq = freq;
            }
            else if (cacheMode == Cache.Day)
            {
                freq = TimeFrame.Day;
            }
            else
            {
                freq = TimeFrame.Min1;
                if (HasCacheQuotes(Cache.Live))
                {
                    quotes  = _cache[Cache.Live];
                    var t   = quotes.Last.T;
                    begDate = new DateTime(t.Year, t.Month, t.Day, t.Hour, t.Minute, 0);
                }
                else
                {
                    begDate = m_Market.Calendar.MarketTime().Date;
                }
                endDate = m_Market.Calendar.MarketTime().Date + m_Market.Calendar.AfterMarketClose;
            }

            bool liveMode = cacheMode == Cache.Live;

            if (MBlash.g_ClientSession.Active)
            {
                ProcessResult resultHandler = _processSnapshotQuotes;
                MBlash.g_ClientSession.GetRemoteQuotes(resultHandler, Symbol, freq, begDate, endDate, liveMode, false,
                    new object[] { cacheProcessor, cacheMode });
            }
            else
            {
                quotes = DataSites.LoadQuotes(Symbol, freq, begDate, endDate, liveMode, false);
                if (quotes != null && quotes.Count > 0)
                {
                    _cacheHistoryQuotes(cacheMode, quotes);
                    cacheProcessor.Invoke(m_SecurityInfo.Symbol, MBlash.IsIntradayTimeFrame(freq));
                }
            }
        }

        public void ClearCacheQuotes()
        {
            if (m_QuotesCache == null) return;
            if (m_QuotesCache.Remove(Cache.Live))     m_LiveQuotesFetchTime = default;
            if (m_QuotesCache.Remove(Cache.Intraday)) m_CacheFreq = TimeFrame.Nil;
            m_QuotesCache.Remove(Cache.Day);
        }

        public bool ResetCacheRequired(TimeFrameValue freq, DateTime begDate)
        {
            if (m_QuotesCache == null) return true;
            Cache cacheMode = TimeframeToCacheMode(freq);
            if (cacheMode == Cache.Intraday && !_isFreqIncluded(freq)) return true;
            if (!m_QuotesCache.TryGetValue(cacheMode, out var quotes)) return true;
            if (quotes == null || quotes.Count == 0) return true;

            begDate = m_Market.Calendar.GetMinDayAfter(begDate);
            if      (cacheMode == Cache.Day      && begDate < m_DailyBeg) begDate = m_DailyBeg;
            else if (cacheMode == Cache.Intraday && begDate < m_IntraBeg) begDate = m_IntraBeg;

            return quotes[0].T.Date > begDate;
        }

        public bool HasCacheQuotes(Cache cacheMode) =>
            m_QuotesCache != null && m_QuotesCache.ContainsKey(cacheMode);

        public bool IsLiveQuotesUpdated() =>
            m_QuotesCache != null &&
            m_QuotesCache.ContainsKey(Cache.Live) &&
            (DateTime.Now - m_LiveQuotesFetchTime).TotalSeconds > 15;

        private bool _isFreqIncluded(TimeFrameValue freq)
        {
            if ((TimeFrame)m_CacheFreq == TimeFrame.Nil) return false;
            if (MBlash.IsIntradayTimeFrame(freq)) return (int)freq <= (int)m_CacheFreq;
            return false;
        }

        public QuoteSeries GetCacheQuotes(TimeFrameValue freq, DateTime begDate, DateTime endDate)
        {
            if (begDate > endDate) throw new Exception("Invalid date range");
            if (m_QuotesCache == null) return null;

            Cache cacheMode = TimeframeToCacheMode(freq);
            if (!m_QuotesCache.TryGetValue(cacheMode, out var quotes)) return null;
            if (cacheMode == Cache.Intraday && !_isFreqIncluded(freq)) return null;
            if (begDate != default && begDate < quotes[0].T.Date) return null;
            return quotes.ExtractQuotes(begDate, endDate);
        }

        public TimeFrameValue CacheTimeFrame(Cache cacheMode) => cacheMode switch
        {
            Cache.Day      => TimeFrame.Day,
            Cache.Intraday => m_CacheFreq,
            _              => TimeFrame.Min1
        };

        #endregion

        #region AutoSync

        public void SetSyncDate(DateTime lastDay, DateTime lastIntra)
        {
            try   { m_AutoSync = lastDay < m_DailyEnd && lastIntra < m_IntraEnd; }
            catch { m_AutoSync = true; }
        }

        public bool AutoSync => m_AutoSync;

        #endregion
    }
}

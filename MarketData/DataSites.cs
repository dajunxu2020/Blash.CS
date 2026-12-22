using System;
using System.Collections.Generic;
using System.Data;
using Stock;
using WPSNET.Common;

namespace Blash
{
    public enum QuoteType
    {
        Daily = 0,
        Intra = 1
    }

    public enum DataSite
    {
        None = 0,

        // system defined quotes source/storage
        JetDB        = 0x1,
        BlashServer  = 0x2,
        File         = 0x4,
        Memory       = 0x8,

        // intra/daily quotes
        QuoteTracker      = 0x10,
        IntractiveBroker  = 0x20,
        ProphetFinance    = 0x40,

        // site provides most important info
        Yahoo       = 0x100,
        MarketWatch = 0x200,
        MSMoney     = 0x400,
        TheStreet   = 0x800,
        Barrons     = 0x1000,

        // other quotes sites start from 10000
        Google   = 10001,
        BigChart = 10002,
        XinDa    = 10005,
        Sina     = 10006,
        BoeingVip = 10010,
        All      = 0xFFFFFFF
    }

    public class DataSites
    {
        private static DpBigChart          m_DpBC;
        private static DpInteractiveBroker m_DpIB;
        private static DpYahoo             m_DpYH;
        private static DpGoogle            m_DpGG;
        private static DataFile            m_DataFile;

        public static void SetupDataProviders(ComboBox cboDPs, bool IntraMode)
        {
            MTools.SetComboBox(cboDPs);
            cboDPs.Items.Clear();
            if (MBlash.g_ClientSession.Active)
                MTools.AddListItem(cboDPs, "BlashServer", (int)DataSite.BlashServer);

            if (IntraMode)
            {
                MTools.AddListItem(cboDPs, "IB",     (int)DataSite.IntractiveBroker);
                MTools.AddListItem(cboDPs, "File",   (int)DataSite.File);
                MTools.AddListItem(cboDPs, "JetDB",  (int)DataSite.JetDB);
                MTools.AddListItem(cboDPs, "Yahoo",  (int)DataSite.Yahoo);
            }
            else
            {
                MTools.AddListItem(cboDPs, "File",   (int)DataSite.File);
                MTools.AddListItem(cboDPs, "Google", (int)DataSite.Google);
                MTools.AddListItem(cboDPs, "JetDB",  (int)DataSite.JetDB);
                MTools.AddListItem(cboDPs, "Yahoo",  (int)DataSite.Yahoo);
                MTools.AddListItem(cboDPs, "Sina",   (int)DataSite.Sina);
            }
        }

        public static void SetupDataStores(ComboBox cboDSs)
        {
            cboDSs.Items.Clear();
            MTools.SetComboBox(cboDSs);
            if (MBlash.g_ClientSession.Active)
                MTools.AddListItem(cboDSs, "BlashServer", (int)DataSite.BlashServer);
            MTools.AddListItem(cboDSs, "JetDB",      (int)DataSite.JetDB);
            MTools.AddListItem(cboDSs, "ASCII File", (int)DataSite.File);
        }

        public static void Init()
        {
            m_DataFile = new DataFile();
            m_DpBC     = new DpBigChart();
            m_DpIB     = new DpInteractiveBroker();
            m_DpYH     = new DpYahoo();
            m_DpGG     = new DpGoogle();
        }

        public static DataProvider CreateDataProvider(DataSite Source) =>
            Source switch
            {
                DataSite.File             => new DataFile(),
                DataSite.JetDB            => new DataJetDB(),
                DataSite.BigChart         => new DpBigChart(),
                DataSite.IntractiveBroker => new DpInteractiveBroker(),
                DataSite.Yahoo            => new DpYahoo(),
                DataSite.ProphetFinance   => new DpYahoo(),
                DataSite.Google           => new DpBigChart(),
                DataSite.Sina             => new DpYahoo(),
                _                         => null
            };

        public static DataProvider GetDataProvider(DataSite Source) =>
            Source switch
            {
                DataSite.File             => m_DataFile,
                DataSite.JetDB            => MBlash.g_DataJetDb,
                DataSite.BigChart         => m_DpBC,
                DataSite.IntractiveBroker => m_DpIB,
                DataSite.Yahoo            => m_DpYH,
                DataSite.ProphetFinance   => m_DpYH,
                DataSite.Google           => m_DpGG,
                _                         => null
            };

        public static IDataStorage GetDataStorage(DataSite Destination) =>
            Destination switch
            {
                DataSite.File  => m_DataFile,
                DataSite.JetDB => MBlash.g_DataJetDb,
                _              => throw new Exception($"DataSites: '{Destination}' does not support data storage")
            };

        private class QuotesComparer : IComparer<QuoteSeries>
        {
            public int Compare(QuoteSeries quotes1, QuoteSeries quotes2)
            {
                try
                {
                    if (quotes1 is null || quotes1.Count == 0) return -1;
                    if (quotes2 is null || quotes2.Count == 0) return 1;

                    int retval = (int)Math.Round((quotes2[0].T - quotes1[0].T).TotalMinutes);
                    if (retval != 0) return retval;

                    retval = (int)Math.Round((quotes1.Last.T - quotes2.Last.T).TotalMinutes);
                    if (retval != 0) return retval;

                    return quotes1.Count - quotes2.Count;
                }
                catch { return 0; }
            }
        }

        public static QuoteSeries DownloadQuotes(string Symbol, bool Intraday, DateTime BegDate, DateTime EndDate)
        {
            var sec = SecurityCache.Security(Symbol);
            var cal = sec.Market.Calendar;
            DataProvider[] DPs = sec.Market.MarketDataSites.get_DownloadQuoteSites(Intraday);

            BegDate = cal.GetMinDayAfter(BegDate);
            EndDate = cal.GetMaxDayBefore(EndDate);
            if (BegDate > EndDate) return default;

            int numDays      = MBlash.Calendar.GetDateSpan(BegDate, EndDate);
            int desiredCount = Intraday ? numDays * 370 : numDays;

            var quotes = new QuoteSeries[DPs.Length];
            int size   = 0;
            for (int i = 0; i < DPs.Length; i++)
            {
                DPs[i].UseRawData = true;
                var qs = DPs[i].GetHistoryQuotes(Symbol, Intraday, BegDate, EndDate);
                if (qs is null) continue;

                if (qs.Count >= desiredCount) return qs;

                Console.WriteLine($"Only {qs.Count} quotes for {Symbol} by {DPs[i].SiteName}");
                quotes[size++] = qs;
            }

            if (size == 0) return default;

            Array.Resize(ref quotes, size);
            Array.Sort(quotes, new QuotesComparer());

            return quotes[size - 1]?.Count > 0 ? quotes[size - 1] : default;
        }

        // remarks: be careful — this method modifies BegDate parameter
        public static Dictionary<string, object> GetLocalQuotes(string Symbol, TimeFrameValue Freq, ref DateTime BegDate, DateTime EndDate, bool UseRawData)
        {
            MBlash.g_DataJetDb.UseRawData = UseRawData;
            var sec      = SecurityCache.Security(Symbol);
            bool intraDay = MBlash.IsIntradayTimeFrame(Freq);

            QuoteSeries quotes = UseRawData ? default : sec.GetCacheQuotes(Freq, BegDate, EndDate);
            if (quotes is null)
                quotes = MBlash.g_DataJetDb.GetHistoryQuotes(Symbol, intraDay, BegDate, EndDate);

            var col = new Dictionary<string, object> { ["Name"] = Symbol };
            if (quotes is null) return col;

            BegDate = sec.Market.Calendar.GetMinDayAfter(quotes.Statistics.MaxTime.Date.AddDays(1));

            if (intraDay && (TimeFrame)Freq != TimeFrame.Min1)
                quotes = quotes.Transform(Freq);
            else if (!intraDay && (TimeFrame)Freq != TimeFrame.Day)
                col["Transform"] = Freq;

            col["Quotes"] = quotes;
            return col;
        }

        public static QuoteSeries LoadQuotes(string Symbol, TimeFrameValue Freq, DateTime BegTime, DateTime EndTime, bool LiveMode, bool UseRawData)
        {
            bool Intraday = MBlash.IsIntradayTimeFrame(Freq);
            var sec       = SecurityCache.Security(Symbol);
            var cal       = sec.Market.Calendar;

            DateTime BegDate = cal.GetMinDayAfter(BegTime.Date);
            DateTime EndDate = cal.GetMaxDayBefore(EndTime.Date);

            var RetQuotes = new QuoteSeries();

            if (BegDate <= cal.MaxHistoryDate())
            {
                if (!UseRawData)
                    RetQuotes = sec.GetCacheQuotes(Freq, BegDate, EndDate);

                if (RetQuotes is null || RetQuotes.Count == 0)
                {
                    DateTime MidDate = EndDate;
                    DataProvider[] DPs = sec.Market.MarketDataSites.get_HistoryQuoteSites(Intraday);
                    for (int i = 0; i < DPs.Length; i++)
                    {
                        DPs[i].UseRawData = UseRawData;
                        if (RetQuotes is null || RetQuotes.Count == 0)
                        {
                            RetQuotes = DPs[i].GetHistoryQuotes(Symbol, Intraday, BegDate, EndDate);
                        }
                        else
                        {
                            var Quotes = DPs[i].GetHistoryQuotes(Symbol, Intraday, MidDate, EndDate);
                            if (Quotes is not null)
                            {
                                RetQuotes.AddQuotes(Quotes);
                                RetQuotes.Sort();
                            }
                        }
                        if (RetQuotes is not null && RetQuotes.Count > 0)
                        {
                            MidDate = cal.GetMinDayAfter(RetQuotes.Last.T.AddDays(1).Date);
                            if (MidDate > EndDate) break;
                        }
                    }
                }
            }

            DateTime LiveBegTime = LiveMode ? cal.GetOpenTime(false) : default;
            if (LiveBegTime != default)
            {
                if (BegTime > LiveBegTime) LiveBegTime = BegTime;

                QuoteSeries Quotes = default;
                DataProvider[] DPs = sec.Market.MarketDataSites.get_LiveQuoteSites(Intraday);
                for (int i = 0; i < DPs.Length; i++)
                {
                    if (Intraday)
                    {
                        Quotes = DPs[i].GetLiveQuotes(Symbol, LiveBegTime, TimeFrame.Min1, false);
                    }
                    else
                    {
                        var Quote = DPs[i].GetLastQuote(Symbol, false);
                        if (Quote is not null)
                        {
                            Quote.SetT(Quote.T.Date);
                            Quotes = QuoteSeries.Create(Quote);
                        }
                    }
                    if (Quotes is not null && Quotes.Count > 0)
                    {
                        RetQuotes.AppendQuotes(Quotes);
                        break;
                    }
                }
            }

            if (RetQuotes is null || RetQuotes.Count == 0) return default;

            if ((TimeFrame)Freq != TimeFrame.Day && (TimeFrame)Freq != TimeFrame.Min1)
                RetQuotes = RetQuotes.Transform(Freq);

            if (sec.EvenVolume) RetQuotes.SetEvenVolume();
            return RetQuotes;
        }

        public static int SaveQuotes(string Symbol, bool Intraday, QuoteSeries Quotes)
        {
            if (Quotes is null || Quotes.Count == 0) return 0;

            var sec = SecurityCache.Security(Symbol);

            if ((sec.LargeDb == 0 || (sec.LargeDb == 1 && Intraday)) && Quotes.Statistics.MaxQuote > (float)MBlash.SMALLDB_MAX)
            {
                Quotes.SmoothData(default, default, Intraday);
                if (Quotes.Statistics.MaxQuote > (float)MBlash.SMALLDB_MAX)
                {
                    string daytype = Intraday ? "intraday" : "daily";
                    MBlash.g_Log.WriteMsg($"{Symbol}: The max {daytype} quote {Quotes.Statistics.MaxQuote} exceeds small database limit ({MTools.FmtDate(Quotes[0].T)})");
                    return 0;
                }
            }

            int retVal    = MBlash.g_DataJetDb.InsertQuotes(Symbol, Intraday, Quotes);
            DateTime MinDate = Quotes.Statistics.MinTime.Date;
            DateTime MaxDate = Quotes.Statistics.MaxTime.Date;

            if (retVal != Quotes.Count)
                MBlash.g_Log.WriteMsg($"{Symbol}: downloaded {Quotes.Count} {(Intraday ? "intraday" : "daily")} quotes from {MinDate.WBMDate()} to {MaxDate.WBMDate()}, saved only {retVal}");

            if (retVal > 0)
            {
                DataRow dr = MasterDB.GetSecurityData(Symbol);
                if (Intraday)
                {
                    if (MinDate < dr.Value<DateTime>("intrabeg", default)) { dr["intrabeg"] = MinDate; MasterDB.UpdateFields(dr, "intrabeg"); }
                    if (MaxDate > dr.Value<DateTime>("intraend", default)) { dr["intraend"] = MaxDate; MasterDB.UpdateFields(dr, "intraend"); }
                }
                else
                {
                    if (MinDate < dr.Value<DateTime>("dailybeg", default)) { dr["dailybeg"] = MinDate; MasterDB.UpdateFields(dr, "dailybeg"); }
                    if (MaxDate > dr.Value<DateTime>("dailyend", default)) { dr["dailyend"] = MaxDate; MasterDB.UpdateFields(dr, "dailyend"); }
                }
            }
            return retVal;
        }
    }
}

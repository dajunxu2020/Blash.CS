using System.Globalization;
using System.Runtime.Serialization;

namespace Stock
{

    [Serializable]
    public class QuoteSeries : ISerializable, IDisposable, IEnumerable<SingleQuote>
    {
        private bool               m_AllowNegative = false;
        private List<SingleQuote>  m_Quotes;
        private QuoteStatistics    m_Stats = new QuoteStatistics();

        private int      m_IntradayVolume;
        private DateTime m_TickDate;

        private static readonly DateTime MIN_TIME = new DateTime(1960, 1, 1);

        public QuoteSeries()
        {
            m_Quotes = new List<SingleQuote>();
            m_Stats  = new QuoteStatistics();
        }

        public QuoteSeries(SerializationInfo info, StreamingContext context)
        {
            m_Stats  = new QuoteStatistics();
            m_Stats.MinQuote  = info.GetSingle("MinQuote");
            m_Stats.MaxQuote  = info.GetSingle("MaxQuote");
            m_Stats.MinVolume = (long)Math.Round(info.GetSingle("MinVolume"));
            m_Stats.MaxVolume = (long)Math.Round(info.GetSingle("MaxVolume"));
            m_Stats.MinTime   = info.GetDateTime("MinTime");
            m_Stats.MaxTime   = info.GetDateTime("MaxTime");
            m_Stats.EndTime   = info.GetDateTime("EndTime");

            string quotesType = info.GetString("Data");
            m_Quotes = (List<SingleQuote>)info.GetValue("Data", Type.GetType(quotesType));
        }

        public void GetObjectData(SerializationInfo info, StreamingContext context)
        {
            info.AddValue("MinQuote",  m_Stats.MinQuote);
            info.AddValue("MaxQuote",  m_Stats.MaxQuote);
            info.AddValue("MinVolume", m_Stats.MinVolume);
            info.AddValue("MaxVolume", m_Stats.MaxVolume);
            info.AddValue("MinTime",   m_Stats.MinTime);
            info.AddValue("MaxTime",   m_Stats.MaxTime);
            info.AddValue("EndTime",   m_Stats.EndTime);
            info.AddValue("Data",      m_Quotes);
        }

        public static QuoteSeries Create(SingleQuote Quote)
        {
            if (Quote is null) return null;
            var quotes = new QuoteSeries();
            quotes.AddQuote(Quote);
            return quotes;
        }

        public static QuoteSeries Create(TimeSales tss, TimeFrameValue Freq = default)
        {
            if (tss.Length == 0) return null;
            tss.Sort();
            var quotes = new QuoteSeries();
            for (int i = 0; i < tss.Length; i++)
            {
                var ts = tss[i];
                quotes.AddQuote(ts.time, ts.price, ts.price, ts.price, ts.price, ts.price, ts.volume, Freq);
            }
            quotes.Sort();
            return quotes;
        }

        IEnumerator<SingleQuote> IEnumerable<SingleQuote>.GetEnumerator() => m_Quotes.GetEnumerator();
        System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator() => m_Quotes.GetEnumerator();

        public bool AllowNegative { get => m_AllowNegative; set => m_AllowNegative = value; }

        public int Count => m_Quotes?.Count ?? 0;

        public SingleQuote Last => m_Quotes[m_Quotes.Count - 1];

        public QuoteStatistics Statistics => m_Stats;

        public SingleQuote this[int Index]
        {
            get
            {
                if (m_Quotes.Count == 0 || Index > m_Quotes.Count - 1)
                    throw new IndexOutOfRangeException();
                return m_Quotes[Index];
            }
        }

        internal long IntradayVolume => m_IntradayVolume;

        public void AddTick(SingleQuote Quote, TimeFrameValue Freq)
        {
            if (m_Quotes.Count == 0 || Quote.V <= 0L) return;

            if (m_IntradayVolume == 0 || m_TickDate != Quote.T.Date)
            {
                m_TickDate       = Quote.T.Date;
                m_IntradayVolume = (int)Quote.V;
            }

            int delta = (int)(Quote.V - m_IntradayVolume);
            if (delta == 0) return;
            if (delta < 0)
            {
                m_IntradayVolume += delta;
                return;
            }

            if (m_IntradayVolume > 0)
            {
                Quote.SetL(Quote.C);
                Quote.SetH(Quote.C);
                Quote.SetO(Quote.C);
            }

            m_IntradayVolume += delta;
            Quote.SetV(delta);
            AddQuote(Quote.T, Quote.O, Quote.H, Quote.L, Quote.C, Quote.W, Quote.V, Freq);
        }

        public void AddQuote(SingleQuote Quote)
        {
            m_Quotes.Add(Quote);
            m_Stats.UpdateStats(Quote.T, Quote.L, Quote.H, Quote.V, Quote.A);
        }

        public void AddQuote(DateTime T, float O, float H, float L, float C, float W, long V,
                             TimeFrameValue MergeUnit = default, TAData A = null, object X = null)
        {
            if (V < 0L || H <= 0f || L <= 0f || C <= 0f || T < MIN_TIME)
            {
                if (!m_AllowNegative) return;
            }

            if (W <= 0f) W = C;

            if ((TimeFrame)MergeUnit != TimeFrame.Tick)
            {
                if (m_Quotes.Count > 0 && _isSameTimeFrame(MergeUnit, Last.T, T))
                {
                    if (L < Last.L) Last.SetL(L);
                    if (H > Last.H) Last.SetH(H);
                    int vol = (int)(Last.V + V);
                    Last.SetW((Last.W * Last.V + W * V) / vol);
                    Last.SetC(C);
                    Last.SetV(vol);
                    m_Stats.UpdateStats(Last.T, Last.L, Last.H, Last.V, Last.A);
                    return;
                }
                else
                {
                    T = _roundOffTime(T, ref MergeUnit);
                }
            }

            var newQuote = new SingleQuote(O, L, H, C, W, V, T, m_Quotes.Count, A, X);
            m_Quotes.Add(newQuote);
            m_Stats.UpdateStats(T, L, H, V, A);
        }

        public void AddQuotes(QuoteSeries NewQuotes)
        {
            if (NewQuotes is null) return;
            foreach (SingleQuote q in NewQuotes)
                AddQuote(q);
        }

        public void AppendQuotes(QuoteSeries NewQuotes)
        {
            if (NewQuotes is null) return;
            for (int i = 0; i < NewQuotes.Count; i++)
            {
                var quote = NewQuotes[i];
                if (quote.T > m_Stats.MaxTime)
                    AddQuote(quote);
                else if (quote.T == m_Stats.MaxTime && quote.V > m_Quotes[m_Quotes.Count - 1].V)
                    UpdateQuote(m_Quotes.Count - 1, quote);
            }
        }


        public void RemoveQuotes(int BegIndex, int EndIndex)
        {
            if (m_Quotes.Count < 1 || BegIndex > m_Quotes.Count - 1 ||
                BegIndex < 0 || EndIndex < 0 || BegIndex > EndIndex) return;
            m_Quotes.RemoveRange(BegIndex, EndIndex - BegIndex);
            m_Stats = new QuoteStatistics();
            _updateStats();
        }

        public void Sort()
        {
            m_Quotes.Sort();
            _updateStats();
        }

        public SingleQuote SubQuote(int BegIndex, int EndIndex)
        {
            if (BegIndex > EndIndex || m_Quotes.Count <= 0 || BegIndex < 0 || EndIndex < 0)
                return null;

            var Quote = new SingleQuote(m_Quotes[BegIndex].O, float.MaxValue, 0f,
                                        m_Quotes[EndIndex].C, 0L, m_Quotes[EndIndex].T);
            float Vw = 0f;
            for (int i = BegIndex; i <= EndIndex; i++)
            {
                Vw += m_Quotes[i].V * m_Quotes[i].W;
                if (m_Quotes[i].L < Quote.L) Quote.SetL(m_Quotes[i].L);
                if (m_Quotes[i].H > Quote.H) Quote.SetH(m_Quotes[i].H);
                Quote.SetV(Quote.V + m_Quotes[i].V);
            }
            if (Quote.V > 0L) Quote.SetW(Vw / Quote.V);
            return Quote;
        }

        public SingleQuote SubQuote(DateTime BegTime, DateTime EndTime)
        {
            if (BegTime > EndTime || m_Quotes.Count <= 0) return null;

            var Quote = new SingleQuote();
            Quote.SetH(0f);
            Quote.SetL(float.MaxValue);
            float Vw = 0f;

            for (int i = 0; i < m_Quotes.Count; i++)
            {
                if (m_Quotes[i].T > EndTime) break;
                if (m_Quotes[i].T >= BegTime)
                {
                    if (Vw == 0f) Quote.SetO(m_Quotes[i].O);
                    Quote.SetT(m_Quotes[i].T);
                    Quote.SetC(m_Quotes[i].C);
                    Vw += m_Quotes[i].V * m_Quotes[i].W;
                    if (m_Quotes[i].L < Quote.L) Quote.SetL(m_Quotes[i].L);
                    if (m_Quotes[i].H > Quote.H) Quote.SetH(m_Quotes[i].H);
                    Quote.SetV(Quote.V + m_Quotes[i].V);
                }
            }
            if (Quote.V > 0L) Quote.SetW(Vw / Quote.V);
            return Quote;
        }

        private static int _Week(DateTime d)
        {
            var dfi = DateTimeFormatInfo.CurrentInfo;
            return dfi.Calendar.GetWeekOfYear(d, CalendarWeekRule.FirstDay, DayOfWeek.Sunday);
        }

        private bool _isSameTimeFrame(TimeFrameValue ChartUnit, DateTime RefT, DateTime T)
        {
            int unit;
            DateTime TL, TU;
            switch ((TimeFrame)ChartUnit)
            {
                case TimeFrame.Min1:
                    TL = RefT.Date + new TimeSpan(RefT.Hour, RefT.Minute, 0);
                    TU = TL.AddMinutes(1);
                    return T >= TL && T < TU;

                case TimeFrame.Min2:
                    unit = RefT.Minute / 2;
                    TL = RefT.Date + new TimeSpan(RefT.Hour, unit * 2, 0);
                    TU = TL.AddMinutes(2);
                    return T >= TL && T < TU;

                case TimeFrame.Min5:
                    unit = RefT.Minute / 5;
                    TL = RefT.Date + new TimeSpan(RefT.Hour, unit * 5, 0);
                    TU = TL.AddMinutes(5);
                    return T >= TL && T < TU;

                case TimeFrame.Min10:
                    unit = RefT.Minute / 10;
                    TL = RefT.Date + new TimeSpan(RefT.Hour, unit * 10, 0);
                    TU = TL.AddMinutes(10);
                    return T >= TL && T < TU;

                case TimeFrame.Min15:
                    unit = RefT.Minute / 15;
                    TL = RefT.Date + new TimeSpan(RefT.Hour, unit * 15, 0);
                    TU = TL.AddMinutes(15);
                    return T >= TL && T < TU;

                case TimeFrame.Min20:
                    unit = RefT.Minute / 20;
                    TL = RefT.Date + new TimeSpan(RefT.Hour, unit * 20, 0);
                    TU = TL.AddMinutes(20);
                    return T >= TL && T < TU;

                case TimeFrame.Min30:
                    unit = RefT.Minute / 30;
                    TL = RefT.Date + new TimeSpan(RefT.Hour, unit * 30, 0);
                    TU = TL.AddMinutes(30);
                    return T >= TL && T < TU;

                case TimeFrame.Hour:
                    return RefT.Date + new TimeSpan(RefT.Hour, 0, 0) ==
                           T.Date    + new TimeSpan(T.Hour,    0, 0);

                case TimeFrame.Hour2:
                {
                    var tod = RefT - RefT.Date;
                    if (RefT.Hour < 11)
                    { TL = RefT.Date + new TimeSpan(9, 30, 0);  TU = RefT.Date + new TimeSpan(11, 0, 0); }
                    else if (RefT.Hour >= 11 && tod < new TimeSpan(12, 30, 0))
                    { TL = RefT.Date + new TimeSpan(11, 0, 0);  TU = RefT.Date + new TimeSpan(12, 30, 0); }
                    else if (tod >= new TimeSpan(12, 30, 0) && RefT.Hour < 14)
                    { TL = RefT.Date + new TimeSpan(12, 30, 0); TU = RefT.Date + new TimeSpan(14, 0, 0); }
                    else
                    { TL = RefT.Date + new TimeSpan(14, 0, 0);  TU = RefT.Date + new TimeSpan(16, 0, 0); }
                    return T >= TL && T < TU;
                }

                case TimeFrame.Hour4:
                    if (RefT.Hour < 12 || (RefT.Hour == 12 && RefT.Minute < 30))
                    { TL = RefT.Date + new TimeSpan(9, 30, 0);  TU = RefT.Date + new TimeSpan(12, 30, 0); }
                    else
                    { TL = RefT.Date + new TimeSpan(12, 30, 0); TU = RefT.Date + new TimeSpan(16, 0, 0); }
                    return T >= TL && T < TU;

                case TimeFrame.Day:     return RefT.Date == T.Date;
                case TimeFrame.Week:    return _Week(RefT) == _Week(T);
                case TimeFrame.Month:   return RefT.Year == T.Year && RefT.Month == T.Month;
                case TimeFrame.Quarter: return RefT.Year == T.Year && (RefT.Month - 1) / 3 == (T.Month - 1) / 3;

                case (TimeFrame)5:  return RefT.Date.AddDays(7)  > T.Date;
                case (TimeFrame)20:
                case (TimeFrame)21: return RefT.Date.AddDays(30) > T.Date;
                case (TimeFrame)62:
                case (TimeFrame)63: return RefT.Date.AddMonths(3) > T.Date;

                default: throw new Exception("Invalid comparison type");
            }
        }

        private DateTime _roundOffTime(DateTime RefT, ref TimeFrameValue ChartUnit, bool RoundUp = false)
        {
            int unit;
            switch ((TimeFrame)ChartUnit)
            {
                case TimeFrame.Min1:
                    if (RoundUp) RefT = RefT.AddMinutes(1);
                    return new DateTime(RefT.Year, RefT.Month, RefT.Day, RefT.Hour, RefT.Minute, 0);

                case TimeFrame.Min2:
                    unit = RefT.Minute / 2;
                    return RefT.Date + new TimeSpan(RefT.Hour, RoundUp ? (unit + 1) * 2 : unit * 2, 0);

                case TimeFrame.Min5:
                    unit = RefT.Minute / 5;
                    return RefT.Date + new TimeSpan(RefT.Hour, RoundUp ? (unit + 1) * 5 : unit * 5, 0);

                case TimeFrame.Min10:
                    unit = RefT.Minute / 10;
                    return RefT.Date + new TimeSpan(RefT.Hour, RoundUp ? (unit + 1) * 10 : unit * 10, 0);

                case TimeFrame.Min15:
                    unit = RefT.Minute / 15;
                    return RefT.Date + new TimeSpan(RefT.Hour, RoundUp ? (unit + 1) * 15 : unit * 15, 0);

                case TimeFrame.Min20:
                    unit = RefT.Minute / 20;
                    return RefT.Date + new TimeSpan(RefT.Hour, RoundUp ? (unit + 1) * 20 : unit * 20, 0);

                case TimeFrame.Min30:
                    unit = RefT.Minute / 30;
                    return RefT.Date + new TimeSpan(RefT.Hour, RoundUp ? (unit + 1) * 30 : unit * 30, 0);

                case TimeFrame.Hour:
                    return RefT.Date + new TimeSpan(RoundUp ? RefT.Hour + 1 : RefT.Hour, 0, 0);

                case TimeFrame.Hour2:
                {
                    var tod = RefT - RefT.Date;
                    if (RefT.Hour < 11)                                          return RefT.Date + new TimeSpan(9,  30, 0);
                    if (RefT.Hour >= 11 && tod < new TimeSpan(12, 30, 0))        return RefT.Date + new TimeSpan(11,  0, 0);
                    if (tod >= new TimeSpan(12, 30, 0) && RefT.Hour < 14)        return RefT.Date + new TimeSpan(12, 30, 0);
                    if (RefT.Hour >= 14)                                          return RefT.Date + new TimeSpan(14,  0, 0);
                    break;
                }

                case TimeFrame.Hour4:
                    return RefT.Hour < 12 || (RefT.Hour == 12 && RefT.Minute < 30)
                        ? RefT.Date + new TimeSpan(9,  30, 0)
                        : RefT.Date + new TimeSpan(13,  0, 0);

                case TimeFrame.Day:
                    return RefT.Date;

                case TimeFrame.Week:
                {
                    if (RoundUp) RefT = RefT.AddDays(7);
                    for (int i = 0; i < 7; i++)
                    {
                        if (RefT.DayOfWeek == DayOfWeek.Monday) return RefT;
                        RefT = RefT.AddDays(-1);
                    }
                    throw new Exception("Could not find Monday");
                }

                case TimeFrame.Month:
                    if (RoundUp) RefT = RefT.AddMonths(1);
                    return new DateTime(RefT.Year, RefT.Month, 1);

                case TimeFrame.Quarter:
                {
                    if (RoundUp) RefT = RefT.AddMonths(1);
                    int q = (RefT.Month - 1) / 3;
                    return new DateTime(RefT.Year, q * 3 + 1, 1);
                }

                case (TimeFrame)5:  return RefT.AddDays(-7);
                case (TimeFrame)20:
                case (TimeFrame)21: return RefT.AddDays(-30);
                case (TimeFrame)62:
                case (TimeFrame)63: return RefT.AddDays(-91);

                default: throw new Exception("Invalid comparison type");
            }
            return default;
        }


        public QuoteSeries Transform(TimeFrameValue ChartUnit)
        {
            if (m_Quotes.Count == 0) return null;

            bool useEndTime = (int)ChartUnit > 0 ||
                              ChartUnit == TimeFrame.Week ||
                              ChartUnit == TimeFrame.Month ||
                              ChartUnit == TimeFrame.Quarter;

            int offset = 0;
            if ((int)ChartUnit > 0)
            {
                if (m_Quotes.Count < (int)ChartUnit) return null;
                offset = m_Quotes.Count % (int)ChartUnit;
            }

            var quotes = new QuoteSeries();
            var quote  = (SingleQuote)m_Quotes[offset].Clone();
            quotes.AddQuote(quote);

            for (int i = offset + 1; i < m_Quotes.Count; i++)
            {
                bool merge = (int)ChartUnit > 0
                    ? i - quote.I < (int)ChartUnit
                    : _isSameTimeFrame(ChartUnit, quote.T, m_Quotes[i].T);

                if (merge)
                    quote.Merge(m_Quotes[i], useEndTime);
                else
                {
                    quote = (SingleQuote)m_Quotes[i].Clone();
                    quotes.AddQuote(quote);
                }
            }

            quotes._updateStats();
            quotes.SetEndTime(m_Stats.EndTime);
            return quotes;
        }

        public void RescaleVolume(int Scalar = 100)
        {
            for (int i = 0; i < m_Quotes.Count; i++)
                m_Quotes[i].SetV((int)Math.Round(m_Quotes[i].V / (double)Scalar));
        }

        public void SetEvenVolume()
        {
            const int Even_Volume = 1;
            for (int i = 0; i < m_Quotes.Count; i++)
                m_Quotes[i].SetV(Even_Volume);
            m_Stats.MaxVolume = Even_Volume;
            m_Stats.MinVolume = Even_Volume;
        }

        internal void SetEndTime(DateTime T)
        {
            if (m_Quotes.Count > 0 && T > m_Stats.EndTime)
                m_Stats.EndTime = T;
        }

        public int FindIndex(DateTime dt)
        {
            if (dt >= m_Quotes[m_Quotes.Count - 1].T)
                return m_Quotes.Count - 1;
            for (int i = m_Quotes.Count - 2; i >= 0; i--)
            {
                if (m_Quotes[i + 1].T > dt && dt >= m_Quotes[i].T)
                    return i;
            }
            throw new Exception("Invalid index");
        }

        public int SmoothData(bool SmoothAll = true, DateTime BegTime = default, bool Intraday = false)
        {
            const int NIL_INDEX = -1;
            float diffRatio = Intraday ? 5f / 1000f : 5f / 100f;
            int   index     = NIL_INDEX;
            int   fixCount  = 0;

            m_Stats.MinQuote = float.MaxValue;
            m_Stats.MaxQuote = 0f;

            for (int i = 1; i < m_Quotes.Count - 1; i++)
            {
                if (m_Quotes[i].T <= BegTime) continue;

                float hi   = Math.Max(m_Quotes[i - 1].H, m_Quotes[i + 1].H);
                float lo   = Math.Min(m_Quotes[i - 1].L, m_Quotes[i + 1].L);
                float mid  = (hi + lo) / 2f;
                float diff = Math.Max(mid * diffRatio, hi - lo);
                float lb   = mid - diff;
                float ub   = mid + diff;

                if (m_Quotes[i].O < lb || m_Quotes[i].O > ub) { m_Quotes[i].SetO(m_Quotes[i - 1].C); index = i; }
                if (m_Quotes[i].C < lb || m_Quotes[i].C > ub) { m_Quotes[i].SetC(m_Quotes[i + 1].O); index = i; }
                if (m_Quotes[i].H < lb || m_Quotes[i].H > ub) { m_Quotes[i].SetH(hi);                index = i; }
                if (m_Quotes[i].L < lb || m_Quotes[i].L > ub) { m_Quotes[i].SetL(lo);                index = i; }

                m_Stats.MinQuote = Math.Min(m_Stats.MinQuote, m_Quotes[i].L);
                m_Stats.MaxQuote = Math.Max(m_Stats.MaxQuote, m_Quotes[i].H);

                if (index != NIL_INDEX)
                {
                    m_Quotes[index].SetW(m_Quotes[i].C);
                    if (SmoothAll) { fixCount++; index = NIL_INDEX; }
                    else           return index;
                }
            }
            return SmoothAll ? fixCount : NIL_INDEX;
        }

        private void _updateStats()
        {
            for (int i = 0; i < m_Quotes.Count; i++)
            {
                m_Quotes[i].SetIndex(i);
                m_Stats.UpdateStats(m_Quotes[i].T, m_Quotes[i].L, m_Quotes[i].H, m_Quotes[i].V, m_Quotes[i].A);
            }
        }

        public void UpdateQuote(int Index, SingleQuote Quote)
        {
            m_Quotes[Index] = (SingleQuote)Quote.Clone();
            m_Stats.UpdateStats(m_Quotes[Index].T, m_Quotes[Index].L, m_Quotes[Index].H, m_Quotes[Index].V, m_Quotes[Index].A);
        }

        public void UpdateTAData(int Index, TAData NewVal)
        {
            m_Quotes[Index].UpdateTAData(NewVal);
            m_Stats.UpdateMACD(NewVal);
        }

        public QuoteSeries ExtractQuotes(int BegIndex, int EndIndex)
        {
            if (BegIndex == 0 && EndIndex == m_Quotes.Count - 1) return this;
            if (BegIndex > EndIndex) return null;
            if (BegIndex < 0 || BegIndex >= m_Quotes.Count || EndIndex < 0 || EndIndex >= m_Quotes.Count) return null;

            var quotes = new QuoteSeries();
            for (int i = BegIndex; i <= EndIndex; i++)
                quotes.AddQuote(m_Quotes[i].T, m_Quotes[i].O, m_Quotes[i].H, m_Quotes[i].L,
                                m_Quotes[i].C, m_Quotes[i].W, m_Quotes[i].V,
                                default, m_Quotes[i].A, m_Quotes[i].X);
            if (EndIndex == m_Quotes.Count - 1)
                quotes.SetEndTime(m_Stats.EndTime);
            return quotes;
        }

        public QuoteSeries ExtractQuotes(DateTime BegDate, DateTime EndDate)
        {
            if (BegDate == m_Quotes[0].T.Date && EndDate == Last.T.Date) return this;
            if (BegDate > m_Stats.MaxTime || EndDate < m_Stats.MinTime || BegDate > EndDate) return null;

            var quotes = new QuoteSeries();
            for (int i = 0; i < m_Quotes.Count; i++)
            {
                if (m_Quotes[i].T.Date >= BegDate && m_Quotes[i].T.Date <= EndDate)
                    quotes.AddQuote(m_Quotes[i].T, m_Quotes[i].O, m_Quotes[i].H, m_Quotes[i].L,
                                    m_Quotes[i].C, m_Quotes[i].W, m_Quotes[i].V,
                                    default, m_Quotes[i].A, m_Quotes[i].X);
            }
            if (EndDate.Date == m_Stats.MaxTime.Date)
                quotes.SetEndTime(m_Stats.EndTime);
            return quotes;
        }

        public void DebugDump(int Num = -1)
        {
            if (Num < 0) Num = m_Quotes.Count;
            int endIndex = m_Quotes.Count - Math.Min(Num, m_Quotes.Count);
            for (int i = m_Quotes.Count - 1; i >= endIndex; i--)
            {
                this[i].DebugDump();
                if (i % 25 == 0) Console.WriteLine("Hit a key to continue");
            }
        }

        #region IDisposable

        private bool disposedValue = false;

        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        protected virtual void Dispose(bool disposing)
        {
            if (!disposedValue)
            {
                disposedValue = true;
            }
        }

        #endregion
    }
}

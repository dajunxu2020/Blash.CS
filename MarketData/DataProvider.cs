using System;
using System.Collections.Generic;
using System.Globalization;
using Stock;
using WPSNET.Common;

namespace Blash
{

    public interface IDataStorage
    {
        bool InsertQuote(string Symbol, bool Intraday, SingleQuote Quote);
        int InsertQuotes(string Symbol, bool Intraday, QuoteSeries Quotes);

        bool DeleteQuote(string Symbol, bool Intraday, DateTime T);
        int DeleteQuotes(string Symbol, bool Intraday, DateTime BegDate = default, DateTime EndDate = default);

        bool UpdateQuote(string Symbol, bool Intraday, SingleQuote Quote);
        int UpdateQuotes(string Symbol, bool Intraday, QuoteSeries Quotes);
    }

    public class ProgressiveTask
    {
        private readonly ProgressiveTask m_ParentTask;
        private readonly Dictionary<string, ProgressiveTask> m_ChildTasks;
        private object m_TaskData;
        private long m_Max = 100L;
        private long m_Min = 0L;
        private long m_Value = 0L;
        private long m_StepSize = 1L;

        public long Max   { get => m_Max;      set => m_Max = value; }
        public long Min   { get => m_Min;      set => m_Min = value; }
        public long Value { get => m_Value;    set => m_Value = value; }
        public long StepSize { get => m_StepSize; set => m_StepSize = value; }

        protected ProgressiveTask(ProgressiveTask parent)
        {
            m_ChildTasks = new Dictionary<string, ProgressiveTask>();
            m_ParentTask = parent;
        }

        public ProgressiveTask CreateChild(object Key, object Data)
        {
            m_TaskData = Data;
            var childTask = new ProgressiveTask(this);
            m_ChildTasks[Key.ToString()] = childTask;
            return childTask;
        }

        public void Advance()
        {
            m_Value = Math.Min(m_Value + m_StepSize, m_Max);
        }
    }

    public abstract class DataProvider
    {
        public abstract string SiteName { get; }

        protected static SplitTable m_SplitTable;
        protected bool m_UseRawData = false;
        protected MarketCalendar m_Calendar;
        protected float m_ScaleFactor = 1f;
        protected Blash.Security m_Security = null;

        public float ScaleFactor { get => m_ScaleFactor; set => m_ScaleFactor = value; }
        public bool UseRawData   { get => m_UseRawData;  set => m_UseRawData = value; }

        protected virtual void SetSecurityInfo(string Symbol) { }

        public virtual int get_BatchSize(bool Intraday) => 0;
        public virtual int MaxIntradays => 0;
        public virtual bool Connect() => false;

        // used by Google
        public static DateTime UnixTimestampToDate(string utime)
        {
            utime = utime.Replace("a", "");
            return new DateTime(1970, 1, 1).AddSeconds(double.Parse(utime)).ToLocalTime().AddHours(3d);
        }

        // used by Yahoo
        public static string DateToUnixTimestamp(DateTime d, int hourDiff = 0)
        {
            var baseTime = new DateTime(1970, 1, 1);
            return ((long)Math.Round((d.AddHours(hourDiff) - baseTime).TotalSeconds)).ToString();
        }

        public static DateTime FirstDateOfWeekISO8601(int year, int weekOfYear)
        {
            var jan1 = new DateTime(year, 1, 1);
            var firstThursday = jan1.AddDays((int)DayOfWeek.Thursday - (int)jan1.DayOfWeek);
            var cal = CultureInfo.CurrentCulture.Calendar;
            int firstWeek = cal.GetWeekOfYear(firstThursday, CalendarWeekRule.FirstFourDayWeek, DayOfWeek.Monday);
            int weekNum = firstWeek <= 1 ? weekOfYear - 1 : weekOfYear;
            return firstThursday.AddDays(weekNum * 7 - 3);
        }

        public static DateTime FirstDayOfWeek(DateTime d)
        {
            var dfi = DateTimeFormatInfo.CurrentInfo;
            int weekOfYear = dfi.Calendar.GetWeekOfYear(d, CalendarWeekRule.FirstDay, DayOfWeek.Sunday);
            return FirstDateOfWeekISO8601(d.Year, weekOfYear);
        }

        protected virtual QuoteSeries GetBatchQuotes(string Symbol, DateTime BegDate, DateTime EndDate, ref DateTime batchEndDate) => default;
        protected virtual QuoteSeries GetBatchIntraQuotes(string Symbol, DateTime BegDate, DateTime EndDate, ref DateTime batchEndDate) => default;

        private QuoteSeries _applyScaleFactor(QuoteSeries quotes)
        {
            if (m_ScaleFactor == 1f) return quotes;

            var newQuotes = new QuoteSeries();
            foreach (SingleQuote quote in quotes)
            {
                quote.ApplyRatio(m_ScaleFactor);
                newQuotes.AddQuote(quote);
            }
            return newQuotes;
        }

        private QuoteSeries _applySplitRatio(string symbol, QuoteSeries quotes)
        {
            if (quotes is null || quotes.Count == 0) return default;
            if (m_UseRawData) return quotes;

            var Ratio = MBlash.g_SplitTable[symbol];
            float FixedRatio = Ratio.SetDateRange(quotes[0].T.Date, quotes.Last.T.Date) ? 1f : Ratio.FixedRatio();

            if (FixedRatio == 1f) return quotes;

            float R = FixedRatio;
            var newQuotes = new QuoteSeries();
            foreach (SingleQuote quote in quotes)
            {
                if (FixedRatio == 0f) R = Ratio.Ratio(quote.T.Date);
                if (R != 1f) quote.ApplyRatio(R);
                newQuotes.AddQuote(quote);
            }
            return newQuotes;
        }

        private QuoteSeries _getHistoryQuotes(string Symbol, DateTime BegDate, DateTime EndDate, bool Intraday)
        {
            var maxdate = m_Calendar.MaxHistoryDate();
            if (BegDate > maxdate) return default;
            if (EndDate > maxdate) EndDate = maxdate;

            BegDate = m_Calendar.GetMinDayAfter(BegDate);
            EndDate = m_Calendar.GetMaxDayBefore(EndDate);
            if (BegDate > EndDate) return default;

            var d = BegDate;
            QuoteSeries quotes = default;
            DateTime batchEndDate;
            var newQuotes = new QuoteSeries();
            while (d <= EndDate)
            {
                batchEndDate = default;
                quotes = Intraday
                    ? GetBatchIntraQuotes(Symbol, d, EndDate, ref batchEndDate)
                    : GetBatchQuotes(Symbol, d, EndDate, ref batchEndDate);

                if (quotes is null || quotes.Count == 0)
                {
                    if (newQuotes.Count > 0) break;  // no more data available
                    if (batchEndDate == default) return default;
                    d = batchEndDate.AddDays(1d);
                }
                else
                {
                    newQuotes.AddQuotes(quotes);
                    d = quotes.Last.T.Date.AddDays(1);
                }
                d = m_Calendar.GetMinDayAfter(d);
            }
            return _applySplitRatio(Symbol, _applyScaleFactor(newQuotes));
        }

        public QuoteSeries GetHistoryQuotes(string Symbol, bool Intraday, DateTime BegDate, DateTime EndDate)
        {
            SetSecurityInfo(Symbol);
            return _getHistoryQuotes(Symbol, BegDate, EndDate, Intraday);
        }

        public virtual object GetInfo(object Key, string Symbol, params object[] Args) => null;

        public virtual QuoteSeries GetLiveQuotes(string Symbol, DateTime BegTime, TimeFrameValue Freq = default, bool UseRTH = true) => default;

        public virtual SingleQuote GetLastQuote(string Symbol, bool UseRTH = true) => default;
    }
}

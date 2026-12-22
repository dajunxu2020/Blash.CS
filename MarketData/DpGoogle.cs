using System;
using System.Net.Http;
using System.Text.RegularExpressions;
using Stock;
using WPSNET.Common;

namespace Blash
{
    public class DpGoogle : DataProvider
    {
        private static readonly HttpClient _http = new HttpClient();
        private DateTime m_MinQuoteDate;

        public DpGoogle()
        {
            m_Calendar     = Markets.GetCalendar("USA");
            m_MinQuoteDate = m_Calendar.GetMaxDayBefore(DateTime.Now.AddDays(-20).Date);
        }

        public override string SiteName => "Google.com";

        private string _getCID(string Symbol)
        {
            string httpData = _http.GetStringAsync($"http://finance.google.com/finance?q={Symbol}").GetAwaiter().GetResult();
            var m = Regex.Match(httpData, @"/finance\?cid=(\d+)&");
            return m.Success ? m.Groups[1].Value : null;
        }

        private SingleQuote _parseCsvQuote(string StockInfo)
        {
            string[] fields = StockInfo.Split(',');
            if (fields.Length < 6) return default;

            if (!DateTime.TryParse(fields[0], out DateTime t) || !double.TryParse(fields[1], out _))
                return default;

            try
            {
                return new SingleQuote(
                    float.Parse(fields[1]),          // Open
                    float.Parse(fields[3]),          // Low
                    float.Parse(fields[2]),          // High
                    float.Parse(fields[4]),          // Close
                    long.Parse(fields[5]) / 100,     // Volume
                    t);
            }
            catch (SystemException) { return default; }
        }

        protected override QuoteSeries GetBatchQuotes(string Symbol, DateTime BegDate, DateTime EndDate, ref DateTime batchEndDate)
        {
            Symbol = Symbol.Replace("-", ".");

            string cid = _getCID(Symbol);
            string Url = $"http://finance.google.com/finance/historical?cid={cid}" +
                         $"&startdate={BegDate:MMM}+{BegDate:%d}%2C+{BegDate:yyyy}" +
                         $"&enddate={EndDate:MMM}+{EndDate:%d}%2C+{EndDate:yyyy}&output=csv";

            string httpData = _http.GetStringAsync(Url).GetAwaiter().GetResult();
            if (httpData is null) return default;

            var mc = Regex.Matches(httpData, ".*", HtmlProcessor.RegEx_Opts);
            if (mc.Count == 0) return default;

            var Quotes = new QuoteSeries();
            foreach (Match m in mc)
            {
                var Quote = _parseCsvQuote(m.Value);
                if (Quote is not null && Quote.T >= BegDate && Quote.T <= EndDate)
                    Quotes.AddQuote(Quote);
            }

            if (Quotes.Count > 0)
            {
                Quotes.Sort();
                return Quotes;
            }

            batchEndDate = EndDate;
            return default;
        }

        protected override QuoteSeries GetBatchIntraQuotes(string Symbol, DateTime BegDate, DateTime EndDate, ref DateTime batchEndDate) =>
            _getIntraQuotes(Symbol, BegDate, EndDate, ref batchEndDate);

        // https://www.google.com/finance/getprices?q=AAPL&i=60&p=20d&f=d,o,h,l,c,v
        private QuoteSeries _getIntraQuotes(string Symbol, DateTime BegDate, DateTime EndDate, ref DateTime batchEndDate)
        {
            BegDate = BegDate.Date;
            EndDate = EndDate.Date;

            if (EndDate < m_MinQuoteDate)
            {
                batchEndDate = m_Calendar.GetMaxDayBefore(m_MinQuoteDate, 1U);
                return default;
            }

            BegDate = BegDate < m_MinQuoteDate
                ? m_MinQuoteDate
                : m_Calendar.GetMinDayAfter(BegDate);

            string Url      = $"https://finance.google.com/finance/getprices?q={Symbol}&p=20d&i=60&f=d,o,h,l,c,v";
            string httpData = _http.GetStringAsync(Url).GetAwaiter().GetResult();
            if (httpData is null) return default;

            const string pattern = @"([a\d]+),([\d.]+),([\d.]+),([\d.]+),([\d.]+),([\d.]+)";
            var mc = Regex.Matches(httpData, pattern, HtmlProcessor.RegEx_Opts);
            if (mc.Count == 0) return default;

            // CSV columns: DATE, OPEN, HIGH, LOW, CLOSE, VOLUME
            var quotes    = new QuoteSeries();
            var startTime = default(DateTime);

            foreach (Match m in mc)
            {
                DateTime t;
                if (m.Groups[1].Value.FirstChar() == 'a')
                {
                    startTime = UnixTimestampToDate(m.Groups[1].Value);
                    t = startTime;
                }
                else
                {
                    t = startTime.AddMinutes(double.Parse(m.Groups[1].Value));
                }

                var quote = new SingleQuote(
                    float.Parse(m.Groups[2].Value),   // Open
                    float.Parse(m.Groups[4].Value),   // Low
                    float.Parse(m.Groups[3].Value),   // High
                    float.Parse(m.Groups[5].Value),   // Close
                    long.Parse(m.Groups[6].Value),    // Volume
                    t);

                if (quote.T.Date >= BegDate && quote.T.Date <= EndDate)
                    quotes.AddQuote(quote);
            }

            if (quotes.Count == 0) return default;
            quotes.Sort();
            return quotes;
        }
    }
}

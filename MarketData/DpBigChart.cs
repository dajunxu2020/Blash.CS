using Stock;
using System.Text.RegularExpressions;

namespace Blash
{
    public class DpBigChart : DataProvider
    {
        private static readonly HttpClient _http = new HttpClient();

        public DpBigChart()
        {
            m_Calendar = Markets.GetCalendar("USA");
        }

        public override string SiteName => "BigChart.com";

        public override SingleQuote GetLastQuote(string Symbol, bool UseRTH = true) =>
            _getBigChartQuote(Symbol, UseRTH);

        public SingleQuote _getBigChartQuote(string Symbol, bool UseRTH)
        {
            string Url = $"http://bigcharts.marketwatch.com/quickchart/quickchart.asp?symb={Symbol}";
            string httpData = _http.GetStringAsync(Url).GetAwaiter().GetResult();
            if (string.IsNullOrEmpty(httpData)) return default;

            HtmlProcessor.ReplaceEntities(httpData);

            const string pattern = @"<B>(<NOBR>)?\s*(<NOBR>)?([\d\.]+|[\d\,]+)(</NOBR>)*</B>";
            var mc = Regex.Matches(httpData, pattern, HtmlProcessor.RegEx_Opts);
            if (mc.Count == 0) return default;

            var Quote = new SingleQuote();
            try
            {
                Quote.SetC(float.Parse(mc[0].Groups[3].Value));
                Quote.SetO(float.Parse(mc[1].Groups[3].Value));
                Quote.SetH(float.Parse(mc[2].Groups[3].Value));
                Quote.SetL(float.Parse(mc[3].Groups[3].Value));
                Quote.SetV((long)Math.Round(float.Parse(mc[4].Groups[3].Value) / 100f));
                if (!UseRTH)
                {
                    Quote.Merge(Quote.T, float.Parse(mc[8].Groups[3].Value), (long)Math.Round(double.Parse(mc[9].Groups[3].Value) / 100d));
                }
            }
            catch { return default; }

            const string timePattern = @">(\d+/\d+/20\d\d)\s*(\d+:\d\d:\d\d)?\s*([A|P]M)?";
            mc = Regex.Matches(httpData, timePattern);
            if (mc.Count == 0) return default;

            int idx = UseRTH ? 0 : 1;
            string timeStr = $"{mc[idx].Groups[1].Value} {mc[idx].Groups[2].Value}{mc[idx].Groups[3].Value}";
            if (DateTime.TryParse(timeStr, out DateTime parsedTime))
                Quote.SetT(parsedTime);
            else
                Quote.SetT(DateTime.Now);

            return Quote;
        }

        protected override QuoteSeries GetBatchQuotes(string Symbol, DateTime BegDate, DateTime EndDate, ref DateTime batchEndDate)
        {
            if (BegDate == DateTime.Today)
                return QuoteSeries.Create(_getBigChartQuote(Symbol, true));

            // one day per batch
            batchEndDate = BegDate;

            string datePart = $"{BegDate.Month}%2F{BegDate.Day}%2F{BegDate:yy}";
            string Url = $"http://bigcharts.marketwatch.com/historical/default.asp?detect=1&symbol={Symbol}&close_date={datePart}&x=48&y=24";

            string htmlText = _http.GetStringAsync(Url).GetAwaiter().GetResult();
            var hp = new HtmlProcessor(htmlText);

            if (!hp.ExtractData("Historical Quotes tool", "Go To Charting")) return default;

            hp.CleanAllLinks();
            hp.CleanTableAttributes();
            hp.CleanFormatings();
            hp.RemoveTag("NOBR");
            hp.ReplaceEntities();
            hp.CleanExtraWhitespace();

            const string pattern = @"\,([^<]+)</TD></TR>(<tr><td>([^\:]+)\:</TD><td>([^<]+)</TD></TR>)+";
            var m = Regex.Match(hp.HtmlText, pattern, HtmlProcessor.RegEx_Opts);

            if (!m.Success || m.Groups.Count < 5) return default;

            if (m.Groups[3].Captures[0].Value.Trim() != "Closing Price" && m.Groups[3].Captures[4].Value.Trim() != "Volume")
                throw new Exception("BigChart quote format changed.");

            try
            {
                var g = m.Groups[4];
                long v = (long)Math.Round(float.Parse(g.Captures[4].Value.Trim()) / 100f);
                var Quote = new SingleQuote(
                    float.Parse(g.Captures[1].Value.Trim()),   // Open
                    float.Parse(g.Captures[3].Value.Trim()),   // Low
                    float.Parse(g.Captures[2].Value.Trim()),   // High
                    float.Parse(g.Captures[0].Value.Trim()),   // Close
                    v, BegDate);
                return QuoteSeries.Create(Quote);
            }
            catch { return default; }
        }
    }
}

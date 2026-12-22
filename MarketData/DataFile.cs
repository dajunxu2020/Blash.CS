using System.IO;
using Stock;
using WPSNET.Common;

namespace Blash
{
    public class DataFile : DataProvider, IDataStorage
    {
        protected override void SetSecurityInfo(string symbol)
        {
            m_Security = SecurityCache.Security(symbol);
            m_Calendar = m_Security.Market.Calendar;
        }

        public override string SiteName => "ASCII File";

        // ── IDataStorage stubs ───────────────────────────────────────────────

        public bool DeleteQuote(string symbol, bool intraday, DateTime t)  => false;
        public bool InsertQuote(string symbol, bool intraday, SingleQuote quote) => false;
        public bool UpdateQuote(string symbol, bool intraday, SingleQuote quote) => false;

        public int DeleteQuotes(string symbol, bool intraday,
            DateTime begDate = default, DateTime endDate = default) => 0;

        public int UpdateQuotes(string symbol, bool intraday, QuoteSeries quotes) =>
            InsertQuotes(symbol, intraday, quotes);

        // ── public ──────────────────────────────────────────────────────────

        public int InsertQuotes(string symbol, bool intraday, QuoteSeries quotes)
        {
            QuoteSeries batch = null;
            int y = 0;
            DateTime d = default;

            foreach (SingleQuote quote in quotes)
            {
                if (intraday)
                {
                    if (d != quote.T.Date)
                    {
                        WriteQuotes(symbol, intraday, batch);
                        d     = quote.T.Date;
                        batch = new QuoteSeries();
                    }
                }
                else if (y != quote.T.Year)
                {
                    WriteQuotes(symbol, intraday, batch);
                    y     = quote.T.Year;
                    batch = new QuoteSeries();
                }
                batch.AddQuote(quote);
            }
            WriteQuotes(symbol, intraday, batch);
            return default;
        }

        // ── private helpers ──────────────────────────────────────────────────

        private string _getFilePath(string symbol, bool intraday, DateTime begDate)
        {
            string dir = MBlash.g_IntraFilePath + symbol;
            if (!Directory.Exists(dir)) Directory.CreateDirectory(dir);
            string file = intraday ? $"{begDate:yyyyMMdd}.txt" : $"{begDate:yyyy}.txt";
            return $@"{dir}\{file}";
        }

        private static SingleQuote _parseQuote(string lineData, string dateInfo)
        {
            string[] data = lineData.Split(',');
            if (data.Length == 0) return default;

            // dateInfo is either "yyyy" (4 chars = daily) or "MM/dd/yyyy" (intraday)
            data[0] = dateInfo.Length == 4
                ? $"{data[0]}/{dateInfo}"   // daily:   "MM/dd" + "/yyyy"
                : $"{dateInfo} {data[0]}";  // intraday: "MM/dd/yyyy HH:mm"
            try
            {
                var q = new SingleQuote(
                    decimal.Parse(data[1]), decimal.Parse(data[3]),
                    decimal.Parse(data[2]), decimal.Parse(data[4]),
                    long.Parse(data[7]) / 100,
                    DateTime.Parse(data[0]));
                q.SetW(float.Parse(data[5]));
                q.SetW(float.Parse(data[6]));
                return q;
            }
            catch { return default; }
        }

        private static QuoteSeries _readQuotes(string filePath, bool intraday)
        {
            if (!File.Exists(filePath)) return default;

            string stem = Path.GetFileNameWithoutExtension(filePath);
            // intraday file name: yyyyMMdd → reformat to MM/dd/yyyy
            string dateStr = intraday
                ? $"{stem.Substring(4, 2)}/{stem.Substring(6, 2)}/{stem.Substring(0, 4)}"
                : stem;

            var quotes = new QuoteSeries();
            using (var reader = new StreamReader(filePath))
            {
                string line;
                while ((line = reader.ReadLine()) is not null)
                {
                    var quote = _parseQuote(line, dateStr);
                    if (quote is not null) quotes.AddQuote(quote);
                }
            }
            return quotes.Count == 0 ? default : quotes;
        }

        private static QuoteSeries _mergeQuotes(QuoteSeries existing, QuoteSeries incoming)
        {
            if (existing is null) return incoming;

            var sl = new SortedList<DateTime, SingleQuote>();
            for (int i = 0; i < incoming.Count; i++)
                sl[incoming[i].T] = incoming[i];

            for (int i = 0; i < existing.Count; i++)
            {
                var q = existing[i];
                if (!sl.ContainsKey(q.T)) sl[q.T] = q;
            }

            var merged = new QuoteSeries();
            foreach (var q in sl.Values) merged.AddQuote(q);
            return merged;
        }

        private bool WriteQuotes(string symbol, bool intraday, QuoteSeries quotes)
        {
            if (quotes is null) return false;

            // intraday: one file per day; daily: one file per year
            string filePath = _getFilePath(symbol, intraday, quotes[0].T.Date);
            if (File.Exists(filePath))
                quotes = _mergeQuotes(_readQuotes(filePath, intraday), quotes);

            using (var writer = new StreamWriter(filePath))
            {
                for (int i = 0; i < quotes.Count; i++)
                {
                    var q = quotes[i];
                    if (intraday)
                        writer.WriteLine($"{q.T:HH:mm},{q.O:0.00},{q.H:0.00},{q.L:0.00},{q.C:0.00},{q.W:0.00},0,{q.V * 100:0}");
                    else
                        writer.WriteLine($"{q.T:MM/dd},{q.O:0.00},{q.H:0.00},{q.L:0.00},{q.C:0.00},{q.W:0.00},0,{q.V * 100:0}");
                }
            }
            return true;
        }

        // ── DataProvider overrides ───────────────────────────────────────────

        protected override QuoteSeries GetBatchIntraQuotes(string symbol,
            DateTime begDate, DateTime endDate, ref DateTime batchEndDate)
        {
            batchEndDate = begDate;   // one file per day
            return _readQuotes(_getFilePath(symbol, true, begDate), true);
        }

        protected override QuoteSeries GetBatchQuotes(string symbol,
            DateTime begDate, DateTime endDate, ref DateTime batchEndDate)
        {
            batchEndDate = new DateTime(begDate.Year, 12, 31);  // one file per year
            if (endDate > batchEndDate) endDate = batchEndDate;
            return _readQuotes(_getFilePath(symbol, false, begDate), false);
        }
    }
}

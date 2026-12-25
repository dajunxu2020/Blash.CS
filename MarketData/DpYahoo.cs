using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Stock;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Net;
using System.Text.RegularExpressions;
using System.Xml;
using WPSNET.Common;

namespace Blash
{
    public class StockProfile
    {
        public string sector;
        public string industry;
        public string industrySymbol;
        public string exchange;
        public string shortName;
        public string longName;
        public int    fullTimeEmployees;
        public string website;
        public string address1;
        public string address2;
        public string address3;
        public string city;
        public string zip;
        public string state;
        public string country;
        public string phone;
        public string longBusinessSummary;
    }

    public class StockStatistics
    {
        public class summaryDetail
        {
            public YahooJsonItem dividendRate;
            public YahooJsonItem exDividendDate;
            public YahooJsonItem trailingPE;
            public YahooJsonItem marketCap;
            public YahooJsonItem forwardPE;
            public YahooJsonItem dividendYield;
        }

        public class defaultKeyStatistics
        {
            public YahooJsonItem enterpriseToEbitda;
            public YahooJsonItem bookValue;
            public YahooJsonItem sharesShort;
            public YahooJsonItem trailingEps;
            public YahooJsonItem lastDividendValue;
            public YahooJsonItem priceToBook;
            public YahooJsonItem shortRatio;
            public YahooJsonItem floatShares;
            public YahooJsonItem pegRatio;
            public YahooJsonItem @yield;
        }

        public class financialData
        {
            public YahooJsonItem profitMargins;
            public YahooJsonItem debtToEquity;
            public YahooJsonItem returnOnEquity;
            public YahooJsonItem freeCashflow;
        }

        [JsonProperty("summaryDetail")]
        private summaryDetail _summaryDetail;
        [JsonProperty("defaultKeyStatistics")]
        private defaultKeyStatistics _defaultKeyStatistics;
        [JsonProperty("financialData")]
        private financialData _financialData;
    }

    public class YahooJsonItem
    {
        public decimal raw;
        public string  fmt;
        public string  longFmt;
    }

    public class YahooOptionData
    {
        public string        contractSymbol;
        public YahooJsonItem impliedVolatility;
        public YahooJsonItem expiration;
        public YahooJsonItem change;
        public YahooJsonItem strike;
        public YahooJsonItem lastPrice;
        public string        contractSize;
        public bool          inTheMoney;
        public YahooJsonItem openInterest;
        public YahooJsonItem ask;
        public YahooJsonItem bid;
        public YahooJsonItem volume;
        public YahooJsonItem lastTradeDate;

        public StockOption GetStockOption()
        {
            return new StockOption
            {
                Ask        = (float)ask.raw,
                Bid        = (float)bid.raw,
                Change     = (float)change.raw,
                Last       = (float)lastPrice.raw,
                OpenInt    = (int)Math.Round(openInterest.raw),
                Strike     = (float)strike.raw,
                Symbol     = contractSymbol,
                Volume     = (float)volume.raw
            };
        }
    }

    public class YahooOptionChain
    {
        public List<string>      ExpirationDateList = new List<string>();
        public List<StockOption> OptionChain        = new List<StockOption>();
    }

    public class DpYahoo : DataProvider
    {
        private HttpClient       _httpClient;
        private string           _crumb     = null;
        private long             _dataBytes = 0L;
        private CookieContainer  _cookie    = new CookieContainer();

        // URL templates — kept as string.Format templates (positional {0}/{1} args)
        public const string URL_Crumb                  = "https://query2.finance.yahoo.com/v1/test/getcrumb";
        public const string URL_Community              = "https://finance.yahoo.com/quote/{0}/community?p={0}"; 
        public const string URL_Profile                = "https://finance.yahoo.com/quote/{0}/profile?p={0}";
        public const string URL_Summary                = "https://finance.yahoo.com/quote/{0}";
        public const string URL_Statistics             = "https://finance.yahoo.com/quote/{0}/key-statistics?p={0}";
        public const string URL_Analysts               = "https://finance.yahoo.com/quote/{0}/analysts?p={0}";
        public const string URL_Financials             = "https://finance.yahoo.com/quote/{0}/financials?p={0}";
        public const string URL_InitialOptionChain     = "https://finance.yahoo.com/quote/{0}/options?p={0}";
        public const string URL_OptionChainByDate      = "https://finance.yahoo.com/quote/{0}/options?p={0}&date={1}";
        public const string URL_Holders                = "https://finance.yahoo.com/quote/{0}/holders?p={0}";
        public const string URL_HistoricalQuotes       = "https://finance.yahoo.com/quote/{0}/history/?period1={1}&period2={2}";
        public const string URL_Split                  = "https://query1.finance.yahoo.com/v7/finance/download/{0}?period1={1}&period2={2}&interval=1d&events=split&crumb={3}";
        public const string URL_SplitTable             = "https://finance.yahoo.com/calendar/splits?from={0:yyyy-MM-dd}&to={1:yyyy-MM-dd}&day={2:yyyy-MM-dd}";
        public const string URL_EarningCalendarNew     = "https://finance.yahoo.com/calendar/earnings?day={0:yyyy-MM-dd}";
        public const string URL_EarningCalendarOffset  = "https://finance.yahoo.com/calendar/earnings?day={0:yyyy-MM-dd}&offset={1}&size=100";
        public const string URL_Industries             = "https://finance.yahoo.com/industries";

        public DpYahoo()
        {
            m_Calendar  = Markets.GetCalendar("USA");
            _httpClient = new HttpClient();
        }

        public override string SiteName    => "Yahoo.com";
        public override int    MaxIntradays => 1;

        public override bool Connect()
        {
            try
            {
                _setSessionData();
                return !string.IsNullOrEmpty(_crumb);
            }
            catch { return false; }
        }

        public override object GetInfo(object Key, string Symbol, params object[] Args)
        {
            switch (Key?.ToString().Trim().ToUpper() ?? "")
            {
                case "OPTIONCHAIN": return _getOptionChainByDate(Symbol, Args[0]?.ToString());
                case "EARNDATE":    return _getErDates(Convert.ToDateTime(Args[0]));
                case "ANALYSTS":    return _getAnalystOpinion(Symbol);
                case "STATS":
                {
                    string itemType = Args[0]?.ToString().ToLower();
                    if (itemType == "sectors")    return _parseSectors();
                    if (itemType == "industries") return _parseIndustries(Args[1]?.ToString());
                    return _parseStocks(Symbol);
                }
                case "PROFILE":     return _getProfile(Symbol);
                case "QUOTE":       return _getQuote(Symbol);
                case "SPLITSTABLE": return _getSplitTable(Convert.ToDateTime(Args[0]));
                case "SPLITS":      return _parseSplits(Symbol);
                case "KEYSTATS":    return _getKeyStats(Symbol);
                default:            throw new Exception("DpYahoo: Doesn't support this type of data");
            }
        }

        public override SingleQuote  GetLastQuote(string Symbol, bool UseRTH = true) => _getQuote(Symbol);

        public override QuoteSeries GetLiveQuotes(string Symbol, DateTime BegTime, TimeFrameValue Freq = default, bool UseRTH = true)
        {
            var quotes = _getIntradayQuotes(Symbol);
            return quotes?.ExtractQuotes(DateTime.Now.Date, DateTime.Now.Date);
        }

        protected override QuoteSeries GetBatchQuotes(string Symbol, DateTime BegDate, DateTime EndDate, ref DateTime batchEndDate)
        {
            batchEndDate = EndDate;
            return _getDailyQuotes(Symbol, BegDate, EndDate);
        }

        protected override QuoteSeries GetBatchIntraQuotes(string Symbol, DateTime BegDate, DateTime EndDate, ref DateTime batchEndDate)
        {
            var MinQuoteDate = m_Calendar.MaxHistoryDate();
            BegDate = BegDate.Date;
            EndDate = EndDate.Date;

            if (EndDate < MinQuoteDate)
            {
                batchEndDate = m_Calendar.GetMaxDayBefore(MinQuoteDate, 1U);
                return default;
            }

            BegDate = MinQuoteDate;
            var quotes = _getIntradayQuotes(Symbol)?.ExtractQuotes(BegDate, EndDate);
            if (quotes is null || quotes.Count == 0) return default;

            batchEndDate = quotes.Statistics.MaxTime.Date;
            return quotes;
        }

        private JObject _getProfileData(string symbol)
        {
            string htmlText = _httpClient.GetStringAsync(string.Format(URL_Profile, symbol)).Result;
            var hp = new HtmlProcessor(htmlText);
            if (!hp.ExtractData("\"QuoteSummaryStore\"", ",\"FinanceConfigStore\"")) return null;
            hp.HtmlText = "{" + hp.HtmlText.Replace(",\"FinanceConfigStore\"", "}");
            return JObject.Parse(hp.HtmlText);
        }

        private string _extractQuoteData(XmlDocument xmlDoc, string tagName)
        {
            var node = xmlDoc.SelectSingleNode($"/div/li[span='{tagName}']");
            return node.SelectSingleNode("span/fin-streamer").InnerText;
        }

        private float[] _parseRange(string rangeText)
        {
            var m = Regex.Match(rangeText, @"([\d\.]+)\s*(\-|x)\s*([\d\.]+)");
            if (!m.Success) throw new Exception($"Failed to parse range: {rangeText}");
            return new float[] { float.Parse(m.Groups[1].Value), float.Parse(m.Groups[3].Value) };
        }

        private DateTime _parseTimeNew(string s)
        {
            DateTime d = (m_Calendar.IsRegularTradingHour || m_Calendar.IsPreMarketTime || m_Calendar.IsAfterMarketTime)
                ? DateTime.Now.Date
                : m_Calendar.GetMaxDayBefore(DateTime.Now.Date);
            return DateTime.Parse($"{d:M/d/yyyy} {s}");
        }

        private SingleQuote _parseLastQuote(XmlNode node)
        {
            string[] priceTypes = { "qsp-price", "qsp-post-price", "qsp-pre-price" };
            foreach (string pt in priceTypes)
            {
                var childNode = node.SelectSingleNode($"div/span[@data-testid=\"{pt}\"]");
                if (childNode is null) continue;

                var quote = new SingleQuote();
                quote.SetC(Convert.ToSingle(childNode.InnerText));
                quote.UpdateX(pt);
                var tNode = node.SelectSingleNode("div[@slot='marketTimeNotice']/span");
                if (tNode is not null)
                {
                    var m = Regex.Match(tNode.InnerText, @"(After hours:|Pre-Market:|As of|At close:)\s*(.+) E[D|S]T");
                    if (m.Success) quote.SetT(_parseTimeNew(m.Groups[2].Value));
                }
                return quote;
            }
            return default;
        }

        private SingleQuote _getLastTimePrice(string xmlText)
        {
            var xmlDoc = new XmlDocument();
            xmlDoc.LoadXml(xmlText);
            var nodes = xmlDoc.SelectNodes("/section/div/section[@data-testid='price-statistic']");
            if (nodes is null || nodes.Count == 0) return default;
            foreach (XmlNode node in nodes)
            {
                var quote = _parseLastQuote(node);
                if (quote is not null) return quote;
            }
            return default;
        }

        private SingleQuote _getQuote(string symbol)
        {
            try
            {
                string htmlText = _getHTML(string.Format(URL_Summary, symbol));
                var hp = new HtmlProcessor(htmlText);

                if (!hp.ExtractData("<section data-testid=\"quote-price\">", "<div class=\"tradeNow")) return default;
                hp.Replace("<div class=\"tradeNow", "");
                hp.RemoveComments();
                hp.RemoveTag("path");
                hp.RemoveTag("svg");
                hp.HtmlText = hp.HtmlText.Trim();
                if (hp.HtmlText.Right(6) == "</div>")
                    hp.HtmlText = hp.HtmlText.Left(hp.HtmlText.Length - 6);
                hp.Replace(" active>", ">");
                hp.RemoveNamedAttributes("class");
                hp.RemoveEmptyTags("div");
                hp.RemoveNamedAttributes("style");
                hp.CleanWhitespace();

                var quote = _getLastTimePrice(hp.HtmlText);

                hp = new HtmlProcessor(htmlText);
                if (!hp.ExtractData("<div data-testid=\"quote-statistics\"", "</div>")) return default;

                hp.RemoveTagAttributes("div");
                hp.RemoveTagAttributes("span");
                hp.RemoveTagAttributes("fin-streamer");
                hp.RemoveTagAttributes("li");
                hp.RemoveTag("ul");
                hp.Replace("Day's Range", "DaysRange");
                hp.CleanWhitespace();

                var xmlDoc = new XmlDocument();
                xmlDoc.LoadXml(hp.HtmlText);

                quote.SetO(float.Parse(_extractQuoteData(xmlDoc, "Open")));
                quote.SetV(long.Parse(_extractQuoteData(xmlDoc, "Volume")) / 100);
                float[] values = _parseRange(_extractQuoteData(xmlDoc, "DaysRange"));
                quote.SetL(values[0]);
                quote.SetH(values[1]);
                return quote;
            }
            catch { return default; }
        }

        private StockProfile _getProfile(string symbol)
        {
            try
            {
                var jObj    = _getProfileData(symbol);
                var profile = jObj["QuoteSummaryStore"]["assetProfile"].ToObject<StockProfile>();
                var qt      = (JObject)jObj["QuoteSummaryStore"]["quoteType"];
                profile.exchange  = (string)qt["exchange"];
                profile.shortName = (string)qt["shortName"];
                profile.longName  = (string)qt["longName"];
                return profile;
            }
            catch { return null; }
        }

        private JObject _getJsonData(string url)
        {
            string htmlText = _httpClient.GetStringAsync(url).Result;
            var hp = new HtmlProcessor(htmlText);
            if (!hp.ExtractData(@"root\.App\.main\s*\=", false, @"\;\s*\}\(this\)\)\;", false)) return null;
            return JObject.Parse(hp.HtmlText);
        }

        private StockStatistics _getKeyStats(string symbol)
        {
            var jData = _getJsonData(string.Format(URL_Statistics, symbol));
            return ((JObject)jData["context"]["dispatcher"]["stores"]["QuoteSummaryStore"]).ToObject<StockStatistics>();
        }

        public static string PrintUnicodeEncodedString(string s)
        {
            const string pattern = @"\\u(?<Value>[a-zA-Z0-9]{4})";
            while (true)
            {
                var m = Regex.Match(s, pattern);
                if (!m.Success) break;
                int codePoint = int.Parse(m.Groups["Value"].Value, NumberStyles.HexNumber);
                s = s.Replace(m.Value, ((char)codePoint).ToString());
            }
            return s;
        }

        private static string _searchCrumb(string htmlText) => htmlText;

        private HttpWebRequest _createHttpWebRequest(string url)
        {
            var request = (HttpWebRequest)WebRequest.Create(url);
            request.CookieContainer = _cookie;
            request.Accept     = "text/html,application/xhtml+xml,application/xml;q=0.9,image/avif,image/webp,*/*;q=0.8";
            request.UserAgent  = "Mozilla/5.0 (Windows NT 10.0; Win64; x64; rv:126.0) Gecko/20100101 Firefox/126.0";
            request.Method     = "GET";
            return request;
        }

        private string _sendHttpRequest(HttpWebRequest request)
        {
            var response       = (HttpWebResponse)request.GetResponse();
            var responseStream = response.GetResponseStream();
            string html        = responseStream is not null ? new StreamReader(responseStream).ReadToEnd() : null;
            _dataBytes        += html?.Length ?? 0;
            return html;
        }

        private string _getHTML(string url)
        {
            if (_dataBytes > 50_000_000L)
            {
                _cookie = new CookieContainer();
                _setSessionData();
            }
            try   { return _sendHttpRequest(_createHttpWebRequest(url)); }
            catch { return string.Empty; }
        }

        private void _setSessionData()
        {
            _dataBytes = 0L;
            _getHTML("https://finance.yahoo.com");
            _crumb = _searchCrumb(_getHTML(URL_Crumb));
        }

        private string _appendCrumbToURL(string url)
        {
            if (string.IsNullOrEmpty(_crumb)) _setSessionData();
            return $"{url}&crumb={_crumb}";
        }

        private QuoteSeries _getDailyQuotes(string Symbol, DateTime BegDate, DateTime EndDate)
        {
            string p1  = DateToUnixTimestamp(BegDate.AddDays(-3));
            string p2  = DateToUnixTimestamp(EndDate.Date.AddMinutes(1439d));
            string url = string.Format(URL_HistoricalQuotes, Symbol, p1, p2);

            string htmlText = _getHTML(url);
            if (string.IsNullOrEmpty(htmlText)) return default;

            var hp = new HtmlProcessor(htmlText);
            if (!hp.ExtractData("<tbody>", "</tbody>")) return default;

            hp.RemoveNamedAttributes("class");
            var xmlDoc = new XmlDocument();
            xmlDoc.LoadXml(hp.HtmlText);
            var nodes = xmlDoc.SelectNodes("/tbody/tr");
            if (nodes.Count == 0) return default;

            var Quotes = new QuoteSeries();
            foreach (XmlNode node in nodes)
            {
                try
                {
                    var quote = new SingleQuote();
                    quote.SetT(DateTime.Parse(node.ChildNodes[0].InnerText));
                    if (quote.T.Date < BegDate || quote.T.Date > EndDate) continue;
                    quote.SetO(float.Parse(node.ChildNodes[1].InnerText));
                    quote.SetH(float.Parse(node.ChildNodes[2].InnerText));
                    quote.SetL(float.Parse(node.ChildNodes[3].InnerText));
                    quote.SetC(float.Parse(node.ChildNodes[4].InnerText));
                    quote.SetV(long.Parse(node.ChildNodes[6].InnerText, NumberStyles.AllowThousands, CultureInfo.InvariantCulture) / 100);
                    Quotes.AddQuote(quote);
                }
                catch { }
            }
            Quotes.Sort();
            return Quotes;
        }

        private QuoteSeries _getIntradayQuotes(string symbol) => default;

        private XmlMap _getAnalystOpinion(string symbol)
        {
            var jData = _getJsonData(string.Format(URL_Analysts, symbol));
            jData = (JObject)jData["context"]["dispatcher"]["stores"]["QuoteSummaryStore"];

            var map     = new XmlMap("Analysts");
            map.AddNode(new XmlMap("AnalystOpinion"));

            var catMap  = new XmlMap("UpgradeDowngrade");
            var history = (JArray)jData["upgradeDowngradeHistory"]["history"];
            foreach (JObject obj in history)
            {
                var rowMap = new XmlMap("item");
                var d      = UnixTimestampToDate((string)obj["epochGradeDate"]);
                rowMap.AddNode("Date",   d.ISO8601());
                rowMap.AddNode("Firm",   obj["firm"]);
                rowMap.AddNode("Action", obj["action"]);
                rowMap.AddNode("From",   obj["fromGrade"]);
                rowMap.AddNode("To",     obj["toGrade"]);
                catMap.AddNode(rowMap);
            }
            if (catMap.Count > 0) map.AddNode(catMap);
            return map;
        }

        private XmlMap _parseSectors()
        {
            var jData   = _getJsonData(URL_Industries);
            var sectors = (JObject)jData["context"]["dispatcher"]["stores"]["NavServiceStore"]["finance"]["nav"][0]["data"]["items"][4];
            var mp      = new XmlMap("sectors");
            foreach (JObject child in (JArray)sectors["children"])
            {
                var itemMap = new XmlMap("item");
                itemMap.AddNode("name", child["name"]);
                itemMap.AddNode("url",  child["url"]);
                mp.AddNode(itemMap);
            }
            return mp;
        }

        private XmlMap _parseIndustries(string IdUrl)
        {
            var jData = _getJsonData(IdUrl);
            var URLs  = (JObject)jData["context"]["dispatcher"]["stores"]["ComponentConfigStore"]["configs"]["Lead-3-Industry"]["industryUrls"];
            var ja    = (JArray)jData["context"]["dispatcher"]["stores"]["IndustryStore"]["data"]["results"];
            var mp    = new XmlMap("industries");
            foreach (JArray child in ja)
            {
                string symbol   = (string)child[0]["data"]["symbol"];
                var itemMap     = new XmlMap("item");
                itemMap.AddNode("symbol", symbol);
                itemMap.AddNode("name",   child[1]["content"]);
                itemMap.AddNode("path",   URLs[symbol]);
                mp.AddNode(itemMap);
            }
            return mp;
        }

        private XmlMap _parseStocks(string symbol)
        {
            string url = $"https://finance.yahoo.com{symbol}?offset=0&count=200";
            var jData  = _getJsonData(url);
            var ja     = (JArray)jData["context"]["dispatcher"]["stores"]["ScreenerResultsStore"]["results"]["rows"];
            var mp     = new XmlMap("stocks");
            foreach (JObject item in ja)
            {
                var itemMap = new XmlMap("item");
                itemMap.AddNode("symbol", item["symbol"]);
                itemMap.AddNode("name",   item["longName"]);
                try
                {
                    itemMap.AddNode("market_cap", item["marketCap"]["raw"]);
                    itemMap.AddNode("pe",          item["trailingPE"]["raw"]);
                }
                catch { }
                mp.AddNode(itemMap);
            }
            return mp;
        }

        private XmlFile _getErDates(DateTime ErDate, XmlFile xf = null, int offset = -1)
        {
            if (xf is null)
            {
                xf = new XmlFile("ER");
                xf.AddNode("/ER", "Items");
            }

            string url = offset < 0
                ? string.Format(URL_EarningCalendarNew,    ErDate)
                : string.Format(URL_EarningCalendarOffset, ErDate, offset);

            const string pagingPattern = @"\>(\d+)-(\d+)\sof\s(\d+)\</div\>";
            const string offsetPattern = @"<div class=""total yf-c259ju"">(\d+)\-(\d+) of (\d+)</div>";

            string htmlText = _getHTML(url);
            var hp = new HtmlProcessor(htmlText);
            bool extracted =
                hp.ExtractData("Earnings On", pagingPattern)     ||
                hp.ExtractData("Earnings On", "Rows per page")   ||
                hp.ExtractData("Earnings On", @"calendar\-news\-stream") ||
                hp.ExtractData("Earnings On", "</table></div>")  ||
                hp.ExtractData("<table",       "</table></div>");
            if (!extracted) return xf;

            var m     = Regex.Match(htmlText, offsetPattern);
            if (!m.Success) m = Regex.Match(htmlText, pagingPattern);
            int total = 0;
            if (m.Success)
            {
                offset = m.Groups[2].Value.ToInt(0);
                total  = m.Groups[3].Value.ToInt(0);
            }

            hp.RemoveNamedAttributes("class");
            hp.RemoveNamedAttributes("colSpan");
            hp.RemoveNamedAttributes("data-test");
            hp.RemoveNamedAttributes("title");
            if (!hp.ExtractData("<table>", "</table>")) return xf;

            hp.RemoveTag("thead");
            hp.RemoveTag("svg");
            hp.RemoveTag("path");
            hp.RemoveTag("div");
            hp.RemoveNamedAttributes("aria-label");
            hp.RemoveNamedAttributes("href");
            hp.RemoveTag("a");
            hp.RemoveTag("span");
            hp.RemoveTag("fin-streamer");
            hp.RemoveTag("dialog");
            hp.RemoveTag("button");
            hp.RemoveComments();

            var cleanXf = new XmlFile();
            cleanXf.LoadXML(hp.HtmlText);
            var nodes = cleanXf.XmlDoc.SelectNodes("/table/tbody/tr");
            foreach (XmlNode node in nodes)
            {
                var ItemNode = (XmlElement)xf.AddNode("/ER/Items", "Item");
                var fields   = node.SelectNodes("td");
                xf.AddNode(ItemNode, "Symbol", fields.Item(0).InnerText.Trim());
                xf.AddNode(ItemNode, "Date",   $"{ErDate:MM/dd/yyyy}");
                string timetext = fields.Item(3).InnerText.Trim();
                string timeCode = timetext switch
                {
                    "Before Market Open" => "BMO",
                    "After Market Close" => "AMC",
                    "Time Not Supplied"  => "N/A",
                    _                    => timetext
                };
                xf.AddNode(ItemNode, "Time",      timeCode);
                xf.AddNode(ItemNode, "Eps",        fields.Item(4).InnerText.Trim());
                xf.AddNode(ItemNode, "EpsActual",  fields.Item(5).InnerText.Trim());
                xf.AddNode(ItemNode, "Surprise",   fields.Item(6).InnerText.Trim());
            }

            return offset < total ? _getErDates(ErDate, xf, offset) : xf;
        }

        private YahooOptionChain _getOptionChainByDate(string symbol, string unixTime)
        {
            string Url;
            DateTime expDate;
            try
            {
                expDate = UnixTimestampToDate(unixTime);
                Url     = string.Format(URL_OptionChainByDate, symbol, unixTime);
            }
            catch
            {
                expDate = DateTime.Now.Date;
                Url     = string.Format(URL_InitialOptionChain, symbol);
            }

            var jObj = (JObject)_getJsonData(Url)["context"]["dispatcher"]["stores"]["OptionContractsStore"];
            var ycd  = new YahooOptionChain();

            var combined = new List<YahooOptionData>();
            combined.AddRange(jObj["contracts"]["calls"].ToObject<YahooOptionData[]>());
            combined.AddRange(jObj["contracts"]["puts"].ToObject<YahooOptionData[]>());

            foreach (var yod in combined)
            {
                var so = yod.GetStockOption();
                if (so.ExpirationDate.Year == expDate.Year && so.ExpirationDate.Month == expDate.Month)
                {
                    Debug.Print($"{so.Symbol}-{so.ExpirationDate:yyyy-MM-dd}");
                    ycd.OptionChain.Add(so);
                }
            }

            foreach (string s in jObj["meta"]["expirationDates"].ToObject<string[]>())
                ycd.ExpirationDateList.Add(s);

            return ycd;
        }

        private XmlMap _getSplitTable(DateTime d)
        {
            var d1  = FirstDayOfWeek(d);
            var d2  = d1.AddDays(4d);
            var jData = _getJsonData(string.Format(URL_SplitTable, d1, d2, d));
            var ja    = (JArray)jData[""];
            var map   = new XmlMap("Splits");
            foreach (JObject obj in ja)
                map.AddNode(new XmlMap("Split"));
            return map;
        }

        public static string GetSplitPageURL(string symbol, DateTime d1 = default)
        {
            if (!d1.IsValid()) d1 = new DateTime(1990, 1, 1);
            string p1 = DateToUnixTimestamp(d1);
            string p2 = DateToUnixTimestamp(DateTime.Now.Date.AddDays(1d));
            return $"https://finance.yahoo.com/quote/{symbol.ToLower()}/history?period1={p1}&period2={p2}&interval=div%7Csplit&filter=split&frequency=1d";
        }

        private XmlMap _parseSplits(string symbol)
        {
            string htmlText = _getHTML(GetSplitPageURL(symbol));
            var hp = new HtmlProcessor(htmlText);
            if (!hp.ExtractData("<table", "</table>")) return null;

            hp.RemoveNamedAttributes("class");
            hp.RemoveNamedAttributes("colspan");
            hp.RemoveTag("span");

            var xf = new XmlFile();
            xf.LoadXML(hp.HtmlText);

            var mp    = new XmlMap("Splits");
            var nodes = xf.XmlDoc.SelectNodes("/table/tbody/tr");
            foreach (XmlNode node in nodes)
            {
                string s = node.ChildNodes[1].InnerText;
                var m    = Regex.Match(s, @"(\d+):(\d+)\s+Stock Splits");
                if (!m.Success) continue;
                var splitMap = new XmlMap("item");
                splitMap.AddNode("DATE", node.ChildNodes[0].InnerText);
                splitMap.AddNode("NEW",  m.Groups[1].Value);
                splitMap.AddNode("OLD",  m.Groups[2].Value);
                mp.AddNode(splitMap);
            }
            return mp;
        }
    }
}

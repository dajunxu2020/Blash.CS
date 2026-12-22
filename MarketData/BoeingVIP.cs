using Stock;
using System.Text.RegularExpressions;
using System.Xml;
using WPSNET.Common;

namespace Blash
{
    public enum BoeingTransactionArgTypes
    {
        Predefined = 0,
        DateRange  = 1
    }

    public class BoeingTransactionArgs
    {
        public BoeingTransactionArgTypes ArgType;
        public string   Period  = "30";   // predefined: 7,30,LQ,180
        public DateTime BegDate;
        public DateTime EndDate;
    }

    public struct BoeingTransaction
    {
        public BoeingActivity Activity;
        public BoeingSource   Source;
        public BoeingFund     Fund;
        public DateTime       TransDate;
        public float          Price;
        public float          Units;
        public float          Amount;

        public bool Parse(XmlNode node)
        {
            try
            {
                TransDate = DateTime.ParseExact(node.SelectSingleNode("Date").InnerText,   "MM/dd/yyyy", null);
                Price     = float.Parse(node.SelectSingleNode("Price").InnerText);
                Units     = float.Parse(node.SelectSingleNode("Units").InnerText);
                Amount    = float.Parse(node.SelectSingleNode("Amount").InnerText);

                Activity = node.SelectSingleNode("Activity").InnerText switch
                {
                    "Transfers - In"           => BoeingActivity.Buy,
                    "Transfers - Out"          => BoeingActivity.Sell,
                    "Contribution"             => BoeingActivity.Contrib,
                    "Dividends"                => BoeingActivity.Dividend,
                    "Cash Earnings"            => BoeingActivity.Earnings,
                    "Distributions-Withdrawals"=> BoeingActivity.Withdrawals,
                    "Fees"                     => BoeingActivity.Fees,
                    _                          => throw new Exception("Invalid activity name")
                };

                Fund = node.SelectSingleNode("Fund").InnerText switch
                {
                    "VIP Stable Value Fund"      => BoeingFund.VIPStable,
                    "International Index Fund"   => BoeingFund.International,
                    "Science and Technology Fund"=> BoeingFund.SciTech,
                    "Boeing Stock Fund"          => BoeingFund.BA,
                    "Bond Market Index Fund"     => BoeingFund.BondIndex,
                    "S&P 500 Index Fund"         => BoeingFund.SP500,
                    "Russell 2000 Index Fund"    => BoeingFund.Russell2000,
                    "Large Companies Value Fund" => BoeingFund.LargeValue,
                    "Large Companies Growth Fund"=> BoeingFund.LargeGrowth,
                    "Large Companies Core Fund"  => BoeingFund.LargeCore,
                    _                            => throw new Exception("Invalid fund name")
                };

                Source = node.SelectSingleNode("Source").InnerText switch
                {
                    "Employer Match"    => BoeingSource.Match,
                    "Pre Tax"           => BoeingSource.PreTax,
                    "After Tax"         => BoeingSource.AfterTax,
                    "Rollover Pre Tax"  => BoeingSource.RolloverPreTax,
                    _                   => throw new Exception("Invalid source name")
                };
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Transaction parsing error: {ex.Message}");
                return false;
            }
            return true;
        }
    }

    public class BoeingAccount
    {
        public const byte DJVIP = 10;
        public const byte DJFSP = 11;
        public const byte HTVIP = 20;
    }

    public enum BoeingActivity
    {
        Null        = 0,
        Buy         = 1,
        Sell        = 2,
        Contrib     = 3,
        Dividend    = 6,
        Earnings    = 7,
        Withdrawals = 8,
        Fees        = 9
    }

    public enum BoeingSource
    {
        Null           = 0,
        PreTax         = 1,
        AfterTax       = 2,
        Match          = 3,
        RolloverPreTax = 5
    }

    public enum BoeingFund
    {
        Null         = 0,
        VIPStable    = 10,
        BondIndex    = 11,
        BalancedIndex= 12,

        BA           = 20,
        SciTech      = 21,
        SP500        = 22,
        International= 23,

        Russell2000  = 27,

        Lifecycle    = 30,
        Lifecycle2010= 31,
        Lifecycle2020= 32,
        Lifecycle2030= 33,
        Lifecycle2040= 34,

        LargeValue         = 50,
        LargeCore          = 51,
        LargeGrowth        = 52,
        LargeInternational = 53,

        SmallMidValue  = 60,
        SmallMidGrowth = 61
    }

    public class BoeingVIP : IBroker
    {
        private const string SiteUrl = "https://boeing.ingplans.com";

        private string m_csahcn;
        private string m_JSESSIONID;
        private string m_PortalURL;
        private string m_PlanName;
        private string m_PlanURL;
        private string m_PlanID;
        private string m_UserName;
        private string m_AccountXML;

        private _HistoricalPriceSessionData m_HistoricalPriceData;

        private class _HistoricalPriceSessionData
        {
            public System.Net.Cookie csgenex2;
            public string Url;
            public string ViewState;
        }

        public bool ParseTransaction(XmlNode node) => default;

        // ── private helpers ──────────────────────────────────────────────────

        private string _getHttpData(string urlTemplate) =>
            _getHttpData(urlTemplate, new Blash.NetHTTP());

        private string _getHttpData(string urlTemplate, Blash.NetHTTP netData)
        {
            string url = string.Format(urlTemplate, m_JSESSIONID, m_PlanID);
            netData.AddCookie("csahcn", m_csahcn);
            return netData.OpenURL(url, true);
        }

        // ── IBroker ──────────────────────────────────────────────────────────

        public string CancelOrder(string[] orderIDs)
        {
            var netData = new Blash.NetHTTP();
            return _getHttpData(
                $"https://boeing.csplans.com/pweb/pendingTransactions.do;jsessionid={{0}}?__plan__ID___={{1}}&pageId=ACCT_PENDING",
                netData);
        }

        public string GetAccountInfo(AccountInfoTypes infoType, object args)
        {
            if (infoType == AccountInfoTypes.Balances)
                return m_AccountXML;

            if (infoType == AccountInfoTypes.Transactions)
            {
                var netData = new Blash.NetHTTP();
                netData.SyncMode = true;
                netData.Referer  = $"{SiteUrl}/cspweb/transactionHistorySelection.do;jsessionid={m_JSESSIONID}?__plan__ID___={m_PlanID}&pageId=ACCT_TXHIST";

                var transArgs = (BoeingTransactionArgs)args;
                if (transArgs.ArgType == BoeingTransactionArgTypes.DateRange)
                {
                    netData.AddPostData("type",    "dateRange", (ushort)10);
                    netData.AddPostData("period",  "30");
                    netData.AddPostData("bnMonth", transArgs.BegDate.ToString("MM"));
                    netData.AddPostData("bnDay",   transArgs.BegDate.ToString("dd"));
                    netData.AddPostData("bnYear",  transArgs.BegDate.ToString("yyyy"));
                    netData.AddPostData("edMonth", transArgs.EndDate.ToString("MM"));
                    netData.AddPostData("edDay",   transArgs.EndDate.ToString("dd"));
                    netData.AddPostData("edYear",  transArgs.EndDate.ToString("yyyy"));
                }
                else
                {
                    netData.AddPostData("type",    "predefined", (ushort)10);
                    netData.AddPostData("period",  "30");
                    netData.AddPostData("bnMonth", "mm");
                    netData.AddPostData("bnDay",   "dd");
                    netData.AddPostData("bnYear",  "yyyy");
                    netData.AddPostData("edMonth", "mm");
                    netData.AddPostData("edDay",   "dd");
                    netData.AddPostData("edYear",  "yyyy");
                }
                netData.AddPostData("transactionType",  "All");
                netData.AddPostData("ivGroupFundName",  "fundall|All Funds");

                string httpData = _getHttpData(
                    $"{SiteUrl}/cspweb/transactionHistoryDisplay.do;jsessionid={{0}}?__plan__ID___={{1}}&",
                    netData);
                if (string.IsNullOrEmpty(httpData)) return null;

                var hp = new HtmlProcessor();
                hp.HtmlText = httpData;
                hp.CleanMetaData();
                hp.CleanFormatings();
                hp.CleanAllLinks();
                hp.RemoveTag("div");
                hp.ExtractData("<span>Change Selection</span>", "<span>Change Selection</span>");
                hp.RemoveTaggedText("span");
                hp.CleanTableAttributes();
                hp.ReplaceEntities();
                hp.CleanExtraWhitespace();

                const string rowPattern = @"<tr>(\s*<t[dh]>([^<]*)</t[dh]>\s*)+";
                var mc = Regex.Matches(hp.HtmlText, rowPattern);
                if (mc.Count == 0) return null;

                var xf = new XmlFile("Transactions");
                foreach (Match m in mc)
                {
                    if (m.Groups[2].Captures[0].Value == "Activity Date") continue;
                    var node = xf.AddNode("/Transactions", "Item");
                    xf.AddNode(node, "Date",     m.Groups[2].Captures[0].Value.Trim());
                    xf.AddNode(node, "Activity", m.Groups[2].Captures[1].Value.Trim());
                    xf.AddNode(node, "Fund",     m.Groups[2].Captures[2].Value.Trim());
                    xf.AddNode(node, "Source",   m.Groups[2].Captures[3].Value.Trim());
                    xf.AddNode(node, "Units",    m.Groups[2].Captures[5].Value.Trim());
                    xf.AddNode(node, "Price",    m.Groups[2].Captures[7].Value.Trim());
                    xf.AddNode(node, "Amount",   m.Groups[2].Captures[9].Value.Trim());
                }
                xf.Save($@"c:\temp\trans_{m_UserName}_{DateTime.Now.Date:yyyy_MM_dd}.xml");
                return xf.XML;
            }

            return null;
        }

        // ── private helpers ──────────────────────────────────────────────────

        private string _parseBalances(string htmlText)
        {
            var hp = new HtmlProcessor();
            hp.HtmlText = htmlText;
            hp.ExtractData("<!-- if plan is not SMA -->", "<!-- if plan is not SMA -->");
            hp.CleanMetaData();
            hp.CleanTableAttributes();
            hp.RemoveProcessingTags();
            hp.CleanFormatings();
            hp.CleanAllLinks();
            hp.RemoveTaggedText("div");
            hp.RemoveTaggedText("caption");
            hp.RemoveTag("span");
            hp.ReplaceEntities();
            hp.CleanExtraWhitespace();

            const string pattern = @"<tr>\s*<th>([^<]*)</th>\s*<td>([^<]*)</td>\s*<td>([^<]*)</td>\s*<td>([^<]*)</td>\s*</tr>";
            var mc = Regex.Matches(hp.HtmlText, pattern);
            if (mc.Count == 0) return null;

            var xf = new XmlFile("Balance");
            foreach (Match m in mc)
            {
                var node = xf.AddNode("/Balance", "Item");
                xf.AddNode(node, "Name",   m.Groups[1].Value.Trim());
                xf.AddNode(node, "Units",  m.Groups[2].Value.Trim());
                xf.AddNode(node, "Price",  m.Groups[3].Value.Trim());
                xf.AddNode(node, "Amount", m.Groups[4].Value.Trim());
            }
            return xf.XML;
        }

        // ── IBroker ──────────────────────────────────────────────────────────

        public bool Login(string accountName, string userName, string password, object loginInfo = null)
        {
            var netData = new Blash.NetHTTP();
            netData.SyncMode      = true;
            netData.KeepLive      = true;
            netData.EnableCookies = true;

            try
            {
                m_HistoricalPriceData = null;

                string logonURL = $"https://securelogon.boeing.com/PSAML/idp/startSSO.ping?PartnerSpId={SiteUrl}&TARGET={SiteUrl}/csportal/boeing/HomePage";
                netData.OpenURL(logonURL, false);
                string obFormLoginCookie = netData.Cookies["ObFormLoginCookie"].Value;

                netData.OpenURL("https://securelogon.boeing.com/login/secure_logon.html", false);
                string obSSOCookie = netData.Cookies["ObSSOCookie"].Value;

                netData.AddCookie("ObSSOCookie", obSSOCookie);
                netData.OpenURL("https://securelogon.boeing.com/login/logon.css", false);
                obSSOCookie = netData.Cookies["ObSSOCookie"].Value;

                netData.Referer = "https://securelogon.boeing.com/login/secure_logon.html";
                netData.AddCookie("ObFormLoginCookie", obFormLoginCookie);
                netData.AddCookie("ObSSOCookie",       obSSOCookie);
                netData.AddCookie("WSSOlogoutpage",    "login/externallgout.html");
                netData.AddPostData("userid",   userName, (ushort)8);
                netData.AddPostData("password", password);
                netData.AddPostData("newpin",   "");
                netData.AddPostData("verpin",   "");
                netData.AddPostData("action",   "Logon");
                netData.AddPostData("authtype", "CPA");
                netData.AddPostData("domain",   "CPA");
                netData.AddPostData("gcBase",   "");
                netData.OpenURL("https://securelogon.boeing.com/login/access/login.cgi", false);
                obSSOCookie = netData.Cookies["ObSSOCookie"].Value;

                netData.AddCookie("ObSSOCookie",    obSSOCookie);
                netData.AddCookie("WSSOlogoutpage", "login/externallgout.html");
                string htmlText = netData.OpenURL(logonURL, false);

                string samlPattern = $"name={"SAMLResponse".Quote2()}\\s*value={HtmlProcessor.QUOTED_TEXT2}";
                var m = Regex.Match(htmlText, samlPattern);
                string samlResponse = m.Groups.Count > 0 ? m.Groups[1].Value : null;

                netData.ClearCookies();
                netData.AddPostData("SAMLResponse", samlResponse?.Replace("+", "%2B"), (ushort)2);
                netData.AddPostData("RelayState",   $"{SiteUrl}/csportal/boeing/HomePage");
                netData.PostMode = true;
                netData.Referer  = logonURL;
                htmlText = netData.OpenURL("https://boeing.ingplans.com/cssso/login.do", false);
                m_csahcn = netData.Cookies["csahcn"].Value;

                m = Regex.Match(htmlText, @"\?s=([^&]+)&d=([^&]+)");

                netData.ClearCookies();
                netData.AddCookie("csahcn", m_csahcn);
                netData.PostMode = false;
                netData.Referer  = logonURL;
                htmlText = netData.OpenURL(htmlText, false);

                netData = new Blash.NetHTTP();
                netData.AddCookie("csahcn", m_csahcn);
                netData.PostMode = false;
                netData.Referer  = logonURL;
                htmlText = netData.OpenURL($"{SiteUrl}{htmlText.Substring(2)}", false);

                m_AccountXML = _parseBalances(htmlText);

                m = Regex.Match(htmlText, @"(/csportal/home.do[^""]+)""");
                if (m.Success) m_PortalURL = SiteUrl + m.Groups[1].Value;

                m = Regex.Match(htmlText, $"href='([^']+)'>{accountName}");
                if (m.Success)
                {
                    m_PlanName = accountName;
                    m_PlanURL  = m.Groups[1].Value;
                    HtmlProcessor.ReplaceEntities(m_PlanURL);

                    m = Regex.Match(m_PlanURL, @"__plan__ID___=([^&]+)&");
                    if (m.Success) m_PlanID = m.Groups[1].Value;

                    netData.EnableCookies      = true;
                    netData.UseCookieContainer = false;
                    netData.AddCookie("csahcn", m_csahcn);
                    netData.PostMode = false;
                    netData.Referer  = m_PortalURL;
                    netData.SyncMode = true;
                    htmlText = netData.OpenURL(m_PlanURL, false);

                    m = Regex.Match(htmlText, @"jsessionid=([^?]+)?");
                    if (m.Success) m_JSESSIONID = m.Groups[1].Value;
                }
                m_UserName = userName;
                return true;
            }
            catch { return false; }
        }

        public void   Logout()                                  { }
        public string ModifyOrder(string orderID, TradeOrder order) => "";
        public string PlaceOrder(TradeOrder order)              => "";

        // ── session setup ────────────────────────────────────────────────────

        private bool _setupSession()
        {
            if (m_HistoricalPriceData is not null) return true;

            var netData = new HttpConnection();
            netData.SyncMode           = true;
            netData.PostMode           = false;
            netData.EnableCookies      = true;
            netData.UseCookieContainer = false;

            m_HistoricalPriceData = new _HistoricalPriceSessionData();

            netData.AddCookie("csahcn", m_csahcn);
            netData.Referer = m_PortalURL;
            string htmlText = netData.OpenURL(m_PlanURL, true);

            var m = Regex.Match(htmlText, @"<a href='([^\s']+)\s*' tabindex=""4""><span title='Fund Prices");
            if (!m.Success) return false;
            string url = (SiteUrl + m.Groups[1].Value).Replace("&amp;", "&");

            netData.Referer = $"https://boeing.ingplans.com/cspweb/myaccount.do;jsessionid={m_JSESSIONID}?__plan__ID___={m_PlanID}&";
            htmlText = netData.OpenURL(url, true);

            netData.Referer = url;
            m_HistoricalPriceData.csgenex2 = netData.Cookies[0];

            string quoteChar = "\"";
            m = Regex.Match(htmlText,
                $"<a href={quoteChar}([^{quoteChar}]+){quoteChar} title={quoteChar}Historical Fund Prices",
                RegexOptions.IgnoreCase);
            if (!m.Success) return false;
            url = (SiteUrl + m.Groups[1].Value).Replace("&amp;", "&");

            netData.AddCookie(m_HistoricalPriceData.csgenex2);
            htmlText = netData.OpenURL(url, true);

            m = Regex.Match(htmlText,
                $"id={quoteChar}__VIEWSTATE{quoteChar} value={quoteChar}([^{quoteChar}]+){quoteChar}",
                RegexOptions.IgnoreCase);
            if (!m.Success) return false;

            m_HistoricalPriceData.ViewState = m.Groups[1].Value;
            m_HistoricalPriceData.Url       = url;
            return true;
        }

        // ── quote retrieval ──────────────────────────────────────────────────

        public QuoteSeries GetFundQuotes(string fund, DateTime begDate, DateTime endDate)
        {
            if (!_setupSession()) throw new Exception("Failed to set up a session.");

            var netData = new HttpConnection();
            netData.Referer       = m_HistoricalPriceData.Url;
            netData.EnableCookies = true;
            netData.AddCookie("csahcn", m_csahcn);
            netData.AddCookie(m_HistoricalPriceData.csgenex2);
            netData.PostMode = true;
            netData.AddPostData("__EVENTARGUMENT", "0");
            netData.AddPostData("__EVENTTARGET",   "DisplayHistory");
            netData.AddPostData("__VIEWSTATE",     m_HistoricalPriceData.ViewState);
            netData.AddPostData("chooseDate",       "range");
            netData.AddPostData("sDay",   begDate.ToString("dd"));
            netData.AddPostData("sMonth", begDate.ToString("MM"));
            netData.AddPostData("sYear",  begDate.ToString("yyyy"));
            netData.AddPostData("eDay",   endDate.ToString("dd"));
            netData.AddPostData("eMonth", endDate.ToString("MM"));
            netData.AddPostData("eYear",  endDate.ToString("yyyy"));
            netData.AddPostData("funds",  fund.Replace(" ", "+").Replace("&", "%26"));

            string htmlText = netData.OpenURL(m_HistoricalPriceData.Url, true);

            const string divPattern = "<div class=\"container100 containerFirst containerLast\">";
            var hp = new HtmlProcessor(htmlText);
            if (!hp.ExtractData(divPattern, divPattern)) throw new Exception("VIP Quotes format changed");
            hp.CleanTableAttributes();

            var mc = Regex.Matches(hp.HtmlText, "<tr>(<td>([^>]+)</td>)+</tr>", RegexOptions.IgnoreCase);
            if (mc.Count == 0) return default;

            var quotes = new QuoteSeries();
            foreach (Match m in mc)
            {
                try
                {
                    float c = float.Parse(m.Groups[2].Captures[2].Value) * 10000f;
                    var q = new SingleQuote(c, c, c, c, 0, DateTime.Parse(m.Groups[2].Captures[0].Value));
                    q.SetW(q.C);
                    quotes.AddQuote(q);
                }
                catch { }
            }

            if (quotes.Count == 0) return default;
            quotes.Sort();
            return quotes;
        }

        public Dictionary<string, SingleQuote> GetQuotes(DateTime date)
        {
            if (!_setupSession()) throw new Exception("Failed to set up a session.");

            var netData = new HttpConnection();
            netData.Referer            = m_HistoricalPriceData.Url;
            netData.SyncMode           = true;
            netData.UseCookieContainer = false;
            netData.EnableCookies      = true;
            netData.AddCookie("csahcn", m_csahcn);
            netData.AddCookie(m_HistoricalPriceData.csgenex2);
            netData.PostMode = true;
            netData.AddPostData("__EVENTARGUMENT", "0");
            netData.AddPostData("__EVENTTARGET",   "DisplayHistory");
            netData.AddPostData("__VIEWSTATE",     m_HistoricalPriceData.ViewState);
            netData.AddPostData("chooseDate", "specific");
            netData.AddPostData("iDay",   date.ToString("dd"));
            netData.AddPostData("iMonth", date.ToString("MM"));
            netData.AddPostData("iYear",  date.ToString("yyyy"));

            string htmlText = netData.OpenURL(m_HistoricalPriceData.Url, true);

            const string divPattern = "<div class=\"container100 containerFirst containerLast\">";
            var hp = new HtmlProcessor(htmlText);
            if (!hp.ExtractData(divPattern, divPattern)) throw new Exception("VIP Quotes format changed");
            hp.CleanTableAttributes();

            const string rowPattern = @"<tr><td>(\d\d/\d\d/\d\d\d\d)</td><td>([^<]*)</td><td>([^<]*)</td></tr>";
            var mc = Regex.Matches(hp.HtmlText, rowPattern, RegexOptions.IgnoreCase);
            if (mc.Count == 0) return null;

            var result = new Dictionary<string, SingleQuote>();
            foreach (Match m in mc)
            {
                try
                {
                    float c = float.Parse(m.Groups[3].Value) * 10000f;
                    var q = new SingleQuote();
                    q.SetT(DateTime.Parse(m.Groups[1].Value));
                    q.SetC(c); q.SetO(c); q.SetH(c); q.SetL(c); q.SetW(c);
                    result[m.Groups[2].Value] = q;
                }
                catch { }
            }
            return result;
        }
    }
}

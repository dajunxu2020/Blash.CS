
using Microsoft.Win32;
using Stock;
using System.Data;
using WPSNET.Common;

namespace Blash
{
    static class MBlash
    {
        public static System.Threading.Mutex g_Mutex;

        public static SharedLog g_Log;
        public static EMail g_Mail;
        public static SplitTable g_SplitTable;
        public static DataJetDB g_DataJetDb;
        public static AlertMan g_AlertMan;
        public static WinINI g_Config;
        public static string g_IntraFilePath;
        public static mdiBLASH g_BlashWin = null;
        public static FServer g_BlashServer = null;
        public static string g_ContextSymbol;
        public static Blash.SocketSession g_ClientSession;

        public static DBExt.JetDB JetDbExt = new DBExt.JetDB();

        public static int g_ChartInterval = 15;
        public static int g_RadarInterval = 30;

        public static MarketCalendar Calendar;

        public const short INTRADAY_INDUSTRY = 80;
        public const short SECURITY_INDEX = 30000;
        public const decimal SMALLDB_MAX = 327m;
        public const short INTRADAY_NUM = 370;

        // watch types
        public const short TRACK_NONE = 0;
        public const short TRACK_BUYSTRONG = 1;
        public const short TRACK_BUY = 2;
        public const short TRACK_BUYDAILY = 8;
        public const short TRACK_REFERENCE = 16;
        public const short TRACK_SELLDAILY = 32;
        public const short TRACK_SELL = 64;
        public const short TRACK_SELLSTRONG = 128;
        public const short TRACK_ALL = 255;

        public const short ACT_BUYNOW = 32;
        public const short ACT_BUYMOMENTUM = 16;
        public const short ACT_BUYWATCH = 8;
        public const short ACT_SELLWATCH = 4;
        public const short ACT_SELLMOMENTUM = 2;
        public const short ACT_SELLNOW = 1;
        public const short ACT_NEUTRAL = 0;
        public const short ACT_BUYTRACKING = -1;
        public const short ACT_SELLTRACKING = -2;
        public const short ACT_BUYSIGNAL = -3;
        public const short ACT_SELLSIGNAL = -4;
        public const short ACT_SIGNAL = -5;
        public const short ACT_ALL = -6;
        public const short ACT_TRACK = -7;
        public const short ACT_BUYDAILY = -8;
        public const short ACT_SELLDAILY = -9;
        public const short ACT_BUYWEEKLY = -10;
        public const short ACT_SELLWEEKLY = -11;
        public const short ACT_BUYTURNING = -12;
        public const short ACT_SELLTURNING = -13;
        public const short ACT_BUYTAILING = 64;
        public const short ACT_SELLTAILING = -0x40;
        public const short ACT_05DAYLOW = 128;
        public const short ACT_05DAYHIGH = -0x80;
        public const short ACT_20DAYLOW = 256;
        public const short ACT_20DAYHIGH = -0x100;
        public const short ACT_BUYDIP = 512;
        public const short ACT_SELLTOP = -0x200;

        public const int ACT_BUYBOTTOMOUT = 8196;
        public const int ACT_SELLTOPOUT = 8192;
        public const int ACT_BUYTOBREAKUP = 8208;
        public const int ACT_SELLTOBREAKDOWN = 8209;
        public const int ACT_BUYSTABLE = 8224;
        public const int ACT_BUYTRENDUP = 8240;
        public const int ACT_HIGHDIVIDEND = 8193;
        public const int ACT_20DAYHIGHRETURN = 8194;
        public const int ACT_ETFLIST = 8197;
        public const int ACT_BUYBESTPERFORM = 8198;
        public const int ACT_BUYGOODPERFORM = 8199;
        public const int ACT_TRACKBUYSTRONG = 8200;
        public const int ACT_BUYNOTTRACKED = 8201;
        public const int ACT_BUYNARROWUP = 8353;
        public const int ACT_BUYNARROWCORRECTION = 8353;
        public const int ACT_WATCHPAD = 8202;
        public const int ACT_QTCURRENT = 8218;

        public const short INDUSTRY_BULL = 1;
        public const short INDUSTRY_BEAR = -1;
        public const short INDUSTRY_NONE = 0;

        public const short FRAME_05DAY = 2;
        public const short FRAME_20DAY = 4;
        public const short FRAME_01DAY = 6;
        public const short FRAME_60MIN = 8;

        public const short WATCH_NONE = 0;
        public const short WATCH_BUY = 1;
        public const short WATCH_SELL = 2;

        public static Blash.Streamer ActiveStreamer()
        {
            DpInteractiveBroker ib = (DpInteractiveBroker)DataSites.GetDataProvider(DataSite.IntractiveBroker);
            return ib.Client.Streamer;
        }

        public static void ShowPopupMenu(Form winObj, string symbol)
        {
            g_ContextSymbol = symbol;
        }

        public static string GetSecurityInfoText(object issueInfo, out string title)
        {
            DataRow dr = issueInfo is DataRow row
                ? row
                : MasterDB.GetSecurityProps(issueInfo.ToString());

            string divYield, divDate;
            if ((DateTime)MTools.GetItemValue(dr["exdividend_date"]) < DateTime.Now.AddDays(-200))
            {
                divYield = "N/A";
                divDate = "N/A";
            }
            else
            {
                float num = (float)MTools.GetItemValue(dr["forward_dividend"], 0);
                divYield = num == 0f ? "N/A" : $"{100f * num / (float)dr["close"]:0.0}%";
                divDate = (string)MTools.FmtData(dr["exdividend_date"], "MM/dd/yyyy");
            }

            string earnDate = (string)MTools.FmtData(dr["earndate"], "MM/dd/yyyy");
            string lastPrice = MTools.FmtQuote((decimal)MTools.GetItemValue(dr["close"], 0));
            string sector = dr.GetString("sector");
            string industry = dr.GetString("industry");
            string longTrend = $"{MTools.GetItemValue(dr["currenttrend20d"], 0)}{MTools.GetItemValue(dr["currenttrend05d"], 0)}";
            string dayTrend = $"{MTools.GetItemValue(dr["currenttrend01d"], 0)}";
            string level01 = (string)MTools.FmtData(dr["level01"], "0.0");
            string level05 = (string)MTools.FmtData(dr["level05"], "0.0");
            string barSize = (string)MTools.FmtData(dr["barsize01d"], "0.0%");
            string analyst = $"{MTools.GetItemValue(dr["recommend"], 0)}";
            string target = (string)MTools.FmtData(dr["target"], "0.0");
            string lowTarget = MTools.FmtQuote((decimal)MTools.GetItemValue(dr["low_target"], 0));
            string highTarget = MTools.FmtQuote((decimal)MTools.GetItemValue(dr["high_target"], 0));
            string trailingPe = (string)MTools.FmtData(dr["trailing_pe"], "0");

            string retVal =
                $"Earn Date:\t{earnDate}\n" +
                $"Last Price:\t{lastPrice}\n" +
                $"Sector:\t\t{sector}\n" +
                $"Industry:\t{industry}\n" +
                $"Long Trend:\t{longTrend}\n" +
                $"15-day Trend:\t{dayTrend}\n" +
                $"1-day Level:\t{level01}\n" +
                $"5-day Level:\t{level05}\n" +
                $"Bar Size:\t{barSize}\n" +
                $"Analyst:\t{analyst}\n" +
                $"Est.Gain:\t{target}\n" +
                $"Est.Range:\t{lowTarget}-{highTarget}\n" +
                $"Dividend:\t{divYield}\n" +
                $"Ex Date:\t{divDate}\n" +
                $"PE (Trailing):\t{trailingPe}";

            title = dr.GetString("stock");
            title += " " + MTools.FmtSignedNum(dr.Value<float>("change", 0), "0.0") + "%";

            return retVal;
        }

        public static bool IsIntradayTimeFrame(TimeFrame freq) =>
            freq switch
            {
                TimeFrame.Day or TimeFrame.Week or TimeFrame.Month or TimeFrame.Quarter => false,
                TimeFrame.Nil => throw new Exception("Invalid TimeFrame"),
                _ when (int)freq > 0 => false,
                _ => true
            };

        public static string GetTrackSQL(short trackType) =>
            trackType == TRACK_ALL
                ? "SELECT * FROM qyStocks WHERE tracktype>0 ORDER BY stock;"
                : $"SELECT * FROM qyStocks WHERE tracktype={trackType} ORDER BY stock;";

        public static string GetScreenSQL(short screenType)
        {
            string sql;
            switch (screenType)
            {
                case ACT_WATCHPAD: sql = "trackdate > #1/1/2001#"; break;
                case ACT_BUYDIP: sql = "currenttrend01d<0 AND currenttrend01d>-2 AND lasttrend01d>10"; break;
                case ACT_SELLTOP: sql = "currenttrend01d<2 AND currenttrend01d>0 AND lasttrend01d<-10"; break;
                case ACT_BUYMOMENTUM: sql = "momentum>0 AND currenttrend01d>0"; break;
                case ACT_SELLMOMENTUM: sql = "momentum<0 AND currenttrend01d<0"; break;
                case ACT_BUYTOBREAKUP:
                    sql = $"currenttrend01d>0 AND currenttrend60m>0 AND bandrank01d+currenttrend60m<30 AND ([close]-[low])/([high]-[low]) > {Fibonacci.Level(FibLevel.F07):0.000}";
                    break;
                case ACT_SELLTOBREAKDOWN: sql = "currenttrend01d<0 AND currenttrend60m<0 AND bandrank01d<10 AND currenttrend60m<10"; break;
                case ACT_BUYBOTTOMOUT: sql = "currenttrend01d>0 AND currenttrend01d<6 AND lasttrend01d<-5 AND bandrank01d<10"; break;
                case ACT_SELLTOPOUT: sql = "currenttrend01d<-1 AND currenttrend01d>-6 AND lasttrend01d>5 AND bandrank01d<10"; break;
                case ACT_BUYTAILING: sql = "currenttrend01d>2 AND tailsign01d=0 AND taillength01d>1 AND currenttrend01d>taillength01d AND taillength60m>0"; break;
                case ACT_SELLTAILING: sql = "currenttrend01d<-2 AND tailsign01d=0 AND taillength01d>1 AND -currenttrend01d>taillength01d AND taillength60m<0"; break;
                case ACT_ALL: sql = ""; break;
                case ACT_SIGNAL: sql = ""; break;
                case ACT_TRACK: sql = "tracktype>0"; break;
                case ACT_BUYTRACKING: sql = "currenttrend01d<0 AND currenttrend60m>0 AND lastsign01d=0"; break;
                case ACT_SELLTRACKING: sql = "currenttrend01d>0 AND lastsign01d=0"; break;
                case ACT_BUYSIGNAL: sql = "lasttrend01d<0 AND currenttrend01d>0 AND currenttrend01d<3"; break;
                case ACT_SELLSIGNAL: sql = "lasttrend01d>0 AND currenttrend01d<0 AND currenttrend01d>-3"; break;
                case ACT_BUYDAILY: sql = "currenttrend01d>0 AND currenttrend60m<0 AND taillength60m>0 AND tailsign60m=0"; break;
                case ACT_SELLDAILY: sql = "currenttrend01d<0 AND currenttrend60m>0 AND taillength60m>0 AND tailsign60m=0"; break;
                case ACT_BUYWEEKLY: sql = "currenttrend05d>0 AND currenttrend01d<0 AND taillength01d>0 AND tailsign01d=0"; break;
                case ACT_SELLWEEKLY: sql = "currenttrend05d<0 AND currenttrend01d>0 AND taillength01d>0 AND tailsign01d=0"; break;
                case ACT_BUYTURNING: sql = "currenttrend05d>0 AND currenttrend01d<0 AND lasttrend01d>0 AND lasttrend01d>=-currenttrend01d AND taillength60m>0 AND tailsign60m=0"; break;
                case ACT_SELLTURNING: sql = "currenttrend05d<0 AND currenttrend01d>0 AND lasttrend01d<0 AND -lasttrend01d>=currenttrend01d AND taillength60m>0 AND tailsign60m=0"; break;
                case ACT_BUYSTABLE: sql = "(bandrank01d + bandrank60m < 20 OR (bandrank01d < 4 AND bandrank60m<25) ) AND tailsign60m>=0"; break;
                case ACT_BUYTRENDUP: sql = "bandrank01d<10 AND tailsign01d=1"; break;
                case ACT_05DAYLOW: sql = $"(ub05>0) AND ([close]-lb05)/(ub05-lb05)<={Fibonacci.Level(FibLevel.F02)}"; break;
                case ACT_05DAYHIGH: sql = $"(ub05>0) AND ([close]-lb05)/(ub05-lb05)>={Fibonacci.Level(FibLevel.F07)}"; break;
                case ACT_20DAYLOW: sql = $"(ub20>0) AND ([close]-lb20)/(ub20-lb20)<={Fibonacci.Level(FibLevel.F02)}"; break;
                case ACT_20DAYHIGH: sql = $"(ub20>0) AND ([close]-lb20)/(ub20-lb20)>={Fibonacci.Level(FibLevel.F07)}"; break;
                case ACT_HIGHDIVIDEND: sql = $"([close]>0) AND (NOT ISNULL(forward_dividend)) AND (forward_dividend/[close] > 0.03) AND exdividend_date>#{DateTime.Now.AddDays(-200):MM/dd/yyyy}#"; break;
                case ACT_20DAYHIGHRETURN: sql = "return20>2"; break;
                case ACT_ETFLIST: sql = $"industry_num={INTRADAY_INDUSTRY}"; break;
                case ACT_BUYBESTPERFORM: sql = "SELECT qyStocks.* FROM qyStocks INNER JOIN qyPerformBest ON qyStocks.stock = qyPerformBest.stock ORDER BY qyStocks.stock;"; break;
                case ACT_BUYGOODPERFORM: sql = "SELECT qyStocks.* FROM qyStocks INNER JOIN qyPerformGood ON qyStocks.stock = qyPerformGood.stock ORDER BY qyStocks.stock;"; break;
                case ACT_TRACKBUYSTRONG: sql = $"tracktype={TRACK_BUYSTRONG}"; break;
                case ACT_BUYNOTTRACKED: sql = "tracktype=0 AND ( (LEFT(ts_rating,1)='A' AND msn_rating>6) OR (ts_rating='B+' AND msn_rating>7) OR (ts_rating='B' AND msn_rating>8) OR (ts_rating='B-' AND msn_rating>9) )"; break;
                case ACT_BUYNARROWUP: sql = "high01>=76.4 AND level01>=50 AND bandrank01d<20 AND ( bandrank05d<10 OR bandrank20d<10 ) AND (bandrank05d+bandrank20d < 50) "; break;
                default: sql = $"action={screenType}"; break;
            }

            if (!sql.ToUpper().Contains("SELECT"))
            {
                if (!string.IsNullOrEmpty(sql))
                    sql = $" ({sql}) AND ";
                sql = $"SELECT * FROM qyStocks WHERE {sql}(tblStocks.industry_num>={INTRADAY_INDUSTRY}) ORDER BY stock;";
            }

            return sql;
        }

        public static void SetupQTPorts(ComboBox cboQTPorts) { }

        public static void SetupTrackTypes(ComboBox cboTrackType)
        {
            MTools.SetComboBox(cboTrackType);
            cboTrackType.Items.Clear();
            MTools.AddListItem(cboTrackType, "All", TRACK_ALL);
            MTools.AddListItem(cboTrackType, "Buy Strong", TRACK_BUYSTRONG);
            MTools.AddListItem(cboTrackType, "Buy Track", TRACK_BUY);
            MTools.AddListItem(cboTrackType, "Buy Daily", TRACK_BUYDAILY);
            MTools.AddListItem(cboTrackType, "Reference", TRACK_REFERENCE);
            MTools.AddListItem(cboTrackType, "Sell Strong", TRACK_SELLSTRONG);
            MTools.AddListItem(cboTrackType, "Sell Track", TRACK_SELL);
            MTools.AddListItem(cboTrackType, "Sell Daily", TRACK_SELLDAILY);
        }

        public static void SetupWatchTypes(ComboBox cboWatch)
        {
            MTools.AddListItem(cboWatch, "All", ACT_ALL);
            MTools.AddListItem(cboWatch, "ETF List", ACT_ETFLIST);
            MTools.AddListItem(cboWatch, "Watch Pad", ACT_WATCHPAD);
            MTools.AddListItem(cboWatch, "Buy Narrow Up", ACT_BUYNARROWUP);
            MTools.AddListItem(cboWatch, "Buy Narrow Correction", ACT_BUYNARROWCORRECTION);
            MTools.AddListItem(cboWatch, "Buy Signal", ACT_BUYSIGNAL);
            MTools.AddListItem(cboWatch, "Buy TrendUp", ACT_BUYTRENDUP);
            MTools.AddListItem(cboWatch, "Buy Tracking", ACT_BUYTRACKING);
            MTools.AddListItem(cboWatch, "Buy Stable", ACT_BUYSTABLE);
            MTools.AddListItem(cboWatch, "Buy Daily", ACT_BUYDAILY);
            MTools.AddListItem(cboWatch, "Buy Weekly", ACT_BUYWEEKLY);
            MTools.AddListItem(cboWatch, "Buy Turning", ACT_BUYTURNING);
            MTools.AddListItem(cboWatch, "Buy Tailing", ACT_BUYTAILING);
            MTools.AddListItem(cboWatch, "Buy Momentum", ACT_BUYMOMENTUM);
            MTools.AddListItem(cboWatch, "Buy Dip", ACT_BUYDIP);
            MTools.AddListItem(cboWatch, "Buy Bottom Breakup", ACT_BUYBOTTOMOUT);
            MTools.AddListItem(cboWatch, "Buy Breakup", ACT_BUYTOBREAKUP);
            MTools.AddListItem(cboWatch, "5-Day Low", ACT_05DAYLOW);
            MTools.AddListItem(cboWatch, "20-Day Low", ACT_20DAYLOW);
            MTools.AddListItem(cboWatch, "5-Day High", ACT_05DAYHIGH);
            MTools.AddListItem(cboWatch, "20-Day High", ACT_20DAYHIGH);
            MTools.AddListItem(cboWatch, "High Dividend", ACT_HIGHDIVIDEND);
            MTools.AddListItem(cboWatch, "Buy Not Tracked", ACT_BUYNOTTRACKED);
            MTools.AddListItem(cboWatch, "Buy BestPerform", ACT_BUYBESTPERFORM);
            MTools.AddListItem(cboWatch, "Buy GoodPerform", ACT_BUYGOODPERFORM);
        }

        private static void _addVal(SortedList<string, string> sl, FibLevel fib, float lb, float ub, string prefix)
        {
            string key = MTools.FmtQuote((decimal)Fibonacci.GetValueAtLevel(fib, lb, ub)).PadLeft(6, ' ');
            string val = $"{prefix} {Fibonacci.Level(fib):0.0%}:{key}";

            const float gap = 0.005f;
            foreach (string itemKey in sl.Keys)
            {
                float diff = (float.Parse(key) - float.Parse(itemKey)) * 2f
                           / (float.Parse(key) + float.Parse(itemKey));
                if (Math.Abs(diff) < gap)
                {
                    string itemVal = sl[itemKey];
                    sl.Remove(itemKey);
                    key = MTools.FmtQuote((decimal.Parse(key) + decimal.Parse(itemKey)) / 2).PadLeft(6, ' ');
                    sl.Add(key, $"{itemVal},{val}");
                    return;
                }
            }

            sl.Add(key, val);
        }

        public static void AddLevels(SortedList<string, string> sl, float lb, float ub, string prefix)
        {
            foreach (FibLevel fib in Fibonacci.LevelEnums)
                _addVal(sl, fib, lb, ub, prefix);
        }

        public static float ParsePriceLevelNumber(string val)
        {
            if (float.TryParse(val.Substring(0, 6), out float result)) return result;
            if (float.TryParse(val.Substring(0, 5), out result)) return result;
            return 0f;
        }

        private static void _setPriceBracket(SortedList<string, string> sl, float price)
        {
            string key1 = null, key2 = null;
            float lastVal = 0f;

            foreach (string key in sl.Keys)
            {
                float val = float.Parse(key);
                if (price <= val)
                {
                    key2 = key;
                    break;
                }
                key1 = key;
                lastVal = val;
            }

            float lastParsed = key2 is not null ? float.Parse(key2) : lastVal;
            if (key1 is not null)
                sl[key1] = (price == lastParsed ? "=" : "*") + sl[key1];
            if (key2 is not null)
                sl[key2] = (price == lastParsed ? "=" : "*") + sl[key2];
        }

        public static SortedList<string, string> GetIntraPriceLevels(QuoteSeries intraQuotes)
        {
            var ts = new TradingSystem();
            float lb = default, ub = default;

            var quotes = intraQuotes.Transform(TimeFrame.Min15);
            ts.SetQuotes(quotes);
            if (!ts.GetBandEnvelope(ref lb, ref ub, -2)) return null;

            var sl = new SortedList<string, string>();
            AddLevels(sl, lb, ub, "15-min");

            quotes = intraQuotes.Transform(TimeFrame.Min30);
            ts.SetQuotes(quotes);
            if (!ts.GetBandEnvelope(ref lb, ref ub, -2)) return null;
            AddLevels(sl, lb, ub, "30-min");

            quotes = intraQuotes.Transform(TimeFrame.Hour);
            ts.SetQuotes(quotes);
            if (!ts.GetBandEnvelope(ref lb, ref ub, -2)) return null;
            AddLevels(sl, lb, ub, "1-hour");

            _setPriceBracket(sl, intraQuotes.Last.C);
            return sl;
        }

        public static void SetupPriceLevels(ComboBox cbo, SortedList<float, PriceLevel> priceLevels)
        {
            MTools.SetComboBox(cbo);
            cbo.Items.Clear();
            if (priceLevels is null) return;

            foreach (var kv in priceLevels)
            {
                PriceLevel pl = kv.Value;
                string stars = new string(' ', 0);
                var sb = new System.Text.StringBuilder();
                for (int i = 0; i < pl.Weight; i++) sb.Append("* ");
                cbo.Items.Add($"{pl.AvgPrice:0.00} : {sb.ToString().Trim()}");
            }
        }

        public static void OpenLog()
        {
            g_Log = new SharedLog();
            if (g_Log.OpenDev(g_Config.GetString("Log", "LogDev"), true))
            {
                g_Log.SetMsgFmt(g_Config.GetString("Log", "LogFmt"));
                g_Log.SetTimeOptions("", g_Config.GetString("Log", "timefmt"), g_Config.GetString("Log", "datefmt"));
            }
            else
            {
                g_Log = null;
                throw new Exception("MBlash: Can't initialize log file.");
            }
        }

        [MTAThread()]
        public static void MainEntry(string iniPath, ref bool canceled)
        {
            if (!string.IsNullOrEmpty(iniPath))
            {
                var ini = new WinINI { FilePath = iniPath };
                if (ini.GetString("System", "StartAsServer") == "Yes")
                {
                    g_Mutex = new System.Threading.Mutex(false, "BLASH_SERVER_MUTEX");
                    if (!g_Mutex.WaitOne(0, false))
                    {
                        g_Mutex.Close();
                        g_Mutex = null;
                        canceled = true;
                        MessageBox.Show("Server is running");
                        return;
                    }
                }
            }

            var regKey = Registry.CurrentUser.OpenSubKey(@"SOFTWARE\Blash", false);
            string keyValue = string.IsNullOrEmpty(iniPath)
                ? (string)regKey.GetValue("IniFile", string.Empty)
                : iniPath;

            if (string.IsNullOrEmpty(keyValue) || !File.Exists(keyValue))
            {
                MessageBox.Show("Can't find config file.");
                return;
            }

            g_Config = new WinINI { FilePath = keyValue };

            SecurityXML.SetFilePath(g_Config.GetString("DATA", "SecurityXML"));

            keyValue = g_Config.GetValue<string>("System", "Recipients", "");
            if (!string.IsNullOrEmpty(keyValue))
            {
                g_Mail = new EMail();
                g_Mail.Recipients = keyValue;
                var mailKey = regKey.OpenSubKey("Mail", false);
                g_Mail.FromEmail = (string)mailKey.GetValue("Email", string.Empty);
                g_Mail.SetSMTP(
                    (string)mailKey.GetValue("ServerName"),
                    (int)mailKey.GetValue("ServerPort"),
                    (string)mailKey.GetValue("UserName"),
                    (string)mailKey.GetValue("Cookie", ""));
            }

            OpenLog();
            MasterDB.Connect();

            g_IntraFilePath = g_Config.GetString("Data", "IntraDay");
            if (!Directory.Exists(g_IntraFilePath))
                Directory.CreateDirectory(g_IntraFilePath);

            Markets.Initialize();
            Calendar = Markets.GetCalendar("USA");
            DataSites.Init();

            var lastDate = Calendar.MaxHistoryDate();
            MasterDB.DownloadThreshold = int.Parse(g_Config.GetString("Data", "DownloadThreshold"));
            MasterDB.SetDownloadDate(lastDate);

            if (Calendar.IsRegularTradingHour)
            {
                DpInteractiveBroker dp = (DpInteractiveBroker)DataSites.GetDataProvider(DataSite.IntractiveBroker);
                dp.Connect();
            }
            DataSites.GetDataProvider(DataSite.Yahoo).Connect();

            g_SplitTable = new SplitTable();
            g_DataJetDb = new DataJetDB();
            DataJetDB.Init(
                g_Config.GetString("Data", "DataPath"),
                g_Config.GetString("Data", "SecurityIntra"),
                g_Config.GetString("Data", "SecurityDaily"),
                g_Config.GetString("Data", "SecurityArchive"));

            try { g_ChartInterval = int.Parse(g_Config.GetString("System", "DefaultChartInterval")); } catch { }
            try { g_RadarInterval = int.Parse(g_Config.GetString("System", "DefaultRadarInterval")); } catch { }

            g_AlertMan = new AlertMan();
            PriceLevels.InitWeightMap(false);
            SecurityCache.LoadSyncList(g_Config.GetString("Data", "AutoSyncList"));
        }

        public static void OpenWindow(Form f, object parentWin)
        {
            if (!f.Visible)
            {
                if (parentWin is null)
                {
                    f.MdiParent = null;
                    f.Show();
                }
                else
                {
                    f.Show((IWin32Window)parentWin);
                }
            }
            if (f.WindowState == FormWindowState.Minimized)
                f.WindowState = FormWindowState.Normal;
            f.ShowInTaskbar = true;
            f.BringToFront();
            f.Activate();
        }

        private static Form _findStockWin(string stock, string winClass)
        {
            foreach (Form win in Application.OpenForms)
            {
                if (win.GetType().Name.ToUpper() == winClass.ToUpper() &&
                    ((IStockWin)win).StockName == stock)
                    return win;
            }
            return null;
        }

        public static Form OpenStockWin(string stock, string winType, bool floating = false)
        {
            bool newWin = false;
            Form win = _findStockWin(stock, winType);
            if (win is null)
            {
                win = winType.ToUpper() switch
                {
                    "FCHART" => new FChart(),
                    "FDATA" => new FData(),
                    "FINFO" => new FInfo(),
                    "FPRICELEVELS" => new FPriceLevels(),
                    "FORDER" => new FOrder(),
                    "FBIGCHART" => new FBigChart(),
                    _ => null
                };
                newWin = true;
            }
            else if (win.WindowState == FormWindowState.Minimized)
            {
                win.WindowState = FormWindowState.Normal;
            }

            if (floating)
            {
                win.ShowInTaskbar = true;
                win.MdiParent = null;
            }
            else
            {
                win.ShowInTaskbar = false;
                win.MdiParent = g_BlashWin;
                g_BlashWin.BringToFront();
            }

            if (newWin)
            {
                ((IStockWin)win).StockName = stock;
                win.Show();
            }
            win.BringToFront();
            return win;
        }

        public static void PopupStockMenu(string symbol, short index)
        {
            string url;
            switch (index)
            {
                case 0: OpenStockWin(symbol, "FChart", true); break;
                case 1: OpenStockWin(symbol, "FData", true); break;
                case 2: OpenStockWin(symbol, "FInfo", true); break;
                case 3: break;
                case 4:
                    My.MyProject.Forms.FPriceLevels.StockName = symbol;
                    OpenWindow(My.MyProject.Forms.FPriceLevels, null);
                    break;
                case 5: OpenStockWin(symbol, "FBigChart", true); break;
                case 6: break;
                case 7:
                    DataRow dr7 = MasterDB.GetSecurityProps(symbol);
                    My.MyProject.Forms.FSectorRadar.SectorNum = dr7.GetInt("industry_num");
                    OpenWindow(My.MyProject.Forms.FSectorRadar, null);
                    break;
                case 10:
                    url = string.Format(DpNasdaq.URL_AfterHoursQuotes, symbol);
                    MTools.OpenHtmInBrowser(url);
                    break;
                case 11:
                    url = $"http://moneycentral.msn.com/investor/invsub/analyst/earnest.asp?Page=EarningsSurprise&Symbol={symbol.ToUpper()}";
                    MTools.OpenHtmInBrowser(url);
                    break;
                case 13:
                    url = string.Format(DpYahoo.URL_Summary, symbol);
                    MTools.OpenHtmInBrowser(url);
                    break;
                case 14:
                    url = string.Format(DpYahoo.URL_Profile, symbol);
                    MTools.OpenHtmInBrowser(url);
                    break;
                case 15:
                    url = string.Format(DpYahoo.URL_Financials, symbol);
                    MTools.OpenHtmInBrowser(url);
                    break;
                case 16:
                    DataRow dr16 = MasterDB.GetSecurityData(symbol);
                    url = dr16.GetInt("industry_num") == INTRADAY_INDUSTRY
                        ? $"http://www.etfinvestmentoutlook.com/etf_holdings.php?s={symbol}"
                        : string.Format(DpYahoo.URL_Analysts, symbol);
                    MTools.OpenHtmInBrowser(url);
                    break;
                case 17:
                    url = string.Format(DpYahoo.URL_Community, symbol);
                    MTools.OpenHtmInBrowser(url);
                    break;
                case 18:
                    url = string.Format(DpYahoo.URL_Holders, symbol);
                    MTools.OpenHtmInBrowser(url);
                    break;
                case 19:
                    url = string.Format(DpYahoo.URL_Statistics, symbol);
                    MTools.OpenHtmInBrowser(url);
                    break;
                case 21:
                    url = $"http://www.google.com/finance?q={symbol.ToLower()}";
                    MTools.OpenHtmInBrowser(url);
                    break;
                case 22:
                    url = $"https://www.nasdaq.com/earnings/report/{symbol.ToLower()}";
                    MTools.OpenHtmInBrowser(url);
                    break;
                case 23:
                    My.MyProject.Forms.FOrder.StockName = symbol;
                    OpenWindow(My.MyProject.Forms.FOrder, null);
                    break;
                case 26:
                    url = string.Format(DpNasdaq.URL_PremarketQuotes, symbol);
                    MTools.OpenHtmInBrowser(url);
                    break;
                case 27:
                    url = $"http://caps.fool.com/Ticker/{symbol.ToUpper()}.aspx";
                    MTools.OpenHtmInBrowser(url);
                    break;
                case 28:
                    var netdata = new Blash.NetHTTP { EnableCookies = true, SyncMode = true, KeepLive = true };
                    url = netdata.OpenURL($"http://www.form4oracle.com/ticker?symbol={symbol.ToLower()}&search-type=ticker", false);
                    if (!string.IsNullOrEmpty(url))
                        MTools.OpenHtmInBrowser(url);
                    break;
                case 29:
                    if (g_ClientSession.Active)
                    {
                        if (!SyncQuotes(symbol))
                            MessageBox.Show("Quotes already updated");
                    }
                    else
                    {
                        MessageBox.Show("Can't reach BLASH server.");
                    }
                    break;
                case 30:
                    My.MyProject.Forms.FOption.SetData(symbol);
                    My.MyProject.Forms.FOption.Show();
                    break;
            }
        }

        public static bool SyncQuotes(string symbol)
        {
            DateTime minDate = default, maxDate = default;

            string secPath = DataJetDB.GetSecurityPath(symbol, false);
            DateTime dailyEnd = File.Exists(secPath) && DataJetDB.GetSecurityDateRange(symbol, false, ref minDate, ref maxDate) > 0
                ? maxDate : default;

            secPath = DataJetDB.GetSecurityPath(symbol, true);
            DateTime intraEnd = File.Exists(secPath) && DataJetDB.GetSecurityDateRange(symbol, true, ref minDate, ref maxDate) > 0
                ? maxDate : default;

            var sec = SecurityCache.Security(symbol);
            if (sec.IntraEnd == intraEnd && sec.DailyEnd == dailyEnd)
            {
                DataJetDB.RefreshLinks(symbol, true);
                return false;
            }

            g_ClientSession.Execute(Blash.SessionCommand.SyncQuotes, symbol, dailyEnd, intraEnd);
            return true;
        }

        static DateTime D4, D2, D0, D1, D3, DL;

        public static bool _getEarnDateColor(DateTime earnDate, ref Color foreColor, ref Color backColor)
        {
            if (D0 != DateTime.Now.Date)
            {
                D0 = DateTime.Now.Date;
                DL = Calendar.GetMaxDayBefore(D0 - TimeSpan.FromDays(1));
                D1 = Calendar.GetMinDayAfter(D0);
                D2 = Calendar.GetMinDayAfter(D0, 1U);
                D3 = Calendar.GetMinDayAfter(D0, 2U);
                D4 = Calendar.GetMinDayAfter(D0, 3U);
            }

            if (earnDate < DL || earnDate > D4) return false;

            if (earnDate == DL) { backColor = Color.Lime; foreColor = Color.Red; }
            else if (earnDate == D1) { backColor = Color.Red; foreColor = Color.Yellow; }
            else if (earnDate == D2) { backColor = Color.MediumPurple; foreColor = Color.Yellow; }
            else if (earnDate == D3) { backColor = Color.Purple; foreColor = Color.Yellow; }
            else { backColor = Color.LightPink; foreColor = Color.Yellow; }

            return true;
        }

        public static void SetItemEarnDateColor(ListViewItem item, DataRow row)
        {
            Color bcolor = default, fcolor = default;
            if (_getEarnDateColor((DateTime)MTools.GetItemValue(row["earndate"], Calendar.MinDate), ref fcolor, ref bcolor))
            {
                item.BackColor = bcolor;
                item.ForeColor = fcolor;
            }
        }

        public static void ExitProgram()
        {
            g_Log = null;
            g_SplitTable = null;
            g_AlertMan = null;
        }

        public static DateTime GetDbSig()
        {
            if (!DateTime.TryParse(g_Config.GetString("System", "DbSig"), out DateTime dbDate))
                dbDate = new FileInfo(MasterDB.DataSource).LastWriteTime;
            return dbDate;
        }

        public static void SetDbSig(DateTime dbDate = default)
        {
            if (dbDate == default) dbDate = DateTime.Now;
            g_Config.SetString("System", "DbSig", dbDate.ToString("MM/dd/yyyy HH:mm:ss"));
        }

        public static void UpdatePQKeys(string authKey, string cacheKey, string keyTimestamp)
        {
            bool updateRequired = true;
            if (DateTime.TryParse(g_Config.GetString("Data", "PQKeyTimestamp"), out DateTime stored))
                updateRequired = stored < DateTime.Parse(keyTimestamp);

            if (updateRequired)
            {
                g_Config.SetString("Data", "PQAuthKey", authKey);
                g_Config.SetString("Data", "PQCacheKey", cacheKey);
                g_Config.SetString("Data", "PQKeyTimestamp", keyTimestamp);
            }
        }

        public static float CalcPerform(float price, float basis, int shares, float realizedTotal, float realizedPnl, float dividend = 0f, float fees = 0f)
        {
            float unrealizedTotal = basis * shares;
            float unrealizedPnl = (price - basis) * shares;
            float gain = realizedPnl + unrealizedPnl;
            if (shares == 0) gain += dividend - fees;
            return gain * 100f / (realizedTotal + unrealizedTotal);
        }

        public static SingleQuote GetLastQuote(string symbol, bool realtime = false) => default;

        public static SortedList<float, PriceLevel> GetSecurityPriceLevels(DataRow dr, float percent = 0.005f, int factor = -1)
        {
            var pls = new PriceLevels();
            if (dr["lb20"] is DBNull || dr["ub20"] is DBNull || (decimal)dr["ub20"] <= (decimal)dr["lb20"])
            {
                pls.NumRange = 2;
                pls.SetLevel(0, TimeFrame.Week, (float)dr["lb05"], (float)dr["ub05"]);
                pls.SetLevel(1, TimeFrame.Day, (float)dr["lb01"], (float)dr["ub01"]);
            }
            else
            {
                pls.NumRange = 3;
                pls.SetLevel(0, TimeFrame.Month, (float)dr["lb20"], (float)dr["ub20"]);
                pls.SetLevel(1, TimeFrame.Week, (float)dr["lb05"], (float)dr["ub05"]);
                pls.SetLevel(2, TimeFrame.Day, (float)dr["lb01"], (float)dr["ub01"]);
            }
            return pls.GetLevels(percent, factor);
        }

        public static SortedList<float, PriceLevel> GetSecurityPriceLevels(Blash.Security sec, object lastObject, float percent = 0.005f, int factor = -1)
        {
            var pls = new PriceLevels();
            var ts = new TradingSystem();

            SingleQuote lastQuote = default;
            DateTime lastDate;
            if (lastObject is SingleQuote sq)
            {
                lastQuote = sq;
                lastDate = sec.Market.Calendar.MaxHistoryDate();
            }
            else
            {
                lastDate = (DateTime)lastObject;
            }

            var quotes = sec.GetCacheQuotes(TimeFrame.Day, default, lastDate)
                      ?? DataSites.LoadQuotes(sec.Symbol, TimeFrame.Day,
                             sec.Market.Calendar.GetMaxDayBefore(lastDate, 500U), lastDate, false, false);

            if (lastQuote is not null)
                quotes.AddQuote((SingleQuote)lastQuote.Clone());

            float lb = 0f, ub = 0f;

            // 21-day (month) band
            ts.SetQuotes(quotes.Transform((TimeFrameValue)21));
            if (ts.GetBandEnvelope(ref lb, ref ub))
            {
                pls.NumRange = 3;
                pls.SetLevel(0, TimeFrame.Month, lb, ub);
            }
            else
            {
                pls.NumRange = 2;
            }

            // 5-day (week) band
            ts.SetQuotes(quotes.Transform((TimeFrameValue)5));
            if (ts.GetBandEnvelope(ref lb, ref ub))
            {
                pls.SetLevel(pls.NumRange == 3 ? 1 : 0, TimeFrame.Week, lb, ub);
            }
            else
            {
                throw new Exception("No enough weekly data");
            }

            // 1-day band
            ts.SetQuotes(quotes);
            if (ts.GetBandEnvelope(ref lb, ref ub))
            {
                pls.SetLevel(pls.NumRange == 3 ? 2 : 1, TimeFrame.Day, lb, ub);
            }
            else
            {
                throw new Exception("No enough daily data");
            }

            return pls.GetLevels(percent, factor);
        }

        public static SortedList<float, PriceLevel> GetStockPriceLevels(string symbol, float percent = 0.005f, int factor = -1)
        {
            DataRow dr = MasterDB.GetSecurityProps(symbol);
            return GetSecurityPriceLevels(dr, percent, factor);
        }

        public static void UpdateIBToken(string newToken)
        {
            g_Config.SetString("IB", "Token", newToken);
            if (g_ClientSession.Active)
                g_ClientSession.Execute(Blash.SessionCommand.UpdateIBToken, newToken);
        }

        public static bool PrepareToSleep(ref string msg)
        {
            string names = g_Config.GetString("System", "CheckPrograms");
            if (!string.IsNullOrEmpty(names))
            {
                int count = InternetHost.CheckRunningPrograms(names.Split(","));
                if (count > 0)
                {
                    msg = $"There are still {count} programs running";
                    return false;
                }
            }

            names = g_Config.GetString("System", "AutoStopServices");
            if (!string.IsNullOrEmpty(names))
            {
                string[] services = names.Split(",");
                int count = InternetHost.StopServies(services);
                if (count != services.Length)
                {
                    msg = $"Only {count} of {services.Length} services stopped";
                    return false;
                }
            }

            return true;
        }

        public static DateTime GetMinIntraDownloadDate(DataSite site)
        {
            DateTime minDate = g_Config.GetValue<DateTime>("Data", "ArchiveCutoff", MasterDB.GetMinIntraDate(site));
            return Calendar.GetMinDayAfter(minDate.AddDays(1d));
        }

        public static void CreateMSDataFile(string symbol, short nFile, short unit)
        {
            var sec = SecurityCache.Security(symbol);
            var quotes = DataSites.LoadQuotes(symbol, TimeFrame.Day, sec.DailyBeg, sec.Market.Calendar.MaxHistoryDate(), false, false);
            for (int i = 0; i < quotes.Count; i++)
            {
                SingleQuote q = quotes[i];
                // FileSystem.PrintLine output removed — BoeingVIP retirement pending
            }
        }

        public static object GetStockProperty(string stock, string propKey, object defVal)
        {
            DataRow dr = MasterDB.GetSecurityProps(stock);
            if (dr is null) return defVal;
            return MTools.GetItemValue(dr[propKey], defVal);
        }
    }
}

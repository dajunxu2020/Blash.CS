using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Stock;
using System.Collections;
using System.Data;
using System.Data.OleDb;
using System.Diagnostics;
using System.Text.RegularExpressions;

namespace Blash
{
    static class MTest
    {

        public static void downloadOldQuotes(string symbol)
        {
            var sec = SecurityCache.Security(symbol);
            QuoteSeries quotes;
            DataProvider dp = new DpYahoo();
            quotes = dp.GetHistoryQuotes(symbol, false, sec.Market.Calendar.MinDate, DateTime.Parse("2001-07-01"));
            int count = DataSites.SaveQuotes(symbol, false, quotes);
            Console.WriteLine("downloaded {0} quotes for {1}", count, symbol);
        }

        public static void PrintKeysAndValues(SortedList myList)
        {
            Console.WriteLine("        -KEY-   -VALUE-");
            int i;
            var loopTo = myList.Count - 1;
            for (i = 0; i <= loopTo; i++)
                Console.WriteLine("     {0,-6}: {1}", myList.GetKey(i), myList.GetByIndex(i));
            Console.WriteLine();
        } // PrintKeysAndValues

        /* TODO ERROR: Skipped IfDirectiveTrivia
        #If 0 Then
        *//* TODO ERROR: Skipped DisabledTextTrivia
            Public Sub UpdatePortSymbols()
                Const defPort As String = "INTRALIST"
                Dim ports As Collection = g_QuoteTracker.GetPorts()
                Dim portID As String = ""
                For Each port As QtPortfolio In ports
                    If port.Name = defPort Then
                        portID = port.ID
                        Exit For
                    End If
                Next

                If portID = "" Then
                    Exit Sub
                End If

                g_QuoteTracker.ClearPortStocks(portID)

                g_QuoteTracker.EnumSymbols()

                Dim item As ListViewItem
                For Each item In g_BlashWin.lvwTrend.Items
                    g_QuoteTracker.AddSymbolToPort(portID, item.Text)
                Next
            End Sub
        *//* TODO ERROR: Skipped EndIfDirectiveTrivia
        #End If
        */
        /* TODO ERROR: Skipped IfDirectiveTrivia
        #If False Then
        *//* TODO ERROR: Skipped DisabledTextTrivia
            Private Sub _saveBarronRatings(ByVal Symbol As String, ByVal Rating As BarronRating)

                Dim ratingTable As Hashtable = Rating.RatingTable
                Dim BasePath As String = "D:\Data\Blash\DATA\Barrons\"
                Dim path As String
                path = BasePath + Symbol + ".txt"
                'Dim fs As FileStream = New FileStream(, FileMode.Create)
                Dim writer As StreamWriter = File.CreateText(path)
                Static Keys1() As String = New String() {
                        "GROWTH", "Market Growth LT", "Market Growth ST", "Relative Price Strength", "Growth Potential", "Earnings Momentum", "Earnings Surprise",
                        "VALUE", "Capital Structure", "P/E Analysis", "Price/Book Ratio", "Price/Cash Flow Ratio", "Price/Sales Ratio", "Market Value",
                        "PROFITABILITY", "Asset Utilization", "Capital Utilization", "Operating Margins", "Relative Margins", "Return on Equity", "Quality of Revenues",
                        "CASH FLOW", "Cash Flow Growth", "EBITDA Margin", "Debt/Cash Flow Ratio", "Interest Cov. Capacity", "Economic Value", "Retention Rate"}
                Static Keys2() As String = New String() {
                        "GROWTH", "Market Growth LT", "Market Growth ST", "Relative Price Strength", "Growth Potential", "Earnings Momentum", "Earnings Surprise",
                        "VALUE", "Capital Structure", "P/E Analysis", "Price/Book Ratio", "Price/Cash Flow Ratio", "Price/Sales Ratio", "Market Value",
                        "PROFITABILITY", "Asset Utilization", "Capital Utilization", "Operating Margins", "Relative Margins", "Return on Equity", "Quality of Revenues",
                        "CASH FLOW", "Cash Flow Growth", "EBITDA Margin", "Debt/Cash Flow Ratio", "Interest Cov. Capacity", "Yield Analysis - CF", "Dividend Yield"}
                Dim Keys() As String
                If ratingTable.ContainsKey("Economic Value") OrElse ratingTable.ContainsKey("Retention Rate") Then
                    Keys = Keys1
                Else
                    Keys = Keys2
                End If
                Dim lineText As String
                Dim printCount As Integer = 0
                For i As Integer = 0 To 27
                    lineText = Keys(i) + ":" + vbTab
                    If ratingTable.ContainsKey(Keys(i)) Then
                        lineText += ratingTable.Item(Keys(i))
                        printCount += 1
                    Else
                        lineText += "N/A"
                        writer.WriteLine(lineText)
                    End If
                Next
                writer.Close()

                If printCount <> ratingTable.Count Then
                    g_Log.WriteMsg(String.Format("{0} has different keys.", Symbol))
                End If

                path = BasePath + Symbol + ".xml"

                Dim fs As FileStream = New FileStream(path, FileMode.Create)
                Dim formatter As System.Runtime.Serialization.IFormatter = New System.Runtime.Serialization.Formatters.Soap.SoapFormatter
                formatter.Serialize(fs, Rating)
                fs.Close()

            End Sub
        *//* TODO ERROR: Skipped EndIfDirectiveTrivia
        #End If
        *//* TODO ERROR: Skipped IfDirectiveTrivia
        #If False Then
        *//* TODO ERROR: Skipped DisabledTextTrivia
            Private Function _downloadBarronRating(ByVal Symbol As String, ByVal dp As DpBarrons) As Boolean

                Dim rating As BarronRating
                rating = dp.GetInfo("RATING", Symbol)
                If rating.Grade = 0 Then
                    g_Log.WriteMsg(String.Format("{0} has NO ratings", Symbol))
                Else
        #If 0 Then
                    Dim dr As DataRow
                    dr = MasterDB.GetSecurityData(Symbol)
                    dr("bo_rating") = rating.Grade
                    dr("bo_date") = Now.Date
                    dr("bo_revdate") = Now.Date
                    MasterDB.UpdateFields(dr, New String() {"bo_rating", "bo_date", "bo_revdate"})
        #Else
                    Dim cmd As OleDbCommand = MasterDB.CreateCmd("UPDATE tblStockCompanies SET bo_rating=? WHERE stock_symbol=?;",
                                                                 New OleDbType() {OleDbType.Single, OleDbType.VarChar})
                    cmd.Parameters(0).Value = rating.Grade
                    cmd.Parameters(1).Value = Symbol
                    Dim exeCount As Integer = cmd.ExecuteNonQuery()
        #End If
                    Dim ratingCount As Integer = 0
                    If rating.RatingTable IsNot Nothing Then
                        ratingCount = rating.RatingTable.Count
                        _saveBarronRatings(Symbol, rating)
                    End If
                    If ratingCount <> 28 Then
                        g_Log.WriteMsg(String.Format("{0} has {1} ratings", Symbol, ratingCount))
                    End If
                End If

            End Function
        *//* TODO ERROR: Skipped EndIfDirectiveTrivia
        #End If
        */
        private static void _downloadQuotes(string symbol, DateTime begDate, DateTime endDate)
        {
            QuoteSeries quotes;
            quotes = DataSites.LoadQuotes(symbol, TimeFrame.Min1, begDate, endDate, false, true);

        }

        private static void _download()
        {
            Blash.Security sec;

            var Min_Date = DateTime.Now.AddYears(-2);
            Min_Date = Min_Date.AddDays(-1).Date;

            DataProvider dp = new DpYahoo();
            QuoteSeries quotes;

            string sql = "SELECT  * FROM tblStocks WHERE intrabeg >#" + Min_Date.ToString("MM/dd/yyyy") + "# AND dailybeg<intrabeg AND market_id = 0 ORDER BY stock;";

            var dt = MasterDB.GetDataTable(sql);
            DateTime begDate, endDate;
            string msg;
            bool lastBatch = false;
            int BatchMax = 120;

            foreach (DataRow dr in dt.Rows)
            {

                sec = SecurityCache.Security(Conversions.ToString(dr["stock"]));

                begDate = Conversions.ToDate(dr["dailybeg"]);
                if (begDate < Min_Date)
                {
                    begDate = Min_Date;
                }
                endDate = Conversions.ToDate(dr["intrabeg"]);
                endDate = endDate.AddDays(-1).Date;
                endDate = sec.Market.Calendar.GetMaxDayBefore(endDate);
                if ((endDate - begDate).TotalDays > BatchMax)
                {
                    begDate = endDate.AddDays(-BatchMax);
                    begDate = sec.Market.Calendar.GetMaxDayBefore(begDate);
                    lastBatch = false;
                }
                else
                {
                    lastBatch = true;
                }

                quotes = dp.GetHistoryQuotes(sec.Symbol, true, begDate, endDate);
                if (quotes is null)
                {
                    msg = string.Format("No quotes for {0} available from {1:MM/dd/yyyy} to {2:MM/dd/yyyy}", sec.Symbol, begDate, endDate);
                    Console.WriteLine(msg);
                }
                else
                {
                    msg = string.Format("Loaded {0} quotes for {1} from {2:MM/dd/yyyy} to {3:MM/dd/yyyy}", quotes.Count, sec.Symbol, quotes[0].T, quotes.Last.T);
                    Console.WriteLine(msg);
                    DataSites.SaveQuotes(sec.Symbol, true, quotes);
                    MBlash.g_Log.WriteMsg(msg);
                    if (lastBatch)
                    {
                        DataJetDB.SetWaps(sec.Symbol, "tblIntraday");
                        MBlash.g_Log.WriteMsg(string.Format("{0} done", sec.Symbol));
                    }
                }
            }

        }

        public static void ConvertXMLFile(string Symbol, string DataPath)
        {

            var sec = SecurityCache.Security(Symbol);

            var Dp = DataSites.GetDataProvider(DataSite.Yahoo);
            XmlMap map = (XmlMap)Dp.GetInfo("PROFILE", Symbol);


            var SecXml = new SecurityXML(Symbol);
            SecXml.RenameNode(Symbol, "Security");
            SecXml.RenameNode("BO_Grage", "BO_Grade");

            if (map is not null)
            {
                SecXml.AddNode("/Security", "Employee", "", AddMode.FirstChild);
            }

            SecXml.AddNode("/Security", "Symbol", "", AddMode.FirstChild);

            string tmpVal;
            if (map is not null)
            {
                tmpVal = Conversions.ToString(map.GetValue("Business", ""));
                if (tmpVal is not null && tmpVal.Length > 0)
                {
                    SecXml.AddNode("/Security", "Business", tmpVal, AddMode.FirstChild);
                }

                tmpVal = Conversions.ToString(map.GetValue("Contact/website", ""));
                if (tmpVal is not null && tmpVal.Length > 0)
                {
                    SecXml.AddNode("/Security", "Website", tmpVal, AddMode.FirstChild);
                }

                tmpVal = Conversions.ToString(map.GetValue("Employee", ""));
                if (tmpVal is not null && tmpVal.Length > 0)
                {
                    SecXml.SetValue("Employee", tmpVal);
                }
            }

            SecXml.AddNode("/Security", "Industry", sec.IndustryName, AddMode.FirstChild);
            SecXml.AddNode("/Security", "Name", sec.Name, AddMode.FirstChild);

            SecXml.SetValue("Symbol", Symbol, sec.DailyBeg);
            SecXml.Save(DataPath + @"\" + Symbol + ".xml");

        }


        public static void ConverOldXML()
        {

            string DataPath = @"V:\data\Blash\DATA\XML";

            var Dp = DataSites.GetDataProvider(DataSite.Barrons);
            // Dp.GetInfo("RATING", "BA")

            string[] filepath;
            filepath = Directory.GetFiles(DataPath, "*.xml");

            string symbol;
            int counter = 0;
            foreach (string p in filepath)
            {
                counter += 1;
                symbol = Path.GetFileNameWithoutExtension(p);
                ConvertXMLFile(symbol, DataPath);
                Console.WriteLine("{2:HH:mm:ss} converting {0} {1}", counter, symbol, DateTime.Now);
            }

        }


        private static string _getUnixTS()
        {
            var epoch = new DateTime(1970, 1, 1);
            long sec = (long)Math.Round((DateTime.UtcNow - epoch).TotalSeconds);
            return string.Format("{0:0}", sec);
        }

        private static void _getOptionData(string symbol)
        {
            var http = new Blash.NetHTTP();
            http.PostMode = false;

            // http.AddPostData("ticker", "MCP", 1)

            http.SyncMode = true;

            http.EnableCookies = true;
            http.UserAgent = "Mozilla/5.0 (Windows; U; Windows NT 5.1; en-US; rv:1.9) Gecko/2008052906 Firefox/3.0 (.NET CLR 3.5.30729)";
            http.Referer = "http://www.ivolatility.com/calc/calc.j?ticker=MCP";


            // 'http.AddCookie("__utma", "104693471.1980555613.1390200961.1390200961.1390200961.1", 16)
            // 'http.AddCookie("__utmb", "104693471.1.10.1390200961")
            // 'http.AddCookie("__utmc", "104693471")
            // 'http.AddCookie("__utmz", "104693471.1390200961.1.1.utmcsr=(direct)|utmccn=(direct)|utmcmd=(none)")
            // 'http.AddCookie("_bizo_bzid", "751cd1ce-6304-4b3d-9cc6-b5311e7ce9b6")
            // 'http.AddCookie("_bizo_cksm", "0828E9FE72FE8118")
            // 'http.AddCookie("_bizo_np_stats", "428=124,3528=213,217=352,155=528,")
            // ''http.AddCookie("CALCULATOR_DISCLAIMER_BASIC", "")
            // 'http.AddCookie("CurrentSection", "5")
            // 'http.AddCookie("__csref", "http://www.ivolatility.com/calc/?ticker=MCP")

            string retData;

            retData = http.OpenURL("http://www.ivolatility.com/calc/calc.j?ticker=MCP");


            if (http.Cookies.Count == 3)
            {
                http.AddCookies(http.Cookies);
            }


            http.AddCookie("CurrentSection", "5");
            http.AddCookie("CALCULATOR_DISCLAIMER_BASIC", "agree");


            var rex = new Regex(@"name=""tstore"" value=""(\d+)""");

            var m = rex.Match(retData);



            http.PostMode = true;
            http.AddPostData("tstore", m.Groups[1].Value, (ushort)6);
            http.AddPostData("agree.x", "30");
            http.AddPostData("agree.y", "9");
            http.AddPostData("disagree_url", "http://www.ivolatility.com/home.j");
            http.AddPostData("disclaimer__is__sent", "1");
            http.AddPostData("disclaimer_name", "CALCULATOR_DISCLAIMER_BASIC");

            http.Referer = "http://www.ivolatility.com/calc/calc.j?frm&ticker=MCP";


            retData = http.OpenURL("http://www.ivolatility.com/calc/calc.j?frm&ticker=MCP");


            string ts = _getUnixTS();

            string url;

            url = string.Format("http://www.ivolatility.com/calc/calc.j?ticker=MCP&op=1&R=0&x=2&y=11?{0}", ts);
            // http.Referer = url

            // retData = http.OpenURL(url)

            http.ClearData();

            http.PostMode = true;
            http.ContentType = "application/xml; charset=UTF-8";

            http.AjaxProvider = "com.iv.service.calculator.CalculatorAjaxProvider";

            http.AddPostData("action", "interpolate_interest_rate", (ushort)5);
            http.AddPostData("SID", "21511");
            http.AddPostData("currency", "USD");
            http.AddPostData("daysexp", "33");
            http.AddPostData("strike", "3");

            url = "http://www.ivolatility.com/calc/calc.j?frm&ticker=MCP";

            http.Referer = url;

            retData = http.OpenURL(url + "?" + _getUnixTS());
        }


        private static int _calcUnits(decimal percent)
        {
            return (int)Math.Round(Math.Floor((double)(percent * 100m) / 0.5d));
        }

        private static int _assignIndex = 0;

        private static void _printInfo(int Days, decimal percent, DateTime T, int units)
        {
            Debug.Print($"({_assignIndex}) {Days} days down {percent * 100m:0.00}% - {T:yyyy-MM-dd}: {units} units asssigned");
        }


        private static int _assignUnits(QuoteSeries quotes, int Index, int Days)
        {

            const int PercentThreashold = 2;

            decimal percent = 1m - (decimal)quotes[Index].C / (decimal)quotes[Index - 1].C;
            int intPercent = (int)Math.Round(100m * percent);
            int units = 0;
            if (Days == 1)
            {
                if (intPercent >= PercentThreashold)
                {
                    units = _calcUnits(percent);
                }
            }
            else if (Days == 2)
            {
                decimal prevPercent = 1 - (decimal)quotes[Index - 1].C / (decimal)quotes[Index - 2].C;
                int prevIntPercent = (int)Math.Round(100m * prevPercent);
                if (prevIntPercent >= PercentThreashold)
                {
                    units = _calcUnits(percent);
                    if (units == 0)
                    {
                        units = 1;
                    }
                }
                else
                {
                    percent = 1 - (decimal)quotes[Index].C / (decimal)quotes[Index - 2].C;
                    intPercent = (int)Math.Round(100m * percent);
                    if (intPercent >= PercentThreashold)
                    {
                        units = _calcUnits(percent);
                    }
                }
            }
            else
            {
                units = _calcUnits(percent);
                if (units < 2)
                {
                    units = 2;
                }

            }
            if (units > 0)
            {
                _assignIndex += 1;
                _printInfo(Days, percent, quotes[Index].T, units);
            }
            return units;
        }

        private static void _CalcQuoteStats(QuoteSeries quotes, int intYear)
        {
            _assignIndex = 0;
            var BegDate = new DateTime(intYear, 1, 1);
            var EndDate = new DateTime(intYear, 12, 31);
            var negs = new int[11];
            var p1 = new int[16];
            var p2 = new int[16];
            int totalUnits = 0;
            for (int i = 0, loopTo = quotes.Count - 1; i <= loopTo; i++)
            {
                if (quotes[i].T < BegDate || quotes[i].T > EndDate)
                {
                    continue;
                }
                Debug.Assert(i > 10); // otherwise load more leading data
                if (quotes[i].C <= quotes[i - 1].C)
                {
                    negs[0] += 1;
                    if (quotes[i - 1].C <= quotes[i - 2].C)
                    {
                        negs[1] += 1;
                        if (quotes[i - 2].C <= quotes[i - 3].C)
                        {
                            negs[2] += 1;
                            if (quotes[i - 3].C <= quotes[i - 4].C)
                            {
                                negs[3] += 1;
                                if (quotes[i - 4].C <= quotes[i - 5].C)
                                {
                                    negs[4] += 1;
                                    if (i > 5)
                                    {
                                        if (quotes[i - 5].C <= quotes[i - 6].C)
                                        {
                                            negs[5] += 1;
                                            if (quotes[i - 6].C <= quotes[i - 7].C)
                                            {
                                                negs[6] += 1;
                                                if (quotes[i - 7].C <= quotes[i - 8].C)
                                                {
                                                    negs[7] += 1;
                                                    if (i > 8)
                                                    {
                                                        if (quotes[i - 8].C <= quotes[i - 9].C)
                                                        {
                                                            negs[8] += 1;
                                                            totalUnits += _assignUnits(quotes, i, 9);
                                                        }
                                                        else
                                                        {
                                                            totalUnits += _assignUnits(quotes, i, 8);
                                                        }
                                                    }
                                                }
                                                else
                                                {
                                                    totalUnits += _assignUnits(quotes, i, 7);
                                                }
                                            }
                                            else
                                            {
                                                totalUnits += _assignUnits(quotes, i, 6);
                                            }
                                        }
                                        else
                                        {
                                            totalUnits += _assignUnits(quotes, i, 5);
                                        }
                                    }
                                }
                                else
                                {
                                    totalUnits += _assignUnits(quotes, i, 4);
                                }
                            }
                            else
                            {
                                totalUnits += _assignUnits(quotes, i, 3);
                            }
                        }
                        else
                        {
                            int downPercent = 100 - (int)(100 * quotes[i].C / quotes[i - 2].C);
                            p2[downPercent] += 1;
                            totalUnits += _assignUnits(quotes, i, 2);
                        }
                    }
                    else
                    {
                        int downPercent = 100 - (int)(100 * quotes[i].C / quotes[i - 1].C);
                        p1[downPercent] += 1;
                        totalUnits += _assignUnits(quotes, i, 1);
                    }
                }
            }

            Debug.Print($"Total units assigned = {totalUnits}");

            Debug.Print($"Total number of Quotes = {quotes.Count}");
            for (int i = 0; i <= 9; i++)
                Debug.Print($"Down consecutive days, {i + 1} , {negs[i]}");

            for (int i = 0; i <= 15; i++)
                Debug.Print($"1 Day Percentage Down, [{i}], {p1[i]}");

            for (int i = 0; i <= 15; i++)
                Debug.Print($"2 Day Percentage Down, [{i}], {p2[i]}");

        }


        private static void _CalcQuoteStatsCopy(QuoteSeries quotes, DateTime BegDate, DateTime EndDate)
        {
            var negs = new int[11];
            var p1 = new int[16];
            var p2 = new int[16];
            int totalUnits = 0;
            for (int i = 0, loopTo = quotes.Count - 1; i <= loopTo; i++)
            {
                if (quotes[i].T < BegDate || quotes[i].T > EndDate)
                {
                    continue;
                }
                if (quotes[i].C <= quotes[i - 1].C)
                {
                    negs[0] += 1;
                    if (i > 1)
                    {
                        if (quotes[i - 1].C <= quotes[i - 2].C)
                        {
                            negs[1] += 1;
                            if (i > 2)
                            {
                                if (quotes[i - 2].C <= quotes[i - 3].C)
                                {
                                    negs[2] += 1;
                                    if (i > 3)
                                    {
                                        if (quotes[i - 3].C <= quotes[i - 4].C)
                                        {
                                            negs[3] += 1;
                                            if (i > 4)
                                            {
                                                if (quotes[i - 4].C <= quotes[i - 5].C)
                                                {
                                                    negs[4] += 1;
                                                    if (i > 5)
                                                    {
                                                        if (quotes[i - 5].C <= quotes[i - 6].C)
                                                        {
                                                            negs[5] += 1;
                                                            if (i > 6)
                                                            {
                                                                if (quotes[i - 6].C <= quotes[i - 7].C)
                                                                {
                                                                    negs[6] += 1;
                                                                    if (i > 7)
                                                                    {
                                                                        if (quotes[i - 7].C <= quotes[i - 8].C)
                                                                        {
                                                                            negs[7] += 1;
                                                                            if (i > 8)
                                                                            {
                                                                                if (quotes[i - 8].C <= quotes[i - 9].C)
                                                                                {
                                                                                    negs[8] += 1;
                                                                                    totalUnits += _assignUnits(quotes, i, 9);
                                                                                }
                                                                                else
                                                                                {
                                                                                    totalUnits += _assignUnits(quotes, i, 8);
                                                                                }
                                                                            }
                                                                        }
                                                                        else
                                                                        {
                                                                            totalUnits += _assignUnits(quotes, i, 7);
                                                                        }
                                                                    }
                                                                }
                                                                else
                                                                {
                                                                    totalUnits += _assignUnits(quotes, i, 6);
                                                                }
                                                            }
                                                        }
                                                        else
                                                        {
                                                            totalUnits += _assignUnits(quotes, i, 5);
                                                        }
                                                    }
                                                }
                                                else
                                                {
                                                    totalUnits += _assignUnits(quotes, i, 4);
                                                }
                                            }
                                        }
                                        else
                                        {
                                            totalUnits += _assignUnits(quotes, i, 3);
                                        }
                                    }
                                }
                                else
                                {
                                    int downPercent = 100 - (int)(100 * quotes[i].C / quotes[i - 2].C);
                                    p2[downPercent] += 1;
                                    totalUnits += _assignUnits(quotes, i, 2);
                                }
                            }
                        }
                        else
                        {
                            int downPercent = 100 - (int)(100 * quotes[i].C / quotes[i - 1].C);
                            p1[downPercent] += 1;
                            totalUnits += _assignUnits(quotes, i, 1);
                        }
                    }
                }
            }

            Debug.Print($"Total number of Quotes = {quotes.Count}");
            for (int i = 0; i <= 9; i++)
                Debug.Print($"Down consecutive days, {i + 1} , {negs[i]}");

            for (int i = 0; i <= 15; i++)
                Debug.Print($"1 Day Percentage Down, [{i}], {p1[i]}");

            for (int i = 0; i <= 15; i++)
                Debug.Print($"2 Day Percentage Down, [{i}], {p2[i]}");

        }


        public static void Test()
        {


            /* TODO ERROR: Skipped IfDirectiveTrivia
            #If False Then
            *//* TODO ERROR: Skipped DisabledTextTrivia
                    Dim dp As DataProvider = DataSites.GetDataProvider(DataSite.Yahoo)

                    dp.Connect() 

                    Dim quotes As QuoteSeries = dp.GetHistoryQuotes("SPY", False, #10/1/1999#, #10/24/2025#)
                    '_CalcQuoteStats(quotes, 2001)

                    Dim spy As Spider = New Spider("SPY")
                    spy.Backtest(quotes, 2025)

            *//* TODO ERROR: Skipped EndIfDirectiveTrivia
            #End If
            */        // = dp.GetInfo("STATS", Nothing, "industries", "https://finance.yahoo.com/industries/financial")
                      // Dim xm As XmlMap = dp.GetInfo("ANALYSTS", "BA")
                      // = dp.GetInfo("STATS", "/industry/Business_Software_Services", "stock")
                      // xm = dp.GetInfo("STATS", Nothing, "sectors")
                      // Dim xf As XmlFile = dp.GetInfo("EARNDATE", Nothing, Now.Date)
                      // Dim nodes As Xml.XmlNodeList = xf.XmlDoc.SelectNodes("/ER/Items/Item")

            // Dim stats As StockStatistics = dp.GetInfo("KEYSTATS", "BA")

            // Dim quote As SingleQuote = dp.GetInfo("QUOTE", "BA")

            // If Not quote.IsValid() Then
            // Exit Sub
            // End If

            // Dim dp As DataProvider = DataSites.GetDataProvider(DataSite.Google)

            // dp = DataSites.GetDataProvider(DataSite.Yahoo)
            // Dim quotes As QuoteSeries = dp.GetHistoryQuotes("SPY", False, Now.Date, Now.Date)

            // Dim ib As IBClient = New IBClient()
            // ib.Connect("192.168.1.12", 7496, 0)

            // Dim msgThread As Thread = ib.CreateThread()
            // msgThread.IsBackground = True
            // If (ib.ServerVersion() > 0) Then Call msgThread.Start()

            // ib.WaitForConnection(5)

            // Dim quotes As QuoteSeries = ib.GetIntraQuotes("BA", #3/2/2018#, #3/2/2018#)

            // For Each q As SingleQuote In quotes
            // Debug.Print(q.T.ToString() + " " + q.V.ToString())
            // Next

            // Dim v As JsonValue = JsonReader.ParseFile("D: \Projects\Blash.2015\test\jfile.json")


            // If v.Type = JsonValueType.Object Then

            // Dim obj As JsonObject = v

            // For Each key As String In obj.Keys()
            // Debug.Print(key)
            // Dim child As JsonObject = obj(key)
            // For Each k As String In child.Keys
            // Debug.Print(k)
            // Next
            // Next


            // End If

            /* TODO ERROR: Skipped IfDirectiveTrivia
            #If True Then
            */
            _archiveData();
            /* TODO ERROR: Skipped EndIfDirectiveTrivia
            #End If
            *//* TODO ERROR: Skipped IfDirectiveTrivia
            #If 0 Then
            *//* TODO ERROR: Skipped DisabledTextTrivia
                    Dim t As Date = DataProvider.UnixTimestampToDate("1613158930")
                    Debug.Print($"{t:MM/dd/yyyy hh:mm:ss} - 02-12 11:42:16")

            *//* TODO ERROR: Skipped EndIfDirectiveTrivia
            #End If
            */

            // Dim dp As DataProvider = DataSites.GetDataProvider(DataSite.Yahoo)
            // Dim quotes As QuoteSeries = dp.GetHistoryQuotes("AG", False, #1/1/2017#, #2/13/2018#)
            // 'Dim xf As XmlFile = New XmlFile("ER")
            // 'xf.AddNode("/ER", "Items")
            // 'dp.GetInfo("EARNDATE", Nothing, Now.Date, xf)

            // Dim ta As New TechAnalyzer
            // ta.SetQuotes(quotes)
            // ta.UpdateQuotesTAData()


            // Dim bars As MACDBars = ta.GetMACDBars()

            // Dim maxval As Single = bars.GetMaxEnergy()


            return;

            // Dim dp As DataProvider = DataSites.GetDataProvider(DataSite.BigChart)
            // Dim quotes As QuoteSeries = dp.GetHistoryQuotes("BA", False, #5/3/2010#, #5/5/2010#)
            // dp.GetInfo("OPTION", "BA")
            // TestDownloadBoeingVip()
            // MasterDB.UpdateSecurityWeekly("BA")
            // Dim dp As DataProvider = DataSites.GetDataProvider(DataSite.Yahoo)
            // dp.GetInfo("STATS", "310", "stocks")

            // #If 1 Then
            // dp = DataSites.GetDataProvider(DataSite.Yahoo)
            // Dim quotes As QuoteSeries = dp.GetHistoryQuotes("ANF", False, Now.Date.AddDays(-381), Now.Date)
            // Dim ta As TechAnalyzer = New TechAnalyzer
            // ta.SetQuotes(quotes)
            // 'Dim ema As Single = ta.EMA(10, quotes.Count - 1)
            // Dim signal As Single = 0
            // Dim macd As Single = ta.MACD(12, 26, 9, signal)

            // Dim rsi As Single = ta.RSI(14)
            // Dim rsi1 As Single = ta.RSI_EMA(10)
            // #End If

            // _getOptionData("BA")
            // Dim dpi As DpIVolatility = New DpIVolatility
            // dpi.Login()
            // dpi.GetInfo("Option", "MCP", 4.5, 3)
            // dpi.GetInfo("Option", "POT", 36, 33)
            // dpi.GetInfo("Option", "BA", 140, 130)

            // FOption.Show()

            // dp = DataSites.GetDataProvider(DataSite.IntractiveBroker)
            // Dim ib As IBConnection = GetIbConnect()
            // ib.Attach(twsIB)
            // ib.Connect(0, "127.0.0.1", 7496)
            // Dim quotes As QuoteSeries = ib.ReqIntraQuotes("UCO", #4/8/2015#, #4/8/2015#, 1, True)

            // If quotes.Count > 0 Then
            // Debug.Print(quotes.Count)
            // End If


        }

        public static void _archiveData()
        {
            Blash.Security sec;

            // Dim archiveYear As Integer = 2014
            // Dim cutoffDate As Date = New Date(2018, 12, 31)

            // Dim archiveYear As Integer = 2019
            // Dim cutoffDate As Date = New Date(2022, 12, 31)

            int archiveYear = 2023;
            var cutoffDate = new DateTime(2025, 12, 31);


            /* TODO ERROR: Skipped IfDirectiveTrivia
            #If 0 Then
            *//* TODO ERROR: Skipped DisabledTextTrivia
                    sec = SecurityCache.Security("A")
                    DataJetDB.Archive(sec, archiveYear, cutoffDate, False)

            *//* TODO ERROR: Skipped ElseDirectiveTrivia
            #Else
            */        // reloadownding intraday data between 04/01/2008 and 12/31/2008
                      // SELECT  * FROM tblStocks WHERE intrabeg >= #04/01/2008# AND dailybeg <= #12/31/2008# AND  dailybeg<intrabeg AND market_id = 0

            // Dim sql As String = "SELECT * FROM tblStocks WHERE intrabeg <= #12/31/2018# AND market_id = 0 ORDER BY stock;"
            // Dim sql As String = $"SELECT * FROM tblStocks WHERE intrabeg>#12/31/2018# AND intrabeg<=#{cutoffDate:MM/dd/yyyy}# AND market_id = 0 ORDER BY stock;"
            string sql = $"SELECT * FROM tblStocks WHERE intrabeg<=#{cutoffDate:MM/dd/yyyy}# AND market_id = 0 ORDER BY stock;";
            var dt = MasterDB.GetDataTable(sql);

            foreach (DataRow dr in dt.Rows)
            {

                string msg = string.Format("***Archiving '{0}'...", dr["stock"]);

                MBlash.g_Log.WriteMsg(msg);

                Console.WriteLine("{0:MM/dd HH:mm:ss} {1}", DateTime.Now, msg);

                sec = SecurityCache.Security(Conversions.ToString(dr["stock"]));

                DataJetDB.Archive(sec, archiveYear, cutoffDate, false);

            }

            /* TODO ERROR: Skipped EndIfDirectiveTrivia
            #End If
            */
        }

        public static void TestDownloadBoeingVip()
        {
            var vip = new BoeingVIP();
            vip.Login("Boeing Company VIP", "", "");

            // vip.GetFundQuotes("Lifecycle Retirement Fund", #11/1/2007#, #11/1/2009#)
            vip.GetFundQuotes("S&P 500 Index Fund", DateTime.Parse("2008-11-01"), DateTime.Parse("2009-11-01"));
            // vip.GetFundQuotes("VIP Stable Value Fund", #11/1/2007#, #11/1/2009#)

            var dt = MasterDB.GetDataTable("SELECT * FROM tblBoeingFunds ORDER BY fund_id;");

            foreach (DataRow dr in dt.Rows)
                // MasterDB.AddBoeingVipSecurity(vip, "Lifecycle Retirement Fund", "VIP30", 30, #11/1/2007#)
                MasterDB.AddBoeingVipSecurity(vip, Conversions.ToString(dr["fund_name"]), Conversions.ToString(dr["symbol"]), Conversions.ToInteger(dr["fund_id"]), DateTime.Parse("2007-11-01"));
            // MasterDB.AddBoeingVipSecurity(vip, "VIP Stable Value Fund", "VIP30", 30, #11/1/2007#)

        }


        /* TODO ERROR: Skipped IfDirectiveTrivia
        #If 0 Then
        *//* TODO ERROR: Skipped DisabledTextTrivia
            Public Sub TestQT()
                MasterDB.CollectingData = True
                Dim dp As DataProvider = g_QuoteTracker
                Dim qs As QuoteSeries = dp.GetHistoryQuotes("DIG", TimeFrame.Min1, #12/23/2008#, #12/24/2008#)
                If qs IsNot Nothing Then
                    Console.WriteLine("{0} {1} {2:MM/dd/yy hh:mm:ss} {3:0.00}", "DIG", qs.Count, qs.Last.T, qs.Last.C)
                Else
                    Console.WriteLine("{0} {1}", "DIG", 0)
                End If
            End Sub
        *//* TODO ERROR: Skipped EndIfDirectiveTrivia
        #End If
        */
        public static void CreateMarketDatesTable()
        {
            var dt = MasterDB.GetDataTable("SELECT * FROM tblMarketDates_PRC ORDER BY dateint;");
            int num = 10001;
            OleDbCommand Cmd;
            foreach (DataRow dr in dt.Rows)
            {
                Cmd = (OleDbCommand)MasterDB.CreateCmd("UPDATE tblMarketDates_PRC SET [date]=?,[number]=? WHERE dateint=?;");
                Cmd.Parameters.Add("@0", OleDbType.Date).Value = MarketCalendar.IntToDate(Conversions.ToInteger(dr["dateint"]));
                Cmd.Parameters.Add("@1", OleDbType.Integer).Value = num;
                Cmd.Parameters.Add("@2", OleDbType.Integer).Value = Conversions.ToInteger(dr["dateint"]);
                Cmd.ExecuteNonQuery();
                num += 1;
            }
        }

        public static void AddChinaSecurityTest()
        {
            string symbol = "SH510180";
            bool isMarketIndex = false;
            int id = 31112;
            int multiplier = 10;
            // Dim begDate As Date = #2/23/2005#
            var begDate = DateTime.Parse("2006-05-15");

            AddChinaSecurity(symbol, isMarketIndex, id, multiplier, begDate);
            DownloadChinaSecurity(symbol, multiplier);
        }

        public static void AddChinaSecurity(string symbol, bool IsMarketIndex, int Id, int multiplier, DateTime begDate)
        {
            var dr = MasterDB.GetSecurityProps(symbol);
            if (dr is not null)
            {
                return;
            }

            MasterDB.AddSecurity(symbol, 0, Conversions.ToInteger(Interaction.IIf(IsMarketIndex, 10, 80)), Id, begDate, DataSite.Sina);

            MasterDB.UpdateSecurityDaily(symbol, false);
        }

        public static void DownloadChinaSecurity(string symbol, int multiplier)
        {

            var sec = SecurityCache.Security(symbol);
            QuoteSeries quotes;
            var dp = DataSites.GetDataProvider(DataSite.Sina);
            var endDate = sec.Market.Calendar.MaxHistoryDate();
            DateTime begDate;

            // download daily quotes
            begDate = sec.Market.Calendar.GetMinDayAfter(sec.DailyEnd.AddDays(1d));
            quotes = DataSites.LoadQuotes(symbol, TimeFrame.Day, begDate, endDate, false, true);
            if (quotes is not null && quotes.Count > 0)
            {
                DataSites.SaveQuotes(symbol, false, quotes);
            }

            // download intra quotes
            if (sec.IndustryID == (int)MBlash.INTRADAY_INDUSTRY)
            {
                begDate = sec.Market.Calendar.GetMinDayAfter(sec.IntraEnd.AddDays(1d));
                if (begDate < sec.DailyBeg)
                {
                    begDate = sec.DailyBeg;
                }
                quotes = DataSites.LoadQuotes(symbol, TimeFrame.Min1, begDate, endDate, false, true);
                int count = DataSites.SaveQuotes(symbol, true, quotes);
            }
            MasterDB.UpdateSecurityDaily(symbol, sec.IndustryID == (int)MBlash.INTRADAY_INDUSTRY);

        }


        // return false - continue updating the rest fields
        // return true  - no more updating to perform

        public static bool UpdateTest(Blash.Security sec, DataRow dr, ref string[] fn)
        {

            return false;

        }

    }
}
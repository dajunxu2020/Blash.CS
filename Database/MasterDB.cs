using Stock;
using System.Data;
using System.Data.Common;
using System.Data.OleDb;
using System.Diagnostics;
using System.Xml;
using WPSNET.Common;

namespace Blash
{
    public class MasterDB
    {
        public static bool CollectingData = false;
        public static DateTime LastUpdatedDate;
        public static int DownloadThreshold = 5;
        public static bool AutoDownloadCanceled = false;

        private static OleDbConnection m_DBConn;
        private static DataTable m_SecurityTable;
        private static OleDbDataAdapter m_SecurityTableDA;
        private static Dictionary<string, (OleDbType type, int size)> m_FieldTypes = new();
        private static DataFile m_DataFile = new DataFile();
        private static string m_DataSource = "";

        private const string CONNECT_STR = "Provider=Microsoft.Jet.OLEDB.4.0;Mode=ReadWrite;File Name=";

        private static void _setFieldTypes()
        {
            var cb = new OleDbCommandBuilder(m_SecurityTableDA);
            var updateCommand = cb.GetUpdateCommand();
            try
            {
                foreach (OleDbParameter par in updateCommand.Parameters)
                {
                    string key = par.SourceColumn.ToLower();
                    if (!m_FieldTypes.ContainsKey(key))
                        m_FieldTypes[key] = (par.OleDbType, par.Size);
                }
            }
            catch { }
            cb.Dispose();
        }

        private static void _addFields(ref string[] fieldNames, params string[] names)
        {
            int oldLen = fieldNames.Length;
            Array.Resize(ref fieldNames, oldLen + names.Length);
            for (int i = 0; i < names.Length; i++)
                fieldNames[i + oldLen] = names[i];
        }

        public static int UpdateFields(DataRow dr, params string[] fieldNames)
        {
            string sql = "";
            for (int i = 0; i < fieldNames.Length; i++)
                sql += i < fieldNames.Length - 1 ? $"[{fieldNames[i]}]=?," : $"[{fieldNames[i]}]=? ";

            if (dr is null)
            {
                sql = $"UPDATE tblStocks SET {sql}WHERE id=?";
            }
            else
            {
                sql = $"UPDATE tblStocks SET {sql}WHERE id={dr["id"]}";
                if ((int)dr["id"] >= MBlash.SECURITY_INDEX)
                {
                    var cmd = (OleDbCommand)CreateCmd(sql);
                    for (int i = 0; i < fieldNames.Length; i++)
                    {
                        var ft = m_FieldTypes[fieldNames[i].ToLower()];
                        if (ft.size == 0)
                            cmd.Parameters.Add(fieldNames[i], ft.type).Value = dr[fieldNames[i]];
                        else
                            cmd.Parameters.Add(fieldNames[i], ft.type, ft.size).Value = dr[fieldNames[i]];
                    }
                    return cmd.ExecuteNonQuery();
                }
            }

            m_SecurityTableDA.UpdateCommand = (OleDbCommand)CreateCmd(sql);
            for (int i = 0; i < fieldNames.Length; i++)
            {
                var ft = m_FieldTypes[fieldNames[i].ToLower()];
                if (ft.size == 0)
                    m_SecurityTableDA.UpdateCommand.Parameters.Add(fieldNames[i], ft.type).SourceColumn = fieldNames[i];
                else
                    m_SecurityTableDA.UpdateCommand.Parameters.Add(fieldNames[i], ft.type, ft.size).SourceColumn = fieldNames[i];
            }

            if (dr is null)
            {
                m_SecurityTableDA.UpdateCommand.Parameters.Add("id", OleDbType.SmallInt).SourceColumn = "id";
                return m_SecurityTableDA.Update(m_SecurityTable);
            }
            return m_SecurityTableDA.Update(new DataRow[] { dr });
        }

        public static string DataSource => m_DataSource;

        public static void RefreshTable()
        {
            m_SecurityTable.Clear();
            m_SecurityTableDA.Fill(m_SecurityTable);
        }

        public static void Connect()
        {
            m_DBConn = new OleDbConnection();
            m_DBConn.ConnectionString = CONNECT_STR + MBlash.g_Config.GetString("System", "DB");
            m_DBConn.Open();
            m_DataSource = m_DBConn.DataSource;
            m_SecurityTable = new DataTable();
            m_SecurityTableDA = new OleDbDataAdapter(
                $"SELECT * FROM tblStocks WHERE id < 30000 AND industry_num>={MBlash.INTRADAY_INDUSTRY} ORDER BY stock;",
                m_DBConn);
            m_SecurityTableDA.MissingSchemaAction = MissingSchemaAction.AddWithKey;
            m_SecurityTableDA.Fill(m_SecurityTable);
            _setFieldTypes();
        }

        public static OleDbCommandBuilder CreateCmdBuilder(OleDbDataAdapter da)
        {
            var cb = new OleDbCommandBuilder(da) { QuotePrefix = "[", QuoteSuffix = "]" };
            return cb;
        }

        public static void Disconnect()
        {
            m_SecurityTableDA.Dispose();
            m_SecurityTable.Dispose();
            m_DBConn.Dispose();
        }

        public static DataTable GetDataTable(string sql)
        {
            DataTable dt = null;
            try
            {
                var cmd = (OleDbCommand)CreateCmd(sql);
                dt = GetDataTable(cmd);
                cmd.Dispose();
            }
            catch (Exception ex) { Debug.Print(ex.Message); }
            return dt;
        }

        public static DataTable GetDataTable(DbCommand cmd)
        {
            var dt = new DataTable();
            var da = new OleDbDataAdapter((OleDbCommand)cmd);
            da.Fill(dt);
            da.Dispose();
            return dt;
        }

        private static DataRow _getDataRowFromTable(DataTable dt) =>
            dt is null || dt.Rows.Count == 0 ? null : dt.Rows[0];

        public static DataRow GetDataRow(string sql) => _getDataRowFromTable(GetDataTable(sql));
        public static DataRow GetDataRow(DbCommand cmd) => _getDataRowFromTable(GetDataTable(cmd));

        public static DataAdapter GetDataAdaptor(string sql) => GetDataAdaptor((OleDbCommand)CreateCmd(sql));
        public static DataAdapter GetDataAdaptor(DbCommand cmd) => new OleDbDataAdapter((OleDbCommand)cmd);

        public static DbCommand CreateCmd(string sql, params OleDbType[] paramTypes)
        {
            var cmd = new OleDbCommand { Connection = m_DBConn, CommandType = CommandType.Text, CommandText = sql };
            for (int i = 0; i < paramTypes.Length; i++)
                cmd.Parameters.Add($"@{i}", paramTypes[i]);
            return cmd;
        }

        public static DataRow GetSecurityProps(string symbol)
        {
            string q = symbol.Quote1();
            string[] sqls =
            {
                $"SELECT * FROM qyStocks WHERE stock={q}",
                $"SELECT * FROM qyStocksPRC WHERE stock={q}",
                $"SELECT * FROM qyStocksOther WHERE stock={q}",
                $"SELECT * FROM qyStocksBoeingVIP WHERE stock={q}"
            };
            foreach (string s in sqls)
            {
                var dt = GetDataTable((OleDbCommand)CreateCmd(s));
                if (dt.Rows.Count > 0) return dt.Rows[0];
            }
            return null;
        }

        public static DataRow GetSecurityData(int symbolID) =>
            symbolID < MBlash.SECURITY_INDEX
                ? m_SecurityTable.Rows.Find(symbolID)
                : GetDataRow($"SELECT * FROM tblStocks WHERE id={symbolID}");

        public static DataRow GetSecurityData(string symbol)
        {
            var rows = m_SecurityTable.Select($"stock={symbol.Trim().ToUpper().Quote1()}");
            return rows.Length == 1
                ? rows[0]
                : GetDataRow($"SELECT * FROM tblStocks WHERE stock={symbol.Quote1()}");
        }

        public static void UpdateDaily()
        {
            RefreshTable();
            ProgressMonitor.Create("Updating stats", new WaitCallback(_updateDaily));
        }

        private static void _updateDaily(object state)
        {
            var pa = (ProgressMonArg)state;
            pa.ProgressMon.Abortable = true;
            int updateCount = 0;
            pa.ProgressMon.SetRange(0f, m_SecurityTable.Rows.Count);
            pa.ProgressMon.SetStart();
            pa.ProgressMon.SetMsg("Start updating...");
            foreach (DataRow dr in m_SecurityTable.Rows)
            {
                pa.ProgressMon.SetMsg($"Updating info for '{dr["stock"]}'");
                if (UpdateSecurityDaily(dr.GetString("stock"))) updateCount++;
                if (pa.ProgressMon.IsAborting) { pa.ProgressMon.SetAbort(); break; }
                pa.ProgressMon.Advance();
            }
            pa.ProgressMon.SetMsg($"{updateCount} of {m_SecurityTable.Rows.Count} securities successfully updated");
            pa.ProgressMon.SetFinish();
        }

        public static bool UpdateSecurityDaily(string symbol, bool intraday = true)
        {
            var sec = SecurityCache.Security(symbol);
            string[] fn = new string[] { };
            var dr = GetSecurityData(sec.Id);

            if (MTest.UpdateTest(sec, dr, ref fn))
            {
                if (fn is not null) UpdateFields(dr, fn);
                return true;
            }

            QuoteSeries quotes;
            try
            {
                quotes = MBlash.g_DataJetDb.GetTailingQuotes(sec, false, 1500U);
                if (quotes is null) return false;
            }
            catch { return false; }

            float midPoint = default, lb = default, ub = default;
            float normalizedLow = default, normalizedHigh = default;
            int minRank = default, lastRank = default;
            var sign = default(TrendSign);
            int trendlen;

            var lastQuote = quotes[quotes.Count - 1];

            dr["return05"] = MStats.GetAvgPerform(quotes, 5, 1);
            dr["return20"] = MStats.GetAvgPerform(quotes, 20, 5);
            dr["return100"] = MStats.GetAvgPerform(quotes, 100, 20);
            dr["return250"] = MStats.GetAvgPerform(quotes, 252, 25);
            dr["return500"] = MStats.GetAvgPerform(quotes, 504, 25);
            dr["return750"] = MStats.GetAvgPerform(quotes, 706, 25);
            dr["return1000"] = MStats.GetAvgPerform(quotes, 1008, 25);
            _addFields(ref fn, "return05", "return20", "return100", "return250", "return500", "return750", "return1000");

            dr["acc05d"] = MStats.GetAvgAcc(quotes, 21, 5, 3);
            dr["acc20d"] = MStats.GetAvgAcc(quotes, 100, 20, 12);
            _addFields(ref fn, "acc05d", "acc20d");

            dr["open"] = lastQuote.O;
            dr["high"] = lastQuote.H;
            dr["low"] = lastQuote.L;
            dr["close"] = lastQuote.C;
            dr["volume"] = lastQuote.V;
            dr["wap"] = lastQuote.W;
            dr["last"] = quotes[quotes.Count - 2].C;
            dr["volavg"] = MStats.GetAvgVol(quotes, 62);
            _addFields(ref fn, "open", "high", "low", "close", "volume", "wap", "last", "volavg");

            if (sec.EvenVolume || (int)dr["volume"] == 0)
                quotes.SetEvenVolume();

            var ta = new TechAnalyzer();
            ta.SetQuotes(quotes);
            dr["rsi"] = ta.RSI(14);
            _addFields(ref fn, "rsi");

            var ts = new TradingSystem();
            ts.SetQuotes(quotes);

            //int numNeutral = 0;
            trendlen = ts.GetTrendLength(ref sign);
            dr["currenttrend01d"] = trendlen;
            //numNeutral = 0;
            dr["lasttrend01d"] = ts.GetTrendLength(ref sign, Math.Abs(trendlen));
            dr["lastsign01d"] = ts.GetSign(0);
            dr["taillength01d"] = ts.GetTailLength(ref sign);
            dr["tailsign01d"] = sign;
            _addFields(ref fn, "currenttrend01d", "lasttrend01d", "lastsign01d", "taillength01d", "tailsign01d");

            dr["avgband01d"] = ts.GetBandAvgRank(ref lastRank, ref minRank, 5, 100);
            dr["bandrank01d"] = lastRank;
            dr["minrank01d"] = minRank;
            _addFields(ref fn, "avgband01d", "bandrank01d", "minrank01d");

            ts.SampleSize = 15;
            dr["barsize01d"] = ts.GetAvgBarSize();
            dr["bandwidth01d"] = ts.GetAvgBandWidth(ref midPoint);
            dr["midpoint01d"] = midPoint;
            dr["momentum"] = (short)ts.FindMomentum((float)dr["barsize05d"], 5);
            if (ts.GetBandEnvelope(ref lb, ref ub)) { dr["lb01"] = lb; dr["ub01"] = ub; }
            _addFields(ref fn, "barsize01d", "bandwidth01d", "midpoint01d", "momentum", "lb01", "ub01");

            ts.SampleSize = 5;
            var transQuotes = quotes.Transform((TimeFrameValue)5);
            ts.SetQuotes(transQuotes);

            //numNeutral = 0;
            trendlen = ts.GetTrendLength(ref sign);
            dr["currenttrend05d"] = trendlen;
            //numNeutral = 0;
            dr["lasttrend05d"] = ts.GetTrendLength(ref sign, Math.Abs(trendlen));
            dr["lastsign05d"] = ts.GetSign(0);
            dr["taillength05d"] = ts.GetTailLength(ref sign);
            dr["tailsign05d"] = sign;
            _addFields(ref fn, "currenttrend05d", "lasttrend05d", "lastsign05d", "taillength05d", "tailsign05d");

            dr["avgband05d"] = ts.GetBandAvgRank(ref lastRank, ref minRank, 4, 100);
            dr["bandrank05d"] = lastRank;
            dr["minrank05d"] = minRank;
            _addFields(ref fn, "avgband05d", "bandrank05d", "minrank05d");

            dr["barsize05d"] = ts.GetAvgBarSize();
            dr["bandwidth05d"] = ts.GetAvgBandWidth(ref midPoint);
            dr["midpoint05d"] = midPoint;
            _addFields(ref fn, "barsize05d", "bandwidth05d", "midpoint05d");

            if (ts.GetBandEnvelope(ref lb, ref ub)) { dr["lb05"] = lb; dr["ub05"] = ub; }
            if (ts.GetAvgBand(ref normalizedLow, ref normalizedHigh) > 0)
            { dr["normlow05"] = normalizedLow; dr["normhigh05"] = normalizedHigh; }
            _addFields(ref fn, "lb05", "ub05", "normlow05", "normhigh05");

            int quotesCount = Math.Min(quotes.Count, 21);
            ts.SampleSize = 5;
            transQuotes = quotes.Transform(quotesCount);
            ts.SetQuotes(transQuotes);

            //numNeutral = 0;
            trendlen = ts.GetTrendLength(ref sign);
            dr["currenttrend20d"] = trendlen;
            //numNeutral = 0;
            dr["lasttrend20d"] = ts.GetTrendLength(ref sign, Math.Abs(trendlen));
            dr["lastsign20d"] = ts.GetSign(0);
            dr["taillength20d"] = ts.GetTailLength(ref sign);
            dr["tailsign20d"] = sign;
            _addFields(ref fn, "currenttrend20d", "lasttrend20d", "lastsign20d", "taillength20d", "tailsign20d");

            dr["avgband20d"] = ts.GetBandAvgRank(ref lastRank, ref minRank, 3, 100);
            dr["bandrank20d"] = lastRank;
            dr["minrank20d"] = minRank;
            _addFields(ref fn, "avgband20d", "bandrank20d", "minrank20d");

            if (ts.GetBandEnvelope(ref lb, ref ub)) { dr["lb20"] = lb; dr["ub20"] = ub; }
            if (ts.GetAvgBand(ref normalizedLow, ref normalizedHigh) > 0)
            { dr["normlow20"] = normalizedLow; dr["normhigh20"] = normalizedHigh; }

            ts.SampleSize = 48;
            dr["bandwidth20d"] = ts.GetAvgBandWidth(ref midPoint);
            dr["midpoint20d"] = midPoint;
            _addFields(ref fn, "lb20", "ub20", "normlow20", "normhigh20", "bandwidth20d", "midpoint20d");

            if (intraday)
            {
                quotes = MBlash.g_DataJetDb.GetTailingQuotes(sec, true, 13U);
                if (quotes is not null && quotes.Count > 0)
                {
                    ts.SetQuotes(quotes.Transform(TimeFrame.Hour));
                    ts.SampleSize = 70;
                    //numNeutral = 0;
                    trendlen = ts.GetTrendLength(ref sign);
                    dr["currenttrend60m"] = trendlen;
                    //numNeutral = 0;
                    dr["lasttrend60m"] = ts.GetTrendLength(ref sign, Math.Abs(trendlen));
                    dr["lastsign60m"] = ts.GetSign(0);
                    dr["taillength60m"] = ts.GetTailLength(ref sign);
                    dr["tailsign60m"] = sign;
                    dr["barsize60m"] = ts.GetAvgBarSize();
                    dr["avgband60m"] = ts.GetBandAvgRank(ref lastRank, ref minRank, 8, 100);
                    dr["bandrank60m"] = lastRank;
                    dr["minrank60m"] = minRank;
                    dr["energyRatio"] = ts.GetLastEnergyRatio();
                    _addFields(ref fn, "currenttrend60m", "lasttrend60m", "lastsign60m", "taillength60m", "tailsign60m", "barsize60m", "avgband60m", "bandrank60m", "minrank60m", "energyRatio");

                    ts.SetQuotes(quotes.Transform(TimeFrame.Min30));
                    ts.SampleSize = 70;
                    //numNeutral = 0;
                    trendlen = ts.GetTrendLength(ref sign);
                    dr["currenttrend30m"] = trendlen;
                    //numNeutral = 0;
                    dr["lasttrend30m"] = ts.GetTrendLength(ref sign, offset: Math.Abs(trendlen));
                    dr["lastsign30m"] = ts.GetSign(0);
                    dr["taillength30m"] = ts.GetTailLength(ref sign);
                    dr["tailsign30m"] = sign;
                    dr["barsize30m"] = ts.GetAvgBarSize();
                    dr["avgband30m"] = ts.GetBandAvgRank(ref lastRank, ref minRank, 8, 100);
                    dr["bandrank30m"] = lastRank;
                    dr["minrank30m"] = minRank;
                    dr["energy30m"] = ts.GetLastEnergyRatio();
                    _addFields(ref fn, "currenttrend30m", "lasttrend30m", "lastsign30m", "taillength30m", "tailsign30m", "barsize30m", "avgband30m", "bandrank30m", "minrank30m", "energy30m");

                    ts.SetQuotes(quotes.Transform(TimeFrame.Min20));
                    ts.SampleSize = 70;
                    dr["energy20m"] = ts.GetLastEnergyRatio();
                    _addFields(ref fn, "energy20m");
                }
            }

            UpdateFields(dr, fn);
            return true;
        }

        public static string CreateTxf(DateTime begDate, DateTime endDate, int account = 0)
        {
            string sql = "SELECT tblStockCompanies.company_name, tblPositions.* FROM tblPositions " +
                         "INNER JOIN tblStockCompanies ON tblPositions.symbol = tblStockCompanies.stock_symbol " +
                         "WHERE CDATE(close_date)>=CDATE(?) AND CDATE(close_date)<=CDATE(?)";
            if (account != 0) sql += $" AND account={account}";
            sql += " ORDER BY open_date;";

            var cmd = (OleDbCommand)CreateCmd(sql);
            cmd.Parameters.Add("@0", OleDbType.Date).Value = begDate;
            cmd.Parameters.Add("@1", OleDbType.Date).Value = endDate;
            var dt = GetDataTable(cmd);
            if (dt.Rows.Count == 0) return "";

            string txfStream = $"V041\r\nBLASH.NET Version 1.0\r\nD {DateTime.Now.Date:MM/dd/yyyy}\r\n^\r\n";

            for (int i = 0; i < dt.Rows.Count; i++)
            {
                var dr = dt.Rows[i];
                var transDT = GetDataTable($"SELECT * FROM tblTransactions WHERE position_id={dr["position_id"]} ORDER BY tradetime;");
                var trans = new PosTrans();
                foreach (DataRow transDR in transDT.Rows)
                    trans.AddTrans((DateTime)transDR["tradetime"], (float)transDR["price"], (float)transDR["shares"]);
                txfStream += trans.GetTXF(dr.GetString("symbol"), dr.GetString("company_name")) + "\r\n";
            }
            return txfStream;
        }

        public static float GetCashUsage(DateTime begDate, DateTime endDate, int account = 0, string stock = "")
        {
            string sql = "SELECT * FROM qyPositionTrans WHERE ( (first_date>=CDATE(?) AND last_date<=CDATE(?)) OR (first_date<=CDATE(?) AND unrealized_shares>0))";
            if (account != 0) sql += $" AND account={account}";
            if (!string.IsNullOrEmpty(stock)) sql += $" AND symbol={stock}";

            var cmd = (OleDbCommand)CreateCmd(sql);
            cmd.Parameters.Add("@0", OleDbType.Date).Value = begDate;
            cmd.Parameters.Add("@1", OleDbType.Date).Value = endDate;
            cmd.Parameters.Add("@2", OleDbType.Date).Value = begDate;
            var dt = GetDataTable(cmd);

            PosTrans trans = null;
            string symbol = "";
            float cashUsage = 0f;
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                var dr = dt.Rows[i];
                if (symbol != dr.GetString("symbol"))
                {
                    trans = new PosTrans();
                    symbol = dr.GetString("symbol");
                    var quotes = DataSites.LoadQuotes(symbol, TimeFrame.Day,
                        MBlash.Calendar.GetMaxDayBefore(begDate), MBlash.Calendar.GetMinDayAfter(endDate), false, true);
                    trans.LoadPrices(quotes);
                }
                trans.AddTrans((DateTime)dr["tradetime"], (float)dr["price"], (float)dr["shares"]);
                if (i == dt.Rows.Count - 1 || symbol != dt.Rows[i + 1].GetString("symbol"))
                    cashUsage += trans.CalcUsage(begDate, endDate);
            }
            return cashUsage;
        }

        public static DateTime GetBoeingLastTransactionDate(int account)
        {
            var cmd = (OleDbCommand)CreateCmd($"SELECT MAX(trans_date) as maxdate FROM tblBoeingTransactions WHERE account={account};");
            return (DateTime)cmd.ExecuteScalar();
        }

        public static int UpdateBoeingTransactions(int account, XmlDocument xmlDoc)
        {
            var transaction = default(BoeingTransaction);
            int numTrans = 0;

            var cmdInsert = (OleDbCommand)CreateCmd("INSERT INTO tblBoeingTransactions(account,trans_date,activity,fund_id,source,units,price,amount) VALUES(?,?,?,?,?,?,?,?);");
            cmdInsert.Parameters.Add("account", OleDbType.TinyInt);
            cmdInsert.Parameters.Add("trans_date", OleDbType.Date);
            cmdInsert.Parameters.Add("activity", OleDbType.TinyInt);
            cmdInsert.Parameters.Add("fund_id", OleDbType.TinyInt);
            cmdInsert.Parameters.Add("source", OleDbType.TinyInt);
            cmdInsert.Parameters.Add("units", OleDbType.Single);
            cmdInsert.Parameters.Add("price", OleDbType.Single);
            cmdInsert.Parameters.Add("amount", OleDbType.Single);

            var cmdUpdate = (OleDbCommand)CreateCmd("UPDATE tblBoeingTransactions SET units=units+?, amount=amount+? WHERE account=? AND trans_date=? AND activity=? AND fund_id=? AND source=?;");
            cmdUpdate.Parameters.Add("units", OleDbType.Single);
            cmdUpdate.Parameters.Add("amount", OleDbType.Single);
            cmdUpdate.Parameters.Add("account", OleDbType.TinyInt);
            cmdUpdate.Parameters.Add("trans_date", OleDbType.Date);
            cmdUpdate.Parameters.Add("activity", OleDbType.TinyInt);
            cmdUpdate.Parameters.Add("fund_id", OleDbType.TinyInt);
            cmdUpdate.Parameters.Add("source", OleDbType.TinyInt);

            foreach (XmlNode node in xmlDoc.SelectNodes("/Transactions/Item"))
            {
                if (!transaction.Parse(node)) continue;
                transaction.Units = Math.Abs(transaction.Units);
                transaction.Amount = Math.Abs(transaction.Amount);
                try
                {
                    cmdInsert.Parameters["account"].Value = account;
                    cmdInsert.Parameters["trans_date"].Value = transaction.TransDate;
                    cmdInsert.Parameters["activity"].Value = transaction.Activity;
                    cmdInsert.Parameters["fund_id"].Value = transaction.Fund;
                    cmdInsert.Parameters["source"].Value = transaction.Source;
                    cmdInsert.Parameters["units"].Value = transaction.Units;
                    cmdInsert.Parameters["price"].Value = transaction.Price;
                    cmdInsert.Parameters["amount"].Value = transaction.Amount;
                    if (cmdInsert.ExecuteNonQuery() > 0) numTrans++;
                }
                catch (OleDbException ex)
                {
                    if (!ex.Message.Contains("duplicate"))
                    {
                        MessageBox.Show("Unhandled db exception");
                        continue;
                    }
                    cmdUpdate.Parameters["units"].Value = transaction.Units;
                    cmdUpdate.Parameters["amount"].Value = transaction.Amount;
                    cmdUpdate.Parameters["account"].Value = account;
                    cmdUpdate.Parameters["trans_date"].Value = transaction.TransDate;
                    cmdUpdate.Parameters["activity"].Value = transaction.Activity;
                    cmdUpdate.Parameters["fund_id"].Value = transaction.Fund;
                    cmdUpdate.Parameters["source"].Value = transaction.Source;
                    if (cmdUpdate.ExecuteNonQuery() == 0)
                        Console.WriteLine("Failed to combine a transaction");
                }
                catch { Console.WriteLine("exception"); }
            }

            if (MBlash.g_ClientSession.Active && numTrans > 0)
                MBlash.g_ClientSession.Execute(Blash.SessionCommand.UpdateBoeingTransactions, account, xmlDoc);

            return numTrans;
        }

        public static bool UpdateDividend(int positionID, float dividend)
        {
            try
            {
                var cmd = (OleDbCommand)CreateCmd("UPDATE tblPositions SET dividend=? WHERE position_id=?;");
                cmd.Parameters.Add("@0", OleDbType.Single).Value = dividend;
                cmd.Parameters.Add("@1", OleDbType.Integer).Value = positionID;
                cmd.ExecuteNonQuery();
            }
            catch { return false; }
            if (MBlash.g_ClientSession.Active)
                MBlash.g_ClientSession.Execute(Blash.SessionCommand.UpdateDividend, positionID, dividend);
            return true;
        }

        public static bool MergeTransaction(int newId, int oldId)
        {
            try
            {
                var cmd = (OleDbCommand)CreateCmd("UPDATE tblTransactions SET trans_id=? WHERE trans_id=?;");
                cmd.Parameters.Add("@0", OleDbType.Integer).Value = newId;
                cmd.Parameters.Add("@1", OleDbType.Integer).Value = oldId;
                cmd.ExecuteNonQuery();
            }
            catch { return false; }
            if (MBlash.g_ClientSession.Active)
                MBlash.g_ClientSession.Execute(Blash.SessionCommand.MergeTransaction, newId, oldId);
            return true;
        }

        public static bool DeleteTransaction(int transID)
        {
            int positionId = 0;
            try
            {
                var cmd = (OleDbCommand)CreateCmd($"SELECT positiond_id FROM tblPositions WHERE trans_id={transID}");
                positionId = (int)cmd.ExecuteScalar();
                cmd = (OleDbCommand)CreateCmd($"DELETE FROM tblTransactions WHERE trans_id={transID}");
                cmd.ExecuteNonQuery();
            }
            catch { return false; }
            if (MBlash.g_ClientSession.Active)
                MBlash.g_ClientSession.Execute(Blash.SessionCommand.DeleteTransaction, transID);
            return positionId == 0 ? true : UpdatePosition(positionId);
        }

        public static bool UpdatePosition(int positionId, string symbol = "")
        {
            try
            {
                OleDbCommand cmd;
                if (!string.IsNullOrEmpty(symbol))
                {
                    cmd = (OleDbCommand)CreateCmd("INSERT INTO tblPositions(position_id,symbol) VALUES(?,?);");
                    cmd.Parameters.Add("@0", OleDbType.Integer).Value = positionId;
                    cmd.Parameters.Add("@1", OleDbType.VarChar).Value = symbol;
                    cmd.ExecuteNonQuery();
                }

                int account = 0, numTrans = 0, totalShares = 0, shares, botShares = 0, sodShares = 0;
                float fees = 0f, price, basis = 0f, realizedPnl = 0f, realizedTotal = 0f;
                var closeDate = default(DateTime);
                float lastPrice = default;
                var openDate = DateTime.MinValue;

                var dt = GetDataTable($"SELECT * FROM tblTransactions WHERE position_id={positionId} ORDER BY tradetime ASC;");

                foreach (DataRow dr in dt.Rows)
                {
                    closeDate = (DateTime)dr["tradetime"];
                    lastPrice = (float)dr["price"];
                    if (openDate == DateTime.MinValue) { openDate = closeDate; account = (int)dr["account"]; }

                    shares = (int)dr["shares"];
                    price = (float)dr["price"];
                    if (basis == 0f) basis = price;

                    if (shares > 0) botShares += shares;
                    else sodShares += -shares;

                    if (shares * totalShares >= 0)
                        basis = Math.Abs((totalShares * basis + price * shares) / (shares + totalShares));
                    else
                    {
                        realizedPnl += (price - basis) * -shares;
                        realizedTotal += Math.Abs(shares * basis);
                    }

                    totalShares += shares;
                    fees += (float)dr["fee"];
                    numTrans++;
                }

                float realizedShares = Math.Min(botShares, sodShares);

                cmd = (OleDbCommand)CreateCmd(
                    $"UPDATE tblPositions SET account=?,open_date=?,close_date=?,fees=?,pnl=?,num_trans=?," +
                    $"shares=?,basis=?,realized_shares=?,realized_total=?,last_price=? WHERE position_id={positionId}");
                cmd.Parameters.Add("account", OleDbType.TinyInt).Value = account;
                cmd.Parameters.Add("open_date", OleDbType.Date).Value = openDate;
                cmd.Parameters.Add("close_date", OleDbType.Date).Value = closeDate;
                cmd.Parameters.Add("fees", OleDbType.Single).Value = fees;
                cmd.Parameters.Add("pnl", OleDbType.Single).Value = realizedPnl;
                cmd.Parameters.Add("num_trans", OleDbType.TinyInt).Value = numTrans;
                cmd.Parameters.Add("shares", OleDbType.SmallInt).Value = totalShares;
                cmd.Parameters.Add("basis", OleDbType.Single).Value = basis;
                cmd.Parameters.Add("realized_shares", OleDbType.Integer).Value = realizedShares;
                cmd.Parameters.Add("realized_total", OleDbType.Single).Value = realizedTotal;
                cmd.Parameters.Add("last_price", OleDbType.Single).Value = lastPrice;
                cmd.ExecuteNonQuery();
            }
            catch { return false; }

            if (MBlash.g_ClientSession.Active)
                MBlash.g_ClientSession.Execute(Blash.SessionCommand.UpdatePosition, positionId, symbol);
            return true;
        }

        public static bool UpdateSecurityDailyWatch(string issueName, short action, float strikePrice = 0f)
        {
            try
            {
                var dr = GetSecurityData(issueName);
                if (action == MBlash.WATCH_NONE)
                {
                    dr["trackdate"] = Convert.DBNull;
                    dr["trackaction"] = Convert.DBNull;
                    dr["trackprice"] = Convert.DBNull;
                }
                else
                {
                    dr["trackdate"] = DateTime.Now.Date;
                    dr["trackaction"] = action;
                    dr["trackprice"] = strikePrice;
                }
                UpdateFields(dr, "trackdate", "trackaction", "trackprice");
            }
            catch { return false; }
            if (MBlash.g_ClientSession.Active)
                MBlash.g_ClientSession.Execute(Blash.SessionCommand.UpdateSecurityDailyWatch, issueName, action, strikePrice);
            return true;
        }

        public static bool UpdateSecurityTrackType(string issueName, int trackType)
        {
            try
            {
                var cmd = (OleDbCommand)CreateCmd("UPDATE tblStocks SET tracktype=? WHERE stock=?;");
                cmd.Parameters.Add("@0", OleDbType.SmallInt).Value = trackType;
                cmd.Parameters.Add("@1", OleDbType.VarChar).Value = issueName;
                cmd.ExecuteNonQuery();
                if (MBlash.g_ClientSession.Active)
                    MBlash.g_ClientSession.Execute(Blash.SessionCommand.UpdateTrackType, issueName, trackType);
                return true;
            }
            catch { return false; }
        }

        public static bool DownloadSplits(string symbol)
        {
            var dp = DataSites.GetDataProvider(DataSite.Yahoo);
            var map = (XmlMap)dp.GetInfo("SPLITS", symbol);
            if (map is null) return false;

            var insertCmd = (OleDbCommand)CreateCmd(
                "INSERT INTO tblSplits(stock, dateint, [date], newint, oldint) VALUES(?,?,?,?,?);",
                OleDbType.VarChar, OleDbType.Integer, OleDbType.Date, OleDbType.Integer, OleDbType.Integer);
            var selectCmd = (OleDbCommand)CreateCmd(
                "SELECT * FROM tblSplits WHERE dateint=? AND stock=?;",
                OleDbType.Integer, OleDbType.VarChar);

            var splitInfo = map.GetNodes("item");
            for (int i = 0; i < splitInfo.Length; i++)
            {
                var splitDate = (DateTime)splitInfo[i].GetValue("DATE");
                int dateInt = MarketCalendar.DateToInt(splitDate);
                int newInt = (int)splitInfo[i].GetValue("NEW");
                int oldInt = (int)splitInfo[i].GetValue("OLD");
                selectCmd.Parameters[0].Value = dateInt;
                selectCmd.Parameters[1].Value = symbol;
                var dt = GetDataTable(selectCmd);

                bool saveData = dt.Rows.Count == 0 && splitDate > MBlash.Calendar.MinDate;
                if (saveData)
                    MBlash.g_Log.WriteMsg($"Name: {symbol}\tDATE: {splitDate:MM/dd/yyyy}\tSPLIT: {newInt}:{oldInt}");

                if (splitDate > MBlash.Calendar.MinDate && saveData)
                {
                    insertCmd.Parameters[0].Value = symbol;
                    insertCmd.Parameters[1].Value = dateInt;
                    insertCmd.Parameters[2].Value = splitDate;
                    insertCmd.Parameters[3].Value = newInt;
                    insertCmd.Parameters[4].Value = oldInt;
                    insertCmd.ExecuteNonQuery();
                }
            }
            return default;
        }

        public static void UpdateDateRange()
        {
            DateTime minDate = default, maxDate = default;
            RefreshTable();
            foreach (DataRow dr in m_SecurityTable.Rows)
            {
                DataJetDB.GetSecurityDateRange(dr.GetString("stock"), true, ref minDate, ref maxDate);
                if (minDate > DateTime.MinValue) dr["intrabeg"] = minDate;
                if (maxDate > DateTime.MinValue) dr["intraend"] = maxDate;
                DataJetDB.GetSecurityDateRange(dr.GetString("stock"), false, ref minDate, ref maxDate);
                if (minDate > DateTime.MinValue) dr["dailybeg"] = minDate;
                if (maxDate > DateTime.MinValue) dr["dailyend"] = maxDate;
                UpdateFields(dr, "intrabeg", "intraend", "dailybeg", "dailyend");
            }
        }

        public static void DownloadVipQuotes(BoeingVIP vip, DateTime begDate, DateTime endDate) =>
            ProgressMonitor.Create("Downloading VIP Quotes...", new WaitCallback(_downloadVipQuotes), vip, begDate, endDate);

        public static void _downloadVipQuotes(object state)
        {
            var pa = (ProgressMonArg)state;
            var vip = (BoeingVIP)pa.Arguments[0];
            var begDate = (DateTime)pa.Arguments[1];
            var endDate = (DateTime)pa.Arguments[2];

            int numDays = MBlash.Calendar.GetDateSpan(begDate, endDate);
            pa.ProgressMon.SetRange(0f, numDays);
            pa.ProgressMon.SetStart();
            pa.ProgressMon.SetMsg("Downloading VIP quotes");

            var quotesDict = new Dictionary<string, QuoteSeries>();
            var d = begDate;
            while (d <= endDate)
            {
                pa.ProgressMon.SetMsg($"Downloading quotes of date {d:MM/dd/yyyy}");
                var ht = vip.GetQuotes(d);
                if (ht is not null)
                {
                    foreach (string fund in ht.Keys)
                    {
                        if (!quotesDict.TryGetValue(fund, out var qs)) qs = new QuoteSeries();
                        qs.AddQuote((SingleQuote)ht[fund]);
                        quotesDict[fund] = qs;
                    }
                }
                d = MBlash.Calendar.GetMinDayAfter(d.AddDays(1d));
                pa.ProgressMon.Advance();
            }

            if (quotesDict.Count > 0)
            {
                pa.ProgressMon.SetMsg("Saving quotes...");
                int maxCount = 0;
                foreach (var kv in quotesDict)
                {
                    var dr = GetDataRow($"SELECT * FROM tblBoeingFunds WHERE fund_name={kv.Key.Quote1()}");
                    if (dr is not null)
                    {
                        string sym = dr.GetString("symbol");
                        int retCount = DataSites.SaveQuotes(sym, false, kv.Value);
                        if (retCount > maxCount) maxCount = retCount;
                        UpdateSecurityDaily(sym, false);
                        pa.ProgressMon.LogMsg($"{kv.Key}: {retCount} quotes");
                    }
                    else Console.WriteLine(kv.Key);
                }
                MBlash.SetDbSig();
            }
            pa.ProgressMon.SetMsg("Done");
            pa.ProgressMon.SetFinish();
        }

        public static void DownloadChinaQuotes() =>
            ProgressMonitor.Create("Downloading China Quotes", new WaitCallback(_downloadChinaQuotes));

        public static void _downloadChinaQuotes(object state)
        {
            var pa = (ProgressMonArg)state;
            DataProvider dp = new DpYahoo();
            var cal = Markets.GetCalendar("PRC");
            var endDate = cal.MaxHistoryDate();
            int updateCount = 0;

            var cmd = (OleDbCommand)CreateCmd("SELECT * FROM tblStocks WHERE market_id=1 AND dailyend<? ORDER BY id;");
            cmd.Parameters.Add("max_date", OleDbType.Date).Value = endDate;
            var dt = GetDataTable(cmd);

            var updateCmd = (OleDbCommand)CreateCmd("UPDATE tblStocks SET stat_date=? WHERE id=?;");
            updateCmd.Parameters.Add("stat_date", OleDbType.Date);
            updateCmd.Parameters.Add("id", OleDbType.SmallInt);

            pa.ProgressMon.SetRange(0f, dt.Rows.Count);
            pa.ProgressMon.SetStart();

            foreach (DataRow dr in dt.Rows)
            {
                string symbol = dr.GetString("stock");
                dp.ScaleFactor = dr.GetInt("industry_num") == MBlash.INTRADAY_INDUSTRY ? 10f : 1f;
                var begDate = ((DateTime)dr["dailyend"]).Date.AddDays(1d);
                begDate = cal.GetMinDayAfter(begDate);

                pa.ProgressMon.SetMsg($"Getting daily quotes for '{symbol}' ({begDate:MM/dd/yy}-{endDate:MM/dd/yy})");
                var quotes = dp.GetHistoryQuotes(symbol, false, begDate, endDate);
                int savedCount = DataSites.SaveQuotes(dr.GetString("stock"), false, quotes);
                if (quotes is not null && quotes.Count > 0)
                    pa.ProgressMon.LogMsg($"{savedCount}/{quotes.Count} daily quotes saved for '{symbol}'");

                if (dr.GetInt("industry_num") >= MBlash.INTRADAY_INDUSTRY)
                {
                    begDate = ((DateTime)dr["intraend"]).Date.AddDays(1d);
                    begDate = cal.GetMinDayAfter(begDate);
                    pa.ProgressMon.SetMsg($"Getting intra quotes for '{symbol}' ({begDate:MM/dd/yy}-{endDate:MM/dd/yy})");
                    quotes = dp.GetHistoryQuotes(dr.GetString("stock"), true, begDate, endDate);
                    savedCount = DataSites.SaveQuotes(dr.GetString("stock"), true, quotes);
                    if (quotes is not null && quotes.Count > 0)
                        pa.ProgressMon.LogMsg($"{savedCount}/{quotes.Count} intraday quotes saved for '{symbol}'");
                }
                if (savedCount > 0)
                {
                    UpdateSecurityDaily(dr.GetString("stock"), dr.GetInt("industry_num") == MBlash.INTRADAY_INDUSTRY);
                    updateCmd.Parameters["stat_date"].Value = quotes.Statistics.MaxTime.Date;
                    updateCmd.Parameters["id"].Value = dr["id"];
                    if (updateCmd.ExecuteNonQuery() > 0) updateCount++;
                }
                pa.ProgressMon.Advance();
            }
            MBlash.SetDbSig();
            pa.ProgressMon.SetMsg($"{updateCount} security downloaded.");
            pa.ProgressMon.SetFinish();
        }

        public static void DownloadIndices() =>
            ProgressMonitor.Create("Downloading Index Quotes...", new WaitCallback(_downloadIndices));

        private static void _downloadIndices(object state)
        {
            var pa = (ProgressMonArg)state;
            var dp = DataSites.GetDataProvider(DataSite.Yahoo);
            var enddate = DateTime.Now.Date;
            int updateCount = 0;

            pa.ProgressMon.SetMsg("Populating data");
            var dt = GetDataTable("SELECT * FROM tblStocks WHERE industry_num=10 AND market_id=0 ORDER BY id;");

            var cmd = (OleDbCommand)CreateCmd("UPDATE tblStocks SET dailyend=? WHERE id=?;");
            cmd.Parameters.Add("dailyend", OleDbType.Date);
            cmd.Parameters.Add("id", OleDbType.SmallInt);

            pa.ProgressMon.SetRange(0f, dt.Rows.Count);
            pa.ProgressMon.SetStart();

            foreach (DataRow dr in dt.Rows)
            {
                var begdate = ((DateTime)dr["dailyend"]).Date.AddDays(1d);
                pa.ProgressMon.SetMsg($"Downloading index '{dr["stock"]}'");
                var quotes = dp.GetHistoryQuotes(dr.GetString("stock"), false, begdate, enddate);
                int savedCount = DataSites.SaveQuotes(dr.GetString("stock"), false, quotes);
                int quoteCount = quotes?.Count ?? 0;
                pa.ProgressMon.LogMsg($"Downloaded index {dr["stock"]}: {savedCount}/{quoteCount}");
                if (savedCount > 0)
                {
                    cmd.Parameters["dailyend"].Value = quotes.Statistics.MaxTime.Date;
                    cmd.Parameters["id"].Value = dr["id"];
                    if (cmd.ExecuteNonQuery() > 0) updateCount++;
                }
                UpdateSecurityDaily(dr.GetString("stock"), false);
                pa.ProgressMon.Advance();
            }
            MBlash.SetDbSig();
            pa.ProgressMon.SetMsg($"{updateCount} indices downloaded.");
            pa.ProgressMon.SetFinish();
        }

        public static void DownloadRatings() =>
            ProgressMonitor.Create("Downloading ratings", new WaitCallback(_downloadRatings));

        public class RatingData
        {
            private int m_MsnScouter;
            private string m_MsnRatings;
            private string m_TsRating;
            private int m_BrGrade;
            private int m_UpdateCount = 0;

            public int MSN_Scouter { get => m_MsnScouter; set { m_MsnScouter = value; m_UpdateCount++; } }
            public string MSN_Ratings { get => m_MsnRatings; set { m_MsnRatings = value; m_UpdateCount++; } }
            public string TS_Rating { get => m_TsRating; set { m_TsRating = value; m_UpdateCount++; } }
            public int Barrons_Grade { get => m_BrGrade; set { m_BrGrade = value; m_UpdateCount++; } }
            public bool Updated => m_UpdateCount > 0;
        }

        private static object _getRowValue(object obj, object defObj) =>
            obj is DBNull ? defObj : obj;

        private static void _downloadRatings(object state)
        {
            var pa = (ProgressMonArg)state;
            pa.ProgressMon.Abortable = true;
            pa.ProgressMon.SetMsg("Populating Data");

            var dt = new DataTable();
            string sql = "SELECT * FROM tblStockCompanies WHERE (ISNULL(rating_date) OR rating_date<?) AND " +
                         "industry_num>80 AND industry_num<>425 AND industry_num<>426 AND industry_num<>427 AND " +
                         "revise_date>= (SELECT MAX(revise_date) FROM tblStockCompanies) ORDER BY stock_symbol;";
            var cmd = (OleDbCommand)CreateCmd(sql, OleDbType.Date);
            cmd.Parameters[0].Value = DateTime.Now.AddDays(-3).Date;
            var da = (OleDbDataAdapter)GetDataAdaptor(cmd);
            da.Fill(dt);
            var cb = new OleDbCommandBuilder(da);

            int savecount = 0;
            pa.ProgressMon.SetRange(0f, dt.Rows.Count);
            pa.ProgressMon.SetStart();

            foreach (DataRow dr in dt.Rows)
            {
                string symbol = dr.GetString("stock_symbol");
                var rd = new RatingData();
                pa.ProgressMon.SetMsg($"Downloading ratings for '{symbol}'");

                var dp = DataSites.GetDataProvider(DataSite.MSMoney);
                string rating = (string)dp.GetInfo("RATINGS", symbol);
                string[] val = rating.Split('|');
                if (!string.IsNullOrEmpty(val[1])) { rd.MSN_Ratings = val[1]; dr["msn_ratings"] = val[1]; }
                else pa.ProgressMon.LogMsg($"Missing Scouter : {symbol}");
                if (val[0] != "0") { rd.MSN_Scouter = int.Parse(val[0]); dr["msn_scouter"] = val[0]; }

                if (rd.Updated) { savecount++; dr["rating_date"] = DateTime.Now.Date; UpdateSecurityWeekly(symbol, rd); }
                da.Update(dt);

                if (pa.ProgressMon.IsAborting) { pa.ProgressMon.SetAbort(); break; }
                pa.ProgressMon.Advance();
            }

            cb.Dispose();
            da.Dispose();
            pa.ProgressMon.LogMsg($"Downloaded {savecount}/{dt.Rows.Count} ratings");
            pa.ProgressMon.SetFinish();
        }

        public static void DownloadProfile() =>
            ProgressMonitor.Create("Downloading Address", new WaitCallback(_downloadProfile));

        private static void _downloadProfile(object state)
        {
            var pa = (ProgressMonArg)state;
            pa.ProgressMon.Abortable = true;
            var dp = DataSites.GetDataProvider(DataSite.Yahoo);
            var dt = new DataTable();
            int saveCount = 0;
            string msg = "";

            pa.ProgressMon.SetRange(0f, 1f);
            pa.ProgressMon.SetStart();
            pa.ProgressMon.SetMsg("Populating Security List");
            var da = (OleDbDataAdapter)GetDataAdaptor(
                "SELECT * FROM tblStockCompanies WHERE ((industry_num>427) or (industry_num>100 and industry_num<425)) AND ISNULL(country) AND revise_date >(NOW-31);");
            da.Fill(dt);
            var cb = new OleDbCommandBuilder(da);
            pa.ProgressMon.Advance();
            pa.ProgressMon.SetFinish();

            pa.ProgressMon.SetMsg($"Downloading {dt.Rows.Count} addresses");
            pa.ProgressMon.SetRange(0f, dt.Rows.Count);
            pa.ProgressMon.SetStart();

            foreach (DataRow dr in dt.Rows)
            {
                string sym = dr.GetString("stock_symbol");
                pa.ProgressMon.SetMsg($"Downloading address for '{sym}'");
                var map = (XmlMap)dp.GetInfo("PROFILE", sym);
                int employee = 0;

                if (map is not null)
                {
                    employee = (int)map.GetValue("Employee", "0");
                    map = (XmlMap)map.GetValue("Contact");
                }
                else
                {
                    msg = $"Can't get profile data for {sym}";
                    MBlash.g_Log.WriteMsg(msg);
                    pa.ProgressMon.LogMsg(msg);
                }

                if (map is not null)
                {
                    dr["contact_info"] = _getDbValue((string)map.GetValue("street", ""), DbType.String);
                    dr["city"] = _getDbValue((string)map.GetValue("city", ""), DbType.String);
                    dr["state"] = _getDbValue((string)map.GetValue("state", ""), DbType.String);
                    dr["zipcode"] = _getDbValue((string)map.GetValue("zip", ""), DbType.String);
                    dr["phone"] = _getDbValue((string)map.GetValue("phone", ""), DbType.String);
                    dr["country"] = _getDbValue((string)map.GetValue("country", ""), DbType.String);
                    dr["employee"] = employee;
                    saveCount += da.Update(new DataRow[] { dr });
                }
                else
                {
                    msg = $"Can't parse address for {sym}";
                    MBlash.g_Log.WriteMsg(msg);
                    pa.ProgressMon.LogMsg(msg);
                }

                if (pa.ProgressMon.IsAborting) { pa.ProgressMon.SetAbort(); break; }
                pa.ProgressMon.Advance();
            }
            cb.Dispose();
            pa.ProgressMon.SetMsg($"Downloaded {saveCount}/{dt.Rows.Count} addresses");
            pa.ProgressMon.SetFinish();
        }

        public static void DownloadProfileData() =>
            ProgressMonitor.Create("Downloading Extra Data", new WaitCallback(_downloadProfileData), null);

        private static void _downloadProfileData(object state)
        {
            var pa = (ProgressMonArg)state;
            pa.ProgressMon.Abortable = true;
            var dt = new DataTable();

            pa.ProgressMon.SetRange(0f, 1f);
            pa.ProgressMon.SetStart();
            pa.ProgressMon.SetMsg("Populating Security List");
            var da = (OleDbDataAdapter)GetDataAdaptor(
                "SELECT * FROM tblStockCompanies WHERE industry_num>100 AND revise_date >=#5/1/2010# AND revise_date<#5/2/2010#;");
            da.Fill(dt);
            pa.ProgressMon.Advance();
            pa.ProgressMon.SetFinish();

            var dp = DataSites.GetDataProvider(DataSite.Yahoo);
            int saveCount = 0;
            var cb = new OleDbCommandBuilder(da);

            pa.ProgressMon.SetRange(0f, dt.Rows.Count);
            pa.ProgressMon.SetStart();

            foreach (DataRow dr in dt.Rows)
            {
                string sym = dr.GetString("stock_symbol");
                pa.ProgressMon.SetMsg($"Downloading extra data for '{sym}'");
                var retObjs = (object[])dp.GetInfo("QUOTE", sym, false);
                if (retObjs is not null)
                {
                    var quote = (SingleQuote)retObjs[0];
                    var map = (XmlMap)retObjs[1];
                    dr["last_price"] = quote.C;
                    dr["volume_avg"] = _getDbValue((string)map.GetValue("Avg Vol (3m)", true));
                    dr["revise_date"] = DateTime.Now.Date;
                }
                if (pa.ProgressMon.IsAborting) { pa.ProgressMon.SetAbort(); break; }
                pa.ProgressMon.Advance();
            }

            pa.ProgressMon.LogMsg($"{saveCount} records updated");
            cb.Dispose();
            da.Dispose();
            pa.ProgressMon.SetMsg($"Downloaded {saveCount}/{dt.Rows.Count} extra data");
            pa.ProgressMon.SetFinish();
        }

        public static void DownloadMissingQuotes(DataSite source, DataSite destination, bool intraday, DateTime begDate, DateTime lastCheckDate)
        {
            RefreshTable();
            ProgressMonitor.Create("Downloading Missing Quotes...", new WaitCallback(_downloadMissingQuotes), source, destination, intraday, begDate, lastCheckDate);
        }

        private static void _downloadMissingQuotes(object state)
        {
            var pa = (ProgressMonArg)state;
            pa.ProgressMon.Abortable = true;

            var source = (DataSite)(int)pa.Arguments[0];
            var destination = (DataSite)(int)pa.Arguments[1];
            bool intraday = (bool)pa.Arguments[2];
            var begDate = (DateTime)pa.Arguments[3];
            var checkingDate = (DateTime)pa.Arguments[4];

            pa.ProgressMon.SetMsg("Start finding missing quotes...");
            pa.ProgressMon.SetRange(0f, m_SecurityTable.Rows.Count);
            pa.ProgressMon.SetStart();

            int foundCount = 0;
            var retval = new ReturnValue();

            foreach (DataRow dr in m_SecurityTable.Rows)
            {
                if (dr.GetInt("validation_errs") < 0) continue;

                if (checkingDate < DateTime.Parse("1900-01-01") ||
                    DBNull.Value.Equals(dr["validation_date"]) ||
                    checkingDate > (DateTime)dr["validation_date"] ||
                    dr.GetInt("validation_errs") > 0)
                {
                    var firstDate = (DateTime)dr["DailyBeg"];
                    if (begDate < firstDate) begDate = firstDate;
                    int numberTradingDays = MBlash.Calendar.GetDateSpan(begDate, DateTime.Now.Date);
                    pa.ProgressMon.SetMsg($"Validating quotes for '{dr["stock"]}'");
                    pa.TaskLevel = 1;
                    pa.Arguments = new object[] { dr["stock"], intraday, source, destination, begDate, retval };
                    _downloadQuotes(pa);

                    if ((retval.NumberValidationDates == numberTradingDays && retval.NumberCheckedDates > 0 && numberTradingDays > 253) ||
                        (retval.NumberMissingDatesFound == 0 && retval.NumberMissingDatesNotFixed == 0) ||
                        retval.NumberMissingDatesNotFixed > 0)
                    {
                        dr["validation_date"] = DateTime.Now.Date;
                        dr["validation_errs"] = retval.NumberMissingDatesNotFixed;
                        UpdateFields(dr, "validation_date", "validation_errs");
                    }
                    pa.TaskLevel = 0;
                    if (pa.ProgressMon.IsAborting) { pa.ProgressMon.SetAbort(); break; }
                }
                pa.ProgressMon.Advance();
            }
            pa.ProgressMon.SetMsg($"Completed with {foundCount} missing dates found");
            pa.ProgressMon.SetFinish();
        }

        public static bool UpdateTransaction(int transID, TradeBrokers account, string symbol, DateTime tradeTime,
            string actionName, float price, int numShares, float amount, float fees)
        {
            int accountId = account == TradeBrokers.AMTRADE ? 1 : account == TradeBrokers.IBTRADE ? 2 : 0;
            var cmd = (OleDbCommand)CreateCmd($"SELECT * FROM tblTransactions WHERE trans_id={transID}");
            var da = new OleDbDataAdapter(cmd);
            var cb = new OleDbCommandBuilder(da);
            var dt = new DataTable();
            da.Fill(dt);
            try
            {
                dt.Rows[0]["tradetime"] = tradeTime;
                dt.Rows[0]["account"] = accountId;
                dt.Rows[0]["symbol"] = symbol;
                dt.Rows[0]["action"] = actionName;
                dt.Rows[0]["shares"] = numShares;
                dt.Rows[0]["price"] = price;
                dt.Rows[0]["amount"] = amount;
                dt.Rows[0]["fee"] = fees;
                da.Update(dt);
            }
            catch { return false; }
            finally { cb.Dispose(); }
            if (MBlash.g_ClientSession.Active)
                MBlash.g_ClientSession.Execute(Blash.SessionCommand.UpdateTransaction, transID, account, symbol, tradeTime, actionName, price, numShares, amount, fees);
            return true;
        }

        public static bool AddTransaction(TradeBrokers account, string symbol, DateTime tradeTime, string actionName,
            float price, int numShares, float amount, float fees, string refId)
        {
            var cmd = (OleDbCommand)CreateCmd("SELECT MAX(trans_id) AS maxid FROM tblTransactions;");
            int transId = (int)cmd.ExecuteScalar() + 1;
            int accountId = account == TradeBrokers.AMTRADE ? 1 : account == TradeBrokers.IBTRADE ? 2 : 0;

            cmd = (OleDbCommand)CreateCmd("SELECT * FROM tblTransactions WHERE FALSE;");
            var da = new OleDbDataAdapter(cmd);
            var cb = CreateCmdBuilder(da);
            var dt = new DataTable();
            da.Fill(dt);
            try
            {
                dt.Rows.Add(dt.NewRow());
                dt.Rows[0]["tradetime"] = tradeTime;
                dt.Rows[0]["account"] = accountId;
                dt.Rows[0]["symbol"] = symbol;
                dt.Rows[0]["action"] = actionName;
                dt.Rows[0]["shares"] = numShares;
                dt.Rows[0]["price"] = price;
                dt.Rows[0]["amount"] = amount;
                dt.Rows[0]["fee"] = fees;
                dt.Rows[0]["ref_id"] = refId;
                dt.Rows[0]["trans_id"] = transId;
                dt.Rows[0]["position_id"] = 0;
                da.Update(dt);
            }
            catch
            {
                MessageBox.Show($"Check transaction {symbol} of {tradeTime}");
                return false;
            }
            finally { cb.Dispose(); }
            if (MBlash.g_ClientSession.Active)
                MBlash.g_ClientSession.Execute(Blash.SessionCommand.AddTransaction, account, symbol, tradeTime, actionName, price, numShares, amount, fees, transId);
            return true;
        }

        public static void DeleteSecurity(string symbol)
        {
            if (!File.Exists(DataJetDB.GetSecurityPath(symbol, false)))
                throw new Exception("Can't find security db");

            var sec = SecurityCache.Security(symbol);
            int id = sec.Id;
            SecurityCache.Delete(symbol);

            if (File.Exists(SecurityXML.FilePath(symbol)))
            {
                var cmd = (OleDbCommand)CreateCmd("SELECT * FROM tblSplits WHERE stock=? ORDER BY date;", OleDbType.VarChar);
                cmd.Parameters[0].Value = symbol;
                var dt = GetDataTable(cmd);
                if (dt.Rows.Count > 0)
                {
                    var issueXmlData = new SecurityXML(symbol);
                    foreach (DataRow dr in dt.Rows)
                        issueXmlData.SetValue("Splits", $"{dr["newint"]}:{dr["oldint"]}", (DateTime)dr["date"]);
                    issueXmlData.Save();
                    cmd = (OleDbCommand)CreateCmd("DELETE FROM tblSplits WHERE stock=?;", OleDbType.VarChar);
                    cmd.Parameters[0].Value = symbol;
                    cmd.ExecuteNonQuery();
                }
                File.Move(SecurityXML.FilePath(symbol), SecurityXML.FilePath(id.ToString("0000")));
            }
            var delCmd = (OleDbCommand)CreateCmd("DELETE FROM tblStocks WHERE stock=?;", OleDbType.VarChar);
            delCmd.Parameters[0].Value = symbol;
            delCmd.ExecuteNonQuery();
            File.Move(DataJetDB.GetSecurityPath(symbol, false), DataJetDB.GetSecurityPath(id.ToString("0000"), false));

            string secPath = DataJetDB.GetSecurityPath(symbol, true);
            if (File.Exists(secPath))
                File.Move(secPath, DataJetDB.GetSecurityPath(id.ToString("0000"), true));

            MBlash.SetDbSig();
            MBlash.g_Log.WriteMsg($"Deleted {symbol.Quote1()}");
        }

        private static object _getValue(object obj) =>
            obj is null || obj.Equals("") ? Convert.DBNull : obj;

        private static int _acquireNewIndustryID(DataTable dt, int sectorId)
        {
            int newId = 0;
            foreach (DataRow r in dt.Select($"sector_num={sectorId}"))
            {
                int id = r.GetInt("industry_num");
                if (id > newId) newId = id;
            }
            return newId + 1;
        }

        private static int _saveSecInfo(XmlMap secInfo, int sectorId = 0, int industryId = 0)
        {
            if (secInfo is null) return 0;

            string tableName, itemName, keyName;
            if (sectorId == 0 && industryId == 0) { tableName = "tblStockSectors"; itemName = "sector_name"; keyName = "sector_num"; }
            else if (industryId == 0 && sectorId > 0) { tableName = "tblStockIndustries"; itemName = "industry_name"; keyName = "symbol_name"; }
            else if (industryId > 0 && sectorId > 0) { tableName = "tblStockCompanies"; itemName = "company_name"; keyName = "stock_symbol"; }
            else return 0;

            var dt = new DataTable();
            var cmd = (OleDbCommand)CreateCmd($"SELECT * FROM {tableName};");
            var da = new OleDbDataAdapter(cmd) { MissingSchemaAction = MissingSchemaAction.AddWithKey };
            da.Fill(dt);
            var cb = CreateCmdBuilder(da);

            int addCount = 0;
            var items = secInfo.GetNodes("item");
            for (int i = 0; i < items.Length; i++)
            {
                var secData = items[i];
                string cn = (string)secData.GetValue("name");
                if (string.IsNullOrEmpty(cn)) continue;
                if (sectorId > 0 && industryId > 0 && ((string)secData.GetValue("symbol")).Contains(".")) continue;

                var dr = dt.Rows.Find(secData.GetValue("symbol"));
                if (dr is null)
                {
                    dr = dt.NewRow();
                    dr[keyName] = secData.GetValue("symbol");
                    dr[itemName] = secData.GetValue("name");
                    dr["create_date"] = DateTime.Today;
                    dt.Rows.Add(dr);
                    addCount++;
                }
                if (sectorId > 0 && industryId > 0) { dr["sector_num"] = sectorId; dr["industry_num"] = industryId; }
                else if (sectorId > 0)
                {
                    int id = dr.GetInt("industry_num");
                    if (id == 0)
                    {
                        dr["sector_num"] = sectorId;
                        id = _acquireNewIndustryID(dt, sectorId);
                        dr["industry_num"] = id;
                    }
                    var itemMap = secInfo.GetItem($"/industries/item[symbol='{secData.GetValue("symbol")}']");
                    itemMap.AddNode("id", id.ToString());
                }
            }
            da.Update(dt);
            cb.Dispose();
            return addCount;
        }

        public static void DownloadSecurityList() =>
            ProgressMonitor.Create("Downloading Security List", new WaitCallback(_downloadSecurityList));

        public static void _downloadSecurityList(object state)
        {
            var pa = (ProgressMonArg)state;
            DataProvider dp = new DpYahoo();
            int newCount = 0, sectorCount = 0;

            var sectorList = new List<Dictionary<string, object>>
            {
                new() { ["NAME"]="Financial",      ["ID"]=4, ["URL"]="https://finance.yahoo.com/industries/financial" },
                new() { ["NAME"]="Healthcare",     ["ID"]=5, ["URL"]="https://finance.yahoo.com/industries/healthcare" },
                new() { ["NAME"]="Services",       ["ID"]=7, ["URL"]="https://finance.yahoo.com/industries/services" },
                new() { ["NAME"]="Utilities",      ["ID"]=9, ["URL"]="https://finance.yahoo.com/industries/utilities" },
                new() { ["NAME"]="Industrial Goods",["ID"]=6,["URL"]="https://finance.yahoo.com/industries/industrial_goods" },
                new() { ["NAME"]="Basic Materials", ["ID"]=1,["URL"]="https://finance.yahoo.com/industries/basic_materials" },
                new() { ["NAME"]="Conglomerates",  ["ID"]=2, ["URL"]="https://finance.yahoo.com/industries/conglomerates" },
                new() { ["NAME"]="Consumer Goods", ["ID"]=3, ["URL"]="https://finance.yahoo.com/industries/consumer_goods" },
                new() { ["NAME"]="Technology",     ["ID"]=8, ["URL"]="https://finance.yahoo.com/industries/technology" },
            };

            pa.ProgressMon.SetRange(0f, sectorList.Count);
            pa.ProgressMon.SetMsg($"Downloading Sector Data: {sectorList.Count}");
            pa.ProgressMon.SetStart();

            foreach (var hash in sectorList)
            {
                pa.ProgressMon.Advance();
                int sectorId = (int)hash["ID"];
                pa.ProgressMon.SetMsg($"Downloading Sector '{hash["NAME"]}'");
                var industries = (XmlMap)dp.GetInfo("STATS", null, "industries", hash["URL"]);
                int savedCount = _saveSecInfo(industries, sectorId);
                if (savedCount > 0)
                    pa.ProgressMon.LogMsg($"Added {savedCount} new industries in sector '{hash["NAME"]}'");

                int industryCount = industries.Count;
                pa.ProgressMon.SetRange(0f, industryCount, 1);
                pa.ProgressMon.SetMsg("Downloading Industry Info", 1);
                pa.ProgressMon.SetStart(1);
                var industryData = industries.GetNodes("item");
                for (int j = 0; j < industryCount; j++)
                {
                    pa.ProgressMon.Advance(1);
                    pa.ProgressMon.SetMsg($"Downloading Industry '{industryData[j].GetValue("name")}'", 1);
                    int industryId = (int)industryData[j].GetValue("id");
                    var stocksData = (XmlMap)dp.GetInfo("STATS", (string)industryData[j].GetValue("path"), "stocks");
                    savedCount = _saveSecInfo(stocksData, sectorId, industryId);
                    if (savedCount > 0)
                        pa.ProgressMon.LogMsg($"Added {savedCount} new securities in industry '{industryData[j].GetValue("name")}'");
                    newCount += savedCount;
                }
                pa.ProgressMon.SetFinish(1);
            }
            pa.ProgressMon.LogMsg($"Added {newCount} new stocks");
            pa.ProgressMon.SetMsg($"Downloaded {sectorCount} sectors{(newCount > 0 ? $"({newCount} new stocks)" : "")}");
            pa.ProgressMon.SetFinish();
        }

        private static object _getDbValue(string rawValue, DbType dataType = DbType.Single)
        {
            if (string.IsNullOrEmpty(rawValue) || rawValue == "N/A" || rawValue == "NaN")
                return Convert.DBNull;
            try
            {
                switch (dataType)
                {
                    case DbType.Single:
                        char suffix = rawValue.LastChar();
                        if (suffix == 'B') return Convert.ToSingle(rawValue.Left(rawValue.Length - 1)) * 1000000f;
                        if (suffix == 'M') return Convert.ToSingle(rawValue.Left(rawValue.Length - 1)) * 1000f;
                        if (suffix == 'K') return Convert.ToSingle(rawValue.Left(rawValue.Length - 1));
                        if (suffix == '%') return Convert.ToSingle(rawValue.Left(rawValue.Length - 1));
                        return Convert.ToSingle(rawValue);
                    case DbType.DateTime:
                    case DbType.Date:
                        return Convert.ToDateTime(rawValue);
                    case DbType.String:
                        return rawValue;
                }
            }
            catch (Exception ex) { Debug.Print($"failed to convert data: {rawValue} ({ex.Message})"); }
            return Convert.DBNull;
        }

        public static int DownloadErInfo(int numDays)
        {
            ProgressMonitor.Create("Download ER Dates...", new WaitCallback(_downloadErInfo), numDays);
            return default;
        }

        private static void _downloadErInfo(object state)
        {
            var pa = (ProgressMonArg)state;
            int numDays = (int)pa.Arguments[0];
            var dp = DataSites.GetDataProvider(DataSite.Yahoo);
            const int backFillDays = 2;
            var erDate = DateTime.Now.Date.AddDays(-backFillDays);

            if (numDays < 0) { erDate = erDate.AddDays(numDays); numDays = -numDays; }

            pa.ProgressMon.SetRange(0f, numDays + backFillDays);
            pa.ProgressMon.SetStart();

            for (int i = 0; i < numDays + backFillDays; i++)
            {
                pa.ProgressMon.Advance();
                pa.ProgressMon.SetMsg($"Downloading Date {erDate:MM/dd/yyyy}");
                try
                {
                    var xf = (XmlFile)dp.GetInfo("EARNDATE", "", erDate);
                    var nodes = xf.XmlDoc.SelectNodes("/ER/Items/Item");
                    pa.ProgressMon.LogMsg($"Downloaded {nodes.Count} earn dates on {erDate:yy-MM-dd}");

                    foreach (XmlNode item in nodes)
                    {
                        string sym = item.SelectSingleNode("Symbol").InnerText;
                        if (sym.Contains(".")) continue;
                        pa.ProgressMon.SetMsg($"Saving ER Info for {sym}...");
                        var drs = m_SecurityTable.Select($"stock='{sym}'");
                        if (drs.Length != 1) continue;
                        var newErDate = DateTime.Parse(item.SelectSingleNode("Date").InnerText);
                        var savedErDate = drs[0]["earndate"] is DBNull ? default : (DateTime)drs[0]["earndate"];
                        if (newErDate.Date == savedErDate.Date) continue;
                        var secXmlData = new SecurityXML(sym);
                        drs[0]["earndate"] = newErDate;
                        UpdateFields(drs[0], "earndate");
                        secXmlData.SetValue("Earning_Date", $"{newErDate:MMM d, yyyy}");
                        secXmlData.Save();
                        string msg = $"Update ER Date for '{sym}' to {newErDate:MM/dd/yyyy} from {savedErDate:MM/dd/yyyy}";
                        MBlash.g_Log.WriteMsg(msg);
                        pa.ProgressMon.LogMsg(msg);
                    }
                }
                catch { }
                erDate = erDate.AddDays(1d);
            }
            pa.ProgressMon.SetFinish();
        }

        public static bool DownloadKeyStats(string symbol)
        {
            string[] fields = new string[] { };
            DataProvider dp = new DpYahoo();
            var mp = (XmlMap)dp.GetInfo("KEYSTATS", symbol);
            if (mp is null) return false;

            var dr = GetSecurityData(symbol);
            try
            {
                dr["trailing_pe"] = _getDbValue((string)mp.GetValue("Trailing P/E (ttm, intraday)"));
                var child = (XmlMap)mp.GetValue("Forward P/E");
                dr["forward_pe"] = _getDbValue((string)child.GetValue("Value"));
                dr["peg_ratio"] = _getDbValue((string)mp.GetValue("PEG Ratio (5 yr expected)"));
                dr["profit_margin"] = _getDbValue((string)mp.FindValue("Profit Margin (ttm)"));
                dr["operating_margin"] = _getDbValue((string)mp.GetValue("Operating Margin (ttm)"));
                dr["roa"] = _getDbValue((string)mp.GetValue("Return on Assets (ttm)"));
                dr["roe"] = _getDbValue((string)mp.GetValue("Return on Equity (ttm)"));
                dr["revenue"] = _getDbValue((string)mp.GetValue("Revenue (ttm)"));
                dr["revenue_growth"] = _getDbValue((string)mp.GetValue("Qtrly Revenue Growth (yoy)"));
                dr["gross_profit"] = _getDbValue((string)mp.GetValue("Gross Profit (ttm)"));
                _addFields(ref fields, "trailing_pe", "forward_pe", "peg_ratio", "profit_margin", "operating_margin", "roa", "roe", "revenue", "revenue_growth", "gross_profit");

                dr["ebitda"] = _getDbValue((string)mp.GetValue("EBITDA (ttm)"));
                dr["net_income"] = _getDbValue((string)mp.GetValue("Net Income Avl to Common (ttm)"));
                dr["diluted_eps"] = _getDbValue((string)mp.GetValue("Diluted EPS (ttm)"));
                dr["earnings_growth"] = _getDbValue((string)mp.GetValue("Qtrly Earnings Growth (yoy)"));
                dr["total_cash"] = _getDbValue((string)mp.GetValue("Total Cash (mrq)"));
                dr["total_debt"] = _getDbValue((string)mp.GetValue("Total Debt (mrq)"));
                dr["debt_to_equity"] = _getDbValue((string)mp.GetValue("Total Debt/Equity (mrq)"));
                dr["current_ratio"] = _getDbValue((string)mp.GetValue("Current Ratio (mrq)"));
                dr["book_value"] = _getDbValue((string)mp.GetValue("Book Value Per Share (mrq)"));
                dr["operating_cash"] = _getDbValue((string)mp.GetValue("Operating Cash Flow (ttm)"));
                _addFields(ref fields, "ebitda", "net_income", "diluted_eps", "earnings_growth", "total_cash", "total_debt", "debt_to_equity", "current_ratio", "book_value", "operating_cash");

                dr["free_cash"] = _getDbValue((string)mp.GetValue("Levered Free Cash Flow (ttm)"));
                dr["beta"] = _getDbValue((string)mp.GetValue("Beta"));
                dr["shares_outstanding"] = _getDbValue((string)mp.GetValue("Shares Outstanding"));
                dr["shares_float"] = _getDbValue((string)mp.GetValue("Float"));
                dr["insider_held"] = _getDbValue((string)mp.GetValue("% Held by Insiders"));
                dr["institution_held"] = _getDbValue((string)mp.GetValue("% Held by Institutions"));
                child = (XmlMap)mp.GetValue("Shares Short");
                dr["shares_short"] = _getDbValue((string)child.GetValue("Value"));
                child = (XmlMap)mp.GetValue("Short Ratio");
                dr["short_ratio"] = _getDbValue((string)child.GetValue("Value"));
                child = (XmlMap)mp.GetValue("Short % of Float");
                dr["short_to_float"] = _getDbValue((string)child.GetValue("Value"));
                dr["short_date"] = _getDbValue((string)child.GetValue("Date"), DbType.DateTime);
                _addFields(ref fields, "free_cash", "beta", "shares_outstanding", "shares_float", "insider_held", "institution_held", "shares_short", "short_ratio", "short_to_float", "short_date");

                dr["prior_shares_short"] = _getDbValue((string)mp.GetValue("Shares Short (prior month)"));
                dr["forward_dividend"] = _getDbValue((string)mp.GetValue("Forward Annual Dividend Rate"));
                dr["trailing_dividend"] = _getDbValue((string)mp.FindValue("Trailing Annual Dividend Yield", 1));
                dr["average_yield"] = _getDbValue((string)mp.GetValue("5 Year Average Dividend Yield"));
                dr["payout_ratio"] = _getDbValue((string)mp.GetValue("Payout Ratio"));
                dr["exdividend_date"] = _getDbValue((string)mp.GetValue("Ex-Dividend Date"), DbType.DateTime);
                dr["keystats_date"] = DateTime.Now.Date;
                _addFields(ref fields, "prior_shares_short", "forward_dividend", "trailing_dividend", "average_yield", "payout_ratio", "exdividend_date", "keystats_date");

                UpdateFields(dr, fields);
                return true;
            }
            catch { Debug.Print($"{symbol}: failed to download keystats"); return false; }
        }

        public static DataSite UpdateSecurityWeekly(string symbol, RatingData rd = null)
        {
            var retInt = DataSite.None;
            var dr = GetSecurityData(symbol);
            if (rd is not null && dr is null) return default;
            if (dr.GetInt("sector_num") == 0)
                return DataSite.Yahoo | DataSite.MarketWatch | DataSite.MSMoney | DataSite.Barrons;

            var secXmlData = new SecurityXML(symbol);
            int scouter = 0;
            string ratings;

            if (rd is null) { ratings = "0|"; var val = ratings.Split('|'); scouter = int.Parse(val[0]); ratings = val[1]; }
            else { scouter = rd.MSN_Scouter; ratings = rd.MSN_Ratings; }

            if (scouter > 0)
            {
                dr["msn_rating"] = scouter;
                UpdateFields(dr, "msn_rating");
                secXmlData.SetValue("MSN_Scouter", scouter);
            }

            if (!string.IsNullOrEmpty(ratings))
            {
                dr["msn_fundamental"] = ratings.Substring(0, 1);
                dr["msn_ownership"] = ratings.Substring(1, 1);
                dr["msn_valuation"] = ratings.Substring(2, 1);
                dr["msn_technical"] = ratings.Substring(3, 1);
                UpdateFields(dr, "msn_fundamental", "msn_ownership", "msn_valuation", "msn_technical");
                secXmlData.SetValue("MSN_Fundamental", dr["msn_fundamental"]);
                secXmlData.SetValue("MSN_Ownership", dr["msn_ownership"]);
                secXmlData.SetValue("MSN_Valuation", dr["msn_valuation"]);
                secXmlData.SetValue("MSN_Technical", dr["msn_technical"]);
                retInt |= DataSite.MSMoney;
            }

            secXmlData.Save();
            return retInt;
        }

        public static bool UpdateSecurityIntraData(string symbol, DateTime begDate)
        {
            try { MBlash.g_DataJetDb.SetWap(symbol, begDate); MBlash.g_DataJetDb.UpdateVolDist(symbol); return true; }
            catch { return false; }
        }

        public static bool DownloadPowerRating(string symbol) => true;

        public static void DownloadDailyQuotes(DataSite source, DataSite destination, DateTime lastDate)
        {
            RefreshTable();
            string title = $"Daily Quotes from {DataSites.GetDataProvider(source).SiteName}";
            ProgressMonitor.Create(title, new WaitCallback(_downloadDailyQuotes), source, destination, lastDate);
        }

        private static void _downloadDailyQuotes(object state)
        {
            ProgressMonArg pa = (ProgressMonArg)state;
            pa.ProgressMon.Abortable = true;
            var source = (DataSite)(int)pa.Arguments[0];
            var destination = (DataSite)(int)pa.Arguments[1];
            var lastDate = (DateTime)pa.Arguments[2];
            var dp = DataSites.GetDataProvider(source);
            int updateCount = 0;

            pa.ProgressMon.SetRange(0f, m_SecurityTable.Rows.Count);
            pa.ProgressMon.SetMsg("Start downloading stock quotes...");

            foreach (DataRow dr in m_SecurityTable.Rows)
            {
                if ((DateTime)MTools.GetItemValue(dr["dailyend"], DateTime.MinValue) < lastDate)
                {
                    pa.ProgressMon.SetMsg($"Downloading daily quotes for {dr["stock"]}...");
                    var quotes = dp.GetHistoryQuotes(dr.GetString("stock"), false,
                        ((DateTime)dr["dailyend"]).AddDays(1d), lastDate);
                    int savedCount = DataSites.SaveQuotes(dr.GetString("stock"), false, quotes);
                    if (savedCount == 0)
                        pa.ProgressMon.LogMsg($"No data available for {dr["stock"]} to update");
                }
                else
                {
                    pa.ProgressMon.SetMsg($"{dr["stock"]} was already updated");
                    updateCount++;
                }
                pa.ProgressMon.Advance();
            }
            pa.ProgressMon.SetMsg($"Downloaded daily quotes for {updateCount} out of {m_SecurityTable.Rows.Count} stocks");
            pa.ProgressMon.SetFinish();
        }

        public static bool IsUpdated(ref DateTime minDate, ref DateTime maxDate)
        {
            var cmd = (OleDbCommand)CreateCmd(
                "SELECT MIN(stat_date) AS mindate, MAX(stat_date) AS maxdate FROM tblStocks WHERE id<30000 AND industry_num>=? AND stat_date<=?;",
                OleDbType.SmallInt, OleDbType.Date);
            cmd.Parameters[0].Value = MBlash.INTRADAY_INDUSTRY;
            cmd.Parameters[1].Value = MBlash.Calendar.MaxHistoryDate();
            var dr = GetDataRow(cmd);
            minDate = (DateTime)dr["mindate"];
            maxDate = (DateTime)dr["maxdate"];
            return maxDate >= MBlash.Calendar.MaxHistoryDate() && minDate == maxDate;
        }

        public static bool SetDownloadDate(DateTime lastDate)
        {
            var cmd = (OleDbCommand)CreateCmd(
                "SELECT COUNT(*) AS notupdated FROM tblStocks WHERE id<30000 AND industry_num>=? AND stat_date<?;",
                OleDbType.SmallInt, OleDbType.Date);
            cmd.Parameters[0].Value = MBlash.INTRADAY_INDUSTRY;
            cmd.Parameters[1].Value = lastDate;
            var dr = GetDataRow(cmd);
            if (dr.GetInt("notupdated") <= DownloadThreshold) { LastUpdatedDate = lastDate; return true; }
            return false;
        }

        private static QuoteSeries _getIntradayQuotes(string symbol, DateTime begDate, DateTime endDate)
        {
            var quotes = new QuoteSeries[3];
            var dp = new DataProvider[3];
            dp[0] = DataSites.GetDataProvider(DataSite.QuoteTracker);
            dp[1] = DataSites.GetDataProvider(DataSite.IntractiveBroker);
            dp[2] = DataSites.GetDataProvider(DataSite.ProphetFinance);

            int numDays = MBlash.Calendar.GetDateSpan(begDate, endDate);
            if (numDays > 20) return dp[1].GetHistoryQuotes(symbol, true, begDate, endDate);

            int numQuotes = numDays * 380;
            int numQuotes2 = numDays * 370;
            var lastTime = endDate.Date + new TimeSpan(15, 36, 0);
            int maxCountIndex = -1, maxCount = 0;

            for (int i = 0; i <= 2; i++)
            {
                quotes[i] = dp[i].GetHistoryQuotes(symbol, true, begDate, endDate);
                if (quotes[i] is null || quotes[i].Count == 0) continue;
                if (quotes[i].Count > numQuotes) return quotes[i];
                var lastQuote = quotes[i].Last;
                if (quotes[i].Count > numQuotes2 && lastQuote.T > lastTime) return quotes[i];
                var firstQuote = quotes[i][0];
                if (quotes[i].Count > maxCount && firstQuote.T.Date == begDate.Date)
                { maxCount = quotes[i].Count; maxCountIndex = i; }
            }
            return maxCount > 0 ? quotes[maxCountIndex] : default;
        }

        private static bool _isCompany(int industryNum) =>
            industryNum > MBlash.INTRADAY_INDUSTRY && industryNum != 425 && industryNum != 426 && industryNum != 427;

        public static void DownloadData(DateTime lastDate, bool lastRun)
        {
            CollectingData = true;
            DownloadErInfo(5);
            MBlash.g_BlashWin.ConnectTwsIB();
            RefreshTable();
            ProgressMonitor.Create("Downloading Daily Data", new WaitCallback(_downloadData), lastDate, lastRun);
        }

        private void _repairDB(string symbol, bool intraday)
        {
            string dbPath = DataJetDB.GetSecurityPath(symbol, intraday);
            string bakPath = dbPath + ".bak";
            if (File.Exists(bakPath)) File.Delete(bakPath);
            File.Move(dbPath, bakPath);
            MBlash.JetDbExt.CompactDatabase(bakPath, dbPath);
            if (MBlash.JetDbExt.IsTableInDb(dbPath, "MSysCompactError"))
            {
                MBlash.JetDbExt.DeleteTable(dbPath, "MSysCompactError");
                var cmd = DataJetDB.CreateOleDbCommand(symbol, "DELETE FROM tblIntrday WHERE dateint<100", false);
                cmd.ExecuteNonQuery();
            }
        }

        private static void _downloadData(object state)
        {
            var pa = (ProgressMonArg)state;
            pa.ProgressMon.Abortable = true;
            var lastDate = (DateTime)pa.Arguments[0];
            bool lastRun = (bool)pa.Arguments[1];

            int updateCount = 0;
            string intradownMsg = "", dailydownMsg = "", otherdownMsg = "", statsUpdateMsg = "";

            pa.ProgressMon.SetRange(0f, m_SecurityTable.Rows.Count);
            pa.ProgressMon.SetStart();
            pa.ProgressMon.SetMsg("Start downloading stock data...");

            foreach (DataRow dr in m_SecurityTable.Rows)
            {
                int dailyCount = 0;
                bool dailyDownloaded, intraDownloaded, pRateDownloaded = true, weeklyDownloaded = true, keystatsDownloaded = true;

                var dailyEnd = (DateTime)MTools.GetItemValue(dr["dailyend"], DateTime.MinValue);
                if (dailyEnd < lastDate)
                {
                    dailyDownloaded = false;
                    pa.ProgressMon.SetMsg($"Downloading daily quotes for '{dr["stock"]}'");
                    var quotes = DataSites.DownloadQuotes(dr.GetString("stock"), false,
                        DateTime.Parse(dr["dailyend"].ToString()).AddDays(1d), lastDate);
                    if (quotes is not null)
                    {
                        dailyCount = DataSites.SaveQuotes(dr.GetString("stock"), false, quotes);
                        dailyDownloaded = quotes.Statistics.MaxTime.Date == lastDate && dailyCount > 0;
                    }
                }
                else dailyDownloaded = true;

                if (!dailyDownloaded)
                { dailydownMsg += $"{dr["stock"]},"; pa.ProgressMon.LogMsg($"Missing daily data: {dr["stock"]}"); }

                var intraEnd = (DateTime)MTools.GetItemValue(dr["intraend"], DateTime.MinValue);
                DateTime begDate, endDate;
                if (intraEnd < lastDate)
                {
                    intraDownloaded = false;
                    begDate = MBlash.Calendar.GetMaxDayBefore(DateTime.Now, 250U);
                    begDate = MBlash.Calendar.GetMinDayAfter(
                        ((DateTime)MTools.GetItemValue(dr["intraend"], begDate)).AddDays(1d));
                    endDate = MBlash.Calendar.GetMinDayAfter(begDate, 10U);
                    endDate = endDate < lastDate ? endDate : lastDate;
                    pa.ProgressMon.SetMsg($"Downloading intra quotes for '{dr["stock"]}' from {begDate:MM/dd} to {endDate:MM/dd}");
                    var quotes = DataSites.DownloadQuotes(dr.GetString("stock"), true, begDate, endDate);
                    if (quotes is not null)
                    {
                        long savedCount = DataSites.SaveQuotes(dr.GetString("stock"), true, quotes);
                        intraDownloaded = quotes.Statistics.MaxTime.Date == lastDate && savedCount > 0L;
                    }
                }
                else intraDownloaded = true;

                if (!intraDownloaded)
                { intradownMsg += $"{dr["stock"]},"; pa.ProgressMon.LogMsg($"Missing intra data: {dr["stock"]}"); }

                var intraDate = (DateTime)MTools.GetItemValue(dr["intra_date"], DateTime.MinValue);
                if (intraDate < lastDate && dailyDownloaded && intraDownloaded)
                {
                    pa.ProgressMon.SetMsg($"Updating intra data for '{dr["stock"]}'");
                    begDate = (DateTime)MTools.GetItemValue(dr["intra_date"], MBlash.Calendar.MinDate);
                    if (begDate > MBlash.Calendar.MinDate) begDate = begDate.AddDays(1d);
                    if (UpdateSecurityIntraData(dr.GetString("stock"), begDate))
                    { dr["intra_date"] = lastDate; UpdateFields(dr, "intra_date"); }
                }

                var statDate = (DateTime)MTools.GetItemValue(dr["stat_date"], DateTime.MinValue);
                if (statDate < lastDate && dailyDownloaded && intraDownloaded)
                {
                    pa.ProgressMon.SetMsg($"Updating '{dr["stock"]}' to {lastDate:MMM d, yyyy} ({dailyCount} days)");
                    if (UpdateSecurityDaily(dr.GetString("stock")))
                    { dr["stat_date"] = lastDate; UpdateFields(dr, "stat_date"); }
                    else
                    { statsUpdateMsg += $"{dr["stock"]},"; pa.ProgressMon.LogMsg($"Failed to update data: {dr["stock"]}"); }
                }

                if (!keystatsDownloaded)
                    pa.ProgressMon.LogMsg($"Failed to update key stats: {dr["stock"]}");
                if (!weeklyDownloaded)
                { otherdownMsg += $"{dr["stock"]},"; pa.ProgressMon.LogMsg($"Failed to update weekly data: {dr["stock"]}"); }

                var statDate2 = (DateTime)MTools.GetItemValue(dr["stat_date"], DateTime.MinValue);
                var intraDate2 = (DateTime)MTools.GetItemValue(dr["intra_date"], DateTime.MinValue);
                if (intraDownloaded && dailyDownloaded && pRateDownloaded && weeklyDownloaded && keystatsDownloaded &&
                    statDate2 == lastDate && intraDate2 == lastDate)
                {
                    updateCount++;
                    var compactDate = (DateTime)MTools.GetItemValue(dr["compact_date"], DateTime.MinValue);
                    if ((lastDate - compactDate).TotalDays > 90 && lastDate.DayOfWeek == DayOfWeek.Wednesday)
                    {
                        pa.ProgressMon.SetMsg($"Compacting database for '{dr["stock"]}'");
                        if (MBlash.JetDbExt.CompactDatabase(DataJetDB.GetSecurityPath(dr.GetString("stock"), false), ""))
                        { dr["compact_date"] = lastDate; UpdateFields(dr, "compact_date"); }
                    }
                }

                if (pa.ProgressMon.IsAborting) { AutoDownloadCanceled = true; pa.ProgressMon.SetAbort(); break; }
                pa.ProgressMon.Advance();
            }

            if (updateCount > 0) MBlash.SetDbSig();
            pa.ProgressMon.SetMsg($"Downloaded daily data {updateCount} out of {m_SecurityTable.Rows.Count} stocks");
            pa.ProgressMon.SetFinish();
            CollectingData = false;

            if (MBlash.g_Mail is not null)
                MBlash.g_Mail.AddLine($"{DateTime.Now} {updateCount} out of {m_SecurityTable.Rows.Count} securities updated");

            if (!SetDownloadDate(lastDate) && !lastRun) return;

            if (!string.IsNullOrEmpty(intradownMsg)) intradownMsg = "Missing intra data: " + intradownMsg;
            if (!string.IsNullOrEmpty(dailydownMsg)) dailydownMsg = "Missing daily data: " + dailydownMsg;
            if (!string.IsNullOrEmpty(statsUpdateMsg)) statsUpdateMsg = "Missing stats: " + statsUpdateMsg;
            if (!string.IsNullOrEmpty(otherdownMsg)) otherdownMsg = "Missing weekly data: " + otherdownMsg;

            string msg = "";
            if (!string.IsNullOrEmpty(intradownMsg)) msg += intradownMsg + "\r\n";
            if (!string.IsNullOrEmpty(dailydownMsg)) msg += dailydownMsg + "\r\n";
            if (!string.IsNullOrEmpty(statsUpdateMsg)) msg += statsUpdateMsg + "\r\n";
            if (!string.IsNullOrEmpty(otherdownMsg)) msg += otherdownMsg + "\r\n";

            if (MBlash.g_Mail is not null)
            {
                string subject = LastUpdatedDate < lastDate
                    ? $"BLASH failed to update data on {lastDate:MM/dd/yyyy}"
                    : $"BLASH data updated to {lastDate:MM/dd/yyyy}";
                if (!string.IsNullOrEmpty(msg)) MBlash.g_Mail.AddLine("\r\n" + msg);
                string moreMsg = null;
                bool abortSleep = MBlash.PrepareToSleep(ref moreMsg);
                if (abortSleep) MBlash.g_Mail.AddLine("\r\n" + moreMsg);
                MBlash.g_Mail.Send(subject);
                if (abortSleep) return;

                int timeout = (int)Math.Round(1000d * double.Parse(MBlash.g_Config.GetString("System", "SleepWait")));
                Thread.Sleep(timeout);
                string sleepMode = MBlash.g_Config.GetString("System", "SleepMode").Trim().ToUpper();
                if (sleepMode == "S3") Application.SetSuspendState(PowerState.Suspend, true, false);
                else if (sleepMode == "S4") Application.SetSuspendState(PowerState.Hibernate, true, false);
            }
            else if (!string.IsNullOrEmpty(msg))
            {
                MessageBox.Show(msg);
            }
        }

        public static void _updateVol(string symbol)
        {
            var cnn = DataJetDB.CreateOleDbConnection(symbol, false, false);
            var cmd = cnn.CreateCommand();
            cmd.CommandText = "UPDATE tblDaily SET volume = volume/100 WHERE dateint>=12188;";
            int nRecord = cmd.ExecuteNonQuery();
            cnn.Close();
            Debug.Print(nRecord.ToString());
        }

        public static bool UpdateSecurity(string symbol, bool onServer)
        {
            try
            {
                UpdateSecurityDaily(symbol);
                DownloadPowerRating(symbol);
                DownloadKeyStats(symbol);
                if (onServer) { UpdateSecurityWeekly(symbol); UpdateSecurityIntraData(symbol, MBlash.Calendar.MinDate); MBlash.SetDbSig(); }
                return true;
            }
            catch { return false; }
        }

        public static bool AddSplit(string symbol, DateTime splitDate, short newInt, short oldInt)
        {
            try
            {
                var cmd = (OleDbCommand)CreateCmd(
                    "INSERT INTO tblSplits(stock, dateint, [date], newint, oldint) VALUES(?,?,?,?,?);",
                    OleDbType.VarChar, OleDbType.Integer, OleDbType.Date, OleDbType.SmallInt, OleDbType.SmallInt);
                cmd.Parameters[0].Value = symbol;
                cmd.Parameters[1].Value = MarketCalendar.DateToInt(splitDate);
                cmd.Parameters[2].Value = splitDate;
                cmd.Parameters[3].Value = newInt;
                cmd.Parameters[4].Value = oldInt;
                cmd.ExecuteNonQuery();
                MBlash.g_SplitTable.DeleteRatio(symbol);
                if (!MBlash.g_ClientSession.Active)
                { UpdateSecurityIntraData(symbol, MBlash.Calendar.MinDate); UpdateSecurityDaily(symbol); }
            }
            catch { return false; }
            if (MBlash.g_ClientSession.Active)
                MBlash.g_ClientSession.Execute(Blash.SessionCommand.AddSplit, symbol, splitDate, newInt, oldInt);
            return true;
        }

        public static void RenameSecurity(string oldName, string newName)
        {
            if (!File.Exists(DataJetDB.GetSecurityPath(oldName, false))) return;

            void exec(string sql)
            {
                var cmd = (OleDbCommand)CreateCmd(sql, OleDbType.VarChar, OleDbType.VarChar);
                cmd.Parameters[0].Value = newName; cmd.Parameters[1].Value = oldName; cmd.ExecuteNonQuery();
            }
            exec("UPDATE tblStocks SET stock=? WHERE stock=?;");
            exec("UPDATE tblSplits SET stock=? WHERE stock=?;");
            exec("UPDATE tblStockCompanies SET stock_symbol=? WHERE stock_symbol=?;");
            File.Move(DataJetDB.GetSecurityPath(oldName, false), DataJetDB.GetSecurityPath(newName, false));
            if (File.Exists(SecurityXML.FilePath(oldName)))
                File.Move(SecurityXML.FilePath(oldName), SecurityXML.FilePath(newName));
            string secPath = DataJetDB.GetSecurityPath(oldName, true);
            if (File.Exists(secPath)) File.Move(secPath, DataJetDB.GetSecurityPath(newName, true));
            DataJetDB.RefreshLinks(newName, false);
            MBlash.SetDbSig();
            MBlash.g_Log.WriteMsg($"Renamed {oldName.Quote1()} to {newName.Quote1()}");
        }

        public static void DownloadWeeklyData()
        {
            RefreshTable();
            ProgressMonitor.Create("Downloading Weekly Data", new WaitCallback(_downloadWeeklyData));
        }

        private static void _downloadWeeklyData(object state)
        {
            var pa = (ProgressMonArg)state;
            pa.ProgressMon.SetRange(0f, m_SecurityTable.Rows.Count);
            pa.ProgressMon.SetMsg("Start downloading weekly data...");
            pa.ProgressMon.SetStart();
            foreach (DataRow dr in m_SecurityTable.Rows)
            {
                if (!(dr["weekly_date"] is DBNull))
                {
                    var d = (DateTime)dr["weekly_date"];
                    if (dr.GetInt("sector_num") > 0 && _isCompany(dr.GetInt("industry_num")) && (DateTime.Now.Date - d).TotalDays > 1d)
                    {
                        pa.ProgressMon.SetMsg($"Updating weekly data for '{dr["stock"]}'");
                        UpdateSecurityWeekly(dr.GetString("stock"));
                        dr["weekly_date"] = DateTime.Now.Date;
                        UpdateFields(dr, "weekly_date");
                    }
                }
                pa.ProgressMon.Advance();
            }
            pa.ProgressMon.SetMsg("Updated weekly data");
            pa.ProgressMon.SetFinish();
        }

        public static DateTime GetMinIntraDate(DataSite ds)
        {
            var dp = DataSites.GetDataProvider(ds);
            return ds switch
            {
                DataSite.IntractiveBroker or DataSite.ProphetFinance =>
                    MBlash.Calendar.GetMaxDayBefore(MBlash.Calendar.MaxHistoryDate(), (uint)dp.MaxIntradays),
                _ => MBlash.Calendar.MinDate
            };
        }

        public static DateTime GetLastCheckingDate() =>
            (DateTime)GetDataRow("SELECT MIN(validation_date) as min_date FROM tblStocks WHERE id<30000;")["min_date"];

        public static float GetLastPrice(string symbol) => (float)GetSecurityData(symbol)["last"];

        public class ReturnValue
        {
            public int NumberValidationDates;
            public int NumberMissingDatesFound;
            public int NumberCheckedDates;
            public int NumberMissingDatesNotFixed;
            public void Reset() { NumberValidationDates = NumberMissingDatesFound = NumberCheckedDates = NumberMissingDatesNotFixed = 0; }
        }

        public static void DownloadQuotes(string symbol, DataSite source, DataSite destination, DateTime begDate, DateTime endDate)
        {
            var retval = new ReturnValue();
            ProgressMonitor.Create($"Downloading intraday quotes for '{symbol}'",
                new WaitCallback(_downloadQuotes), symbol, true, source, destination, begDate, retval);
        }

        public static void _downloadQuotes(object state)
        {
            var pa = (ProgressMonArg)state;
            string symbol = (string)pa.Arguments[0];
            bool intraday = (bool)pa.Arguments[1];
            var source = (DataSite)(int)pa.Arguments[2];
            var destination = (DataSite)(int)pa.Arguments[3];
            var begDate = (DateTime)pa.Arguments[4];
            var endDate = default(DateTime);
            var retval = (ReturnValue)pa.Arguments[5];
            retval.Reset();
            int levelIndex = pa.TaskLevel;

            if (levelIndex == 0)
                pa.ProgressMon.SetMsg($"Checking downloaded data for '{symbol}'", levelIndex);

            DataTable dt;
            if (intraday)
            {
                var minDate = MBlash.GetMinIntraDownloadDate(source);
                if (begDate < minDate) begDate = minDate;
                var sec = SecurityCache.Security(symbol);
                if (begDate < sec.DailyBeg) begDate = sec.DailyBeg;
                dt = MBlash.g_DataJetDb.GetSecurityMissingDates(symbol, true, begDate);
            }
            else dt = MBlash.g_DataJetDb.GetSecurityMissingDates(symbol, false);

            retval.NumberValidationDates = MBlash.Calendar.GetDateSpan(begDate, DateTime.Now.Date);

            if (dt.Rows.Count == 0)
            {
                retval.NumberMissingDatesFound = 0;
                if (levelIndex == 0)
                {
                    pa.ProgressMon.SetStart(levelIndex);
                    pa.ProgressMon.SetFinish(levelIndex);
                    pa.ProgressMon.SetMsg($"Security '{symbol}' has already up to date", levelIndex);
                }
                return;
            }
            retval.NumberMissingDatesFound = dt.Rows.Count;

            var dp = DataSites.GetDataProvider(source);
            int batchSize = dp.get_BatchSize(intraday);
            DataSites.GetDataStorage(destination);
            int updateCount = 0, index = 0;

            pa.ProgressMon.SetRange(0f, dt.Rows.Count, levelIndex);
            pa.ProgressMon.SetStart(levelIndex);
            pa.ProgressMon.SetMsg($"Start downloading intraday quotes for '{symbol}'...", levelIndex);

            do
            {
                begDate = (DateTime)dt.Rows[index]["date"];
                int controlNum = (int)dt.Rows[index]["number"];
                int batchCount = 0;
                do
                {
                    if ((int)dt.Rows[index]["number"] == controlNum && batchCount < batchSize)
                    { endDate = (DateTime)dt.Rows[index]["date"]; batchCount++; controlNum++; index++; }
                    else break;
                } while (index < dt.Rows.Count);

                pa.ProgressMon.SetMsg($"Downloading quotes from {MTools.FmtDate(begDate)} to {MTools.FmtDate(endDate)}", levelIndex);
                var quotes = dp.GetHistoryQuotes(symbol, intraday, begDate, endDate);

                if (quotes is null)
                {
                    retval.NumberMissingDatesNotFixed += MBlash.Calendar.GetDateSpan(begDate, endDate);
                    pa.ProgressMon.LogMsg($"No quotes downloaded for '{symbol}' between {begDate:MM/dd/yy} and {endDate:MM/dd/yy}");
                }
                else
                {
                    retval.NumberCheckedDates += MBlash.Calendar.GetDateSpan(begDate, endDate);
                    pa.ProgressMon.SetMsg($"Saving {quotes.Count} quotes ({begDate:MM/dd/yy}-{endDate:MM/dd/yy})", levelIndex);
                    int savedCount = DataSites.SaveQuotes(symbol, intraday, quotes);
                    pa.ProgressMon.LogMsg($"Saved {savedCount}/{quotes.Count} quotes for '{symbol}' between {quotes[0].T:MM/dd/yy} and {quotes.Last.T:MM/dd/yy}");
                    updateCount += batchCount;
                }
                pa.ProgressMon.Skip(batchCount, levelIndex);
                if (pa.ProgressMon.IsAborting) { pa.ProgressMon.SetAbort(); break; }
            } while (index < dt.Rows.Count);

            string msg = $"Downloaded {updateCount}/{dt.Rows.Count} days intraday quotes for '{symbol}'";
            pa.ProgressMon.LogMsg(msg);
            pa.ProgressMon.SetMsg(msg, levelIndex);
            pa.ProgressMon.SetFinish(levelIndex);
            dt.Dispose();
        }

        public static int DownloadIntraQuotes(DataSite source, DataSite destination, DateTime begDate, DateTime endDate, bool dateCheck)
        {
            RefreshTable();
            string title = $"Downloading intraday quotes from {DataSites.GetDataProvider(source).SiteName}";
            ProgressMonitor.Create(title, new WaitCallback(_downloadIntraQuotes), source, destination, begDate, endDate, dateCheck);
            return default;
        }

        private static void _downloadIntraQuotes(object state)
        {
            var pa = (ProgressMonArg)state;
            pa.ProgressMon.Abortable = true;
            var source = (DataSite)(int)pa.Arguments[0];
            var destination = (DataSite)(int)pa.Arguments[1];
            var begDate0 = (DateTime)pa.Arguments[2];
            var endDate0 = (DateTime)pa.Arguments[3];
            bool dateCheck = (bool)pa.Arguments[4];
            var dp = DataSites.GetDataProvider(source);
            int updateCount = 0;

            pa.ProgressMon.SetRange(0f, m_SecurityTable.Rows.Count);
            pa.ProgressMon.SetMsg("Start downloading intraday quotes...");
            pa.ProgressMon.SetStart();

            foreach (DataRow dr in m_SecurityTable.Rows)
            {
                var intraEnd = (DateTime)MTools.GetItemValue(dr["intraend"], DateTime.MinValue);
                if ((dateCheck && intraEnd >= endDate0) || dr.GetInt("industry_num") < MBlash.INTRADAY_INDUSTRY)
                {
                    updateCount++;
                    pa.ProgressMon.SetMsg($"'{dr["stock"]}' is already up to date");
                }
                else
                {
                    var begDate = begDate0;
                    var endDate = endDate0;
                    if (begDate0 <= intraEnd)
                        begDate = MBlash.Calendar.GetMinDayAfter((DateTime)dr["intraend"]);

                    pa.ProgressMon.SetMsg($"Downloading intraday quotes for '{dr["stock"]}'...");
                    var quotes = dp.GetHistoryQuotes(dr.GetString("stock"), true, begDate, endDate);
                    int savedCount = DataSites.SaveQuotes(dr.GetString("stock"), true, quotes);
                    if (quotes is null)
                        pa.ProgressMon.SetMsg($"No data available for '{dr["stock"]}' to update");
                    else
                    {
                        if (savedCount < quotes.Count) m_DataFile.InsertQuotes(dr.GetString("stock"), true, quotes);
                        updateCount++;
                    }
                }
                if (pa.ProgressMon.IsAborting) { pa.ProgressMon.SetMsg("Downloading canceled"); pa.ProgressMon.SetAbort(); break; }
                pa.ProgressMon.Advance();
            }
            pa.ProgressMon.SetMsg($"Downloaded intraday quotes for {updateCount} out of {m_SecurityTable.Rows.Count} stocks");
            pa.ProgressMon.SetFinish();
        }

        public static int DownloadETFInfo(ref int newCount)
        {
            DataProvider dp = new DpYahoo();
            var etfMap = (XmlMap)dp.GetInfo("ETFLIST", "");
            if (etfMap is null) return 0;

            var updateCmd = (OleDbCommand)CreateCmd(
                "UPDATE tblStockCompanies SET sector_num=0,industry_num=80,company_name=?,revise_date=? WHERE stock_symbol=?",
                OleDbType.VarChar, OleDbType.Date, OleDbType.VarChar);
            var appendCmd = (OleDbCommand)CreateCmd(
                "INSERT INTO tblStockCompanies(stock_symbol,company_name,create_date,revise_date,sector_num,industry_num) VALUES(?,?,?,?,0,80)",
                OleDbType.VarChar, OleDbType.VarChar, OleDbType.Date, OleDbType.Date);

            var items = etfMap.GetNodes("item");
            newCount = 0;
            for (int i = 0; i < etfMap.Count; i++)
            {
                updateCmd.Parameters[0].Value = items[i].GetValue("name");
                updateCmd.Parameters[1].Value = DateTime.Now.Date;
                updateCmd.Parameters[2].Value = items[i].GetValue("symbol");
                if (updateCmd.ExecuteNonQuery() == 0)
                {
                    appendCmd.Parameters[0].Value = items[i].GetValue("symbol");
                    appendCmd.Parameters[1].Value = items[i].GetValue("name");
                    appendCmd.Parameters[2].Value = DateTime.Now.Date;
                    appendCmd.Parameters[3].Value = DateTime.Now.Date;
                    appendCmd.ExecuteNonQuery();
                    newCount++;
                }
            }
            return etfMap.Count;
        }

        public static bool DeleteDailyWatch(DateTime cutoff)
        {
            try
            {
                var cmd = (OleDbCommand)CreateCmd(
                    "UPDATE tblStocks SET trackdate=NULL, trackaction=NULL, trackprice=NULL WHERE trackdate<=?;",
                    OleDbType.Date);
                cmd.Parameters[0].Value = cutoff;
                cmd.ExecuteNonQuery();
            }
            catch { return false; }
            if (MBlash.g_ClientSession.Active)
                MBlash.g_ClientSession.Execute(Blash.SessionCommand.UpdateDailyWatch, cutoff);
            return true;
        }

        public static bool UpdateIssueIndustryRating(string symbol, int rating)
        {
            try
            {
                var cmd = (OleDbCommand)CreateCmd("UPDATE tblStocks SET industry_rating=? WHERE stock=?;",
                    OleDbType.Integer, OleDbType.VarChar);
                cmd.Parameters[0].Value = rating;
                cmd.Parameters[1].Value = symbol;
                cmd.ExecuteNonQuery();
            }
            catch { return false; }
            if (MBlash.g_ClientSession.Active)
                MBlash.g_ClientSession.Execute(Blash.SessionCommand.UpdateIndustryRating, symbol, rating);
            return true;
        }

        public static bool UpdateTransPosition(int transId, int posId)
        {
            try
            {
                var cmd = (OleDbCommand)CreateCmd(
                    "UPDATE tblTransactions SET position_id=? WHERE trans_id=?;",
                    OleDbType.Integer, OleDbType.Integer);
                cmd.Parameters[0].Value = posId;
                cmd.Parameters[1].Value = transId;
                cmd.ExecuteNonQuery();
            }
            catch (Exception ex) { Console.WriteLine(ex.Message); return false; }
            if (MBlash.g_ClientSession.Active)
                MBlash.g_ClientSession.Execute(Blash.SessionCommand.UpdateTransPosition, transId, posId);
            return true;
        }

        public static int AddSecurity(string symbol, int sectorID, int industryID, int secID, DateTime begDate, DataSite site)
        {
            DataProvider dp = DataSites.GetDataProvider(site);
            QuoteSeries quotes = dp.GetHistoryQuotes(symbol, false, begDate, DateTime.Now.Date);
            if (quotes is null) return 0;

            string dbPath = DataJetDB.GetSecurityPath(symbol, false);
            if (File.Exists(dbPath)) { MBlash.g_Log.WriteMsg($"Can't add {symbol} because file {dbPath} already exists"); return 0; }

            int largeDb = (decimal)quotes.Statistics.MaxQuote > MBlash.SMALLDB_MAX ? 2 : 0;
            var cmd = (OleDbCommand)CreateCmd(
                "INSERT INTO tblStocks(stock,sector_num,industry_num,id,largedb) VALUES(?,?,?,?,?);",
                OleDbType.VarChar, OleDbType.Integer, OleDbType.Integer, OleDbType.Integer, OleDbType.SmallInt);
            cmd.Parameters[0].Value = symbol; cmd.Parameters[1].Value = sectorID;
            cmd.Parameters[2].Value = industryID; cmd.Parameters[3].Value = secID; cmd.Parameters[4].Value = largeDb;
            if (cmd.ExecuteNonQuery() == 0) { MBlash.g_Log.WriteMsg($"Can't add {symbol} because it's been in database"); return 0; }

            File.Copy(DataJetDB.GetTemplatePath(false, largeDb > 0), dbPath);
            MBlash.JetDbExt.LinkTable(dbPath, "tblMarketDates", $";DATABASE={DataSource}", null);
            int retVal = DataSites.SaveQuotes(symbol, false, quotes);
            MBlash.g_Log.WriteMsg($"Added {symbol.Quote1()} with {quotes.Count} quotes from {MTools.FmtDate(quotes[quotes.Count - 1].T)} to {MTools.FmtDate(quotes[0].T)}");
            return retVal;
        }

        public static int AddBoeingVipSecurity(BoeingVIP vip, string fundName, string symbol, int secID, DateTime begDate)
        {
            const int SectorID = 0, IndustryID = 30;
            var quotes = vip.GetFundQuotes(fundName, begDate, DateTime.Now.Date);
            if (quotes is null) return 0;

            string dbPath = DataJetDB.GetSecurityPath(symbol, false);
            if (File.Exists(dbPath)) { MBlash.g_Log.WriteMsg($"Can't add {symbol} because file {dbPath} already exists"); return 0; }

            var cmd = (OleDbCommand)CreateCmd(
                "INSERT INTO tblStocks(stock,sector_num,industry_num,id,largedb,dailyonly,evenvolume) VALUES(?,?,?,?,?,?,?);",
                OleDbType.VarChar, OleDbType.Integer, OleDbType.Integer, OleDbType.Integer, OleDbType.SmallInt, OleDbType.Boolean, OleDbType.Boolean);
            cmd.Parameters[0].Value = symbol; cmd.Parameters[1].Value = SectorID;
            cmd.Parameters[2].Value = IndustryID; cmd.Parameters[3].Value = secID + 30000;
            cmd.Parameters[4].Value = 2; cmd.Parameters[5].Value = true; cmd.Parameters[6].Value = true;
            if (cmd.ExecuteNonQuery() == 0) { MBlash.g_Log.WriteMsg($"Can't add {symbol} because it's been in database"); return 0; }

            File.Copy(MBlash.g_Config.GetString("System", "SecurityBoeingVip"), dbPath);
            MBlash.JetDbExt.LinkTable(dbPath, "tblMarketDates", $";DATABASE={DataSource}", null);
            int retVal = DataSites.SaveQuotes(symbol, false, quotes);
            MBlash.g_Log.WriteMsg($"Added {symbol.Quote1()} with {quotes.Count} quotes from {MTools.FmtDate(quotes[quotes.Count - 1].T)} to {MTools.FmtDate(quotes[0].T)}");
            UpdateSecurityDaily(symbol, false);
            return retVal;
        }

        public static int RedownloadSecurityQuotes(string symbol, bool intraday, DateTime begDate, DateTime endDate)
        {
            var quotes = DataSites.DownloadQuotes(symbol, intraday, begDate, endDate);
            if (quotes is null) { MBlash.g_Log.WriteMsg($"Failed to download quotes for '{symbol}'"); return 0; }
            if (quotes.Count > 0)
            {
                MBlash.g_DataJetDb.DeleteQuotes(symbol, intraday, begDate, endDate);
                int savedCount = DataSites.SaveQuotes(symbol, intraday, quotes);
                UpdateSecurityDaily(symbol, true);
                MBlash.g_Log.WriteMsg($"Re-downloaded {savedCount} quotes starting {MTools.FmtDate(quotes.Statistics.MinTime)} for '{symbol}'");
                return savedCount;
            }
            return 0;
        }

        public static int UpdateHeldUnits(int accountId, int fundId, DateTime firstHeldDate, float shares)
        {
            OleDbCommand cmd;
            if (shares == 0f)
            {
                cmd = (OleDbCommand)CreateCmd("UPDATE tblBoeingTransactions SET units_held=0 WHERE account=? AND fund_id=?;",
                    OleDbType.Integer, OleDbType.Integer);
                cmd.Parameters[0].Value = accountId; cmd.Parameters[1].Value = fundId;
                return cmd.ExecuteNonQuery();
            }
            cmd = (OleDbCommand)CreateCmd("UPDATE tblBoeingTransactions SET units_held=0 WHERE account=? AND fund_id=? AND trans_date<?;",
                OleDbType.Integer, OleDbType.Integer, OleDbType.Date);
            cmd.Parameters[0].Value = accountId; cmd.Parameters[1].Value = fundId; cmd.Parameters[2].Value = firstHeldDate;
            cmd.ExecuteNonQuery();
            cmd = (OleDbCommand)CreateCmd("UPDATE tblBoeingTransactions SET units_held=units WHERE account=? AND fund_id=? AND activity=1 AND trans_date>?;",
                OleDbType.Integer, OleDbType.Integer, OleDbType.Date);
            cmd.Parameters[0].Value = accountId; cmd.Parameters[1].Value = fundId; cmd.Parameters[2].Value = firstHeldDate;
            cmd.ExecuteNonQuery();
            cmd = (OleDbCommand)CreateCmd("UPDATE tblBoeingTransactions SET units_held=? WHERE account=? AND fund_id=? AND activity=1 AND trans_date=?;",
                OleDbType.Single, OleDbType.Integer, OleDbType.Integer, OleDbType.Date);
            cmd.Parameters[0].Value = shares; cmd.Parameters[1].Value = accountId;
            cmd.Parameters[2].Value = fundId; cmd.Parameters[3].Value = firstHeldDate;
            return cmd.ExecuteNonQuery();
        }
    }
}

using Stock;
using System.Data;
using System.Data.OleDb;
using System.IO;
using WPSNET.Common;

namespace Blash
{
    public class DataJetDB : DataProvider, IDataStorage
    {
        private const string RO_ConnStr = "Provider=Microsoft.Jet.OLEDB.4.0;Data Source={0};Mode=Read|Share Deny Read|Share Deny Write";
        private const string RW_ConnStr = "Provider=Microsoft.Jet.OLEDB.4.0;Data Source={0};Mode=ReadWrite|Share Deny None";

        private static string   m_DataPath;
        private static string   m_DailyPath;
        private static string   m_IntraPath;
        private static string   m_ArchivePath;
        private static DateTime m_ArchiveCutoff;

        protected override void SetSecurityInfo(string symbol)
        {
            m_Security = SecurityCache.Security(symbol);
            m_Calendar = m_Security.Market.Calendar;
        }

        public override string SiteName => "JetDB Database";

        public static void Init(string dataPath, string intraPath, string dailyPath, string archivePath)
        {
            m_DataPath    = dataPath;
            m_IntraPath   = intraPath;
            m_DailyPath   = dailyPath;
            m_ArchivePath = archivePath;
            string text = MBlash.g_Config.GetString("Data", "ArchiveCutoff");
            if (!DateTime.TryParse(text, out m_ArchiveCutoff))
                m_ArchiveCutoff = default;
        }

        public static string GetSecurityPath(string symbol, bool intraday) =>
            intraday ? $"{m_IntraPath}{symbol}.01.mdb" : $"{m_DailyPath}{symbol}.mdb";

        public static OleDbConnection CreateOleDbConnection(string symbol, bool intraday, bool readOnly)
        {
            string connStr = string.Format(readOnly ? RO_ConnStr : RW_ConnStr, GetSecurityPath(symbol, intraday));
            var cnn = new OleDbConnection { ConnectionString = connStr };
            cnn.Open();
            return cnn;
        }

        public static OleDbCommand CreateOleDbCommand(string symbol, string sql, bool readOnly = false)
        {
            var cnn = CreateOleDbConnection(symbol, false, readOnly);
            return new OleDbCommand { Connection = cnn, CommandType = CommandType.Text, CommandText = sql };
        }

        public static OleDbCommand CreateOleDbCommand(OleDbConnection conn, string sql) =>
            new OleDbCommand { Connection = conn, CommandType = CommandType.Text, CommandText = sql };

        private static string _formatIntraName(int year, bool table) =>
            table ? $"tblYear{year:0000}" : $"qyYear{year:0000}";

        private static string _getIntraName(DateTime begDate, bool table)
        {
            if (begDate > m_ArchiveCutoff)
                return table ? "tblIntraday" : "qyIntraday";
            return _formatIntraName(begDate.Year, table);
        }

        private QuoteSeries _getQuotes(string symbol, bool intraday, DateTime begDate, DateTime endDate, ref DateTime batchEndDate)
        {
            OleDbConnection cnn;
            try { cnn = CreateOleDbConnection(symbol, false, true); }
            catch { return default; }

            string sql = intraday
                ? $"SELECT * FROM {_getIntraName(begDate, false)} WHERE [number]>=? AND [number]<=? ORDER BY [dateint],[timeint] ASC;"
                : "SELECT * FROM qyDaily WHERE [number]>=? AND [number]<=? ORDER BY [dateint] ASC;";

            short begNum = (short)m_Calendar.GetDateNum(begDate);
            short endNum = (short)m_Calendar.GetDateNum(endDate);

            var cmd = new OleDbCommand(sql, cnn);
            cmd.Parameters.Add("@0", OleDbType.Integer).Value = begNum;
            cmd.Parameters.Add("@1", OleDbType.Integer).Value = endNum;

            var dr     = cmd.ExecuteReader();
            var quotes = new QuoteSeries();

            if (dr.HasRows)
            {
                while (dr.Read())
                {
                    DateTime t = intraday
                        ? Convert.ToDateTime($"{dr["date"]} {dr["time"]}")
                        : Convert.ToDateTime(dr["date"]);
                    quotes.AddQuote(t, dr.GetFloat(dr.GetOrdinal("o")), dr.GetFloat(dr.GetOrdinal("h")), dr.GetFloat(dr.GetOrdinal("l")), dr.GetFloat(dr.GetOrdinal("c")), dr.GetFloat(dr.GetOrdinal("w")), dr.GetInt64(dr.GetOrdinal("v")));
                }
            }
            dr.Close();
            MTools.DisposeDbObject(cmd);
            MTools.DisposeDbObject(cnn);

            if (quotes.Count > 0) return quotes;

            batchEndDate = intraday && begDate <= m_ArchiveCutoff
                ? (endDate < new DateTime(begDate.Year, 12, 31) ? endDate : new DateTime(begDate.Year, 12, 31))
                : endDate;
            return default;
        }

        public QuoteSeries GetTailingQuotes(Security sec, bool intraday, uint numDays)
        {
            var cal     = sec.Market.Calendar;
            var endDate = cal.MaxHistoryDate();
            var begDate = cal.GetMaxDayBefore(endDate, numDays);
            if (intraday) { if (begDate < sec.IntraBeg) begDate = sec.IntraBeg; }
            else          { if (begDate < sec.DailyBeg) begDate = sec.DailyBeg; }
            UseRawData = false;
            return GetHistoryQuotes(sec.Symbol, intraday, begDate, endDate);
        }

        protected override QuoteSeries GetBatchQuotes(string symbol, DateTime begDate, DateTime endDate, ref DateTime batchEndDate) =>
            _getQuotes(symbol, false, begDate, endDate, ref batchEndDate);

        protected override QuoteSeries GetBatchIntraQuotes(string symbol, DateTime begDate, DateTime endDate, ref DateTime batchEndDate) =>
            _getQuotes(symbol, true, begDate, endDate, ref batchEndDate);

        public override SingleQuote GetLastQuote(string symbol, bool useRTH = true)
        {
            var cmd   = CreateOleDbCommand(symbol, "SELECT TOP 1 * FROM qyDaily ORDER BY [date],[time] DESC;");
            var dr    = cmd.ExecuteReader();
            var quote = default(SingleQuote);
            if (dr.HasRows)
            {
                quote = new SingleQuote(dr.GetDecimal(dr.GetOrdinal("o")), dr.GetDecimal(dr.GetOrdinal("l")), dr.GetDecimal(dr.GetOrdinal("h")), dr.GetDecimal(dr.GetOrdinal("c")), dr.GetInt64(dr.GetOrdinal("v")), dr.GetDateTime(dr.GetOrdinal("date")));
                quote.SetW(dr.GetFloat(dr.GetOrdinal("w")));
            }
            MTools.DisposeDbObject(cmd);
            return quote;
        }

        public bool DeleteQuote(string symbol, bool intraday, DateTime t)
        {
            string sql = intraday
                ? "DELETE FROM tblIntraday WHERE [dateint]=? AND [timeint]=?;"
                : "DELETE FROM tblDaily WHERE [dateint]=?;";
            try
            {
                var cmd = CreateOleDbCommand(symbol, sql);
                cmd.Parameters.Add("@0", OleDbType.Integer).Value = MarketCalendar.DateToInt(t);
                if (intraday)
                    cmd.Parameters.Add("@1", OleDbType.Integer).Value = MarketCalendar.TimeToInt(t);
                int rows = cmd.ExecuteNonQuery();
                cmd.Dispose();
                return rows > 0;
            }
            catch { return false; }
        }

        public int DeleteQuotes(string symbol, bool intraday,
            DateTime begDate = default, DateTime endDate = default)
        {
            var sec = SecurityCache.Security(symbol);
            if (begDate == default) begDate = sec.Market.Calendar.MinDate;
            if (endDate == default) endDate = sec.Market.Calendar.MaxHistoryDate();

            string sql = intraday
                ? "DELETE FROM tblIntraday WHERE dateint>=? AND dateint<=?;"
                : "DELETE FROM tblDaily WHERE dateint>=? AND dateint<=?;";
            var cmd = CreateOleDbCommand(symbol, sql);
            cmd.Parameters.Add("@0", OleDbType.Integer).Value = MarketCalendar.DateToInt(begDate);
            cmd.Parameters.Add("@1", OleDbType.Integer).Value = MarketCalendar.DateToInt(endDate);
            int rowCount = cmd.ExecuteNonQuery();
            MTools.DisposeDbObject(cmd);
            return rowCount;
        }

        public bool UpdateQuote(string symbol, bool intraday, SingleQuote quote)
        {
            var cmd = intraday
                ? CreateOleDbCommand(symbol, "UPDATE tblIntraday SET [open]=?,[high]=?,[low]=?,[close]=?,[volume]=? WHERE [timeint]=? AND [dateint]=?;")
                : CreateOleDbCommand(symbol, "UPDATE tblDaily SET [open]=?,[high]=?,[low]=?,[close]=?,[volume]=?,[wap]=? WHERE [dateint]=?;");
            cmd.Parameters.Add("@0", OleDbType.Integer).Value = quote.O * 100;
            cmd.Parameters.Add("@1", OleDbType.Integer).Value = quote.H * 100;
            cmd.Parameters.Add("@2", OleDbType.Integer).Value = quote.L * 100;
            cmd.Parameters.Add("@3", OleDbType.Integer).Value = quote.C * 100;
            cmd.Parameters.Add("@4", OleDbType.Integer).Value = quote.V;
            cmd.Parameters.Add("@5", OleDbType.Integer).Value = intraday
                ? (object)MarketCalendar.TimeToInt(quote.T)
                : (object)(quote.W * 100);
            cmd.Parameters.Add("@6", OleDbType.Integer).Value = MarketCalendar.DateToInt(quote.T);
            int rows = cmd.ExecuteNonQuery();
            cmd.Dispose();
            if (rows > 0)
                MBlash.g_Log.WriteMsg($"Updated quote of {MTools.FmtDate(quote.T)} for '{symbol}'");
            return rows > 0;
        }

        public int UpdateQuotes(string symbol, bool intraday, QuoteSeries quotes)
        {
            if (quotes is null || quotes.Count == 0) return 0;
            int rowCount = 0;
            for (int i = 0; i < quotes.Count; i++)
                if (UpdateQuote(symbol, intraday, quotes[i])) rowCount++;
            return rowCount;
        }

        public int ApplyRatio(string symbol, DateTime ratioDate, int oldVol, int newVol, bool applyToPrice, bool applyToVol)
        {
            string sql = applyToVol
                ? "UPDATE tblIntraday SET [open]=?*[open],[high]=?*[high],[low]=?*[low],[close]=?*[close],[volume]=?*[volume] WHERE dateint=?;"
                : "UPDATE tblIntraday SET [open]=?*[open],[high]=?*[high],[low]=?*[low],[close]=?*[close] WHERE dateint=?;";
            var cmd = CreateOleDbCommand(symbol, sql);
            double priceRatio = applyToPrice ? oldVol / (double)newVol : 1d;
            cmd.Parameters.Add("@0", OleDbType.Decimal).Value = priceRatio;
            cmd.Parameters.Add("@1", OleDbType.Decimal).Value = priceRatio;
            cmd.Parameters.Add("@2", OleDbType.Decimal).Value = priceRatio;
            cmd.Parameters.Add("@3", OleDbType.Decimal).Value = priceRatio;
            if (applyToVol)
            {
                cmd.Parameters.Add("@4", OleDbType.Decimal).Value = newVol / (double)oldVol;
                cmd.Parameters.Add("@5", OleDbType.Integer).Value = MarketCalendar.DateToInt(ratioDate);
            }
            else
            {
                cmd.Parameters.Add("@4", OleDbType.Integer).Value = MarketCalendar.DateToInt(ratioDate);
            }
            int rowCount = cmd.ExecuteNonQuery();
            MTools.DisposeDbObject(cmd);
            return rowCount;
        }

        public bool InsertQuote(string symbol, bool intraday, SingleQuote quote)
        {
            OleDbCommand cmd = null;
            try
            {
                cmd = intraday
                    ? CreateOleDbCommand(symbol, "INSERT INTO tblIntraday([open],[high],[low],[close],[volume],[timeint],[dateint]) VALUES(?,?,?,?,?,?,?);")
                    : CreateOleDbCommand(symbol, "INSERT INTO tblDaily([open],[high],[low],[close],[volume],[wap],[dateint]) VALUES(?,?,?,?,?,?,?);");
                cmd.Parameters.Add("@0", OleDbType.Integer).Value = quote.O * 100;
                cmd.Parameters.Add("@1", OleDbType.Integer).Value = quote.H * 100;
                cmd.Parameters.Add("@2", OleDbType.Integer).Value = quote.L * 100;
                cmd.Parameters.Add("@3", OleDbType.Integer).Value = quote.C * 100;
                cmd.Parameters.Add("@4", OleDbType.Integer).Value = quote.V;
                cmd.Parameters.Add("@5", OleDbType.Integer).Value = intraday
                    ? (object)MarketCalendar.TimeToInt(quote.T)
                    : (object)(quote.W * 100);
                cmd.Parameters.Add("@6", OleDbType.Integer).Value = MarketCalendar.DateToInt(quote.T);
                int rows = cmd.ExecuteNonQuery();
                if (rows > 0)
                    MBlash.g_Log.WriteMsg($"Added quote of {MTools.FmtDate(quote.T)} for '{symbol}'");
                return rows > 0;
            }
            catch { return false; }
            finally { cmd?.Dispose(); }
        }

        public int InsertQuotes(string symbol, bool intraday, QuoteSeries quotes)
        {
            var cnn = CreateOleDbConnection(symbol, intraday, false);
            string sql = intraday
                ? "SELECT * FROM tblIntraday WHERE dateint>=? AND dateint<=?;"
                : "SELECT * FROM tblDaily WHERE dateint>=? AND dateint<=?;";

            var cmd = CreateOleDbCommand(cnn, sql);
            cmd.Parameters.Add("@0", OleDbType.Integer).Value = MarketCalendar.DateToInt(quotes.Statistics.MinTime.Date);
            cmd.Parameters.Add("@1", OleDbType.Integer).Value = MarketCalendar.DateToInt(quotes.Statistics.MaxTime.Date);

            var dtQuotes = new DataTable();
            var da = new OleDbDataAdapter(cmd);
            da.Fill(dtQuotes);

            dtQuotes.PrimaryKey = intraday
                ? new[] { dtQuotes.Columns["dateint"], dtQuotes.Columns["timeint"] }
                : new[] { dtQuotes.Columns["dateint"] };

            var cachedDate   = default(DateTime);
            int cachedDateInt = 0;
            int uncommitted  = 0;

            for (int i = 0; i < quotes.Count; i++)
            {
                var quote = quotes[i];
                var row   = dtQuotes.NewRow();
                try
                {
                    row["open"]   = quote.O * 100;
                    row["low"]    = quote.L * 100;
                    row["high"]   = quote.H * 100;
                    row["close"]  = quote.C * 100;
                    row["volume"] = quote.V;
                    if (intraday)
                    {
                        if (cachedDate != quote.T.Date)
                        {
                            cachedDate    = quote.T.Date;
                            cachedDateInt = MarketCalendar.DateToInt(cachedDate);
                        }
                        row["dateint"] = cachedDateInt;
                        row["timeint"] = MarketCalendar.TimeToInt(quote.T);
                    }
                    else
                    {
                        row["dateint"] = MarketCalendar.DateToInt(quote.T);
                        row["wap"]     = quote.GetW() * 100;
                    }
                    dtQuotes.Rows.Add(row);
                    uncommitted++;
                }
                catch (ConstraintException) { row.Delete(); }
                catch (Exception ex)
                {
                    MBlash.g_Log.WriteMsg($"'{symbol}' {quote.T:MM/dd/yyyy HH:mm} : {ex.Message}");
                }
            }

            string insertSql = intraday
                ? "INSERT INTO tblIntraday(dateint,[open],low,high,[close],volume,timeint) VALUES(?,?,?,?,?,?,?);"
                : "INSERT INTO tblDaily(dateint,[open],low,high,[close],volume,wap) VALUES(?,?,?,?,?,?,?);";
            da.InsertCommand = da.SelectCommand.Connection.CreateCommand();
            da.InsertCommand.CommandType = CommandType.Text;
            da.InsertCommand.CommandText = insertSql;
            da.InsertCommand.Parameters.Add("@0", OleDbType.Integer).SourceColumn = "dateint";
            da.InsertCommand.Parameters.Add("@1", OleDbType.Integer).SourceColumn = "open";
            da.InsertCommand.Parameters.Add("@2", OleDbType.Integer).SourceColumn = "low";
            da.InsertCommand.Parameters.Add("@3", OleDbType.Integer).SourceColumn = "high";
            da.InsertCommand.Parameters.Add("@4", OleDbType.Integer).SourceColumn = "close";
            da.InsertCommand.Parameters.Add("@5", OleDbType.Integer).SourceColumn = "volume";
            da.InsertCommand.Parameters.Add("@6", OleDbType.Integer).SourceColumn = intraday ? "timeint" : "wap";

            int committed = da.Update(dtQuotes);
            da.SelectCommand.Connection.Close();
            da.InsertCommand.Connection.Close();
            da.Dispose();

            if (committed < uncommitted)
                MBlash.g_Log.WriteMsg(
                    $"Error writing quotes {MTools.FmtDate(quotes.Statistics.MinTime)}-{MTools.FmtDate(quotes.Statistics.MaxTime)} to '{symbol}' database");
            return committed;
        }

        public void UpdateVolDist(string symbol)
        {
            var cal     = SecurityCache.Security(symbol).Market.Calendar;
            int dateNum = cal.GetDateNum(cal.MaxHistoryDate()) - 20;
            var cnn     = CreateOleDbConnection(symbol, false, false);

            var cmd = new OleDbCommand(
                "SELECT timeint, AVG(volume) AS avgvol FROM tblIntraday WHERE timeint>=570 AND timeint<=960 AND dateint>=? GROUP BY timeint;",
                cnn);
            cmd.Parameters.Add("@0", OleDbType.Integer).Value = MarketCalendar.DateToInt(cal.NumToDate(dateNum));

            var dtAvgVol  = new DataTable();
            var da        = new OleDbDataAdapter(cmd);
            da.Fill(dtAvgVol);

            var dtVolDist = new DataTable();
            new OleDbDataAdapter("SELECT * FROM tblVolDist ORDER BY timeint;", cnn).Fill(dtVolDist);
            dtVolDist.PrimaryKey = new[] { dtVolDist.Columns["timeint"] };

            float volTotal = 0f, runTotal = 0f;
            foreach (DataRow row in dtAvgVol.Rows)
                volTotal += Convert.ToSingle(row["avgvol"]);

            if (volTotal > 0f)
            {
                foreach (DataRow row in dtAvgVol.Rows)
                {
                    var r = dtVolDist.Rows.Find(row["timeint"]);
                    runTotal   += Convert.ToSingle(row["avgvol"]);
                    r["volume"] = row["avgvol"];
                    r["dist"]   = runTotal / volTotal;
                }
                da.UpdateCommand = new OleDbCommand("UPDATE tblVolDist SET volume=?,dist=? WHERE timeint=?;", cnn);
                da.UpdateCommand.Parameters.Add("@0", OleDbType.Integer).SourceColumn = "volume";
                da.UpdateCommand.Parameters.Add("@1", OleDbType.Single).SourceColumn  = "dist";
                da.UpdateCommand.Parameters.Add("@2", OleDbType.Integer).SourceColumn = "timeint";
                da.Update(dtVolDist);
            }
            MTools.DisposeDbObject(cmd);
            MTools.DisposeDbObject(cnn);
            da.Dispose();
        }

        public void SetWap(string symbol, DateTime wapDate)
        {
            var cal    = SecurityCache.Security(symbol).Market.Calendar;
            int dateInt = MarketCalendar.DateToInt(cal.GetMinDayAfter(wapDate));

            var selectCmd = CreateOleDbCommand(symbol,
                "SELECT (SUM([close]*volume)/SUM(volume)) AS avgwap, dateint FROM tblIntraday WHERE volume>0 AND dateint>=? GROUP BY dateint;");
            selectCmd.Parameters.Add("@0", OleDbType.Integer).Value = dateInt;
            var dtr = selectCmd.ExecuteReader();
            if (!dtr.HasRows) return;

            var updateCmd = CreateOleDbCommand(symbol, "UPDATE tblDaily SET wap=? WHERE dateint=?;");
            updateCmd.Parameters.Add("@0", OleDbType.Integer).Value = 0;
            updateCmd.Parameters.Add("@1", OleDbType.Integer).Value = 0;
            while (dtr.Read())
            {
                updateCmd.Parameters[0].Value = dtr["avgwap"];
                updateCmd.Parameters[1].Value = dtr["dateint"];
                updateCmd.ExecuteNonQuery();
            }
            MTools.DisposeDbObject(updateCmd);
            MTools.DisposeDbObject(selectCmd);
            dtr.Close();
        }

        public static int SetWaps(string symbol, string tableName)
        {
            var cnn = CreateOleDbConnection(symbol, false, false);
            DataTable dtVWAP;
            OleDbDataAdapter da = null;
            try
            {
                da = new OleDbDataAdapter(
                    $"SELECT (SUM([close]*volume)/SUM(volume)) AS vwap, dateint FROM {tableName} WHERE volume>0 GROUP BY dateint ORDER BY dateint;",
                    cnn);
                dtVWAP = new DataTable();
                da.Fill(dtVWAP);
            }
            catch { return -1; }
            finally { cnn.Close(); da?.Dispose(); }

            da = new OleDbDataAdapter("SELECT * FROM tblDaily ORDER BY dateint;", cnn);
            var dtDaily = new DataTable();
            da.Fill(dtDaily);
            dtDaily.PrimaryKey = new[] { dtDaily.Columns["dateint"] };
            cnn.Close();

            foreach (DataRow row in dtVWAP.Rows)
            {
                var r = dtDaily.Rows.Find(row["dateint"]);
                if (r is not null) r["wap"] = row["vwap"];
            }

            da.UpdateCommand = new OleDbCommand("UPDATE tblDaily SET wap=? WHERE dateint=?;", cnn);
            da.UpdateCommand.Parameters.Add("@0", OleDbType.Integer).SourceColumn = "wap";
            da.UpdateCommand.Parameters.Add("@1", OleDbType.Single).SourceColumn  = "dateint";
            int rowCount = da.Update(dtDaily);
            MTools.DisposeDbObject(da);
            MTools.DisposeDbObject(cnn);
            return rowCount;
        }

        public static void UpdateSecurityWaps(string symbol)
        {
            string[] tableNames = { "tblIntraday", "tblYear2007", "tblYear2006", "tblYear2005" };
            for (int i = 0; i < tableNames.Length; i++)
            {
                int ret = SetWaps(symbol, tableNames[i]);
                if (ret < 0) break;
                Console.WriteLine($"{ret} records updated for {symbol} {tableNames[i]}");
            }
        }

        public DataTable GetSecurityMissingDates(string symbol, bool intraday, DateTime begDate = default)
        {
            var sec = SecurityCache.Security(symbol);
            if (begDate == default)
            {
                begDate = sec.Market.Calendar.MinDate;
                if (intraday) { if (begDate < sec.IntraBeg) begDate = sec.IntraBeg; }
                else          { if (begDate < sec.DailyBeg) begDate = sec.DailyBeg; }
            }

            string sql = intraday
                ? "SELECT DISTINCT tblMarketDates.dateint, tblMarketDates.date, tblMarketDates.number " +
                  "FROM tblMarketDates LEFT JOIN tblIntraday ON tblMarketDates.dateint = tblIntraday.dateint " +
                  "WHERE tblMarketDates.Date >= ? And tblMarketDates.Date <= ? And ISNULL(tblIntraday.DateInt) " +
                  "ORDER BY tblMarketDates.number ASC;"
                : "SELECT DISTINCT tblMarketDates.dateint, tblMarketDates.date, tblMarketDates.number " +
                  "FROM tblMarketDates LEFT JOIN tblDaily ON tblMarketDates.dateint = tblDaily.dateint " +
                  "WHERE tblMarketDates.Date >= ? And tblMarketDates.Date <= ? And ISNULL(tblDaily.DateInt) " +
                  "ORDER BY tblMarketDates.number ASC;";

            var cmd = CreateOleDbCommand(symbol, sql, true);
            cmd.Parameters.Add("@0", OleDbType.Date).Value = begDate;
            cmd.Parameters.Add("@1", OleDbType.Date).Value = sec.Market.Calendar.MaxHistoryDate();

            var dt = new DataTable();
            var da = new OleDbDataAdapter(cmd);
            da.Fill(dt);
            MTools.DisposeDbObject(cmd);
            da.Dispose();
            return dt;
        }

        public DataTable GetSecurityDates(string symbol, bool intraday)
        {
            string sql = intraday
                ? "SELECT DISTINCT number, [date] FROM tblIntraday INNER JOIN tblMarketDates ON tblIntraday.dateint = tblMarketDates.dateint ORDER BY number ASC;"
                : "SELECT number, [date] FROM tblDaily INNER JOIN tblMarketDates ON tblDaily.dateint = tblMarketDates.dateint ORDER BY number ASC;";
            var cnn = CreateOleDbConnection(symbol, false, true);
            var dt  = new DataTable();
            var da  = new OleDbDataAdapter(sql, cnn);
            da.Fill(dt);
            MTools.DisposeDbObject(da);
            MTools.DisposeDbObject(cnn);
            return dt;
        }

        public static int GetSecurityDateRange(string symbol, bool intraday, ref DateTime minDate, ref DateTime maxDate)
        {
            minDate = default;
            maxDate = default;
            string sql = intraday
                ? "SELECT MIN([date]) AS mindate, MAX([date]) AS maxdate, COUNT([date]) AS numdays FROM qyIntraday;"
                : "SELECT MIN([date]) AS mindate, MAX([date]) AS maxdate, COUNT(*) AS numdays FROM qyDaily;";

            var cnn    = CreateOleDbConnection(symbol, false, true);
            var cmd    = new OleDbCommand(sql, cnn);
            var reader = cmd.ExecuteReader();
            int retVal = 0;
            if (reader.Read())
            {
                minDate = (DateTime)MTools.GetItemValue(reader["mindate"], null);
                maxDate = (DateTime)MTools.GetItemValue(reader["maxdate"], null);
                retVal  = (int)reader["numdays"];
            }
            reader.Close();
            MTools.DisposeDbObject(cmd);
            MTools.DisposeDbObject(cnn);
            return retVal;
        }

        public static int RefreshLinks(string symbol, bool archived)
        {
            string dailyPath = GetSecurityPath(symbol, false);
            if (!File.Exists(dailyPath)) return 0;

            var sec             = SecurityCache.Security(symbol);
            string sourceTable  = sec.Market.ID == 1 ? "tblMarketDates_PRC" : "tblMarketDates";
            MBlash.JetDbExt.LinkTable(dailyPath, "tblMarketDates", $";DATABASE={MasterDB.DataSource}", sourceTable);
            int links = 1;

            if (sec.HasIntraday)
            {
                string intraPath = GetSecurityPath(symbol, true);
                if (File.Exists(intraPath))
                {
                    MBlash.JetDbExt.LinkTable(dailyPath, "tblIntraday", $";DATABASE={intraPath}", "tblIntraday");
                    links++;
                }
            }

            if (archived && sec.HasIntraday)
            {
                for (int y = sec.IntraBeg.Year; y <= m_ArchiveCutoff.Year; y++)
                {
                    string archivePath = GetArchivePath(y, sec.Id);
                    if (File.Exists(archivePath))
                    {
                        MBlash.JetDbExt.LinkTable(dailyPath, _formatIntraName(y, true), $";DATABASE={archivePath}", "tblIntraday");
                        links++;
                    }
                }
            }
            return links;
        }

        #region Archive Support

        public static string GetArchivePath(int year, int secID = 0)
        {
            string path = $@"{m_ArchivePath}{year:0000}\";
            if (secID > 0) path += $"{secID:00000}.{year:0000}";
            return path;
        }

        private static string _templatePath;

        public static string GetTemplatePath(bool intraday, bool largeDb)
        {
            if (string.IsNullOrEmpty(_templatePath))
                _templatePath = Path.GetDirectoryName(MasterDB.DataSource) + @"\";

            string key = largeDb
                ? (intraday ? "SecurityIntraLarge" : "SecurityDailyLarge")
                : (intraday ? "SecurityIntraSmall" : "SecurityDailySmall");
            return _templatePath + MBlash.g_Config.GetString("System", key);
        }

        private static string _createDB(bool intraday, bool largeDB, string symbol, int id = 0, int year = 0)
        {
            symbol = symbol.Trim().ToUpper();
            string newPath;
            if (id == 0)
            {
                newPath = GetSecurityPath(symbol, intraday);
            }
            else if (intraday)
            {
                newPath = GetArchivePath(year, id);
                string dir = Path.GetDirectoryName(newPath);
                if (!Directory.Exists(dir)) Directory.CreateDirectory(dir);
            }
            else return null;

            if (File.Exists(newPath)) return null;
            File.Copy(GetTemplatePath(intraday, largeDB), newPath);
            return newPath;
        }

        private static void _copyData(Security sec, string newPath, DateTime begDate, DateTime endDate)
        {
            string sql;
            if (begDate == default)
            {
                sql = $"INSERT INTO tblDaily(dateint,[open],high,low,[close],wap,volume) IN \"{newPath}\" " +
                       "SELECT dateint,[open],high,low,[close],wap,volume FROM tblDaily;";
            }
            else
            {
                int begInt = MarketCalendar.DateToInt(begDate);
                int endInt = MarketCalendar.DateToInt(endDate);
                sql = $"INSERT INTO tblIntraday(dateint,timeint,[open],high,low,[close],volume) IN \"{newPath}\" " +
                      $"SELECT dateint,timeint,[open],high,low,[close],volume FROM tblIntraday " +
                      $"WHERE dateint>={begInt} AND dateint<={endInt};";
            }
            var cmd      = CreateOleDbCommand(sec.Symbol, sql, false);
            int nRecords = cmd.ExecuteNonQuery();
            string msg   = $"{nRecords} records copied for {sec.Symbol} between {begDate:yyyy-MM-dd} and {endDate:yyyy-MM-dd}";
            MBlash.g_Log.WriteMsg(msg);
            Console.WriteLine(msg);
            MTools.DisposeDbObject(cmd);
        }

        private static void _deleteData(int begYear, Security sec, DateTime cutoffDate)
        {
            int begInt   = MarketCalendar.DateToInt(new DateTime(begYear, 1, 1));
            int endInt   = MarketCalendar.DateToInt(cutoffDate);
            var cmd      = CreateOleDbCommand(sec.Symbol, $"DELETE FROM tblIntraday WHERE dateint>={begInt} AND dateint<={endInt};", false);
            int nRecords = cmd.ExecuteNonQuery();
            string msg   = $"***{nRecords} records deleted for {sec.Symbol} between {new DateTime(begYear, 1, 1):yyyy-MM-dd} and {cutoffDate:yyyy-MM-dd}";
            MBlash.g_Log.WriteMsg(msg);
            Console.WriteLine(msg);
            MTools.DisposeDbObject(cmd);
        }

        private static void _linkSecurityTable(string dbPath, string sourceDBPath, string sourceTableName, string tableName = null)
        {
            MBlash.JetDbExt.LinkTable(dbPath, tableName ?? sourceTableName, $";Database={sourceDBPath}", sourceTableName);
        }

        private static bool _testLargeDB(string symbol, DateTime begDate, DateTime endDate)
        {
            int begInt = MarketCalendar.DateToInt(begDate);
            int endInt = MarketCalendar.DateToInt(endDate);
            var cmd    = CreateOleDbCommand(symbol, $"SELECT MAX(high) AS maxhigh FROM tblIntraday WHERE dateint>={begInt} AND dateint<={endInt};");
            int maxHigh = Convert.ToInt32(cmd.ExecuteScalar());
            MTools.DisposeDbObject(cmd);
            return maxHigh > MBlash.SMALLDB_MAX * 100m;
        }

        private static void _installIntradayQuery(string symbol, string tableName, string queryName)
        {
            string dbPath = GetSecurityPath(symbol, false);
            string sql    = MBlash.JetDbExt.GetQuerySQL(dbPath, "qyIntraday").Replace("tblIntraday", tableName);
            MBlash.JetDbExt.InstallQuery(dbPath, queryName, sql);
        }

        public static bool HasData(string symbol, DateTime begDate, DateTime endDate)
        {
            int begInt = MarketCalendar.DateToInt(begDate);
            int endInt = MarketCalendar.DateToInt(endDate);
            var cmd    = CreateOleDbCommand(symbol, $"SELECT COUNT(*) AS quoteCount FROM tblIntraday WHERE dateint>={begInt} AND dateint<={endInt};");
            int count  = Convert.ToInt32(cmd.ExecuteScalar());
            MTools.DisposeDbObject(cmd);
            return count > 0;
        }

        public static (long quoteCount, long maxHigh) HasDataNew(string symbol, DateTime begDate, DateTime endDate)
        {
            int begInt = MarketCalendar.DateToInt(begDate);
            int endInt = MarketCalendar.DateToInt(endDate);
            var cmd    = CreateOleDbCommand(symbol, $"SELECT COUNT(*) as QuoteCount, MAX(high) AS maxHigh FROM tblIntraday WHERE dateint>={begInt} AND dateint<={endInt};");
            var dt     = MasterDB.GetDataTable(cmd);
            long quoteCount = 0L, maxHigh = 0L;
            if (dt.Rows.Count > 0)
            {
                quoteCount = dt.Rows[0].Value<long>("QuoteCount", 0L);
                maxHigh    = dt.Rows[0].Value<long>("maxHigh",    0L);
            }
            MTools.DisposeDbObject(cmd);
            return (quoteCount, maxHigh);
        }

        public static void Archive(Security sec, int begYear, DateTime cutoffDate, bool createNew = false)
        {
            if (!HasData(sec.Symbol, new DateTime(begYear, 1, 1), cutoffDate))
            {
                string m = $"No data to archive for '{sec.Symbol}' from year {begYear} to {cutoffDate:MM/dd/yyyy}";
                Console.WriteLine(m); MBlash.g_Log.WriteMsg(m);
                return;
            }

            string dailyPath = null;
            if (createNew)
            {
                dailyPath = _createDB(false, Convert.ToBoolean(sec.LargeDb), sec.Symbol);
                if (string.IsNullOrEmpty(dailyPath))
                    MBlash.g_Log.WriteMsg($"Couldn't create daily db for '{sec}'");
                else
                {
                    _copyData(sec, dailyPath, default, default);
                    _linkSecurityTable(dailyPath, MasterDB.DataSource, "tblMarketDates");
                }
            }
            if (string.IsNullOrEmpty(dailyPath))
                dailyPath = GetSecurityPath(sec.Symbol, false);

            if (createNew)
            {
                var begDate    = cutoffDate.AddDays(1);
                var endDate    = DateTime.Now.Date.AddDays(1);
                bool largeDB   = _testLargeDB(sec.Symbol, begDate, endDate);
                string intraPath = _createDB(true, largeDB, sec.Symbol);
                _copyData(sec, intraPath, begDate, endDate);
                _linkSecurityTable(dailyPath, intraPath, "tblIntraday");
            }

            bool keepData = false;
            for (int y = cutoffDate.Year; y >= begYear; y--)
            {
                var begDate = new DateTime(y, 1, 1);
                var endDate = cutoffDate < new DateTime(y, 12, 31) ? cutoffDate : new DateTime(y, 12, 31);
                if (!HasData(sec.Symbol, begDate, endDate))
                {
                    string m = $"No records copied for '{sec.Symbol}' of year {y}";
                    Console.WriteLine(m); MBlash.g_Log.WriteMsg(m);
                    continue;
                }
                bool largeDB     = _testLargeDB(sec.Symbol, begDate, endDate);
                string intraPath = _createDB(true, largeDB, sec.Symbol, sec.Id, y);
                if (string.IsNullOrEmpty(intraPath))
                {
                    keepData = true;
                    MBlash.g_Log.WriteMsg($"Couldn't create intraday db for '{sec.Symbol}' of year {y}");
                    continue;
                }
                if (largeDB) MBlash.g_Log.WriteMsg($"Created large intraday db for '{sec.Symbol}' of year {y}");
                _copyData(sec, intraPath, begDate, endDate);
                _linkSecurityTable(dailyPath, intraPath, "tblIntraday", _formatIntraName(y, true));
                _installIntradayQuery(sec.Symbol, _formatIntraName(y, true), _formatIntraName(y, false));
            }

            if (keepData)
                MBlash.g_Log.WriteMsg($"Data were not deleted for intraday db of '{sec.Symbol}' from year {begYear} to {cutoffDate:MM/dd/yyyy}");
            else
                _deleteData(begYear, sec, cutoffDate);

            MBlash.JetDbExt.CompactDatabase(GetSecurityPath(sec.Symbol, true), "");
            MBlash.JetDbExt.CompactDatabase(dailyPath, "");
        }

        #endregion
    }
}

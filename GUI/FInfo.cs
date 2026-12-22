using System;
using System.Data.OleDb;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using System.Xml;
using Stock;
using UI;
using WPSNET.Common;

namespace Blash
{
    internal partial class FInfo : FormExt, IStockWin
    {
        private string m_Symbol;
        private MarketCalendar m_Calendar;
        private QuoteSeries m_Quotes;
        private XmlDocument m_XmlDoc;

        private string _formatInfoText(string InfoText)
        {
            string retText = "";
            foreach (Match m in Regex.Matches(InfoText, @"([^:]+:)\s*(.+)"))
            {
                string subject = m.Groups[1].Value.Replace("\r", "").Replace("\n", "").Trim();
                retText += subject.PadRight(18) + m.Groups[2].Value.Replace("\r", "").Trim() + "\r\n";
            }
            return retText;
        }

        private void _setupTimeFrame()
        {
            MTools.AddListItem(cboFreq, "10 Min", TimeFrame.Min10);
            MTools.AddListItem(cboFreq, "60 Min", TimeFrame.Hour);
            MTools.AddListItem(cboFreq, "Daily", TimeFrame.Day);
            MTools.AddListItem(cboFreq, "Weekly", TimeFrame.Week);
            MTools.SetComboBox(cboFreq);
            cboFreq.SelectedIndex = MTools.FindListIndex(cboFreq, TimeFrame.Day);
        }

        private void _setupTrends(System.Data.DataRow dr)
        {
            void AddTrendNode(string label, string signCol, string lenCol, string curCol, string lastCol)
            {
                var node = tvwTrend.Nodes.Add(label);
                node.Nodes.Add($" Tail: ({TradingSystem.GetSignSymbol((TrendSign)dr.GetInt(signCol))}){dr[lenCol]}");
                node.Nodes.Add($"Trend: {MTools.FmtSignedNum(dr.Value(curCol, 0f), "0")}");
                node.Nodes.Add($" Last: {MTools.FmtSignedNum(dr.Value(lastCol, 0f), "0")}");
                node.ExpandAll();
            }

            AddTrendNode("30min", "tailsign30m", "taillength30m", "currenttrend30m", "lasttrend30m");
            AddTrendNode("60min", "tailsign60m", "taillength60m", "currenttrend60m", "lasttrend60m");
            AddTrendNode("Daily", "tailsign01d", "taillength01d", "currenttrend01d", "lasttrend01d");
            AddTrendNode("Weekly", "tailsign05d", "taillength05d", "currenttrend05d", "lasttrend05d");
        }

        private void _setupBands(System.Data.DataRow dr)
        {
            void AddBandNode(string label, string rankCol, string avgFmt, string avgCol, string minCol)
            {
                var node = tvwBand.Nodes.Add(label);
                node.Nodes.Add($"   Rank: {dr[rankCol]}");
                node.Nodes.Add(string.Format($"Average: {avgFmt}", dr[avgCol]));
                node.Nodes.Add($"Minimum: {dr[minCol]}");
                node.ExpandAll();
            }

            AddBandNode("30min", "bandrank30m", "{0:0}", "avgband30m", "minrank30m");
            AddBandNode("60min", "bandrank60m", "{0:0.0}", "avgband60m", "minrank60m");
            AddBandNode("Daily", "bandrank01d", "{0:0}", "avgband01d", "minrank01d");
        }

        private void _setupDataSources()
        {
            cboDPs.Items.Clear();
            MTools.SetComboBox(cboDPs);
            MTools.AddListItem(cboDPs, "InteractiveBroker", (int)DataSite.IntractiveBroker);
            cboDPs.SelectedIndex = 0;
        }

        private string StockName
        {
            get => m_Symbol;
            set
            {
                value = value.Trim().ToUpper();
                var dr = MasterDB.GetSecurityProps(value);

                string title = "";
                lblInfoBody.Text = _formatInfoText(MBlash.GetSecurityInfoText(dr, out title));
                lblInfoTitle.Text = title;

                m_Symbol = value;
                dtpDate.Value = dr.Value("earndate", dtpDate.MinDate);
                dtpDate.MinDate = dtpDate.MinDate;

                _setupTrends(dr);
                _setupBands(dr);

                m_Calendar = SecurityCache.Security(m_Symbol).Market.Calendar;
                Text = $"{m_Symbol}: Info";
            }
        }

        string IStockWin.StockName { get => StockName; set => StockName = value; }
        Form IStockWin.WinForm => this;

        private void cmdClose_Click(object sender, EventArgs e) => Close();

        private void cmdGetEarnDate_Click(object sender, EventArgs e)
        {
            var earnDate = default(DateTime);
            Cursor = Cursors.WaitCursor;
            // Dp = New DpMarketWatch
            // earnDate = Dp.GetInfo("EARNDATE", m_Symbol)
            Cursor = Cursors.Default;

            if (earnDate == DateTime.MinValue)
            {
                MessageBox.Show("Can't get earning date.");
                return;
            }
            if ((DateTime.Now.Date - earnDate).Days > 90)
            {
                MessageBox.Show("Invalid earning date");
                return;
            }
            dtpDate.Value = earnDate.Date + new TimeSpan(9, 0, 0);
            cmdSaveEarnDate_Click(cmdSaveEarnDate, EventArgs.Empty);
        }

        private void cmdIntra_Click(object sender, EventArgs e)
        {
            var ds = (DataSite)MTools.GetItemData(cboDPs, cboDPs.SelectedIndex);
            if (ds == DataSite.IntractiveBroker)
                MBlash.g_BlashWin.ConnectTwsIB();
            MasterDB.DownloadQuotes(m_Symbol, ds, DataSite.JetDB, xdrIntraday.BegDate, xdrIntraday.EndDate);
        }

        private void cmdSaveEarnDate_Click(object sender, EventArgs e)
        {
            var cmd = (OleDbCommand)MasterDB.CreateCmd("UPDATE tblStocks SET earndate=? WHERE stock=?;");
            cmd.Parameters.Add("@0", OleDbType.Date).Value = dtpDate.Value;
            cmd.Parameters.Add("@1", OleDbType.VarChar).Value = m_Symbol;
            if (cmd.ExecuteNonQuery() > 0)
                MessageBox.Show("earndate updated");
        }

        private void cmdUpdateData_Click(object sender, EventArgs e)
        {
            if (MBlash.g_ClientSession.Active)
            {
                MasterDB.UpdateSecurity(m_Symbol, false);
                MBlash.g_ClientSession.Execute(SessionCommand.UpdateSecurity, m_Symbol);
            }
            else
            {
                Cursor = Cursors.WaitCursor;
                DataJetDB.UpdateSecurityWaps(m_Symbol);
                MasterDB.UpdateSecurity(m_Symbol, true);
                Cursor = Cursors.Default;
            }
        }

        private void FInfo_Load(object sender, EventArgs e)
        {
            if (DesignMode) return;

            MdiParent = MBlash.g_BlashWin;
            MBlash.g_BlashWin.Show();

            var sec = SecurityCache.Security(m_Symbol);

            drLeverage.MaxDate = m_Calendar.MaxHistoryDate();
            drLeverage.MinDate = sec.DailyBeg;
            drLeverage.EndDate = drLeverage.MaxDate;
            drLeverage.BegDate = drLeverage.MaxDate.AddDays(-15);

            xdrIntraday.MaxDate = m_Calendar.MaxHistoryDate();
            xdrIntraday.MinDate = m_Calendar.GetMaxDayBefore(DateTime.Now.AddYears(-2));
            if (sec.DailyBeg > xdrIntraday.MinDate)
                xdrIntraday.MinDate = sec.DailyBeg;

            xdrIntraday.EndDate = xdrIntraday.MaxDate;

            var intraEnd = (DateTime)MBlash.GetStockProperty(m_Symbol, "IntraEnd", xdrIntraday.MinDate);
            xdrIntraday.BegDate = (intraEnd != xdrIntraday.MaxDate && intraEnd != xdrIntraday.MinDate)
                ? m_Calendar.GetMinDayAfter(intraEnd.AddDays(1))
                : intraEnd;

            SecurityCache.Refresh(sec.Symbol);
            drBacktesting.MinDate = sec.DailyBeg;
            drBacktesting.MaxDate = sec.DailyEnd;
            drBacktesting.EndDate = sec.DailyEnd;
            var begDate = new DateTime(DateTime.Now.Year - 1, 1, 1);
            drBacktesting.BegDate = begDate < sec.DailyBeg ? sec.DailyBeg : begDate;

            _setupTimeFrame();
            tabStock.SelectTab(0);
            _setupDataSources();
        }

        private void xdrIntraday_Change(object sender, EventArgs e)
        {
            cmdDownloadQuotes.Enabled = xdrIntraday.BegDate < xdrIntraday.EndDate;
        }

        private void cmdShowChart_Click(object sender, EventArgs e)
        {
            MBlash.OpenStockWin(StockName, "FChart", true);
        }

        private void cmdGetData_Click(object sender, EventArgs e)
        {
            m_XmlDoc = SecurityData.GetXML(StockName);
            lvwHistoryTypes.Items.Clear();
            lvwHistoryValues.Items.Clear();
            if (m_XmlDoc is null)
            {
                MessageBox.Show("No data available.");
                return;
            }

            var node = m_XmlDoc.SelectSingleNode("/Security/Website");
            if (node is not null)
            {
                lnkWebsite.Text = node.InnerText;
                lnkWebsite.Links.Add(0, lnkWebsite.Text.Length, "http://" + lnkWebsite.Text);
                lnkWebsite.Enabled = true;
            }

            if (m_XmlDoc.SelectSingleNode("/Security/Business") is not null)
                cmdSummary.Enabled = true;

            foreach (XmlNode n in m_XmlDoc.SelectNodes("/Security/*[H]"))
                lvwHistoryTypes.Items.Add(n.Name);
        }

        private void lvwHistoryTypes_ItemLeftClick(ListViewItem Item, ListViewItem.ListViewSubItem SubItem)
        {
            lvwHistoryValues.Items.Clear();
            foreach (XmlNode node in m_XmlDoc.SelectNodes($"/Security/{Item.Text}/H"))
            {
                var newItem = lvwHistoryValues.Items.Insert(0, node.InnerText);
                MTools.AddSubItem(newItem, 1, node.Attributes["D"].Value);
            }
        }

        private void cmdCalcPerformace_Click(object sender, EventArgs e)
        {
            var begDate = m_Calendar.GetMaxDayBefore(drLeverage.BegDate.AddDays(-1));
            var quotes = DataSites.LoadQuotes(m_Symbol, TimeFrame.Day, begDate, drLeverage.EndDate, false, false);
            int n = quotes.Count;

            if (n < 2)
            {
                MessageBox.Show("No enough quotes to calculate the performance");
                return;
            }

            var perfs = new float[] { 1f, 1f, 1f };
            for (int i = 1; i < n; i++)
            {
                float perf = quotes[i].C / quotes[i - 1].C - 1;
                perfs[0] *= 1f + perf;
                perfs[1] *= 1f + perf * 2f;
                perfs[2] *= 1f + perf * 3f;
            }

            txtLeverage1.Text = $"{perfs[0] - 1f:0.0%}";
            txtLeverage2.Text = $"{perfs[1] - 1f:0.0%}";
            txtLeverage3.Text = $"{perfs[2] - 1f:0.0%}";
        }

        private void cmdDeleteQuotes_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are you sure to redownload quotes?", "", MessageBoxButtons.YesNo) != DialogResult.Yes)
                return;

            if (MBlash.g_ClientSession.Active)
                MBlash.g_ClientSession.Execute(SessionCommand.RedownloadSecurityQuotes, m_Symbol, true, xdrIntraday.BegDate, xdrIntraday.EndDate);
            else
                MasterDB.RedownloadSecurityQuotes(m_Symbol, true, xdrIntraday.BegDate, xdrIntraday.EndDate);
        }

        private void cmdRun_Click(object sender, EventArgs e)
        {
            lvxBackTesting.Items.Clear();

            var freq = (TimeFrame)MTools.GetItemData(cboFreq, cboFreq.SelectedIndex);
            var begDate = m_Calendar.GetMinDayAfter(drBacktesting.BegDate);
            var endDate = m_Calendar.GetMaxDayBefore(drBacktesting.EndDate);
            string fmt;

            switch (freq)
            {
                case TimeFrame.Min10:
                    if (begDate.AddDays(15) < endDate) { begDate = endDate.AddDays(-15); drBacktesting.BegDate = begDate; }
                    begDate = m_Calendar.GetMaxDayBefore(begDate, 2U);
                    fmt = "{0:dd HH:mm}";
                    break;
                case TimeFrame.Hour:
                    if (begDate.AddDays(30) < endDate) { begDate = endDate.AddDays(-30); drBacktesting.BegDate = begDate; }
                    begDate = m_Calendar.GetMaxDayBefore(begDate, 5U);
                    fmt = "{0:MM/dd HH}";
                    break;
                case TimeFrame.Day:
                    begDate = m_Calendar.GetMaxDayBefore(begDate, 30U);
                    fmt = "{0:MM/dd/yy}";
                    break;
                case TimeFrame.Week:
                    begDate = m_Calendar.GetMaxDayBefore(begDate, 150U);
                    fmt = "{0:MM/dd/yy}";
                    freq = TimeFrame.Week;
                    break;
                default:
                    return;
            }

            var quotes = DataSites.LoadQuotes(m_Symbol, freq, begDate, endDate, false, false);
            var ts = new TradingSystem();
            ts.SetQuotes(quotes);

            var trend = default(TrendSign);
            int neutralnum = 0;
            var d = m_Calendar.GetMinDayAfter(drBacktesting.BegDate);
            while (d <= endDate)
            {
                var trendEndDate = endDate;
                int trendlen = ts.GetTrendLength(ref trend, d, ref trendEndDate, ref neutralnum);
                if (trendlen == 0) return;

                var item = lvxBackTesting.Items.Add(string.Format(fmt, d));
                MTools.AddSubItem(item, 1, trendlen < 0 ? "Dn" : "Up");
                MTools.AddSubItem(item, 2, $"{trendlen}");
                MTools.AddSubItem(item, 3, $"{neutralnum}");
                d = trendEndDate;
            }
        }

        private void lnkWebsite_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            MTools.OpenHtmInBrowser(e.Link.LinkData?.ToString());
        }
    }
}

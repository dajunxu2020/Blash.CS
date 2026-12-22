using System.Data;
using System.Diagnostics;
using System.Reflection;
using UI;
using WPSNET.Common;
using WPSNET.UI;

namespace Blash
{
    internal partial class mdiBLASH : Form
    {
        private const short ITEM1_MONTH = 1;
        private const short ITEM1_WEEK = 2;
        private const short ITEM1_TD = 3;
        private const short ITEM1_ENERGY = 4;
        private const short ITEM1_ENGERY30m = 5;
        private const short ITEM1_ENGERY20m = 6;
        private const short ITEM1_RSI = 7;
        private const short ITEM1_EDATE = 8;

        private const short ITEM2_RET20 = 1;
        private const short ITEM2_RET05 = 2;
        private const short ITEM2_TARGET = 3;
        private const short ITEM2_MSN = 4;
        private const short ITEM2_VOLCH = 5;
        private const short ITEM2_RT100 = 6;
        private const short ITEM2_BAR = 7;

        private const short ITEM3_SECTOR = 1;
        private const short ITEM3_INDUSTRY = 2;
        private const short ITEM3_PRICE = 3;
        private const short ITEM3_CHANGE = 4;

        private DpInteractiveBroker _InteractiveBroker;

        public mdiBLASH()
        {
            InitializeComponent();
            wskClient.Connected += wskClient_Connected;
            wskClient.Disconnected += wskClient_Disconnected;
            wskClient.ReceiveComplete += wskClient_ReceiveComplete;
            wskClient.ReceiveProgress += wskClient_ReceiveProgress;
            wskClient.ReceiveStarting += wskClient_ReceiveStarting;
        }

        private TimeSpan m_AutoDownloadBeg;
        private TimeSpan m_AutoDownloadEnd;
        private bool m_UseTrackList = true;
        private bool m_ServerMode = false;

        private FTransaction m_FTransaction;
        public FTransaction FTransaction => m_FTransaction ??= new FTransaction();

        private FOrder m_FOrder;
        public FOrder FOrder => m_FOrder ??= new FOrder();

        private Blash.BlinkWnd m_BlinkingStatus;
        private Blash.StreamerQuotesHandler m_StreamerHandler;

        private void _updateStreamerStatus(Blash.TickQuotes tq)
        {
            m_BlinkingStatus.Start();
            tsStreamer.Text = tq.Count > 1 ? $"Streamers: {tq.Count}" : "Streamer";
        }

        private void _syncItem(string stockName, ListView lv)
        {
            foreach (ListViewItem item in lv.Items)
            {
                if (item.Text == stockName)
                {
                    item.Selected = true;
                    item.EnsureVisible();
                    return;
                }
            }
        }

        public void SetupLists()
        {
            if (InvokeRequired) Invoke(() => _setupList());
            else _setupList();
        }

        private void _setupList()
        {
            lvwPerformance.Items.Clear();
            lvwTrend.Items.Clear();
            lvwProfile.Items.Clear();
            stbStock.Items["pnlNumber"].Text = "0";

            short listType;
            string sql;

            if (m_UseTrackList)
            {
                if (tstTrackTypes.SelectedIndex < 0) return;
                listType = (short)MTools.GetItemData(tstTrackTypes.ComboBox, tstTrackTypes.SelectedIndex);
                sql = MBlash.GetTrackSQL(listType);
            }
            else
            {
                if (tstScreenTypes.SelectedIndex < 0) return;
                listType = (short)MTools.GetItemData(tstScreenTypes.ComboBox, tstScreenTypes.SelectedIndex);
                sql = MBlash.GetScreenSQL(listType);
            }

            var dt = MasterDB.GetDataTable(sql);
            if (dt is null || dt.Rows.Count == 0) return;

            var minDate = DateTime.Now.Date;
            var maxDate = default(DateTime);
            var items = new ListViewItem[dt.Rows.Count];
            int index = 0;

            // --- Profile tab ---
            foreach (DataRow dr in dt.Rows)
            {
                var earnDate = dr.Value<DateTime>("dailyend", default);
                if (earnDate > maxDate) maxDate = earnDate;
                if (earnDate < minDate) minDate = earnDate;

                var item = new ListViewItem(dr.GetString("stock"));
                items[index++] = item;
                MTools.AddSubItem(item, ITEM3_SECTOR, dr.GetString("sector"));
                MTools.AddSubItem(item, ITEM3_INDUSTRY, dr.GetString("industry"));
                MTools.AddSubItem(item, ITEM3_PRICE, MTools.FmtQuote(dr.Value<decimal>("close", 0m)));
                MTools.AddSubItem(item, ITEM3_CHANGE, MTools.FmtSignedNum(dr.Value<float>("change", 0), "0.0"));
                MBlash.SetItemEarnDateColor(item, dr);
            }
            lvwProfile.Items.AddRange(items);

            // --- Trend tab ---
            index = 0;
            foreach (DataRow dr in dt.Rows)
            {
                var item = new ListViewItem(dr.GetString("stock"));
                items[index++] = item;
                MTools.AddSubItem(item, ITEM1_MONTH, dr.Value<int>("currenttrend20d", 0).ToString());
                MTools.AddSubItem(item, ITEM1_WEEK, dr.Value<int>("currenttrend05d", 0).ToString());
                MTools.AddSubItem(item, ITEM1_TD, dr.Value<float>("currenttrend01d", 0f).ToString("0"));
                MTools.AddSubItem(item, ITEM1_ENERGY, dr.Value<float>("energyRatio", 0f).ToString("0.0"));
                MTools.AddSubItem(item, ITEM1_ENGERY30m, dr.Value<float>("energy30m", 0f).ToString("0.0"));
                MTools.AddSubItem(item, ITEM1_ENGERY20m, dr.Value<float>("energy20m", 0f).ToString("0.0"));
                MTools.AddSubItem(item, ITEM1_RSI, dr.IsNull("rsi") ? "" : dr.Value<float>("rsi", 0f).ToString("0"));
                MTools.AddSubItem(item, ITEM1_EDATE, dr.Value<DateTime>("earndate", default) == default
                                                            ? "" : dr.Value<DateTime>("earndate", default).ToString("MM/dd/yy"));
                MBlash.SetItemEarnDateColor(item, dr);
            }
            lvwTrend.Items.AddRange(items);

            // --- Performance tab ---
            index = 0;
            foreach (DataRow dr in dt.Rows)
            {
                var item = new ListViewItem(dr.GetString("stock"));
                items[index++] = item;
                MTools.AddSubItem(item, ITEM2_RET20, dr.Value<float>("return20", 0f).ToString("0.0"));
                MTools.AddSubItem(item, ITEM2_RET05, dr.Value<float>("return05", 0f).ToString("0.0"));
                MTools.AddSubItem(item, ITEM2_TARGET, dr.IsNull("target") ? "" : dr.Value<float>("target", 0f).ToString("0"));
                MTools.AddSubItem(item, ITEM2_MSN, dr.GetString("msn_ratings"));

                var vol = dr.Value<long>("volume", 0);
                var volAvg = dr.Value<long>("volavg", 0);
                MTools.AddSubItem(item, ITEM2_VOLCH, vol > 0 && volAvg > 0
                    ? (vol / (double)volAvg).ToString("0.0") : "0.0");

                MTools.AddSubItem(item, ITEM2_RT100, dr.IsNull("return100") ? "" : dr.Value<float>("return100", 0f).ToString("0"));
                MTools.AddSubItem(item, ITEM2_BAR, (dr.Value<float>("barsize01d", 0f) * 100f).ToString("0.0"));
                MBlash.SetItemEarnDateColor(item, dr);
            }
            lvwPerformance.Items.AddRange(items);

            // --- Status bar date ---
            stbStock.Items["pnlDate"].Text = "DATA: ";
            if (minDate < maxDate)
                stbStock.Items["pnlDate"].Text += $"{minDate:MMM d/yyyy (dddd)}-";
            stbStock.Items["pnlDate"].Text += $"{maxDate:MMM d/yyyy (dddd)}";

            if (MasterDB.LastUpdatedDate < MBlash.Calendar.MaxHistoryDate())
            {
                stbStock.Items["pnlDate"].BackColor = Color.Red;
                stbStock.Items["pnlDate"].ForeColor = Color.White;
            }
            else
            {
                stbStock.Items["pnlDate"].BackColor = Color.FromKnownColor(KnownColor.Control);
                stbStock.Items["pnlDate"].ForeColor = Color.FromKnownColor(KnownColor.WindowText);
            }
            stbStock.Items["pnlNumber"].Text = $"COUNT: {lvwPerformance.Items.Count}/{lvwTrend.Items.Count}";
        }

        private string _getSymbol()
        {
            string symbol = tstStock.Text.Trim().ToUpper();
            if (string.IsNullOrEmpty(symbol)) return _SelectedSymbol;
            if (MasterDB.GetSecurityProps(symbol) is null)
            {
                MessageBox.Show($"Can't find {symbol}");
                return "";
            }
            return symbol;
        }

        private void _addToSuggest(string symbol)
        {
            symbol = symbol.Trim().ToUpper();
            foreach (var item in tstStock.Items)
            {
                if (item.ToString().Trim().ToUpper() == symbol) return;
            }
            tstStock.Items.Add(symbol);
        }

        private void cmdChart_Click(object sender, EventArgs e)
        {
            string symbol = _getSymbol();
            if (string.IsNullOrEmpty(symbol)) return;
            _addToSuggest(symbol);
            MBlash.OpenStockWin(symbol, "FChart", true);
        }

        private void cmdData_Click(object sender, EventArgs e)
        {
            string symbol = _getSymbol();
            if (string.IsNullOrEmpty(symbol)) return;
            _addToSuggest(symbol);
            MBlash.OpenStockWin(symbol, "FData", true);
        }

        private void tsControls_Click(object sender, MouseEventArgs e)
        {
            string symbol = _getSymbol();
            if (string.IsNullOrEmpty(symbol)) return;
            if (e.Button == MouseButtons.Right)
            {
                Form argWinObj = this;
                MBlash.ShowPopupMenu(argWinObj, symbol);
            }
        }

        private void lvwAll_ItemDoubleClick(ListViewItem item) => MBlash.OpenStockWin(item.Text, "FChart", true);
        private void lvwAll_ItemRightClick(ListViewItem item, Point pt) { Form w = this; MBlash.ShowPopupMenu(w, item.Text); }
        private void lvwProfile_ItemDoubleClick(ListViewItem item) => MBlash.OpenStockWin(item.Text, "FChart", true);
        private void lvwProfile_ItemRightClick(ListViewItem item, Point pt) { Form w = this; MBlash.ShowPopupMenu(w, item.Text); }
        private void lvwStocks_ItemDoubleClick(ListViewItem item) => MBlash.OpenStockWin(item.Text, "FChart", true);
        private void lvwStocks_ItemRightClick(ListViewItem item, Point pt) { Form w = this; MBlash.ShowPopupMenu(w, item.Text); }

        private void _setupWatchTypes()
        {
            MTools.SetComboBox(tstScreenTypes.ComboBox);
            var cbo = tstScreenTypes.ComboBox;
            MBlash.SetupWatchTypes(cbo);
        }

        private void _setupTrackTypes()
        {
            MTools.SetComboBox(tstTrackTypes.ComboBox);
            MBlash.SetupTrackTypes(tstTrackTypes.ComboBox);
            tstTrackTypes.SelectedIndex = MTools.FindListIndex(tstTrackTypes.ComboBox, MBlash.TRACK_ALL);
        }

        private void mnuTrackList_Click(object sender, EventArgs e)
        {
            var item = (ToolStripItem)sender;
            MasterDB.UpdateSecurityTrackType(MBlash.g_ContextSymbol, (int)item.Tag);
        }

        private void _openMenuLink(object sender, EventArgs e)
        {
            var item = (ToolStripItem)sender;
            MTools.OpenHtmInBrowser(item.Tag?.ToString());
        }

        private void _setupTrackListMenu()
        {
            var clickEvent = new EventHandler(mnuTrackList_Click);
            var tsi = _mnuTrackList.DropDownItems.Add("None", null, clickEvent);
            tsi.Tag = 0;

            var dt = MasterDB.GetDataTable("SELECT * FROM tblTrackLists ORDER BY track_id;");
            foreach (DataRow dr in dt.Rows)
            {
                tsi = _mnuTrackList.DropDownItems.Add(dr.GetString("name"), null, clickEvent);
                tsi.Tag = dr["track_id"];
            }
        }

        private void changeStreamerFreq_Click(object sender, EventArgs e)
        {
            var tsi = (ToolStripItem)sender;
            int freq = int.Parse(tsi.Tag?.ToString() ?? "0");
            if (freq == 0 && MBlash.ActiveStreamer().Streaming)
                MBlash.ActiveStreamer().Stop();
        }

        private void showOtherStock_Click(object sender, EventArgs e)
            => MBlash.OpenStockWin(((ToolStripItem)sender).Tag?.ToString(), "FChart", true);

        private void _downloadOtherStock(object sender, EventArgs e) => MasterDB.DownloadIndices();

        private void relinkChinaCalendar_Click(object sender, EventArgs e)
        {
            int updateCount = 0;
            var dt = MasterDB.GetDataTable("SELECT symbol FROM tblStocksPRC ORDER BY symbol;");
            foreach (DataRow dr in dt.Rows)
            {
                if (DataJetDB.RefreshLinks(dr.GetString("symbol"), true) > 0)
                    updateCount++;
            }
            MessageBox.Show($"{updateCount} securities relinked");
        }

        private void _downloadChinaStocks(object sender, EventArgs e) => MasterDB.DownloadChinaQuotes();

        private void _setupChinaMarketMenu()
        {
            var clickEvent = new EventHandler(showOtherStock_Click);
            var dt = MasterDB.GetDataTable("SELECT * FROM tblStocksPRC ORDER BY industry_num, id;");
            int industryNum = dt.Rows[0].GetInt("industry_num");

            foreach (DataRow dr in dt.Rows)
            {
                if (dr.GetInt("industry_num") != industryNum)
                {
                    _mnuToolChinaMarket.DropDownItems.Add(new ToolStripSeparator());
                    industryNum = dr.GetInt("industry_num");
                }
                var tsi = _mnuToolChinaMarket.DropDownItems.Add(dr.GetString("name"), null, clickEvent);
                tsi.Tag = dr["symbol"];
            }
            _mnuToolChinaMarket.DropDownItems.Add(new ToolStripSeparator());
            _mnuToolChinaMarket.DropDownItems.Add("Download", null, new EventHandler(_downloadChinaStocks));
            _mnuToolChinaMarket.DropDownItems.Add("ReLink", null, new EventHandler(relinkChinaCalendar_Click));
        }

        private void _setupOtherStocksMenu()
        {
            var clickEvent = new EventHandler(showOtherStock_Click);
            var dt = MasterDB.GetDataTable("SELECT * FROM qyStocksOther ORDER BY industry_num, id;");
            int industryNum = dt.Rows[0].GetInt("industry_num");

            foreach (DataRow dr in dt.Rows)
            {
                var tsi = _mnuToolOtherStocks.DropDownItems.Add(dr.GetString("name"), null, clickEvent);
                tsi.Tag = dr["stock"];
                if (dr.GetInt("industry_num") != industryNum)
                {
                    _mnuToolOtherStocks.DropDownItems.Add(new ToolStripSeparator());
                    industryNum = dr.GetInt("industry_num");
                }
            }
            _mnuToolOtherStocks.DropDownItems.Add(new ToolStripSeparator());
            _mnuToolOtherStocks.DropDownItems.Add("Download", null, new EventHandler(_downloadOtherStock));
        }

        private void _setupLinks(ToolStripMenuItem tsi, System.Xml.XmlNode linkNode)
        {
            var clickEvent = new EventHandler(_openMenuLink);
            var nodeList = linkNode.SelectNodes("Links/*");
            foreach (System.Xml.XmlNode node in nodeList)
            {
                switch (node.Attributes["type"].InnerText.ToLower())
                {
                    case "url":
                        var urlItem = (ToolStripMenuItem)tsi.DropDownItems.Add(node.Attributes["name"].InnerText, null, clickEvent);
                        urlItem.Tag = node.InnerText;
                        break;
                    case "links":
                        var subItem = (ToolStripMenuItem)tsi.DropDownItems.Add(node.Attributes["name"].InnerText);
                        _setupLinks(subItem, node);
                        break;
                    case "separator":
                        tsi.DropDownItems.Add(new ToolStripSeparator());
                        break;
                }
            }
        }

        private void _setupLinksMenu()
        {
            var xf = new XmlFile();
            xf.Load(MBlash.g_Config.GetString("System", "Links"));
            _setupLinks(_mnuNewLinks, xf.XmlDoc);
        }

        private void _setupStreamerMenu()
        {
            var clickEvent = new EventHandler(changeStreamerFreq_Click);
            foreach (var (label, tag) in new[] { ("1 Sec","1"),("2 Sec","2"),("5 Sec","5"),("10 Sec","10"),
                                                  ("15 Sec","15"),("30 Sec","30"),("60 Sec","60"),("Stop","0") })
            {
                var tsi = msStreamer.Items.Add(label, null, clickEvent);
                tsi.Tag = tag;
            }
        }

        private void mdiBLASH_Load(object sender, EventArgs e)
        {
            MBlash.g_BlashWin = this;
            FormExt.MdiOwner = this;

            lvwTrend.View = View.Details;
            lvwProfile.View = View.Details;
            lvwPerformance.View = View.Details;

            string duration = MBlash.g_Config.GetString("Data", "AutoDownloadDuration");
            if (string.IsNullOrEmpty(duration.Trim()))
            {
                tmrMain.Enabled = false;
            }
            else
            {
                if (DateTime.TryParse(MBlash.g_Config.GetString("Data", "AutoDownloadBegin"), out var tm))
                    m_AutoDownloadBeg = new TimeSpan(tm.Hour, tm.Minute, tm.Second);
                m_AutoDownloadEnd = m_AutoDownloadBeg + TimeSpan.FromHours(double.Parse(duration));
                if (m_AutoDownloadBeg < m_AutoDownloadEnd)
                {
                    if (!int.TryParse(MBlash.g_Config.GetString("Data", "AutoDownloadInterval"), out int interval))
                        interval = 30000;
                    tmrMain.Interval = interval;
                    tmrMain.Enabled = true;
                }
            }

            var screen = Screen.AllScreens[0];
            Width = screen.WorkingArea.Width - 30;
            Height = screen.WorkingArea.Height - 30;
            CenterToScreen();

            lvwTrend.AllowDrop = true;
            lvwPerformance.AllowDrop = true;
            lvwProfile.AllowDrop = true;

            _setupStreamerMenu();
            _setupLinksMenu();
            _setupTrackListMenu();
            _setupOtherStocksMenu();
            _setupChinaMarketMenu();

            _InteractiveBroker = (DpInteractiveBroker)DataSites.GetDataProvider(DataSite.IntractiveBroker);

            wskClient.BufferSize = MBlash.g_Config.GetString("System", "ClientBufferSize").ToInt(65536); ;
            MBlash.g_ClientSession = new Blash.SocketSession(wskClient);

            _setupWatchTypes();
            _setupTrackTypes();

            IsMdiContainer = true;

            var asm = Assembly.GetExecutingAssembly().GetName();
            var ver = asm.Version;
            var exePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory,
                                       AppDomain.CurrentDomain.FriendlyName + ".exe");
            var buildDate = File.Exists(exePath) ? File.GetLastWriteTime(exePath).ToString("MMM d, yyyy") : "";
            stbStock.Items["pnlBuild"].Text = $"BUILD: {ver.Major}.{ver.Minor}.{ver.Revision} ({buildDate})";

            m_ServerMode = MBlash.g_Config.GetString("System", "StartAsServer").ToUpper() == "YES";

            while (!Markets.CheckCalendars())
            {
                My.MyProject.Forms.FMarketDates.ShowDialog(this);
                if (My.MyProject.Forms.FMarketDates.Skipped) break;
            }
            if (My.MyProject.Forms.m_FMarketDates is not null)
                My.MyProject.Forms.FMarketDates.Close();

            m_BlinkingStatus = new Blash.BlinkWnd(new Blash.DrawObjectDelegate(this._setButtonColor));
            m_StreamerHandler = new Blash.StreamerQuotesHandler(this._updateStreamerStatus);
            MBlash.ActiveStreamer().Attach(m_StreamerHandler);
        }

        private void _doSetButtonColor(Color foreColor, Color backColor)
        {
            tsStreamer.ForeColor = foreColor;
            tsStreamer.BackColor = backColor;
        }

        private void _setButtonColor(Color foreColor, Color backColor)
        {
            if (InvokeRequired) BeginInvoke(() => _doSetButtonColor(foreColor, backColor));
            else _doSetButtonColor(foreColor, backColor);
        }

        private void mdiBLASH_FormClosing(object sender, FormClosingEventArgs e)
        {
            MBlash.ActiveStreamer().Detach(m_StreamerHandler);
            if (wskClient.State == Winsock.WinsockStates.Connected)
                wskClient.Close();
        }

        private void mdiBLASH_FormClosed(object sender, FormClosedEventArgs e)
        {
            _InteractiveBroker = null;
            MBlash.ExitProgram();
        }

        public void _doTwsConnect() => _InteractiveBroker.Connect();

        public void ConnectTwsIB()
        {
            if (InvokeRequired) Invoke(() => _doTwsConnect());
            else _doTwsConnect();
        }

        private void mnuFile_Click(object sender, EventArgs e)
        {
            short index = (short)MTools.ParseIndex(((ToolStripMenuItem)sender).Name);
            string symbol = _SelectedSymbol;

            switch (index)
            {
                case 0: // collect data
                    {
                        var lastDate = MBlash.Calendar.MaxHistoryDate();
                        if (MessageBox.Show($"Are you sure to download {MTools.FmtDate(lastDate)} data?\n(make sure to log in IB)",
                                Text, MessageBoxButtons.YesNo) != DialogResult.Yes) return;
                        MasterDB.DownloadData(lastDate, false);
                        break;
                    }
                case 1: // download data
                    {
                        try
                        {
                            My.MyProject.Forms.FDownload.ShowWindow(this);
                        }
                        catch (Exception ex) { MessageBox.Show(ex.Message); return; }

                        if (My.MyProject.Forms.FDownload.Canceled()) return;

                        if (My.MyProject.Forms.FDownload.MissingDate)
                        {
                            try
                            {
                                MasterDB.DownloadMissingQuotes(My.MyProject.Forms.FDownload.SrcSite, DataSite.JetDB,
                                    My.MyProject.Forms.FDownload.DataType == QuoteType.Intra,
                                    My.MyProject.Forms.FDownload.BegDate,
                                    My.MyProject.Forms.FDownload.LastCheckDate);
                            }
                            catch (Exception ex) { MessageBox.Show(ex.Message); }
                        }
                        else if (My.MyProject.Forms.FDownload.DataType == QuoteType.Intra)
                        {
                            MasterDB.DownloadIntraQuotes(My.MyProject.Forms.FDownload.SrcSite, DataSite.JetDB,
                                My.MyProject.Forms.FDownload.BegDate,
                                My.MyProject.Forms.FDownload.EndDate,
                                My.MyProject.Forms.FDownload.DateCheck);
                        }
                        else
                        {
                            MasterDB.DownloadDailyQuotes(My.MyProject.Forms.FDownload.SrcSite, DataSite.JetDB,
                                My.MyProject.Forms.FDownload.EndDate);
                        }
                        My.MyProject.Forms.FDownload.Close();
                        break;
                    }
                case 2: // download weekly
                    {
                        if (MessageBox.Show("Are you sure to download weekly data?",
                                Text, MessageBoxButtons.YesNo) != DialogResult.Yes) return;
                        MasterDB.DownloadWeeklyData();
                        _setupList();
                        break;
                    }
                case 3: break; // bar
                case 4: // add new stock
                    My.MyProject.Forms.FNew.Show(this);
                    break;
                case 5: break; // update stock profile
                case 6: // rename a stock
                    {
                        using var dlg = new InputBoxDialog($"Rename {symbol}?");
                        dlg.ShowDialog(this);
                        string newName = dlg.GetText().Trim().ToUpper();
                        if (string.IsNullOrEmpty(newName) || newName == symbol) return;
                        if (MessageBox.Show($"Want to rename {symbol} to {newName}?",
                                Text, MessageBoxButtons.YesNo) != DialogResult.Yes) return;
                        MasterDB.RenameSecurity(symbol, newName);
                        _setupList();
                        break;
                    }
                case 7: // delete stock
                    {
                        if (string.IsNullOrEmpty(symbol)) return;
                        if (MessageBox.Show($"Delete stock {symbol}?",
                                Text, MessageBoxButtons.YesNo) != DialogResult.Yes) return;
                        MasterDB.DeleteSecurity(symbol);
                        _setupList();
                        break;
                    }
                case 8: break; // bar
                case 9: // re-download quotes
                    {
                        if (MessageBox.Show($"Redownload daily quotes for '{symbol}'?",
                                Text, MessageBoxButtons.YesNo) != DialogResult.Yes) return;
                        int count = MasterDB.RedownloadSecurityQuotes(symbol, false, MBlash.Calendar.MinDate, DateTime.Now.Date);
                        MessageBox.Show(count > 0
                            ? $"Successfully downloaded {count} quotes for {symbol}"
                            : $"Failed to redownload quotes for {symbol}");
                        break;
                    }
                case 10: MTest.Test(); break;
                case 11: // split
                    My.MyProject.Forms.FSplit.Stock = symbol;
                    My.MyProject.Forms.FSplit.Show(this);
                    break;
                case 12: break; // bar
                case 13: // update stats
                    {
                        if (MessageBox.Show("Are you sure to update stats?",
                                Text, MessageBoxButtons.YesNo) != DialogResult.Yes) return;
                        using (new WPSNET.UI.WaitCursor(disableForm: true))
                        {
                            MasterDB.UpdateDaily();
                            _setupList();
                        }
                        break;
                    }
                case 14: // find missing quotes
                    {
                        if (MessageBox.Show("Are you sure to find missing dates?",
                                Text, MessageBoxButtons.YesNo) != DialogResult.Yes) return;
                        break;
                    }
                case 15: break; // bar
                case 16: SecurityCache.ClearCacheQuotes(); break;
                case 17: _setupList(); break;
            }
        }

        private void mnuContext_Click(object sender, EventArgs e)
        {
            short index = (short)MTools.ParseIndex(((ToolStripMenuItem)sender).Name);
            MBlash.PopupStockMenu(MBlash.g_ContextSymbol, index);
        }

        private void mnuTool_Click(object sender, EventArgs e)
        {
            short index = (short)MTools.ParseIndex(((ToolStripMenuItem)sender).Name);
            object winForm = index switch
            {
                0 => My.MyProject.Forms.FTools,
                1 => My.MyProject.Forms.FVipHelper,
                3 => My.MyProject.Forms.FSectorRadar,
                4 => My.MyProject.Forms.FStockRadar,
                6 => My.MyProject.Forms.FWatchList,
                7 => My.MyProject.Forms.FMarketDates,
                8 => My.MyProject.Forms.FPort,
                9 => My.MyProject.Forms.FPnL,
                10 => My.MyProject.Forms.FTrackPad,
                _ => null
            };
            if (winForm is null) return;
            if (winForm is FormExt)
                MBlash.OpenWindow((Form)winForm, null);
            else
                MBlash.OpenWindow((Form)winForm, MBlash.g_BlashWin);
        }

        private void mnuWindow_Click(object sender, EventArgs e)
        {
            short index = (short)MTools.ParseIndex(((ToolStripMenuItem)sender).Name);
            switch (index)
            {
                case 0: LayoutMdi(MdiLayout.TileHorizontal); break;
                case 1: LayoutMdi(MdiLayout.TileVertical); break;
                case 2: LayoutMdi(MdiLayout.Cascade); break;
                case 3: break;
                case 4:
                    for (int i = MdiChildren.Length - 1; i >= 0; i--)
                        MdiChildren[i].Close();
                    break;
                case 5:
                    for (int i = Application.OpenForms.Count - 1; i >= 0; i--)
                    {
                        var f = Application.OpenForms[i];
                        if (f is IStockWin) { f.ShowInTaskbar = false; f.MdiParent = MBlash.g_BlashWin; }
                    }
                    break;
                case 6:
                    for (int i = Application.OpenForms.Count - 1; i >= 0; i--)
                    {
                        var f = Application.OpenForms[i];
                        if (f is IStockWin) { f.ShowInTaskbar = true; f.MdiParent = null; }
                    }
                    break;
                case 7:
                    for (int i = Application.OpenForms.Count - 1; i >= 0; i--)
                    {
                        var f = Application.OpenForms[i];
                        if (f is IStockWin && f.WindowState != FormWindowState.Minimized)
                            f.WindowState = FormWindowState.Minimized;
                    }
                    break;
                case 8:
                    for (int i = Application.OpenForms.Count - 1; i >= 0; i--)
                    {
                        var f = Application.OpenForms[i];
                        if (f is IStockWin && f.WindowState == FormWindowState.Minimized)
                            f.WindowState = FormWindowState.Normal;
                    }
                    break;
            }
        }

        private string _SelectedSymbol
        {
            get
            {
                ListView lvw = tabStocks.SelectedIndex switch
                {
                    0 => lvwProfile,
                    1 => lvwPerformance,
                    2 => lvwTrend,
                    _ => throw new Exception("Invalid listview object")
                };
                if (lvw.SelectedItems.Count == 0) return tstStock.Text.Trim();
                return lvw.SelectedItems[0]?.Text ?? "";
            }
        }

        private void cboStock_TextChanged(object sender, EventArgs e)
        {
            string issueName = tstStock.Text.Trim().ToUpper();
            foreach (ListViewItem item in lvwTrend.Items)
            {
                if (item.Text == issueName)
                {
                    item.EnsureVisible();
                    item.Selected = true;
                    _syncItem(item.Text, lvwPerformance);
                    _syncItem(item.Text, lvwProfile);
                    return;
                }
            }
        }

        private void cboStock_KeyPress(object sender, KeyPressEventArgs e)
        {
            char ch = e.KeyChar;
            if (ch == (char)13)
            {
                cmdChart_Click(cmdChart, EventArgs.Empty);
                return;
            }
            if (ch >= 'a' && ch <= 'z')
                ch = char.ToUpper(ch);
            e.KeyChar = ch;
            if (ch == (char)0) e.Handled = true;
        }

        ~mdiBLASH() { }

        private void tstScreenTypes_SelectedIndexChanged(object sender, EventArgs e)
        {
            m_UseTrackList = false;
            tstTrackTypes.ComboBox.BackColor = Color.FromKnownColor(KnownColor.Control);
            tstScreenTypes.ComboBox.BackColor = Color.FromKnownColor(KnownColor.Window);
            _setupList();
        }

        private void tstTrackTypes_SelectedIndexChanged(object sender, EventArgs e)
        {
            m_UseTrackList = true;
            tstTrackTypes.ComboBox.BackColor = Color.FromKnownColor(KnownColor.Window);
            tstScreenTypes.ComboBox.BackColor = Color.FromKnownColor(KnownColor.Control);
            _setupList();
        }

        private void lvwAll_ItemActivate(object sender, EventArgs e)
        {
            string text = lvwTrend.SelectedItems[0].Text;
            _syncItem(text, lvwPerformance);
            _syncItem(text, lvwProfile);
        }

        private void lvwProfile_ItemActivate(object sender, EventArgs e)
        {
            string text = lvwProfile.SelectedItems[0].Text;
            _syncItem(text, lvwPerformance);
            _syncItem(text, lvwTrend);
        }

        private void lvwStocks_ItemActivate(object sender, EventArgs e)
        {
            string text = lvwPerformance.SelectedItems[0].Text;
            _syncItem(text, lvwTrend);
            _syncItem(text, lvwProfile);
        }

        private void lvwAll_ItemCheck(object sender, ItemCheckEventArgs e) { var _ = lvwTrend.Items[e.Index]; }
        private void lvwProfile_ItemCheck(object sender, ItemCheckEventArgs e) { var _ = lvwProfile.Items[e.Index]; }

        private void mnuServerMenuItem_Click(object sender, EventArgs e)
        {
            pnlMode.Text = "Server";
            Hide();
            My.MyProject.Forms.FServer.Show();
        }

        private void mnuConnectMenuItem_Click(object sender, EventArgs e)
        {
            if (wskClient.State != Winsock.WinsockStates.Closed) wskClient.Close();
            MBlash.g_ClientSession.Connect();
        }

        private void mnuDisconnectMenuItem_Click(object sender, EventArgs e)
        {
            if (wskClient.State != Winsock.WinsockStates.Closed) wskClient.Close();
            mnuDataConnect.Enabled = true;
            pnlMode.ToolTipText = "Disconnected";
        }

        private void mnuUpdateMenuItem_Click(object sender, EventArgs e)
            => MBlash.g_ClientSession.Execute(Blash.SessionCommand.GetMasterDB);

        private void wskClient_Connected(object sender, Winsock.WinsockConnectedEventArgs e)
        {
            MBlash.g_ClientSession.ResetStats();
            pnlMode.BackColor = Color.GreenYellow;
            pnlMode.Text = "Connected";
            pnlMode.ToolTipText = wskClient.Tunnel.Server != ""
                ? $"Blash Server {wskClient.Tunnel.RemoteHost}:{wskClient.Tunnel.RemotePort} (via {wskClient.Tunnel.Server}:{wskClient.Tunnel.Port})"
                : $"Blash Server {wskClient.RemoteHost}:{wskClient.RemotePort}";
            mnuDataConnect.Enabled = false;
            mnuDataAccount.Enabled = true;
            mnuDataUpdate.Enabled = true;
            mnuDataRestartServer.Enabled = true;
            mnuDataSuspend.Enabled = true;
        }

        private void wskClient_Disconnected(object sender, EventArgs e)
        {
            pnlMode.Text = "Disconnected";
            pnlMode.BackColor = Color.FromKnownColor(KnownColor.Control);
            mnuDataConnect.Enabled = true;
            mnuDataAccount.Enabled = false;
            mnuDataUpdate.Enabled = false;
            mnuDataRestartServer.Enabled = false;
            mnuDataSuspend.Enabled = false;
        }

        private void wskClient_ErrorReceived(object sender, Winsock.WinsockErrorReceivedEventArgs e)
            => Debug.Print(e.Details);

        private string _formatStats(string defText)
        {
            try
            {
                int numBytes = (int)MBlash.g_ClientSession.Stats.byteRecv;
                if (numBytes == 0) return defText;
                int numSecs = (int)Math.Round((DateTime.Now - MBlash.g_ClientSession.Stats.start).TotalSeconds + 1d);
                string statsText;
                if (numBytes < 1000)
                {
                    statsText = $"{numBytes}B";
                }
                else if (numBytes < 1_000_000)
                {
                    var kb = numBytes / 1000d;
                    int digits = (int)Math.Round(Math.Truncate(Math.Log10(kb)));
                    statsText = $"{Math.Round(kb, 3 - digits)}K";
                }
                else
                {
                    var mb = numBytes / 1_000_000d;
                    int digits = (int)Math.Round(Math.Truncate(Math.Log10(mb)));
                    statsText = $"{Math.Round(mb, 3 - digits)}M";
                }
                return $"{statsText} {numBytes * 8 / 1000d / numSecs:0.0}k/s";
            }
            catch { return defText; }
        }

        private void wskClient_ReceiveComplete(object sender, Winsock.WinsockReceiveEventArgs e)
        {
            pnlMode.Text = _formatStats(pnlMode.Text);
            prgServer.Value = 0;
            prgServer.Visible = false;
            tsStreamer.Visible = true;
        }

        private void wskClient_ReceiveProgress(object sender, Winsock.WinsockReceiveEventArgs e)
            => prgServer.Value = (int)e.ReceivedPercent;

        private void wskClient_ReceiveStarting(object sender, Winsock.WinsockReceiveEventArgs e)
        {
            tsStreamer.Visible = false;
            prgServer.Visible = true;
            prgServer.Value = 0;
        }

        private void mnuGetSplits_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are you sure to download split table?",
                    Text, MessageBoxButtons.YesNo) != DialogResult.Yes) return;
            SecurityData.DownloadSplitTable(12);
        }

        private void mnuGetSecurities_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are you sure to download security list?",
                    Text, MessageBoxButtons.YesNo) != DialogResult.Yes) return;
            MasterDB.DownloadSecurityList();
        }

        private void mnuGetETFs_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are you sure to download ETF list?",
                    Text, MessageBoxButtons.YesNo) != DialogResult.Yes) return;
            int newCount = 0;
            int downloadCount = MasterDB.DownloadETFInfo(ref newCount);
            MessageBox.Show($"Downloaded {downloadCount} ETFs with {newCount} new symbols found.");
        }

        private void mnuGetAddresses_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are you sure to download company addresses?",
                    Text, MessageBoxButtons.YesNo) != DialogResult.Yes) return;
            MasterDB.DownloadProfile();
        }

        private void mnuGetERs_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are you sure to update ER dates?",
                    Text, MessageBoxButtons.YesNo) != DialogResult.Yes) return;
            int numDays = MBlash.g_Config.GetValue<int>("Data", "NumErDate", 45).ToString().ToInt(45);
            MasterDB.DownloadErInfo(numDays);
        }

        private void mnuIBTrd_Click(object sender, EventArgs e)
        {
            var f = new FAccount();
            f.SetBroker(TradeBrokers.IBTRADE);
            f.Show(this);
        }

        private void mnuAccountAmtrd_Click(object sender, EventArgs e)
        {
            var f = new FAccount();
            f.SetBroker(TradeBrokers.AMTRADE);
            f.Show(this);
        }

        private void ItemDrag(object sender, ItemDragEventArgs e)
        {
            if (e.Item is ListViewItem lvi)
                ((ListViewEx)sender).DoDragDrop(lvi.Text, DragDropEffects.Copy);
        }

        private void _mnuTrackList_Click(object sender, EventArgs e)
        {
            var dt = MasterDB.GetDataTable($"SELECT * FROM tblStocks WHERE stock={MBlash.g_ContextSymbol.Quote1()}");
            if (dt is null || dt.Rows.Count == 0) return;
            int trackType = dt.Rows[0].GetInt("tracktype");
            foreach (ToolStripMenuItem tsi in ((ToolStripMenuItem)sender).DropDownItems)
                tsi.Checked = tsi.Tag is int tag && tag == trackType;
        }

        private void mnuRefreshLinks_Click(object sender, EventArgs e)
        {
            int updateCount = 0;
            var dt = MasterDB.GetDataTable("SELECT stock FROM tblStocks ORDER BY stock;");
            foreach (DataRow dr in dt.Rows)
            {
                if (DataJetDB.RefreshLinks(dr.GetString("stock"), true) > 0)
                    updateCount++;
            }
            MessageBox.Show($"{updateCount} securities relinked");
        }

        private void mnuGetRatings_Click(object sender, EventArgs e) => MasterDB.DownloadRatings();

        private void _mnuTrackNow_Click(object sender, EventArgs e)
            => MasterDB.UpdateSecurityDailyWatch(MBlash.g_ContextSymbol, MBlash.WATCH_BUY);

        private void mnuDataRestartServer_Click(object sender, EventArgs e)
            => MBlash.g_ClientSession.Execute(Blash.SessionCommand.RestartServer, 6677);

        private void msContextPopup_Closing(object sender, ToolStripDropDownClosingEventArgs e) { }

        private void msContextPopup_Opening(object sender, System.ComponentModel.CancelEventArgs e)
        {
            bool isChartTab = ((ContextMenuStrip)sender).SourceControl is ChartTabControl;
            mnuChartTabSep.Visible = isChartTab;
            mnuChartTabClose.Visible = isChartTab;
            if (isChartTab)
                mnuChartTabClose.Click += ((ChartTabControl)((ContextMenuStrip)sender).SourceControl).ClosingHandler;

            var dr = MasterDB.GetSecurityData(MBlash.g_ContextSymbol);
            if (dr is null) return;
            _mnuContext_16.Text = dr.GetInt("industry_num") == MBlash.INTRADAY_INDUSTRY ? "&Holdings" : "&Analysts";
        }

        private void _updateData()
        {
            if (MasterDB.CollectingData || MasterDB.AutoDownloadCanceled) return;
            var now = DateTime.Now;
            if (now < now.Date + m_AutoDownloadBeg || now > now.Date + m_AutoDownloadEnd) return;

            var lastDate = MBlash.Calendar.MaxHistoryDate();
            if (lastDate > MasterDB.LastUpdatedDate)
            {
                MBlash.g_Mail?.AddLine($"{now} Start downloading data");
                bool lastRun = MBlash.g_Mail is not null &&
                               DateTime.Now + TimeSpan.FromSeconds(tmrMain.Interval / 1000d) >= now.Date + m_AutoDownloadEnd;
                MasterDB.DownloadData(lastDate, lastRun);
            }
        }

        private DateTime __shutdownPC_lastShutdownDate = default;

        private void _shutdownPC()
        {
            if (MasterDB.CollectingData) return;
            if (MBlash.g_Config.GetString("System", "AutoShutdown").ToLower() != "yes") return;

            var now = DateTime.Now;
            if (__shutdownPC_lastShutdownDate != default && now.Date == __shutdownPC_lastShutdownDate.Date) return;

            if (!TimeSpan.TryParse(MBlash.g_Config.GetString("System", "ShutdownTime"), out var shutdownTime))
                return;

            if (now > now.Date + shutdownTime &&
                (__shutdownPC_lastShutdownDate == default || __shutdownPC_lastShutdownDate < now.Date))
            {
                __shutdownPC_lastShutdownDate = now.Date;
                MBlash.g_BlashServer?.BroadcastMsg("Shutdown",
                    $"Blash server will shutdown in {My.MyProject.Forms.FShutdown.Delay / 60d} minutes");
                My.MyProject.Forms.FShutdown.Show();
                My.MyProject.Forms.FShutdown.StartCountdown();
            }
        }

        private void _suspendServer(PowerState ps)
        {
            if (MessageBox.Show("Are you sure to suspend server?",
                    Text, MessageBoxButtons.YesNo) != DialogResult.Yes) return;
            MBlash.g_ClientSession.Execute(Blash.SessionCommand.ComputerControl, ps);
        }

        private void mnuSuspendHibernate_Click(object sender, EventArgs e) => _suspendServer(PowerState.Hibernate);
        private void mnuSuspendStandby_Click(object sender, EventArgs e) => _suspendServer(PowerState.Suspend);

        private void tmrMain_Tick(object sender, EventArgs e)
        {
            if (_InteractiveBroker.Client.IsConected()) _updateData();
            else ConnectTwsIB();
            _shutdownPC();
        }

        private void mdiBLASH_Shown(object sender, EventArgs e)
        {
            if (m_ServerMode)
            {
                mnuDataServer.PerformClick();
                m_ServerMode = false;
            }
        }

        private void mnuHostReboot_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are you sure to reboot server?",
                    Text, MessageBoxButtons.YesNo) != DialogResult.Yes) return;
            MBlash.g_ClientSession.Execute(Blash.SessionCommand.ComputerControl, ComputerControl.Reboot);
        }

        private void mnuHostShutdown_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are you sure to shutdown server?",
                    Text, MessageBoxButtons.YesNo) != DialogResult.Yes) return;
            MBlash.g_ClientSession.Execute(Blash.SessionCommand.ComputerControl, ComputerControl.Shutdown);
        }

        private void _mnuToolMarketTracker_Click(object sender, EventArgs e)
            => My.MyProject.Forms.FMarketTracker.Show(this);

        private void tsStreamer_DoubleClick(object sender, EventArgs e)
        {
            if (!MBlash.ActiveStreamer().Active)
            {
                MessageBox.Show("QuoteTracker is inactive");
                return;
            }
            if (MBlash.ActiveStreamer().Streaming) MBlash.ActiveStreamer().Stop();
            else MBlash.ActiveStreamer().Start();
        }

        private void pnlMode_MouseDown(object sender, MouseEventArgs e)
            => msStreamer.Show(stbStock, new Point(e.X + pnlMode.Bounds.Left, e.Y));

        private void mnuGetSecurities_MouseEnter(object sender, EventArgs e) { }
    }
}

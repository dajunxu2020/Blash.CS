using Stock;
using System.Collections;
using System.Data;
using System.Data.Common;
using System.Data.OleDb;
using WPSNET.Common;

namespace Blash
{

    public partial class FMarketTracker
    {

        private struct _TrackItem
        {

            private const int TRACK_NAME = 0;
            private const int TRACK_MOMENTDAILY = 1;
            private const int TRACK_01D = 2;
            private const int TRACK_MOMENTINTRA = 3;
            private const int TRACK_60M = 4;
            private const int TRACK_30M = 5;
            private const int TRACK_15M = 6;
            private const int TRACK_10M = 7;
            private const int TRACK_05M = 8;
            private const int TRACK_GAIN = 9;
            private const int TRACK_HIT = 10;
            private const int TRACK_LAST = 11;
            private const int TRACK_CHANGE = 12;

            // Public ViewItem As ListViewItem
            // Public Symbol As String
            public float Price;
            public float Last;
            public float Change;
            public float Gain;
            public int Hit;
            public SortedList<float, int> Levels;
            public QuoteSeries Quotes;
            public int Trend30m;
            public int Trend60m;
            public int Trend01d;
            public float BarSize01d;
            public float BarSize60m;
            public float BarSize30m;
            public int MomentumDaily;
            public int MomentumIntra;
            public int Trend15m;
            public int Trend10m;
            public int Trend05m;

            public void UpdateView(ref ListViewItem ViewItem)
            {
                MTools.AddSubItem(ViewItem, TRACK_01D, Trend01d.ToString());
                MTools.AddSubItem(ViewItem, TRACK_MOMENTDAILY, MomentumDaily.ToString());
                MTools.AddSubItem(ViewItem, TRACK_MOMENTINTRA, MomentumIntra.ToString());
                MTools.AddSubItem(ViewItem, TRACK_60M, Trend60m.ToString());
                MTools.AddSubItem(ViewItem, TRACK_30M, Trend30m.ToString());
                // AddSubItem(ViewItem, TRACK_15M, Trend15m)
                MTools.AddSubItem(ViewItem, TRACK_10M, Trend10m.ToString());
                MTools.AddSubItem(ViewItem, TRACK_05M, Trend05m.ToString());
                MTools.AddSubItem(ViewItem, TRACK_GAIN, MTools.FmtSignedNum(Gain, "0.0%"));
                MTools.AddSubItem(ViewItem, TRACK_HIT, Hit.ToString());
                MTools.AddSubItem(ViewItem, TRACK_LAST, MTools.FmtQuote((decimal)Price));
                MTools.AddSubItem(ViewItem, TRACK_CHANGE, MTools.FmtSignedNum(Change, "0.0%"));
            }

            public void Update(TradingSystem Ts, int DailyMomentumTraceBack, int IntraMomentumTraceBack)
            {

                var sign = default(TrendSign);
                QuoteSeries tempQuotes;
                if (Quotes is null)
                {
                    return;
                }

                Ts.SetQuotes(Quotes);
                //int argNumNeutral = 0;
                Trend05m = Ts.GetTrendLength(ref sign);
                MomentumIntra = Ts.FindMomentum(BarSize30m, IntraMomentumTraceBack);

                tempQuotes = Quotes.Transform(TimeFrame.Min10);
                Ts.SetQuotes(tempQuotes);
                //int argNumNeutral1 = 0;
                Trend10m = Ts.GetTrendLength(ref sign);
                if (Ts.FindMomentum(BarSize60m, IntraMomentumTraceBack) > 0)
                {
                    MomentumIntra = 2;
                }

                // Ts.SetQuotes(Quotes.Transform(TimeFrame.Min15))
                // Trend15m = Ts.GetTrendLength(sign)

                tempQuotes = tempQuotes.Transform(TimeFrame.Min30);
                Ts.SetQuotes(tempQuotes);
                //int argNumNeutral2 = 0;
                Trend30m = Ts.GetTrendLength(ref sign);

                tempQuotes = tempQuotes.Transform(TimeFrame.Hour);
                Ts.SetQuotes(tempQuotes);
                //int argNumNeutral3 = 0;
                Trend60m = Ts.GetTrendLength(ref sign);
                MomentumDaily = Ts.FindMomentum(BarSize01d, DailyMomentumTraceBack);


                var index = default(int);
                int status;
                float lolevel = default, hilevel = default;
                SingleQuote quote = Quotes.Last;
                status = PriceLevels.GetBoundLevels(Levels, quote, ref index, ref lolevel, ref hilevel);
                if (status == 0)
                {
                    Hit = Levels.Values[index];
                }
                else
                {
                    Hit = -1;
                }

                Gain = hilevel / quote.C - 1;

                Price = quote.C;

                Change = Price / Last - 1f;
            }

        }

        #region Listview Item Comparers

        private class _TrendComparer : IComparer
        {

            private Dictionary<string, _TrackItem> m_TrackItems;
            public _TrendComparer(Dictionary<string, _TrackItem> TrackItems)
            {
                m_TrackItems = TrackItems;
            }
            public int Compare(object x, object y)
            {
                var TrackItemX = m_TrackItems[((ListViewItem)x).Text];
                var TrackItemY = m_TrackItems[((ListViewItem)y).Text];

                if (TrackItemX.MomentumDaily != TrackItemY.MomentumDaily)
                {
                    return TrackItemY.MomentumDaily - TrackItemX.MomentumDaily;
                }

                int trendX = TrackItemX.Trend05m + TrackItemX.Trend10m + TrackItemX.Trend30m + TrackItemX.Trend60m;
                int trendY = TrackItemY.Trend05m + TrackItemY.Trend10m + TrackItemY.Trend30m + TrackItemY.Trend60m;
                if (trendX != trendY)
                {
                    return trendY - trendX;
                }
                else
                {
                    trendX = TrackItemX.Trend10m + TrackItemX.Trend30m + TrackItemX.Trend60m;
                    trendY = TrackItemY.Trend10m + TrackItemY.Trend30m + TrackItemY.Trend60m;
                    return trendY - trendX;
                }
            }
        }


        private class _IntraTrendComparer : IComparer<ListViewItem>
        {
            private Dictionary<string, _TrackItem> m_TrackItems;
            public _IntraTrendComparer(Dictionary<string, _TrackItem> TrackItems)
            {
                m_TrackItems = TrackItems;
            }
            public int Compare(ListViewItem x, ListViewItem y)
            {
                var TrackItemX = m_TrackItems[x.Text];
                var TrackItemY = m_TrackItems[y.Text];
                int trendX = TrackItemX.Trend05m + TrackItemX.Trend10m + TrackItemX.Trend30m + TrackItemX.Trend60m;
                int trendY = TrackItemY.Trend05m + TrackItemY.Trend10m + TrackItemY.Trend30m + TrackItemY.Trend60m;
                if (trendX != trendY)
                {
                    return trendX - trendY;
                }
                else
                {
                    trendX = TrackItemX.Trend10m + TrackItemX.Trend30m + TrackItemX.Trend60m;
                    trendY = TrackItemY.Trend10m + TrackItemY.Trend30m + TrackItemY.Trend60m;
                    return trendX - trendY;
                }
            }
        }

        private class _IntraMomentumComparer : IComparer<_TrackItem>
        {
            public int Compare(_TrackItem x, _TrackItem y)
            {
                return default;

            }
        }

        private class _DailyMomentumComparer : IComparer<_TrackItem>
        {
            public int Compare(_TrackItem x, _TrackItem y)
            {
                return default;

            }
        }

        private class _LeastSignificantTrendComparer : IComparer<_TrackItem>
        {
            public int Compare(_TrackItem x, _TrackItem y)
            {
                return default;

            }
        }

        private class _MostSignificantTrendComparer : IComparer<_TrackItem>
        {
            public int Compare(_TrackItem x, _TrackItem y)
            {
                return default;

            }
        }

        private class _GainComparer : IComparer<_TrackItem>
        {
            public int Compare(_TrackItem x, _TrackItem y)
            {
                return default;

            }
        }
        #endregion

        #region Internal Data


        private Dictionary<string, _TrackItem> m_TrackItems = new Dictionary<string, _TrackItem>();

        private ListViewItem[] m_DisplayItems;

        private TradingSystem m_TradingSystem;

        private MarketCalendar m_Calendar;

        private delegate void _updateChartInvoker(string symbol, QuoteSeries Quotes);
        private delegate void _updateQuotesInvoker(Blash.TickQuotes tq);
        private delegate void _setInitListDataInvoker(Hashtable ht);
        private Blash.StreamerQuotesHandler m_UpdateQuotesHandler;

        public FMarketTracker()
        {
            InitializeComponent();
        }

        #endregion

        #region Control Setup

        private void _setupSortings()
        {
            cboSortings.Items.Clear();
            MTools.AddListItem(cboSortings, "No Sorting", 0);
            MTools.AddListItem(cboSortings, "Momentum+Trend", 1);
            cboSortings.SelectedIndex = 1;
        }

        private void _setupListTypes()
        {
            cboList.Items.Clear();
            MTools.AddListItem(cboList, "QT Track", MBlash.ACT_QTCURRENT);
        }

        private void _setupDailyMomentum()
        {
            cboMomentumDaily.Items.Clear();
            for (int i = 1; i <= 8; i++)
                MTools.AddListItem(cboMomentumDaily, $"{i}", i);
            cboMomentumDaily.SelectedIndex = 4;
        }

        private void _setupIntraMomentum()
        {
            cboMomentumIntra.Items.Clear();
            for (int i = 1; i <= 8; i++)
                MTools.AddListItem(cboMomentumIntra, $"{i}", i);
            cboMomentumIntra.SelectedIndex = 2;
        }

        #endregion

        #region Internal Properties

        private int _getMomentumIntraDays()
        {
            return MTools.GetItemData(cboMomentumIntra, cboMomentumIntra.SelectedIndex);
        }

        private int _getMomentumDays()
        {
            return MTools.GetItemData(cboMomentumDaily, cboMomentumDaily.SelectedIndex);
        }

        private object _Initialized
        {
            get
            {
                return !cmdInit.Enabled;
            }
        } 
         
        #endregion

        #region Chart Management

        private void _deleteChartsInTab(ChartTabControl tab)
        {
            if (tab.TabPages.Count <= 0)
            {
                return;
            }
            for (int i = 0, loopTo = tab.TabPages.Count - 1; i <= loopTo; i++)
                _deleteChart(tab, tab.TabPages[i].Text);
        }

        private TabPage _findPage(string symbol)
        {

            if (tabRefTopCharts.TabPages.ContainsKey(symbol))
            {
                return tabRefTopCharts.TabPages[symbol];
            }

            if (tabRefBotCharts.TabPages.ContainsKey(symbol))
            {
                return tabRefBotCharts.TabPages[symbol];
            }

            if (tabTrackTopCharts.TabPages.ContainsKey(symbol))
            {
                return tabTrackTopCharts.TabPages[symbol];
            }

            if (tabTrackBotCharts.TabPages.ContainsKey(symbol))
            {
                return tabTrackBotCharts.TabPages[symbol];
            }

            return null;
        }

        private Stock.ChartControl _findChart(string symbol)
        {
            var tp = _findPage(symbol);
            if (tp is null)
            {
                return default;
            }
            foreach (Control ctrl in tp.Controls)
            {
                if (ctrl is Stock.ChartControl cc)
                {
                    return cc;
                }
            }
            return default;
        }

        private void _openChartsInTab(ChartTabControl tab, string[] symbols)
        {
            if (symbols is null) return;
            foreach (var symbol in symbols)
            {
                var s = symbol.Trim().ToUpper();
                if (!string.IsNullOrEmpty(s))
                    _createChartInTab(tab, s);
            }
        }

        private void _addCharts(ChartTabControl tab, List<Stock.ChartControl> col)
        {
            foreach (TabPage tp in tab.TabPages)
                foreach (Control ctl in tp.Controls)
                    if (ctl is Stock.ChartControl chart)
                        col.Add(chart);
        }

        private void _updateChart(string symbol, QuoteSeries Quotes)
        {
            Stock.ChartControl chart = _findChart(symbol);
            chart.SetQuotes(Quotes);
            var sl = PriceLevels.GetChartList(MBlash.GetStockPriceLevels(symbol));
            if (sl.Count > 0)
            {
                chart.PriceLabeling = LevelLabel.PriceLevels;
            }
            else
            {
                chart.PriceLabeling = LevelLabel.Bands;
            }
            chart.SetPriceLevels(sl, true);
        }

        private void _closeChart(object sender, ChartClosingEventArgs e)
        {
            _deleteChart((TabControl)sender, e.Symbol);
        }

        private void _createChartInTab(ChartTabControl tab, string symbol)
        {
            const int numDays = 3;

            ChartControl chart = new ChartControl();
            chart.Backfill += _setCallbackQuotes;
            chart.HitPriceLevel += _onHitPriceLevel;
            chart.Dock = DockStyle.Fill;
            chart.Tag = symbol;
            chart.ChartMode = TimeMode.Intraday;
            chart.ChartUnit = TimeFrame.Min5;
            chart.SetWindowSize(100, false);
            chart.EnableQuoteTip = true;
            chart.ShowCallbackMenuItems = true;
            chart.BackfillDuration = numDays;
            chart.Security = SecurityCache.Security(symbol).GetSecurityInfo();

            chart.SetQuoteStyle(QuoteStyle.Bar);

            tab.AddChart(symbol, chart);

            _backfillChart(symbol, numDays, chart);

            MBlash.ActiveStreamer().Subscribe(symbol);

            tab.ContextMenuStrip = MBlash.g_BlashWin.msContextPopup;

        }

        private void _backfillChart(string symbol, int NumDays, Stock.ChartControl chart)
        {
            var EndDate = m_Calendar.MaxHistoryDate();
            var BegDate = m_Calendar.NumToDate(m_Calendar.GetDateNum(EndDate) - NumDays);
            QuoteSeries Quotes;
            bool LiveMode = m_Calendar.IsRegularTradingHour;
            if (MBlash.g_ClientSession.Active)
            {
                var resultHandler = new Blash.ProcessResult(this._processRemoteQuotes);
                MBlash.g_ClientSession.GetRemoteQuotes(resultHandler, symbol, chart.ChartUnit, BegDate, EndDate, LiveMode, false);
            }
            else
            {
                Quotes = DataSites.LoadQuotes(symbol, chart.ChartUnit, BegDate, EndDate, LiveMode, false);
                _updateChart(symbol, Quotes);
            }

        }

        private List<Stock.ChartControl> _getCharts()
        {
            var col = new List<Stock.ChartControl>();
            _addCharts(tabRefTopCharts, col);
            _addCharts(tabRefBotCharts, col);
            _addCharts(tabTrackTopCharts, col);
            _addCharts(tabTrackBotCharts, col);
            return col;
        }

        private ChartTabControl _getTabControl(Stock.ChartControl chart)
        {
            return (ChartTabControl)chart.Parent.Parent;
        }

        private void _createChart(string symbol)
        {
            Stock.ChartControl chart;
            chart = _findChart(symbol);
            if (chart is null)
            {
                if (tabTrackTopCharts.TabPages.Count <= tabTrackBotCharts.TabPages.Count)
                {
                    _createChartInTab(tabTrackTopCharts, symbol);
                }
                else
                {
                    _createChartInTab(tabTrackBotCharts, symbol);
                }
            }
        }

        private void _deleteChart(TabControl tab, string symbol)
        {

            TabPage tp;
            if (tab.TabPages.ContainsKey(symbol))
            {
                tp = tab.TabPages[symbol];
                foreach (ListViewItem item in lvxTrackerList.Items)
                {
                    if ((item.Text ?? "") == (symbol ?? ""))
                    {
                        item.Checked = false;
                    }
                }
                tab.TabPages.RemoveByKey(symbol);
                MBlash.ActiveStreamer().Unsubscribe(symbol);
            }

        }

        private void _deleteCharts(string symbol)
        {
            _deleteChart(tabTrackTopCharts, symbol);
            _deleteChart(tabTrackBotCharts, symbol);
        }

        private void _setupCharts(string symbol = "")
        {
            if (string.IsNullOrEmpty(symbol))
            {
                foreach (ListViewItem item in lvxTrackerList.Items)
                {
                    if (item.Checked)
                    {
                        _createChart(symbol);
                    }
                }
            }
            else
            {
                _createChart(symbol);
            }
        }

        #endregion

        #region Quotes Management

        private void _doUpdateQuotes(Blash.TickQuotes tq)
        {
            foreach (Stock.ChartControl chart in _getCharts())
            {
                string symbol = chart.Tag.ToString();
                SingleQuote quote = tq.Quote(symbol);
                if (quote is not null)
                {
                    if (quote.T.TimeOfDay < m_Calendar.AfterMarketClose)
                    {
                        chart.AddTick(quote);
                    }
                }
            }
            if ((bool)_Initialized)
            {
                _updateTrackList(tq);
            }
        }

        private void _updateQuotes(Blash.TickQuotes tq)
        {
            if (InvokeRequired)
            {
                Invoke(new _updateQuotesInvoker(_doUpdateQuotes), new object[] { tq });
            }
            else
            {
                _doUpdateQuotes(tq);
            }
        }

        private void _processRemoteQuotes(Blash.SessionRequest request)
        {
            var result = (Dictionary<string, object>)request.Result;
            string symbol = (string)result["Name"];
            QuoteSeries quotes = (QuoteSeries)result["Quotes"];
            if (InvokeRequired)
                Invoke(new _updateChartInvoker(_updateChart), new object[] { symbol, quotes });
            else
                _updateChart(symbol, quotes);
        }

        //BackfillEventHandler(object sender, TimeMode ChartMode, TimeFrame ChartUnit, int Duration, QuoteSeries Quotes);
        private void _setCallbackQuotes(object sender, TimeMode ChartScale, TimeFrameValue ChartUnit, int Duration, QuoteSeries Quotes)
        {
            Stock.ChartControl chart = (Stock.ChartControl)sender;
            string symbol = chart.Tag.ToString();
            _backfillChart(symbol, Duration, chart);
        }

        #endregion

        #region Control Event Handlers


        private void cmdInit_Click(object sender, EventArgs e)
        {

            if (!MBlash.g_ClientSession.Active)
            {
                return;
            }

            string symbollist = string.Join(",", m_TrackItems.Keys);

            if (string.IsNullOrEmpty(symbollist))
            {
                MessageBox.Show("No symbol in the list");
                return;
            }

            cmdInit.Enabled = false;

            var request = new Blash.SessionRequest(new Blash.ProcessResult(this._setInitListData));
            // begdate, freq, numquotes, list
            var begTime = m_Calendar.MaxHistoryDate();
            // If begTime.Date = Now.Date Then
            // 3 days may not be very enough for 2 days after a short trading day such as thanksgiving 
            begTime = m_Calendar.GetMaxDayBefore(begTime.Date, 2U);
            // End If
            begTime = begTime.Date + m_Calendar.MarketOpen;
            var packet = new PacketData();
            packet.Command = Blash.SessionCommand.GetMultiQuotes;
            // packet.AddData(begTime, _getFreq(), 5, symbollist)
            packet.AddData(begTime, TimeFrame.Min5, 300, symbollist);
            MBlash.g_ClientSession.Execute(packet, request);

        }

        private void cboList_SelectedIndexChanged(object sender, EventArgs e)
        {
            int Index = cboList.SelectedIndex;
            int trackType = MTools.GetItemData(cboList, Index);
            cmdInit.Enabled = true;

            if (trackType == MBlash.ACT_WATCHPAD)
            {
                _setupTrackList();
            }
            else if (trackType == MBlash.ACT_QTCURRENT)
            {
                _setupQTList();
            }
        }

        private void cboFreq_SelectedIndexChanged(object sender, EventArgs e)
        {
            _updateItems(true);
        }

        private void cboRules_SelectedIndexChanged(object sender, EventArgs e)
        {
            m_CurrentRule = m_Rules[cboRules.Text];
            _updateItems(true);
        }

        private void cboMomentumIntra_SelectedIndexChanged(object sender, EventArgs e)
        {
            _updateItems(true);
        }

        private void cboSortings_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cboSortings.SelectedIndex == 0)
            {
                lvxTrackerList.ListViewItemSorter = null;
            }
        }

        private void cmdCloseTracks_Click(object sender, EventArgs e)
        {
            _deleteChartsInTab(tabTrackTopCharts);
            _deleteChartsInTab(tabTrackBotCharts);
        }

        private void cmdOpenRefs_Click(object sender, EventArgs e)
        {
            string[] symbols;
            string symbollist;
            symbollist = MBlash.g_Config.GetString("Data", "RefCharts1");
            symbols = symbollist.Split(',');
            _openChartsInTab(tabRefTopCharts, symbols);

            symbollist = MBlash.g_Config.GetString("Data", "RefCharts2");
            symbols = symbollist.Split(',');
            _openChartsInTab(tabRefBotCharts, symbols);

        }

        private void cmdClose_Click(object sender, EventArgs e)
        {
            Close();
        }


        private void FMarketTracker_FormClosing(object sender, FormClosingEventArgs e)
        {
            // ActiveStreamer.UnSubscribe()
            MBlash.ActiveStreamer().Detach(m_UpdateQuotesHandler);
        }

        private void FMarketTracker_Load(object sender, EventArgs e)
        {

            m_TradingSystem = new TradingSystem();
            m_TradingSystem.SampleSize = 100;

            m_Calendar = Markets.GetCalendar("USA");

            tabRefTopCharts.ChartClosing += _closeChart;
            tabRefBotCharts.ChartClosing += _closeChart;
            tabTrackTopCharts.ChartClosing += _closeChart;
            tabTrackBotCharts.ChartClosing += _closeChart;

            m_UpdateQuotesHandler = new Blash.StreamerQuotesHandler(this._updateQuotes);
            MBlash.ActiveStreamer().Attach(m_UpdateQuotesHandler);
            // ActiveStreamer.Subscribe()
            lvxTrackerList.ContextMenuStrip = MBlash.g_BlashWin.msContextPopup;

            _setupSortings();
            _setupListTypes();
            _setupDailyMomentum();
            _setupIntraMomentum();
            _setupRules();

        }

        private void lvxTrackerList_ItemChecked(object sender, ItemCheckedEventArgs e)
        {
            if (e.Item.Checked)
            {
                _createChart(e.Item.Text);
            }
            else
            {
                _deleteCharts(e.Item.Text);
            }
        }

        private void lvxTrackerList_ItemRightClick(ListViewItem Item, Point PointObj)
        {
            Form argWinObj = this;
            MBlash.ShowPopupMenu(argWinObj, Item.Text);
        }

        #endregion

        #region Signal Mangement

        private void _onHitPriceLevel(object sender, HitLevelEventArgs e)
        {
            var ta = new TechAnalyzer();
            ta.SetQuotes(e.Quotes);
            ta.MAMethod = MovingAverage.NaturalVolume;
            float avgPrice = ta.MA(3, e.Quotes.Count - 1);
            float level = (float)e.PriceLevel.GetKey(e.Index);

            Stock.ChartControl chart = (Stock.ChartControl)sender;

            var tab = _getTabControl(chart);

            if (avgPrice < level)
            {
                // up trend
                tab.Flash(chart.Security.Symbol, Color.YellowGreen);
            }
            else
            {
                // down trend
                tab.Flash(chart.Security.Symbol, Color.Crimson);
            }

        }

        #endregion

        #region List Management

        private _TrackItem _createItem(DataRow dr)
        {
            var TrackItem = new _TrackItem();
            string Symbol = dr.GetString("stock");

            TrackItem.Last = dr.Value<float>("close", 0f);
            TrackItem.Trend30m = dr.GetInt("currenttrend30m");
            TrackItem.Trend60m = dr.GetInt("currenttrend60m");
            TrackItem.Trend01d = dr.GetInt("currenttrend01d");
            TrackItem.BarSize01d = dr.Value<float>("barsize01d", 0f);
            TrackItem.BarSize60m = dr.Value<float>("barsize60m", 0f);
            TrackItem.BarSize30m = dr.Value<float>("barsize30m", 0f);
            TrackItem.Levels = PriceLevels.GetSimpleList(MBlash.GetStockPriceLevels(Symbol));
            TrackItem.Change = dr.Value<float>("close", 0f) / dr.Value<float>("last", 1f) - 1f;

            m_TrackItems.Add(Symbol, TrackItem);
            return TrackItem;
        }

        private void _setupQTList()
        {

            /* TODO ERROR: Skipped IfDirectiveTrivia
            #If False Then
            *//* TODO ERROR: Skipped DisabledTextTrivia
                    m_TrackItems.Clear()

                    lvxTrackerList.Items.Clear()

                    Dim Names() As String
                    Dim I As Short

                    Names = g_QuoteTracker.GetPortStocks()

                    If Names Is Nothing OrElse Names.Length = 0 Then
                        Exit Sub
                    End If

                    If Names.Length = lvxTrackerList.Items.Count Then
                        Exit Sub
                    End If

                    Dim dr As DataRow

                    Me.Cursor = Cursors.WaitCursor

                    Me.Text = "Loading...."

                    For I = 0 To Names.Length - 1
                        dr = MasterDB.GetSecurityProps(Names(I))
                        If dr Is Nothing Then
                            MsgBox("Can't find " & Names(I))
                        Else
                            _createItem(dr)
                        End If
                    Next I

                    _showItems()

                    Me.Cursor = Cursors.Default

                    If MsgBox("Want to get quotes?", MsgBoxStyle.YesNo) = MsgBoxResult.Yes Then
                        cmdInit_Click(Nothing, Nothing)
                    End If
            *//* TODO ERROR: Skipped EndIfDirectiveTrivia
            #End If
            */
        }

        private void _setupTrackList()
        {

            m_TrackItems.Clear();

            lvxTrackerList.Items.Clear();

            DbCommand cmd;
            DataTable dt;

            cmd = MasterDB.CreateCmd("SELECT * FROM qyStocks WHERE trackdate>? ORDER BY stock;");
            cmd.Parameters.Add(new OleDbParameter("@0", m_Calendar.GetMaxDayBefore(DateTime.Now.Date, 6U)));

            dt = MasterDB.GetDataTable(cmd);

            foreach (DataRow dr in dt.Rows)
                _createItem(dr);

            _showItems();

        }

        private void _setInitListData(Blash.SessionRequest request)
        {
            Hashtable ht = (Hashtable)request.Result;
            if (InvokeRequired)
            {
                Invoke(new _setInitListDataInvoker(_doSetInitListData), new object[] { ht });
            }
            else
            {
                _doSetInitListData(ht);
            }
        }

        private void _doSetInitListData(Hashtable ht)
        {

            _TrackItem TrackItem;

            foreach (string symbol in ht.Keys)
            {
                if (m_TrackItems.ContainsKey(symbol))
                {
                    TrackItem = m_TrackItems[symbol];
                    TrackItem.Quotes = (QuoteSeries)ht[symbol];
                    m_TrackItems[symbol] = TrackItem;
                }
            }

            _updateItems(true);

            MessageBox.Show("Initial data has been set");
        }

        private void _updateTrackList(Blash.TickQuotes tq)
        {

            _TrackItem TrackItem;
            SingleQuote quote;
            var eom = m_Calendar.AfterMarketClose;
            int IntraMomentLength = _getMomentumIntraDays();
            int DailyMomentLength = _getMomentumDays();

            var NewItems = new Dictionary<string, _TrackItem>();

            Cursor = Cursors.WaitCursor;

            foreach (string symbol in m_TrackItems.Keys)
            {
                TrackItem = m_TrackItems[symbol];
                quote = tq.Quote(symbol);
                if (quote is not null)
                {
                    if (TrackItem.Quotes is not null)
                    {
                        if (quote.T.TimeOfDay < eom)
                        {
                            try
                            {
                                TrackItem.Quotes.AddTick(quote, TimeFrame.Min5);
                                TrackItem.Update(m_TradingSystem, DailyMomentLength, IntraMomentLength);
                            }
                            // m_TrackItems(symbol) = TrackItem
                            catch (Exception ex)
                            {
                                MessageBox.Show($"{symbol} encountered some problems - {ex.Message}");
                            }
                        }
                    }
                }
                NewItems.Add(symbol, TrackItem);
            }

            m_TrackItems = NewItems;

            _showItems();

            Cursor = Cursors.Default;

        }

        private void _showItems()
        {
            if (m_TrackItems.Count == 0)
            {
                return;
            }

            _TrackItem item;
            ListViewItem ListItem;

            int AddCount = 0;
            foreach (string symbol in m_TrackItems.Keys)
            {
                item = m_TrackItems[symbol];
                if (m_CurrentRule.Acceptable(item))
                {
                    if (lvxTrackerList.Items.ContainsKey(symbol))
                    {
                        ListItem = lvxTrackerList.Items[symbol];
                    }
                    else
                    {
                        ListItem = lvxTrackerList.Items.Add(symbol, symbol, "");
                    }
                    item.UpdateView(ref ListItem);
                    Text = string.Format("Loading item {0}", lvxTrackerList.Items.Count);
                }
                else if (lvxTrackerList.Items.ContainsKey(symbol))
                {
                    lvxTrackerList.Items.RemoveByKey(symbol);
                }
            }

            if (cboSortings.SelectedIndex > 0)
            {
                lvxTrackerList.ListViewItemSorter = new _TrendComparer(m_TrackItems);
                lvxTrackerList.Sort();
            }

            Text = string.Format("Tracking {0} Items", lvxTrackerList.Items.Count);
        }

        private void _updateItems(bool Refresh)
        {
            if (m_TrackItems is null | m_TrackItems.Count == 0)
            {
                return;
            }

            Cursor = Cursors.WaitCursor;

            int IntraMomentLength = _getMomentumIntraDays();
            int DailyMomentLength = _getMomentumDays();
            _TrackItem TrackItem;
            var NewItems = new Dictionary<string, _TrackItem>();
            foreach (string symbol in m_TrackItems.Keys)
            {
                // m_TrackItems(symbol).Update(m_TradingSystem, DailyMomentLength, IntraMomentLength)
                TrackItem = m_TrackItems[symbol];
                try
                {
                    TrackItem.Update(m_TradingSystem, DailyMomentLength, IntraMomentLength);
                }
                catch (Exception ex)
                {
                    if (MessageBox.Show($"{symbol} encountered some problems - {ex.Message}, want to abort?", "", MessageBoxButtons.YesNo) == DialogResult.Yes)
                        break;
                }
                // m_TrackItems.Item(symbol) = TrackItem
                NewItems.Add(symbol, TrackItem);
            }

            m_TrackItems = NewItems;

            if (Refresh)
            {
                _showItems();
            }

            Cursor = Cursors.Default;
        }

        #endregion

        #region Filter Management

        private Dictionary<string, Filter> m_FilterCollection;
        private Dictionary<string, Rule> m_Rules;
        private Rule m_CurrentRule = null;

        private class Filter
        {
            public virtual bool Passed(_TrackItem Item)
            {
                return true;
            }
        }

        private class MomentumFilter : Filter
        {
            public override bool Passed(_TrackItem Item)
            {
                // intraday momentum
                if (Item.MomentumIntra > 0 || Item.MomentumDaily > 0)
                {
                    return true;
                }
                return false;
            }
        }

        private class IntraTrendFilter : Filter
        {

            public override bool Passed(_TrackItem Item)
            {
                if (Item.Trend05m > 0 && Item.Trend10m > 0 && Item.Trend30m > 0)
                {
                    return true;
                }
                if (Item.Trend10m > 0 && Item.Trend30m > 0 && Item.Trend60m > 0)
                {
                    return true;
                }
                return false;
            }
        }

        private class DailyTrendFilter : Filter
        {
            public override bool Passed(_TrackItem Item)
            {
                if (Item.Trend01d < 0)
                {
                    return false;
                }
                int positiveBars = 0;
                if (Item.Trend05m > 0)
                {
                    positiveBars += 1;
                }
                if (Item.Trend10m > 0)
                {
                    positiveBars += 1;
                }
                if (Item.Trend30m > 0)
                {
                    positiveBars += 1;
                }
                if (Item.Trend60m > 0)
                {
                    positiveBars += 1;
                }
                return positiveBars > 1;
            }
        }

        private class GainFilter : Filter
        {

            public override bool Passed(_TrackItem Item)
            {
                // intraday momentum
                if (Item.MomentumDaily > 0 || Item.MomentumIntra > 0)
                {
                    return true;
                }

                // intraday trending
                if (Item.Trend05m > 0 && Item.Trend30m > 0)
                {
                    return true;
                }
                if (Item.Trend10m > 0 && Item.Trend60m > 0)
                {
                    return true;
                }

                // daily trending
                if (Item.Trend01d > 0)
                {
                    return true;
                }

                return false;
            }

        }

        private class MomentumTrendFilter : Filter
        {
            public override bool Passed(_TrackItem Item)
            {
                if (Item.MomentumDaily > 0 && (Item.Trend05m > 0 || Item.Trend10m > 0 || Item.Trend30m > 0 || Item.Trend60m > 0))
                {
                    return true;
                }
                if (Item.MomentumIntra == 1 && Item.Trend05m > 0)
                {
                    return true;
                }
                else if (Item.MomentumIntra == 2 && (Item.Trend05m > 0 || Item.Trend10m > 0))
                {
                    return true;
                }
                else
                {
                    return false;
                }
            }
        }

        private class Rule
        {
            // array of filters = parrallel filters
            // list of filters = serial filters
            private object[] m_Filters;

            public void SetFilters(object[] Filters)
            {
                m_Filters = Filters;
            }

            public bool Acceptable(_TrackItem Item)
            {
                return _canAccept(m_Filters, Item);
            }

            public void LoadRule(System.Xml.XmlNodeList nodes)
            {

            }

            private bool _canAccept(object[] Filters, _TrackItem Item)
            {
                Filter serialFilter, parrallelFilter;
                List<Filter> filterList;
                // Dim retVal As Boolean
                for (int i = 0, loopTo = Filters.Length - 1; i <= loopTo; i++)
                {
                    parrallelFilter = (Filter)Filters[i];
                    if (parrallelFilter is null)
                    {
                        // objFilter must be a list
                        filterList = (List<Filter>)Filters[i];
                        foreach (object obj in filterList)
                        {
                            serialFilter = (Filter)obj;
                            if (serialFilter is null)
                            {
                                // should be an array of filter object
                                return _canAccept((object[])obj, Item);
                            }
                            else if (!serialFilter.Passed(Item))
                            {
                                return false;
                            }
                        }
                        return true;
                    }
                    else if (parrallelFilter.Passed(Item))
                    {
                        return true;
                    }
                }
                return false;
            }
        }

        private void _setupFilters()
        {
            m_FilterCollection = new Dictionary<string, Filter>();
            m_FilterCollection.Add("Null", new Filter());
            m_FilterCollection.Add("Gain", new GainFilter());
            m_FilterCollection.Add("MomentumTrend", new MomentumTrendFilter());
            m_FilterCollection.Add("Momentum", new MomentumFilter());
            m_FilterCollection.Add("IntraTrend", new IntraTrendFilter());
            m_FilterCollection.Add("DailyTrend", new DailyTrendFilter());
        }

        private void _setupRules()
        {

            _setupFilters();

            MTools.SetComboBox(cboRules);

            cboRules.Items.Clear();

            m_Rules = new Dictionary<string, Rule>();

            Rule ruleObj;

            ruleObj = new Rule();
            ruleObj.SetFilters(new object[] { m_FilterCollection["Null"] });
            m_Rules.Add("All", ruleObj);

            ruleObj = new Rule();
            ruleObj.SetFilters(new object[] { m_FilterCollection["Gain"] });
            m_Rules.Add("Gain", ruleObj);

            ruleObj = new Rule();
            ruleObj.SetFilters(new object[] { m_FilterCollection["MomentumTrend"] });
            m_Rules.Add("Moment+Trend", ruleObj);

            ruleObj = new Rule();
            ruleObj.SetFilters(new object[] { m_FilterCollection["Momentum"] });
            m_Rules.Add("Momentum", ruleObj);

            ruleObj = new Rule();
            ruleObj.SetFilters(new object[] { m_FilterCollection["IntraTrend"] });
            m_Rules.Add("Intra Trend", ruleObj);

            ruleObj = new Rule();
            ruleObj.SetFilters(new object[] { m_FilterCollection["DailyTrend"] });
            m_Rules.Add("Daily Trend", ruleObj);

            int id = 0;
            foreach (string ruleName in m_Rules.Keys)
            {
                MTools.AddListItem(cboRules, ruleName, id);
                id += 1;
            }

            cboRules.SelectedIndex = MTools.FindListIndex(cboRules, "Moment+Trend");

        }

        #endregion

        #region Obsolete


        /* TODO ERROR: Skipped IfDirectiveTrivia
        #If 0 Then
        *//* TODO ERROR: Skipped DisabledTextTrivia
            Private Sub _addItem(ByVal dr As DataRow)
                Dim ItemEx As _TrackItem
                Dim Item As ListViewItem

                Dim sl As SortedList

                ItemEx = New _TrackItem
                ItemEx.Last = dr("close")

                ItemEx.Trend30m = dr("currenttrend30m")
                ItemEx.Trend60m = dr("currenttrend60m")
                ItemEx.Trend01d = dr("currenttrend01d")
                ItemEx.BarSize01d = dr("barsize01d")

                sl = GetStockPriceLevels(dr("stock"))
                sl = PriceLevels.GetSimpleList(sl)
                ItemEx.Levels = sl

                Item = New ListViewItem(CStr(dr("stock")))
                Item.UseItemStyleForSubItems = False
                AddSubItem(Item, TRACK_01D, dr("currenttrend01d"))
                AddSubItem(Item, TRACK_LAST, FmtQuote(dr("close")))
                AddSubItem(Item, TRACK_CHANGE, FmtSignedNum(dr("close") / dr("last") - 1, "0.0%"))
                Item.Tag = ItemEx
                lvxTrackerList.Items.Add(Item)
            End Sub
        *//* TODO ERROR: Skipped EndIfDirectiveTrivia
        #End If
        */
        /* TODO ERROR: Skipped IfDirectiveTrivia
        #If 0 Then
        *//* TODO ERROR: Skipped DisabledTextTrivia
            Private Sub _updateItem(ByVal Item As ListViewItem)

                Dim ItemEx As _TrackItem = Item.Tag
                Dim Quote As SingleQuote = ItemEx.Quotes.GetLastQuote

                Dim index As Integer
                Dim status As Integer
                Dim lolevel, hilevel As Single
                Dim key As Single
                Dim sign As TrendSign

                Dim quotes As QuoteSeries

                m_TradingSystem.SetQuotes(ItemEx.Quotes)
                AddSubItem(Item, TRACK_05M, m_TradingSystem.GetTrendLength(sign))

                quotes = ItemEx.Quotes.Transform(TimeFrame.Min10)
                m_TradingSystem.SetQuotes(quotes)
                AddSubItem(Item, TRACK_10M, m_TradingSystem.GetTrendLength(sign))

                m_TradingSystem.SetQuotes(ItemEx.Quotes.Transform(TimeFrame.Min15))
                AddSubItem(Item, TRACK_15M, m_TradingSystem.GetTrendLength(sign))

                quotes = ItemEx.Quotes.Transform(TimeFrame.Min30)
                m_TradingSystem.SetQuotes(quotes)
                AddSubItem(Item, TRACK_30M, m_TradingSystem.GetTrendLength(sign))

                quotes = ItemEx.Quotes.Transform(TimeFrame.Hour)
                m_TradingSystem.SetQuotes(quotes)
                AddSubItem(Item, TRACK_60M, m_TradingSystem.GetTrendLength(sign))

                AddSubItem(Item, TRACK_MOMENTDAILY, m_TradingSystem.FindMomentum(ItemEx.BarSize01d, _getMomentumDays()))

                status = PriceLevels.GetBoundLevels(ItemEx.Levels, Quote, index, lolevel, hilevel)
                If status = 0 Then
                    key = ItemEx.Levels.GetKey(index)
                    AddSubItem(Item, TRACK_HIT, ItemEx.Levels.Item(key))
                Else
                    AddSubItem(Item, TRACK_HIT, "")
                End If
                AddSubItem(Item, TRACK_GAIN, String.Format("+{0:0.0%}", hilevel / Quote.C - 1))

                AddSubItem(Item, TRACK_LAST, FmtQuote(Quote.C))
                AddSubItem(Item, TRACK_CHANGE, FmtSignedNum((Quote.C - ItemEx.Last) * 100 / ItemEx.Last, "0.0"))
            End Sub
        *//* TODO ERROR: Skipped EndIfDirectiveTrivia
        #End If
        */
        #endregion


    }
}

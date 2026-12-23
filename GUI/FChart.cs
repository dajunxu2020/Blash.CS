using Stock;
using WPSNET.Common;

namespace Blash
{

    internal partial class FChart : Form, IStockWin
    {

        private bool m_Init;
        private Blash.Security m_Security;
        private MarketCalendar m_Calendar;
        // Private m_DateCount As Integer
        private DateTime[] m_Dates;
        private bool m_DatesLoaded;
        private const int Max_Selections = 6;

        private Control[] optDays = new Control[7];
        private Control[] optIntra = new Control[7];

        private DateTime m_BegDate = default;


        private int m_DateIndex;

        private Size m_CompactSize;
        private Size m_NormalSize;

        private bool _initialized = false;

        private float m_Percent = 0.005f;
        private SortedList<float, PriceLevel> m_PriceLevels = null;
        private float m_VWap = 0f;

        private delegate void _SnapshotInvoker(QuoteSeries Quotes);
        private delegate void _TickInvoker(Blash.TickQuotes tq);
        private delegate void _DrawChartInvoker();

        private Blash.StreamerQuotesHandler m_StreamerHandler;

        protected override void WndProc(ref Message m)
        {
            const int WM_NCLBUTTONDBLCLK = 0xA3;
            if (m.Msg == WM_NCLBUTTONDBLCLK)
            {
                if (MdiParent is null)
                {
                    ShowInTaskbar = false;
                    MdiParent = MBlash.g_BlashWin;
                }
                else
                {
                    ShowInTaskbar = true;
                    MdiParent = null;
                }
            }
            else
            {
                base.WndProc(ref m);
            }
        }

        public void SetPriceLevels(SortedList<float, PriceLevel> sl)
        {
            m_PriceLevels = sl;
            if (xscStock is null)
            {
                return;
            }
            xscStock.SetPriceLevels(PriceLevels.GetChartList(sl), false);
            if (xscStock.PriceLabeling > 0)
                xscStock.Refresh();
        }

        [System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)]
        public string Stock
        {
            get
            {
                return m_Security.Symbol;
            }
            set
            {
                _initSecurityInfo(value);
                MBlash.ActiveStreamer().Subscribe(value);
                OpenChart(value, TimeFrame.Day);
            }
        }

        private QuoteStyle _QuoteStyle
        {
            get
            {
                return (QuoteStyle)MTools.GetItemData(cboChartStyles, cboChartStyles.SelectedIndex);
            }
        }

        private TimeFrameValue _ChartUnit
        {
            get
            {
                return MTools.GetItemData(cboPeriods, cboPeriods.SelectedIndex);
            }
        }

        private int _QuoteLimit
        {
            get
            {
                return MTools.GetItemData(cboLimit, cboLimit.SelectedIndex);
            }
        }

        private void _setupDateArray()
        {

            if (m_Security is null)
            {
                return;
            }

            m_DatesLoaded = false;

            DateTime EndDate, BegDate;
            DateTime DefDate, MaxDate;

            if (_IntradayMode())
            {
                BegDate = m_Security.IntraBeg;
                EndDate = m_Security.IntraEnd;
                hscDate.SmallChange = 1;
                hscDate.LargeChange = 5;
            }
            else
            {
                BegDate = m_Security.DailyBeg;
                EndDate = m_Security.DailyEnd;
                hscDate.SmallChange = 1;
                hscDate.LargeChange = 10;
            }

            MaxDate = m_Calendar.GetMaxDayBefore(DateTime.Now.Date);
            if (MaxDate < EndDate)
            {
                MaxDate = EndDate;
            }

            DefDate = m_Calendar.MaxHistoryDate();
            if (DefDate < EndDate)
            {
                DefDate = EndDate;
            }

            m_Dates = m_Calendar.GetDateArray(BegDate, MaxDate);

            if (m_Dates is not null && m_Dates.Length > 0)
            {
                dsDate.SetActiveDates(m_Dates, hscDate, 2);
                dsDate.Value = m_Dates[m_Dates.Length - 1];
            }

            m_DatesLoaded = true;
        }

        private void _initSecurityInfo(string NewVal)
        {
            string InfoText, Title;

            Title = "";
            InfoText = MBlash.GetSecurityInfoText(NewVal, out Title);

            m_InfoTip.ToolTipTitle = Title;
            m_InfoTip.SetToolTip(cmdInfo, InfoText);

            m_Security = SecurityCache.Security(NewVal);
            _optDayOpt_1.Enabled = m_Security.HasIntraday;

            m_Calendar = m_Security.Market.Calendar;

            xscStock.Security = m_Security.GetSecurityInfo();
            xscStock.SimpleMode = m_Security.EvenVolume;

            var dr = MasterDB.GetSecurityProps(m_Security.Symbol);
            int avgvol = dr.GetInt("volavg");
            m_VWap = dr.GetFloat("wap");
            xscStock.SetVWap(m_VWap, avgvol, false);

        }

        private void _drawChart()
        {

            if (m_Init)
            {
                return;
            }

            if (cboPeriods.SelectedIndex < 0 | cboChartStyles.SelectedIndex < 0)
            {
                return;
            }

            if (m_Dates is null || m_Dates.Length <= 0)
            {
                return;
            }

            int NumDays;
            DateTime BegDate;
            DateTime EndDate;
            NumDays = _NumDays();
            if (NumDays < 0)
            {
                NumDays = -NumDays;
            }

            if (NumDays > m_Dates.Length)
            {
                NumDays = m_Dates.Length;
            }
            if (NumDays == 0)
            {
                BegDate = m_Calendar.GetMinDayAfter(DateTime.Now.Date);
                EndDate = BegDate;
            }
            else
            {
                if (dsDate.Value.Date < m_Dates[NumDays - 1])
                {
                    EndDate = m_Dates[NumDays - 1];
                }
                else
                {
                    EndDate = dsDate.Value.Date;
                }

                if (m_Calendar.IsTradingHour && dsDate.Value.Date >= m_Calendar.MaxHistoryDate())
                {
                    EndDate = m_Calendar.GetMaxDayBefore(DateTime.Now.Date);
                }
                else
                {
                    EndDate = m_Calendar.GetMaxDayBefore(EndDate);
                }
                // BegDate = m_Calendar.NumToDate(m_Calendar.GetDateNum(EndDate) - NumDays)
                BegDate = m_Calendar.GetMaxDayBefore(EndDate, (uint)NumDays);
            }

            TimeFrameValue Freq = _ChartUnit;
            if (Freq > 0)
                Freq = _ChartUnit == 20 ? (TimeFrameValue)21 : _ChartUnit;

            // Dim CacheMode As Cache = IIf(_IntradayMode, Cache.Intraday, Cache.Day)

            if (m_Security.ResetCacheRequired(Freq, BegDate))
            {
                _setCacheQuotes(Freq, BegDate);
                return;
            }

            xscStock.SetWindowSize(_QuoteLimit, false);

            xscStock.SetQuoteStyle(_QuoteStyle);

            xscStock.ChartUnit = Freq;
            if (MBlash.IsIntradayTimeFrame(Freq))
            {
                xscStock.ChartMode = TimeMode.Intraday;
            }
            else
            {
                xscStock.ChartMode = TimeMode.Day;
            }


            _setChartQuotes(Freq, BegDate, EndDate);

        }

        private void _backfillChart(int NumDays)
        {
            var EndDate = m_Calendar.MaxHistoryDate();
            var BegDate = m_Calendar.NumToDate(m_Calendar.GetDateNum(EndDate) - NumDays);
            _setChartQuotes(xscStock.ChartUnit, BegDate, EndDate);
        }

        private void _setChartQuotes(TimeFrameValue freq, DateTime begDate, DateTime endDate)
        {

            m_BegDate = begDate;

            int extraDays = 150;
            if (_IntradayMode())
            {
                switch ((TimeFrame)_ChartUnit)
                {
                    case TimeFrame.Hour4:
                    case TimeFrame.Hour2: extraDays = 20; break;
                    case TimeFrame.Hour: extraDays = 5; break;
                    case TimeFrame.Min30:
                    case TimeFrame.Min20: extraDays = 3; break;
                    case TimeFrame.Min15: extraDays = 2; break;
                    default: extraDays = 1; break;
                }
            }
            begDate = m_Calendar.GetMaxDayBefore(begDate, (uint)extraDays);
            QuoteSeries Quotes;
            bool LiveMode = m_Calendar.IsTradingHour;
            if (MBlash.g_ClientSession.Active)
            {
                var resultHandler = new Blash.ProcessResult(this._processSnapshotQuotes);
                MBlash.g_ClientSession.GetRemoteQuotes(resultHandler, m_Security.Symbol, freq, begDate, endDate, LiveMode, false);
            }
            else
            {
                Quotes = DataSites.LoadQuotes(m_Security.Symbol, freq, begDate, endDate, LiveMode, false);
                _setSnapshotQuotes(Quotes);
            }
        }

        private SortedList<float, PriceLevel> _getDynamicPriceLevels(DateTime d, ref float w)
        {


            try
            {
                SingleQuote quote;
                QuoteSeries quotes;
                quotes = xscStock.GetQuotes();
                quotes = quotes.ExtractQuotes(d, d);
                quote = quotes.SubQuote(0, quotes.Count - 1);
                w = quote.W;
                return MBlash.GetSecurityPriceLevels(m_Security, quote, m_Percent);
            }


            catch (Exception ex)
            {
                return null;

            }
        }

        private void _setVWap(float wap)
        {
            if (chkDVWap.Checked)
            {
                xscStock.SetVWap(wap, 0, false);
            }
            else
            {
                xscStock.SetVWap(m_VWap, 0, false);
            }
        }

        private void _setTickQuotes(Blash.TickQuotes tq)
        {
            var quote = tq.Quote(m_Security.Symbol);
            if (quote is null)
            {
                return;
            }
            if (quote.T.TimeOfDay < m_Calendar.AfterMarketClose)
            {
                xscStock.AddTick(quote);
                Text = $"{m_Security.Symbol}: {((decimal)quote.C).QuoteFormat()} [{quote.T:HH:mm:ss}] {m_Security.Name} ({quote.T.WBMDate()})";

                if (chkDPL.Checked)
                {
                    var wap = default(float);
                    var sl = _getDynamicPriceLevels(quote.T.Date, ref wap);
                    if (sl is null)
                    {
                        return;
                    }
                    _setVWap(wap);
                    xscStock.SetPriceLevels(PriceLevels.GetChartList(sl), true);
                }
            }
        }

        private void _processTickQuotes(Blash.TickQuotes tq)
        {
            if (InvokeRequired)
            {
                Invoke(new _TickInvoker(_setTickQuotes), new object[] { tq });
            }
            else
            {
                _setTickQuotes(tq);
            }
        }

        private void _processSnapshotQuotes(Blash.SessionRequest request)
        {
            var col = (Dictionary<string, object>)request.Result;
            QuoteSeries quotes = col.ContainsKey("Quotes") ? (QuoteSeries)col["Quotes"] : null;
            if (InvokeRequired)
            {
                Invoke(new _SnapshotInvoker(_setSnapshotQuotes), new object[] { quotes });
            }
            else
            {
                _setSnapshotQuotes(quotes);
            }
        }

        private void _processCacheQuotes(string symbol, bool intraday)
        {
            if (InvokeRequired)
            {
                Invoke(new _DrawChartInvoker(_drawChart));
            }
            else
            {
                _drawChart();
            }
        }

        private void _setCacheQuotes(TimeFrameValue Freq, DateTime BegDate)
        {
            if (m_Security is null)
            {
                return;
            }

            var MinDate = m_Security.Market.Calendar.MaxHistoryDate();

            if (MBlash.IsIntradayTimeFrame(Freq))
            {
                if (Freq == TimeFrame.Min5 || Freq == TimeFrame.Min2 || Freq == TimeFrame.Min1)
                {
                }
                else
                {
                    Freq = TimeFrame.Min5;
                }
                MinDate = m_Security.Market.Calendar.GetMaxDayBefore(MinDate, 10U);
            }
            else
            {
                Freq = TimeFrame.Day;
                MinDate = m_Security.Market.Calendar.GetMaxDayBefore(MinDate, 500U);
            }

            if (MinDate < BegDate)
            {
                BegDate = MinDate;
            }

            var cacheQuotesHandler = new Blash.ProcessCacheQuotes(this._processCacheQuotes);
            m_Security.SetCacheQuotes(Freq, BegDate, cacheQuotesHandler);
        }

        private void _setSnapshotQuotes(QuoteSeries Quotes)
        {

            if (Quotes is null)
            {
                return;
            }

            var maxDate = m_Calendar.MaxHistoryDate();
            SortedList<float, PriceLevel> sl = null;
            SingleQuote LastQuote = Quotes.Last;
            DateTime d = LastQuote.T.Date;

            if (_IntradayMode())
            {
                if (!m_Security.HasCacheQuotes(Blash.Cache.Intraday))
                {
                    throw new Exception("Why no intraday cache quotes?");
                }
            }

            xscStock.SetQuotes(Quotes, m_BegDate);
            xscStock.SetIntraData(default);
            xscStock.SetLastPrice(m_Calendar.GetMaxDayBefore(maxDate.Date, 1U), MasterDB.GetLastPrice(m_Security.Symbol));

            if (dsDate.Value < maxDate)
            {
                sl = MBlash.GetSecurityPriceLevels(m_Security, dsDate.Value, m_Percent);
            }
            else
            {
                if (_IntradayMode())
                {
                    var intraQuotes = m_Security.GetCacheQuotes(TimeFrame.Min5, default, DateTime.Now.Date);
                    xscStock.SetIntraData(intraQuotes);
                }
                if (chkDPL.Checked && dsDate.Value > maxDate)
                {
                    var wap = default(float);
                    sl = _getDynamicPriceLevels(d, ref wap);
                    _setVWap(wap);
                }
            }

            xscStock.SetPriceLevels(PriceLevels.GetChartList(sl ?? m_PriceLevels), false);

            xscStock.Refresh();

            Text = $"{m_Security.Symbol}: {((decimal)LastQuote.C).QuoteFormat()} ";

            if (LastQuote.T.Date < m_Calendar.MaxHistoryDate())
            {
                Text += "[Not Updated]";
            }
            else
            {
                string timeLabel = $"[{LastQuote.T:HH:mm:ss}] ";
                if (m_Calendar.IsRegularTradingHour)
                    Text += timeLabel;
                else if (m_Calendar.IsPreMarketTime)
                    Text += $"[{timeLabel}(Pre)]";
                else if (m_Calendar.IsAfterMarketTime)
                    Text += $"[{timeLabel}(Aft)]";
                else if (m_Calendar.IsTradingDay(DateTime.Now.Date))
                    Text += "[Not Live] ";
                else
                    Text += "[History]";
            }
            Text += $" {m_Security.Name} ({Quotes[0].T.WBMDate()}-{LastQuote.T.WBMDate()})";
        }

        private void cboChartStyles_SelectedIndexChanged(object sender, EventArgs e)
        {
            _drawChart();
        }

        private void cboDays_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cboDays.SelectedIndex < 0) return;
            foreach (RadioButton rb in optDays) rb.Checked = false;
            _drawChart();
        }

        private void cboIntra_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cboIntra.SelectedIndex < 0) return;
            foreach (RadioButton rb in optIntra) rb.Checked = false;
            _drawChart();
        }

        private void cboPeriods_SelectedIndexChanged(object sender, EventArgs e)
        {
            int Index = cboPeriods.SelectedIndex;
            if (Index < 0)
            {
                return;
            }
            int prevIndex = -1;
            if (_IntradayMode())
            {
                prevIndex = cboIntra.SelectedIndex;
            }
            else
            {
                prevIndex = cboDays.SelectedIndex;
            }
            switch ((TimeFrame)MTools.GetItemData(cboPeriods, Index))
            {
                case TimeFrame.Week:
                    cboDays.SelectedIndex = MTools.FindListIndex(cboDays, "24 mos");
                    if (prevIndex == cboDays.SelectedIndex) _drawChart();
                    break;
                case (TimeFrame)5:
                    cboDays.SelectedIndex = MTools.FindListIndex(cboDays, "18 mos");
                    if (prevIndex == cboDays.SelectedIndex) _drawChart();
                    break;
                case TimeFrame.Month:
                case TimeFrame.Quarter:
                case (TimeFrame)20:
                case (TimeFrame)21:
                case (TimeFrame)62:
                case (TimeFrame)63:
                    cboDays.SelectedIndex = MTools.FindListIndex(cboDays, "All");
                    if (prevIndex == cboDays.SelectedIndex) _drawChart();
                    break;
                case TimeFrame.Min1:
                    if (_optIntra_0.Checked) _drawChart(); else _optIntra_0.Checked = true;
                    break;
                case TimeFrame.Min2:
                case TimeFrame.Min5:
                    if (_optIntra_1.Checked) _drawChart(); else _optIntra_1.Checked = true;
                    break;
                case TimeFrame.Min10:
                case TimeFrame.Min15:
                    if (_optIntra_2.Checked) _drawChart(); else _optIntra_2.Checked = true;
                    break;
                case TimeFrame.Min20:
                case TimeFrame.Min30:
                    if (_optIntra_4.Checked) _drawChart(); else _optIntra_4.Checked = true;
                    break;
                case TimeFrame.Hour:
                    if (_optIntra_6.Checked) _drawChart(); else _optIntra_6.Checked = true;
                    break;
                case TimeFrame.Hour2:
                    cboIntra.SelectedIndex = MTools.FindListIndex(cboIntra, "30 days");
                    _drawChart();
                    break;
                case TimeFrame.Hour4:
                    cboIntra.SelectedIndex = MTools.FindListIndex(cboIntra, "45 days");
                    _drawChart();
                    break;
                case TimeFrame.Day:
                    if (_optDays_4.Checked) _drawChart(); else _optDays_4.Checked = true;
                    break;
            }
        }

        private void cmdQuoteAxisDn_Click(object sender, EventArgs e)
        {
            xscStock.AdjustQuoteAxis(false);
        }

        private void cmdQuoteAxisUp_Click(object sender, EventArgs e)
        {
            xscStock.AdjustQuoteAxis(true);
        }

        private void cmdRedraw_Click(object sender, EventArgs e)
        {
            m_Security.ClearCacheQuotes();
            _drawChart();
        }

        private void _setupUiMode(bool NormalMode)
        {
            if (!_initialized) return;

            foreach (RadioButton rb in optIntra) rb.Visible = NormalMode;
            foreach (RadioButton rb in optDays) rb.Visible = NormalMode;
            _setupDays(!NormalMode);
        }

        [System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)]
        public bool CompactMode
        {
            get
            {
                return Width <= m_NormalSize.Width;
            }
            set
            {
                if (value)
                {
                    Size = m_CompactSize;
                }
                else
                {
                    Size = m_NormalSize;
                }
            }
        }

        private void _setupDays(bool CompactMode)
        {
            fraIntra.Location = fraDaily.Location;
            fraIntra.Size = fraDaily.Size;

            cboDays.Items.Clear();
            MTools.SetComboBox(cboDays);
            if (CompactMode)
            {
                MTools.AddListItem(cboDays, "1 mon", 21);
                MTools.AddListItem(cboDays, "2 mos", 41);
                MTools.AddListItem(cboDays, "3 mos", 61);
                MTools.AddListItem(cboDays, "4 mos", 81);
                MTools.AddListItem(cboDays, "5 mos", 101);
                MTools.AddListItem(cboDays, "6 mos", 121);
                MTools.AddListItem(cboDays, "7 mos", 141);
            }
            MTools.AddListItem(cboDays, "8 mos", 161);
            MTools.AddListItem(cboDays, "9 mos", 181);
            MTools.AddListItem(cboDays, "10 mos", 201);
            MTools.AddListItem(cboDays, "11 mos", 221);
            MTools.AddListItem(cboDays, "12 mos", 241);
            MTools.AddListItem(cboDays, "15 mos", 301);
            MTools.AddListItem(cboDays, "18 mos", 361);
            MTools.AddListItem(cboDays, "24 mos", 481);
            MTools.AddListItem(cboDays, "30 mos", 601);
            MTools.AddListItem(cboDays, "3 yrs", 721);
            MTools.AddListItem(cboDays, "4 yrs", 961);
            MTools.AddListItem(cboDays, "5 yrs", 1201);
            MTools.AddListItem(cboDays, "6 yrs", 1441);
            MTools.AddListItem(cboDays, "8 yrs", 1921);
            MTools.AddListItem(cboDays, "10 yrs", 2401);
            MTools.AddListItem(cboDays, "All", 10000);
            cboDays.MaxDropDownItems = cboDays.Items.Count;

            cboIntra.Items.Clear();
            MTools.SetComboBox(cboIntra);
            if (CompactMode)
            {
                MTools.AddListItem(cboIntra, "1 day", 1);
                MTools.AddListItem(cboIntra, "2 days", 2);
                MTools.AddListItem(cboIntra, "3 days", 3);
                MTools.AddListItem(cboIntra, "4 days", 4);
                MTools.AddListItem(cboIntra, "5 days", 5);
                MTools.AddListItem(cboIntra, "7 days", 7);
                MTools.AddListItem(cboIntra, "10 days", 10);
            }
            MTools.AddListItem(cboIntra, "15 days", 15);
            MTools.AddListItem(cboIntra, "20 days", 20);
            MTools.AddListItem(cboIntra, "25 days", 25);
            MTools.AddListItem(cboIntra, "30 days", 30);
            MTools.AddListItem(cboIntra, "45 days", 45);
            cboIntra.MaxDropDownItems = cboIntra.Items.Count;

        }

        private void _setupFrequency()
        {
            cboPeriods.Items.Clear();
            if (_optDayOpt_0.Checked)
            {
                MTools.AddListItem(cboPeriods, "Day", TimeFrame.Day);
                MTools.AddListItem(cboPeriods, "Week", TimeFrame.Week);
                MTools.AddListItem(cboPeriods, "Month", TimeFrame.Month);
                MTools.AddListItem(cboPeriods, "Quarter", TimeFrame.Quarter);
                MTools.AddListItem(cboPeriods, "5 Days", 5);
                MTools.AddListItem(cboPeriods, "21 Days", 21);
                MTools.AddListItem(cboPeriods, "63 Days", 63);
                cboPeriods.SelectedIndex = MTools.FindListIndex(cboPeriods, "Day");
            }
            else
            {
                MTools.AddListItem(cboPeriods, "1-min", TimeFrame.Min1);
                MTools.AddListItem(cboPeriods, "2-min", TimeFrame.Min2);
                MTools.AddListItem(cboPeriods, "5-min", TimeFrame.Min5);
                MTools.AddListItem(cboPeriods, "10-min", TimeFrame.Min10);
                MTools.AddListItem(cboPeriods, "15-min", TimeFrame.Min15);
                MTools.AddListItem(cboPeriods, "20-min", TimeFrame.Min20);
                MTools.AddListItem(cboPeriods, "30-min", TimeFrame.Min30);
                MTools.AddListItem(cboPeriods, "60-min", TimeFrame.Hour);
                MTools.AddListItem(cboPeriods, "2-hour", TimeFrame.Hour2);
                MTools.AddListItem(cboPeriods, "4-hour", TimeFrame.Hour4);
                cboPeriods.SelectedIndex = MTools.FindListIndex(cboPeriods, "60-min");
            }
            MTools.SetComboBox(cboPeriods);
        }

        private void _setupStyles()
        {
            MTools.AddListItem(cboChartStyles, "Crosshair", QuoteStyle.Cross);
            MTools.AddListItem(cboChartStyles, "Line Chart", QuoteStyle.Line);
            MTools.AddListItem(cboChartStyles, "Bar Chart", QuoteStyle.Bar);
            MTools.AddListItem(cboChartStyles, "Candlestick", QuoteStyle.CandleStick);
            MTools.SetComboBox(cboChartStyles);
        }

        private void _setupLimits()
        {
            cboLimit.Items.Clear();
            MTools.AddListItem(cboLimit, "Max", 0);
            MTools.AddListItem(cboLimit, "25", 25);
            MTools.AddListItem(cboLimit, "60", 60);
            MTools.AddListItem(cboLimit, "100", 100);
            MTools.AddListItem(cboLimit, "200", 200);
            MTools.AddListItem(cboLimit, "400", 400);
            MTools.SetComboBox(cboLimit);
            cboLimit.SelectedIndex = 0;
        }

        private void _initControls()
        {

            MTools.AddControls(fraDaily, "_optDays_", optDays);
            MTools.AddControls(fraIntra, "_optIntra_", optIntra);

            _setupStyles();
            _setupLimits();

            _initialized = true;

        }

        private void FChart_Load(object eventSender, EventArgs eventArgs)
        {
            _initControls();

            cmdInfo.ContextMenuStrip = MBlash.g_BlashWin.msContextPopup;
            // xscStock.QuoteLimit = 60

            float defWidth;
            m_NormalSize = new Size(900, 480);
            defWidth = fraZoom.Left + fraZoom.Width + fraActions.Width + 2 * grpChart.Left;
            m_CompactSize = new Size((int)Math.Round(defWidth), (int)Math.Round(1.5d * (double)defWidth * m_NormalSize.Height / m_NormalSize.Width));

            tmrUpdate.Interval = MBlash.g_ChartInterval;

            m_InfoTip.AutomaticDelay = 500;
            m_InfoTip.InitialDelay = 500;
            m_InfoTip.ReshowDelay = 100;
            m_InfoTip.AutoPopDelay = 5000;

            CompactMode = Convert.ToBoolean(MBlash.g_Config.GetValue<bool>("UI", "CompactMode", false));

            _optDayOpt_0.Checked = true;

            m_StreamerHandler = new Blash.StreamerQuotesHandler(this._processTickQuotes);
            MBlash.ActiveStreamer().Attach(m_StreamerHandler);
        }

        private void FChart_FormClosed(object sender, FormClosedEventArgs e)
        {
            MBlash.ActiveStreamer().Unsubscribe(m_Security.Symbol);
            MBlash.ActiveStreamer().Detach(m_StreamerHandler);
        }

        [System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)]
        private string StockName
        {
            get
            {
                return m_Security.Symbol;
            }
            set
            {
                Stock = value;
            }
        }

        [System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)]
        string IStockWin.StockName { get => StockName; set => StockName = value; }

        private Form WinForm
        {
            get
            {
                return this;
            }
        }

        Form IStockWin.WinForm { get => WinForm; }

        private bool _IntradayMode()
        {
            return _optDayOpt_1.Checked;
        }

        private int _NumDays()
        {
            const short MAX_OPT = 6;
            short Index;
            int NumDays;

            if (_IntradayMode())
            {
                Index = -1;
                for (int I = 0; I <= MAX_OPT; I++)
                {
                    if (((RadioButton)optIntra[I]).Checked)
                    {
                        Index = (short)I;
                        break;
                    }
                }

                if (Index < 0 && cboIntra.SelectedIndex < 0) return 0;
                NumDays = Index switch
                {
                    0 => 1,
                    1 => 2,
                    2 => 3,
                    3 => 0,
                    4 => 5,
                    5 => 7,
                    6 => 10,
                    _ => MTools.GetItemData(cboIntra, cboIntra.SelectedIndex)
                };
                NumDays = -NumDays;
            }
            else
            {
                for (Index = 0; Index <= MAX_OPT; Index++)
                {
                    if (((RadioButton)optDays[Index]).Checked)
                    {
                        break;
                    }
                }

                if (Index > MAX_OPT && cboDays.SelectedIndex < 0) return 0;
                NumDays = Index switch
                {
                    0 => 21,
                    1 => 41,
                    2 => 61,
                    3 => 81,
                    4 => 101,
                    5 => 121,
                    6 => 141,
                    _ => MTools.GetItemData(cboDays, cboDays.SelectedIndex)
                };
            }
            return NumDays;
        }

        private void optDayOpt0_CheckedChanged(object sender, EventArgs e)
        {
            if ((bool)((dynamic)sender).Checked)
            {
                m_Init = true;
                xscStock.PriceLabeling = LevelLabel.Bands;
                _setupFrequency();
                if (_optDayOpt_0.Checked)
                {
                    fraDaily.Visible = true;
                    fraIntra.Visible = false;
                }
                _setupDateArray();
                m_Init = false;
                _drawChart();
            }
        }

        private void optDayOpt1_CheckedChanged(object sender, EventArgs e)
        {
            if ((bool)((dynamic)sender).Checked)
            {
                m_Init = true;
                xscStock.PriceLabeling = LevelLabel.PriceLevels;
                _setupFrequency();
                if (_optDayOpt_1.Checked)
                {
                    fraIntra.Visible = true;
                    fraDaily.Visible = false;
                }
                _setupDateArray();
                m_Init = false;
                if (m_Security.Market.ID == 0 && m_Security.IndustryID >= (int)MBlash.INTRADAY_INDUSTRY)
                {
                    // tmrUpdate.Enabled = Calendar.IsRegularTradingHour() AndAlso (Not ActiveStreamer.Streaming)
                    tmrUpdate.Enabled = false;
                }
                else
                {
                    tmrUpdate.Enabled = false;
                }
                _drawChart();
            }
        }

        private void optDays_CheckedChanged(object sender, EventArgs e)
        {
            if ((bool)((dynamic)sender).Checked)
            {
                cboDays.SelectedIndex = -1;
                _drawChart();
            }
        }

        private void optIntra_CheckedChanged(object sender, EventArgs e)
        {
            if ((bool)((dynamic)sender).Checked && !string.IsNullOrEmpty(((RadioButton)sender).Name))
            {
                cboIntra.SelectedIndex = -1;
                _drawChart();
            }
        }

        public void OpenChart(string Stock, TimeFrame Freq)
        {
            m_Init = true;
            if (MBlash.IsIntradayTimeFrame(Freq))
            {
                _optDayOpt_1.Checked = true;
            }
            else
            {
                _optDayOpt_0.Checked = true;
            }
            cboPeriods.SelectedIndex = MTools.FindListIndex(cboPeriods, Freq);
            cboChartStyles.SelectedIndex = MTools.FindListIndex(cboChartStyles, QuoteStyle.Bar);
            _initSecurityInfo(Stock);
            _setupDateArray();
            m_Init = false;

            chkDPL.Enabled = m_Calendar.IsTradingHour;
            chkDVWap.Enabled = m_Calendar.IsTradingHour;

            m_PriceLevels = MBlash.GetStockPriceLevels(m_Security.Symbol, m_Percent);

            _drawChart();
        }

        ~FChart()
        {
        }

        private void cmdInfo_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Right)
            {
                Form argWinObj = this;
                MBlash.ShowPopupMenu(argWinObj, m_Security.Symbol);
            }
        }

        private void cmdInfo_Click(object sender, EventArgs e)
        {
            MBlash.OpenStockWin(m_Security.Symbol, "FInfo", true);
        }

        private void cmdClone_Click(object sender, EventArgs e)
        {
            var f = new FChart();
            f.Stock = Stock;
            if (MdiParent is null)
            {
                f.ShowInTaskbar = true;
                f.MdiParent = null;
            }
            else
            {
                f.ShowInTaskbar = false;
                f.MdiParent = MBlash.g_BlashWin;
            }
            f.Show();
        }

        private void tmrUpdate_Tick(object sender, EventArgs e)
        {
            cmdRedraw.PerformClick();
        }

        private void FChart_SizeChanged(object sender, EventArgs e)
        {
            _setupUiMode(Width >= m_NormalSize.Width);
        }

        private void xscStock_Backfill(object sender, TimeMode ChartScale, TimeFrameValue ChartUnit, int Duration, Stock.QuoteSeries Quotes)
        {
            _backfillChart(Duration);
        }

        private void dsDate_ValueChanged(DateTime Value)
        {
            if (m_DatesLoaded)
            {
                _drawChart();
            }
        }

        private void chkDPL_CheckedChanged(object sender, EventArgs e)
        {
            if (m_Security is not null)
            {
                _drawChart();
            }
        }

        private void cboLimit_SelectedIndexChanged(object sender, EventArgs e)
        {

            int Index;
            Index = cboLimit.SelectedIndex;
            if (Index < 0)
            {
                return;
            }
            // _drawChart()
            xscStock.SetWindowSize(_QuoteLimit, true);
        }

        private void chkVWap_CheckedChanged(object sender, EventArgs e)
        {
            xscStock.Refresh();
        }

        private void nudAccuracy_ValueChanged(object sender, EventArgs e)
        {
            m_Percent = (float)(nudAccuracy.Value / 1000m);

            if (m_Security is not null)
            {
                m_PriceLevels = MBlash.GetStockPriceLevels(m_Security.Symbol, m_Percent);

                _drawChart();

            }
        }


    }
}
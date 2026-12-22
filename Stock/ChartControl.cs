using System.ComponentModel;

namespace Stock
{
     
    public partial class ChartControl : UserControl
    {
        #region Class Variables

        public event BackfillEventHandler Backfill;
        public delegate void BackfillEventHandler(object sender, TimeMode ChartMode, TimeFrameValue ChartUnit, int Duration, QuoteSeries Quotes);

        public event HitPriceLevelEventHandler HitPriceLevel;
        public delegate void HitPriceLevelEventHandler(object sender, HitLevelEventArgs e);

        private ChartGraphics m_ChartGraphics = new ChartGraphics();

        private QuoteSeries m_Quotes;
        private QuoteSeries m_IntraQuotes;
        private float m_LastPrice;
        private DateTime m_LastDate;

        private int m_BegIndex = 0;
        private int m_EndIndex = 0;
        private int m_WindowSize = 0;

        private bool m_EnableQuoteTip = true;
        private bool m_ShowCallbackMenuItems = false;
        private int m_BackfillDuration = 0;
        private float m_LevelHitPrecision = 0.005f;

        private bool m_SimpleMode;
        private TimeMode m_TimeMode;
        private TimeFrameValue m_TimeFrame;
        private QuoteStyle m_QuoteStyle = QuoteStyle.Bar;
        private int m_PriceLabel = (int)LevelLabel.Bands;

        private bool m_MousePressing;
        private float lastX, lastY;
        private float _timeTipX, _timeTipY;

        #endregion

        #region General Properties

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public float LevelHitPrecision
        {
            get => m_LevelHitPrecision;
            set => m_LevelHitPrecision = value;
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public int BackfillDuration
        {
            get => m_BackfillDuration;
            set => m_BackfillDuration = value;
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool ShowCallbackMenuItems
        {
            get => m_ShowCallbackMenuItems;
            set => m_ShowCallbackMenuItems = value;
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool EnableQuoteTip
        {
            get => m_EnableQuoteTip;
            set => m_EnableQuoteTip = value;
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool SimpleMode
        {
            get => m_SimpleMode;
            set
            {
                m_SimpleMode = value;
                StockChart_Resize(this, new EventArgs());
            }
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool ShowDeltaRuler
        {
            get => m_ChartGraphics.Delta.Visible;
            set => m_ChartGraphics.Delta.Visible = value;
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool ShowFiblines
        {
            get => m_ChartGraphics.FibLines.Visible;
            set => m_ChartGraphics.FibLines.Visible = value;
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public SecurityInfo Security
        {
            get => m_ChartGraphics.Security;
            set => m_ChartGraphics.SetSecurityInfo(value);
        }

        #endregion

        #region Chart Properties

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public LevelLabel PriceLabeling
        {
            get => (LevelLabel)m_PriceLabel;
            set => m_PriceLabel = (int)value;
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public TimeFrameValue ChartUnit
        {
            get => m_TimeFrame;
            set => m_TimeFrame = value;
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public TimeMode ChartMode
        {
            get => m_TimeMode;
            set => m_TimeMode = value;
        }

        public void SetQuoteStyle(QuoteStyle Value) => m_QuoteStyle = Value;

        #endregion

        #region Display Window

        public void SetWindowSize(int WindowSize, bool Redraw)
        {
            int oldSize = m_WindowSize;
            m_WindowSize = WindowSize;
            if (m_WindowSize != oldSize && m_Quotes is not null && m_Quotes.Count > 0)
            {
                ShiftWindow(0);
                m_ChartGraphics.SetQuotes(_getQuotes(), false);
                if (Redraw) Refresh();
            }
        }

        public void ShiftWindow(int Offset)
        {
            if (m_Quotes is null || m_Quotes.Count == 0) return;

            if (m_WindowSize > 0)
            {
                if (Offset == 0)
                {
                    m_BegIndex = m_Quotes.Count - 1 - m_WindowSize;
                    m_EndIndex = m_Quotes.Count - 1;
                }
                else
                {
                    m_BegIndex += Offset;
                    m_EndIndex += Offset;
                }
                if (m_BegIndex < 0) m_BegIndex = 0;
                if (m_EndIndex > m_Quotes.Count - 1) m_EndIndex = m_Quotes.Count - 1;
            }
            else
            {
                m_BegIndex = 0;
                m_EndIndex = m_Quotes.Count - 1;
            }
        }

        #endregion

        #region Public Methods

        public QuoteSeries GetQuotes() => m_ChartGraphics.Quotes;

        public void AddTick(SingleQuote Quote)
        {
            if (m_Quotes is null || m_Quotes.Count == 0) return;

            int count1 = m_Quotes.Count;
            m_Quotes.AddTick(Quote, m_TimeFrame);

            if (_Intraday && m_IntraQuotes.Count > 0)
            {
                if (m_IntraQuotes.Statistics.MaxTime.Date < Quote.T.Date)
                {
                    var Quotes = m_Quotes.ExtractQuotes(Quote.T.Date, Quote.T.Date);
                    if (Quotes is null) return;
                    Quotes = Quotes.Transform(TimeFrame.Hour);
                    m_IntraQuotes.AddQuotes(Quotes);
                }
                else
                {
                    m_IntraQuotes.AddTick(Quote, TimeFrame.Min10);
                }
                _setIntraPriceLevels();
            }

            var Ta = new TechAnalyzer();
            float Ub = default, Lb = default;
            Ta.MAMethod = MovingAverage.NaturalVolume;
            Ta.SetQuotes(m_Quotes);

            if (Ta.BollingerBand(ChartGraphics.Bollinger_SampleSize, m_Quotes.Count - 1, ref Lb, ref Ub))
            {
                var qx = new TAData();
                float signal = 0f;
                qx.MACD = Ta.MACD(12, 26, 9, ref signal, m_Quotes.Count - 1);
                qx.MACDSignal = signal;
                qx.EMALarge = Ta.EMA(26, m_Quotes.Count - 1);
                qx.EMASmall = Ta.EMA(12, m_Quotes.Count - 1);
                qx.RSI = Ta.RSI(14f, m_Quotes.Count - 1);
                qx.BbLB = Lb;
                qx.BbUB = Ub;
                m_Quotes.UpdateTAData(m_Quotes.Count - 1, qx);
            }

            ShiftWindow(m_Quotes.Count - count1);
            m_ChartGraphics.SetQuotes(_getQuotes(), false);
            Refresh();
            _testPriceLevel(Quote);
        }

        private QuoteSeries _getQuotes() =>
            m_BegIndex == 0 && m_EndIndex == m_Quotes.Count - 1
                ? m_Quotes
                : m_Quotes.ExtractQuotes(m_BegIndex, m_EndIndex);

        private void _setIntraPriceLevels()
        {
            var Ta = new TechAnalyzer();
            float Ub = default, Lb = default;
            Ta.MAMethod = MovingAverage.NaturalVolume;
            Ta.SetQuotes(m_IntraQuotes);

            if (Ta.BollingerBand(ChartGraphics.Bollinger_SampleSize, m_IntraQuotes.Count - 1, ref Lb, ref Ub))
                m_ChartGraphics.SetIntraPriceLevel(TimeFrame.Min10, Lb, Ub);

            var quotes = m_IntraQuotes.Transform(TimeFrame.Hour);
            Ta.SetQuotes(quotes);
            if (Ta.BollingerBand(ChartGraphics.Bollinger_SampleSize, quotes.Count - 1, ref Lb, ref Ub))
                m_ChartGraphics.SetIntraPriceLevel(TimeFrame.Hour, Lb, Ub);
        }

        public void SetIntraData(QuoteSeries Quotes)
        {
            m_ChartGraphics.Show60mLevels = false;
            if (Quotes is null)
            {
                m_IntraQuotes = null;
                m_ChartGraphics.SetIntraPriceLevel(TimeFrame.Nil, 0f, 0f);
            }
            else
            {
                m_IntraQuotes = Quotes.Transform(TimeFrame.Min10);
                _setIntraPriceLevels();
            }
        }

        public void SetLastPrice(DateTime Dt, float Price)
        {
            m_LastDate = Dt;
            m_LastPrice = Price;
        }

        public void SetQuotes(QuoteSeries Quotes, DateTime BegDate = default)
        {
            if (Quotes is null || Quotes.Count == 0) return;

            if (BegDate == default)
                BegDate = Quotes[0].T.Date;

            float Ub = default, Lb = default;
            var Ta = new TechAnalyzer();
            Ta.MAMethod = MovingAverage.NaturalVolume;
            Ta.SetQuotes(Quotes);

            for (int I = Quotes.Count - 1; I >= ChartGraphics.Bollinger_SampleSize - 1; I--)
            {
                if (Ta.BollingerBand(ChartGraphics.Bollinger_SampleSize, I, ref Lb, ref Ub))
                {
                    var qx = new TAData();
                    qx.BbLB = Lb;
                    qx.BbUB = Ub;
                    float signal = 0f;
                    qx.MACD = Ta.MACD(12, 26, 9, ref signal, I);
                    qx.MACDSignal = signal;
                    qx.EMALarge = Ta.EMA(26, I);
                    qx.EMASmall = Ta.EMA(12, I);
                    qx.RSI = Ta.RSI(14f, I);
                    Quotes.UpdateTAData(I, qx);
                }
            }

            m_Quotes = Quotes.ExtractQuotes(BegDate, Quotes.Last.T.Date);
            ShiftWindow(0);
            m_ChartGraphics.SetQuotes(_getQuotes(), true);
            _testPriceLevel();
        }

        public void SetPriceLevels(System.Collections.SortedList sl, bool redraw)
        {
            m_ChartGraphics.PriceLevels = sl;
            _testPriceLevel();
            if (redraw) Refresh();
        }

        public void SetVWap(float VWap, long AvgVol, bool Redraw)
        {
            m_ChartGraphics.SetVWap(VWap, AvgVol);
            if (Redraw) Refresh();
        }

        public void AdjustQuoteAxis(bool Increase)
        {
            float Factor = Increase ? 0.5f : -0.5f;
            m_ChartGraphics.ResizePriceAxis(Factor);
            Refresh();
        }

        public override void Refresh() => base.Refresh();

        #endregion

        #region Internal Procedures

        private bool _Intraday => m_TimeMode != TimeMode.Day;

        private void UserControl_Initialize() => DoubleBuffered = true;

        #endregion

        #region Event Handlers

        private void StockChart_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Right) return;
            m_MousePressing = true;
            if (m_ChartGraphics.FibLines.Visible || m_ChartGraphics.Delta.Visible)
            {
                var index = default(int);
                float X = e.X, Y = e.Y;
                bool HitQuoteOnly = m_ChartGraphics.FibLines.Visible;
                float val = m_ChartGraphics.CalcMouseLocation(ref X, ref Y, ref index, false, HitQuoteOnly);
                if (val == 0f) return;
                if (m_ChartGraphics.FibLines.Visible)
                    m_ChartGraphics.FibLines.SetBegPoint(X, Y, val, index);
                else
                    m_ChartGraphics.Delta.SetBegPoint(new Point((int)Math.Round(X), (int)Math.Round(Y)), val);
            }
        }

        private void StockChart_MouseMove(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Right || !m_EnableQuoteTip) return;

            float diff = Math.Abs(lastX - e.X) + Math.Abs(lastY - e.Y);
            if (diff <= 2f) return;
            lastX = e.X;
            lastY = e.Y;

            string TipText;
            string Title = null;

            if (m_ChartGraphics.QuotePanel.Contains(e.X, e.Y))
            {
                float X = e.X, Y = e.Y;
                var index = default(int);
                if (m_MousePressing && m_ChartGraphics.FibLines.Visible)
                {
                    float val = m_ChartGraphics.CalcMouseLocation(ref X, ref Y, ref index, false, true);
                    m_ChartGraphics.FibLines.SetEndPoint(X, Y, val, index);
                    Refresh();
                    return;
                }
                else if (m_MousePressing && m_ChartGraphics.Delta.Visible)
                {
                    float val = m_ChartGraphics.CalcMouseLocation(ref X, ref Y, ref index, true, false);
                    m_ChartGraphics.Delta.SetEndPoint(new Point((int)Math.Round(X), (int)Math.Round(Y)), val);
                    Refresh();
                    return;
                }
                else
                {
                    TipText = _getQuoteTipText(e, ref Title);
                }
            }
            else if (m_ChartGraphics.PriceLeftPanel.Contains(e.X, e.Y))
                TipText = _getPriceTipText(e);
            else if (m_ChartGraphics.PriceRightPanel.Contains(e.X, e.Y))
                TipText = _getPriceDeltaTipText(e, ref Title);
            else if (m_ChartGraphics.TimePanel.Contains(e.X, e.Y))
                TipText = _getTimeTipText(e);
            else if (m_ChartGraphics.VolumePanel.Contains(e.X, e.Y))
                TipText = _getVolumeTipText(e, ref Title);
            else if (m_ChartGraphics.MACDPanel.Contains(e.X, e.Y))
                TipText = _getMACDTipText(e, ref Title);
            else if (m_ChartGraphics.RSIPanel.Contains(e.X, e.Y))
                TipText = _getRSITipText(e, ref Title);
            else
            {
                m_QuoteTooltip.RemoveAll();
                return;
            }

            if (TipText is not null)
            {
                m_QuoteTooltip.ToolTipTitle = Title ?? "";
                m_QuoteTooltip.SetToolTip(this, TipText);
            }
        }

        private void StockChart_MouseUp(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Right) return;

            if (m_MousePressing)
            {
                float X = e.X, Y = e.Y;
                var index = default(int);
                if (m_ChartGraphics.FibLines.Visible)
                {
                    float val = m_ChartGraphics.CalcMouseLocation(ref X, ref Y, ref index, false, true);
                    m_ChartGraphics.FibLines.SetEndPoint(X, Y, val, index);
                }
                else if (m_ChartGraphics.Delta.Visible)
                {
                    float val = m_ChartGraphics.CalcMouseLocation(ref X, ref Y, ref index, true, false);
                    m_ChartGraphics.Delta.SetEndPoint(new Point((int)Math.Round(X), (int)Math.Round(Y)), val);
                }
                Refresh();
            }
            m_MousePressing = false;
        }

        private void StockChart_Paint(object sender, PaintEventArgs e)
        {
            if (m_ChartGraphics.HasValidQuotes())
            {
                m_ChartGraphics.Paint(e.Graphics, m_QuoteStyle, m_TimeFrame, (LevelLabel)m_PriceLabel, m_TimeMode);
            }
            else
            {
                const string FontName = "Arial Black";
                const float FontSize = 20f;
                const string NoDataText = "No Data Available";
                var fnt = new Font(FontName, FontSize, FontStyle.Bold);
                var sz = TextRenderer.MeasureText(NoDataText, fnt);
                e.Graphics.DrawString(NoDataText, fnt, Brushes.Red, (Width - sz.Width) / 2f, (Height - sz.Height) / 2f);
                fnt.Dispose();
            }
        }

        private void StockChart_Resize(object sender, EventArgs e)
        {
            m_ChartGraphics.ResizeLayout(ClientRectangle, m_SimpleMode);
            Refresh();
        }

        #endregion

        #region Event Exposure

        private void _setBackfillQuotes(TimeMode scale, TimeFrameValue barsize, int duration, bool forced = false)
        {
            bool changed = false;
            if (scale != m_TimeMode) { m_TimeMode = scale; changed = true; }
            if ((TimeFrame)barsize != (TimeFrame)m_TimeFrame) { m_TimeFrame = barsize; changed = true; }
            if (duration != m_BackfillDuration) { m_BackfillDuration = duration; changed = true; }
            if (changed || forced)
            {
                Backfill?.Invoke(this, scale, barsize, duration, m_ChartGraphics.Quotes);
                Refresh();
            }
        }

        private void _testPriceLevel(SingleQuote Quote = null)
        {
            if (m_ChartGraphics.PriceLevels is null || m_ChartGraphics.PriceLevels.Count == 0) return;
            if (m_ChartGraphics.Quotes is null || m_ChartGraphics.Quotes.Count == 0) return;

            if (Quote is null)
                Quote = m_ChartGraphics.Quotes[m_ChartGraphics.Quotes.Count - 1];

            int loIndex = -1;
            int hiIndex = m_ChartGraphics.PriceLevels.Count;
            int index;

            for (index = 0; index < m_ChartGraphics.PriceLevels.Count; index++)
            {
                float p = (float)m_ChartGraphics.PriceLevels.GetKey(index);
                float gap = m_LevelHitPrecision * p;
                if (Quote.C >= p - gap && Quote.C <= p + gap)
                {
                    HitPriceLevel?.Invoke(this, new HitLevelEventArgs((int)Math.Round(Quote.C), index, m_ChartGraphics.Quotes, m_ChartGraphics.PriceLevels));
                    break;
                }
                if (hiIndex == m_ChartGraphics.PriceLevels.Count && Quote.C <= p) hiIndex = index;
                if (Quote.C >= p) loIndex = index;
            }

            if (index < m_ChartGraphics.PriceLevels.Count)
            {
                loIndex = index - 1;
                hiIndex = index + 1;
            }

            float LastLowerLevel = loIndex > -1 ? (float)m_ChartGraphics.PriceLevels.GetKey(loIndex) : 0f;
            float LastUpperLevel = hiIndex < m_ChartGraphics.PriceLevels.Count ? (float)m_ChartGraphics.PriceLevels.GetKey(hiIndex) : 0f;

            var ta = new TechAnalyzer();
            ta.MAMethod = MovingAverage.NaturalVolume;
            var argQuotes = m_ChartGraphics.Quotes;
            ta.SetQuotes(argQuotes);
            float LastTrend = ta.GetTrend(3);
        }

        #endregion

        #region Context Menu

        private void _changeShowIntraLevels(object sender, EventArgs e)
        {
            var tag = (TimeFrame)((ToolStripItem)sender).Tag;
            if (tag == TimeFrame.Min10)
            {
                m_ChartGraphics.Show60mLevels = false;
                m_ChartGraphics.Show10mLevels = !m_ChartGraphics.Show10mLevels;
            }
            else if (tag == TimeFrame.Hour)
            {
                m_ChartGraphics.Show60mLevels = !m_ChartGraphics.Show60mLevels;
                m_ChartGraphics.Show10mLevels = false;
            }
            Refresh();
        }

        private void _changeShading(object sender, EventArgs e)
        {
            var method = (ShadingMethod)((ToolStripItem)sender).Tag;
            m_ChartGraphics.Shading = method == m_ChartGraphics.Shading ? ShadingMethod.None : method;
            Refresh();
        }

        private void _changePriceLevel(object sender, EventArgs e)
        {
            m_PriceLabel = (int)(LevelLabel)((ToolStripItem)sender).Tag;
            Refresh();
        }

        private void _changeChartBarSize(object sender, EventArgs e)
        {
            TimeFrameValue barsize = (TimeFrame)((ToolStripItem)sender).Tag;
            _setBackfillQuotes(m_TimeMode, barsize, m_BackfillDuration);
        }

        private void _changeChartDuration(object sender, EventArgs e)
        {
            int duration = (int)((ToolStripItem)sender).Tag;
            _setBackfillQuotes(m_TimeMode, m_TimeFrame, duration);
        }

        private void cmsChart_Opening(object sender, System.ComponentModel.CancelEventArgs e)
        {
            ToolStripItem tsi;

            mnuChartStyleBarChart.Checked = m_QuoteStyle == QuoteStyle.Bar;
            mnuChartStyleCandleStick.Checked = m_QuoteStyle == QuoteStyle.CandleStick;
            mnuChartStyleCrosshair.Checked = m_QuoteStyle == QuoteStyle.Cross;
            mnuChartStyleLineChart.Checked = m_QuoteStyle == QuoteStyle.Line;

            mnuPriceLevels.DropDownItems.Clear();

            var evtShading = new EventHandler(_changeShading);
            tsi = mnuPriceLevels.DropDownItems.Add("Shading +", null, evtShading);
            tsi.Tag = ShadingMethod.Increasing;
            ((ToolStripMenuItem)tsi).Checked = ShadingMethod.Increasing == m_ChartGraphics.Shading;

            tsi = mnuPriceLevels.DropDownItems.Add("Shading -", null, evtShading);
            tsi.Tag = ShadingMethod.Decreasing;
            ((ToolStripMenuItem)tsi).Checked = ShadingMethod.Decreasing == m_ChartGraphics.Shading;

            mnuPriceLevels.DropDownItems.Add(new ToolStripSeparator());

            if (_Intraday)
            {
                var evtShowIntraLevels = new EventHandler(_changeShowIntraLevels);

                tsi = mnuPriceLevels.DropDownItems.Add("60-min", null, evtShowIntraLevels);
                ((ToolStripMenuItem)tsi).Checked = m_ChartGraphics.Show60mLevels;
                tsi.Tag = TimeFrame.Hour;

                tsi = mnuPriceLevels.DropDownItems.Add("10-min", null, evtShowIntraLevels);
                ((ToolStripMenuItem)tsi).Checked = m_ChartGraphics.Show10mLevels;
                tsi.Tag = TimeFrame.Min10;

                mnuPriceLevels.DropDownItems.Add(new ToolStripSeparator());
            }

            var evtPriceLevel = new EventHandler(_changePriceLevel);

            tsi = mnuPriceLevels.DropDownItems.Add("Band", null, evtPriceLevel);
            tsi.Tag = LevelLabel.Bands;

            tsi = mnuPriceLevels.DropDownItems.Add("All", null, evtPriceLevel);
            tsi.Tag = LevelLabel.PriceLevels;

            if (m_ChartGraphics.PriceLevels is not null)
            {
                for (int i = 2; i <= 7; i++)
                {
                    if (m_ChartGraphics.PriceLevels.ContainsValue(i))
                    {
                        tsi = mnuPriceLevels.DropDownItems.Add($"{i}+", null, evtPriceLevel);
                        tsi.Tag = (LevelLabel)i;
                    }
                }
            }

            mnuPriceLevels.DropDownItems.Add(new ToolStripSeparator());

            tsi = mnuPriceLevels.DropDownItems.Add("1-Only", null, evtPriceLevel); tsi.Tag = (LevelLabel)(-1);
            tsi = mnuPriceLevels.DropDownItems.Add("2-Only", null, evtPriceLevel); tsi.Tag = (LevelLabel)(-2);
            tsi = mnuPriceLevels.DropDownItems.Add("4-Only", null, evtPriceLevel); tsi.Tag = (LevelLabel)(-4);
            tsi = mnuPriceLevels.DropDownItems.Add("Price", null, evtPriceLevel); tsi.Tag = LevelLabel.PriceGrid;

            foreach (ToolStripItem item in mnuPriceLevels.DropDownItems)
            {
                if (item.Tag is LevelLabel lbl)
                    ((ToolStripMenuItem)item).Checked = (int)lbl == m_PriceLabel;
            }

            mnuDataDay.Visible = m_ShowCallbackMenuItems;
            mnuDataIntraday.Visible = m_ShowCallbackMenuItems;
            mnuDataTick.Visible = false;
            mnuChartScaleSep.Visible = m_ShowCallbackMenuItems;
            mnuChartBarSize.Visible = m_ShowCallbackMenuItems;
            mnuChartDuration.Visible = m_ShowCallbackMenuItems;
            mnuBackfill.Visible = m_ShowCallbackMenuItems;
            mnuChartBackfillSep.Visible = m_ShowCallbackMenuItems;
            mnuInfo.Visible = m_ShowCallbackMenuItems;

            if (m_ShowCallbackMenuItems)
            {
                mnuDataDay.Checked = m_TimeMode == TimeMode.Day;
                mnuDataIntraday.Checked = m_TimeMode == TimeMode.Intraday;
                mnuDataTick.Checked = m_TimeMode == TimeMode.Tick;

                var evtChangeSize = new EventHandler(_changeChartBarSize);
                mnuChartBarSize.DropDownItems.Clear();

                var evtChangeDuration = new EventHandler(_changeChartDuration);
                mnuChartDuration.DropDownItems.Clear();

                if (_Intraday)
                {
                    tsi = mnuChartBarSize.DropDownItems.Add("4-hour", null, evtChangeSize); tsi.Tag = TimeFrame.Hour4;
                    tsi = mnuChartBarSize.DropDownItems.Add("2-hour", null, evtChangeSize); tsi.Tag = TimeFrame.Hour2;
                    tsi = mnuChartBarSize.DropDownItems.Add("60-min", null, evtChangeSize); tsi.Tag = TimeFrame.Hour;
                    tsi = mnuChartBarSize.DropDownItems.Add("30-min", null, evtChangeSize); tsi.Tag = TimeFrame.Min30;
                    tsi = mnuChartBarSize.DropDownItems.Add("20-min", null, evtChangeSize); tsi.Tag = TimeFrame.Min20;
                    tsi = mnuChartBarSize.DropDownItems.Add("15-min", null, evtChangeSize); tsi.Tag = TimeFrame.Min15;
                    tsi = mnuChartBarSize.DropDownItems.Add("10-min", null, evtChangeSize); tsi.Tag = TimeFrame.Min10;
                    tsi = mnuChartBarSize.DropDownItems.Add("5-min", null, evtChangeSize); tsi.Tag = TimeFrame.Min5;
                    tsi = mnuChartBarSize.DropDownItems.Add("2-min", null, evtChangeSize); tsi.Tag = TimeFrame.Min2;
                    tsi = mnuChartBarSize.DropDownItems.Add("1-min", null, evtChangeSize); tsi.Tag = TimeFrame.Min1;

                    tsi = mnuChartDuration.DropDownItems.Add("Intraday", null, evtChangeDuration); tsi.Tag = 0;
                    tsi = mnuChartDuration.DropDownItems.Add("1 day", null, evtChangeDuration); tsi.Tag = 1;
                    tsi = mnuChartDuration.DropDownItems.Add("2 days", null, evtChangeDuration); tsi.Tag = 2;
                    tsi = mnuChartDuration.DropDownItems.Add("3 days", null, evtChangeDuration); tsi.Tag = 3;
                    tsi = mnuChartDuration.DropDownItems.Add("4 days", null, evtChangeDuration); tsi.Tag = 4;
                    tsi = mnuChartDuration.DropDownItems.Add("5 days", null, evtChangeDuration); tsi.Tag = 5;
                    tsi = mnuChartDuration.DropDownItems.Add("7 days", null, evtChangeDuration); tsi.Tag = 7;
                    tsi = mnuChartDuration.DropDownItems.Add("10 days", null, evtChangeDuration); tsi.Tag = 10;
                    tsi = mnuChartDuration.DropDownItems.Add("15 days", null, evtChangeDuration); tsi.Tag = 15;
                    tsi = mnuChartDuration.DropDownItems.Add("20 days", null, evtChangeDuration); tsi.Tag = 20;
                    tsi = mnuChartDuration.DropDownItems.Add("25 days", null, evtChangeDuration); tsi.Tag = 25;
                    tsi = mnuChartDuration.DropDownItems.Add("30 days", null, evtChangeDuration); tsi.Tag = 30;
                }
                else
                {
                    tsi = mnuChartBarSize.DropDownItems.Add("Day", null, evtChangeSize); tsi.Tag = TimeFrame.Day;
                    tsi = mnuChartBarSize.DropDownItems.Add("Week", null, evtChangeSize); tsi.Tag = TimeFrame.Week;
                    tsi = mnuChartBarSize.DropDownItems.Add("Month", null, evtChangeSize); tsi.Tag = TimeFrame.Month;
                    tsi = mnuChartBarSize.DropDownItems.Add("Quarter", null, evtChangeSize); tsi.Tag = TimeFrame.Quarter;
                    tsi = mnuChartBarSize.DropDownItems.Add("5-day", null, evtChangeSize); tsi.Tag = 5;
                    tsi = mnuChartBarSize.DropDownItems.Add("21-day", null, evtChangeSize); tsi.Tag = 21;
                    tsi = mnuChartBarSize.DropDownItems.Add("63-day", null, evtChangeSize); tsi.Tag = 63;

                    tsi = mnuChartDuration.DropDownItems.Add("1 mon", null, evtChangeDuration); tsi.Tag = 21;
                    tsi = mnuChartDuration.DropDownItems.Add("2 mos", null, evtChangeDuration); tsi.Tag = 41;
                    tsi = mnuChartDuration.DropDownItems.Add("3 mos", null, evtChangeDuration); tsi.Tag = 61;
                    tsi = mnuChartDuration.DropDownItems.Add("4 mos", null, evtChangeDuration); tsi.Tag = 81;
                    tsi = mnuChartDuration.DropDownItems.Add("5 mos", null, evtChangeDuration); tsi.Tag = 101;
                    tsi = mnuChartDuration.DropDownItems.Add("6 mos", null, evtChangeDuration); tsi.Tag = 121;
                    tsi = mnuChartDuration.DropDownItems.Add("7 mos", null, evtChangeDuration); tsi.Tag = 141;
                    tsi = mnuChartDuration.DropDownItems.Add("8 mos", null, evtChangeDuration); tsi.Tag = 161;
                    tsi = mnuChartDuration.DropDownItems.Add("9 mos", null, evtChangeDuration); tsi.Tag = 181;
                    tsi = mnuChartDuration.DropDownItems.Add("12 mos", null, evtChangeDuration); tsi.Tag = 241;
                    tsi = mnuChartDuration.DropDownItems.Add("18 mos", null, evtChangeDuration); tsi.Tag = 361;
                    tsi = mnuChartDuration.DropDownItems.Add("2 yrs", null, evtChangeDuration); tsi.Tag = 481;
                    tsi = mnuChartDuration.DropDownItems.Add("3 yrs", null, evtChangeDuration); tsi.Tag = 721;
                    tsi = mnuChartDuration.DropDownItems.Add("4 yrs", null, evtChangeDuration); tsi.Tag = 961;
                    tsi = mnuChartDuration.DropDownItems.Add("5 yrs", null, evtChangeDuration); tsi.Tag = 1201;
                    tsi = mnuChartDuration.DropDownItems.Add("6 yrs", null, evtChangeDuration); tsi.Tag = 1441;
                    tsi = mnuChartDuration.DropDownItems.Add("8 yrs", null, evtChangeDuration); tsi.Tag = 1921;
                    tsi = mnuChartDuration.DropDownItems.Add("10 yrs", null, evtChangeDuration); tsi.Tag = 2401;
                    tsi = mnuChartDuration.DropDownItems.Add("All", null, evtChangeDuration); tsi.Tag = 10000;
                }

                foreach (ToolStripItem item in mnuChartDuration.DropDownItems)
                    ((ToolStripMenuItem)item).Checked = (int)item.Tag == m_BackfillDuration;

                foreach (ToolStripItem item in mnuChartBarSize.DropDownItems)
                {
                    if (item.Tag is TimeFrame tf)
                        ((ToolStripMenuItem)item).Checked = tf == (TimeFrame)m_TimeFrame;
                    else if (item.Tag is int iv)
                        ((ToolStripMenuItem)item).Checked = iv == (int)m_TimeFrame;
                }
            }

            mnuEnableVWap.Checked = m_ChartGraphics.ShowVWap;
            mnuEnableFib.Checked = m_ChartGraphics.FibLines.Visible;
            mnuEnableDelta.Checked = m_ChartGraphics.Delta.Visible;
            mnuEnableTip.Checked = m_EnableQuoteTip;
        }

        private void mnuCopy_Click(object sender, EventArgs e)
        {
            var cmf = new ChartMetafile();
            string tempFile = System.IO.Path.GetTempPath() + "blashtmp.wmf";
            var mf = cmf.Create(tempFile, m_ChartGraphics, ClientRectangle, m_SimpleMode, m_QuoteStyle, m_TimeFrame, (LevelLabel)m_PriceLabel, m_TimeMode);
            ChartMetafile.PutEnhMetafileOnClipboard(Handle, mf);
            System.IO.File.Delete(tempFile);
        }

        private void mnuSaveAs_Click(object sender, EventArgs e)
        {
            var dialog = new SaveFileDialog
            {
                RestoreDirectory = true,
                ValidateNames = false,
                OverwritePrompt = true,
                Title = "Save Chart...",
                Filter = "Windows meta files (*.wmf)|*.wmf|JPEG files (*.jpg)|*.jpg|GIF files (*.gif)|*.gif|All files (*.*)|*.*",
                FilterIndex = 3,
                FileName = $"{m_ChartGraphics.Security.Symbol}_{((dynamic)m_Quotes.Statistics).EndTime:yyyyMMdd}_{GetTimeFrameLiteral(m_TimeFrame)}",
                InitialDirectory = @"c:\temp",
                CheckFileExists = true,
                AddExtension = true,
                SupportMultiDottedExtensions = true
            };

            if (dialog.ShowDialog() == DialogResult.OK)
            {
                string filePath = dialog.FilterIndex == 1 ? dialog.FileName + ".wmf" : dialog.FileName;
                var cmf = new ChartMetafile();
                var mf = cmf.Create(filePath, m_ChartGraphics, ClientRectangle, m_SimpleMode, m_QuoteStyle, m_TimeFrame, (LevelLabel)m_PriceLabel, m_TimeMode);
                if (dialog.FilterIndex == 2)
                    mf.Save(dialog.FileName + ".jpg", System.Drawing.Imaging.ImageFormat.Jpeg);
                else if (dialog.FilterIndex == 3)
                    mf.Save(dialog.FileName + ".gif", System.Drawing.Imaging.ImageFormat.Gif);
                mf.Dispose();
                if (dialog.FilterIndex != 1)
                    System.IO.File.Delete(filePath);
            }
        }

        private void mnuPrint_Click(object sender, EventArgs e) { }

        private void mnuZoomOut_Click(object sender, EventArgs e) => AdjustQuoteAxis(true);
        private void mnuZoomIn_Click(object sender, EventArgs e) => AdjustQuoteAxis(false);

        private void mnuFilterSpike_Click(object sender, EventArgs e)
        {
            m_ChartGraphics.Quotes.SmoothData(Intraday: _Intraday);
            Refresh();
        }

        private void mnuEnableVWap_Click(object sender, EventArgs e) { m_ChartGraphics.ShowVWap = !m_ChartGraphics.ShowVWap; Refresh(); }
        private void mnuEnableTip_Click(object sender, EventArgs e) => m_EnableQuoteTip = !m_EnableQuoteTip;

        private void mnuEnableFib_Click(object sender, EventArgs e)
        {
            m_ChartGraphics.FibLines.Visible = !m_ChartGraphics.FibLines.Visible;
            if (m_ChartGraphics.FibLines.Visible) m_ChartGraphics.Delta.Visible = false;
            Refresh();
        }

        private void mnuEnableDelta_Click(object sender, EventArgs e)
        {
            m_ChartGraphics.Delta.Visible = !m_ChartGraphics.Delta.Visible;
            if (m_ChartGraphics.Delta.Visible) m_ChartGraphics.FibLines.Visible = false;
            Refresh();
        }

        private void mnuChartStyleBarChart_Click(object sender, EventArgs e) { m_QuoteStyle = QuoteStyle.Bar; Refresh(); }
        private void mnuChartStyleCrosshair_Click(object sender, EventArgs e) { m_QuoteStyle = QuoteStyle.Cross; Refresh(); }
        private void mnuChartStyleCandleStick_Click(object sender, EventArgs e) { m_QuoteStyle = QuoteStyle.CandleStick; Refresh(); }
        private void mnuChartStyleLineChart_Click(object sender, EventArgs e) { m_QuoteStyle = QuoteStyle.Line; Refresh(); }

        private void mnuBackfill_Click(object sender, EventArgs e) =>
            _setBackfillQuotes(m_TimeMode, m_TimeFrame, m_BackfillDuration, true);

        private void mnuDataDay_Click(object sender, EventArgs e)
        {
            if (m_TimeMode == TimeMode.Day)
                _setBackfillQuotes(TimeMode.Day, m_TimeFrame, m_BackfillDuration);
            else
                _setBackfillQuotes(TimeMode.Day, TimeFrame.Day, 101);
        }

        private void mnuDataIntraday_Click(object sender, EventArgs e)
        {
            if (m_TimeMode == TimeMode.Day)
                _setBackfillQuotes(TimeMode.Intraday, TimeFrame.Hour, 10);
            else
                _setBackfillQuotes(TimeMode.Intraday, m_TimeFrame, m_BackfillDuration);
        }

        private void mnuDataTick_Click(object sender, EventArgs e) { }

        #endregion

        #region Utilities

        public static string GetTimeFrameLiteral(TimeFrameValue freq) =>
            (TimeFrame)freq switch
            {
                TimeFrame.Min1 => "1-Min",
                TimeFrame.Min2 => "2-Min",
                TimeFrame.Min5 => "5-Min",
                TimeFrame.Min10 => "10-Min",
                TimeFrame.Min15 => "15-Min",
                TimeFrame.Min20 => "20-Min",
                TimeFrame.Min30 => "30-Min",
                TimeFrame.Hour => "60-Min",
                TimeFrame.Hour2 => "2-hour",
                TimeFrame.Hour4 => "4-hour",
                TimeFrame.Tick => "Tick",
                TimeFrame.Day => "Daily",
                TimeFrame.Week => "Weekly",
                TimeFrame.Month => "Monthly",
                TimeFrame.Quarter => "Quarterly",
                var f when (int)f > 0 => $"{(int)freq}-Day",
                _ => throw new Exception("Invalid barsize specification")
            };

        #endregion

        #region ToolTips

        private string _getPriceTipText(MouseEventArgs e) =>
            MGraphics.FmtQuote(m_ChartGraphics.HitQuotePrice(e.Y, false));

        private string _getPriceDeltaTipText(MouseEventArgs e, ref string Title)
        {
            float p = m_ChartGraphics.HitQuotePrice(e.Y, false);
            if (p <= 0f || m_ChartGraphics.Quotes is null) return "";

            if (m_LastPrice > 0f && m_LastDate > default(DateTime))
            {
                float c = m_Quotes.Last.C;
                var d = m_Quotes.Last.T.Date;
                Title = $"{MGraphics.FmtQuote(p)} ({MGraphics.FmtQuote(m_LastPrice)})";
                if (d == m_LastDate.Date)
                    return $"{m_LastDate:MM/dd}: {MGraphics.FmtPercent(1f - c / p)}({MGraphics.FmtQuote(p - c)})";
                else
                    return $"Last:\t{MGraphics.FmtPercent(1f - c / p)}({MGraphics.FmtQuote(p - c)})\r\n{m_LastDate:MM/dd}:\t{MGraphics.FmtPercent(1f - m_LastPrice / p)}({MGraphics.FmtQuote(p - m_LastPrice)})";
            }
            return MGraphics.FmtQuote(p);
        }

        private string _getRSITipText(MouseEventArgs e, ref string Title)
        {
            int I = m_ChartGraphics.HitQuoteIndex(e.X);
            if (I < 0) return null;

            Title = m_TimeMode == TimeMode.Intraday
                ? m_Quotes[I].T.ToString("MM/dd h:mmtt")
                : m_Quotes[I].T.ToString("MM/dd(ddd)");

            return m_Quotes[I].A is TAData qx ? $"RSI={qx.RSI:0.00}" : null;
        }

        private string _getMACDTipText(MouseEventArgs e, ref string Title)
        {
            int I = m_ChartGraphics.HitQuoteIndex(e.X);
            if (I < 0) return null;

            Title = m_TimeMode == TimeMode.Intraday
                ? m_Quotes[I].T.ToString("MM/dd h:mmtt")
                : m_Quotes[I].T.ToString("MM/dd(ddd)");

            if (m_Quotes[I].A is not TAData qx) return null;
            return $"MACD={qx.MACD:0.00}{Environment.NewLine}Signal={qx.MACDSignal:0.00}{Environment.NewLine}Hist={qx.MACD - qx.MACDSignal:0.00}";
        }

        private string _getVolumeTipText(MouseEventArgs e, ref string Title)
        {
            int I = m_ChartGraphics.HitQuoteIndex(e.X);
            if (I < 0) return null;

            Title = m_TimeMode == TimeMode.Intraday
                ? m_Quotes[I].T.ToString("MM/dd h:mmtt")
                : m_Quotes[I].T.ToString("MM/dd(ddd)");

            return $"V={MGraphics.FmtVolume(m_Quotes[I].V, true)}";
        }

        private string _getTimeTipText(MouseEventArgs e)
        {
            float diff = Math.Abs(_timeTipX - e.X) + Math.Abs(_timeTipY - e.Y);
            if (diff <= 2f) return null;
            _timeTipX = e.X;
            _timeTipY = e.Y;

            int I = m_ChartGraphics.HitQuoteIndex(e.X);
            if (I < 0) return null;

            return m_TimeMode == TimeMode.Intraday
                ? m_Quotes[I].T.ToString("HH:mm MMM d (ddd)")
                : m_Quotes[I].T.ToString("MMM d/yy (ddd)");
        }

        private string _getQuoteTipText(MouseEventArgs e, ref string Title)
        {
            int I = m_ChartGraphics.HitQuoteIndex(e.X);
            if (I < 0) return null;

            var Quote = m_Quotes[I];

            Title = m_TimeMode == TimeMode.Intraday
                ? Quote.T.ToString("HH:mm MMM d (ddd)")
                : Quote.T.ToString("MMM d/yy (ddd)");

            string openText = "", rangeText = "";
            if (I > 0)
            {
                Title += " " + MGraphics.FmtPercent(Quote.C / m_Quotes[I - 1].C - 1f);
                openText = MGraphics.FmtPercent(Quote.O / m_Quotes[I - 1].C - 1f);
                rangeText = MGraphics.FmtPercent(Quote.L / m_Quotes[I - 1].C - 1f) + " ~ " + MGraphics.FmtPercent(Quote.H / m_Quotes[I - 1].C - 1f);
            }

            string TipText;
            if (Quote.A is not TAData qx)
            {
                TipText = $"Close:\t{MGraphics.FmtQuote(Quote.C)}\r\n";
                TipText += $"Open:\t{MGraphics.FmtQuote(Quote.O)}, {openText}";
                TipText += $"\r\nRange:\t{MGraphics.FmtQuote(Quote.L)}~{MGraphics.FmtQuote(Quote.H)}";
                TipText += $"\r\n\t{rangeText}";
                TipText += $"\r\nBar:\t{MGraphics.FmtQuote(Quote.Range)} ({Quote.Range / Quote.GetW():0.0%})";
            }
            else
            {
                TipText = $"Close:\t{MGraphics.FmtQuote(Quote.C)} ({(Quote.C - qx.BbLB) / qx.BBRange:0.0%})\r\n";
                TipText += $"Open:\t{MGraphics.FmtQuote(Quote.O)} ({_formatLevel(qx.BbLB, qx.BbUB, Quote.O)}) {openText}";
                TipText += $"\r\nRange:\t{MGraphics.FmtQuote(Quote.L)}~{MGraphics.FmtQuote(Quote.H)}";
                TipText += $"\r\n\t({_formatLevel(qx.BbLB, qx.BbUB, Quote.L)}~{_formatLevel(qx.BbLB, qx.BbUB, Quote.H)})";
                TipText += $"\r\n\t{rangeText}";
                TipText += $"\r\nBar:\t{MGraphics.FmtQuote(Quote.Range)} ({Quote.Range / qx.BBMean:0.0%},{Quote.Range / qx.BBRange:0.0%})";
                TipText += $"\r\nBand:\t{MGraphics.FmtQuote(qx.BBRange / 2f)} ({qx.BBRange / (qx.BbUB + qx.BbLB):0.0%})";
                TipText += $"\r\n\r\nUB:\t\t{_getFibText(qx.BbLB, qx.BbUB, FibLevel.F10, Quote.C)}\r\n";
                TipText += $"85.4%:\t{_getFibText(qx.BbLB, qx.BbUB, FibLevel.F08, Quote.C)}\r\n";
                TipText += $"76.4%:\t{_getFibText(qx.BbLB, qx.BbUB, FibLevel.F07, Quote.C)}\r\n";
                TipText += $"61.8%:\t{_getFibText(qx.BbLB, qx.BbUB, FibLevel.F06, Quote.C)}\r\n";
                TipText += $"Value:\t{_getFibText(qx.BbLB, qx.BbUB, FibLevel.F05, Quote.C)}";
                TipText += $" ({MGraphics.FmtQuote(Quote.C - qx.BBMean)}, {Quote.C / qx.BBMean - 1f:0.0%})\r\n";
                TipText += $"38.2%:\t{_getFibText(qx.BbLB, qx.BbUB, FibLevel.F03, Quote.C)}\r\n";
                TipText += $"23.6%:\t{_getFibText(qx.BbLB, qx.BbUB, FibLevel.F02, Quote.C)}\r\n";
                TipText += $"14.6%:\t{_getFibText(qx.BbLB, qx.BbUB, FibLevel.F01, Quote.C)}\r\n";
                TipText += $"LB:\t\t{_getFibText(qx.BbLB, qx.BbUB, FibLevel.F00, Quote.C)}";
            }
            return TipText;
        }

        private string _formatLevel(float Lb, float Ub, float LastPrice) =>
            $"{(LastPrice - Lb) / (Ub - Lb):0.0%}";

        private string _getFibText(float Lb, float Ub, FibLevel TestLevel, float LastPrice)
        {
            FibLevel Level = Fibonacci.FloorLevel((LastPrice - Lb) / (Ub - Lb));
            string result = MGraphics.FmtQuote(Lb + (Ub - Lb) * Fibonacci.Level(TestLevel));
            return TestLevel == Level ? result + " *" : result;
        }

        #endregion
    }
}

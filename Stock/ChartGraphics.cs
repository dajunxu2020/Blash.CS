using System.Collections;
using System.Drawing.Drawing2D;

namespace Stock
{
    internal class ChartGraphics
    {
        private FibonacciLines  m_FibLines    = new FibonacciLines();
        private DeltaRuler      m_DeltaRuler  = new DeltaRuler();
        private SortedList      m_PriceLevels;
        private long            m_AvgVolume;
        private float           m_VWap;
        private bool            m_ShowVWap;
        private ShadingMethod   m_ShowShading = ShadingMethod.None;

        private float[]  m_60mPriceLevels;
        private bool     m_60mShowLevels;
        private float[]  m_10mPriceLevels;
        private bool     m_10mShowLevels;

        private SecurityInfo  m_SecurityInfo;
        private QuoteSeries   m_Quotes;
        private float         m_BbLB;
        private float         m_BbUb;

        private SingleQuote m_PrevQuote;

        private TimeMode       m_TimeMode;
        private TimeFrameValue m_TimeFrame;
        private QuoteStyle     m_QuoteStyle = QuoteStyle.Bar;

        private float m_LastUpperLevel;
        private float m_LastLowerLevel;
        private float m_LastTrend;

        private const int Chart_HorzMargin = 2;
        private const int Chart_VertMargin = 2;

        private float m_ChartMaxPrice;
        private float m_ChartMinPrice;
        private float m_QuoteBarWidth;
        private float m_QuoteInterval;
        private int   m_VolumeInterval;
        private int   m_QuotesPerTimeLine = 1;

        private readonly Color Grid_Color  = SystemColors.Control;
        private readonly Color Quote_Color = Color.Blue;
        private readonly Color MACDH_Color = Color.LimeGreen;
        private readonly Color MACDL_Color = Color.Brown;

        private bool    m_Initialized;
        private Pen[]   m_PriceLinePens;
        private Pen     m_IntraPriceLinePen;
        private Pen     m_QuotePen;
        private Pen     m_CurvePen;
        private Pen     m_HorzVolumePen;
        private Brush   m_QuoteBrushDark;
        private Brush   m_QuoteBrushLight;
        private Pen     m_VWapPen;
        private Pen     m_RSIPen;
        private Pen     m_MacdHPen;
        private Pen     m_MacdLPen;
        private Pen     m_GridPen;
        private Pen     m_SeparatorPen;

        private enum TimeDrawType
        {
            TimeLabelText  = 0x1,
            QuoteTimeLine  = 0x2,
            VolumeTimeLine = 0x4
        }

        internal const int Bollinger_SampleSize = 20;

        private Rectangle m_ChartRectangle;
        private Rectangle m_RectTop    = new Rectangle();
        private Rectangle m_RectTime   = new Rectangle();
        private Rectangle m_RectPriceL = new Rectangle();
        private Rectangle m_RectPriceR = new Rectangle();
        private Rectangle m_RectVolumeL = new Rectangle();
        private Rectangle m_RectVolumeR = new Rectangle();
        private Rectangle m_RectVolume = new Rectangle();
        private Rectangle m_RectMACD   = new Rectangle();
        private Rectangle m_RectRSI    = new Rectangle();
        private Rectangle m_RectQuote  = new Rectangle();
        private Rectangle m_RectBottom = new Rectangle();

        #region Security Data Handling

        public void SetSecurityInfo(SecurityInfo secInfo) => m_SecurityInfo = secInfo;

        public SecurityInfo Security => m_SecurityInfo;

        public void SetIntraPriceLevel(TimeFrame Freq, float Lb, float Ub)
        {
            if (Lb < Ub)
            {
                if (Freq == TimeFrame.Min10)
                    m_10mPriceLevels = Fibonacci.GetValues(Lb, Ub);
                else if (Freq == TimeFrame.Hour)
                    m_60mPriceLevels = Fibonacci.GetValues(Lb, Ub);
            }
            else
            {
                m_10mPriceLevels = null;
                m_60mPriceLevels = null;
            }
        }

        public void SetQuotes(QuoteSeries quotes, bool ResetRequired)
        {
            var LastQuote = quotes.Last;
            if (LastQuote.A is null)
            {
                m_BbLB = 0f;
                m_BbUb = 0f;
            }
            else
            {
                m_BbLB = LastQuote.A.BbLB;
                m_BbUb = LastQuote.A.BbUB;
            }
            m_Quotes = quotes;

            const int MaxLines = 100;
            m_QuotesPerTimeLine = (int)(m_Quotes.Count / (long)Math.Round(MaxLines / 2d));
            if (m_QuotesPerTimeLine == 0) m_QuotesPerTimeLine = 1;

            if (ResetRequired)
            {
                _setVolumeInterval();
                _setDefQuoteAxis();
            }
        }

        public QuoteSeries Quotes       => m_Quotes;
        public bool HasValidQuotes()    => m_Quotes is not null && m_Quotes.Count > 0;

        public SortedList PriceLevels
        {
            get => m_PriceLevels;
            set => m_PriceLevels = value;
        }

        public void SetVWap(float VWap, long AvgVolume)
        {
            m_VWap = VWap;
            if (AvgVolume > 0L) m_AvgVolume = AvgVolume;
        }

        public bool ShowVWap      { get => m_ShowVWap;       set => m_ShowVWap = value; }
        public bool Show60mLevels { get => m_60mShowLevels;  set => m_60mShowLevels = value; }
        public bool Show10mLevels { get => m_10mShowLevels;  set => m_10mShowLevels = value; }
        public ShadingMethod Shading { get => m_ShowShading; set => m_ShowShading = value; }

        #endregion

        #region Layout Rectangles

        public Rectangle PriceRightPanel => m_RectPriceR;
        public Rectangle PriceLeftPanel  => m_RectPriceL;
        public Rectangle TimePanel       => m_RectTime;
        public Rectangle VolumePanel     => m_RectVolume;
        public Rectangle RSIPanel        => m_RectRSI;
        public Rectangle MACDPanel       => m_RectMACD;
        public Rectangle QuotePanel      => m_RectQuote;

        #endregion

        #region Layout Management

        internal void SetPriceRange(float MinPrice, float MaxPrice)
        {
            m_ChartMinPrice = MinPrice;
            m_ChartMaxPrice = MaxPrice;
            _setQuoteInterval(MinPrice, MaxPrice);
        }

        public void ResizePriceAxis(float factor)
        {
            if (m_ChartMinPrice < m_QuoteInterval * factor) return;
            SetPriceRange(m_ChartMinPrice - m_QuoteInterval * factor, m_ChartMaxPrice + m_QuoteInterval * factor);
        }

        public void ResizeLayout(Rectangle ChartRect, bool SimpleChart)
        {
            const short PanelR = 36;
            const short PanelL = 32;
            const short PanelM = 16;
            const short PanelT = 16;
            const short PanelB = 16;
            const int Chart_MinSize = 8;
            const int Chart_Ratio   = 4;

            m_ChartRectangle = ChartRect;

            float ChartWidth, ChartHeight, QuoteHeight, VolumeHeight, MacdHeight, RsiHeight;

            if (SimpleChart)
            {
                ChartWidth  = ChartRect.Width - PanelL - PanelR;
                QuoteHeight = ChartRect.Height - PanelT - PanelM - PanelB;
                MGraphics.SetRectangle(ref m_RectQuote,  PanelL, PanelT, ChartWidth, QuoteHeight);
                MGraphics.SetRectangle(ref m_RectTime,   PanelL, PanelT + QuoteHeight, ChartWidth, PanelM);
                MGraphics.SetRectangle(ref m_RectPriceL, 0f, 0f, PanelL, ChartRect.Height);
                MGraphics.SetRectangle(ref m_RectPriceR, ChartRect.Width - PanelR, 0f, PanelR, ChartRect.Height);
                MGraphics.SetRectangle(ref m_RectBottom, PanelL, PanelT + QuoteHeight + PanelM, ChartWidth, PanelB);
            }
            else
            {
                ChartWidth  = Math.Max(ChartRect.Width  - PanelL - PanelR, Chart_MinSize);
                ChartHeight = Math.Max(ChartRect.Height - PanelT - PanelM - PanelB, Chart_MinSize);
                QuoteHeight  = ChartHeight * Chart_Ratio / (Chart_Ratio + 3);
                VolumeHeight = ChartHeight / (Chart_Ratio + 3);
                MacdHeight   = ChartHeight / (Chart_Ratio + 3);
                RsiHeight    = ChartHeight / (Chart_Ratio + 3);

                MGraphics.SetRectangle(ref m_RectPriceL, 0f, 0f, PanelL, ChartRect.Height);
                MGraphics.SetRectangle(ref m_RectPriceR, PanelL + ChartWidth, 0f, PanelR, ChartRect.Height);
                MGraphics.SetRectangle(ref m_RectTime,   PanelL, PanelT + QuoteHeight, ChartWidth, PanelM);
                MGraphics.SetRectangle(ref m_RectQuote,  PanelL, PanelT, ChartWidth, QuoteHeight);
                MGraphics.SetRectangle(ref m_RectMACD,   PanelL, QuoteHeight + PanelM + PanelT, ChartWidth, MacdHeight);
                MGraphics.SetRectangle(ref m_RectRSI,    PanelL, QuoteHeight + PanelM + PanelT + MacdHeight, ChartWidth, RsiHeight);
                MGraphics.SetRectangle(ref m_RectVolume, PanelL, QuoteHeight + PanelM + PanelT + MacdHeight + RsiHeight, ChartWidth, VolumeHeight);
                MGraphics.SetRectangle(ref m_RectBottom, PanelL, QuoteHeight + PanelM + PanelT + PanelB, ChartWidth, PanelB);

                var FibRect = m_RectQuote;
                FibRect.Inflate(-Chart_HorzMargin, -Chart_VertMargin);
                m_FibLines?.SetRectangle(FibRect);
                m_DeltaRuler?.SetRectangle(FibRect);
            }
            MGraphics.SetRectangle(ref m_RectTop, PanelL, 0f, ChartWidth, PanelT);
        }

        private void _setDrawingParams()
        {
            int Count = m_Quotes.Count;
            if (Count == 0) return;

            m_QuoteBarWidth = m_QuoteStyle == QuoteStyle.Bar
                ? (float)(m_RectQuote.Width / (double)(3 * Count))
                : (float)(m_RectQuote.Width / (2.5d * Count));

            if (m_QuoteBarWidth < 1f || m_TimeMode == TimeMode.Tick)
                m_QuoteBarWidth = 1f;
        }

        private void _setQuoteInterval(float MinQuote, float MaxQuote)
        {
            float[] SnagPoints = { 0.01f, 0.02f, 0.05f, 0.1f, 0.2f, 0.5f, 1f, 2f, 5f,
                                   10f, 20f, 50f, 100f, 200f, 500f, 1000f, 10000f };
            float quote   = (MaxQuote - MinQuote) / 5f;
            float minDiff = SnagPoints[^1] * 2f;
            foreach (float sp in SnagPoints)
            {
                float diff = Math.Abs(quote - sp);
                if (diff < minDiff) { minDiff = diff; m_QuoteInterval = sp; }
            }
        }

        private void _setVolumeInterval()
        {
            int[] SnagPoints = { 1, 10, 50, 100, 200, 500, 1000, 2000, 5000, 10000,
                                 20000, 50000, 100000, 200000, 500000, 1000000, 2000000,
                                 5000000, 10000000, 20000000, 50000000, 100000000 };
            long volume  = (m_Quotes.Statistics.MaxVolume - m_Quotes.Statistics.MinVolume) / 3;
            long minDiff = (long)SnagPoints[^1] * 2;
            foreach (int sp in SnagPoints)
            {
                long diff = Math.Abs(volume - sp);
                if (diff < minDiff) { minDiff = diff; m_VolumeInterval = sp; }
            }
            if (m_VolumeInterval == 0) m_VolumeInterval = SnagPoints[^1];
        }

        private void _setDefQuoteAxis()
        {
            _setQuoteInterval(m_Quotes.Statistics.MinQuote, m_Quotes.Statistics.MaxQuote);

            int K = (int)(m_Quotes.Statistics.MaxQuote / m_QuoteInterval);
            m_ChartMaxPrice = m_QuoteInterval * K;
            if (m_Quotes.Statistics.MaxQuote > m_ChartMaxPrice) m_ChartMaxPrice = m_QuoteInterval * (K + 1);

            K = (int)(m_Quotes.Statistics.MinQuote / m_QuoteInterval);
            m_ChartMinPrice = m_QuoteInterval * K;
            if (m_Quotes.Statistics.MinQuote < m_ChartMinPrice) m_ChartMinPrice = m_QuoteInterval * (K - 1);
        }

        #endregion

        public DeltaRuler Delta => m_DeltaRuler;

        #region Fibonacci Tool

        public FibonacciLines FibLines => m_FibLines;

        public float CalcMouseLocation(ref float X, ref float Y, ref int index, bool TestClose, bool HitQuoteOnly)
        {
            index = HitQuoteIndex(X);
            if (index < 0) return 0f;

            float TimeX = _mapTime(index);
            var Q = m_Quotes[index];

            float MinY   = _mapPrice(Q.L);
            float MaxY   = _mapPrice(Q.H);
            float CloseY = _mapPrice(Q.C);
            X = TimeX;

            float dMinY  = Math.Abs(Y - MinY);
            float dMaxY  = Math.Abs(Y - MaxY);
            float dClose = Math.Abs(Y - CloseY);

            float RetY, RetV, distance;
            if (TestClose && dClose < dMaxY && dClose < dMinY)
                { RetY = CloseY; RetV = Q.C;  distance = dClose; }
            else if (dMinY < dMaxY)
                { RetY = MinY;   RetV = Q.L;  distance = dMinY; }
            else
                { RetY = MaxY;   RetV = Q.H;  distance = dMaxY; }

            if (HitQuoteOnly || distance < 10f)
                Y = RetY;
            else
                RetV = Q.H - (Y - MaxY) * (Q.H - Q.L) / (MinY - MaxY);

            return RetV;
        }

        #endregion

        #region Mapping XY and Quote

        private float _mapPrice(float Price) =>
            m_RectQuote.Height - (m_RectQuote.Height - 2 * Chart_VertMargin) * (Price - MinPrice) / (MaxPrice - MinPrice) - Chart_VertMargin + m_RectQuote.Top;

        private float _mapVolume(long Vol) =>
            m_RectVolume.Height - (Vol - (float)_MinVolume) * (m_RectVolume.Height - 2 * Chart_VertMargin) / (_MaxVolume - _MinVolume) - Chart_VertMargin + m_RectVolume.Top;

        private float _mapMACD(float macd)
        {
            float scale = MACDScale;
            return m_RectMACD.Height - (macd + scale) * (m_RectMACD.Height - 2 * Chart_VertMargin) / (2f * scale) - Chart_VertMargin + m_RectMACD.Top;
        }

        private float _mapRSI(float rsi) =>
            m_RectRSI.Height - rsi * (m_RectRSI.Height - 2 * Chart_VertMargin) / 100f - Chart_VertMargin + m_RectRSI.Top;

        private float _mapTime(int Index) =>
            m_Quotes.Count == 0 ? 0f
            : (float)((m_RectQuote.Width - 2 * Chart_HorzMargin) * (0.5d + Index) / (double)m_Quotes.Count + Chart_HorzMargin + m_RectQuote.Left);

        #endregion

        #region HitTest

        public int HitQuoteIndex(float X)
        {
            if (m_Quotes is null || m_Quotes.Count == 0) return -1;

            float QuoteTime = (float)((double)((X - Chart_HorzMargin - m_RectQuote.Left) * m_Quotes.Count / (m_RectQuote.Width - 2 * Chart_HorzMargin)) - 0.5d);
            if (QuoteTime < 0f || QuoteTime > m_Quotes.Count) return -1;

            float Diff = QuoteTime - MathF.Truncate(QuoteTime);
            int Index;
            if (Diff <= 0.48f)       Index = (int)MathF.Truncate(QuoteTime);
            else if (Diff >= 0.52f)  Index = (int)MathF.Truncate(QuoteTime) + 1;
            else                     return -1;

            return Math.Min(Index, m_Quotes.Count - 1);
        }

        public float HitQuotePrice(float Y, bool InChartRect)
        {
            float Ratio = InChartRect
                ? (m_RectQuote.Height - Chart_VertMargin - Y) / (m_RectQuote.Height - 2 * Chart_VertMargin)
                : 1f - (Y - m_RectTop.Height) / m_RectQuote.Height;

            return (Ratio < 0f || Ratio > 1f) ? 0f : MinPrice + (MaxPrice - MinPrice) * Ratio;
        }

        #endregion

        #region Max/Min Properties

        internal float MinPrice => m_ChartMinPrice;
        internal float MaxPrice => m_ChartMaxPrice;

        private long _MinVolume
        {
            get
            {
                long K      = m_Quotes.Statistics.MinVolume / m_VolumeInterval;
                long retVal = m_VolumeInterval * K;
                return m_Quotes.Statistics.MinVolume < retVal ? m_VolumeInterval * (K - 1L) : retVal;
            }
        }

        private long _MaxVolume
        {
            get
            {
                long K      = m_Quotes.Statistics.MaxVolume / m_VolumeInterval;
                long retVal = m_VolumeInterval * K;
                return m_Quotes.Statistics.MaxVolume > retVal ? m_VolumeInterval * (K + 1L) : retVal;
            }
        }

        private float MACDScale
        {
            get
            {
                float scale = Math.Max(Math.Abs(m_Quotes.Statistics.MaxMACD), Math.Abs(m_Quotes.Statistics.MinMACD));
                return scale < 3f
                    ? (float)(Math.Ceiling((double)(scale * 2f)) / 2d)
                    : (float)Math.Ceiling((double)scale);
            }
        }

        #endregion

        #region DateTime Separator

        private bool _isHourFirstMin(int Index) =>
            Index == 0 ? m_Quotes[0].T.Minute < 2
                       : m_Quotes[Index - 1].T.Hour != m_Quotes[Index].T.Hour;

        private bool _isDayFirstHour(int Index) =>
            Index != 0 && m_Quotes[Index - 1].T.Day != m_Quotes[Index].T.Day;

        private bool _isWeekFirstDay(int Index)
        {
            if (Index == 0) return m_Quotes[0].T.DayOfWeek == DayOfWeek.Monday;
            var d1 = m_Quotes[Index - 1].T;
            var d2 = m_Quotes[Index].T;
            return (d2 - d1).Days > 6 || d1.DayOfWeek > d2.DayOfWeek;
        }

        private bool _isMonthFirstDay(int Index) =>
            Index == 0 ? m_Quotes[0].T.Day == 1
                       : m_Quotes[Index - 1].T.Month != m_Quotes[Index].T.Month;

        private bool _isMonthTenthDay(int Index)
        {
            int d1 = m_Quotes[Index].T.Day;
            int d2 = Index + 1 < m_Quotes.Count ? m_Quotes[Index + 1].T.Day : d1 + 1;
            return (d1 <= 10 && 10 < d2) || (d1 <= 20 && 20 < d2);
        }

        private bool _isMonthHalfDay(int Index)
        {
            int d1 = m_Quotes[Index].T.Day;
            int d2 = Index + 1 < m_Quotes.Count ? m_Quotes[Index + 1].T.Day : d1 + 1;
            return d1 <= 15 && 15 < d2 && 15 - d1 <= d2 - 15;
        }

        private bool _isYearFirstDay(int Index) =>
            Index == 0 ? m_Quotes[0].T.Month == 1 && m_Quotes[0].T.Day < 5
                       : m_Quotes[Index - 1].T.Year < m_Quotes[Index].T.Year;

        private bool _isQuarterFirstDay(int Index) =>
            Index == 0 ? m_Quotes[0].T.Month < 4
                       : m_Quotes[Index - 1].T.AddDays(100d) > m_Quotes[Index].T;

        private bool _isSeparator(int Index)
        {
            switch ((TimeFrame)m_TimeFrame)
            {
                case TimeFrame.Tick:
                    return _isHourFirstMin(Index);
                case TimeFrame.Min1:
                case TimeFrame.Min2:
                case TimeFrame.Min5:
                    return _isDayFirstHour(Index);
                case TimeFrame.Min10:
                case TimeFrame.Min15:
                case TimeFrame.Hour:
                    return _isWeekFirstDay(Index);
                case TimeFrame.Day:
                    return m_Quotes.Count <= 20  ? _isWeekFirstDay(Index)
                         : m_Quotes.Count <= 200 ? _isMonthFirstDay(Index)
                         : _isYearFirstDay(Index);
                case (TimeFrame)5:
                case TimeFrame.Week:
                    return _isQuarterFirstDay(Index);
                case (TimeFrame)20:
                case (TimeFrame)21:
                case TimeFrame.Month:
                case (TimeFrame)62:
                case (TimeFrame)63:
                case TimeFrame.Quarter:
                    return _isYearFirstDay(Index);
                default:
                    return false;
            }
        }

        #endregion

        #region Chart Text Labeling

        private string _getPriceLabel(float Price, float Increment) =>
            Increment < 0.1f ? $"{Price:#.00}"
          : Increment < 1f   ? $"{Price:#.0}"
          : Price.ToString();

        private string _getTimeLabel(short Index)
        {
            var LabelTime = m_Quotes[Index].T;
            if (Index == m_Quotes.Count - 1) return (LabelTime.Hour + 1).ToString();

            if (!_isHourFirstMin(Index)) return "";

            if (_isDayFirstHour(Index))
                return _isWeekFirstDay(Index) ? $"{LabelTime:dd}" : $"{LabelTime:ddd}".Substring(0, 1);

            int hour = LabelTime.Hour;
            switch ((TimeFrame)m_TimeFrame)
            {
                case TimeFrame.Min1:
                    if (m_Quotes.Count < 2000) return $"{LabelTime:%H}";
                    if (m_Quotes.Count < 4000 && (hour == 12 || hour == 14)) return $"{LabelTime:%H}";
                    if (hour == 12) return $"{LabelTime:%H}";
                    break;
                case TimeFrame.Min2:
                    if (m_Quotes.Count < 2000 && hour % 2 == 0) return $"{LabelTime:%H}";
                    if (hour == 12) return $"{LabelTime:%H}";
                    break;
                case TimeFrame.Min5:
                    if (hour == 13) return $"{LabelTime:%H}";
                    break;
            }
            return "";
        }

        private string _formatDate(int Index)
        {
            var LabelDate = m_Quotes[Index].T;
            string Label  = "";

            if ((TimeFrame)m_TimeFrame == TimeFrame.Day)
            {
                switch (m_Quotes.Count)
                {
                    case var n when n < 20:
                        Label = _isMonthFirstDay(Index) ? _formatMonth(LabelDate).ToUpper() : $"{LabelDate:ddd}".Substring(0, 1);
                        break;
                    case var n when n < 40:
                        Label = _isMonthFirstDay(Index) ? _formatMonth(LabelDate) : LabelDate.Day.ToString();
                        break;
                    case var n when n < 125:
                        if (_isMonthFirstDay(Index))       Label = _formatMonth(LabelDate);
                        else if (_isMonthTenthDay(Index))  Label = LabelDate.Day.ToString();
                        break;
                    case var n when n < 250:
                        if (_isMonthFirstDay(Index))      Label = _formatMonth(LabelDate);
                        else if (_isMonthHalfDay(Index))  Label = LabelDate.Day.ToString();
                        break;
                    case var n when n < 600:
                        if (_isMonthFirstDay(Index)) Label = _formatMonth(LabelDate);
                        break;
                    default:
                        if (_isYearFirstDay(Index))       Label = $"{LabelDate:yyyy}";
                        else if (_isMonthFirstDay(Index) && LabelDate.Month == 7) Label = "JULY";
                        break;
                }
            }
            else if ((TimeFrame)m_TimeFrame == TimeFrame.Week || ((int)m_TimeFrame > 1 && (int)m_TimeFrame < 10))
            {
                if (_isMonthFirstDay(Index))
                {
                    if (_isYearFirstDay(Index)) Label = $"{LabelDate:yyyy}";
                    else if (m_Quotes.Count < 90)  Label = $"{LabelDate:MMM}".Substring(0, 3);
                    else if (m_Quotes.Count < 200 && LabelDate.Month == 7) Label = $"{LabelDate:MMM}".Substring(0, 1);
                }
            }
            else if ((TimeFrame)m_TimeFrame == TimeFrame.Month || ((int)m_TimeFrame >= 10 && (int)m_TimeFrame < 62))
            {
                if (_isMonthFirstDay(Index))
                {
                    if (_isYearFirstDay(Index)) Label = $"{LabelDate:yyyy}";
                    else if (m_Quotes.Count < 75  && (LabelDate.Month - 1) % 3 == 0) Label = $"{LabelDate:MMM}".Substring(0, 3);
                    else if (m_Quotes.Count < 100 && (LabelDate.Month - 1) % 3 == 0) Label = $"{LabelDate:MMM}".Substring(0, 1);
                    else if (m_Quotes.Count < 200 && LabelDate.Month == 7)            Label = $"{LabelDate:MMM}".Substring(0, 1);
                }
            }
            else if ((TimeFrame)m_TimeFrame == TimeFrame.Quarter || (int)m_TimeFrame >= 62)
            {
                if (_isQuarterFirstDay(Index) && _isYearFirstDay(Index))
                    Label = $"{LabelDate:yyyy}";
            }
            else
            {
                return "";
            }
            return Label;
        }

        private string _formatMonth(DateTime D)
        {
            string s = D.ToString("MMM");
            return s.ToUpper() == "JAN" ? D.ToString("yy") : s;
        }

        #endregion

        #region Chart Drawing

        public void Paint(Graphics g, QuoteStyle style, TimeFrameValue ts, LevelLabel labeling, TimeMode tm)
        {
            _initGraphicsObjects();
            m_QuoteStyle = style;
            m_TimeFrame  = ts;
            m_TimeMode   = tm;

            _drawShades(g, labeling);
            _drawQuoteGrid(g);
            _drawPriceLevels(g, labeling);
            _drawCurves(g);
            _drawMACD(g);
            _drawRSI(g);

            if (m_Quotes.Statistics.MaxVolume > m_Quotes.Statistics.MinVolume)
            {
                _drawVolumePrice(g);
                _drawVolumeGrid(g);
                _drawChart(g, true, true);
            }
            else
            {
                _drawChart(g, true, false);
            }

            m_FibLines.Draw(g);
            m_DeltaRuler.Draw(g);
            _drawVWapLine(g);
            _drawLabel(g, LevelLabel.PriceGrid, m_RectPriceL, MGraphics.PanelLFont, true, m_Quotes.Statistics.MaxVolume == m_Quotes.Statistics.MinVolume);
            _drawLabel(g, labeling, m_RectPriceR, MGraphics.PanelRFont, false, true);
            _drawTime(g, TimeDrawType.TimeLabelText, m_RectTime.Top, m_RectTime.Top + m_RectTime.Height);
            _drawTitle(g);
        }

        private void _initGraphicsObjects(int scale = 1)
        {
            float penWidth = m_Quotes is not null && m_Quotes.Count > 0
                ? (float)(m_RectQuote.Width / (1.5d * m_Quotes.Count))
                : 5f;
            m_MacdHPen = new Pen(MACDH_Color, penWidth);
            m_MacdLPen = new Pen(MACDL_Color, penWidth);

            if (m_Initialized) return;

            var PriceLineLight = Color.LightSkyBlue;
            var PriceLineDark  = Color.LightSeaGreen;

            m_PriceLinePens = new Pen[7];
            m_PriceLinePens[0] = new Pen(PriceLineDark,  scale * 1);
            m_PriceLinePens[1] = new Pen(PriceLineLight, scale * 2);
            m_PriceLinePens[2] = new Pen(PriceLineDark,  scale * 2);
            m_PriceLinePens[3] = new Pen(PriceLineLight, scale * 3);
            m_PriceLinePens[4] = new Pen(PriceLineDark,  scale * 3);
            m_PriceLinePens[5] = new Pen(PriceLineLight, scale * 4);
            m_PriceLinePens[6] = new Pen(PriceLineDark,  scale * 4);

            m_IntraPriceLinePen = new Pen(PriceLineDark, 2) { DashStyle = DashStyle.Dot };
            m_VWapPen           = new Pen(Color.Red, 2f)    { DashStyle = DashStyle.Dash };
            m_RSIPen            = new Pen(Color.Red, 1f);
            m_GridPen           = new Pen(Grid_Color);
            m_SeparatorPen      = new Pen(Color.Red)         { DashStyle = DashStyle.Dot };
            m_QuotePen          = new Pen(Quote_Color, 1);
            m_QuoteBrushDark    = new SolidBrush(Quote_Color);
            m_QuoteBrushLight   = new SolidBrush(Color.Snow);
            m_CurvePen          = new Pen(Color.Lime, 2f);
            m_HorzVolumePen     = new Pen(Color.Red, 4f);

            m_Initialized = true;
        }

        #endregion

        #region Drawing Helpers

        private void _ChartboxDrawRectangle(bool fill, Graphics g, object drawObject, int X, int Y, int W, int H)
        {
            if (X < m_RectQuote.Left)       { int d = m_RectQuote.Left - X; X = m_RectQuote.Left; W -= d; }
            else if (X > m_RectQuote.Right) return;
            else if (X + W > m_RectQuote.Right) W = m_RectQuote.Right - X;

            if (Y < m_RectQuote.Top)         { int d = m_RectQuote.Top - Y; Y = m_RectQuote.Top; H -= d; }
            else if (Y > m_RectQuote.Bottom) return;
            else if (Y + H > m_RectQuote.Bottom) H = m_RectQuote.Bottom - Y;

            if (fill) g.FillRectangle((Brush)drawObject, X, Y, W, H);
            else      g.DrawRectangle((Pen)drawObject,   X, Y, W, H);
        }

        private void _ChartboxDrawLine(Graphics g, Pen drawPen, int x1, int y1, int x2, int y2)
        {
            x1 = Math.Clamp(x1, m_RectQuote.Left, m_RectQuote.Right);
            x2 = Math.Clamp(x2, m_RectQuote.Left, m_RectQuote.Right);
            y1 = Math.Clamp(y1, m_RectQuote.Top,  m_RectQuote.Bottom);
            y2 = Math.Clamp(y2, m_RectQuote.Top,  m_RectQuote.Bottom);

            if (y1 == y2 && (y1 == m_RectQuote.Bottom || y2 == m_RectQuote.Top)) return;
            g.DrawLine(drawPen, x1, y1, x2, y2);
        }

        private void _drawChart(Graphics g, bool PaintQuote, bool PaintVolume)
        {
            _setDrawingParams();
            m_PrevQuote = null;
            for (int I = 0; I < m_Quotes.Count; I++)
            {
                var Quote = m_Quotes[I];
                if (PaintQuote)  _drawQuote(g, Quote);
                if (PaintVolume) _drawVolume(g, Quote);
                m_PrevQuote = Quote;
            }
        }

        private void _drawCurves(Graphics g)
        {
            var CurveDraw = new DrawBB { Bars = 20 };
            ICurveDraw IDraw = CurveDraw;
            IDraw.SetQuotes(ref m_Quotes);
            _drawCurve(g, ref IDraw);
        }

        private void _drawCurve(Graphics g, ref ICurveDraw CurveDraw)
        {
            var Y1 = new float[CurveDraw.NumLines];
            var Y2 = new float[CurveDraw.NumLines];
            try
            {
                for (int I = 1; I < m_Quotes.Count; I++)
                {
                    if (!CurveDraw.CalcY(I - 1)) continue;
                    float X1 = _mapTime(I - 1);
                    for (int K = 0; K < CurveDraw.NumLines; K++)
                        Y1[K] = _mapPrice((float)(decimal)CurveDraw.GetY(K));
                    if (!CurveDraw.CalcY(I)) continue;
                    float X2 = _mapTime(I);
                    for (int K = 0; K < CurveDraw.NumLines; K++)
                    {
                        Y2[K] = _mapPrice((float)(decimal)CurveDraw.GetY(K));
                        _ChartboxDrawLine(g, m_CurvePen, (int)Math.Round(X1), (int)Math.Round(Y1[K]), (int)Math.Round(X2), (int)Math.Round(Y2[K]));
                    }
                }
            }
            catch { }
        }

        private void _drawTitle(Graphics g)
        {
            var q = m_Quotes[m_Quotes.Count - 1];
            float Y = (float)(m_ChartRectangle.Bottom - m_RectBottom.Height / 2d);

            string title = m_LastTrend > 0f
                ? $"R: +{(m_LastUpperLevel - q.C) / q.C:0.0%} S: -{(q.C - m_LastLowerLevel) / q.C:0.0%}"
                : m_LastTrend < 0f
                    ? $"R: -{(q.C - m_LastLowerLevel) / q.C:0.0%} S: +{(m_LastUpperLevel - q.C) / q.C:0.0%}"
                    : "";

            var sz = g.MeasureString(title, MGraphics.PanelTFont);
            MGraphics.DrawText(g, title, 0, m_RectBottom.Left + m_RectBottom.Width - sz.Width, Y, MGraphics.PanelTFont, Color.Brown);

            var prevQuote = m_Quotes[m_Quotes.Count - 2];
            float percent = q.C / prevQuote.C - 1f;
            title = percent > 0f
                ? $"Last: {q.C:0.00} (+{percent:0.0%})"
                : $"Last: {q.C:0.00} ({percent:0.0%})";

            sz = g.MeasureString(title, MGraphics.PanelTFont);
            Y  = (float)(m_RectTop.Height / 2d);
            MGraphics.DrawText(g, title, 0, m_RectTop.Left + m_RectTop.Width - sz.Width, Y, MGraphics.PanelTFont, Color.Brown);
            int titleLen = (int)Math.Round(sz.Width);

            var endTime = ((dynamic)m_Quotes.Statistics).EndTime;
            title = endTime == ((DateTime)endTime).Date
                ? $"{m_Quotes[0].T:MM/dd/yy} - {endTime:MM/dd (ddd)}"
                : $"{m_Quotes[0].T:MM/dd/yy} - {endTime:MM/dd (ddd) HH:mm:ss}";
            title = $"{title}, {ChartControl.GetTimeFrameLiteral(m_TimeFrame)}";

            sz = g.MeasureString(title, MGraphics.PanelTFont);
            if (sz.Width + titleLen >= m_ChartRectangle.Width) return;
            MGraphics.DrawText(g, title, 0, m_RectTop.Left, Y, MGraphics.PanelTFont, Color.Brown);
            titleLen += (int)Math.Round(sz.Width);

            title = $"({m_SecurityInfo.Symbol}) {m_SecurityInfo.Name}";
            sz    = g.MeasureString(title, MGraphics.PanelTFont);
            if (sz.Width + titleLen < m_ChartRectangle.Width)
                MGraphics.DrawText(g, title, 0, (m_ChartRectangle.Width - sz.Width) / 2f, Y, MGraphics.PanelTFont, Color.Brown);
            else
            {
                title = $"({m_SecurityInfo.Symbol})";
                sz    = g.MeasureString(title, MGraphics.PanelTFont);
                if (sz.Width + titleLen < m_ChartRectangle.Width)
                    MGraphics.DrawText(g, title, 0, (m_ChartRectangle.Width - sz.Width) / 2f, Y, MGraphics.PanelTFont, Color.Brown);
            }
        }

        #endregion

        #region MACD Drawing

        private void _drawTimeFrame(Graphics g, Rectangle RectFrame, bool DrawSeparator, bool DrawLabel)
        {
            g.DrawRectangle(m_GridPen, RectFrame);
            float Y1 = RectFrame.Top, Y2 = RectFrame.Bottom;
            for (int I = 0; I < m_Quotes.Count; I++)
            {
                float X = _mapTime(I);
                if (DrawLabel)
                {
                    string labelText = m_TimeMode == TimeMode.Day      ? _formatDate(I)
                                     : m_TimeMode == TimeMode.Intraday ? _getTimeLabel((short)I)
                                     : null;
                    if (!string.IsNullOrEmpty(labelText))
                        _drawText(g, labelText, new Point((int)Math.Round(X), (int)Math.Round(Y1)), MGraphics.PanelMFont, StringAlignment.Center, Color.Blue, StringAlignment.Near);
                }
                else
                {
                    if (DrawSeparator && _isSeparator(I)) g.DrawLine(m_SeparatorPen, X, Y1, X, Y2);
                    else if (I % m_QuotesPerTimeLine == 0) g.DrawLine(m_GridPen, X, Y1, X, Y2);
                }
            }
        }

        private class MACDEnergy
        {
            public int   BarCount;
            public float RefHistogram;
            public float XPos;
            public float Value;
            public MACDEnergy(int n, float hist, float x, float y)
            { BarCount = n; RefHistogram = hist; XPos = x; Value = y; }
        }

        private void _drawMACD(Graphics g)
        {
            if (m_Quotes.Count <= Bollinger_SampleSize) return;

            const int MACD_Gap = 1;
            _drawTimeFrame(g, new Rectangle(m_RectMACD.Left, m_RectMACD.Top + MACD_Gap, m_RectMACD.Width, m_RectMACD.Height - 2 * MACD_Gap), false, false);

            float Zero = _mapMACD(0f);
            float scale = MACDScale;
            float resizeFactor = 1f;
            float resizeThreshold = (float)(0.5d * scale);
            if (Quotes.Statistics.MaxHistogramSize < resizeThreshold)
                resizeFactor = (int)(resizeThreshold / Quotes.Statistics.MaxHistogramSize);

            _drawText(g, $"{scale:0.0}",  new Point(m_RectMACD.Left - Chart_HorzMargin, (int)Math.Round(_mapMACD(scale))),  MGraphics.PanelLFont, StringAlignment.Far, MACDH_Color);
            _drawText(g, $"{-scale:0.0}", new Point(m_RectMACD.Left - Chart_HorzMargin, (int)Math.Round(_mapMACD(-scale))), MGraphics.PanelLFont, StringAlignment.Far, MACDL_Color);
            if (resizeFactor > 1f)
                _drawText(g, $"{resizeFactor}X", new Point(m_RectMACD.Right + Chart_HorzMargin, (int)Math.Round(Zero)), MGraphics.PanelLFont, StringAlignment.Near, Color.Red);

            var TrendEnergy = new List<MACDEnergy>();
            int barCount = 0; float barEnergy = 0f; bool signChanged = false;

            for (int i = 0; i < m_Quotes.Count; i++)
            {
                var qx1 = m_Quotes[i].A;
                if (qx1 is null) continue;
                if (i == 0) { barCount = 1; barEnergy = Math.Abs(qx1.MACDHistogram); }

                float X1 = _mapTime(i);
                float macd1   = _mapMACD(qx1.MACD);
                float signal1 = _mapMACD(qx1.MACDSignal);

                var nextQuote = i + 1 < m_Quotes.Count ? m_Quotes[i + 1] : null;
                var qx2 = nextQuote?.A;

                if (qx2 is not null)
                {
                    float X2 = _mapTime(i + 1);
                    g.DrawLine(m_RSIPen, X1, macd1,   X2, _mapMACD(qx2.MACD));
                    g.DrawLine(m_RSIPen, X1, signal1, X2, _mapMACD(qx2.MACDSignal));

                    signChanged = qx2.MACDHistogram >= 0f ^ qx1.MACDHistogram >= 0f;
                    float histSize = Math.Abs(qx2.MACDHistogram);
                    if (!signChanged) { barCount++; barEnergy += histSize; }

                    if (signChanged || i + 1 == m_Quotes.Count - 1)
                    {
                        float hortPos = i + 1 == m_Quotes.Count - 1
                            ? _mapTime((int)Math.Round(i + 1 - barCount / 2d))
                            : _mapTime((int)Math.Round(i - 1 - barCount / 2d));
                        if (barCount > 0)
                            TrendEnergy.Add(new MACDEnergy(barCount, qx1.MACDHistogram, hortPos, barEnergy));
                        barCount = 1; barEnergy = histSize; signChanged = false;
                    }
                }

                float hist = resizeFactor > 1f ? _mapMACD(qx1.MACDHistogram * resizeFactor) : _mapMACD(qx1.MACDHistogram);
                g.DrawLine(qx1.MACD > qx1.MACDSignal ? m_MacdHPen : m_MacdLPen, X1, Zero, X1, hist);
            }

            float maxEnergy = TrendEnergy.Count > 0 ? TrendEnergy.Max(e => e.Value) : 1f;
            float negTotal = 0f, posTotal = 0f;
            float maxHeight = (float)(0.6d * (m_RectMACD.Bottom - m_RectMACD.Top) / 2d);

            foreach (var energy in TrendEnergy)
            {
                float h    = (float)(Math.Sqrt(energy.Value / maxEnergy) * maxHeight);
                float xPos = energy.XPos + g.MeasureString($"{energy.Value:0.#}({energy.BarCount})", MGraphics.MACDFont).Width / 2f;
                string barText = $"{energy.Value:0.#}({energy.BarCount})";
                Brush energyBrush;
                StringAlignment barAlign;
                float vertPos;

                if (energy.RefHistogram < 0f)
                {
                    var pts = new[] {
                        new Point((int)Math.Round(xPos), (int)Math.Round(m_RectMACD.Top + MGraphics.MACDFont.Height + h)),
                        new Point((int)Math.Round(xPos - 0.57735d * h), m_RectMACD.Top + MGraphics.MACDFont.Height),
                        new Point((int)Math.Round(xPos + 0.57735d * h), m_RectMACD.Top + MGraphics.MACDFont.Height)
                    };
                    energyBrush = new SolidBrush(Color.FromArgb(210, Color.Brown));
                    barAlign = StringAlignment.Near;
                    vertPos  = m_RectMACD.Top;
                    negTotal += energy.Value;
                    g.FillPolygon(energyBrush, pts);
                }
                else
                {
                    var pts = new[] {
                        new Point((int)Math.Round(xPos), (int)Math.Round(m_RectMACD.Bottom - MGraphics.MACDFont.Height - h)),
                        new Point((int)Math.Round(xPos - 0.57735d * h), m_RectMACD.Bottom - MGraphics.MACDFont.Height),
                        new Point((int)Math.Round(xPos + 0.57735d * h), m_RectMACD.Bottom - MGraphics.MACDFont.Height)
                    };
                    energyBrush = new SolidBrush(Color.FromArgb(210, Color.LimeGreen));
                    barAlign = StringAlignment.Far;
                    vertPos  = m_RectMACD.Bottom;
                    posTotal += energy.Value;
                    g.FillPolygon(energyBrush, pts);
                }
                _drawText(g, barText, new Point((int)Math.Round(energy.XPos), (int)Math.Round(vertPos)), MGraphics.MACDFont, StringAlignment.Near, Color.Black, barAlign);
            }

            _drawText(g, $"-{negTotal:0.0}", new Point(m_RectMACD.Right + Chart_HorzMargin, (int)Math.Round(Zero - m_RectMACD.Height / 4d)), MGraphics.PanelLFont, StringAlignment.Near, Color.Brown);
            _drawText(g, $"+{posTotal:0.0}", new Point(m_RectMACD.Right + Chart_HorzMargin, (int)Math.Round(Zero + m_RectMACD.Height / 4d)), MGraphics.PanelLFont, StringAlignment.Near, Color.LimeGreen);
        }

        #endregion

        #region RSI / Volume / Quote Drawing

        private void _drawRSI(Graphics g)
        {
            const int RSI_Gap = 1;
            using var levelPen = new Pen(Grid_Color) { DashStyle = DashStyle.Dash };
            _drawTimeFrame(g, new Rectangle(m_RectRSI.Left, m_RectRSI.Top + RSI_Gap, m_RectRSI.Width, m_RectRSI.Height - 2 * RSI_Gap), false, false);

            float xmin = m_RectRSI.Left, xmax = m_RectRSI.Right;
            foreach (float lvl in new[] { 50f, 30f, 70f })
            {
                float y = _mapRSI(lvl);
                g.DrawLine(levelPen, xmin, y, xmax, y);
                if (lvl != 50f)
                    _drawText(g, ((int)lvl).ToString(), new Point(m_RectRSI.Left - Chart_HorzMargin, (int)Math.Round(y)), MGraphics.PanelLFont, StringAlignment.Far, Color.Blue);
            }

            for (int i = 0; i < m_Quotes.Count - 1; i++)
            {
                var qx1 = m_Quotes[i].A;
                var qx2 = m_Quotes[i + 1].A;
                if (qx1 is not null && qx2 is not null)
                    g.DrawLine(m_RSIPen, _mapTime(i), _mapRSI(qx1.RSI), _mapTime(i + 1), _mapRSI(qx2.RSI));
            }

            var last = m_Quotes[m_Quotes.Count - 1].A;
            if (last is not null)
            {
                float y = _mapRSI(last.RSI);
                _drawText(g, $"{last.RSI:0.00}", new Point(m_RectRSI.Right + Chart_HorzMargin, (int)Math.Round(y)), MGraphics.PanelLFont, StringAlignment.Near, Color.Red);
            }
        }

        private void _drawVolume(Graphics g, SingleQuote Quote)
        {
            float X  = _mapTime(Quote.I);
            float X1 = X - m_QuoteBarWidth / 2f;
            float Y1 = _mapVolume(_MinVolume);
            float Y2 = _mapVolume(Quote.V);
            var color = m_PrevQuote is null
                ? (Quote.O <= Quote.C ? Color.Black : Color.Red)
                : (m_PrevQuote.C <= Quote.C ? Color.Black : Color.Red);
            using var brush = new SolidBrush(color);
            g.FillRectangle(brush, X1, Y2, m_QuoteBarWidth, Y1 - Y2);
        }

        private void _drawVolumeGrid(Graphics g)
        {
            float X1 = m_RectVolume.Left + Chart_HorzMargin;
            float X2 = m_RectVolume.Left + m_RectVolume.Width - Chart_HorzMargin;
            float Y1 = m_RectVolume.Top  + Chart_HorzMargin;
            float Y2 = m_RectVolume.Top  + m_RectVolume.Height - Chart_HorzMargin;

            using var TPen = new Pen(Grid_Color);
            g.DrawRectangle(m_GridPen, X1, Y1, X2 - X1, Y2 - Y1);
            TPen.DashStyle = DashStyle.Dot;
            for (long V = _MinVolume; V < _MaxVolume; V = (long)Math.Round(V + (float)m_VolumeInterval))
                g.DrawLine(TPen, X1, _mapVolume(V), X2, _mapVolume(V));

            _drawTime(g, TimeDrawType.VolumeTimeLine, Y1, Y2);
        }

        private void _drawVolumeHorz(Graphics g, float Price, float Vol)
        {
            float X = _mapTime(0);
            float Y = _mapPrice(Price);
            float W = m_RectQuote.Width * Vol * 18f / m_Quotes.Count;
            _ChartboxDrawLine(g, m_HorzVolumePen, (int)Math.Round(X), (int)Math.Round(Y), (int)Math.Round(X + W), (int)Math.Round(Y));
        }

        private void _drawVolumePrice(Graphics g)
        {
            float MaxQ = m_Quotes.Statistics.MaxQuote;
            float MinQ = m_Quotes.Statistics.MinQuote;
            int Legs   = (int)Math.Round(((MaxQ - MinQ) * 100f + 1f) / 25f + 1f);
            int Count  = (int)Math.Round(((MaxQ - MinQ) * 100f + 1f) / Legs + 1f);
            var Price  = new float[Count + 1];
            var volume = new float[Count + 1];
            float MaxVol = 0f;

            for (int i = 0; i < m_Quotes.Count; i++)
            {
                var Quote = m_Quotes[i];
                if (Quote.V > 0L && Quote.C <= MaxQ && Quote.C >= MinQ)
                {
                    int Offset = (int)Math.Round(((Quote.C - MinQ) * 100f + 1f) / Legs);
                    Price[Offset]  += Quote.C * Quote.V;
                    volume[Offset] += Quote.V;
                    if (volume[Offset] > MaxVol) MaxVol = volume[Offset];
                }
            }
            if (MaxVol == 0f) return;
            for (int i = 0; i <= Count; i++)
            {
                if (volume[i] > 0f)
                {
                    Price[i] /= volume[i];
                    _drawVolumeHorz(g, Price[i], volume[i] / MaxVol);
                }
            }
        }

        private void _drawQuote(Graphics g, SingleQuote Quote)
        {
            float X  = _mapTime(Quote.I);
            float X1 = X - m_QuoteBarWidth / 2f;
            float X2 = X + m_QuoteBarWidth / 2f;
            float Y, Y1, Y2;

            switch (m_QuoteStyle)
            {
                case QuoteStyle.Cross:
                    Y = _mapPrice(Quote.C);
                    _ChartboxDrawLine(g, m_QuotePen, (int)Math.Round(X1), (int)Math.Round(Y + m_QuoteBarWidth / 2f), (int)Math.Round(X2), (int)Math.Round(Y - m_QuoteBarWidth / 2f));
                    _ChartboxDrawLine(g, m_QuotePen, (int)Math.Round(X1), (int)Math.Round(Y - m_QuoteBarWidth / 2f), (int)Math.Round(X2), (int)Math.Round(Y + m_QuoteBarWidth / 2f));
                    break;
                case QuoteStyle.Line:
                    if (m_PrevQuote is not null)
                        _ChartboxDrawLine(g, m_QuotePen, (int)Math.Round(_mapTime(m_PrevQuote.I)), (int)Math.Round(_mapPrice(m_PrevQuote.C)), (int)Math.Round(_mapTime(Quote.I)), (int)Math.Round(_mapPrice(Quote.C)));
                    break;
                case QuoteStyle.CandleStick:
                    Y1 = _mapPrice(Quote.O); Y2 = _mapPrice(Quote.C);
                    _ChartboxDrawLine(g, m_QuotePen, (int)Math.Round(X), (int)Math.Round(_mapPrice(Quote.L)), (int)Math.Round(X), (int)Math.Round(Y1));
                    _ChartboxDrawLine(g, m_QuotePen, (int)Math.Round(X), (int)Math.Round(_mapPrice(Quote.H)), (int)Math.Round(X), (int)Math.Round(Y2));
                    if (Quote.O > Quote.C)
                        _ChartboxDrawRectangle(true,  g, m_QuoteBrushDark,  (int)Math.Round(X1), (int)Math.Round(Y1), (int)Math.Round(m_QuoteBarWidth), (int)Math.Round(Y2 - Y1));
                    else if (Quote.O < Quote.C)
                    {
                        _ChartboxDrawRectangle(true,  g, m_QuoteBrushLight, (int)Math.Round(X1), (int)Math.Round(Y2), (int)Math.Round(m_QuoteBarWidth), (int)Math.Round(Y1 - Y2));
                        _ChartboxDrawRectangle(false, g, m_QuotePen,        (int)Math.Round(X1), (int)Math.Round(Y2), (int)Math.Round(m_QuoteBarWidth), (int)Math.Round(Y1 - Y2));
                    }
                    else
                        _ChartboxDrawLine(g, m_QuotePen, (int)Math.Round(X1), (int)Math.Round(Y1), (int)Math.Round(X1 + m_QuoteBarWidth), (int)Math.Round(Y2));
                    break;
                case QuoteStyle.Bar:
                    Y1 = _mapPrice(Quote.O); Y2 = _mapPrice(Quote.C);
                    _ChartboxDrawLine(g, m_QuotePen, (int)Math.Round(X - 1.5d * m_QuoteBarWidth), (int)Math.Round(Y1), (int)Math.Round(X), (int)Math.Round(Y1));
                    _ChartboxDrawLine(g, m_QuotePen, (int)Math.Round(X), (int)Math.Round(Y2), (int)Math.Round(X + 1.5d * m_QuoteBarWidth), (int)Math.Round(Y2));
                    Y1 = _mapPrice(Quote.H); Y2 = _mapPrice(Quote.L);
                    _ChartboxDrawRectangle(false, g, m_QuotePen,       (int)Math.Round(X1), (int)Math.Round(Y1), (int)Math.Round(m_QuoteBarWidth), (int)Math.Round(Y2 - Y1));
                    _ChartboxDrawRectangle(true,  g, m_QuoteBrushDark, (int)Math.Round(X1), (int)Math.Round(Y1), (int)Math.Round(m_QuoteBarWidth), (int)Math.Round(Y2 - Y1));
                    break;
            }
        }

        #endregion

        #region Shading / Grid / Time / Price Level / VWap / Label

        private void _drawShades(Graphics g, LevelLabel labeling)
        {
            if (m_ShowShading == ShadingMethod.None || labeling == LevelLabel.Bands || labeling == LevelLabel.PriceGrid || m_PriceLevels is null) return;

            float x1 = m_RectQuote.Left + 2;
            float y1 = 0f;
            int index = -1, indexNext = 0, shadeId = 0;

            if (m_ShowShading == ShadingMethod.Increasing)
            {
                foreach (float p in m_PriceLevels.Keys)
                {
                    if (m_Quotes.Statistics.MinQuote <= p) { y1 = _mapPrice(p); index = m_PriceLevels.IndexOfKey(p); break; }
                }
            }
            else
            {
                float maxP = float.MinValue;
                foreach (float p in m_PriceLevels.Keys)
                {
                    if (m_Quotes.Statistics.MaxQuote > p && p > maxP) { maxP = p; y1 = _mapPrice(p); index = m_PriceLevels.IndexOfKey(p); }
                }
            }
            if (index < 0) return;

            int step = m_ShowShading == ShadingMethod.Increasing ? 3 : -3;
            while (index >= 0 && index < m_PriceLevels.Count)
            {
                indexNext = index + step;
                if (indexNext < 0 || indexNext >= m_PriceLevels.Count) break;
                float p = (float)m_PriceLevels.GetKeyList()[indexNext];
                if (m_ShowShading == ShadingMethod.Increasing && p > m_Quotes.Statistics.MaxQuote) break;
                if (m_ShowShading == ShadingMethod.Decreasing && p < m_Quotes.Statistics.MinQuote) break;
                float y2 = _mapPrice(p);
                Brush br = shadeId % 2 == 0 ? Brushes.Lavender : Brushes.PapayaWhip;
                if (m_ShowShading == ShadingMethod.Increasing) g.FillRectangle(br, x1, y2, m_RectQuote.Width - 2, y1 - y2);
                else                                           g.FillRectangle(br, x1, y1, m_RectQuote.Width - 2, y2 - y1);
                y1 = y2; index = indexNext; shadeId++;
            }
        }

        private void _drawQuoteGrid(Graphics g)
        {
            float X1 = m_RectQuote.Left + Chart_HorzMargin;
            float X2 = m_RectQuote.Left + m_RectQuote.Width - Chart_HorzMargin;
            float Y1 = m_RectQuote.Top  + Chart_HorzMargin;
            float Y2 = m_RectQuote.Top  + m_RectQuote.Height - Chart_HorzMargin;

            using var TPen = new Pen(Grid_Color);
            TPen.DashStyle = DashStyle.Solid;
            g.DrawRectangle(TPen, X1, Y1, X2 - X1, Y2 - Y1);
            TPen.DashStyle = DashStyle.Dot;
            for (float Q = MinPrice; Q <= MaxPrice; Q += m_QuoteInterval)
                g.DrawLine(TPen, X1, _mapPrice(Q), X2, _mapPrice(Q));

            _drawTime(g, TimeDrawType.QuoteTimeLine, Y1, Y2);
        }

        private void _drawTime(Graphics g, TimeDrawType TimeDraw, float Y1, float Y2)
        {
            using var GridPen      = new Pen(Grid_Color);
            using var SeparatorPen = new Pen(Color.Red) { DashStyle = DashStyle.Dot };

            int LineGap = Math.Max(m_Quotes.Count / 50, 1);
            for (int I = 0; I < m_Quotes.Count; I++)
            {
                float X       = _mapTime(I);
                bool Separator = _isSeparator(I);
                bool DrawLine  = I % LineGap == 0;

                if (TimeDraw == TimeDrawType.VolumeTimeLine && DrawLine)
                    g.DrawLine(GridPen, X, Y1, X, Y2);

                if (TimeDraw == TimeDrawType.QuoteTimeLine)
                {
                    if (Separator)     g.DrawLine(SeparatorPen, X, Y1, X, Y2);
                    else if (DrawLine) g.DrawLine(GridPen, X, Y1, X, Y2);
                }

                if (TimeDraw == TimeDrawType.TimeLabelText)
                {
                    string Lbl = m_TimeMode == TimeMode.Day      ? _formatDate(I)
                               : m_TimeMode == TimeMode.Intraday ? _getTimeLabel((short)I)
                               : "";
                    if (!string.IsNullOrEmpty(Lbl))
                        MGraphics.DrawText(g, Lbl, 0, X - g.MeasureString(Lbl, MGraphics.PanelMFont).Width / 2f, (Y1 + Y2) / 2f, MGraphics.PanelMFont, Color.Blue);
                }
            }
        }

        private void _drawPriceLevels(Graphics g, LevelLabel labeling)
        {
            if (labeling == LevelLabel.Bands || labeling == LevelLabel.PriceGrid || m_PriceLevels is null) return;

            float x1 = (float)(m_RectQuote.Left + m_RectQuote.Width * 20 / (double)m_Quotes.Count);
            float x2 = m_RectQuote.Left + m_RectQuote.Width;

            foreach (float p in m_PriceLevels.Keys)
            {
                int w = (int)m_PriceLevels[p];
                if (((int)labeling > 0 && w >= (int)labeling) || ((int)labeling < 0 && w == -(int)labeling))
                    if (p <= m_ChartMaxPrice && p >= m_ChartMinPrice)
                        g.DrawLine(m_PriceLinePens[w - 1], x1, _mapPrice(p), x2, _mapPrice(p));
            }

            if (m_60mShowLevels && m_60mPriceLevels is not null)
                foreach (float p in m_60mPriceLevels)
                    if (p <= m_ChartMaxPrice && p >= m_ChartMinPrice)
                        g.DrawLine(m_IntraPriceLinePen, x1, _mapPrice(p), x2, _mapPrice(p));

            if (m_10mShowLevels && m_10mPriceLevels is not null)
                foreach (float p in m_10mPriceLevels)
                    if (p <= m_ChartMaxPrice && p >= m_ChartMinPrice)
                        g.DrawLine(m_IntraPriceLinePen, x1, _mapPrice(p), x2, _mapPrice(p));
        }

        private void _drawVWapLine(Graphics g)
        {
            if (m_VWap <= 0f || !m_ShowVWap) return;
            float x1 = (float)(m_RectQuote.Left + m_RectQuote.Width * 20 / (double)m_Quotes.Count);
            float x2 = m_RectQuote.Left + m_RectQuote.Width;
            float y  = _mapPrice(m_VWap);
            g.DrawLine(m_VWapPen, x1, y, x2, y);
            if (m_AvgVolume > 0L)
            {
                long v = m_Quotes.IntradayVolume;
                if (v == 0L)
                    v = m_Quotes.SubQuote(m_Quotes.Statistics.MaxTime.Date, m_Quotes.Statistics.MaxTime.Date.AddDays(1).Date).V;
                string voltext = $"VWAP={m_VWap:0.00} Vol%={v / (double)m_AvgVolume:0.0%}";
                var sz = g.MeasureString(voltext, MGraphics.PanelRFont);
                MGraphics.DrawText(g, voltext, 0, x1, (float)(y - 0.6d * sz.Height), MGraphics.PanelRFont, Color.Red);
            }
        }

        private void _drawLabel(Graphics g, LevelLabel Labeling, Rectangle Rect, Font DrawFont, bool RightAlign, bool HideVolume = false)
        {
            float OffsetH = Rect.Left + Chart_HorzMargin;

            if (Labeling == LevelLabel.PriceGrid)
            {
                for (float Value = MinPrice; Value <= MaxPrice; Value += m_QuoteInterval)
                {
                    string Lbl = _getPriceLabel(Value, m_QuoteInterval);
                    float X = RightAlign
                        ? Rect.Left + Rect.Width - g.MeasureString(Lbl, DrawFont).Width - Chart_HorzMargin
                        : Rect.Left + Chart_HorzMargin;
                    MGraphics.DrawText(g, Lbl, 0, X, _mapPrice(Value), DrawFont, Color.Blue);
                }
            }
            else if (Labeling == LevelLabel.Bands)
            {
                float mid = (m_BbLB + m_BbUb) / 2f;
                MGraphics.DrawText(g, MGraphics.FmtQuote(m_BbLB), 0, OffsetH, _mapPrice(m_BbLB), MGraphics.PanelRFont, Color.Red);
                MGraphics.DrawText(g, MGraphics.FmtQuote(m_BbUb), 0, OffsetH, _mapPrice(m_BbUb), MGraphics.PanelRFont, Color.Red);
                MGraphics.DrawText(g, MGraphics.FmtQuote(mid),    0, OffsetH, _mapPrice(mid),    MGraphics.PanelRFont, Color.Red);
            }
            else if (m_PriceLevels is not null)
            {
                foreach (float p in m_PriceLevels.Keys)
                {
                    int w = (int)m_PriceLevels[p];
                    if (((int)Labeling > 0 && w >= (int)Labeling) || ((int)Labeling < 0 && w == -(int)Labeling))
                        if (p <= m_ChartMaxPrice && p >= m_ChartMinPrice)
                            MGraphics.DrawText(g, MGraphics.FmtQuote(p), 0, OffsetH, _mapPrice(p), MGraphics.PanelRFont, Color.Red);
                }
            }

            if (!HideVolume)
            {
                for (long vol = _MinVolume; vol <= _MaxVolume; vol += m_VolumeInterval)
                {
                    string Lbl = MGraphics.FmtVolume(vol);
                    float X = RightAlign
                        ? Rect.Left + Rect.Width - g.MeasureString(Lbl, DrawFont).Width - Chart_HorzMargin
                        : Rect.Left + Chart_HorzMargin;
                    MGraphics.DrawText(g, Lbl, 0, X, _mapVolume(vol), DrawFont, Color.Blue);
                }
            }
        }

        private void _drawText(Graphics g, string text, Point refPoint, Font fnt, StringAlignment AlignHorz, Color c, StringAlignment AlignVert = StringAlignment.Center)
        {
            var fmt = new StringFormat
            {
                FormatFlags  = StringFormatFlags.NoClip | StringFormatFlags.NoWrap,
                Alignment    = AlignHorz,
                LineAlignment = AlignVert
            };
            var sz   = g.MeasureString(text, fnt, int.MaxValue, fmt);
            int rectX = AlignHorz == StringAlignment.Far  ? (int)Math.Round(refPoint.X - sz.Width)
                      : AlignHorz == StringAlignment.Near ? refPoint.X : 0;
            int rectY = AlignVert == StringAlignment.Center ? (int)Math.Round(refPoint.Y - sz.Height / 2f)
                      : AlignVert == StringAlignment.Far    ? (int)Math.Round(refPoint.Y - sz.Height)
                      : refPoint.Y;
            g.DrawString(text, fnt, new SolidBrush(c), rectX, rectY);
        }

        #endregion
    }
}

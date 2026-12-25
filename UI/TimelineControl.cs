
using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace UI
{
    public enum TimelineTheme { Dark, Light }

    internal static class TlColors
    {
        internal static readonly Color[] Background   = { Color.FromArgb(13, 22, 37),   Color.White };
        internal static readonly Color[] TrackBg      = { Color.FromArgb(17, 29, 46),   Color.FromArgb(235, 240, 245) };
        internal static readonly Color[] TrackBorder  = { Color.FromArgb(28, 50, 79),   Color.FromArgb(180, 195, 210) };
        internal static readonly Color[] TrackDash    = { Color.FromArgb(28, 52, 82),   Color.FromArgb(180, 195, 210) };
        internal static readonly Color[] WindowBg     = { Color.FromArgb(22, 45, 74),   Color.FromArgb(210, 228, 248) };
        internal static readonly Color[] WindowBorder = { Color.FromArgb(56, 119, 184), Color.FromArgb(70, 130, 200) };
        internal static readonly Color[] LabelText    = { Color.FromArgb(95, 164, 230), Color.FromArgb(30, 90, 160) };
        internal static readonly Color[] DragBg       = { Color.FromArgb(34, 66, 104),  Color.FromArgb(190, 215, 240) };
        internal static readonly Color[] DragBorder   = { Color.FromArgb(63, 121, 182), Color.FromArgb(70, 130, 200) };
        internal static readonly Color[] DragLabel    = { Color.FromArgb(109, 177, 255),Color.FromArgb(30, 90, 160) };
        internal static readonly Color[] ThumbBg      = { Color.FromArgb(61, 116, 173), Color.FromArgb(100, 150, 210) };
        internal static readonly Color[] ThumbBorder  = { Color.FromArgb(109, 177, 255),Color.FromArgb(50, 110, 180) };
        internal static readonly Color[] ThumbGrip    = { Color.White,                  Color.White };
    }

    [ToolboxItem(true)]
    [DefaultEvent("RangeChanged")]
    public partial class TimelineRangeControl : UserControl
    {
        private TimelineTheme _theme = TimelineTheme.Dark;

        [Category("Timeline")]
        [DefaultValue(TimelineTheme.Dark)]
        public TimelineTheme Theme
        {
            get => _theme;
            set
            {
                _theme = value;
                BackColor = TlColors.Background[(int)value];
                if (dtpStart != null) dtpStart.Theme = value;
                if (dtpEnd   != null) dtpEnd.Theme   = value;
                Invalidate();
            }
        }

        private int T => (int)_theme;

        private DateTime _minDate = new DateTime(2025, 1, 1);
        private DateTime _maxDate = new DateTime(2025, 12, 31);
        private DateTime _startDate = new DateTime(2025, 3, 12);
        private DateTime _endDate = new DateTime(2025, 8, 18);

        [Category("Timeline")]
        [DefaultValue(typeof(DateTime), "2025-01-01")]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public DateTime MinDate
        {
            get => _minDate;
            set { _minDate = value; ConstrainDates(); UpdateDateTimePickerBounds(); Invalidate(); }
        }

        [Category("Timeline")]
        [DefaultValue(typeof(DateTime), "2025-12-31")]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public DateTime MaxDate
        {
            get => _maxDate;
            set { _maxDate = value; ConstrainDates(); UpdateDateTimePickerBounds(); Invalidate(); }
        }

        [Category("Timeline")]
        [DefaultValue(typeof(DateTime), "2025-03-12")]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public DateTime StartDate
        {
            get => _startDate;
            set { _startDate = value; ConstrainDates(); UpdatePickerValues(); Invalidate(); OnRangeChanged(); }
        }

        [Category("Timeline")]
        [DefaultValue(typeof(DateTime), "2025-08-18")]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public DateTime EndDate
        {
            get => _endDate;
            set { _endDate = value; ConstrainDates(); UpdatePickerValues(); Invalidate(); OnRangeChanged(); }
        }

        public event EventHandler RangeChanged;

        private ColorDatePicker dtpStart;
        private ColorDatePicker dtpEnd;

        private enum DragState { None, LeftThumb, RightThumb, CenterWindow }
        private DragState _dragState = DragState.None;
        private Point _lastMousePos;
        private TimeSpan _dragDuration;
        private DateTime _dragInitialStart;

        private Rectangle _trackRect;
        private RectangleF _selectedWindowRect;
        private RectangleF _leftThumbRect;
        private RectangleF _rightThumbRect;
        private RectangleF _centerDragRect;

        private int TrackHeight => Height - 2 * TrackMargin;
        private int TrackY => TrackMargin;
        private int ThumbWidth => Math.Max(10, TrackHeight / 5);
        private int CenterDragWidth => Math.Max(50, TrackHeight * 4 / 3);
        private int CenterDragHeight => Math.Max(16, TrackHeight / 3);
        private const int ThumbHeight = 0;
        private const int TrackMargin = 8;

        public TimelineRangeControl()
        {
            InitializeComponent();
            DoubleBuffered = true;
            BackColor = TlColors.Background[(int)_theme];
            MinimumSize = new Size(300, 40);
            Height = 80;

            InitializeControls();
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();
            this.Name = "TimelineRangeControl";
            this.Size = new Size(600, 80);
            this.ResumeLayout(false);
        }

        private void InitializeControls()
        {
            dtpStart = new ColorDatePicker { Font = new Font("Segoe UI", 9F, FontStyle.Bold), Theme = _theme };
            dtpStart.ValueChanged += DtpStart_ValueChanged;
            Controls.Add(dtpStart);

            dtpEnd = new ColorDatePicker { Font = new Font("Segoe UI", 9F, FontStyle.Bold), Theme = _theme };
            dtpEnd.ValueChanged += DtpEnd_ValueChanged;
            Controls.Add(dtpEnd);

            UpdateDateTimePickerBounds();
            UpdatePickerValues();
        }

        private void UpdateDateTimePickerBounds()
        {
            if (dtpStart == null || dtpEnd == null) return;
            dtpStart.MaxDate = dtpEnd.Value.AddDays(-1) >= dtpStart.MinDate
                ? dtpEnd.Value.AddDays(-1) : dtpStart.MinDate;
            dtpEnd.MinDate = dtpStart.Value.AddDays(1) <= dtpEnd.MaxDate
                ? dtpStart.Value.AddDays(1) : dtpEnd.MaxDate;
        }

        private void UpdatePickerValues()
        {
            if (dtpStart == null || dtpEnd == null) return;
            dtpStart.Value = _minDate;
            dtpEnd.Value = _maxDate;
            UpdateDateTimePickerBounds();
        }

        private void ConstrainDates()
        {
            if (_startDate < _minDate) _startDate = _minDate;
            if (_endDate > _maxDate) _endDate = _maxDate;
            if (_startDate > _endDate) _startDate = _endDate;
        }

        protected override void OnLayout(LayoutEventArgs e)
        {
            base.OnLayout(e);
            if (dtpStart == null || dtpEnd == null) return;

            dtpStart.Size = new Size(dtpStart.Width, TrackHeight);
            dtpEnd.Size = new Size(dtpEnd.Width, TrackHeight);

            dtpStart.Location = new Point(TrackMargin, TrackY);
            dtpEnd.Location = new Point(Width - dtpEnd.Width - TrackMargin, TrackY);

            int trackLeft = dtpStart.Right + 8;
            int trackRight = dtpEnd.Left - 8;
            _trackRect = new Rectangle(trackLeft, TrackY, Math.Max(100, trackRight - trackLeft), TrackHeight);
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            Invalidate();
        }

        private double DateToX(DateTime date)
        {
            double totalMs = (_maxDate - _minDate).TotalMilliseconds;
            if (totalMs <= 0) return _trackRect.Left;
            return _trackRect.Left + ((date - _minDate).TotalMilliseconds / totalMs) * _trackRect.Width;
        }

        private DateTime XToDate(double x)
        {
            double pct = Math.Clamp((x - _trackRect.Left) / _trackRect.Width, 0.0, 1.0);
            return _minDate.AddMilliseconds(pct * (_maxDate - _minDate).TotalMilliseconds).Date;
        }

        private void RecalculateGeometry()
        {
            double xLeft = DateToX(_startDate);
            double xRight = DateToX(_endDate);
            int th = TrackHeight, tw = ThumbWidth, cdw = CenterDragWidth, cdh = CenterDragHeight;

            _selectedWindowRect = new RectangleF((float)xLeft, TrackY, (float)(xRight - xLeft), th);
            _leftThumbRect      = new RectangleF((float)(xLeft  - tw / 2.0), TrackY, tw, th);
            _rightThumbRect     = new RectangleF((float)(xRight - tw / 2.0), TrackY, tw, th);

            float centerDragX = (float)(xLeft + (xRight - xLeft) / 2.0 - cdw / 2.0);
            float centerDragY = TrackY + (th - cdh) / 2.0f;
            _centerDragRect = new RectangleF(centerDragX, centerDragY, cdw, cdh);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

            RecalculateGeometry();

            DrawTopLabels(g);

            // Track
            using (var trackBgBrush  = new SolidBrush(TlColors.TrackBg[T]))
            using (var trackBorderPen = new Pen(TlColors.TrackBorder[T], 1))
            using (var dashedPen      = new Pen(TlColors.TrackDash[T], 1) { DashStyle = DashStyle.Dash })
            {
                g.FillRectangle(trackBgBrush, _trackRect);
                g.DrawRectangle(trackBorderPen, _trackRect);
                int midY = _trackRect.Y + _trackRect.Height / 2;
                g.DrawLine(dashedPen, _trackRect.Left, midY, _trackRect.Right, midY);
            }

            // Selected window
            using (var winBrush    = new SolidBrush(TlColors.WindowBg[T]))
            using (var winBorderPen = new Pen(TlColors.WindowBorder[T], 1.5f))
            {
                g.FillRectangle(winBrush, _selectedWindowRect);
                g.DrawRectangle(winBorderPen, Rectangle.Round(_selectedWindowRect));
            }

            // Start/End labels
            using (var textFont  = new Font("Segoe UI", 7.5f))
            using (var textBrush = new SolidBrush(TlColors.LabelText[T]))
            {
                var sf      = new StringFormat { Alignment = StringAlignment.Near, LineAlignment = StringAlignment.Center };
                var sfRight = new StringFormat { Alignment = StringAlignment.Far,  LineAlignment = StringAlignment.Center };
                g.DrawString($"Start\n{_startDate:MMM dd, yyyy}", textFont, textBrush,
                    new RectangleF(_selectedWindowRect.X + 6, _selectedWindowRect.Y, 100, _selectedWindowRect.Height), sf);
                g.DrawString($"End\n{_endDate:MMM dd, yyyy}", textFont, textBrush,
                    new RectangleF(_selectedWindowRect.Right - 106, _selectedWindowRect.Y, 100, _selectedWindowRect.Height), sfRight);
            }

            // Center drag handle
            using (var dragBrush    = new SolidBrush(TlColors.DragBg[T]))
            using (var dragBorderPen = new Pen(TlColors.DragBorder[T], 1f))
            {
                g.FillRectangle(dragBrush, _centerDragRect);
                g.DrawRectangle(dragBorderPen, Rectangle.Round(_centerDragRect));
            }

            using (var labelFont  = new Font("Segoe UI", 7.5f))
            using (var labelBrush = new SolidBrush(TlColors.DragLabel[T]))
            {
                var sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
                g.DrawString($"◀ {(_endDate - _startDate).Days}d ▶", labelFont, labelBrush, _centerDragRect, sf);
            }

            DrawThumb(g, _leftThumbRect);
            DrawThumb(g, _rightThumbRect);
        }

        private void DrawThumb(Graphics g, RectangleF rect)
        {
            using (var thumbBrush = new SolidBrush(TlColors.ThumbBg[T]))
            using (var borderPen  = new Pen(TlColors.ThumbBorder[T], 1.5f))
            using (var gripPen    = new Pen(TlColors.ThumbGrip[T], 1.5f))
            {
                g.FillRectangle(thumbBrush, rect);
                g.DrawRectangle(borderPen, Rectangle.Round(rect));

                float midX    = rect.X + rect.Width / 2f;
                float gripPad = rect.Height * 0.3f;
                g.DrawLine(gripPen, midX - 2, rect.Y + gripPad, midX - 2, rect.Bottom - gripPad);
                g.DrawLine(gripPen, midX + 2, rect.Y + gripPad, midX + 2, rect.Bottom - gripPad);
            }
        }

        private void DrawTopLabels(Graphics g) { }

        private void DrawBadge(Graphics g, Rectangle rect, string text, Color bg, Color border, Color textColor)
        {
            using (var brush     = new SolidBrush(bg))
            using (var pen       = new Pen(border, 1))
            using (var font      = new Font("Segoe UI", 8F, FontStyle.Bold))
            using (var textBrush = new SolidBrush(textColor))
            {
                g.FillRectangle(brush, rect);
                g.DrawRectangle(pen, rect);
                var sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
                g.DrawString(text, font, textBrush, rect, sf);
            }
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);
            if (_leftThumbRect.Contains(e.Location))
            { _dragState = DragState.LeftThumb;    _lastMousePos = e.Location; Capture = true; }
            else if (_rightThumbRect.Contains(e.Location))
            { _dragState = DragState.RightThumb;   _lastMousePos = e.Location; Capture = true; }
            else if (_centerDragRect.Contains(e.Location))
            { _dragState = DragState.CenterWindow; _lastMousePos = e.Location; _dragDuration = _endDate - _startDate; _dragInitialStart = _startDate; Capture = true; }
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);
            if (_dragState == DragState.None)
            {
                Cursor = _leftThumbRect.Contains(e.Location) || _rightThumbRect.Contains(e.Location) ? Cursors.SizeWE
                       : _centerDragRect.Contains(e.Location) ? Cursors.SizeAll : Cursors.Default;
                return;
            }

            if (_dragState == DragState.LeftThumb)
            {
                var d = XToDate(e.X);
                if (d <= _endDate) { _startDate = d; UpdatePickerValues(); Invalidate(); OnRangeChanged(); }
            }
            else if (_dragState == DragState.RightThumb)
            {
                var d = XToDate(e.X);
                if (d >= _startDate) { _endDate = d; UpdatePickerValues(); Invalidate(); OnRangeChanged(); }
            }
            else if (_dragState == DragState.CenterWindow)
            {
                var newStart = XToDate(DateToX(_dragInitialStart) + (e.X - _lastMousePos.X));
                var newEnd   = newStart.Add(_dragDuration);
                if (newStart >= _minDate && newEnd <= _maxDate)
                { _startDate = newStart; _endDate = newEnd; UpdatePickerValues(); Invalidate(); OnRangeChanged(); }
            }
        }

        protected override void OnMouseUp(MouseEventArgs e)
        {
            base.OnMouseUp(e);
            _dragState = DragState.None;
            Capture = false;
            Cursor = Cursors.Default;
        }

        private void DtpStart_ValueChanged(object sender, EventArgs e)
        {
            _minDate = dtpStart.Value;
            if (_startDate < _minDate) _startDate = _minDate;
            if (_endDate < _minDate) _endDate = _minDate;
            dtpEnd.MinDate = _minDate.AddDays(1);
            ConstrainDates(); Invalidate(); OnRangeChanged();
        }

        private void DtpEnd_ValueChanged(object sender, EventArgs e)
        {
            _maxDate = dtpEnd.Value;
            if (_endDate > _maxDate) _endDate = _maxDate;
            if (_startDate > _maxDate) _startDate = _maxDate;
            dtpStart.MaxDate = _maxDate.AddDays(-1);
            ConstrainDates(); Invalidate(); OnRangeChanged();
        }

        protected virtual void OnRangeChanged() => RangeChanged?.Invoke(this, EventArgs.Empty);
    }
}

using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace UI
{
    internal static class PickerColors
    {
        internal static readonly Color[] Background   = { Color.FromArgb(17, 29, 46),   Color.White };
        internal static readonly Color[] Border       = { Color.FromArgb(45, 72, 104),   Color.FromArgb(180, 195, 210) };
        internal static readonly Color[] TitleBg      = { Color.FromArgb(27, 45, 68),    Color.FromArgb(235, 240, 245) };
        internal static readonly Color[] TitleFore    = { Color.FromArgb(109, 177, 255), Color.FromArgb(30, 90, 160) };
        internal static readonly Color[] DayFore      = { Color.FromArgb(165, 194, 222), Color.FromArgb(30, 50, 80) };
        internal static readonly Color[] TrailingFore = { Color.FromArgb(60, 90, 120),   Color.FromArgb(180, 195, 210) };
        internal static readonly Color[] TodayFore    = { Color.FromArgb(109, 177, 255), Color.FromArgb(30, 90, 160) };
        internal static readonly Color[] HoverBg      = { Color.FromArgb(34, 56, 84),    Color.FromArgb(210, 228, 248) };
        internal static readonly Color[] SelectedBg   = { Color.FromArgb(56, 119, 184),  Color.FromArgb(70, 130, 200) };
        internal static readonly Color[] SelectedFore = { Color.White,                   Color.White };
        internal static readonly Color[] ButtonFore   = { Color.FromArgb(109, 177, 255), Color.FromArgb(30, 90, 160) };
        internal static readonly Color[] TodayBorder  = { Color.FromArgb(109, 177, 255), Color.FromArgb(70, 130, 200) };
        internal static readonly Color[] TodayBtnBg   = { Color.FromArgb(27, 45, 68),    Color.FromArgb(235, 240, 245) };
    }

    internal class ColorCalendarPopup : Form
    {
        public DateTime Value { get; private set; }
        public event EventHandler DateSelected;

        private enum View { Days, Months, Years, Decades }
        private View _view = View.Days;

        private DateTime _viewMonth;
        private int _viewYear;
        private int _viewDecadeStart;
        private int _viewCenturyStart;

        private DateTime _minDate;
        private DateTime _maxDate;
        private int _hoverCell = -1;
        private bool _hoverPrev, _hoverNext, _hoverToday;
        private int _t; // theme index

        private const int HeaderH  = 32;
        private const int DayNameH = 22;
        private const int CellW    = 30;
        private const int CellH    = 26;
        private const int DCols    = 7;
        private const int DRows    = 6;
        private const int GCols    = 4;
        private const int GRows    = 3;
        private const int PadX     = 8;
        private const int PadY     = 4;
        private const int TodayH   = 24;

        private static readonly int PopupW = PadX * 2 + CellW * DCols;
        private static readonly int PopupH = PadY * 2 + HeaderH + DayNameH + CellH * DRows + TodayH + 4;

        private int GCellW => (Width  - PadX * 2) / GCols;
        private int GCellH => (Height - HeaderH - TodayH - PadY * 3) / GRows;

        public ColorCalendarPopup(DateTime value, DateTime minDate, DateTime maxDate, TimelineTheme theme)
        {
            Value             = value.Date;
            _viewMonth        = new DateTime(value.Year, value.Month, 1);
            _viewYear         = value.Year;
            _viewDecadeStart  = (value.Year / 10) * 10;
            _viewCenturyStart = (value.Year / 100) * 100;
            _minDate          = minDate.Date;
            _maxDate          = maxDate.Date;
            _t                = (int)theme;

            FormBorderStyle = FormBorderStyle.None;
            StartPosition   = FormStartPosition.Manual;
            Size            = new Size(PopupW, PopupH);
            BackColor       = PickerColors.Background[_t];
            DoubleBuffered  = true;
            ShowInTaskbar   = false;
            TopMost         = true;
            KeyPreview      = true;
        }

        private Rectangle PrevRect  => new Rectangle(0, 0, HeaderH, HeaderH);
        private Rectangle NextRect  => new Rectangle(Width - HeaderH, 0, HeaderH, HeaderH);
        private Rectangle TitleRect => new Rectangle(HeaderH, 0, Width - HeaderH * 2, HeaderH);
        private Rectangle TodayRect => new Rectangle(PadX, Height - TodayH - PadY, Width - PadX * 2, TodayH);
        private float DaysGridTop   => HeaderH + PadY + DayNameH;

        private RectangleF DayCellRect(int col, int row) =>
            new RectangleF(PadX + col * CellW, DaysGridTop + row * CellH, CellW, CellH);

        private RectangleF GridCellRect(int idx) =>
            new RectangleF(PadX + (idx % GCols) * GCellW, HeaderH + PadY + (idx / GCols) * GCellH, GCellW, GCellH);

        private string TitleText => _view switch
        {
            View.Days    => _viewMonth.ToString("MMMM yyyy"),
            View.Months  => _viewYear.ToString(),
            View.Years   => $"{_viewDecadeStart} - {_viewDecadeStart + 9}",
            View.Decades => $"{_viewCenturyStart} - {_viewCenturyStart + 99}",
            _            => ""
        };

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode     = SmoothingMode.AntiAlias;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

            var sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };

            using (var pen = new Pen(PickerColors.Border[_t], 1))
                g.DrawRectangle(pen, 0, 0, Width - 1, Height - 1);

            using (var b = new SolidBrush(PickerColors.TitleBg[_t]))
                g.FillRectangle(b, 0, 0, Width, HeaderH);

            using (var hb = new SolidBrush(PickerColors.HoverBg[_t]))
            {
                if (_hoverPrev) g.FillRectangle(hb, PrevRect);
                if (_hoverNext) g.FillRectangle(hb, NextRect);
            }
            using (var ab = new SolidBrush(PickerColors.ButtonFore[_t]))
            using (var af = new Font("Segoe UI", 10f, FontStyle.Bold))
            {
                g.DrawString("◀", af, ab, PrevRect, sf);
                g.DrawString("▶", af, ab, NextRect, sf);
            }

            using (var tf = new Font("Segoe UI", 9f, FontStyle.Bold | (_view < View.Decades ? FontStyle.Underline : FontStyle.Regular)))
            using (var tb = new SolidBrush(PickerColors.TitleFore[_t]))
                g.DrawString(TitleText, tf, tb, TitleRect, sf);

            if (_view == View.Days) PaintDays(g, sf); else PaintGrid(g, sf);

            using (var tb2 = new SolidBrush(_hoverToday ? PickerColors.HoverBg[_t] : PickerColors.TodayBtnBg[_t]))
            using (var tp  = new Pen(PickerColors.Border[_t], 1))
            using (var tf2 = new Font("Segoe UI", 8f))
            using (var tb3 = new SolidBrush(PickerColors.TitleFore[_t]))
            {
                g.FillRectangle(tb2, TodayRect);
                g.DrawRectangle(tp,  TodayRect);
                g.DrawString($"Today: {DateTime.Today:MMM d, yyyy}", tf2, tb3, TodayRect, sf);
            }
        }

        private void PaintDays(Graphics g, StringFormat sf)
        {
            string[] dayNames = { "Su", "Mo", "Tu", "We", "Th", "Fr", "Sa" };
            using (var df = new Font("Segoe UI", 7.5f, FontStyle.Bold))
            using (var db = new SolidBrush(PickerColors.TitleFore[_t]))
                for (int i = 0; i < 7; i++)
                    g.DrawString(dayNames[i], df, db,
                        new RectangleF(PadX + i * CellW, HeaderH + PadY, CellW, DayNameH), sf);

            using (var sep = new Pen(PickerColors.Border[_t], 1))
                g.DrawLine(sep, PadX, DaysGridTop - 1, Width - PadX, DaysGridTop - 1);

            int firstDow    = (int)_viewMonth.DayOfWeek;
            int daysInMonth = DateTime.DaysInMonth(_viewMonth.Year, _viewMonth.Month);
            var prevMonth   = _viewMonth.AddMonths(-1);
            int daysInPrev  = DateTime.DaysInMonth(prevMonth.Year, prevMonth.Month);

            using (var selBrush   = new SolidBrush(PickerColors.SelectedBg[_t]))
            using (var hoverBrush = new SolidBrush(PickerColors.HoverBg[_t]))
            using (var cellFont   = new Font("Segoe UI", 8.5f))
            using (var selFont    = new Font("Segoe UI", 8.5f, FontStyle.Bold))
            using (var todayPen   = new Pen(PickerColors.TodayBorder[_t], 1))
            {
                for (int cell = 0; cell < DRows * DCols; cell++)
                {
                    int col = cell % DCols, row = cell / DCols;
                    var cr = DayCellRect(col, row);

                    DateTime cellDate;
                    bool isCurrent;
                    if (cell < firstDow)
                    { cellDate = new DateTime(prevMonth.Year, prevMonth.Month, daysInPrev - firstDow + cell + 1); isCurrent = false; }
                    else if (cell - firstDow < daysInMonth)
                    { cellDate = new DateTime(_viewMonth.Year, _viewMonth.Month, cell - firstDow + 1); isCurrent = true; }
                    else
                    { cellDate = _viewMonth.AddMonths(1).AddDays(cell - firstDow - daysInMonth); isCurrent = false; }

                    bool isSel      = cellDate == Value;
                    bool isHov      = cell == _hoverCell && isCurrent;
                    bool isToday    = cellDate == DateTime.Today;
                    bool outOfRange = cellDate < _minDate || cellDate > _maxDate;

                    if (isSel)                        g.FillRectangle(selBrush,   cr);
                    else if (isHov && !outOfRange)    g.FillRectangle(hoverBrush, cr);

                    if (isToday && !isSel)
                        g.DrawRectangle(todayPen, cr.X + 1, cr.Y + 1, cr.Width - 2, cr.Height - 2);

                    Color fore = isSel            ? PickerColors.SelectedFore[_t]
                               : outOfRange || !isCurrent ? PickerColors.TrailingFore[_t]
                               : isToday          ? PickerColors.TodayFore[_t]
                               :                    PickerColors.DayFore[_t];

                    using (var fb = new SolidBrush(fore))
                        g.DrawString(cellDate.Day.ToString(), isSel ? selFont : cellFont, fb, cr, sf);
                }
            }
        }

        private void PaintGrid(Graphics g, StringFormat sf)
        {
            using (var selBrush   = new SolidBrush(PickerColors.SelectedBg[_t]))
            using (var hoverBrush = new SolidBrush(PickerColors.HoverBg[_t]))
            using (var cellFont   = new Font("Segoe UI", 8.5f))
            using (var selFont    = new Font("Segoe UI", 8.5f, FontStyle.Bold))
            {
                for (int i = 0; i < GCols * GRows; i++)
                {
                    var cr = GridCellRect(i);
                    string label;
                    bool isSel, isDim;

                    if (_view == View.Months)
                    {
                        label = new DateTime(_viewYear, i + 1, 1).ToString("MMM");
                        isSel = Value.Year == _viewYear && Value.Month == i + 1;
                        isDim = new DateTime(_viewYear, i + 1, DateTime.DaysInMonth(_viewYear, i + 1)) < _minDate
                             || new DateTime(_viewYear, i + 1, 1) > _maxDate;
                    }
                    else if (_view == View.Years)
                    {
                        int yr = _viewDecadeStart + i;
                        label = yr.ToString();
                        isSel = Value.Year == yr;
                        isDim = yr < _minDate.Year || yr > _maxDate.Year;
                    }
                    else
                    {
                        int start = _viewCenturyStart + i * 10;
                        label = $"{start}s";
                        isSel = Value.Year >= start && Value.Year < start + 10;
                        isDim = start + 9 < _minDate.Year || start > _maxDate.Year;
                    }

                    bool isHov = i == _hoverCell;
                    if (isSel)                 g.FillRectangle(selBrush,   cr);
                    else if (isHov && !isDim)  g.FillRectangle(hoverBrush, cr);

                    using (var fb = new SolidBrush(isDim ? PickerColors.TrailingFore[_t] : isSel ? PickerColors.SelectedFore[_t] : PickerColors.DayFore[_t]))
                        g.DrawString(label, isSel ? selFont : cellFont, fb, cr, sf);
                }
            }
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);
            bool prev  = PrevRect.Contains(e.Location);
            bool next  = NextRect.Contains(e.Location);
            bool today = TodayRect.Contains(e.Location);
            int  cell  = _view == View.Days ? HitTestDayCell(e.Location) : HitTestGridCell(e.Location);
            if (prev != _hoverPrev || next != _hoverNext || today != _hoverToday || cell != _hoverCell)
            { _hoverPrev = prev; _hoverNext = next; _hoverToday = today; _hoverCell = cell; Invalidate(); }
        }

        protected override void OnMouseClick(MouseEventArgs e)
        {
            base.OnMouseClick(e);
            if (PrevRect.Contains(e.Location))  { Navigate(-1); return; }
            if (NextRect.Contains(e.Location))  { Navigate(1);  return; }
            if (TodayRect.Contains(e.Location)) { SelectDate(DateTime.Today); _view = View.Days; return; }
            if (TitleRect.Contains(e.Location))
            {
                if      (_view == View.Days)   _view = View.Months;
                else if (_view == View.Months) _view = View.Years;
                else if (_view == View.Years)  _view = View.Decades;
                _hoverCell = -1; Invalidate(); return;
            }
            if (_view == View.Days)
            {
                int cell = HitTestDayCell(e.Location);
                if (cell < 0) return;
                int day = cell - (int)_viewMonth.DayOfWeek + 1;
                if (day < 1 || day > DateTime.DaysInMonth(_viewMonth.Year, _viewMonth.Month)) return;
                SelectDate(new DateTime(_viewMonth.Year, _viewMonth.Month, day));
            }
            else
            {
                int i = HitTestGridCell(e.Location);
                if (i >= 0) DrillDown(i);
            }
        }

        private void DrillDown(int i)
        {
            if      (_view == View.Months)  { _viewMonth = new DateTime(_viewYear, i + 1, 1); _view = View.Days; }
            else if (_view == View.Years)   { _viewYear = _viewDecadeStart + i; _viewMonth = new DateTime(_viewYear, _viewMonth.Month, 1); _view = View.Months; }
            else if (_view == View.Decades) { _viewDecadeStart = _viewCenturyStart + i * 10; _view = View.Years; }
            _hoverCell = -1; Invalidate();
        }

        protected override void OnMouseWheel(MouseEventArgs e) { base.OnMouseWheel(e); Navigate(e.Delta > 0 ? -1 : 1); }

        protected override void OnKeyDown(KeyEventArgs e)
        {
            base.OnKeyDown(e);
            switch (e.KeyCode)
            {
                case Keys.Left:     if (_view == View.Days) SelectDate(Value.AddDays(-1)); else Navigate(-1); break;
                case Keys.Right:    if (_view == View.Days) SelectDate(Value.AddDays(1));  else Navigate(1);  break;
                case Keys.Up:       if (_view == View.Days) SelectDate(Value.AddDays(-7)); else Navigate(-1); break;
                case Keys.Down:     if (_view == View.Days) SelectDate(Value.AddDays(7));  else Navigate(1);  break;
                case Keys.PageUp:   Navigate(-1); break;
                case Keys.PageDown: Navigate(1);  break;
                case Keys.T:        SelectDate(DateTime.Today); _view = View.Days; break;
                case Keys.Enter:    DateSelected?.Invoke(this, EventArgs.Empty); Hide(); break;
                case Keys.Escape:
                    if (_view != View.Days) { _view = View.Days; Invalidate(); } else Hide(); break;
            }
            e.Handled = true;
        }

        protected override bool IsInputKey(Keys keyData) => true;
        protected override void OnDeactivate(EventArgs e) { base.OnDeactivate(e); Hide(); }
        protected override bool ShowWithoutActivation => false;

        private void Navigate(int delta)
        {
            switch (_view)
            {
                case View.Days:    _viewMonth        = _viewMonth.AddMonths(delta); break;
                case View.Months:  _viewYear        += delta; break;
                case View.Years:   _viewDecadeStart += delta * 10; break;
                case View.Decades: _viewCenturyStart += delta * 100; break;
            }
            Invalidate();
        }

        private void SelectDate(DateTime date)
        {
            date = date.Date;
            if (date < _minDate) date = _minDate;
            if (date > _maxDate) date = _maxDate;
            Value             = date;
            _viewMonth        = new DateTime(date.Year, date.Month, 1);
            _viewYear         = date.Year;
            _viewDecadeStart  = (date.Year / 10) * 10;
            _viewCenturyStart = (date.Year / 100) * 100;
            Invalidate();
            DateSelected?.Invoke(this, EventArgs.Empty);
        }

        private int HitTestDayCell(Point p)
        {
            if (p.Y < DaysGridTop) return -1;
            int col = (int)((p.X - PadX) / CellW);
            int row = (int)((p.Y - DaysGridTop) / CellH);
            if (col < 0 || col >= DCols || row < 0 || row >= DRows) return -1;
            return row * DCols + col;
        }

        private int HitTestGridCell(Point p)
        {
            float gridTop = HeaderH + PadY;
            if (p.Y < gridTop) return -1;
            int col = (int)((p.X - PadX) / GCellW);
            int row = (int)((p.Y - gridTop) / GCellH);
            if (col < 0 || col >= GCols || row < 0 || row >= GRows) return -1;
            return row * GCols + col;
        }
    }

    [ToolboxItem(true)]
    public class ColorDatePicker : Control
    {
        private DateTime _value   = DateTime.Today;
        private DateTime _minDate = new DateTime(1753, 1, 1);
        private DateTime _maxDate = new DateTime(9998, 12, 31);
        private TimelineTheme _theme = TimelineTheme.Dark;
        private ColorCalendarPopup _popup;
        private bool _hovered;
        private bool _popupOpen;

        private const int ArrowW = 18;

        public event EventHandler ValueChanged;

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public DateTime Value   { get => _value;   set { _value   = value.Date; Invalidate(); } }
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public DateTime MinDate { get => _minDate; set { _minDate = value; } }
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public DateTime MaxDate { get => _maxDate; set { _maxDate = value; } }

        [Category("Appearance")]
        [DefaultValue(TimelineTheme.Dark)]
        public TimelineTheme Theme
        {
            get => _theme;
            set { _theme = value; Invalidate(); }
        }

        private int T => (int)_theme;

        public ColorDatePicker()
        {
            Cursor         = Cursors.Hand;
            Font           = new Font("Segoe UI", 9f, FontStyle.Bold);
            DoubleBuffered = true;
            TabStop        = true;
            RecalculateWidth();
        }

        protected override void OnFontChanged(EventArgs e) { base.OnFontChanged(e); RecalculateWidth(); }

        private void RecalculateWidth()
        {
            Width = TextRenderer.MeasureText("88/88/8888", Font).Width + ArrowW + 12;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            using (var b = new SolidBrush((_hovered || _popupOpen) ? PickerColors.HoverBg[T] : PickerColors.Background[T]))
                g.FillRectangle(b, ClientRectangle);

            using (var p = new Pen(_popupOpen ? PickerColors.TitleFore[T] : PickerColors.Border[T], 1))
                g.DrawRectangle(p, 0, 0, Width - 1, Height - 1);

            var arrowRect = new Rectangle(Width - ArrowW - 1, 1, ArrowW, Height - 2);
            using (var ab = new SolidBrush(PickerColors.TitleBg[T]))
                g.FillRectangle(ab, arrowRect);
            using (var sep = new Pen(PickerColors.Border[T], 1))
                g.DrawLine(sep, Width - ArrowW - 1, 1, Width - ArrowW - 1, Height - 2);
            using (var af  = new Font("Segoe UI", 7f))
            using (var afb = new SolidBrush(PickerColors.ButtonFore[T]))
            {
                var sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
                g.DrawString(_popupOpen ? "▲" : "▼", af, afb, arrowRect, sf);
            }

            using (var tf = new SolidBrush(PickerColors.DayFore[T]))
            {
                var sf = new StringFormat { Alignment = StringAlignment.Near, LineAlignment = StringAlignment.Center };
                g.DrawString(_value.ToString("M/d/yyyy"), Font, tf,
                    new RectangleF(5, 0, Width - ArrowW - 8, Height), sf);
            }

            if (Focused)
                ControlPaint.DrawFocusRectangle(g, new Rectangle(1, 1, Width - 3, Height - 3));
        }

        protected override void OnMouseEnter(EventArgs e) { base.OnMouseEnter(e); _hovered = true;  Invalidate(); }
        protected override void OnMouseLeave(EventArgs e) { base.OnMouseLeave(e); _hovered = false; Invalidate(); }
        protected override void OnGotFocus(EventArgs e)   { base.OnGotFocus(e);   Invalidate(); }
        protected override void OnLostFocus(EventArgs e)  { base.OnLostFocus(e);  Invalidate(); }

        protected override void OnClick(EventArgs e)
        {
            base.OnClick(e);
            if (_popupOpen) ClosePopup(); else ShowPopup();
        }

        protected override void OnMouseWheel(MouseEventArgs e)
        {
            base.OnMouseWheel(e);
            var v = _value.AddDays(e.Delta > 0 ? 1 : -1);
            if (v >= _minDate && v <= _maxDate) { _value = v; Invalidate(); ValueChanged?.Invoke(this, EventArgs.Empty); }
        }

        protected override void OnKeyDown(KeyEventArgs e)
        {
            base.OnKeyDown(e);
            switch (e.KeyCode)
            {
                case Keys.Enter: case Keys.Space: case Keys.F4:
                    if (_popupOpen) ClosePopup(); else ShowPopup(); break;
                case Keys.Escape:   ClosePopup(); break;
                case Keys.Up:       AdjustValue(1);   break;
                case Keys.Down:     AdjustValue(-1);  break;
                case Keys.PageUp:   AdjustValue(e.Control ? 365 : 30);  break;
                case Keys.PageDown: AdjustValue(e.Control ? -365 : -30); break;
            }
            e.Handled = true;
        }

        protected override bool IsInputKey(Keys k) =>
            k == Keys.Up || k == Keys.Down || k == Keys.PageUp || k == Keys.PageDown || base.IsInputKey(k);

        private void AdjustValue(int days)
        {
            var v = _value.AddDays(days);
            if (v >= _minDate && v <= _maxDate) { _value = v; Invalidate(); ValueChanged?.Invoke(this, EventArgs.Empty); }
        }

        private void ShowPopup()
        {
            _popup = new ColorCalendarPopup(_value, _minDate, _maxDate, _theme);
            _popup.DateSelected += (s, ev) => { _value = _popup.Value; Invalidate(); ValueChanged?.Invoke(this, EventArgs.Empty); };
            _popup.FormClosed   += (s, ev) => { _popupOpen = false; Invalidate(); };

            var screen   = PointToScreen(new Point(0, Height));
            var workArea = Screen.FromControl(this).WorkingArea;
            if (screen.Y + _popup.Height > workArea.Bottom)
                screen.Y = PointToScreen(Point.Empty).Y - _popup.Height;

            _popup.Location = screen;
            _popupOpen = true;
            Invalidate();
            _popup.Show(this);
        }

        private void ClosePopup() { _popup?.Hide(); _popupOpen = false; Invalidate(); }
    }

    // Backward-compat alias
    [Obsolete("Use ColorDatePicker instead.")]
    public class DarkDateTimePicker : ColorDatePicker { }
}

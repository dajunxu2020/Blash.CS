using System.Collections;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.InteropServices;
using WPSNET.Common;

namespace WPSNET.UI
{

    internal class ListViewHeaderPainter : NativeWindow
    {
        [DllImport("user32.dll")]
        private static extern IntPtr SendMessage(IntPtr hWnd, int msg, IntPtr wParam, IntPtr lParam);

        [DllImport("user32.dll")]
        private static extern bool GetClientRect(IntPtr hWnd, out RECT lpRect);

        [StructLayout(LayoutKind.Sequential)]
        private struct RECT { public int Left, Top, Right, Bottom; }

        private const int LVM_GETHEADER = 0x101F;
        private const int WM_PAINT = 0x000F;

        private readonly ListView _listView;
        private readonly Color _backColor;

        public ListViewHeaderPainter(ListView listView, Color backColor)
        {
            _listView = listView;
            _backColor = backColor;

            IntPtr headerHandle = SendMessage(listView.Handle, LVM_GETHEADER, IntPtr.Zero, IntPtr.Zero);
            AssignHandle(headerHandle);
        }

        protected override void WndProc(ref Message m)
        {
            base.WndProc(ref m);

            if (m.Msg == WM_PAINT)
            {
                GetClientRect(Handle, out RECT rect);

                int lastRight = 0;
                for (int i = 0; i < _listView.Columns.Count; i++)
                    lastRight += _listView.Columns[i].Width;

                int remaining = rect.Right - lastRight;
                if (remaining > 0)
                {
                    using (var g = Graphics.FromHwnd(Handle))
                    using (var brush = new SolidBrush(_backColor))
                    using (var darkPen = new Pen(Color.FromArgb(130, 130, 130)))
                    using (var lightPen = new Pen(Color.FromArgb(240, 240, 240)))
                    {
                        var bounds = new Rectangle(lastRight, rect.Top, remaining, rect.Bottom);
                        g.FillRectangle(brush, bounds);
                        g.DrawLine(lightPen, bounds.Left, bounds.Top, bounds.Right, bounds.Top);
                        g.DrawLine(darkPen, bounds.Left, bounds.Bottom - 1, bounds.Right, bounds.Bottom - 1);
                    }
                }
            }
        }
    }

    internal class ColumnSorter<T> : IComparer where T : IComparable<T>, IParsable<T>
    {

        private SortOrder _sorting = SortOrder.None;
        private int _index = -1;

        public ColumnSorter(SortOrder sorting, int index)
        {
            _sorting = sorting;
            _index = index;
        }

        public int Compare(object? x, object? y)
        {
            //if (_sorting == SortOrder.None)
            //    return 0;
            Debug.Assert(x is ListViewItem && y is ListViewItem);

            ListViewItem itemX = (ListViewItem)x;
            ListViewItem itemY = (ListViewItem)y;


            if (_index >= itemX.SubItems.Count)
            {
                return -1;
            }
            else if (_index >= itemY.SubItems.Count)
            {
                return 1;
            }

            string s1 = itemX.SubItems[_index].Text;
            string s2 = itemY.SubItems[_index].Text;
            if (string.IsNullOrEmpty(s1) && string.IsNullOrEmpty(s2))
                return 0;
            else if (string.IsNullOrEmpty(s1)) return _sorting == SortOrder.Ascending ? -1 : 1;
            else if (string.IsNullOrEmpty(s2)) return _sorting == SortOrder.Ascending ? 1 : -1;

            T? a = default(T);
            T? b = default(T);

            try
            {
                a = T.Parse(s1, null);
            }
            catch { }

            try
            {
                b = T.Parse(s2, null);
            }
            catch { }

            if (a == null && b == null) return 0;

            int result = 0;

            if (a == null)
                result = -1;
            else if (b == null)
                result = 1;
            else
                result = a.CompareTo(b);
            if (_sorting == SortOrder.Ascending)
                return result;
            else
                return -result;
        }
    }

    public enum ColumnSortingStyle
    {
        None = 0,
        Text = 1,
        Numeric = 2,
        DateTime = 3,
        Custom = 8,
    }

    public class ColumnInfo
    {
        public ColumnSortingStyle SortingStyle { get; set; } = ColumnSortingStyle.None;
        public bool Resizable { get; set; } = false;
        public SortOrder Sorting { get; set; } = SortOrder.None;
        public IComparer? Sorter = null;
        public ColumnInfo()
        {
            //this.SortingStyle = ColumnSortingStyle.None;
            //this.Resizable = false;
        }
    }

    //FlexColumn
    public class ListviewGrid
    {

        [DllImport("user32.dll")]
        private static extern IntPtr SendMessage(IntPtr hWnd, int msg, IntPtr wParam, IntPtr lParam);
        [DllImport("user32.dll")]
        private static extern bool InvalidateRect(IntPtr hWnd, IntPtr lpRect, bool bErase);
        private const int LVM_GETHEADER = 0x101F;


        public static Color HeaderBackcolor = Color.FromArgb(200, 200, 200);
        public static Color HeaderForecolorDark = Color.Black;

        private ListView _listview;
        //private List<bool> _resizeable;
        private readonly List<ColumnInfo> _columnInfo;
        private int _currentColumnIndex = -1;

        private int _selectedID = 0;
        public int SelectedID => _selectedID;

        public ListviewGrid(ListView listView, bool defaultResizeable, ColumnSortingStyle style = ColumnSortingStyle.None)
        {
            _listview = listView;
            //_resizeable = Enumerable.Repeat(defaultResizeable, _listview.Columns.Count).ToList();
            //don't use _columns = Enumerable.Repeat, will create identical object
            _columnInfo = Enumerable.Range(0, _listview.Columns.Count).Select(_ => new ColumnInfo()).ToList();
            _columnInfo.ForEach(x => { x.Resizable = defaultResizeable; x.SortingStyle = style; });
            _initialize();
        }

        public ColumnInfo this[int i]
        {
            get
            {
                return _columnInfo[i];
            }
        }

        private decimal _getResizeRatio()
        {
            int resizeableWidth = 0;
            int nonResizableWidth = 0;

            for (int i = 0; i < _listview.Columns.Count; i++)
            {
                //if (_resizeable[i])
                if (_columnInfo[i].Resizable)
                    resizeableWidth += _listview.Columns[i].Width;
                else
                    nonResizableWidth += _listview.Columns[i].Width;
            }
            if (resizeableWidth > 0)
            {
                return (decimal)(_listview.ClientSize.Width - nonResizableWidth - SystemInformation.VerticalScrollBarWidth) / resizeableWidth;
            }
            return 1;
        }

        private void ResizeListView()
        {
            decimal ratio = _getResizeRatio();
            for (int i = 0; i < _listview.Columns.Count; i++)
            {
                //if (_resizeable[i])
                if (_columnInfo[i].Resizable)
                    _listview.Columns[i].Width = (int)(_listview.Columns[i].Width * ratio);
            }
        }

        public void SetInitialSize()
        {
            ResizeListView();
            //_listview.Resize -= _listview_Resize;
            //_listview.Resize += _listview_Resize;
            //_initialize();
        }

        private void _listview_Resize(object? sender, EventArgs e)
        {
            ResizeListView();
        }

        private void _listview_ColumnClick(object? sender, ColumnClickEventArgs e)
        {

            SortOrder so = SortOrder.None;
            if (_currentColumnIndex == e.Column)
            {
                so = _columnInfo[e.Column].Sorting;
                //so = _sortOrder; //_listview.Sorting;

                if (so == SortOrder.Ascending)
                {
                    so = SortOrder.Descending;
                }
                else
                {
                    so = SortOrder.Ascending;
                }
            }
            else
            {
                _currentColumnIndex = e.Column;
                so = SortOrder.Ascending;
                for (int i = 0; i < _columnInfo.Count; i++)
                {
                    if (i != e.Column)
                    {
                        _columnInfo[i].Sorting = SortOrder.None;
                    }
                }
            }
            if (_columnInfo[e.Column].SortingStyle == ColumnSortingStyle.None)
                return;

            IComparer? comparer = null;
            switch (_columnInfo[e.Column].SortingStyle)
            {
                case ColumnSortingStyle.None:
                    return;
                case ColumnSortingStyle.Text:
                    comparer = new ColumnSorter<string>(so, e.Column);
                    break;
                case ColumnSortingStyle.Numeric:
                    comparer = new ColumnSorter<Decimal>(so, e.Column);
                    break;
                case ColumnSortingStyle.DateTime:
                    comparer = new ColumnSorter<DateTime>(so, e.Column);
                    break;
                case ColumnSortingStyle.Custom:
                    comparer = _columnInfo[e.Column].Sorter;
                    break;
            }
            if (comparer != null)
            {
                _columnInfo[e.Column].Sorting = so;
                _listview.ListViewItemSorter = comparer;
                //this invalidate items area
                _listview.Invalidate();
                IntPtr headerHandle = SendMessage(_listview.Handle, LVM_GETHEADER, IntPtr.Zero, IntPtr.Zero);
                //this invalidate the header
                InvalidateRect(headerHandle, IntPtr.Zero, true);
            }
        }


        private void _listview_ItemSelectionChanged(object? sender, ListViewItemSelectionChangedEventArgs e)
        {
            if (e.Item == null || !e.IsSelected)
                return;
#if WPS_Specific
            BaseObject? obj = e.Item.Tag as BaseObject;
            _selectedID = obj == null ? 0 : obj.ID;
#endif
        }



        private ListViewItem? findItem(int ID)
        {
            foreach (ListViewItem item in _listview.Items)
            {
#if WPS_Specific
                BaseObject? obj = item.Tag as BaseObject;
                if (obj == null) return null;
                if (obj.ID == ID)
                {

                    return item;
                }
#endif
            }
            return null;
        }


        public ListViewItem? LocateItem()
        {
            if (_selectedID == 0) return null;

            ListViewItem? item = LocateItem(_selectedID);
            if (item == null)
            {
                _selectedID = 0;
                return null;
            }
            else
            {
                return item;
            }
        }

        public ListViewItem? LocateItem(int objectID)
        {
            ListViewItem? item = findItem(objectID);
            if (item == null)
            {
                return null;
            }
            else
            {
                item.EnsureVisible();
                item.Selected = true;
                return item;
            }
        }

        public void DeleteItem(int objectID)
        {
            ListViewItem? item = findItem(objectID);
            if (item == null) return;
            if (item.Selected) _selectedID = 0;
            _listview.Items.Remove(item);
        }

#if WPS_Specific
        public void UpdateItem(int objectID, Action<ListViewItem, BaseObject> updateAction)
        {
            ListViewItem? item = findItem(objectID);
            if (item == null) return;
            BaseObject? obj = item.Tag as BaseObject;
            if (obj == null) return;
            obj.Refresh();
            item.EnsureVisible();
            updateAction(item, obj);
            item.Selected = true;
        }
#endif
        public Color HeaderBack { get; set; } = Color.FromArgb(200, 200, 200);
        public Color HeaderFore { get; set; } = Color.Black;
        public Font HeaderFont { get; set; }


        //Color headerBack;
        //Color headerFore;
        //int sortColumn;
        //SortOrder sortOrder = SortOrder.None;
        [MemberNotNull("HeaderFont")]
        public void _initialize()
        {

            _listview.ColumnClick += _listview_ColumnClick;
            _listview.Resize += _listview_Resize;
            _listview.ItemSelectionChanged += _listview_ItemSelectionChanged;

            //headerBack = backColor ?? Color.FromArgb(200, 200, 200);
            //headerFore = foreColor ?? Color.Black;
            //sortColumn = -1;
            //sortOrder = SortOrder.None;
            ListViewHeaderPainter? painter = null;

            this.HeaderFont = new Font(_listview.Font.FontFamily, _listview.Font.Size, FontStyle.Bold);

            _listview.OwnerDraw = true;

            _listview.HandleCreated += (s, e) =>
            {
                painter = new ListViewHeaderPainter(_listview, this.HeaderBack);
            };

            // If handle already exists
            if (_listview.IsHandleCreated)
                painter = new ListViewHeaderPainter(_listview, this.HeaderBack);

#if false
            _listview.ColumnClick += (s, e) =>
            {
                if (sortColumn == e.Column)
                    sortOrder = sortOrder == SortOrder.Ascending ? SortOrder.Descending : SortOrder.Ascending;
                else
                {
                    sortColumn = e.Column;
                    sortOrder = SortOrder.Ascending;
                }
                _listview.Invalidate();
            };
#endif

            _listview.DrawColumnHeader += _listview_drawColumnHeader;
            _listview.DrawItem += (s, e) => e.DrawDefault = true;
            _listview.DrawSubItem += (s, e) => e.DrawDefault = true;
        }


        private void _listview_drawColumnHeader(object? sender, DrawListViewColumnHeaderEventArgs e)
        {
            using (var brush = new SolidBrush(this.HeaderBack))
                e.Graphics.FillRectangle(brush, e.Bounds);

            bool pressed = (e.State & ListViewItemStates.Selected) != 0;

            using (var darkPen = new Pen(Color.FromArgb(130, 130, 130)))
            using (var lightPen = new Pen(Color.FromArgb(240, 240, 240)))
            {
                var topLeft = pressed ? darkPen : lightPen;
                var bottomRight = pressed ? lightPen : darkPen;

                e.Graphics.DrawLine(topLeft, e.Bounds.Left, e.Bounds.Top, e.Bounds.Right - 1, e.Bounds.Top);
                e.Graphics.DrawLine(topLeft, e.Bounds.Left, e.Bounds.Top, e.Bounds.Left, e.Bounds.Bottom - 1);
                e.Graphics.DrawLine(bottomRight, e.Bounds.Right - 1, e.Bounds.Top, e.Bounds.Right - 1, e.Bounds.Bottom - 1);
                e.Graphics.DrawLine(bottomRight, e.Bounds.Left, e.Bounds.Bottom - 1, e.Bounds.Right - 1, e.Bounds.Bottom - 1);
            }

            int offset = pressed ? 1 : 0;
            //int arrowSpace = (e.ColumnIndex == _currentColumnIndex && sortOrder != SortOrder.None) ? 12 : 0;
            int arrowSpace = (e.ColumnIndex == _currentColumnIndex && _columnInfo[_currentColumnIndex].Sorting != SortOrder.None) ? 12 : 0;
            var textBounds = new Rectangle(e.Bounds.X + 4 + offset, e.Bounds.Y + offset, e.Bounds.Width - 8 - arrowSpace, e.Bounds.Height);
            TextRenderer.DrawText(e.Graphics, e.Header?.Text, this.HeaderFont, textBounds, HeaderFore,
                TextFormatFlags.VerticalCenter | TextFormatFlags.Left | TextFormatFlags.EndEllipsis);

            //  e.ColumnIndex == _currentColumnIndex && sortOrder != SortOrder.None
            if (e.ColumnIndex == _currentColumnIndex && _columnInfo[_currentColumnIndex].Sorting != SortOrder.None)
            {
                int arrowX = e.Bounds.Right - 15 + offset;
                int arrowY = e.Bounds.Top + (e.Bounds.Height / 2) - 2 + offset;

                using (var arrowBrush = new SolidBrush(HeaderFore))
                {
                    Point[] arrow;
                    if (_columnInfo[_currentColumnIndex].Sorting == SortOrder.Ascending)
                        arrow = new[] { new Point(arrowX, arrowY + 4), new Point(arrowX + 4, arrowY - 2), new Point(arrowX + 8, arrowY + 4) };
                    else
                        arrow = new[] { new Point(arrowX, arrowY - 2), new Point(arrowX + 4, arrowY + 4), new Point(arrowX + 8, arrowY - 2) };

                    e.Graphics.FillPolygon(arrowBrush, arrow);
                }
            }
        }

    }

}

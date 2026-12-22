using System.Collections;
using System.ComponentModel;
using System.Runtime.InteropServices;

namespace UI
{

    public enum ListViewExTooltipStyle
    {
        None = 0,
        Normal = 1,
        Ballon = 2
    }

    public enum ListViewExSortType
    {
        None = 0,
        Text = 1,
        DateTime = 2,
        Percent = 3,
        Currency = 4,
        Numeric = 5,
        Automatic = 6,
        TextStrict = 7
    }

    public partial class ListViewEx
    {

        #region Interop-Defines
        [DllImport("user32.dll")]
        private static extern IntPtr SendMessage(IntPtr hWnd, int msg, IntPtr wPar, IntPtr lPar);

        // ListView messages
        private const int LVM_FIRST = 4096;
        private const int LVM_GETCOLUMNORDERARRAY = LVM_FIRST + 59;

        // Windows Messages
        private const int WM_PAINT = 15;
        #endregion

        #region Private Structures
        /// <summary>
        /// Structure to hold an embedded control's info
        /// </summary>
        private struct EmbeddedControl
        {
            public Control Control;
            public int Column;
            public int Row;
            public DockStyle Dock;
            public ListViewItem Item;
        }
        #endregion

        #region Private Members

        private ArrayList _embeddedControls = new ArrayList();

        private ToolTip m_Tooltip;
        private ListViewExTooltipStyle m_TooltipStyle;
        // Private m_SortType As ListViewExSortType
        private ColumnHeaderEx[] m_ColumnEx;
        private ListViewExSortType m_DefaultSortType = ListViewExSortType.Automatic;
        #endregion

        #region Public Events
        public event ItemLeftClickEventHandler ItemLeftClick;

        public delegate void ItemLeftClickEventHandler(ListViewItem Item, ListViewItem.ListViewSubItem SubItem);
        public event ItemRightClickEventHandler ItemRightClick;

        public delegate void ItemRightClickEventHandler(ListViewItem Item, Point PointObj);
        public event ItemDoubleClickEventHandler ItemDoubleClick;

        public delegate void ItemDoubleClickEventHandler(ListViewItem Item);
        public event ShowTooltipEventHandler ShowTooltip;

        public delegate void ShowTooltipEventHandler(ListViewItem Item, ref string TitleText, ref string ToolText);
        #endregion

        #region Public Methods
        public void ClearSelection()
        {
            foreach (ListViewItem Item in Items)
            {
                if (Item.Selected)
                {
                    Item.Selected = false;
                }
            }
        }

        public int GetCheckCount()
        {
            int Count = 0;
            foreach (ListViewItem Item in Items)
            {
                if (Item.Checked)
                {
                    Count += 1;
                }
            }
            return Count;
        }

        public void ClearChecks()
        {
            foreach (ListViewItem Item in Items)
            {
                if (Item.Checked)
                {
                    Item.Checked = false;
                }
            }
        }

        public void CheckAll()
        {
            foreach (ListViewItem Item in Items)
            {
                if (!Item.Checked)
                {
                    Item.Checked = true;
                }
            }
        }

        public void Bind()
        {

            if (Columns.Count == 0)
            {
                m_ColumnEx = new ColumnHeaderEx[0];
                return;
            }

            ColumnHeaderEx[] SavedColumns;
            SavedColumns = new ColumnHeaderEx[0];

            if (m_ColumnEx.Length > 0)
            {
                SavedColumns = new ColumnHeaderEx[Columns.Count];
                Array.Copy(m_ColumnEx, SavedColumns, m_ColumnEx.Length);
            }

            m_ColumnEx = new ColumnHeaderEx[Columns.Count];

            for (int I = 0, loopTo = Columns.Count - 1; I <= loopTo; I++)
            {
                m_ColumnEx[I] = _findColumnEx(SavedColumns, Columns[I]);
                if (m_ColumnEx[I] is null)
                {
                    m_ColumnEx[I] = new ColumnHeaderEx();
                    m_ColumnEx[I].Column = Columns[I];
                    m_ColumnEx[I].Sorting = SortOrder.None;
                    m_ColumnEx[I].SortType = m_DefaultSortType;
                    m_ColumnEx[I].Weight = 0f;
                }
            }
        }

        public ColumnHeaderEx GetColumnEx(int Index)
        {
            // Bind()
            return _findColumnEx(m_ColumnEx, Columns[Index]);
        }

        /// <summary>
        /// Add a control to the ListView
        /// </summary>
        /// <param name="c">Control to be added</param>
        /// <param name="col">Index of column</param>
        /// <param name="row">Index of row</param>
        public void AddEmbeddedControl(Control c, int col, int row)
        {
            AddEmbeddedControl(c, col, row, DockStyle.Fill);
        }
        /// <summary>
        /// Add a control to the ListView
        /// </summary>
        /// <param name="c">Control to be added</param>
        /// <param name="col">Index of column</param>
        /// <param name="row">Index of row</param>
        /// <param name="dock">Location and resize behavior of embedded control</param>
        public void AddEmbeddedControl(Control c, int col, int row, DockStyle dock)
        {
            if (c is null)
            {
                throw new ArgumentNullException();
            }
            if (col >= Columns.Count || row >= Items.Count)
            {
                throw new ArgumentOutOfRangeException();
            }

            EmbeddedControl ec;
            ec.Control = c;
            ec.Column = col;
            ec.Row = row;
            ec.Dock = dock;
            ec.Item = Items[row];

            _embeddedControls.Add(ec);
            c.Click += _embeddedControl_Click;

            // Add a Click event handler to select the ListView row when an embedded control is clicked

            Controls.Add(c);
        }

        /// <summary>
        /// Remove a control from the ListView
        /// </summary>
        /// <param name="c">Control to be removed</param>
        public void RemoveEmbeddedControl(Control c)
        {
            if (c is null)
            {
                throw new ArgumentNullException();
            }
            for (int i = 0, loopTo = _embeddedControls.Count - 1; i <= loopTo; i++)
            {

                EmbeddedControl ec = (EmbeddedControl)_embeddedControls[i];
                if (ReferenceEquals(ec.Control, c))
                {
                    c.Click -= _embeddedControl_Click;
                    Controls.Remove(c);
                    _embeddedControls.RemoveAt(i);
                    return;
                }
            }
            throw new Exception("Control not found!");
        }

        /// <summary>
        /// Retrieve the control embedded at a given location
        /// </summary>
        /// <param name="col">Index of Column</param>
        /// <param name="row">Index of Row</param>
        /// <returns>Control found at given location or null if none assigned.</returns>
        public Control GetEmbeddedControl(int col, int row)
        {
            foreach (EmbeddedControl ec in _embeddedControls)
            {
                if (ec.Row == row && ec.Column == col)
                {
                    return ec.Control;
                }
            }

            return null;
        }

        #endregion

        #region Public Properties

        [DefaultValue(View.Details)]
        public new View View
        {
            get
            {
                return base.View;
            }
            set
            {
                // Embedded controls are rendered only when we're in Details mode
                foreach (EmbeddedControl ec in _embeddedControls)
                    ec.Control.Visible = value == View.Details;

                base.View = value;
            }
        }

        [DefaultValue(ListViewExTooltipStyle.None)]
        public ListViewExTooltipStyle TooltipStyle
        {
            get
            {
                if (m_Tooltip is not null)
                {
                    return m_TooltipStyle;
                }

                return default;
            }
            set
            {
                if (value == ListViewExTooltipStyle.None)
                {
                    if (m_Tooltip is not null)
                    {
                        m_Tooltip.Dispose();
                    }
                }
                else
                {
                    if (m_Tooltip is null)
                    {
                        m_Tooltip = new ToolTip();
                    }
                    m_Tooltip.IsBalloon = value == ListViewExTooltipStyle.Ballon;
                    m_Tooltip.AutoPopDelay = 2000;
                    m_Tooltip.InitialDelay = 3000;
                    m_Tooltip.ReshowDelay = 3000;
                    // Force the ToolTip text to be displayed whether or not the form is active.
                    m_Tooltip.ShowAlways = true;
                }
                m_TooltipStyle = value;
            }
        }

        [DefaultValue(ListViewExSortType.Automatic)]
        public ListViewExSortType DefaultSortType
        {
            get
            {
                return m_DefaultSortType;
            }
            set
            {
                m_DefaultSortType = value;
            }
        }

        #endregion

        #region Overidables
        protected override void OnMouseDoubleClick(MouseEventArgs e)
        {
            ListViewHitTestInfo HitTestInfo;
            HitTestInfo = HitTest(e.X, e.Y);
            if (HitTestInfo.Item is null)
            {
                base.OnMouseDoubleClick(e);
            }
            else
            {
                ItemDoubleClick?.Invoke(HitTestInfo.Item);
            }
        }

        protected override void OnMouseClick(MouseEventArgs e)
        {
            ListViewHitTestInfo HitTestInfo;
            HitTestInfo = HitTest(e.X, e.Y);
            if (HitTestInfo.Item is not null)
            {
                if (e.Button == MouseButtons.Left)
                {
                    ItemLeftClick?.Invoke(HitTestInfo.Item, HitTestInfo.SubItem);
                    return;
                }
                else if (e.Button == MouseButtons.Right)
                {
                    ItemRightClick?.Invoke(HitTestInfo.Item, new Point(e.X, e.Y));
                    return;
                }
            }
            base.OnMouseClick(e);
        }

        private int _OnMouseMove_MouseX = default;
        private int _OnMouseMove_MouseY = default;

        protected override void OnMouseMove(MouseEventArgs e)
        {
            // Static counter As Integer = 0
            ListViewHitTestInfo HitTestInfo;

            HitTestInfo = HitTest(e.X, e.Y);

            if (HitTestInfo.Item is null | HitTestInfo.SubItem is null)
            {
                base.OnMouseMove(e);
            }
            else
            {
                if (_OnMouseMove_MouseX == e.X & _OnMouseMove_MouseY == e.Y)
                {
                    base.OnMouseMove(e);
                    return;
                }
                _OnMouseMove_MouseX = e.X;
                _OnMouseMove_MouseY = e.Y;
                // counter += 1
                // Debug.Print("test " & counter)
                string TitleText = HitTestInfo.Item.Text;
                string ToolText = HitTestInfo.SubItem.Text;
                ShowTooltip?.Invoke(HitTestInfo.Item, ref TitleText, ref ToolText);
                if (string.IsNullOrEmpty(TitleText) & string.IsNullOrEmpty(ToolText))
                {
                    base.OnMouseMove(e);
                }
                else if (m_TooltipStyle != ListViewExTooltipStyle.None)
                {
                    // m_Tooltip.Active = True
                    if (!string.IsNullOrEmpty(TitleText))
                    {
                        m_Tooltip.ToolTipTitle = TitleText;
                    }
                    if (!string.IsNullOrEmpty(ToolText))
                    {
                        m_Tooltip.SetToolTip(this, ToolText);
                    }
                }
            }
        }

        protected override void OnColumnClick(ColumnClickEventArgs e)
        {

            Bind();

            var ColumnEx = _findColumnEx(m_ColumnEx, Columns[e.Column]);

            if (ColumnEx.SortType == ListViewExSortType.None)
            {
                base.OnColumnClick(e);
            }
            else
            {
                ListViewExSortType SortType;
                if (ColumnEx.SortType == ListViewExSortType.Automatic)
                {
                    SortType = _getAutoSortType(e.Column);
                }
                else
                {
                    SortType = ColumnEx.SortType;
                }
                if (ColumnEx.Sorting != SortOrder.Ascending)
                {
                    ColumnEx.Sorting = SortOrder.Ascending;
                }
                else
                {
                    ColumnEx.Sorting = SortOrder.Descending;
                }

                // Dim ColHeader As ColumnHeader = MyBase.Columns(e.Column)
                ListViewItemSorter = new ListViewItemComparer(e.Column, SortType, ColumnEx.Sorting);
                Sort();
            }
        }

        protected override void OnSizeChanged(EventArgs e)
        {
            // MyBase.OnSizeChanged(e)
            // MyBase.AutoResizeColumns(ColumnHeaderAutoResizeStyle.HeaderSize)
        }

        protected override void OnColumnReordered(ColumnReorderedEventArgs e)
        {
            // Bind()
            base.OnColumnReordered(e);
        }

        protected override void WndProc(ref Message m)
        {
            switch (m.Msg)
            {
                case WM_PAINT:
                    {
                        if (View != View.Details)
                        {
                            break;
                        }

                        // Calculate the position of all embedded controls
                        foreach (EmbeddedControl ec in _embeddedControls)
                        {
                            var rc = GetSubItemBounds(ec.Item, ec.Column);

                            if (HeaderStyle != ColumnHeaderStyle.None && rc.Top < Font.Height)
                            {
                                // Control overlaps ColumnHeader
                                ec.Control.Visible = false;
                                continue;
                            }
                            else
                            {
                                ec.Control.Visible = true;
                            }

                            switch (ec.Dock)
                            {
                                case DockStyle.Fill:
                                    {
                                        break;
                                    }
                                case DockStyle.Top:
                                    {
                                        rc.Height = ec.Control.Height;
                                        break;
                                    }
                                case DockStyle.Left:
                                    {
                                        rc.Width = ec.Control.Width;
                                        break;
                                    }
                                case DockStyle.Bottom:
                                    {
                                        rc.Offset(0, rc.Height - ec.Control.Height);
                                        rc.Height = ec.Control.Height;
                                        break;
                                    }
                                case DockStyle.Right:
                                    {
                                        rc.Offset(rc.Width - ec.Control.Width, 0);
                                        rc.Width = ec.Control.Width;
                                        break;
                                    }
                                case DockStyle.None:
                                    {
                                        rc.Size = ec.Control.Size;
                                        break;
                                    }
                            }

                            // Set embedded control's bounds
                            ec.Control.Bounds = rc;
                        }
                        break;
                    }
            }
            base.WndProc(ref m);
        }

        #endregion

        #region Constructors
        public ListViewEx()
        {
            // This call is required by the Windows Form Designer.
            InitializeComponent();
            // Add any initialization after the InitializeComponent() call.
            m_TooltipStyle = ListViewExTooltipStyle.None;
            m_ColumnEx = new ColumnHeaderEx[0];
            // Bind()
        }
        #endregion

        #region Private/Protected Methods
        private ListViewExSortType _getAutoSortType(int column)
        {
            string ItemText;
            int[] TypeCount = new int[] { 0, 0, 0, 0, 0, 0 };
            var TypeRank = new int[5];
            const int StringIndex = 0;
            const int PercentIndex = 1;
            const int NumericIndex = 2;
            const int CurrencyIndex = 3;
            const int DateTimeIndex = 4;
            const int NullTextIndex = 5;

            var dt = DateTime.MinValue;
            double num = 0d;

            if (Items.Count < 2)
            {
                return ListViewExSortType.Text;
            }

            foreach (ListViewItem Item in Items)
            {
                try
                {
                    ItemText = Item.SubItems[column].Text.Trim();
                }
                catch
                {
                    ItemText = string.Empty;
                }
                if (string.IsNullOrEmpty(ItemText))
                {
                    TypeCount[NullTextIndex] += 1;
                }
                else if (double.TryParse(ItemText, out num))
                {
                    TypeCount[NumericIndex] += 1;
                }
                else if (DateTime.TryParse(ItemText, out dt))
                {
                    TypeCount[DateTimeIndex] += 1;
                }
                else if (double.TryParse(ItemText.Replace("%", ""), out num))
                {
                    TypeCount[PercentIndex] += 1;
                }
                else if (double.TryParse(ItemText.Replace("$", ""), out num))
                {
                    TypeCount[CurrencyIndex] += 1;
                }
                else
                {
                    TypeCount[StringIndex] += 1;
                }
            }

            // don't copy element of nullTextIndex
            Array.Copy(TypeCount, TypeRank, 5);

            Array.Sort(TypeRank);
            for (int i = 0; i <= 4; i++)
            {
                if (TypeRank[4] == TypeCount[i])
                {
                    // If (TypeCount(NullTextIndex) + TypeCount(i)) / MyBase.Items.Count > 0.75 Then
                    switch (i)
                    {
                        case PercentIndex:
                            {
                                return ListViewExSortType.Percent;
                            }
                        case NumericIndex:
                            {
                                return ListViewExSortType.Numeric;
                            }
                        case CurrencyIndex:
                            {
                                return ListViewExSortType.Currency;
                            }
                        case DateTimeIndex:
                            {
                                return ListViewExSortType.DateTime;
                            }
                        case StringIndex:
                            {
                                return ListViewExSortType.Text;
                            }
                    }
                    // Else
                    // Return ListViewExSortType.Text
                    // End If
                }
            }
            return ListViewExSortType.Text;
        }

        private ColumnHeaderEx _findColumnEx(ColumnHeaderEx[] columns, ColumnHeader column)
        {
            for (int i = 0, loopTo = columns.Length - 1; i <= loopTo; i++)
            {
                if (columns[i].Column.Equals(column))
                {
                    return columns[i];
                }
            }
            return null;
        }

        /// <summary>
        /// Retrieve the order in which columns appear
        /// </summary>
        /// <returns>Current display order of column indices</returns>
        protected int[] GetColumnOrder()
        {
            var lPar = Marshal.AllocHGlobal(Marshal.SizeOf(typeof(int)) * Columns.Count);

            var res = SendMessage(Handle, LVM_GETCOLUMNORDERARRAY, new IntPtr(Columns.Count), lPar);
            if (res.ToInt32() == 0)
            {
                // Something went wrong
                Marshal.FreeHGlobal(lPar);
                return null;
            }

            int[] order = new int[Columns.Count];
            Marshal.Copy(lPar, order, 0, Columns.Count);

            Marshal.FreeHGlobal(lPar);

            return order;
        }

        /// <summary>
        /// Retrieve the bounds of a ListViewSubItem
        /// </summary>
        /// <param name="Item">The Item containing the SubItem</param>
        /// <param name="SubItem">Index of the SubItem</param>
        /// <returns>Subitem's bounds</returns>
        protected Rectangle GetSubItemBounds(ListViewItem Item, int SubItem)
        {
            var subItemRect = Rectangle.Empty;

            if (Item is null)
            {
                throw new ArgumentNullException("Item");
            }

            int[] order = GetColumnOrder();
            if (order is null)
            {
                return subItemRect;
                // No Columns
            }

            if (SubItem >= order.Length)
            {
                throw new IndexOutOfRangeException($"SubItem {SubItem} out of range");
            }

            // Retrieve the bounds of the entire ListViewItem (all subitems)
            var lviBounds = Item.GetBounds(ItemBoundsPortion.Entire);
            int subItemX = lviBounds.Left;

            // Calculate the X position of the SubItem.
            // Because the columns can be reordered we have to use Columns[order[i]] instead of Columns[i] !
            ColumnHeader col;
            int i = -1;
            for (i = 0; i < order.Length; i++)
            {
                col = Columns[order[i]];
                if (col.Index == SubItem)
                {
                    break;
                }
                subItemX += col.Width;
            }

            subItemRect = new Rectangle(subItemX, lviBounds.Top, Columns[order[i]].Width, lviBounds.Height);

            return subItemRect;
        }

        private void _embeddedControl_Click(object sender, EventArgs e)
        {
            // When a control is clicked the ListViewItem holding it is selected
            foreach (EmbeddedControl ec in _embeddedControls)
            {
                if (ReferenceEquals(ec.Control, (Control)sender))
                {
                    SelectedItems.Clear();
                    ec.Item.Selected = true;
                }
            }
        }

        #endregion


    }

    // Implements the manual sorting of items by columns.
    internal class ListViewItemComparer : IComparer
    {

        private int m_ColIndex;
        private ListViewExSortType m_SortType;
        private int m_Sorting;

        public ListViewItemComparer(int column, ListViewExSortType SortType, SortOrder Sorting)
        {
            m_ColIndex = column;
            m_SortType = SortType;
            if (Sorting == SortOrder.None)
            {
                m_Sorting = 0;
            }
            else
            {
                m_Sorting = Sorting == SortOrder.Ascending ? 1 : -1;
            }
        }

        private int _compare(string Str1, string Str2)
        {
            if (m_SortType == ListViewExSortType.TextStrict)
            {
                return string.Compare(Str1, Str2);
            }

            Str1 = Str1.Trim().ToLower();
            Str2 = Str2.Trim().ToLower();

            if (m_SortType == ListViewExSortType.Text)
            {
                return string.Compare(Str1, Str2);
            }

            switch (m_SortType)
            {
                // Case ListViewExSortType.Automatic
                case ListViewExSortType.DateTime:
                    {
                        DateTime d1, d2;
                        if (DateTime.TryParse(Str1, out d1))
                        {
                            if (DateTime.TryParse(Str2, out d2))
                            {
                                return DateTime.Compare(d1, d2);
                            }
                            else
                            {
                                return 1;
                            }
                        }
                        else
                        {
                            return -1;
                        }

                        break;
                    }
                case ListViewExSortType.Currency:
                    {
                        Str1 = Str1.Replace("$", "");
                        Str2 = Str2.Replace("$", "");
                        break;
                    }
                case ListViewExSortType.Percent:
                    {
                        Str1 = Str1.Replace("%", "");
                        Str2 = Str2.Replace("%", "");
                        break;
                    }
                case ListViewExSortType.Numeric:
                    {
                        break;
                    }

                default:
                    {
                        throw new SystemException("Invalid sort type");
                    }
            }

            Str1 = Str1.Trim();
            Str2 = Str2.Trim();

            double num1, num2;
            if (double.TryParse(Str1, out num1))
            {
                if (double.TryParse(Str2, out num2))
                {
                    return num1.CompareTo(num2);
                }
                else
                {
                    return 1;
                }
            }
            else
            {
                return -1;
            }

        }

        public int Compare(object x, object y)
        {
            int result;
            if (m_Sorting != 0 & m_ColIndex < ((ListViewItem)x).SubItems.Count & m_ColIndex < ((ListViewItem)y).SubItems.Count)
            {
                result = _compare(((ListViewItem)x).SubItems[m_ColIndex].Text, ((ListViewItem)y).SubItems[m_ColIndex].Text);
                result = m_Sorting * result;
            }
            else
            {
                result = ((ListViewItem)x).Index - ((ListViewItem)y).Index;
            }
            return result;
        }

    }

    public class ColumnHeaderEx
    {

        private ColumnHeader m_Column;
        private float m_Weight;
        private SortOrder m_Sorting;
        private ListViewExSortType m_SortType;

        public ColumnHeader Column
        {
            get
            {
                return m_Column;
            }
            set
            {
                m_Column = value;
            }
        }

        public float Weight
        {
            get
            {
                return m_Weight;
            }
            set
            {
                m_Weight = value;
            }
        }

        public SortOrder Sorting
        {
            get
            {
                return m_Sorting;
            }
            set
            {
                m_Sorting = value;
            }
        }

        public ListViewExSortType SortType
        {
            get
            {
                return m_SortType;
            }
            set
            {
                m_SortType = value;
            }
        }

    }
}
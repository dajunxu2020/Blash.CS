using System.Diagnostics;
using System.Text.RegularExpressions;


namespace WPSNET.Common
{
    public static class ControlExtensions
    {

        public static void SetBounds(this Control c, int x, int y)
        {
            c.SetBounds(x, y, c.Width, c.Height);
        }
        public static void SetBounds(this Control c, int x, int y, int width)
        {
            c.SetBounds(x, y, width, c.Height);
        }

        public static int Index(this Control c, string? Pattern = null)
        {
            Regex rgs = new Regex("_(\\d+)$", RegexOptions.IgnoreCase | RegexOptions.Singleline | RegexOptions.Compiled);
            if (Pattern != null)
            {
                rgs = new Regex($"{Pattern}_(\\d+)$", RegexOptions.IgnoreCase | RegexOptions.Singleline);
            }
            Match m = rgs.Match(c.Name);
            if (m == null || !m.Success) { return -1; }
            return int.Parse(m.Groups[1].Value);
        }



        public static void AutoResize(this ComboBox cb, int MaxLimit = 0)
        {

            if (cb.Items.Count == 0) cb.DropDownWidth = cb.Width;
            else
            {
                int maxWidth = int.MinValue;
                for (int i = 0; i < cb.Items.Count; i++)
                {
                    maxWidth = Math.Max(maxWidth, TextRenderer.MeasureText(cb.GetItemText(cb.Items[i]), cb.Font).Width);
                }
                if (cb.Items.Count > cb.MaxDropDownItems) maxWidth += SystemInformation.VerticalScrollBarWidth;
                if (MaxLimit > 0)
                    cb.DropDownHeight = Math.Min(MaxLimit, maxWidth);
                else
                    cb.DropDownWidth = maxWidth;
            }

        }

        public static void SetSelectedIndex<T, V>(this ComboBox cb, string PropName, V PropValue)
        {
            List<T>? list = cb.DataSource as List<T>;
            if (list == null)
                cb.SelectedIndex = -1;
            else
                cb.SelectedIndex = list.FindIndex(x => typeof(T).GetProperty(PropName).GetValue(x).Equals(PropValue));
        }

        public static void SetMinimumWidth(this Form f)
        {
            f.MaximumSize = new Size(f.Width, Screen.PrimaryScreen.Bounds.Height);
            f.MinimumSize = new Size(f.Width, f.Height);
        }

        public static void SetMinimumHeight(this Form f)
        {
            f.MaximumSize = new Size(Screen.PrimaryScreen.Bounds.Width, f.Height);
            f.MinimumSize = new Size(f.Width, f.Height);
        }

        public static void SetMinimumSize(this Form f)
        {
            f.MaximumSize = new Size(Screen.PrimaryScreen.Bounds.Width, Screen.PrimaryScreen.Bounds.Height);
            f.MinimumSize = new Size(f.Width, f.Height);
        }


        public static void ChangeEditModeToOnPropertyChanged(this DataGridView gv)
        {
            gv.CurrentCellDirtyStateChanged += (sender, args) =>
            {
                gv.CommitEdit(DataGridViewDataErrorContexts.Commit);
                if (gv.CurrentCell == null)
                    return;
                if (gv.CurrentCell.EditType != typeof(DataGridViewTextBoxEditingControl))
                    return;
                gv.BeginEdit(false);
                var textBox = (TextBox)gv.EditingControl;
                textBox.SelectionStart = textBox.Text.Length;
            };
        }
        public static void Center(this Control controlToCenter, Control? parent = null)
        {

            if (parent != null)
                parent = controlToCenter.Parent;
            Debug.Assert(parent != null);

            // Center horizontally: (Parent Width - Control Width) / 2
            int x = (parent.ClientSize.Width - controlToCenter.Width) / 2;
            // Center vertically: (Parent Height - Control Height) / 2
            int y = (parent.Height - controlToCenter.Height) / 2;
            controlToCenter.Location = new Point(x, y);

            // Set Anchor to None so the designer doesn't interfere with the programmatic location
            //controlToCenter.Anchor = AnchorStyles.None;
        }

        public static void CenterText(this ComboBox comboBox)
        {
            comboBox.DrawMode = DrawMode.OwnerDrawFixed;
            int cachedMaxWidth = -1;

            comboBox.DropDown += (s, e) => cachedMaxWidth = -1;

            comboBox.DrawItem += (s, e) =>
            {
                e.DrawBackground();
                if (e.Index >= 0)
                {
                    string text = comboBox.GetItemText(comboBox.Items[e.Index]);

                    if ((e.State & DrawItemState.ComboBoxEdit) != 0)
                    {
                        TextRenderer.DrawText(e.Graphics, text, e.Font, e.Bounds, e.ForeColor,
                            TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
                    }
                    else
                    {
                        if (cachedMaxWidth < 0)
                        {
                            cachedMaxWidth = 0;
                            for (int i = 0; i < comboBox.Items.Count; i++)
                            {
                                var size = TextRenderer.MeasureText(comboBox.GetItemText(comboBox.Items[i]), e.Font);
                                if (size.Width > cachedMaxWidth) cachedMaxWidth = size.Width;
                            }
                        }
                        int offset = (e.Bounds.Width - cachedMaxWidth) / 2;
                        if (offset < 0) offset = 0;
                        var bounds = new Rectangle(e.Bounds.X + offset, e.Bounds.Y, e.Bounds.Width - offset, e.Bounds.Height);
                        TextRenderer.DrawText(e.Graphics, text, e.Font, bounds, e.ForeColor,
                            TextFormatFlags.Left | TextFormatFlags.VerticalCenter);
                    }
                }
                e.DrawFocusRectangle();
            };
        }
    }
}

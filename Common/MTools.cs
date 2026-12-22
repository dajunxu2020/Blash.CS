using System.Data;
using System.Data.OleDb;
using System.Diagnostics;
using WPSNET.Common;

namespace Blash
{
    static class MTools
    {
        public const double PI = 3.14159265358979d;

        public static DateTime TimePart(DateTime dateIn) =>
            new DateTime(1, 1, 1, dateIn.Hour, dateIn.Minute, dateIn.Second);

        public static int AddDtToList(DataTable dt, ComboBox list, string tx, string id = "")
        {
            if (dt.Rows.Count == 0) return 0;

            int count = 0;
            foreach (DataRow dr in dt.Rows)
            {
                string itemText = (GetItemValue(dr[tx], string.Empty) as string ?? "").Trim();
                if (!string.IsNullOrEmpty(itemText))
                {
                    count++;
                    int itemData = string.IsNullOrEmpty(id) ? count : (int)dr[id];
                    list.Items.Add(new VbListItem(itemText, itemData));
                }
            }
            SetComboBox(list);
            return count;
        }

        public static int FindListIndex(ComboBox cbo, object itemObj)
        {
            if (cbo.Items.Count == 0) return -1;

            string itemText  = itemObj?.ToString() ?? "";
            bool numberItem  = int.TryParse(itemText, out int itemData);
            foreach (VbListItem item in cbo.Items)
            {
                if (!numberItem)
                {
                    if ((item.ItemText ?? "") == itemText) return cbo.Items.IndexOf(item);
                }
                else if (item.ItemData == itemData)
                {
                    return cbo.Items.IndexOf(item);
                }
            }
            return -1;
        }

        public static void SetComboBox(ComboBox cbo)
        {
            cbo.DisplayMember = "ItemText";
            cbo.ValueMember   = "ItemData";
        }

        public static int GetItemData(ComboBox cbo, int index)
        {
            if (index < 0 || index > cbo.Items.Count - 1) return 0;
            return ((VbListItem)cbo.Items[index]).ItemData;
        }

        public static void SetItemData(ComboBox cbo, int index, int itemData) =>
            ((VbListItem)cbo.Items[index]).ItemData = itemData;

        public static void OpenHtmInBrowser(string urlHtml)
        {
            var proc = Process.Start(urlHtml);
            try { proc?.WaitForExit(3000); } catch { }
        }

        public static object GetItemValue(object item, object defVal = null)
        {
            try   { return item is DBNull && defVal != null ? defVal : item; }
            catch { return defVal; }
        }

        public static object GetItemValue(DataRow dr, string key, object defVal)
        {
            try
            {
                var item = dr[key];
                return item is DBNull && defVal != null ? defVal : item;
            }
            catch { return defVal; }
        }

        public static string FmtData(object data, string fmt, string defVal = "")
        {
            try   { return data is DBNull ? defVal : ((IFormattable)data).ToString(fmt, null); }
            catch { return defVal; }
        }

        public static string FmtRowItem(object val, string fmt, string defVal = "") =>
            FmtData(val, fmt, defVal);

        public static string FmtQuote(decimal quote)
        {
            if (quote == 0m) return "";
            string retVal = quote.ToString("0.00");
            return retVal.Length < 4 ? retVal.PadLeft(4) : retVal;
        }

        public static string FmtDate(DateTime tradeDate, string fmt = "MM/dd/yyyy") =>
            tradeDate.IsValid() ? tradeDate.ToString(fmt) : "";

        public static string FmtLong(int num) => num != 0 ? num.ToString() : "0";

        public static string FmtSignedNum(float num, string fmt) =>
            num < 0 ? num.ToString(fmt) : "+" + num.ToString(fmt);

        public static string FmtNumber(object num, short width = 5, string fmt = "")
        {
            string retVal = string.IsNullOrEmpty(fmt)
                ? num?.ToString() ?? ""
                : ((IFormattable)num).ToString(fmt, null);
            return retVal.Length < width ? retVal.PadLeft(width) : retVal;
        }

        // week number since 1/1/1995
        public static int Week(DateTime d) => (d - new DateTime(1995, 1, 1)).Days / 7;

        public static void AddListItem(ComboBox cbo, string text, int value) =>
            cbo.Items.Insert(cbo.Items.Count, new VbListItem(text, value));

        public static void AddListItem<T>(ComboBox cbo, string text, T value) where T : Enum =>
            AddListItem(cbo, text, Convert.ToInt32(value));

        public static void AddSubItem(ListViewItem item, int index, string value)
        {
            for (int i = item.SubItems.Count; i <= index; i++)
                item.SubItems.Insert(i, new ListViewItem.ListViewSubItem(null, ""));
            item.SubItems[index].Text = value;
        }

        public static string ByteArrayToString(byte[] data)
        {
            var sb = new System.Text.StringBuilder();
            foreach (byte b in data)
                if (b < 127) sb.Append((char)b);
            return sb.ToString();
        }

        public static int ParseIndex(string controlName)
        {
            int pos = controlName.LastIndexOf('_');
            if (pos < 0) throw new FormatException("Not an indexed control object.");
            return int.Parse(controlName.Substring(pos + 1));
        }

        public static int AddControls(Control container, string prefix, Control[] controlArray)
        {
            int prefixLen = prefix.Length;
            int retVal    = 0;
            foreach (Control ctl in container.Controls)
            {
                int pos = ctl.Name.IndexOf(prefix);
                if (pos >= 0 && int.TryParse(ctl.Name.Substring(pos + prefixLen), out int index))
                {
                    controlArray[index] = ctl;
                    retVal++;
                }
            }
            return retVal;
        }

        public static void OpenTextWindow(string text)
        {
            const string TextPath = @"c:\temp\dump.txt";
            File.WriteAllText(TextPath, text);
            Process.Start("notepad.exe", $"\"{TextPath}\"");
        }

        public static OleDbDataReader GetDataReader(OleDbConnection cnn, string cmdText)
        {
            var cmd = new OleDbCommand(cmdText, cnn);
            return cmd.ExecuteReader();
        }

        public static void DisposeDbObject(object connectObject)
        {
            if (connectObject is OleDbCommand oleCmd)
            {
                oleCmd.Connection?.Close();
            }
            else if (connectObject is OleDbConnection oleCnn)
            {
                oleCnn.Close();
                oleCnn.Dispose();
            }
            else if (connectObject is OleDbDataAdapter da)
            {
                da.SelectCommand?.Connection?.Close();
                da.UpdateCommand?.Connection?.Close();
                da.InsertCommand?.Connection?.Close();
                da.Dispose();
            }
        }

        public static float ParseNum(object numObj, float defVal = 0f) =>
            float.TryParse(numObj?.ToString(), out float result) ? result : defVal;

        private class ControlCompare : IComparer<Control>
        {
            public int Compare(Control x, Control y)
            {
                if (x is null) return 1;
                if (y is null) return -1;
                return ParseIndex(x.Name) - ParseIndex(y.Name);
            }
        }
    }
}

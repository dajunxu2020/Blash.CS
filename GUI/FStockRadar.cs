using Stock;
using System.Data;
using UI;
using WPSNET.Common;

namespace Blash
{
    internal partial class FStockRadar : FormExt
    {
        private const short SCANNER_LB = 1;
        private const short SCANNER_DAY = 2;
        private const short SCANNER_UB = 3;
        private const short SCANNER_05DAY = 4;
        private const short SCANNER_20DAY = 5;
        private const short SCANNER_WEIGHT = 6;
        private const short SCANNER_SECTOR = 7;
        private const short SCANNER_INDUSTRY = 8;
        private const short SCANNER_BAR = 9;
        private const short SCANNER_OPEN = 10;
        private const short SCANNER_HIGH = 11;
        private const short SCANNER_LOW = 12;
        private const short SCANNER_VOLUME = 13;
        private const short SCANNER_BID = 14;
        private const short SCANNER_ASK = 15;
        private const short SCANNER_SIGNAL = 16;
        private const short SCANNER_LAST = 17;
        private const short SCANNER_CHANGE = 18;

        private ListViewItem[] m_ListItems;
        private int m_ItemCount = 0;

        private delegate void _updateListInvoker(Blash.TickQuotes tq);

        private Blash.StreamerQuotesHandler m_StreamerHandler;

        private bool m_Locked;

        private void _processTickQuotes(Blash.TickQuotes tq)
        {
            if (InvokeRequired)
                Invoke(new _updateListInvoker(_doUpdateList), new object[] { tq });
            else
                _doUpdateList(tq);
        }

        private void _setupWatchLists()
        {
            MTools.SetComboBox(cboWatchLists);
            cboWatchLists.Items.Clear();
            MBlash.SetupWatchTypes(cboWatchLists);
        }

        private void cmdClose_Click(object sender, EventArgs e) => Close();

        private void cmdScan_Click(object sender, EventArgs e) => _updateList();

        private void lvxScanner_ItemDoubleClick(ListViewItem Item)
        {
            MBlash.OpenStockWin(Item.Text, "FChart", true);
        }

        private void lvxScanner_ItemRightClick(ListViewItem Item, Point Pt)
        {
            Form argWinObj = this;
            MBlash.ShowPopupMenu(argWinObj, Item.Text);
        }

        private void FStockRadar_FormClosing(object sender, FormClosingEventArgs e)
        {
            MBlash.ActiveStreamer().Detach(m_StreamerHandler);
            tmrScanner.Dispose();
        }

        private void FStockRadar_Load(object sender, EventArgs e)
        {
            lvwScanner.TooltipStyle = ListViewExTooltipStyle.None;
            lvwScanner.ContextMenuStrip = MBlash.g_BlashWin.msContextPopup;
        }

        private void _initItems(int capacity = 0)
        {
            if (capacity <= 0) capacity = 100;
            m_ListItems = new ListViewItem[capacity];
            m_ItemCount = 0;
            lvwScanner.Items.Clear();
        }

        private void _setItems()
        {
            if (m_ItemCount < m_ListItems.Length)
                Array.Resize(ref m_ListItems, m_ItemCount);
            lvwScanner.Items.AddRange(m_ListItems);
        }

        private void _setPriceWeight(ListViewItem item, int indexWgt, int indexSig, DataRow dr)
        {
            var simpleSl = PriceLevels.GetSimpleList(MBlash.GetSecurityPriceLevels(dr));
            var itemEx = (Dictionary<string, object>)item.Tag;
            itemEx.Add("PriceLevels", simpleSl);
            _updatePriceWeight(item, indexWgt, indexSig, dr.Value<float>("close", 0f), dr.Value<float>("high", 0f), dr.Value<float>("low", 0f));
        }

        private void _updatePriceWeight(ListViewItem item, int indexWgt, int indexSig, float price, float high, float low)
        {
            var itemEx = (Dictionary<string, object>)item.Tag;
            var sl = (SortedList<float, int>)itemEx["PriceLevels"];

            float maxWeight = 0f, maxSignal = 0f;
            foreach (float key in sl.Keys)
            {
                float w = sl[key];
                if (key >= low * 0.99f && key <= high * 1.01f && w > maxWeight)
                    maxWeight = w;
                if (price >= key * 0.995f && price <= key * 1.005f && w > maxSignal)
                    maxSignal = w;
            }
            MTools.AddSubItem(item, indexWgt, maxWeight == 0f ? "" : maxWeight.ToString());
            MTools.AddSubItem(item, indexSig, maxSignal == 0f ? "" : maxSignal.ToString());
        }

        private void _addItem(DataRow dr)
        {
            Text = $"Market Radar: {m_ItemCount + 1}";

            if (m_ListItems.Length == m_ItemCount)
                Array.Resize(ref m_ListItems, m_ItemCount + 100);

            var item = new ListViewItem(dr.GetString("stock"));
            item.UseItemStyleForSubItems = false;
            MTools.AddSubItem(item, SCANNER_LAST, MTools.FmtQuote(dr.Value<decimal>("close", 0m)));
            MTools.AddSubItem(item, SCANNER_BID, MTools.FmtQuote(dr.Value<decimal>("close", 0m)));
            MTools.AddSubItem(item, SCANNER_ASK, MTools.FmtQuote(dr.Value<decimal>("close", 0m)));
            MTools.AddSubItem(item, SCANNER_OPEN, MTools.FmtQuote(dr.Value<decimal>("open", 0m)));
            MTools.AddSubItem(item, SCANNER_HIGH, MTools.FmtQuote(dr.Value<decimal>("high", 0m)));
            MTools.AddSubItem(item, SCANNER_LOW, MTools.FmtQuote(dr.Value<decimal>("low", 0m)));
            MTools.AddSubItem(item, SCANNER_VOLUME, dr.GetString("volume"));
            MTools.AddSubItem(item, SCANNER_BAR, $"{dr.Value<float>("barsize01d", 0f) * 100:0.0}");
            MTools.AddSubItem(item, SCANNER_SECTOR, dr.GetString("sector"));
            MTools.AddSubItem(item, SCANNER_INDUSTRY, dr.GetString("industry"));
            MTools.AddSubItem(item, SCANNER_20DAY, dr.Value<float>("level20", 0f).ToString("0.0"));
            MTools.AddSubItem(item, SCANNER_05DAY, dr.Value<float>("level05", 0f).ToString("0.0"));
            MTools.AddSubItem(item, SCANNER_LB, dr.Value<float>("low01", 0f).ToString("0.0"));
            MTools.AddSubItem(item, SCANNER_DAY, dr.Value<float>("level01", 0f).ToString("0.0"));
            MTools.AddSubItem(item, SCANNER_UB, dr.Value<float>("high01", 0f).ToString("0.0"));
            MTools.AddSubItem(item, SCANNER_CHANGE, dr.Value<float>("change", 0f).ToString("0.0"));

            var itemEx = new Dictionary<string, object>
            {
                ["last"] = dr["close"],
                ["earndate"] = dr.IsNull("earndate") ? null : dr["earndate"],
                ["ub20"] = dr.IsNull("ub20") ? (object)0f : dr["ub20"],
                ["lb20"] = dr.IsNull("ub20") ? (object)0f : dr["lb20"],
                ["ub05"] = dr["ub05"],
                ["lb05"] = dr["lb05"],
                ["ub01"] = dr["ub01"],
                ["lb01"] = dr["lb01"],
                ["id"] = dr["id"]
            };
            item.Tag = itemEx;

            _setPriceWeight(item, SCANNER_WEIGHT, SCANNER_SIGNAL, dr);

            float close = dr.Value<float>("close", 0f);
            _setQuoteLevel(item, SCANNER_20DAY, (float)itemEx["lb20"], (float)itemEx["ub20"], close);
            _setQuoteLevel(item, SCANNER_05DAY, (float)itemEx["lb05"], (float)itemEx["ub05"], close);
            _setQuoteLevel(item, SCANNER_LB, (float)itemEx["lb01"], (float)itemEx["ub01"], dr.Value<float>("low", 0f));
            _setQuoteLevel(item, SCANNER_DAY, (float)itemEx["lb01"], (float)itemEx["ub01"], close);
            _setQuoteLevel(item, SCANNER_UB, (float)itemEx["lb01"], (float)itemEx["ub01"], dr.Value<float>("high", 0f));

            _setHitItemColor(item,
                (float)itemEx["lb20"], (float)itemEx["ub20"],
                (float)itemEx["lb05"], (float)itemEx["ub05"],
                (float)itemEx["lb01"], (float)itemEx["ub01"],
                close);

            m_ListItems[m_ItemCount] = item;
            m_ItemCount++;
        }

        private void _setupQTList()
        {
            if (m_Locked) return;
            lvwScanner.Items.Clear();
            _updateList();
        }

        private void _setupWatchList()
        {
            int watchType = MTools.GetItemData(cboWatchLists, cboWatchLists.SelectedIndex);
            var dt = MasterDB.GetDataTable(MBlash.GetScreenSQL((short)watchType));
            _initItems(dt.Rows.Count);
            foreach (DataRow dr in dt.Rows)
                _addItem(dr);
            _setItems();
        }

        private void _setupTrackList()
        {
            int trackType = MTools.GetItemData(cboTrackLists, cboTrackLists.SelectedIndex);
            var dt = MasterDB.GetDataTable(MBlash.GetTrackSQL((short)trackType));
            _initItems(dt.Rows.Count);
            foreach (DataRow dr in dt.Rows)
                _addItem(dr);
            _setItems();
        }

        private void _setQuoteLevel(ListViewItem item, int index, float lb, float ub, float price)
        {
            const float Accuracy = 0.015f;
            if (ub == 0f)
            {
                item.SubItems[index].BackColor = Color.White;
                item.SubItems[index].ForeColor = Color.Black;
                item.SubItems[index].Text = "";
                return;
            }
            float level = (price - lb) / (ub - lb);
            FibLevel hl = Fibonacci.HitLevel(level, Accuracy);
            switch (hl)
            {
                case FibLevel.F00:
                    item.SubItems[index].BackColor = Color.FromArgb(255, 0, 0);
                    item.SubItems[index].ForeColor = Color.White;
                    item.SubItems[index].Text = $"{level * 100f:0.0}";
                    break;
                case FibLevel.F01:
                    item.SubItems[index].BackColor = Color.FromArgb(255, 60, 60);
                    item.SubItems[index].ForeColor = Color.White;
                    item.SubItems[index].Text = "14.6";
                    break;
                case FibLevel.F02:
                    item.SubItems[index].BackColor = Color.FromArgb(255, 120, 120);
                    item.SubItems[index].ForeColor = Color.White;
                    item.SubItems[index].Text = "23.6";
                    break;
                case FibLevel.F03:
                    item.SubItems[index].BackColor = Color.FromArgb(255, 180, 180);
                    item.SubItems[index].ForeColor = Color.Black;
                    item.SubItems[index].Text = "38.2";
                    break;
                case FibLevel.F05:
                    item.SubItems[index].BackColor = Color.FromArgb(200, 200, 255);
                    item.SubItems[index].ForeColor = Color.Black;
                    item.SubItems[index].Text = "50.0";
                    break;
                case FibLevel.F06:
                    item.SubItems[index].BackColor = Color.FromArgb(150, 255, 150);
                    item.SubItems[index].ForeColor = Color.Black;
                    item.SubItems[index].Text = "61.8";
                    break;
                case FibLevel.F07:
                    item.SubItems[index].BackColor = Color.FromArgb(100, 255, 100);
                    item.SubItems[index].ForeColor = Color.Black;
                    item.SubItems[index].Text = "76.4";
                    break;
                case FibLevel.F08:
                    item.SubItems[index].BackColor = Color.FromArgb(50, 255, 50);
                    item.SubItems[index].ForeColor = Color.Black;
                    item.SubItems[index].Text = "85.4";
                    break;
                case FibLevel.F10:
                    item.SubItems[index].BackColor = Color.FromArgb(0, 255, 0);
                    item.SubItems[index].ForeColor = Color.Black;
                    item.SubItems[index].Text = $"{level * 100f:0.0}";
                    break;
                default:
                    item.SubItems[index].BackColor = Color.White;
                    item.SubItems[index].ForeColor = Color.Black;
                    item.SubItems[index].Text = $"{level * 100f:0.0}";
                    break;
            }
        }

        private int _getAction(FibLevel level, float upperLevel)
        {
            if (level == FibLevel.F00 || level == FibLevel.F01 || level == FibLevel.F02 || level == FibLevel.F03)
                return 1;
            if (level == FibLevel.F10 || level == FibLevel.F08 || level == FibLevel.F07 || level == FibLevel.F06)
                return 2;
            if (level == FibLevel.F05)
                return upperLevel == -1 ? 3 : upperLevel < 0.5f ? 1 : 2;
            return -1;
        }

        private void _setHitItemColor(ListViewItem item, float lb20, float ub20, float lb05, float ub05, float lb01, float ub01, float price)
        {
            int action;

            float level01 = (price - lb01) / (ub01 - lb01);
            var hit01 = Fibonacci.HitLevel(level01);

            float level05 = (price - lb05) / (ub05 - lb05);
            var hit05 = Fibonacci.HitLevel(level05);

            float level20;
            FibLevel hit20;
            if (ub20 > 0f)
            {
                level20 = (price - lb20) / (ub20 - lb20);
                hit20 = Fibonacci.HitLevel(level20);
            }
            else
            {
                level20 = -1;
                hit20 = FibLevel.NULL;
            }

            if (hit01 == FibLevel.NULL && hit05 == FibLevel.NULL && hit20 == FibLevel.NULL)
            {
                action = -1;
            }
            else if ((chk01Day.Checked && hit01 == FibLevel.NULL) || (chk05Day.Checked && hit05 == FibLevel.NULL) || (chk20Day.Checked && hit20 == FibLevel.NULL))
            {
                action = -1;
            }
            else
            {
                action = _getAction(hit01, level05);
                if (action == -1)
                {
                    action = _getAction(hit05, level20);
                    if (action == -1)
                        action = _getAction(hit20, 0);
                }
            }

            if (action == 1)
            {
                item.BackColor = Color.Red;
                item.ForeColor = Color.White;
            }
            else if (action == 2)
            {
                item.BackColor = Color.FromArgb(0, 255, 0);
                item.ForeColor = Color.Black;
            }
            else if (action == 3)
            {
                item.BackColor = Color.FromArgb(200, 200, 255);
                item.ForeColor = Color.Black;
            }
            else
            {
                item.BackColor = Color.White;
                item.ForeColor = Color.Black;
            }
        }

        private void _processResult(Blash.SessionRequest request) { }

        private void _doUpdateList(Blash.TickQuotes tq)
        {
            if (tq is null) return;
            lvwScanner.ClearSelection();
            Cursor = Cursors.Default;
            _unlockGui();
        }

        private void _updateList() { }

        private void _lockGui()
        {
            cmdScan.Enabled = false;
            cmdClose.Enabled = false;
            fraPort.Enabled = false;
            m_Locked = true;
        }

        private void _unlockGui()
        {
            cmdScan.Enabled = true;
            cmdClose.Enabled = true;
            fraPort.Enabled = true;
            m_Locked = false;
        }

        private void cboQtPortNames_SelectedIndexChanged(object sender, EventArgs e) { }

        private void tmrScanner_Tick(object sender, EventArgs e) => _updateList();

        private void optLists_CheckedChanged(object sender, EventArgs e)
        {
            cboQtLists.Enabled = optQTLists.Checked;
            cboQtLists.BackColor = optQTLists.Checked ? Color.White : Color.FromKnownColor(KnownColor.Control);

            cboTrackLists.Enabled = optTrackLists.Checked;
            cboTrackLists.BackColor = optTrackLists.Checked ? Color.White : Color.FromKnownColor(KnownColor.Control);

            cboWatchLists.Enabled = optWatchLists.Checked;
            cboWatchLists.BackColor = optWatchLists.Checked ? Color.White : Color.FromKnownColor(KnownColor.Control);
        }

        private void cboTrackLists_SelectedIndexChanged(object sender, EventArgs e) => _setupTrackList();

        private void cboWatchLists_SelectedIndexChanged(object sender, EventArgs e) => _setupWatchList();
    }
}

using System.Data;
using UI;
using WPSNET.Common;

namespace Blash
{
    internal partial class FWatchList : FormExt
    {
        private const short ITEM_EARNDATE = 1;
        private const short ITEM_SECTOR = 2;
        private const short ITEM_INDUSTRY = 3;
        private const short ITEM_TOTAL = 4;
        private const short ITEM_WEEK = 5;
        private const short ITEM_RECOMMEND = 6;
        private const short ITEM_BROKERS = 7;
        private const short ITEM_TARGET = 8;
        private const short ITEM_EXDIVDATE = 9;
        private const short ITEM_YIELD = 10;
        private const short ITEM_MSN = 11;
        private const short ITEM_SCOUTER = 12;
        private const short ITEM_TSRATING = 13;
        private const short ITEM_BORATING = 14;
        private const short ITEM_RNK20D = 15;
        private const short ITEM_RNK05D = 16;
        private const short ITEM_RNK01D = 17;
        private const short ITEM_RNK60M = 18;
        private const short ITEM_MINRNK60M = 19;
        private const short ITEM_BAR05D = 20;
        private const short ITEM_BAR01D = 21;
        private const short ITEM_PRICE = 22;
        private const short ITEM_LEVEL01 = 23;
        private const short ITEM_LEVEL05 = 24;
        private const short ITEM_LEVEL20 = 25;
        private const short ITEM_SHORTRATE = 26;
        private const short ITEM_RT250 = 27;
        private const short ITEM_RT100 = 28;
        private const short ITEM_RT20 = 29;
        private const short ITEM_RT05 = 30;
        private const short ITEM_CHANGE = 31;

        private DataTable m_DataTable;

        private string _QTName => cboWatchType.Text.ToUpper();

        private void _setupTrackTypes()
        {
            MBlash.SetupTrackTypes(cboTrackType);
            cboTrackType.SelectedIndex = MTools.FindListIndex(cboTrackType, MBlash.TRACK_BUYSTRONG);
        }

        private void _setupWatchTypes()
        {
            MTools.SetComboBox(cboWatchType);
            cboWatchType.Items.Clear();
            MBlash.SetupWatchTypes(cboWatchType);
            cboWatchType.SelectedIndex = MTools.FindListIndex(cboWatchType, MBlash.ACT_TRACKBUYSTRONG);
        }

        private void cboTrackType_SelectedIndexChanged(object sender, EventArgs e) => _setupWatchList();

        private void FWatchList_Load(object sender, EventArgs e)
        {
            lvwWatchList.TooltipStyle = ListViewExTooltipStyle.None;
            lvwWatchList.ContextMenuStrip = MBlash.g_BlashWin.msContextPopup;
            _setupWatchTypes();
            _setupTrackTypes();
        }

        private void _setupWatchList()
        {
            lblCount.Text = "";
            lvwWatchList.Items.Clear();

            short index = optWatchType.Checked
                ? (short)cboWatchType.SelectedIndex
                : (short)cboTrackType.SelectedIndex;
            if (index < 0) return;

            string sql;
            if (optWatchType.Checked)
            {
                sql = MBlash.GetScreenSQL((short)MTools.GetItemData(cboWatchType, index));
            }
            else
            {
                int watchType = MTools.GetItemData(cboTrackType, index);
                sql = watchType == MBlash.TRACK_ALL
                    ? "SELECT * FROM qyStocks WHERE tracktype>0 ORDER BY stock;"
                    : $"SELECT * FROM qyStocks WHERE tracktype={watchType} ORDER BY stock;";
            }

            m_DataTable = MasterDB.GetDataTable(sql);
            lblCount.Text = m_DataTable.Rows.Count.ToString();
            if (m_DataTable.Rows.Count == 0) return;

            var items = new ListViewItem[m_DataTable.Rows.Count];
            for (int i = 0; i < m_DataTable.Rows.Count; i++)
            {
                var row = m_DataTable.Rows[i];
                var item = new ListViewItem(row.GetString("stock"))
                {
                    Name = $"K{i}"
                };

                var earnDate = row.Value<DateTime>("earndate", DateTime.MinValue);
                MTools.AddSubItem(item, ITEM_EARNDATE, earnDate == DateTime.MinValue ? "" : earnDate.ToString("MM/dd/yy"));
                MTools.AddSubItem(item, ITEM_SECTOR, row.GetString("sector"));
                MTools.AddSubItem(item, ITEM_INDUSTRY, row.GetString("industry"));
                MTools.AddSubItem(item, ITEM_TOTAL, row.GetString("currenttrend20d"));
                MTools.AddSubItem(item, ITEM_WEEK, row.GetString("currenttrend05d"));

                float recommend = row.Value<float>("recommend", 0f);
                MTools.AddSubItem(item, ITEM_RECOMMEND, recommend == 0f ? "" : recommend.ToString("0.0"));

                int brokers = row.IsNull("brokers") ? 0 : row.GetInt("brokers");
                MTools.AddSubItem(item, ITEM_BROKERS, brokers == 0 ? "" : brokers.ToString());

                MTools.AddSubItem(item, ITEM_TARGET, row.Value<float>("target", 0f).ToString("0"));
                MTools.AddSubItem(item, ITEM_PRICE, MTools.FmtQuote(row.Value<decimal>("close", 0m)));
                MTools.AddSubItem(item, ITEM_MSN, row.GetString("msn_ratings"));
                MTools.AddSubItem(item, ITEM_SCOUTER, row.Value<float>("msn_rating", 0f).ToString("0"));
                MTools.AddSubItem(item, ITEM_TSRATING, row.IsNull("ts_rating") ? "" : row.GetString("ts_rating"));
                MTools.AddSubItem(item, ITEM_BORATING, row.Value<float>("bo_rating", 0f).ToString("0.0"));
                MTools.AddSubItem(item, ITEM_RNK20D, row.Value<float>("bandrank20d", 0f).ToString("0"));
                MTools.AddSubItem(item, ITEM_RNK05D, row.Value<float>("bandrank05d", 0f).ToString("0"));
                MTools.AddSubItem(item, ITEM_RNK01D, row.Value<float>("bandrank01d", 0f).ToString("0"));
                MTools.AddSubItem(item, ITEM_RNK60M, row.Value<float>("avgband60m", 0f).ToString("0.0"));
                MTools.AddSubItem(item, ITEM_MINRNK60M, row.Value<float>("minrank60m", 0f).ToString("0"));
                MTools.AddSubItem(item, ITEM_BAR05D, $"{row.Value<float>("barsize05d", 0f) * 100:0.0}");
                MTools.AddSubItem(item, ITEM_BAR01D, $"{row.Value<float>("barsize01d", 0f) * 100:0.0}");
                MTools.AddSubItem(item, ITEM_SHORTRATE, row.IsNull("short_to_float") ? "" : row.Value<float>("short_to_float", 0f).ToString("0.0"));

                var exDate = row.Value<DateTime>("exdividend_date", DateTime.MinValue);
                if (exDate < DateTime.Now.AddDays(-200))
                {
                    MTools.AddSubItem(item, ITEM_YIELD, "");
                    MTools.AddSubItem(item, ITEM_EXDIVDATE, "");
                }
                else
                {
                    float fwdDiv = row.Value<float>("forward_dividend", 0f);
                    float close = row.Value<float>("close", 0f);
                    MTools.AddSubItem(item, ITEM_YIELD, fwdDiv == 0f || close == 0f ? "" : $"{100f * fwdDiv / close:0.0}");
                    MTools.AddSubItem(item, ITEM_EXDIVDATE, exDate.ToString("MM/dd/yy"));
                }

                MTools.AddSubItem(item, ITEM_LEVEL01, row.Value<float>("level01", 0f).ToString("0.0"));
                MTools.AddSubItem(item, ITEM_LEVEL05, row.Value<float>("level05", 0f).ToString("0.0"));
                MTools.AddSubItem(item, ITEM_LEVEL20, row.Value<float>("level20", 0f).ToString("0.0"));
                MTools.AddSubItem(item, ITEM_RT250, row.Value<float>("return250", 0f).ToString("0"));
                MTools.AddSubItem(item, ITEM_RT100, row.Value<float>("return100", 0f).ToString("0"));
                MTools.AddSubItem(item, ITEM_RT20, row.Value<float>("return20", 0f).ToString("0"));
                MTools.AddSubItem(item, ITEM_RT05, row.Value<float>("return05", 0f).ToString("0.0"));
                MTools.AddSubItem(item, ITEM_CHANGE, MTools.FmtSignedNum(row.Value<float>("change", 0f), "0.0"));

                MBlash.SetItemEarnDateColor(item, row);
                items[i] = item;
                Text = $"Watch List: {i + 1}";
            }

            lvwWatchList.Items.AddRange(items);
            lvwWatchList.ClearSelection();
        }

        private void FWatchList_FormClosed(object sender, FormClosedEventArgs e) { }

        private void lvwWatchList_ItemDoubleClick(ListViewItem item) =>
            MBlash.OpenStockWin(item.Text, "FChart", true);

        private void lvwWatchList_ItemDrag(object sender, ItemDragEventArgs e)
        {
            if (e.Item is ListViewItem lvi)
                lvwWatchList.DoDragDrop(lvi.Text, DragDropEffects.Copy);
        }

        private void lvwWatchList_ItemRightClick(ListViewItem item, Point pt)
        {
            Form win = this;
            MBlash.ShowPopupMenu(win, item.Text);
        }

        private void lvwWatchList_RetrieveVirtualItem(object sender, RetrieveVirtualItemEventArgs e) { }

        ~FWatchList() { }

        private void chkShowTip_CheckedChanged(object sender, EventArgs e)
        {
            lvwWatchList.TooltipStyle = chkShowTip.Checked
                ? ListViewExTooltipStyle.Ballon
                : ListViewExTooltipStyle.None;
        }

        private void optType_CheckedChanged(object sender, EventArgs e)
        {
            cboWatchType.Enabled = optWatchType.Checked;
            cboTrackType.Enabled = optTrackType.Checked;
        }
    }
}

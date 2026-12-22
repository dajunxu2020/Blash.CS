using System.Data;
using System.Data.Common;
using System.Data.OleDb;
using WPSNET.Common;

namespace Blash
{
    public partial class FTrackPad
    {
        private const int LIST_NAME = 0;
        private const int LIST_EARNDATE = 1;
        private const int LIST_DAYTREND = 2;
        private const int LIST_HOURTREND = 3;
        private const int LIST_AO = 4;
        private const int LIST_TARGET = 5;
        private const int LIST_PRICE = 6;
        private const int LIST_CHANGE = 7;
        private const int LIST_MSN = 8;
        private const int LISt_SCOUTER = 9;
        private const int LIST_TS = 10;
        private const int LIST_EXDATE = 11;
        private const int LIST_ACTION = 12;
        private const int LIST_STRIKE = 13;
        private const int LIST_DATE = 14;

        private void _setupDays()
        {
            MTools.SetComboBox(cboWatchStart);
            cboWatchStart.Items.Clear();
            MTools.AddListItem(cboWatchStart, "(All)", 0);
            for (int i = 1; i <= 5; i++)
                MTools.AddListItem(cboWatchStart, $"{i} day ago ({MBlash.Calendar.GetMaxDayBefore(DateTime.Now.Date, (uint)i):MM/dd/yy})", i);
            cboWatchStart.SelectedIndex = MTools.FindListIndex(cboWatchStart, 1);
        }

        private string _trackDateSql() =>
            optStartBefore.Checked ? "trackdate<=?" : "trackdate>?";

        private void _setupList()
        {
            int itemData = MTools.GetItemData(cboWatchStart, cboWatchStart.SelectedIndex);
            DbCommand cmd;
            if (itemData > 0)
            {
                cmd = MasterDB.CreateCmd($"SELECT * FROM qyStocks WHERE {_trackDateSql()} ORDER BY stock;");
                cmd.Parameters.Add(new OleDbParameter("@0", MBlash.Calendar.GetMaxDayBefore(DateTime.Now.Date, (uint)itemData)));
            }
            else
            {
                cmd = MasterDB.CreateCmd("SELECT * FROM qyStocks WHERE NOT ISNULL(trackdate) ORDER BY stock;");
            }

            lvxWatchList.Items.Clear();
            var dt = MasterDB.GetDataTable(cmd);
            if (dt.Rows.Count == 0) return;

            var items = new ListViewItem[dt.Rows.Count];
            int i = 0;
            foreach (DataRow dr in dt.Rows)
            {
                var item = new ListViewItem(dr.GetString("stock"));

                MTools.AddSubItem(item, LIST_EARNDATE, dr.Value<DateTime>("earndate", DateTime.MinValue).ToString("MM/dd/yy"));
                MBlash.SetItemEarnDateColor(item, dr);
                MTools.AddSubItem(item, LIST_DAYTREND, dr.Value<float>("currenttrend01d", 0f).ToString("0"));
                MTools.AddSubItem(item, LIST_HOURTREND, dr.Value<float>("currenttrend60m", 0f).ToString("0"));
                MTools.AddSubItem(item, LIST_AO, dr.Value<float>("recommend", 0f).ToString("0.0"));
                MTools.AddSubItem(item, LIST_TARGET, dr.Value<float>("target", 0f).ToString("0"));
                MTools.AddSubItem(item, LIST_PRICE, dr.Value<float>("close", 0f).ToString("0.00"));
                MTools.AddSubItem(item, LIST_CHANGE, MTools.FmtSignedNum(dr.Value<float>("change", 0f), "0.0"));
                MTools.AddSubItem(item, LIST_MSN, dr.GetString("msn_ratings"));
                MTools.AddSubItem(item, LISt_SCOUTER, dr.Value<float>("msn_rating", 0f).ToString("0"));
                MTools.AddSubItem(item, LIST_TS, dr.IsNull("ts_rating") ? "" : dr.GetString("ts_rating"));

                var exDate = dr.Value<DateTime>("exdividend_date", DateTime.MinValue);
                MTools.AddSubItem(item, LIST_EXDATE, exDate < DateTime.Now.AddDays(-200) ? "" : exDate.ToString("MM/dd/yy"));

                int trackAction = dr.IsNull("trackaction") ? 0 : dr.GetInt("trackaction");
                MTools.AddSubItem(item, LIST_ACTION, trackAction == 1 ? "Buy" : trackAction == 2 ? "Sell" : "");

                MTools.AddSubItem(item, LIST_STRIKE, MTools.FmtQuote(dr.Value<decimal>("trackprice", 0m)));
                MTools.AddSubItem(item, LIST_DATE, dr.Value<DateTime>("trackdate", DateTime.MinValue).ToString("MM/dd/yy"));

                items[i++] = item;
            }
            lvxWatchList.Items.AddRange(items);
        }

        private void FWatchPad_Load(object sender, EventArgs e)
        {
            MinimumSize = new Size(Width, Height);
            MaximumSize = new Size(Width, 900);
            lvxWatchList.ContextMenuStrip = MBlash.g_BlashWin.msContextPopup;
            _setupDays();
        }

        private void cmdClose_Click(object sender, EventArgs e) => Close();

        private void cboWatchStart_SelectedIndexChanged(object sender, EventArgs e) => _setupList();

        private void cmdDelete_Click(object sender, EventArgs e)
        {
            string symbol = txtSymbol.Text.Trim().ToUpper();
            if (string.IsNullOrEmpty(symbol))
            {
                MessageBox.Show("No name selected");
                return;
            }
            MasterDB.UpdateSecurityDailyWatch(symbol, MBlash.WATCH_NONE);
            _setupList();
        }

        private void lvxWatchList_ItemDoubleClick(ListViewItem item) =>
            MBlash.OpenStockWin(item.Text, "FChart", true);

        private void lvxWatchList_ItemLeftClick(ListViewItem item, ListViewItem.ListViewSubItem subItem)
        {
            if (item.SubItems[LIST_ACTION].Text == "Buy")
                optBuy.Checked = true;
            else
                optSell.Checked = true;
            txtStrikePrice.Text = item.SubItems[LIST_STRIKE].Text;
            txtSymbol.Text = item.Text;
            MBlash.SetupPriceLevels(cboPriceLevels, MBlash.GetStockPriceLevels(item.Text));
        }

        private void lvxWatchList_ItemRightClick(ListViewItem item, Point pt)
        {
            Form win = this;
            MBlash.ShowPopupMenu(win, item.Text);
        }

        private void cmdSave_Click(object sender, EventArgs e)
        {
            string symbol = txtSymbol.Text.Trim().ToUpper();
            if (string.IsNullOrEmpty(symbol))
            {
                MessageBox.Show("No symbol to watch");
                return;
            }
            if (optBuy.Checked || optSell.Checked)
            {
                float.TryParse(txtStrikePrice.Text, out float strike);
                MasterDB.UpdateSecurityDailyWatch(symbol, (short)(optBuy.Checked ? MBlash.WATCH_BUY : MBlash.WATCH_SELL), strike);
                _setupList();
            }
            else
            {
                MessageBox.Show("Select buy or sell");
            }
        }

        private void cmdDeleteHistory_Click(object sender, EventArgs e)
        {
            int itemData = MTools.GetItemData(cboWatchStart, cboWatchStart.SelectedIndex);
            DateTime cutoff = itemData == 0
                ? DateTime.Now
                : MBlash.Calendar.GetMaxDayBefore(DateTime.Now.Date, (uint)itemData);

            if (MessageBox.Show($"Are you sure to delete watch before/on {cutoff:MM/dd/yyyy}?",
                    "Confirm", MessageBoxButtons.YesNo) != DialogResult.Yes)
                return;

            MasterDB.DeleteDailyWatch(cutoff);
            _setupList();
        }

        private void optStart_CheckedChanged(object sender, EventArgs e)
        {
            cmdDeleteHistory.Enabled = optStartBefore.Checked;
            _setupList();
        }

        private void cboPriceLevels_SelectedIndexChanged(object sender, EventArgs e)
        {
            txtStrikePrice.Text = MTools.FmtQuote((decimal)MBlash.ParsePriceLevelNumber(cboPriceLevels.Text));
        }
    }
}

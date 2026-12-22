using System.ComponentModel;
using System.Data;
using UI;
using WPSNET.Common;

namespace Blash
{
    internal partial class FSectorRadar : FormExt
    {

        private const short INDUSTRY_NAME = 0;
        private const short INDUSTRY_SECTOR = 1;
        private const short INDUSTRY_NUMSTOCK = 2;
        private const short INDUSTRY_NUMLONG = 3;
        private const short INDUSTRY_NUMSHORT = 4;
        private const short INDUSTRY_PE = 5;
        private const short INDUSTRY_ROE = 6;
        private const short INDUSTRY_YIELD = 7;
        private const short INDUSTRY_PROFIT = 8;
        private const short INDUSTRY_PB = 9;
        private const short INDUSTRY_DEBT = 10;
        private const short INDUSTRY_CHANGE = 11;
        private const short INDUSTRY_TIME = 12;

        private const short SECURITY_EARNDATE = 1;
        private const short SECURITY_MONTH = 2;
        private const short SECURITY_WEEK = 3;
        private const short SECURITY_PR = 4;
        private const short SECURITY_MSN = 5;
        private const short SECURITY_BOR = 6;
        private const short SECURITY_TS = 7;
        private const short SECURITY_SCOUTER = 8;
        private const short SECURITY_RET100 = 9;
        private const short SECURITY_RET20 = 10;
        private const short SECURITY_BAR = 11;
        private const short SECURITY_BETA = 12;
        private const short SECURITY_PE = 13;
        private const short SECURITY_PB = 14;
        private const short SECURITY_DEBT = 15;
        private const short SECURITY_ROE = 16;
        private const short SECURITY_SHORT = 17;
        private const short SECURITY_YIELD = 18;
        private const short SECURITY_GROWTH = 19;
        private const short SECURITY_PEG = 20;
        private const short SECURITY_PRICE = 21;
        private const short SECURITY_TRACK = 22;
        private const short SECURITY_CHANGE = 23;

        private int m_SectorNum;

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public int SectorNum
        {
            get => m_SectorNum;
            set
            {
                m_SectorNum = value;
                _setupIndustries();
            }
        }

        private void _setItemIcon(ref ListViewItem item, short iconType)
        {
            switch (iconType)
            {
                case MBlash.INDUSTRY_BULL:
                    item.ImageKey = "GOOD";
                    break;
                case MBlash.INDUSTRY_BEAR:
                    item.ImageKey = "BAD";
                    break;
                default:
                    item.ImageKey = "";
                    item.ImageIndex = -1;
                    break;
            }
        }

        private void _setupIndustries()
        {
            lvwSectorData.Items.Clear();

            var dt = MasterDB.GetDataTable("SELECT * FROM qyIndustry ORDER BY sector_name, industry_name;");
            if (dt.Rows.Count == 0) return;

            var items = new ListViewItem[dt.Rows.Count];
            int index = 0, selIndex = 0;

            foreach (DataRow dr in dt.Rows)
            {
                int numStocks = dr.GetInt("numstocks");
                if (numStocks == 0 && chkZeroRow.CheckState != CheckState.Checked) continue;

                int industryNum = dr.GetInt("industry_num");
                var item = new ListViewItem(dr.GetString("industry_name"));
                item.Name = $"K{industryNum}";
                MTools.AddSubItem(item, INDUSTRY_SECTOR, dr.GetString("sector_name"));
                MTools.AddSubItem(item, INDUSTRY_NUMSTOCK, dr.GetString("numstocks"));
                MTools.AddSubItem(item, INDUSTRY_NUMLONG, dr.GetString("numlong"));
                MTools.AddSubItem(item, INDUSTRY_NUMSHORT, dr.GetString("numshort"));
                MTools.AddSubItem(item, INDUSTRY_PE, dr.Value<float>("pe", 0f) == 0f ? "" : $"{dr.Value<float>("pe", 0f):0.0}");
                MTools.AddSubItem(item, INDUSTRY_ROE, dr.Value<float>("roe", 0f) == 0f ? "" : $"{dr.Value<float>("roe", 0f):0.0}");
                MTools.AddSubItem(item, INDUSTRY_YIELD, dr.Value<float>("div_yield", 0f) == 0f ? "" : $"{dr.Value<float>("div_yield", 0f):0.0}");
                MTools.AddSubItem(item, INDUSTRY_PROFIT, dr.Value<float>("debt_to_equity", 0f) == 0f ? "" : $"{dr.Value<float>("debt_to_equity", 0f):0.0}");
                MTools.AddSubItem(item, INDUSTRY_PB, dr.Value<float>("price_to_book", 0f) == 0f ? "" : $"{dr.Value<float>("price_to_book", 0f):0.0}");
                MTools.AddSubItem(item, INDUSTRY_DEBT, dr.Value<float>("net_profit_margin", 0f) == 0f ? "" : $"{dr.Value<float>("net_profit_margin", 0f):0.0}");

                item.Tag = new object[] { dr["symbol_name"], industryNum };

                if (m_SectorNum == industryNum)
                {
                    item.Selected = true;
                    lvwSectorData_ItemClick(item, null);
                    selIndex = index;
                }
                items[index++] = item;
            }

            System.Array.Resize(ref items, index);
            lvwSectorData.Items.AddRange(items);
            if (index > 0) lvwSectorData.Items[selIndex].EnsureVisible();
        }

        private void _setupIndustryStocks(short industryId)
        {
            lvwSectorStocks.Items.Clear();

            var dt = MasterDB.GetDataTable("SELECT * FROM qyStocks WHERE industry_num=" + industryId);
            if (dt.Rows.Count == 0) return;

            var items = new ListViewItem[dt.Rows.Count];
            int index = 0;

            foreach (DataRow dr in dt.Rows)
            {
                var item = new ListViewItem(dr.GetString("stock"));

                var earnDate = dr.Value<System.DateTime>("earndate", System.DateTime.Parse("2000-01-01"));
                MTools.AddSubItem(item, SECURITY_EARNDATE, earnDate.IsValid() ? earnDate.ToString("MM/dd/yy") : "");
                MTools.AddSubItem(item, SECURITY_MONTH, dr.GetString("currenttrend20d"));
                MTools.AddSubItem(item, SECURITY_WEEK, dr.GetString("currenttrend05d"));
                MTools.AddSubItem(item, SECURITY_PR, dr.GetString("power_rating"));
                MTools.AddSubItem(item, SECURITY_MSN, dr.GetString("msn_ratings"));
                MTools.AddSubItem(item, SECURITY_BOR, dr.Value<float>("bo_rating", 0f) == 0f ? "" : $"{dr.Value<float>("bo_rating", 0f):0.0}");
                MTools.AddSubItem(item, SECURITY_TS, dr.GetString("ts_rating"));
                MTools.AddSubItem(item, SECURITY_SCOUTER, dr.GetString("msn_rating"));
                MTools.AddSubItem(item, SECURITY_RET100, dr.Value<float>("return100", 0f) == 0f ? "" : $"{dr.Value<float>("return100", 0f):0}");
                MTools.AddSubItem(item, SECURITY_RET20, dr.Value<float>("return20", 0f) == 0f ? "" : $"{dr.Value<float>("return20", 0f):0}");
                MTools.AddSubItem(item, SECURITY_BAR, $"{dr.Value<float>("barsize01d", 0f) * 100f:0.0}");
                MTools.AddSubItem(item, SECURITY_BETA, dr.Value<float>("beta", 0f) == 0f ? "" : $"{dr.Value<float>("beta", 0f):0.0}");

                float forwardPe = dr.Value<float>("forward_pe", 0f);
                MTools.AddSubItem(item, SECURITY_PE, forwardPe == 0f ? "" : $"{forwardPe:0.0}");

                float close = dr.Value<float>("close", 0f);
                MTools.AddSubItem(item, SECURITY_PB, forwardPe == 0f ? "" : $"{close / forwardPe:0.0}");

                MTools.AddSubItem(item, SECURITY_DEBT, dr.Value<float>("debt_to_equity", 0f) == 0f ? "" : $"{dr.Value<float>("debt_to_equity", 0f):0.0}");
                MTools.AddSubItem(item, SECURITY_ROE, dr.Value<float>("roe", 0f) == 0f ? "" : $"{dr.Value<float>("roe", 0f):0.0}");
                MTools.AddSubItem(item, SECURITY_SHORT, dr.Value<float>("short_to_float", 0f) == 0f ? "" : $"{dr.Value<float>("short_to_float", 0f):0.0}");

                float dividend = dr.Value<float>("forward_dividend", 0f);
                MTools.AddSubItem(item, SECURITY_YIELD, dividend == 0f || close == 0f ? "" : $"{100f * dividend / close:0.0}");

                MTools.AddSubItem(item, SECURITY_GROWTH, dr.Value<float>("earnings_growth", 0f) == 0f ? "" : $"{dr.Value<float>("earnings_growth", 0f):0.0}");
                MTools.AddSubItem(item, SECURITY_PEG, dr.Value<float>("peg_ratio", 0f) == 0f ? "" : $"{dr.Value<float>("peg_ratio", 0f):0.0}");
                MTools.AddSubItem(item, SECURITY_PRICE, MTools.FmtQuote((decimal)close));
                MTools.AddSubItem(item, SECURITY_TRACK, dr.GetInt("tracktype") == 0 ? "" : "Y");
                float change = dr.Value<float>("change", 0f);
                MTools.AddSubItem(item, SECURITY_CHANGE, change == 0f ? "" : (change > 0f ? $"+{change:0.0}" : $"{change:0.0}"));

                item.Tag = close;
                short rating = (short)dr.GetInt("industry_rating");
                _setItemIcon(ref item, rating);
                items[index++] = item;
            }
            lvwSectorStocks.Items.AddRange(items);
        }

        private void chkZeroRow_CheckStateChanged(object sender, EventArgs e)
        {
            _setupIndustries();
        }

        private void cmdChart_Click(object sender, EventArgs e)
        {
            var item = lvwSectorData.SelectedItems.Count > 0 ? lvwSectorData.SelectedItems[0] : null;
            if (item?.Tag is null) return;
            string symbol = ((object[])item.Tag)[0].ToString();
            MTools.OpenHtmInBrowser($"http://finance.yahoo.com/q/bc?s={symbol.ToLower()}&t=5d");
        }

        private void cmdLeadLag_Click(object sender, EventArgs e)
        {
            MTools.OpenHtmInBrowser($"http://biz.yahoo.com/ic/ll/{lvwSectorData.FocusedItem.Name[1..]}pip.html");
        }

        private void cmdUpdate_Click(object sender, EventArgs e)
        {
            var dp = DataSites.GetDataProvider(DataSite.Yahoo);
            using (new WPSNET.UI.WaitCursor())
            {
                foreach (ListViewItem item in lvwSectorData.Items)
                {
                    var quote = dp.GetLastQuote(((object[])item.Tag)[0].ToString());
                    if (quote is not null)
                    {
                        MTools.AddSubItem(item, INDUSTRY_CHANGE, $"{(float)quote.X / (quote.C - (float)quote.X):0.0%}");
                        MTools.AddSubItem(item, INDUSTRY_TIME, quote.T.ToString("HH:mm"));
                    }
                    item.EnsureVisible();
                }
            }
        }

        private void cmdUpdateStock_Click(object sender, EventArgs e)
        {
            var dp = DataSites.GetDataProvider(DataSite.Yahoo);
            using (new WPSNET.UI.WaitCursor())
            {
                foreach (ListViewItem item in lvwSectorStocks.Items)
                {
                    var quote = dp.GetLastQuote(item.Text);
                    if (quote is not null)
                    {
                        MTools.AddSubItem(item, SECURITY_PRICE, MTools.FmtQuote((decimal)quote.C));
                        MTools.AddSubItem(item, SECURITY_CHANGE, $"{(float)quote.X / (quote.C - (float)quote.X):0.0%}");
                    }
                    item.EnsureVisible();
                }
            }
        }

        private void FSectorRadar_Load(object sender, EventArgs e)
        {
            MinimumSize = new System.Drawing.Size(Width, 300);
            MaximumSize = new System.Drawing.Size(Width, 800);

            picThumbup.AllowDrop = true;
            picThumbdown.AllowDrop = true;
            picDelete.AllowDrop = true;
            lvwSectorStocks.ContextMenuStrip = MBlash.g_BlashWin.msContextPopup;
            _setupIndustries();
        }

        private void FSectorRadar_FormClosed(object sender, FormClosedEventArgs e)
        {
            m_SectorNum = 0;
        }

        private void lvwSectorData_ItemClick(ListViewItem item, ListViewItem.ListViewSubItem subItem)
        {
            _setupIndustryStocks((short)int.Parse(item.Name[1..]));
        }

        private void lvwSectorData_ItemDoubleClick(ListViewItem item)
        {
            if (item?.Tag is null) return;
            MTools.OpenHtmInBrowser($"http://biz.yahoo.com/ic/{((object[])item.Tag)[1]}.html");
        }

        private void lvwSectorStocks_ItemDoubleClick(ListViewItem item)
        {
            MBlash.OpenStockWin(item.Text, "FChart", true);
        }

        private void lvwSectorStocks_ItemRightClick(ListViewItem item, Point pt)
        {
            Form argWinObj = this;
            MBlash.ShowPopupMenu(argWinObj, item.Text);
        }

        private void _saveIndustryRating(ref IDataObject data, short rating)
        {
            string stock = data.GetData(DataFormats.Text) as string;
            if (string.IsNullOrEmpty(stock)) return;

            MasterDB.UpdateIssueIndustryRating(stock, rating);

            var item = lvwSectorStocks.FocusedItem;
            _setItemIcon(ref item, rating);
            lvwSectorStocks.Refresh();
        }

        private void lvwSectorStocks_ItemDrag(object sender, ItemDragEventArgs e)
        {
            if (e.Item is ListViewItem item)
                lvwSectorStocks.DoDragDrop(item.Text, DragDropEffects.Copy);
        }

        private void picDelete_OLEDragDrop(object sender, DragEventArgs e)
        {
            var data = e.Data;
            _saveIndustryRating(ref data, MBlash.INDUSTRY_NONE);
        }

        private void picThumbdown_OLEDragDrop(object sender, DragEventArgs e)
        {
            var data = e.Data;
            _saveIndustryRating(ref data, MBlash.INDUSTRY_BEAR);
        }

        private void picThumbup_OLEDragDrop(object sender, DragEventArgs e)
        {
            var data = e.Data;
            _saveIndustryRating(ref data, MBlash.INDUSTRY_BULL);
        }

        private void picRating_DragEnter(object sender, DragEventArgs e)
        {
            e.Effect = e.Data.GetDataPresent(DataFormats.Text) ? DragDropEffects.Copy : DragDropEffects.None;
        }
    }
}

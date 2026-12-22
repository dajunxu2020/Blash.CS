using Microsoft.Win32;
using System.Data;
using System.Data.OleDb;
using System.Xml;
using WPSNET.Common;
using UI;

namespace Blash
{
    internal partial class FVipHelper : FormExt
    {
        private BoeingVIP m_BoeingVIP;

        private enum VipActivities
        {
            AllActivities = 0,
            TransferIn = 1,
            TransferOut = 2,
            Contribution = 3,
            Dividend = 6,
            CashEarngings = 7,
            Withdrawals = 8,
            Fees = 9
        }

        private enum VipFunds
        {
            AllFunds = 0,
            StockFunds = 1
        }

        private void _setupActivities()
        {
            MTools.SetComboBox(cboActivities);
            cboActivities.Items.Clear();
            MTools.AddListItem(cboActivities, "All", (int)VipActivities.AllActivities);
            MTools.AddListItem(cboActivities, "Transfer In", (int)VipActivities.TransferIn);
            MTools.AddListItem(cboActivities, "Transfer Out", (int)VipActivities.TransferOut);
            MTools.AddListItem(cboActivities, "Contribution", (int)VipActivities.Contribution);
            MTools.AddListItem(cboActivities, "Dividend", (int)VipActivities.Dividend);
            MTools.AddListItem(cboActivities, "Cash Earnings", (int)VipActivities.CashEarngings);
            MTools.AddListItem(cboActivities, "Withdrawals", (int)VipActivities.Withdrawals);
            MTools.AddListItem(cboActivities, "Fees", (int)VipActivities.Fees);
            cboActivities.SelectedIndex = 0;
        }

        private void _setupFunds()
        {
            MTools.SetComboBox(cboFunds);
            cboFunds.Items.Clear();
            MTools.AddListItem(cboFunds, "All Funds", (int)VipFunds.AllFunds);
            MTools.AddListItem(cboFunds, "Stock Funds", (int)VipFunds.StockFunds);
            var dt = MasterDB.GetDataTable("SELECT * FROM tblBoeingFunds ORDER BY fund_id;");
            MTools.AddDtToList(dt, cboFunds, "fund_name", "fund_id");
            cboFunds.SelectedIndex = 0;
        }

        private string _getValue(string id, string valName)
        {
            using var key = Registry.CurrentUser.OpenSubKey($@"SOFTWARE\Blash\Brokers\{id}", false);
            return key?.GetValue(valName)?.ToString() ?? "";
        }

        private void _setupAccounts()
        {
            MTools.SetComboBox(cboAccounts);
            cboAccounts.Items.Clear();
            MTools.AddListItem(cboAccounts, _getValue("3", "account"), 3);
            MTools.AddListItem(cboAccounts, _getValue("5", "account"), 5);
        }

        private string _fmtUnits(float units) =>
            units == 0f ? "" : units.ToString("0.000");

        private void _setupTransactions()
        {
            txtCost.Text = "";
            if (string.IsNullOrEmpty(cboAccounts.Text)) return;

            lvxTransactions.Items.Clear();
            var matureColor = Color.GreenYellow;

            var act = (VipActivities)MTools.GetItemData(cboActivities, cboActivities.SelectedIndex);
            string activityFilter = act == VipActivities.AllActivities
                ? ""
                : $" AND activity={(int)act}";

            var fund = (VipFunds)MTools.GetItemData(cboFunds, cboFunds.SelectedIndex);
            string fundFilter;
            if (fund == VipFunds.AllFunds)
            {
                cmdUpdate.Enabled = false;
                fundFilter = "";
            }
            else if (fund == VipFunds.StockFunds)
            {
                cmdUpdate.Enabled = false;
                fundFilter = " AND fund_id<>10";
            }
            else
            {
                cmdUpdate.Enabled = true;
                fundFilter = $" AND fund_id={(int)fund}";
            }

            string sql = $"SELECT trans_date, activity_name, fund_name, AVG(price) AS price_t, SUM(units) AS units_t, SUM(amount) AS amount_t, SUM(units_held) AS units_held_t " +
                         $"FROM qyBoeingTransactions WHERE account={_getAccountID()} " +
                         $"AND trans_date>=#{drTrans.BegDate:MM/dd/yyyy}# AND trans_date<=#{drTrans.EndDate:MM/dd/yyyy}# " +
                         $"{activityFilter} {fundFilter} GROUP BY trans_date, activity_name, fund_name;";

            var dt = MasterDB.GetDataTable(sql);
            float cost = 0f, matureUnits = 0f, units = 0f;

            foreach (DataRow dr in dt.Rows)
            {
                float heldUnits = dr.Value<float>("units_held_t", 0f);
                if (chkHeldUnits.CheckState == CheckState.Unchecked || heldUnits > 0)
                {
                    var item = lvxTransactions.Items.Add(dr.Value<DateTime>("trans_date", DateTime.MinValue).ToString("MM/dd/yy"));
                    MTools.AddSubItem(item, 1, dr.GetString("fund_name"));
                    MTools.AddSubItem(item, 2, dr.GetString("activity_name"));
                    MTools.AddSubItem(item, 3, _fmtUnits(dr.Value<float>("units_t", 0f)));
                    MTools.AddSubItem(item, 4, MTools.FmtQuote(dr.Value<decimal>("price_t", 0m)));
                    MTools.AddSubItem(item, 5, MTools.FmtQuote(dr.Value<decimal>("amount_t", 0m)));
                    MTools.AddSubItem(item, 6, _fmtUnits(heldUnits));

                    if (heldUnits > 0)
                    {
                        units += heldUnits;
                        cost += dr.Value<float>("price_t", 0f) * heldUnits;
                        if ((DateTime.Now.Date - dr.Value<DateTime>("trans_date", DateTime.MinValue)).TotalDays > 15d)
                        {
                            item.BackColor = matureColor;
                            matureUnits += heldUnits;
                        }
                    }
                }
            }

            txtCost.Text = MTools.FmtQuote((decimal)cost);
            txtPrice.Text = units > 0f ? MTools.FmtQuote((decimal)(cost / units)) : "";

            if (matureUnits > 0f)
            {
                txtMature.Text = MTools.FmtQuote((decimal)(matureUnits * cost / units));
                txtMature.BackColor = matureColor;
            }
            else
            {
                txtMature.Text = "";
                txtMature.BackColor = Color.FromKnownColor(KnownColor.Window);
            }
        }

        private void cmdClose_Click(object sender, EventArgs e) => Close();

        private void _setupBalances()
        {
            string xmlText = m_BoeingVIP.GetAccountInfo(AccountInfoTypes.Balances, null);
            var xmlDoc = new XmlDocument();
            xmlDoc.LoadXml(xmlText);
            foreach (XmlNode node in xmlDoc.SelectNodes("/Balance/Item"))
            {
                var item = lvxBalances.Items.Add(node.SelectSingleNode("Name").InnerText);
                MTools.AddSubItem(item, 1, node.SelectSingleNode("Units").InnerText);
                MTools.AddSubItem(item, 2, node.SelectSingleNode("Price").InnerText);
                MTools.AddSubItem(item, 3, node.SelectSingleNode("Amount").InnerText);
            }
        }

        private void cmdLogin_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(cboAccounts.Text) || string.IsNullOrEmpty(txtAuthCode.Text))
            {
                MessageBox.Show("Please provide enough login info");
                return;
            }

            bool success;
            using (new WPSNET.UI.WaitCursor())
            {
                m_BoeingVIP = new BoeingVIP();
                success = m_BoeingVIP.Login("Boeing Company VIP", cboAccounts.Text, txtAuthCode.Text);
                cmdDownloadTrans.Enabled = success;
                cmdDownloadPrices.Enabled = success;
                if (success) _setupBalances();
            }
            MessageBox.Show(success ? "Successfully logged in" : "Failed to log in");
        }

        private void FVipHelper_Load(object sender, EventArgs e)
        {
            cmdDownloadTrans.Enabled = false;
            cmdDownloadPrices.Enabled = false;
            var begDate = DateTime.Now.Date.AddMonths(-6);
            drTrans.BegDate = new DateTime(begDate.Year, begDate.Month, 1);
            drTrans.EndDate = DateTime.Now.Date;
            _setupActivities();
            _setupFunds();
            _setupAccounts();
        }

        private void cboAccounts_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cboAccounts.SelectedIndex < 0) return;
            int itemData = MTools.GetItemData(cboAccounts, cboAccounts.SelectedIndex);
            txtAuthCode.Text = _getValue(itemData.ToString(), "cookie");
            cmdDownloadTrans.Enabled = false;
            _setupTransactions();
            lvxBalances.Items.Clear();
        }

        private void cmdGetBalance_Click(object sender, EventArgs e) => _setupBalances();

        private int _getAccountID()
        {
            if (cboAccounts.SelectedIndex < 0) return 0;
            int itemData = MTools.GetItemData(cboAccounts, cboAccounts.SelectedIndex);
            return itemData switch
            {
                3 => BoeingAccount.DJVIP,
                5 => BoeingAccount.HTVIP,
                _ => throw new Exception("Unknown account")
            };
        }

        private void cmdDownloadTrans_Click(object sender, EventArgs e)
        {
            int numTrans;
            using (new WPSNET.UI.WaitCursor())
            {
                var args = new BoeingTransactionArgs
                {
                    ArgType = BoeingTransactionArgTypes.DateRange,
                    BegDate = MasterDB.GetBoeingLastTransactionDate(_getAccountID())
                };
                args.BegDate = MBlash.Calendar.GetMinDayAfter(args.BegDate.AddDays(1d));
                args.EndDate = MBlash.Calendar.MaxHistoryDate();

                string xmlData = m_BoeingVIP.GetAccountInfo(AccountInfoTypes.Transactions, args);
                if (xmlData is null)
                {
                    MessageBox.Show("Nothing downloaded");
                    return;
                }

                var xmlDoc = new XmlDocument();
                xmlDoc.LoadXml(xmlData);
                numTrans = MasterDB.UpdateBoeingTransactions(_getAccountID(), xmlDoc);
                if (numTrans > 0) _setupTransactions();
            }
            MessageBox.Show($"Downloaded {numTrans} transactions");
        }

        private void cboFunds_SelectedIndexChanged(object sender, EventArgs e) => _setupTransactions();
        private void cboActivities_SelectedIndexChanged(object sender, EventArgs e) => _setupTransactions();
        private void drTrans_Change(object sender, EventArgs e) => _setupTransactions();

        private void cmdUpdate_Click(object sender, EventArgs e)
        {
            int fundId = MTools.GetItemData(cboFunds, cboFunds.SelectedIndex);
            int accountId = _getAccountID();
            var pos = new PosTrans();

            var dt = MasterDB.GetDataTable($"SELECT * FROM tblBoeingTransactions WHERE account={accountId} AND fund_id={fundId} ORDER BY trans_date;");
            foreach (DataRow dr in dt.Rows)
            {
                float shares = dr.Value<float>("units", 0f);
                if (dr.GetInt("activity") == 2) shares = -shares;
                pos.AddTrans(dr.Value<DateTime>("trans_date", DateTime.MinValue), dr.Value<float>("price", 0f), shares);
            }

            var firstHeldDate = default(DateTime);
            float heldShares = pos.GetHeldShares(ref firstHeldDate);
            MasterDB.UpdateHeldUnits(accountId, fundId, firstHeldDate, heldShares);
            _setupTransactions();
        }

        private void chkHeldUnits_CheckedChanged(object sender, EventArgs e) => _setupTransactions();

        private void cmdWeb_Click(object sender, EventArgs e) =>
            MTools.OpenHtmInBrowser("https://boeing.csplans.com/portal/PortalLogin.jsp");

        private void cmdDownloadPrices_Click(object sender, EventArgs e)
        {
            string sql = "SELECT MIN(dailyend) as mindate FROM tblStocks WHERE id>30009 AND id<30100;";
            var cmd = (OleDbCommand)MasterDB.CreateCmd(sql);
            var begDate = Convert.ToDateTime(cmd.ExecuteScalar()).AddDays(1d);
            begDate = MBlash.Calendar.GetMinDayAfter(begDate);

            var endDate = MBlash.Calendar.MaxHistoryDate();
            if (endDate == DateTime.Now.Date)
                endDate = MBlash.Calendar.GetMaxDayBefore(endDate.AddDays(-1));

            if (endDate < begDate)
                MessageBox.Show("All quotes are up to date");
            else
                MasterDB.DownloadVipQuotes(m_BoeingVIP, begDate, endDate);
        }

        private void cmdOpenChart_Click(object sender, EventArgs e)
        {
            int fundID = MTools.GetItemData(cboFunds, cboFunds.SelectedIndex);
            var dt = MasterDB.GetDataTable($"SELECT * FROM tblBoeingFunds WHERE fund_id={fundID}");
            if (dt.Rows.Count == 0)
            {
                MessageBox.Show("Invalid fund");
                return;
            }
            var chart = new FChart { Stock = dt.Rows[0].GetString("symbol") };
            chart.Show();
        }
    }
}

using System.Data;
using WPSNET.Common;

namespace Blash
{
    internal partial class FNew : Form
    {
        private bool m_Modified;
        private string m_FundamentalDataPath;

        public bool Modified
        {
            get
            {
                return m_Modified;
            }
        }


        private void cboSectors_SelectedIndexChanged(object eventSender, EventArgs eventArgs)
        {
            int index = cboSectors.SelectedIndex;
            if (index < 0) return;
            cboIndustries.Items.Clear();
            var dt = MasterDB.GetDataTable($"SELECT * FROM tblStockIndustries WHERE sector_num={MTools.GetItemData(cboSectors, index)} ORDER BY industry_name;");
            MTools.AddDtToList(dt, cboIndustries, "industry_name", "industry_num");
        }

        private void cmdAdd_Click(object eventSender, EventArgs eventArgs)
        {

            string Symbol = txtName.Text.Trim().ToUpper();
            if (string.IsNullOrEmpty(Symbol))
            {
                MessageBox.Show("Enter a name.");
                return;
            }
            if (MasterDB.GetSecurityProps(Symbol) is not null)
            {
                MessageBox.Show("The stock exists.");
                return;
            }
            if (cboIndustries.SelectedIndex < 0)
            {
                MessageBox.Show("Select an industry.");
                return;
            }

            int Id;
            var dr = _getCompanyInfo(Symbol);
            if (dr is null)
            {
                if (MTools.GetItemData(cboIndustries, cboIndustries.SelectedIndex) >= MBlash.INTRADAY_INDUSTRY)
                {
                    MessageBox.Show("Can't find company info");
                    return;
                }
                try
                {
                    Id = txtID.Text.ToInt(0);
                    if (Id < 30000)
                        throw new Exception("Manually assigned ID must be greater than 30000");
                    var dt = MasterDB.GetDataTable("SELECT stock FROM tblStocks WHERE id=" + Id);
                    if (dt.Rows.Count > 0)
                        throw new Exception($"ID {Id} has already been assigned to '{dt.Rows[0]["stock"]}'");
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                    return;
                }
            }
            else
            {
                Id = dr.GetInt("id");
            }

            var site = (DataSite)MTools.GetItemData(cboDailySource, cboDailySource.SelectedIndex);
            int lRet = MasterDB.AddSecurity(Symbol, MTools.GetItemData(cboSectors, cboSectors.SelectedIndex), MTools.GetItemData(cboIndustries, cboIndustries.SelectedIndex), Id, xdrDownload.BegDate, site);
            if (lRet > 0)
            {
                m_Modified = true;
                if (MessageBox.Show($"Added security {Symbol} with {lRet} quotes.\nWant to add intraday quotes?", "", MessageBoxButtons.YesNo) != DialogResult.Yes)
                {
                    Hide();
                    return;
                }

                site = (DataSite)MTools.GetItemData(cboIntraSource, cboIntraSource.SelectedIndex);
                if (site == DataSite.IntractiveBroker)
                    MBlash.g_BlashWin.ConnectTwsIB();

                var EndDate = MBlash.Calendar.MaxHistoryDate();
                var BegDate = MBlash.GetMinIntraDownloadDate(site);
                var TmpDate = Convert.ToDateTime(MBlash.GetStockProperty(Symbol, "dailybeg", BegDate));
                if (TmpDate > BegDate)
                    BegDate = TmpDate;

                int largeDB = Convert.ToInt32(MBlash.GetStockProperty(Symbol, "largedb", 0));

                string dbPath = DataJetDB.GetSecurityPath(Symbol, true);
                File.Copy(DataJetDB.GetTemplatePath(true, largeDB > 0), dbPath);
                DataJetDB.RefreshLinks(Symbol, false);
                MasterDB.DownloadQuotes(Symbol, site, DataSite.JetDB, BegDate, EndDate);
                MasterDB.UpdateSecurity(Symbol, true);

                if (chkClose.CheckState == CheckState.Checked)
                    Hide();
            }
            else
            {
                MessageBox.Show($"Failed to add security {Symbol}");
            }

        }

        private void cmdProfile_Click(object eventSender, EventArgs eventArgs)
        {
            MTools.OpenHtmInBrowser("http://finance.yahoo.com/q/pr?s=" + txtName.Text.ToLower());
        }

        private DataRow _getCompanyInfo(string Symbol)
        {
            DataTable dt;
            dt = MasterDB.GetDataTable(string.Format("SELECT * FROM tblStockCompanies WHERE stock_symbol={0};", Symbol.Quote1()));

            if (dt.Rows.Count == 0)
            {
                dt = MasterDB.GetDataTable(string.Format("SELECT 0 AS sector_num, * FROM tblStocksOther WHERE symbol={0};", Symbol.Quote1()));
                if (dt.Rows.Count == 0)
                {
                    return null;
                }
            }
            return dt.Rows[0];
        }

        private void _enableIDBox(bool Enabled)
        {
            txtID.Enabled = Enabled;
            txtID.BackColor = Enabled ? Color.White : Color.FromKnownColor(KnownColor.Control);
            if (Enabled) txtID.Text = "";
        }

        private void cmdRetrieve_Click(object sender, EventArgs e)
        {
            cboSectors.SelectedIndex = -1;
            cboIndustries.SelectedIndex = -1;
            txtID.Text = "";
            cmdAdd.Enabled = false;

            string Symbol = txtName.Text.Trim().ToUpper();
            if (string.IsNullOrEmpty(Symbol)) return;

            int SectorNum = Convert.ToInt32(MBlash.GetStockProperty(Symbol, "sector_num", -1));
            int IndustryNum = -1;
            string msg = null;
            if (SectorNum >= 0)
            {
                txtID.Text = MBlash.GetStockProperty(Symbol, "id", "").ToString();
                IndustryNum = Convert.ToInt32(MBlash.GetStockProperty(Symbol, "industry_num", -1));
                if (sender is not null) msg = "Stock already exists";
            }
            else
            {
                var dr = _getCompanyInfo(Symbol);
                _enableIDBox(dr is null);
                if (dr is null)
                {
                    if (sender is not null) msg = "Can't find stock info in database.";
                }
                else
                {
                    txtID.Text = dr.GetInt("id").ToString();
                    SectorNum = dr.GetInt("sector_num");
                    IndustryNum = dr.GetInt("industry_num");
                    cmdAdd.Enabled = true;
                }
            }
            cboSectors.SelectedIndex = MTools.FindListIndex(cboSectors, SectorNum);
            cboIndustries.SelectedIndex = MTools.FindListIndex(cboIndustries, IndustryNum);
            if (!string.IsNullOrEmpty(msg)) MessageBox.Show(msg);
        }

        private void FNew_Load(object eventSender, EventArgs eventArgs)
        {
            _setupDataSources();
            _enableIDBox(false);
            xdrDownload.BegDate = MBlash.Calendar.MinDate;
            xdrDownload.EndDate = MBlash.Calendar.MaxHistoryDate();
            var dt = MasterDB.GetDataTable("SELECT * FROM tblStockSectors ORDER BY sector_name;");
            MTools.AddDtToList(dt, cboSectors, "sector_name", "sector_num");
            m_FundamentalDataPath = MBlash.g_Config.GetString("Data", "Fundamental");
        }

        private void FNew_FormClosed(object eventSender, FormClosedEventArgs eventArgs)
        {
            m_Modified = false;
        }

        private void txtName_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (char.IsLetter(e.KeyChar))
            {
                e.KeyChar = char.ToUpper(e.KeyChar);
            }
        }

        private void txtName_TextChanged(object eventSender, EventArgs eventArgs)
        {
            cmdRetrieve_Click(null, null);
        }

        private void _setupDataSources()
        {
            cboDailySource.Items.Clear();
            MTools.AddListItem(cboDailySource, "Yahoo", (int)DataSite.Yahoo);
            MTools.AddListItem(cboDailySource, "Google", (int)DataSite.Google);
            MTools.SetComboBox(cboDailySource);
            cboDailySource.SelectedIndex = MTools.FindListIndex(cboDailySource, DataSite.Yahoo);

            cboIntraSource.Items.Clear();
            MTools.AddListItem(cboIntraSource, "InteractiveBrokers", (int)DataSite.IntractiveBroker);
            MTools.SetComboBox(cboIntraSource);
            cboIntraSource.SelectedIndex = MTools.FindListIndex(cboIntraSource, DataSite.IntractiveBroker);
        }

    }
}
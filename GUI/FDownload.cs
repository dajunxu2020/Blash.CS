using System;
using System.ComponentModel;
using System.Windows.Forms;
using Stock;
using UI;

namespace Blash
{
    internal partial class FDownload : Form
    {
        private bool m_Canceled;

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool DateCheck => chkDate.Checked;

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool MissingDate
        {
            get => optMissingDate3.Checked;
            set
            {
                optMissingDate3.Checked = value;
                optMissingDate1.Checked = !value;
                optMissingDate2.Checked = !value;
            }
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool Redownload
        {
            get => optMissingDate2.Checked;
            set
            {
                optMissingDate2.Checked = value;
                optMissingDate1.Checked = !value;
                optMissingDate3.Checked = !value;
            }
        }

        private void _setupDataSites()
        {
            DataSites.SetupDataProviders(cboSources, DataType == QuoteType.Intra);
            if (DataType == QuoteType.Intra)
            {
                cboSources.SelectedIndex = MTools.FindListIndex(cboSources, DataSite.IntractiveBroker);
                dtpBegDate.MinDate = MBlash.GetMinIntraDownloadDate(DataSite.IntractiveBroker);
                dtpBegDate.MaxDate = DateTime.Now.Date;
                dtpBegDate.Value = dtpBegDate.MinDate;
            }
            else if (DataType == QuoteType.Daily)
            {
                cboSources.SelectedIndex = MTools.FindListIndex(cboSources, DataSite.Yahoo);
                dtpBegDate.MinDate = new DateTime(1990, 1, 1);
                if (optMissingDate2.Checked)
                {
                    var lastDate = dtpBegDate.MaxDate.AddMonths(-3);
                    dtpBegDate.Value = new DateTime(lastDate.Year, lastDate.Month, 1);
                }
                else
                {
                    dtpBegDate.Value = dtpBegDate.MinDate;
                }
            }

            DataSites.SetupDataStores(cboDestinations);
            cboDestinations.SelectedIndex = MTools.FindListIndex(cboDestinations, DataSite.JetDB);
        }

        private void cmdCancel_Click(object sender, EventArgs e)
        {
            m_Canceled = true;
            Hide();
        }

        private void cmdOK_Click(object sender, EventArgs e)
        {
            m_Canceled = false;
            Hide();
        }

        private void FDownload_Load(object sender, EventArgs e)
        {
            optMissingDate3.Checked = true;
            m_Canceled = true;

            var cal = Markets.GetCalendar("USA");
            dtpBegDate.MaxDate = cal.MaxHistoryDate();
            dtpBegDate.Value = cal.MaxHistoryDate();
            dtpEndDate.MaxDate = dtpBegDate.MaxDate;
            dtpEndDate.Value = dtpBegDate.MaxDate;

            _setupDataSites();

            DstSite = DataSite.JetDB;
            BegDate = dtpBegDate.Value;
            EndDate = dtpEndDate.Value;

            DataType = QuoteType.Daily;
            _optQuoteType_0.Checked = true;
        }

        public bool Canceled() => m_Canceled;

        public void ShowWindow(IWin32Window parent) => ShowDialog(parent);

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public DateTime LastCheckDate =>
            chkFrom.Checked ? dtpCheckDate.Value.Date : DateTime.MinValue.Date;

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public DateTime BegDate
        {
            get => dtpBegDate.Value;
            set => dtpBegDate.Value = value;
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public DateTime EndDate
        {
            get => dtpEndDate.Value;
            set => dtpEndDate.Value = value;
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public DataSite SrcSite
        {
            get => (DataSite)MTools.GetItemData(cboSources, cboSources.SelectedIndex);
            set => cboSources.SelectedIndex = MTools.FindListIndex(cboSources, value);
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public DataSite DstSite
        {
            get => (DataSite)MTools.GetItemData(cboDestinations, cboDestinations.SelectedIndex);
            set => cboDestinations.SelectedIndex = MTools.FindListIndex(cboDestinations, value);
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public QuoteType DataType
        {
            get
            {
                if (_optQuoteType_0.Checked) return QuoteType.Intra;
                if (_optQuoteType_1.Checked) return QuoteType.Daily;
                return default;
            }
            set
            {
                if (value == QuoteType.Intra)
                {
                    _optQuoteType_0.Checked = true;
                    SrcSite = DataSite.IntractiveBroker;
                }
                else if (value == QuoteType.Daily)
                {
                    _optQuoteType_1.Checked = true;
                    SrcSite = DataSite.Yahoo;
                }
                _setupDataSites();
            }
        }

        private void cboSources_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cboSources.SelectedIndex == MTools.FindListIndex(cboSources, DataSite.File))
                new FData().ShowDialog(this);
        }

        private void _optQuoteType_1_CheckedChanged(object sender, EventArgs e)
        {
            _setupDataSites();
        }

        private void _setMissingCheckDate()
        {
            if (optMissingDate3.Checked)
            {
                chkFrom.Visible = true;
                dtpCheckDate.Enabled = true;
                dtpCheckDate.Value = MasterDB.GetLastCheckingDate();
                _optQuoteType_0.Checked = true;
            }
            else
            {
                chkFrom.Visible = false;
                dtpCheckDate.Enabled = false;
                if (_optQuoteType_1.Checked)
                    _setupDataSites();
                else
                    _optQuoteType_1.Checked = true;
            }
        }

        private void optMissingDate1_CheckedChanged(object sender, EventArgs e) => _setMissingCheckDate();
        private void optMissingDate2_CheckedChanged(object sender, EventArgs e) => _setMissingCheckDate();
        private void optMissingDate3_CheckedChanged(object sender, EventArgs e) => _setMissingCheckDate();
    }
}

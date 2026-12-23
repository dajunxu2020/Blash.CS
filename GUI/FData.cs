using Stock;
using System.Data.OleDb;
using WPSNET.Common;

namespace Blash
{
    internal partial class FData : Form, IStockWin
    {
        private const short ITEM_OPEN = 1;
        private const short ITEM_HIGH = 2;
        private const short ITEM_LOW = 3;
        private const short ITEM_CLOSE = 4;
        private const short ITEM_WAP = 5;
        private const short ITEM_VOL = 6;

        private Blash.Security m_Security;
        private SingleQuote m_FixedQuote;

        private delegate void _setupQuotesInvoker(QuoteSeries Quotes);

        private bool _IntraMode => _optDataType_1.Checked;

        private void _SetupDPs()
        {
            var argcboDPs = cboDPs;
            DataSites.SetupDataProviders(argcboDPs, _IntraMode);
            cboDPs = argcboDPs;
            cboDPs.SelectedIndex = MTools.FindListIndex(cboDPs,
                MBlash.g_ClientSession.Active ? DataSite.BlashServer : DataSite.JetDB);
        }

        private void _SetupDSs()
        {
            var argcboDSs = cboDSs;
            DataSites.SetupDataStores(argcboDSs);
            cboDSs = argcboDSs;
            cboDSs.SelectedIndex = MTools.FindListIndex(cboDSs,
                MBlash.g_ClientSession.Active ? DataSite.BlashServer : DataSite.JetDB);
        }

        private void _SetQuote(SingleQuote Quote)
        {
            txtOpen.Text = ((decimal)Quote.O).QuoteFormat();
            txtHigh.Text = ((decimal)Quote.H).QuoteFormat();
            txtLow.Text  = ((decimal)Quote.L).QuoteFormat();
            txtLast.Text = ((decimal)Quote.C).QuoteFormat();
            txtWap.Text  = ((decimal)Quote.GetW()).QuoteFormat();
            txtVol.Text = Quote.V.ToString();
        }

        private SingleQuote _GetQuote()
        {
            try
            {
                var Quote = new SingleQuote();
                Quote.SetO(float.Parse(txtOpen.Text));
                Quote.SetH(float.Parse(txtHigh.Text));
                Quote.SetL(float.Parse(txtLow.Text));
                Quote.SetC(float.Parse(txtLast.Text));
                Quote.SetW(float.Parse(txtWap.Text));
                Quote.SetV(long.Parse(txtVol.Text));
                Quote.SetT(_IntraMode ? dtpDate.Value : dtpDate.Value.Date);
                return Quote;
            }
            catch (Exception)
            {
                return default;
            }
        }

        private void cmdAdd_Click(object eventSender, EventArgs eventArgs)
        {
            var Quote = _GetQuote();
            if (Quote is null)
            {
                MessageBox.Show("Invalid quote input");
                return;
            }
            if (_DataStoreSite == DataSite.JetDB)
            {
                if (MBlash.g_ClientSession.Active)
                    MBlash.g_ClientSession.Execute(Blash.SessionCommand.AddQuote, m_Security.Symbol, _IntraMode, Quote);
                else if (MBlash.g_DataJetDb.InsertQuote(m_Security.Symbol, _IntraMode, Quote))
                    MessageBox.Show("Successfully added quote");
                else
                    MessageBox.Show("Failed to add quote");
            }
            _showQuotes();
        }

        private void cmdApplyRatio_Click(object eventSender, EventArgs eventArgs)
        {
            float ratio = _getNum(txtTop.Text) / _getNum(txtBot.Text);
            txtOpen.Text = ((decimal)(ratio * _getNum(txtOpen.Text))).QuoteFormat();
            txtHigh.Text = ((decimal)(ratio * _getNum(txtHigh.Text))).QuoteFormat();
            txtLow.Text  = ((decimal)(ratio * _getNum(txtLow.Text))).QuoteFormat();
            txtLast.Text = ((decimal)(ratio * _getNum(txtLast.Text))).QuoteFormat();
            txtVol.Text = chkVol.CheckState == CheckState.Checked
                ? ((int)Math.Round(_getNum(txtVol.Text) * ratio)).ToString()
                : ((int)Math.Round(_getNum(txtVol.Text) / ratio)).ToString();
        }

        private void cmdFindSpike_Click(object sender, EventArgs e)
        {
            var Quotes = _GetQuotes();
            if (Quotes is null)
            {
                MessageBox.Show("No data loaded");
                return;
            }

            var Item = lvwData.SelectedItems.Count > 0 ? lvwData.SelectedItems[0] : lvwData.Items[0];

            int Index = Quotes.SmoothData(false, DateTime.Parse(Item.Text), _IntraMode);

            if (Index < 0 && Item.Text != lvwData.Items[0].Text)
                Index = Quotes.SmoothData(false, DateTime.Parse(lvwData.Items[0].Text), _IntraMode);

            if (Index < 0)
            {
                cmdFixSpike.Enabled = false;
                MessageBox.Show("No spike found!");
                return;
            }

            m_FixedQuote = Quotes[Index];
            Item = _LocateItem(m_FixedQuote.T);
            if (Item is not null)
            {
                _HighlightChange(m_FixedQuote);
                cmdFixSpike.Enabled = true;
            }
        }

        private ListViewItem _LocateItem(DateTime T)
        {
            foreach (ListViewItem Item in lvwData.Items)
            {
                if (DateTime.Parse(Item.Text) == T)
                {
                    _SetSelItem(Item);
                    Item.Selected = true;
                    Item.EnsureVisible();
                    return Item;
                }
            }
            return null;
        }

        private void _HighlightChange(SingleQuote Quote)
        {
            var high = Color.Yellow;
            var normal = Color.White;

            if (Quote is null)
            {
                txtOpen.BackColor = txtHigh.BackColor = txtLow.BackColor =
                txtLast.BackColor = txtWap.BackColor = txtVol.BackColor = normal;
            }
            else
            {
                txtOpen.BackColor = ((decimal)Quote.O).QuoteFormat() == txtOpen.Text ? normal : high;
                txtHigh.BackColor = ((decimal)Quote.H).QuoteFormat() == txtHigh.Text ? normal : high;
                txtLow.BackColor  = ((decimal)Quote.L).QuoteFormat() == txtLow.Text  ? normal : high;
                txtLast.BackColor = ((decimal)Quote.C).QuoteFormat() == txtLast.Text ? normal : high;
                txtWap.BackColor  = ((decimal)Quote.W).QuoteFormat() == txtWap.Text  ? normal : high;
                txtVol.BackColor = Quote.V.ToString() == txtVol.Text ? normal : high;
            }
        }

        private void cmdFixSpike_Click(object sender, EventArgs e)
        {
            if (m_FixedQuote is null) { MessageBox.Show("Can't fix spike"); return; }
            _SetQuote(m_FixedQuote);
        }

        private void cmdGetData_Click(object eventSender, EventArgs eventArgs)
        {
            Cursor = Cursors.WaitCursor;
            var Dp = DataSites.CreateDataProvider((DataSite)MTools.GetItemData(cboDPs, cboDPs.SelectedIndex));
            Dp.UseRawData = true;
            var Quotes = Dp.GetHistoryQuotes(m_Security.Symbol, _IntraMode, dtpDate.Value.Date, dtpDate.Value.Date);
            if (Quotes is null) { MessageBox.Show($"Can't find the quote from {cboDPs.Text}"); return; }
            if (Quotes.FindIndex(dtpDate.Value) < 0) { MessageBox.Show("Can't retrieve date"); return; }
            _SetQuote(Quotes[0]);
            Cursor = Cursors.Default;
        }

        private void cmdUpdate_Click(object eventSender, EventArgs eventArgs)
        {
            var Quote = _GetQuote();
            if (Quote is null) { MessageBox.Show("Invalid quote input"); return; }

            if (_DataStoreSite == DataSite.BlashServer)
            {
                if (MBlash.g_ClientSession.Active)
                    MBlash.g_ClientSession.Execute(Blash.SessionCommand.UpdateQuote, Quote, m_Security.Symbol, _IntraMode);
                else
                { MessageBox.Show("Blash Server disconnected."); return; }
            }
            else if (_DataStoreSite == DataSite.JetDB)
            {
                if (MBlash.g_DataJetDb.UpdateQuote(m_Security.Symbol, _IntraMode, Quote))
                    MessageBox.Show("Quote was updated sucessfully");
                else
                { MessageBox.Show("Failed to update quote"); return; }
            }

            var Item = _LocateItem(Quote.T);
            if (Item is not null)
            {
                Item.SubItems[ITEM_OPEN].Text  = ((decimal)Quote.O).QuoteFormat();
                Item.SubItems[ITEM_HIGH].Text  = ((decimal)Quote.H).QuoteFormat();
                Item.SubItems[ITEM_LOW].Text   = ((decimal)Quote.L).QuoteFormat();
                Item.SubItems[ITEM_CLOSE].Text = ((decimal)Quote.C).QuoteFormat();
                Item.SubItems[ITEM_WAP].Text   = ((decimal)Quote.W).QuoteFormat();
                Item.SubItems[ITEM_VOL].Text = Quote.V.ToString();
            }
            _HighlightChange(default);
        }

        private void cmdFindGap_Click(object sender, EventArgs e)
        {
            if (_ProviderSite != DataSite.JetDB) { MessageBox.Show("Please select JetDatabase as source"); return; }

            var dt = MBlash.g_DataJetDb.GetSecurityDates(m_Security.Symbol, _optDataType_1.Checked);
            if (dt.Rows.Count == 0) return;

            int index = 0;
            short lastNum = dt.Rows[index].Value<short>("number", 0);
            do
            {
                if (lastNum == dt.Rows[index].Value<short>("number", 0))
                {
                    lastNum++;
                    index++;
                }
                else
                {
                    dtpDate.Value = m_Security.Market.Calendar.NumToDate(lastNum);
                    xdrRange.BegDate = m_Security.Market.Calendar.NumToDate((int)(lastNum - 1));
                    xdrRange.EndDate = m_Security.Market.Calendar.NumToDate(dt.Rows[index].Value<int>("number", 0));
                    _showQuotes();
                    return;
                }
            }
            while (index < dt.Rows.Count - 1);
            MessageBox.Show("Can't find any missing quotes.");
        }

        private void FData_Load(object sender, EventArgs e)
        {
            MinimumSize = new Size(Width, 300);
            MaximumSize = new Size(Width, 700);
            _SetupDSs();
        }

        private void _ResetData()
        {
            string qtype = _IntraMode ? "Intraday" : "Daily";
            lvwData.Items.Clear();
            if (m_Security is not null)
                Text = $"{m_Security.Symbol}: Data Editor ({qtype}) {xdrRange.BegDate.Format()} - {xdrRange.EndDate.Format()}";
        }

        private void optDataType_CheckedChanged(object sender, EventArgs e)
        {
            _SetupDPs();
            if (m_Security is null) return;
            if (_IntraMode)
            {
                xdrRange.MaxDate = m_Security.Market.Calendar.MaxHistoryDate() + new TimeSpan(1, 0, 0, 0);
                xdrRange.MinDate = m_Security.IntraBeg;
                xdrRange.EndDate = m_Security.IntraEnd;
                xdrRange.BegDate = m_Security.IntraEnd;
            }
            else
            {
                xdrRange.MaxDate = DateTime.Now.Date.AddDays(1d);
                xdrRange.MinDate = m_Security.DailyBeg;
                xdrRange.EndDate = m_Security.DailyEnd;
                xdrRange.BegDate = new DateTime(xdrRange.EndDate.Year, xdrRange.EndDate.Month, 1);
            }
            _ResetData();
        }

        [System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)]
        public string StockName
        {
            get => m_Security.Symbol;
            set { m_Security = SecurityCache.Security(value); optDataType_CheckedChanged(null, null); }
        }

        public Form WinForm => this;

        private void lvwData_ItemActivate(object sender, EventArgs e)
        {
            _SetSelItem(lvwData.SelectedItems[0]);
            _HighlightChange(default);
        }

        private void _SetSelItem(ListViewItem Item)
        {
            dtpDate.Value = DateTime.Parse(Item.Text);
            txtOpen.Text = Item.SubItems[ITEM_OPEN].Text;
            txtHigh.Text = Item.SubItems[ITEM_HIGH].Text;
            txtLow.Text = Item.SubItems[ITEM_LOW].Text;
            txtLast.Text = Item.SubItems[ITEM_CLOSE].Text;
            txtWap.Text = Item.SubItems[ITEM_WAP].Text;
            txtVol.Text = Item.SubItems[ITEM_VOL].Text;
            dtpBatchDate.Value = DateTime.Parse(Item.Text);
        }

        private void cmdSave_Click(object sender, EventArgs e)
        {
            var Quotes = _GetQuotes();
            if (Quotes is null) { MessageBox.Show("No quotes loaded."); return; }

            int SaveCount = 0;
            if (_DataStoreSite == DataSite.JetDB)
            {
                SaveCount = DataSites.SaveQuotes(m_Security.Symbol, _IntraMode, Quotes);
                if (SaveCount > 0)
                {
                    var cmd = (OleDbCommand)MasterDB.CreateCmd("UPDATE tblMissingDates SET done=TRUE WHERE stock=? AND qdate=? AND qtype=1;");
                    cmd.Parameters.Add("@0", OleDbType.VarChar).Value = m_Security.Symbol;
                    cmd.Parameters.Add("@1", OleDbType.Date).Value = Quotes[0].T.Date;
                    cmd.ExecuteNonQuery();
                    MBlash.g_Log.WriteMsg($"{m_Security.Symbol}: loaded {SaveCount}/{Quotes.Count} intraday quotes of date {Quotes[0].T.ISO8601()} from file");
                }
            }
            else if (_DataStoreSite == DataSite.File)
            {
                SaveCount = DataSites.GetDataStorage(DataSite.File).InsertQuotes(m_Security.Symbol, _IntraMode, Quotes);
            }
            else if (_DataStoreSite == DataSite.BlashServer)
            {
                if (MBlash.g_ClientSession.Active)
                {
                    var packet = new PacketData();
                    packet.Command = Blash.SessionCommand.SaveQuotes;
                    packet.AddData(m_Security.Symbol, _IntraMode, m_Security.LargeDb);
                    packet.AddQuotes(Quotes);
                    MBlash.g_ClientSession.Execute(packet);
                }
                else
                    MessageBox.Show("Not connected to BLASH server");
                return;
            }

            MessageBox.Show(SaveCount == Quotes.Count
                ? $"{SaveCount} quotes saved"
                : $"{SaveCount}/{Quotes.Count} quotes saved");
        }

        private float _getNum(string text)
        {
            float.TryParse(text, out float result);
            return result;
        }

        private QuoteSeries _GetQuotes()
        {
            if (lvwData.Items.Count == 0) return default;
            var Quotes = new QuoteSeries();
            foreach (ListViewItem Item in lvwData.Items)
                Quotes.AddQuote(
                    DateTime.Parse(Item.Text),
                    _getNum(Item.SubItems[ITEM_OPEN].Text),
                    _getNum(Item.SubItems[ITEM_HIGH].Text),
                    _getNum(Item.SubItems[ITEM_LOW].Text),
                    _getNum(Item.SubItems[ITEM_CLOSE].Text),
                    _getNum(Item.SubItems[ITEM_WAP].Text),
                    long.TryParse(Item.SubItems[ITEM_VOL].Text, out long v) ? v : 0L);
            Quotes.Sort();
            return Quotes;
        }

        private void _setupQuotes(QuoteSeries Quotes)
        {
            lvwData.Items.Clear();
            if (Quotes is null)
            {
                txtVolTotal.Text = "0";
                lblCount.Text = "0";
                return;
            }

            long totVol = 0L;
            string timeFmt = _IntraMode ? "MM/dd/yy HH:mm" : "MM/dd/yyyy";

            foreach (SingleQuote q in Quotes)
            {
                if (chkZeroVol.CheckState == CheckState.Unchecked || (q.V > 0 && chkZeroVol.CheckState == CheckState.Checked))
                {
                    var Item = new ListViewItem(q.T.ToString(timeFmt));
                    Item.Name = "K" + lvwData.Items.Count.ToString();
                    lvwData.Items.Add(Item);
                    MTools.AddSubItem(Item, ITEM_OPEN,  ((decimal)q.O).QuoteFormat());
                    MTools.AddSubItem(Item, ITEM_HIGH,  ((decimal)q.H).QuoteFormat());
                    MTools.AddSubItem(Item, ITEM_LOW,   ((decimal)q.L).QuoteFormat());
                    MTools.AddSubItem(Item, ITEM_CLOSE, ((decimal)q.C).QuoteFormat());
                    MTools.AddSubItem(Item, ITEM_WAP,   ((decimal)q.W).QuoteFormat());
                    MTools.AddSubItem(Item, ITEM_VOL, q.V.ToString());
                    totVol += q.V;
                }
            }

            txtVolTotal.Text = totVol.ToString();
            lblCount.Text = lvwData.Items.Count.ToString();
            cmdSave.Enabled = lvwData.Items.Count > 0;
            cmdFindSpike.Enabled = lvwData.Items.Count > 0;
            cmdFixSpike.Enabled = false;
            cmdDelete.Enabled = lvwData.Items.Count > 0;
        }

        private bool _openQuotesFile()
        {
            string Temp = MBlash.g_IntraFilePath + m_Security.Symbol;
            if (!Directory.Exists(Temp))
            {
                Temp = MBlash.g_IntraFilePath;
                if (!Directory.Exists(Temp))
                    Temp = Path.GetDirectoryName(MBlash.g_Config.GetString("System", "DB"));
            }

            ofDialog.Title = "Browse for issue intraday file...";
            ofDialog.Filter = "Data (*.txt)|*.txt|All Files (*.*)|*.*";
            ofDialog.FilterIndex = 1;
            ofDialog.InitialDirectory = Temp;
            if (ofDialog.ShowDialog() != DialogResult.OK) return false;

            string Symbol;
            DateTime BegDate, EndDate;
            try
            {
                Symbol = ofDialog.FileName;
                Temp = Path.GetFileName(Symbol);
                if (_IntraMode)
                {
                    BegDate = EndDate = new DateTime(
                        int.Parse(Temp.Substring(0, 4)),
                        int.Parse(Temp.Substring(4, 2)),
                        int.Parse(Temp.Substring(6, 2)));
                }
                else
                {
                    BegDate = new DateTime(
                        int.Parse(Temp.Substring(0, 2)),
                        int.Parse(Temp.Substring(2, 2)),
                        int.Parse(Temp.Substring(4, 2)));
                    EndDate = new DateTime(
                        int.Parse(Temp.Substring(7, 2)),
                        int.Parse(Temp.Substring(9, 2)),
                        int.Parse(Temp.Substring(11, 2)));
                }
                Symbol = Path.GetFileName(Path.GetDirectoryName(Symbol));
            }
            catch { return false; }

            var cmd = (OleDbCommand)MasterDB.CreateCmd("SELECT * FROM tblMissingDates WHERE stock=? AND qtype = ? AND (qdate>=? AND qdate<=?) AND (NOT done);");
            cmd.Parameters.Add("@0", OleDbType.VarChar).Value = Symbol;
            cmd.Parameters.Add("@1", OleDbType.Integer).Value = _IntraMode ? 1 : 0;
            cmd.Parameters.Add("@2", OleDbType.Date).Value = BegDate;
            cmd.Parameters.Add("@3", OleDbType.Date).Value = EndDate;
            var dt = MasterDB.GetDataTable(cmd);
            if (dt is null || dt.Rows.Count == 0)
            {
                if (MessageBox.Show("This file is not in missing list. Are you sure to load it?",
                    "", MessageBoxButtons.YesNo) != DialogResult.Yes)
                    return false;
            }

            xdrRange.BegDate = BegDate;
            xdrRange.EndDate = EndDate;
            m_Security = SecurityCache.Security(Symbol);
            return true;
        }

        private DataSite _ProviderSite
        {
            get => (DataSite)MTools.GetItemData(cboDPs, cboDPs.SelectedIndex);
            set
            {
                if (value == DataSite.File)
                {
                    _optDataType_1.Checked = true;
                    _optDataType_0.Enabled = false;
                    _optDataType_1.Enabled = false;
                    xdrRange.Visible = false;
                    cmdFindGap.Enabled = false;
                }
                else
                {
                    _optDataType_0.Checked = true;
                    _optDataType_0.Enabled = true;
                    _optDataType_1.Enabled = true;
                    xdrRange.Visible = true;
                    cmdFindGap.Enabled = true;
                }
            }
        }

        private DataSite _DataStoreSite => (DataSite)MTools.GetItemData(cboDSs, cboDSs.SelectedIndex);

        private void _processSnapshotQuotes(Blash.SessionRequest request)
        {
            var col = (Dictionary<string, object>)request.Result;
            var quotes = col.ContainsKey("Quotes") ? (QuoteSeries)col["Quotes"] : null;
            if (InvokeRequired)
                Invoke(new _setupQuotesInvoker(_setupQuotes), new object[] { quotes });
            else
                _setupQuotes(quotes);
        }

        private void _showQuotes()
        {
            var Site = _ProviderSite;
            lblCount.Text = "0";

            if (Site == DataSite.File)
            {
                if (!_openQuotesFile()) return;
            }
            else if (Site == DataSite.BlashServer)
            {
                if (MBlash.g_ClientSession.Active)
                {
                    var BarSize = _IntraMode ? TimeFrame.Min1 : TimeFrame.Day;
                    MBlash.g_ClientSession.GetRemoteQuotes(
                        new Blash.ProcessResult(_processSnapshotQuotes),
                        m_Security.Symbol, BarSize, xdrRange.BegDate, xdrRange.EndDate, false, true);
                }
                else
                    MessageBox.Show("No blash server available.");
                return;
            }
            else if (Site == DataSite.XinDa)
                return;

            Cursor = Cursors.WaitCursor;
            var Dp = DataSites.GetDataProvider(Site);
            Dp.UseRawData = true;
            _setupQuotes(Dp.GetHistoryQuotes(m_Security.Symbol, _IntraMode, xdrRange.BegDate, xdrRange.EndDate));
            Cursor = Cursors.Default;
        }

        private void cmdLoad_Click(object sender, EventArgs e)
        {
            if (_IntraMode && m_Security.Market.Calendar.GetDateSpan(xdrRange.BegDate, xdrRange.EndDate) > 5)
            {
                MessageBox.Show("Can't open too many intradays");
                return;
            }
            _showQuotes();
        }

        private void xdrRange_Change(object Sender, EventArgs e) => _ResetData();

        private void cmdDelete_Click(object sender, EventArgs e)
        {
            var Quote = _GetQuote();
            if (Quote is null) { MessageBox.Show("Invalid quote input"); return; }
            if (MessageBox.Show("Are you sure to delete this quote?", "", MessageBoxButtons.YesNo) != DialogResult.Yes) return;

            if (_DataStoreSite == DataSite.BlashServer)
            {
                if (MBlash.g_ClientSession.Active)
                    MBlash.g_ClientSession.Execute(Blash.SessionCommand.DeleteQuote, m_Security.Symbol, _optDataType_1.Checked, Quote.T);
                else if (MBlash.g_DataJetDb.DeleteQuote(m_Security.Symbol, _optDataType_1.Checked, Quote.T))
                    MessageBox.Show("quotes deleted");
            }
            _showQuotes();
        }

        private void cmdCalcWap_Click(object sender, EventArgs e)
        {
            var quote = _GetQuote();
            quote.SetW(0f);
            _SetQuote(quote);
        }

        private void _setUI()
        {
            if (chkPrice.Checked && chkVol.Checked)
            {
                lblPO.Text = nudOld.Value.ToString(); lblPN.Text = nudNew.Value.ToString();
                lblVO.Text = nudNew.Value.ToString(); lblVN.Text = nudOld.Value.ToString();
            }
            else if (chkPrice.Checked)
            {
                lblPO.Text = nudOld.Value.ToString(); lblPN.Text = nudNew.Value.ToString();
                lblVO.Text = "1"; lblVN.Text = "1";
            }
            else if (chkVol.Checked)
            {
                lblPO.Text = "1"; lblPN.Text = "1";
                lblVO.Text = nudOld.Value.ToString(); lblVN.Text = nudNew.Value.ToString();
            }
        }

        private void cmdApplyRatioBatch_Click(object sender, EventArgs e)
        {
            if (!chkPrice.Checked && !chkBatchVol.Checked)
            {
                MessageBox.Show("Please select ToPrice and/or ToVol.");
                return;
            }
            if (MessageBox.Show("Are you sure to apply split ratio to these quotes?",
                "", MessageBoxButtons.YesNo) != DialogResult.Yes) return;

            int rowCount = MBlash.g_DataJetDb.ApplyRatio(m_Security.Symbol, dtpBatchDate.Value.Date,
                (int)Math.Round(nudOld.Value), (int)Math.Round(nudNew.Value), chkPrice.Checked, chkBatchVol.Checked);
            _showQuotes();
            MessageBox.Show($"{rowCount} rows updated");
        }

        private void chkPrice_CheckedChanged(object sender, EventArgs e) => _setUI();
        private void chkBatchVol_CheckedChanged(object sender, EventArgs e) => _setUI();
        private void nudOld_ValueChanged(object sender, EventArgs e) => _setUI();
        private void nudNew_ValueChanged(object sender, EventArgs e) => _setUI();

        private void cmdRepair_Click(object sender, EventArgs e)
        {
            DataJetDB.RefreshLinks(m_Security.Symbol, false);
        }
    }
}

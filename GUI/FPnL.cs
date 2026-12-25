using System.Data;
using System.Data.OleDb;
using System.Text.RegularExpressions;
using WPSNET.Common;

namespace Blash
{


    public partial class FPnL
    {

        private const int TRANS_DATE = 1;
        private const int TRANS_NAME = 2;
        private const int TRANS_ACTION = 3;
        private const int TRANS_SHARES = 4;
        private const int TRANS_PRICE = 5;
        private const int TRANS_FEES = 6;
        private const int TRANS_AMOUNT = 7;
        private const int TRANS_NOTE = 8;

        private const int POS_NAME = 1;
        private const int POS_OPENDATE = 2;
        private const int POS_CLOSEDDATE = 3;
        private const int POS_COUNT = 4;
        private const int POS_SHARES = 5;
        private const int POS_BASIS = 6;
        private const int POS_PRICE = 7;
        private const int POS_VALUE = 8;
        private const int POS_RAMOUNT = 9;
        private const int POS_REALIZED = 10;
        private const int POS_MTM = 11;
        private const int POS_FEES = 12;
        private const int POS_DIVIDEND = 13;
        private const int POS_GAIN = 14;
        private const int POS_PERFORM = 15;

        private bool m_Initialized = false;

        private delegate void _setCashUsageInvoker(float cashUsage);

        public FPnL()
        {
            InitializeComponent();
        }

        private string _fmtDate(DateTime d) => d.ToString("MM/dd/yy");

        private void _setupAccounts()
        {
            cboAccounts.Items.Clear();
            cboAccounts.Items.Add("(All)");
            cboAccounts.Items.Add("IB");
            cboAccounts.Items.Add("Ameritrade");
            cboAccounts.SelectedIndex = 1;
        }

        private void _setupSymbolList()
        {
            if (!m_Initialized)
            {
                return;
            }
            cboStocks.Items.Clear();
            cboStocks.Items.Add("(All)");

            string sql;
            DataTable dt;
            OleDbCommand cmd;

            sql = "SELECT DISTINCT symbol FROM tblPositions WHERE open_date>=? AND open_date<? ORDER BY symbol ASC;";

            cmd = (OleDbCommand)MasterDB.CreateCmd(sql);
            cmd.Parameters.Add("@0", OleDbType.Date).Value = drPositions.BegDate;
            cmd.Parameters.Add("@1", OleDbType.Date).Value = drPositions.EndDate.AddDays(1);
            dt = MasterDB.GetDataTable(cmd);

            foreach (DataRow dr in dt.Rows)
                cboStocks.Items.Add(dr["symbol"]);
        }

        private void _setupPositions()
        {

            if (!m_Initialized)
            {
                return;
            }

            _setGnLText(txtPNL, 0f);
            _setGnLText(txtMTM, 0f);
            txtCashUsage.Text = "";

            lvxPositions.Items.Clear();

            string positionSQL = "";
            if (chkClosed.CheckState == CheckState.Checked & chkOpen.CheckState == CheckState.Checked)
            {
                positionSQL = "TRUE";
            }
            else if (chkClosed.CheckState == CheckState.Checked)
            {
                positionSQL = "shares=0";
            }
            else if (chkOpen.CheckState == CheckState.Checked)
            {
                positionSQL = "shares<>0";
            }
            else
            {
                return;
            }

            if (cboStocks.Text != "(All)" && !string.IsNullOrEmpty(cboStocks.Text.Trim()))
            {
                positionSQL += " AND symbol=" + cboStocks.Text.Quote1();
            }

            if (cboAccounts.Text == "IB")
            {
                positionSQL += " AND account=2";
            }
            else if (cboAccounts.Text == "Ameritrade")
            {
                positionSQL += " AND account=1";
            }
            else
            {
            }

            string sql;
            DataTable dt;
            OleDbCommand cmd;
            sql = "SELECT tblPositions.*, earndate FROM tblPositions LEFT JOIN tblStocks ON tblPositions.symbol = tblStocks.stock WHERE ";
            if (optFirstDate.Checked)
            {
                sql += positionSQL + " AND open_date>=? AND open_date<=? ORDER BY open_date DESC;";
            }
            else
            {
                sql += positionSQL + " AND close_date>=? AND close_date<=? ORDER BY close_date ASC;";
            }
            cmd = (OleDbCommand)MasterDB.CreateCmd(sql);
            cmd.Parameters.Add("@0", OleDbType.DBDate).Value = drPositions.BegDate;
            cmd.Parameters.Add("@1", OleDbType.DBDate).Value = drPositions.EndDate.AddDays(1);
            dt = MasterDB.GetDataTable(cmd);

            ListViewItem item;
            ListViewItem[] items;
            float gain, unrealized, price, perform;
            float totalGain = 0f;
            float totalValue = 0f;
            float totalMTM = 0f;
            if (dt.Rows.Count == 0)
            {
                return;
            }

            int i = 0;
            items = new ListViewItem[dt.Rows.Count];
            foreach (DataRow dr in dt.Rows)
            {
                float basis = dr.Value<float>("basis", 0f);
                int shares = dr.GetInt("shares");
                string symbol = dr.GetString("symbol");

                item = new ListViewItem(dr.GetInt("position_id").ToString());
                MTools.AddSubItem(item, POS_NAME, symbol);
                MTools.AddSubItem(item, POS_OPENDATE, _fmtDate(Convert.ToDateTime(dr["open_date"])));
                MTools.AddSubItem(item, POS_CLOSEDDATE, _fmtDate(Convert.ToDateTime(dr["close_date"])));
                MTools.AddSubItem(item, POS_COUNT, dr.GetInt("num_trans").ToString());
                MTools.AddSubItem(item, POS_SHARES, shares.ToString());

                if (shares == 0)
                {
                    unrealized = 0f;
                    price = dr.Value<float>("last_price", 0f);
                }
                else
                {
                    try
                    {
                        price = MasterDB.GetSecurityProps(symbol).Value<float>("close", 0f);
                    }
                    catch
                    {
                        price = 0f;
                    }
                    unrealized = (price - basis) * shares;
                }

                float pnl = dr.Value<float>("pnl", 0f);
                float dividend = dr.Value<float>("dividend", 0f);
                float fees = dr.Value<float>("fees", 0f);
                gain = pnl + unrealized + dividend - fees;
                perform = MBlash.CalcPerform(price, basis, shares, dr.Value<float>("realized_total", 0f), pnl, dividend, fees);

                totalGain += gain;
                totalMTM += unrealized;

                MTools.AddSubItem(item, POS_BASIS,   ((decimal)basis).QuoteFormat());
                MTools.AddSubItem(item, POS_PRICE,   ((decimal)price).QuoteFormat());
                MTools.AddSubItem(item, POS_VALUE,   ((decimal)(price * shares)).QuoteFormat());
                MTools.AddSubItem(item, POS_RAMOUNT, ((decimal)dr.Value<float>("realized_total", 0f)).QuoteFormat());

                totalValue += Math.Abs(price * shares);

                MTools.AddSubItem(item, POS_REALIZED, ((decimal)pnl).QuoteFormat());
                MTools.AddSubItem(item, POS_MTM,      ((decimal)unrealized).QuoteFormat());
                MTools.AddSubItem(item, POS_FEES,     ((decimal)fees).QuoteFormat());
                MTools.AddSubItem(item, POS_DIVIDEND, ((decimal)dividend).QuoteFormat());
                MTools.AddSubItem(item, POS_GAIN,     ((decimal)gain).QuoteFormat());
                MTools.AddSubItem(item, POS_PERFORM, perform.SignedFormat("0.0"));
                MBlash.SetItemEarnDateColor(item, dr);
                items[i] = item;
                i += 1;
            }

            lvxPositions.Items.AddRange(items);

            txtValue.Text = ((decimal)totalValue).QuoteFormat();
            txtCount.Text = lvxPositions.Items.Count.ToString();
            int numDays = (int)(drPositions.EndDate - drPositions.BegDate).TotalDays;
            if (numDays >= 0)
                numDays += 1;

            _setGnLText(txtPNL, totalGain);
            _setGnLText(txtMTM, totalMTM);
        }

        private void _setGnLText(TextBox box, float gain)
        {
            if (gain > 0f)
            {
                box.BackColor = Color.GreenYellow;
                box.ForeColor = Color.Black;
            }
            else if (gain < 0f)
            {
                box.BackColor = Color.Red;
                box.ForeColor = Color.White;
            }
            else
            {
                box.ForeColor = Color.FromKnownColor(KnownColor.WindowText);
                box.BackColor = Color.FromKnownColor(KnownColor.Window);
            }
            box.Text = ((decimal)gain).QuoteFormat();
        }

        private void _setupTransactions(int positionId)
        {
            string symbol;
            string sql;
            OleDbCommand cmd;
            DataTable dt;
            lvxTransactions.Items.Clear();
            if (positionId == 0)
            {
                sql = "SELECT TOP 1 * FROM tblTransactions WHERE position_id = 0 ORDER BY tradetime DESC;";
                dt = MasterDB.GetDataTable(sql);
                if (dt.Rows.Count == 0) return;
                symbol = dt.Rows[0].GetString("symbol");
            }
            else
            {
                sql = "SELECT * FROM tblPositions WHERE position_id=" + positionId;
                dt = MasterDB.GetDataTable(sql);
                symbol = dt.Rows[0].GetString("symbol");
            }

            cmd = (OleDbCommand)MasterDB.CreateCmd("SELECT * FROM tblTransactions WHERE symbol=? AND position_id = ? ORDER BY tradetime, trans_id ASC;");
            cmd.Parameters.Add("@0", OleDbType.VarChar).Value = symbol;
            cmd.Parameters.Add("@1", OleDbType.Integer).Value = positionId;
            dt = MasterDB.GetDataTable(cmd);
            ListViewItem Item;
            ListViewItem[] Items;
            int I;
            if (dt.Rows.Count == 0)
            {
                return;
            }
            I = 0;
            Items = new ListViewItem[dt.Rows.Count];
            foreach (DataRow dr in dt.Rows)
            {
                Item = new ListViewItem(dr.GetInt("trans_id").ToString());
                MTools.AddSubItem(Item, TRANS_DATE, Convert.ToDateTime(dr["tradetime"]).ToString("MM/dd/yyyy HH:mm:ss"));
                MTools.AddSubItem(Item, TRANS_NAME, dr.GetString("symbol"));
                MTools.AddSubItem(Item, TRANS_ACTION, dr.GetString("action"));
                MTools.AddSubItem(Item, TRANS_SHARES, dr.GetInt("shares").ToString());
                MTools.AddSubItem(Item, TRANS_PRICE,  dr.Value<decimal>("price", 0m).QuoteFormat());
                MTools.AddSubItem(Item, TRANS_FEES,   dr.Value<decimal>("fee", 0m).QuoteFormat());
                MTools.AddSubItem(Item, TRANS_AMOUNT, dr.Value<decimal>("amount", 0m).QuoteFormat());
                Items[I] = Item;
                I += 1;
            }
            lvxTransactions.Items.AddRange(Items);
        }

        private void FPnL_Load(object sender, EventArgs e)
        {

            MinimumSize = new Size(Width, 300);
            MaximumSize = new Size(Width, 700);
            ContextMenuStrip = MBlash.g_BlashWin.msContextPopup;

            var openPositionDate = _getOpenPositionDate();
            drPositions.BegDate = new DateTime(openPositionDate.Year, openPositionDate.Month, 1);

            drPositions.EndDate = DateTime.Now.Date;

            _setupAccounts();

            m_Initialized = true;

            _setupSymbolList();
            cboStocks.SelectedIndex = 0;

            // _setupPositions()
        }

        private int _getNewPositionId()
        {
            var cmd = MasterDB.CreateCmd("SELECT MAX(position_id) AS maxid FROM tblPositions;");
            return Convert.ToInt32(cmd.ExecuteScalar()) + 1;
        }

        private DateTime _getOpenPositionDate()
        {
            var cmd = MasterDB.CreateCmd("SELECT MIN(open_date) AS odate FROM tblPositions WHERE shares>0;");
            return Convert.ToDateTime(cmd.ExecuteScalar());
        }

        private void _addPosition()
        {
            int posId;
            string symbol = "";

            posId = _getNewPositionId();

            foreach (ListViewItem item in lvxTransactions.Items)
            {
                if (item.Checked)
                {
                    symbol = item.SubItems[TRANS_NAME].Text;
                    MasterDB.UpdateTransPosition(int.Parse(item.Text), posId);
                }
            }

            MasterDB.UpdatePosition(posId, symbol);

            _setupTransactions(0);
            _setupPositions();
            _setupSymbolList();
        }

        private void cmdMerge_Click(object sender, EventArgs e)
        {
            if (lvxTransactions.GetCheckCount() < 2)
            {
                MessageBox.Show("You must check at least 2 items first");
                return;
            }
            if (MessageBox.Show("This action can't be undone. Sure to continue?", "", MessageBoxButtons.YesNo) != DialogResult.Yes)
                return;

            int id = 0;
            foreach (ListViewItem item in lvxTransactions.Items)
            {
                if (item.Checked)
                {
                    int itemId = int.Parse(item.Text);
                    if (id == 0) id = itemId;
                    if (id != itemId)
                        MasterDB.MergeTransaction(id, itemId);
                }
            }
            _setupTransactions(0);
        }

        private void _checkedChanged(object sender, EventArgs e)
        {
            _setupPositions();
        }

        private void drPositions_Change(object Sender, EventArgs e)
        {
            _setupPositions();
            _setupSymbolList();
        }

        private void cmdClose_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void optTransResolved_CheckedChanged(object sender, EventArgs e)
        {
            cmdDelTrans.Enabled = optTransResolved.Checked;
            if (lvxPositions.SelectedItems.Count == 0)
            {
                lvxTransactions.Items.Clear();
                return;
            }
            _setupTransactions(int.Parse(lvxPositions.SelectedItems[0].Text));
        }

        private void optTransUnresolved_CheckedChanged(object sender, EventArgs e)
        {
            cmdDelTrans.Enabled = optTransResolved.Checked;
            _setupTransactions(0);
        }

        private void lvxPositions_ItemDoubleClick(ListViewItem Item)
        {
            MBlash.OpenStockWin(Item.SubItems[POS_NAME].Text, "FChart", true);
        }

        private void lvxPositions_ItemLeftClick(ListViewItem Item, ListViewItem.ListViewSubItem SubItem)
        {
            if (optTransResolved.Checked)
                _setupTransactions(int.Parse(Item.Text));
        }

        private void lvxPositions_ItemRightClick(ListViewItem Item, Point PointObj)
        {
            Form argWinObj = this;
            MBlash.ShowPopupMenu(argWinObj, Item.SubItems[POS_NAME].Text);
        }

        private void cmdUpdate_Click(object sender, EventArgs e)
        {
            string[] Names;
            if (lvxPositions.Items.Count == 0)
            {
                return;
            }
            Names = new string[lvxPositions.Items.Count];
            int I = 0;
            foreach (ListViewItem item in lvxPositions.Items)
            {
                Names[I] = item.SubItems[POS_NAME].Text;
                I += 1;
            }
            /* TODO ERROR: Skipped IfDirectiveTrivia
            #If False Then
            *//* TODO ERROR: Skipped DisabledTextTrivia
                    Dim tq As TickQuotes = g_QuoteTracker.GetLastPrices(Names)
                    If tq Is Nothing OrElse tq.Count = 0 Then
                        Exit Sub
                    End If

                    Dim quote As SingleQuote, key As String
                    Dim shares As Integer
                    Dim basis As Single
                    Dim realized_pnl, realized_total As Single
                    Dim mtm As Single
                    Dim total As Single = 0
                    Dim total_mtm As Single = 0
                    Dim perform As Single
                    For Each item In lvxPositions.Items
                        key = item.SubItems(POS_NAME).Text
                        shares = ParseNum(item.SubItems(POS_SHARES).Text)
                        quote = tq.Quote(key)
                        If shares <> 0 AndAlso (quote IsNot Nothing) Then
                            basis = item.SubItems(POS_BASIS).Text
                            realized_pnl = ParseNum(item.SubItems(POS_REALIZED).Text)
                            item.SubItems(POS_PRICE).Text = quote.C
                            mtm = (quote.C - basis) * shares
                            item.SubItems(POS_MTM).Text = FmtQuote(mtm)
                            item.SubItems(POS_GAIN).Text = FmtQuote(mtm + realized_pnl)
                            realized_total = ParseNum(item.SubItems(POS_RAMOUNT).Text)
                            perform = CalcPerform(quote.C, basis, shares, realized_total, realized_pnl)
                            item.SubItems(POS_PERFORM).Text = FmtSignedNum(perform, "0.0")
                        Else

                        End If
                        total_mtm += mtm
                        total += mtm + realized_pnl
                    Next

                    _setGnLText(txtPNL, total)
                    _setGnLText(txtMTM, total_mtm)
            *//* TODO ERROR: Skipped EndIfDirectiveTrivia
            #End If
            */
        }

        private int _importIbTransactions(FileStream fs)
        {
            string[] TransData = null;
            string LineData;

            var sr = new StreamReader(fs);
            // Dim linenum As Integer = 0
            int numTrans = 0;
            bool bRet;
            do
            {
                LineData = sr.ReadLine();
                if (LineData is null)
                {
                    break;
                }
                // linenum += 1
                TransData = LineData.Split('|');
                if (TransData.Length == 16)
                {
                    if (TransData[5].Contains("BUY"))
                        TransData[5] = "BUY";
                    else if (TransData[5].Contains("SELL"))
                        TransData[5] = "SELL";
                    else
                        throw new Exception("Can't identify action name");

                    bRet = MasterDB.AddTransaction(TradeBrokers.IBTRADE, TransData[2], DateTime.ParseExact(TransData[7] + TransData[8], "yyyyMMddHH:mm:ss", null), TransData[5], float.Parse(TransData[12]), int.Parse(TransData[10]), -float.Parse(TransData[13]), -float.Parse(TransData[14]), TransData[1]);
                    if (bRet) numTrans += 1;
                }
            }
            while (true);
            fs.Close();

            return numTrans;

        }

        private void cmdImportIB_Click(object sender, EventArgs e)
        {
            var ofd = new OpenFileDialog();
            ofd.InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);
            ofd.Filter = "tradelog files (*.txt)|*.txt|All files (*.*)|*.*";
            ofd.FilterIndex = 1;
            ofd.RestoreDirectory = true;

            if (ofd.ShowDialog() == DialogResult.OK)
            {
                var fs = ofd.OpenFile();
                if (fs is not null)
                {
                    int numTrans = _importIbTransactions((FileStream)fs);
                    if (numTrans > 0)
                    {
                        MBlash.SetDbSig();
                        optTransUnresolved.PerformClick();
                        MessageBox.Show($"{numTrans} transactions imported");
                    }
                }
            }
        }

        private void cmdAddTrans_Click(object sender, EventArgs e)
        {
            if (lvxTransactions.GetCheckCount() == 0)
            {
                MessageBox.Show("There must be at least one transaction selected.");
                return;
            }

            ListViewItem posItem = null;
            string posName = "";
            int addShares = 0;

            foreach (ListViewItem item in lvxTransactions.Items)
            {
                if (item.Checked)
                {
                    posName = item.SubItems[TRANS_NAME].Text;
                    addShares = (int)Math.Round(addShares + double.Parse(item.SubItems[TRANS_SHARES].Text));
                }
            }

            foreach (ListViewItem item in lvxPositions.Items)
            {
                if (item.SubItems[POS_NAME].Text == posName)
                {
                    posItem = item;
                    break;
                }
            }

            if (posItem is null)
            {
                if (MessageBox.Show($"Can't find a matched position. Add a new position for '{posName}' of {addShares} shares?", "", MessageBoxButtons.YesNo) == DialogResult.Yes)
                    _addPosition();
                return;
            }

           
            if (!float.TryParse(posItem.SubItems[POS_SHARES].Text, out float shares) || shares == 0f)
            {
                MessageBox.Show("Please select an open position.");
                return;
            }


            string symbol = posItem.SubItems[POS_NAME].Text;
            int posId = int.Parse(posItem.Text);

            if (MessageBox.Show($"Add {addShares} shares of {symbol} to position {posId} of {posItem.SubItems[POS_SHARES].Text} shares?", "", MessageBoxButtons.YesNo) != DialogResult.Yes)
                return;

            foreach (ListViewItem item in lvxTransactions.Items)
            {
                if (item.Checked)
                    MasterDB.UpdateTransPosition(int.Parse(item.Text), posId);
            }

            MasterDB.UpdatePosition(posId);
            _setupTransactions(0);
            _setupPositions();
        }

        private void cmdReCalc_Click(object sender, EventArgs e)
        {
            var item = lvxPositions.SelectedItems.Count > 0 ? lvxPositions.SelectedItems[0] : null;
            if (item is null) return;
            MasterDB.UpdatePosition(int.Parse(item.Text));
            _setupPositions();
        }

        private void cmdDelTrans_Click(object sender, EventArgs e)
        {
            if (lvxTransactions.GetCheckCount() == 0)
            {
                MessageBox.Show("No transactions selected");
                return;
            }
            if (MessageBox.Show("Are you sure to remove trans from position?", "", MessageBoxButtons.YesNo) != DialogResult.Yes)
                return;

            string symbol = null;
            foreach (ListViewItem item in lvxTransactions.Items)
            {
                if (item.Checked)
                {
                    symbol = item.Text;
                    MasterDB.UpdateTransPosition(int.Parse(item.Text), 0);
                }
            }

            foreach (ListViewItem item in lvxPositions.Items)
            {
                if (item.SubItems[POS_NAME].Text == symbol && float.TryParse(item.SubItems[POS_SHARES].Text, out float shares) && shares != 0f)
                    MasterDB.UpdatePosition(int.Parse(item.Text)); 
            }

            _setupPositions();
        }

        private void cboStocks_SelectedIndexChanged(object sender, EventArgs e)
        {
            _setupPositions();
        }

        private void optDate_CheckedChanged(object sender, EventArgs e)
        {
            _setupPositions();
        }

        private void cboAccounts_SelectedIndexChanged(object sender, EventArgs e)
        {
            _setupPositions();
        }

        private void cmdEditor_Click(object sender, EventArgs e)
        {
            if (lvxTransactions.GetCheckCount() == 0)
            {
                MBlash.g_BlashWin.FTransaction.Show(this);
            }
            else
            {
                foreach (ListViewItem item in lvxTransactions.Items)
                {
                    if (item.Checked)
                    {
                        MBlash.g_BlashWin.FTransaction.SetTransaction(int.Parse(item.Text));
                        MBlash.g_BlashWin.FTransaction.Show(this);
                    }
                }
            }
        }

        private int _getAccount()
        {
            int account;
            if (cboAccounts.Text == "IB")
            {
                account = 2;
            }
            else if (cboAccounts.Text == "Ameritrade")
            {
                account = 1;
            }
            else
            {
                account = 0;
            }
            return account;
        }

        private void cmdCashUsage_Click(object sender, EventArgs e)
        {
            int account = _getAccount();
            string symbol = (cboStocks.Text == "(All)" || string.IsNullOrEmpty(cboStocks.Text.Trim()))
                ? ""
                : cboStocks.Text.Quote1();

            float usage;
            if (MBlash.g_ClientSession.Active)
                usage = Convert.ToSingle(MBlash.g_ClientSession.GetData(Blash.SessionCommand.GetCashUsage, drPositions.BegDate, drPositions.EndDate, account, symbol));
            else
                usage = MasterDB.GetCashUsage(drPositions.BegDate, drPositions.EndDate, account, symbol);

            _setCashUsage(usage);
        }

        private void _setCashUsage(float cashUsage)
        {
            txtCashUsage.Text = $"{cashUsage:0.00}";
        }

        public void SetCashUsage(float cashUsage)
        {
            if (InvokeRequired)
            {
                Invoke(new _setCashUsageInvoker(_setCashUsage), new object[] { cashUsage });
            }
            else
            {
                _setCashUsage(cashUsage);
            }
        }

        private void cmdGetIBTrans_Click(object sender, EventArgs e)
        {
            string token = MBlash.g_Config.GetString("IB", "Token");
            token = Microsoft.VisualBasic.Interaction.InputBox("Input Token String", "Download IB Transactions", token);
            if (string.IsNullOrEmpty(token)) return;

            string sql = "SELECT MAX(tradetime) AS tradedate FROM tblTransactions WHERE account=2;";
            DateTime maxDate = Convert.ToDateTime(MasterDB.CreateCmd(sql).ExecuteScalar());

            var httpData = new Blash.NetHTTP();
            var xmlDoc = new System.Xml.XmlDocument();
            System.Xml.XmlNode node;
            string msg = "";

            do
            {
                try
                {
                    Cursor = Cursors.WaitCursor;
                    string url = $"https://www.interactivebrokers.com/Universal/servlet/FlexStatementService.SendRequest?t={token}&q={MBlash.g_Config.GetString("IB", "Query")}";
                    httpData.KeepLive = true;
                    string xmlText = httpData.OpenURL(url, false);
                    if (string.IsNullOrEmpty(xmlText)) { msg = "Can't access IB FlexStatement web service."; break; }

                    xmlDoc.LoadXml(xmlText);
                    node = xmlDoc.SelectSingleNode("/FlexStatementResponse/code");
                    if (node is null || !long.TryParse(node.InnerText, out long CodeNum)) { msg = xmlText; break; }

                    if (token != MBlash.g_Config.GetString("IB", "Token"))
                        MBlash.UpdateIBToken(token);

                    int count = 0;
                    System.Xml.XmlNodeList nodes = null;
                    url = $"https://www.interactivebrokers.com/Universal/servlet/FlexStatementService.GetStatement?q={node.InnerText}&t={token}&v=2";

                    int TimeoutTicks = 0;
                    bool exitTry = false;
                    while (true)
                    {
                        System.Threading.Thread.Sleep(1000);
                        xmlText = httpData.OpenURL(url);
                        xmlDoc.LoadXml(xmlText);
                        nodes = xmlDoc.SelectNodes("/FlexQueryResponse/FlexStatements/FlexStatement/Transactions/Transaction");
                        if (nodes is null || nodes.Count == 0)
                        {
                            node = xmlDoc.SelectSingleNode("/FlexStatementResponse/code");
                            msg = node.InnerText;
                        }
                        else break;
                        if (++TimeoutTicks == 30) { msg = "Statement generation timeout"; exitTry = true; break; }
                    }
                    if (exitTry) break;

                    foreach (System.Xml.XmlNode currentNode in nodes)
                    {
                        node = currentNode;
                        int shares = int.Parse(node.Attributes["quantity"].Value);
                        DateTime tradeTime = DateTime.ParseExact(node.Attributes["tradeDate"].Value + " " + node.Attributes["tradeTime"].Value, "yyyyMMdd HHmmss", null);
                        if (tradeTime.Date > maxDate.Date)
                        {
                            bool bRet = MasterDB.AddTransaction(TradeBrokers.IBTRADE, node.Attributes["symbol"].Value, tradeTime,
                                shares > 0 ? "BUY" : "SELL",
                                float.Parse(node.Attributes["tradePrice"].Value), shares,
                                -float.Parse(node.Attributes["tradeMoney"].Value),
                                Math.Abs(float.Parse(node.Attributes["ibCommission"].Value)),
                                node.Attributes["tradeID"].Value);
                            if (bRet) count += 1;
                        }
                    }
                    if (count > 0) { MBlash.SetDbSig(); optTransUnresolved.PerformClick(); }
                    msg = $"{count} transactions downloaded";
                }
                catch (Exception ex) { msg = ex.Message; }
                finally
                {
                    Cursor = Cursors.Default;
                    if (!string.IsNullOrEmpty(msg)) MessageBox.Show(msg);
                }
            }
            while (false);
        }

        private void cmdTax_Click(object sender, EventArgs e)
        {
            const string txfName = @"c:\temp.txf";
            string txt = MasterDB.CreateTxf(drPositions.BegDate, drPositions.EndDate, _getAccount());
            File.WriteAllText(txfName, txt);
        }

        private struct TransactionType
        {
            public DateTime DateTime;
            public float Fees;
            public float Amount;
            public int AccountID;
            public string Symbol;
            public string ActionName;
            public int Quantity;
            public float Price;
            public int TransID;
            public string RefID;
            public string Note;
            public bool m_TxtParsed;

            public bool ParseAmtdCsvData(string LineData)
            {
                string[] TransData = LineData.Split(',');
                if (TransData.Length < 10) return false;
                try
                {
                    DateTime = Convert.ToDateTime(TransData[0]);
                    Fees = float.Parse(TransData[6]);
                    if (!string.IsNullOrEmpty(TransData[9]))
                        Fees += (float)double.Parse(TransData[9]);
                    Amount = float.Parse(TransData[7]);
                    AccountID = 1;
                    Symbol = TransData[4];
                    Quantity = int.Parse(TransData[3]);
                    if (TransData[2].Contains("Bought"))
                    {
                        ActionName = "BUY";
                        Quantity = Math.Abs(Quantity);
                    }
                    else if (TransData[2].Contains("Sold"))
                    {
                        ActionName = "SELL";
                        Quantity = -Math.Abs(Quantity);
                    }
                    else return false;
                    Price = float.Parse(TransData[5]);
                    TransID = 0;
                    RefID = TransData[1];
                    Note = TransData[2];
                    m_TxtParsed = false;
                    return true;
                }
                catch { return false; }
            }

            public bool ParseAmtdTxtData(Match m)
            {

                if (m_TxtParsed)
                {
                    return false;
                }

                DateTime TxtDate;
                float TxtAmt;

                if ((m.Groups[4].Value ?? "") != (Note ?? ""))
                {
                    return false;
                }

                try
                {
                    TxtAmt = float.Parse(m.Groups[7].Value);
                    if (TxtAmt != Amount) return false;
                }
                catch { return false; }

                if (!DateTime.TryParseExact(m.Groups[2].Value + m.Groups[3].Value, "MM/dd/yyyyHH:mm:ss", null, default, out TxtDate))
                {
                    return false;
                }
                if (TxtDate.Date == DateTime.Date)
                {
                    DateTime = TxtDate;
                    m_TxtParsed = true;
                    return true;
                }
                else
                {
                    return false;
                }

            }

        }


        private int _importTDTrans(FileStream csvFs, FileStream txtFs)
        {
            int numTrans = 0;
            string[] TransData = null;
            string LineData;

            var sr = new StreamReader(csvFs);
            var Trans = new TransactionType();

            const int Max_Trans = 1024;
            var AllTrans = new TransactionType[1025];

            do
            {
                LineData = sr.ReadLine();
                if (LineData is null)
                {
                    break;
                }
                Trans = new TransactionType();
                if (Trans.ParseAmtdCsvData(LineData))
                {
                    AllTrans[numTrans] = Trans;
                    numTrans += 1;
                }
            }
            while (true);
            csvFs.Close();

            if (numTrans == 0)
            {
                txtFs.Close();
                throw new Exception("Invalid CSV file");
            }


            const string pattern = @"\s*((\d\d/\d\d/\d\d\d\d)\s+(\d\d:\d\d:\d\d))\s+(([^@]+)\s+(@\s+[\,\d\.]+))\s+([\d\.\-\,]+)";
            Match m;

            sr = new StreamReader(txtFs);
            do
            {
                LineData = sr.ReadLine();
                if (LineData is null)
                {
                    break;
                }
                m = Regex.Match(LineData, pattern);
                if (m.Success)
                {
                    for (int i = 0, loopTo = numTrans - 1; i <= loopTo; i++)
                    {
                        if (AllTrans[i].ParseAmtdTxtData(m))
                        {
                            break;
                        }
                    }
                }
            }
            while (true);
            txtFs.Close();


            for (int i = 0, loopTo1 = numTrans - 1; i <= loopTo1; i++)
            {
                if (!AllTrans[i].m_TxtParsed)
                {
                    MessageBox.Show($"{AllTrans[i].Note} not parsed");
                    return 0;
                }
            }

            for (int i = 0, loopTo2 = numTrans - 1; i <= loopTo2; i++)
            {
                AllTrans[i].Amount += AllTrans[i].Fees;
                MasterDB.AddTransaction(TradeBrokers.AMTRADE, AllTrans[i].Symbol, AllTrans[i].DateTime, AllTrans[i].ActionName, AllTrans[i].Price, AllTrans[i].Quantity, AllTrans[i].Amount, AllTrans[i].Fees, AllTrans[i].RefID);
            }

            return numTrans;
        }

        private void cmdImportTD_Click(object sender, EventArgs e)
        {
            FileStream csvFs = null;
            FileStream txtFs = null;
            var ofd = new OpenFileDialog();
            ofd.InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);
            ofd.Filter = "csv files (*.csv)|*.csv|All files (*.*)|*.*";
            ofd.FilterIndex = 1;
            ofd.Title = "Open Ameritrade CSV file";

            if (ofd.ShowDialog() == DialogResult.OK)
            {
                csvFs = (FileStream)ofd.OpenFile();
                if (csvFs is null) { MessageBox.Show("Can't open CSV file"); return; }
            }

            ofd.Filter = "txt files (*.txt)|*.txt|All files (*.*)|*.*";
            ofd.FilterIndex = 1;
            ofd.Title = "Open Ameritrade TXT file";
            if (ofd.ShowDialog() == DialogResult.OK)
            {
                txtFs = (FileStream)ofd.OpenFile();
                if (txtFs is null) { csvFs.Close(); MessageBox.Show("Can't open TXT file"); return; }
            }

            int numTrans = _importTDTrans(csvFs, txtFs);
            MessageBox.Show($"{numTrans} transactions saved");
        }
    }
}
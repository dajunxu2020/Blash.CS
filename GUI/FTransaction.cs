using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using WPSNET.Common;

namespace Blash
{
    public partial class FTransaction
    {
        private int m_TransID   = 0;
        private int m_PositionID = 0;

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public TradeBrokers Account
        {
            get => optAccountIB.Checked ? TradeBrokers.IBTRADE : TradeBrokers.AMTRADE;
            set
            {
                if (value == TradeBrokers.IBTRADE)
                    optAccountIB.Checked = true;
                else if (value == TradeBrokers.AMTRADE)
                    optAccountAmTrade.Checked = true;
                else
                    throw new Exception("Unknown account name");
            }
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public int PositionID
        {
            get => m_PositionID;
            set
            {
                txtPositionID.Text = $"{value:0000}";
                m_PositionID = value;
            }
        }

        public void SetTransaction(int transID)
        {
            var dr = MasterDB.GetDataRow($"SELECT * FROM tblTransactions WHERE trans_id={transID}");
            var action = dr.GetString("action") == "BUY" ? ActionTypes.Buy : ActionTypes.Sell;
            SetTransaction(
                (TradeBrokers)dr.GetInt("account"),
                dr.GetString("symbol"),
                dr.Value<DateTime>("tradetime", DateTime.MinValue),
                action,
                dr.GetInt("shares"),
                dr.Value<float>("price", 0f),
                dr.GetInt("fee"));

            m_TransID  = transID;
            PositionID = dr.IsNull("position_id") ? 0 : dr.GetInt("position_id");

            if (m_PositionID == 0)
            {
                txtDividend.BackColor = Color.FromKnownColor(KnownColor.ButtonFace);
                txtDividend.ReadOnly  = true;
                txtDividend.Text      = "";
                cmdSaveTrans.Text     = "Add";
                cmdDelTrans.Enabled   = false;
            }
            else
            {
                dr = MasterDB.GetDataRow($"SELECT * FROM tblPositions WHERE position_id={m_PositionID}");
                txtDividend.BackColor = Color.White;
                txtDividend.ReadOnly  = false;
                txtDividend.Text      = dr.IsNull("dividend") ? "" : dr.GetString("dividend");
                cmdSaveTrans.Text     = "Update";
                cmdDelTrans.Enabled   = true;
            }
        }

        public void SetTransaction(TradeBrokers account, string symbol, DateTime actionDate, ActionTypes action, int shares, float price, int fees, string notes = null)
        {
            if (account == TradeBrokers.IBTRADE)
                optAccountIB.Checked = true;
            else if (account == TradeBrokers.AMTRADE)
                optAccountAmTrade.Checked = true;

            dtpTransaction.Value = actionDate;
            txtSymbol.Text       = symbol;
            txtPrice.Text        = ((decimal)price).QuoteFormat();
            nudShares.Value      = shares;
            txtFees.Text         = ((decimal)fees).QuoteFormat();

            if (action == ActionTypes.Buy)
                optActionBuy.Checked = true;
            else if (action == ActionTypes.Sell)
                optActionSell.Checked = true;

            if (notes is not null)
                txtNotes.Text = notes;
        }

        private void _setFees()
        {
            int shares = (int)Math.Round(nudShares.Value);
            float retVal = 0f;
            switch (Account)
            {
                case TradeBrokers.AMTRADE:
                    retVal = 9.99f;
                    break;
                case TradeBrokers.IBTRADE:
                    if (shares <= 500)
                        retVal = Math.Max(shares * 0.01f, 1f);
                    else
                        retVal = 5f + (shares - 500) * 0.005f;
                    break;
            }
            txtFees.Text = retVal == 0f ? null : ((decimal)retVal).QuoteFormat();
        }

        private void cmdPaste_Click(object sender, EventArgs e)
        {
            const string pattern = @"(\d\d/\d\d/\d\d\d\d\s+\d\d:\d\d:\d\d)\s*([^\d]+)\s*(\d+)\s*([^@]+)\s*@\s*([\.\d\,]+)\s*([\.\-\d\,]+)";
            string input = Clipboard.GetText();
            var m = Regex.Match(input, pattern);
            if (m.Success)
            {
                dtpTransaction.Value = DateTime.Parse(m.Groups[1].Value);
                int sign;
                if (m.Groups[2].Value.Trim().ToLower() == "sold")
                {
                    optActionSell.PerformClick();
                    sign = 1;
                }
                else
                {
                    optActionBuy.PerformClick();
                    sign = -1;
                }
                nudShares.Value = decimal.Parse(m.Groups[3].Value);
                txtSymbol.Text  = m.Groups[4].Value.Trim().ToUpper();
                txtPrice.Text   = m.Groups[5].Value;
                double netAmt   = double.Parse(txtPrice.Text) * sign * (double)nudShares.Value - double.Parse(m.Groups[6].Value);
                txtFees.Text    = ((decimal)netAmt).QuoteFormat();
            }
            else
            {
                MessageBox.Show("Invalid clipboard contents");
            }
        }

        private void optAccount_CheckedChanged(object sender, EventArgs e)
        {
            cmdPaste.Enabled = optAccountAmTrade.Checked;
            _setFees();
        }

        private void nudShares_ValueChanged(object sender, EventArgs e)
        {
            if (Account == TradeBrokers.IBTRADE)
                _setFees();
        }

        private void cmdSaveTrade_Click(object sender, EventArgs e)
        {
            try
            {
                string symbol = txtSymbol.Text.Trim().ToUpper();
                if (string.IsNullOrEmpty(symbol))
                    throw new Exception("Invalid symbol name");

                if (string.IsNullOrEmpty(txtRefID.Text))
                {
                    MessageBox.Show("No RefID");
                    return;
                }

                float price  = float.Parse(txtPrice.Text);
                float fees   = float.Parse(txtFees.Text);
                int   shares = (int)Math.Round(nudShares.Value);
                string actionName;
                float amount;

                if (optActionBuy.Checked)
                {
                    actionName = "BUY";
                    amount     = -price * shares;
                }
                else
                {
                    actionName = "SELL";
                    amount     = price * shares;
                    shares     = -shares;
                }
                amount -= fees;

                if (m_TransID == 0)
                    MasterDB.AddTransaction(Account, symbol, dtpTransaction.Value, actionName, price, shares, amount, fees, txtRefID.Text);
                else
                    MasterDB.UpdateTransaction(m_TransID, Account, symbol, dtpTransaction.Value, actionName, price, shares, amount, fees);

                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void FTransaction_Load(object sender, EventArgs e)
        {
            dtpTransaction.Value = DateTime.Today + new TimeSpan(10, 0, 0);
        }

        private void cmdDelTrans_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are you sure to delete this transaction?", "Confirm",
                    MessageBoxButtons.YesNo) != DialogResult.Yes)
                return;
        }

        private void cmdClose_Click(object sender, EventArgs e) => Close();

        private void cmdCalc_Click(object sender, EventArgs e) => _setFees();

        private void cmdSaveDividend_Click(object sender, EventArgs e)
        {
            float.TryParse(txtDividend.Text.Trim(), out float dividend);
            if (m_PositionID != 0 && dividend != 0f)
            {
                if (MasterDB.UpdateDividend(m_PositionID, dividend))
                    MasterDB.UpdatePosition(m_PositionID);
            }
        }
    }
}

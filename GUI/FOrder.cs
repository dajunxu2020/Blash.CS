using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using DBExt;
using WPSNET.Common;
using Stock;

namespace Blash
{
    public partial class FOrder : IStockWin
    {
        private string m_OrderId;
        private string m_Symbol;
        private float m_LastPrice = 0f;
        private SortedList<float, PriceLevel> m_PriceLevels;
        private bool m_IsETF;
        private MarketCalendar m_Calendar;

        private Blash.StreamerQuotesHandler m_TickPriceHandler;
        private delegate void _setPriceInvoker(float price);
        private delegate void _setupIntraPricelevelsInvoker(QuoteSeries Quotes);

        private void _processTickPrice(Blash.TickQuotes tq)
        {
            var quote = tq.Quote(m_Symbol);
            if (quote is null)
            {
                return;
            }
            if (tmrQuote.Enabled)
            {
                tmrQuote.Enabled = false;
            }
            if (InvokeRequired)
            {
                Invoke(new _setPriceInvoker(_doSetPrice), new object[] { quote.C });
            }
            else
            {
                _doSetPrice(quote.C);
            }
        }

        private void cmdCancel_Click(object sender, EventArgs e)
        {
            Close();
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string OrderId
        {
            get
            {
                return m_OrderId;
            }
            set
            {
                m_OrderId = value;
                optBuy.Enabled = false;
                optSell.Enabled = false;
                optShort.Enabled = false;
            }
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public TradeBrokers Broker
        {
            get
            {
                if (optIB.Checked)
                {
                    return TradeBrokers.IBTRADE;
                }
                else if (optAmtrd.Checked)
                {
                    return TradeBrokers.AMTRADE;
                }
                else
                {
                    throw new Exception("Unknow broker");
                }
            }
            set
            {
                if (value == TradeBrokers.AMTRADE)
                {
                    optAmtrd.Checked = true;
                }
                else if (value == TradeBrokers.IBTRADE)
                {
                    optIB.Checked = true;
                }
                else
                {
                    throw new Exception("Unknown broker");
                }
                optAmtrd.Enabled = false;
                optIB.Enabled = false;
            }
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public ActionTypes ActionType
        {
            get
            {
                if (optBuy.Checked)
                {
                    return ActionTypes.Buy;
                }
                else if (optSell.Checked)
                {
                    return ActionTypes.Sell;
                }
                else if (optShort.Checked)
                {
                    return ActionTypes.Short;
                }
                else
                {
                    throw new Exception("Invalid action type. No action selected!");
                }
            }
            set
            {
                if (value == ActionTypes.Buy)
                {
                    optBuy.Checked = true;
                }
                else if (value == ActionTypes.Sell)
                {
                    optSell.Checked = true;
                }
                else if (value == ActionTypes.Short)
                {
                    optShort.Checked = true;
                }
                else
                {
                    throw new Exception("Invalid action type. No action selected!");
                }
            }
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public int Quantity
        {
            get
            {
                return (int)Math.Round(nudQuantity.Value);
            }
            set
            {
                nudQuantity.Value = value;
            }
        }

        private string _getActionName()
        {
            if (optBuy.Checked)
            {
                return "Buy";
            }
            else if (optSell.Checked)
            {
                return "Sell";
            }
            else if (optShort.Checked)
            {
                return "Short";
            }
            else
            {
                throw new Exception("Invalid action type. No action selected!");
            }
        }

        private TIFTypes _getTIF()
        {
            if (optDAY.Checked)
            {
                return TIFTypes.DAY;
            }
            else if (optGTC.Checked)
            {
                return TIFTypes.GTC;
            }
            else if (optDate.Checked)
            {
                return TIFTypes.GTD;
            }

            return default;
        }

        private void cmdSubmit_Click(object sender, EventArgs e)
        {
            if (nudLimit.Value == 0m)
            {
                MessageBox.Show("Limit price must be set.");
                return;
            }
            if (nudQuantity.Value == 0m)
            {
                MessageBox.Show("Num of shares must be set.");
                return;
            }
            var Order = new TradeOrder
            {
                Action = ActionType,
                LimitPrice = (float)nudLimit.Value,
                Options = "",
                OrderType = OrderTypes.LIMIT,
                Quantity = (int)Math.Round(nudQuantity.Value),
                Route = "SMART",
                Symbol = m_Symbol,
                Tif = _getTIF()
            };
            if (Order.Tif == TIFTypes.GTD)
                Order.TifDate = dtpOrder.Value.Date;

            string msg = $"{_getActionName()} {Order.Quantity} shares '{m_Symbol}' at price ${Order.LimitPrice:0.00} Cost: {Order.LimitPrice * Order.Quantity:0.00}";
            if (MessageBox.Show(msg, "", MessageBoxButtons.YesNo) != DialogResult.Yes)
                return;

            MessageBox.Show(msg);
        }

        private void FOrder_FormClosing(object sender, FormClosingEventArgs e)
        {
            MBlash.ActiveStreamer().Unsubscribe(m_Symbol);
            MBlash.ActiveStreamer().Detach(m_TickPriceHandler);
            m_PriceLevels = null;
        }

        private void FOrder_Load(object sender, EventArgs e)
        {
            tmrQuote.Interval = 5;
            tmrQuote.Enabled = MBlash.g_ClientSession.Active && m_Calendar.IsRegularTradingHour;
            dtpOrder.MinDate = m_Calendar.GetMinDayAfter(DateTime.Now.Date);
            dtpOrder.MaxDate = DateTime.Now.AddDays(28d).Date;
            dtpOrder.Value = m_Calendar.GetMinDayAfter(DateTime.Now.Date.AddDays(1d));
            nudLimit.DecimalPlaces = 2;
            nudQuantity.DecimalPlaces = 0;
            optIB.PerformClick();
            optDaily.PerformClick();
            m_TickPriceHandler = new Blash.StreamerQuotesHandler(this._processTickPrice);
            MBlash.ActiveStreamer().Attach(m_TickPriceHandler);
        }

        private void optDAY_CheckedChanged(object sender, EventArgs e)
        {
            dtpOrder.Enabled = optDate.Checked;
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string StockName
        {
            get
            {
                return m_Symbol;
            }
            set
            {
                var sec = SecurityCache.Security(value);
                MBlash.ActiveStreamer().Subscribe(value);
                m_Symbol = value;
                m_IsETF = sec.IndustryID == (int)MBlash.INTRADAY_INDUSTRY;
                m_PriceLevels = null;
                _updatePrice(true);
                lblName.Text = value;
            }
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Form WinForm
        {
            get
            {
                return this;
            }
        }

        private void cmdAutoFill_Click(object sender, EventArgs e)
        {
            float fillPrice = MBlash.ParsePriceLevelNumber(cboPriceLevels.Text);
            try
            {
                nudLimit.Value = (decimal)fillPrice;
                int quantity = (int)Math.Round(Math.Round((double)((float)nudAmount.Value / (fillPrice * 5f)), 0) * 5d);
                if (Broker == TradeBrokers.IBTRADE && quantity > 100)
                    quantity = 100;
                nudQuantity.Value = quantity;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void _processSnapshotQuotes(Blash.SessionRequest request)
        {
            var result = (Dictionary<string, object>)request.Result;
            var quotes = (QuoteSeries)result["Quotes"];
            if (InvokeRequired)
                Invoke(new _setupIntraPricelevelsInvoker(_setupIntraPricelevels), new object[] { quotes });
            else
                _setupIntraPricelevels(quotes);
        }

        private void _setupIntraPricelevels(QuoteSeries quotes)
        {
            if (quotes is null || quotes.Count == 0)
            {
                MessageBox.Show("Can't get quotes.");
                return;
            }
            MBlash.GetIntraPriceLevels(quotes);
            m_LastPrice = quotes.Last.C;
            txtLast.Text = $"{m_LastPrice:0.00}";
        }

        private void optQuoteType_CheckedChanged(object sender, EventArgs e)
        {
            MTools.SetComboBox(cboPriceLevels);
            cboPriceLevels.Items.Clear();
            SortedList<float, PriceLevel> sl;
            if (optDaily.Checked)
            {
                if (m_PriceLevels is null)
                {
                    sl = MBlash.GetStockPriceLevels(m_Symbol);
                }
                else
                {
                    sl = m_PriceLevels;
                }
                MBlash.SetupPriceLevels(cboPriceLevels, sl);
            }
            else if (optIntra.Checked)
            {
                QuoteSeries Quotes = default;
                DateTime BegDate;
                DateTime EndDate;
                BegDate = m_Calendar.MaxHistoryDate();
                BegDate = m_Calendar.GetMaxDayBefore(BegDate, 5U);
                EndDate = m_Calendar.MaxHistoryDate();
                if (MBlash.g_ClientSession.Active)
                {
                    var resultHandler = new Blash.ProcessResult(this._processSnapshotQuotes);
                    MBlash.g_ClientSession.GetRemoteQuotes(resultHandler, m_Symbol, TimeFrame.Min5, BegDate, EndDate, true, false);
                }
                else
                {
                    Quotes = DataSites.LoadQuotes(m_Symbol, TimeFrame.Min5, BegDate, EndDate, true, false);
                    _setupIntraPricelevels(Quotes);
                }
            }
        }

        private void optBroker_CheckedChanged(object sender, EventArgs e)
        {
            if (optIB.Checked)
            {
                nudAmount.Value = m_IsETF ? 3200m : 2200m;
                nudAmount.Increment = 200m;
            }
            else if (optAmtrd.Checked)
            {
                nudAmount.Value = 7000m;
                nudAmount.Increment = 500m;
            }
        }

        public void SetPriceLevels(SortedList<float, PriceLevel> sl)
        {
            m_PriceLevels = sl;
            MBlash.SetupPriceLevels(cboPriceLevels, sl);
        }

        private void _processResult(Blash.SessionRequest request)
        {
            /* TODO ERROR: Skipped IfDirectiveTrivia
            #If False Then
            *//* TODO ERROR: Skipped DisabledTextTrivia
                     If request.Result Is Nothing Then
                        MsgBox("Can't get quotes.")
                        Exit Sub
                    End If
                    Dim tq As TickQuotes = QuoteTracker.ParseLastPrices(request.Result)

                    Dim quote As SingleQuote = tq.Quote(m_Symbol)
                    If quote Is Nothing Then
                        Exit Sub
                    End If

                    If Me.InvokeRequired Then
                        Me.Invoke(New _setPriceInvoker(AddressOf _doSetPrice), New Object() {quote.C})
                    Else
                        _doSetPrice(quote.C)
                    End If
            *//* TODO ERROR: Skipped EndIfDirectiveTrivia
            #End If
            */
        }

        private void _doSetPrice(float price)
        {
            txtLast.Text = $"{price:0.00}";
            if (chkRealTime.Enabled && chkRealTime.Checked)
                nudLimit.Value = decimal.Parse(txtLast.Text);

            string timeStr = m_Calendar.IsRegularTradingHour
                ? DateTime.Now.ToString("hh:mm:ss")
                : DateTime.Now.ToString("MM/dd/yy");
            Text = $"ORDER: {m_Symbol} [${price:0.00}] {timeStr}";
        }

        private void _updatePrice(bool Initial = false)
        {
            chkRealTime.Enabled = false;
            txtLast.BackColor = Color.FromKnownColor(KnownColor.ButtonFace);
            var dr = MasterDB.GetSecurityProps(m_Symbol);
            _doSetPrice(dr.Value<float>("close", 0f));
        }

        private void tmrQuote_Tick(object sender, EventArgs e)
        {
            _updatePrice();
        }

        private void cboPriceLevels_SelectedIndexChanged(object sender, EventArgs e)
        {
            float FillPrice;
            FillPrice = MBlash.ParsePriceLevelNumber(cboPriceLevels.Text);

            if (ActionType == ActionTypes.Buy | ActionType == ActionTypes.Cover)
            {
                nudLimit.Maximum = (decimal)Math.Round((double)FillPrice * 1.005d, 2);
                nudLimit.Minimum = (decimal)Math.Round((double)FillPrice * 0.95d, 2);
            }
            else // sell or short
            {
                nudLimit.Maximum = (decimal)Math.Round((double)FillPrice * 1.05d, 2);
                nudLimit.Minimum = (decimal)Math.Round((double)FillPrice * 0.995d, 2);
            }
            nudLimit.Value = (decimal)FillPrice;

        }

        public void DisableActions()
        {
            optBuy.Enabled = false;
            optSell.Enabled = false;
            optShort.Enabled = false;
        }

        private void _calcCost()
        {
            if (nudQuantity.Value > 0m & nudLimit.Value > 0m)
            {
                lblCost.Text = "$" + MTools.FmtQuote(nudLimit.Value * nudQuantity.Value);
            }
            else
            {
                lblCost.Text = "";
            }
        }

        private void nudQuantity_ValueChanged(object sender, EventArgs e)
        {
            _calcCost();
        }

        private void nudLimit_ValueChanged(object sender, EventArgs e)
        {
            _calcCost();
        }

        public FOrder()
        {

            m_Calendar = Markets.GetCalendar("USA");
            // This call is required by the Windows Form Designer.
            InitializeComponent();

            // Add any initialization after the InitializeComponent() call.

        }
    }
}
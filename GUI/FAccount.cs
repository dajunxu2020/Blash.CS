using System.Xml;
using UI;
using WPSNET.Common;

namespace Blash
{
    public partial class FAccount
    {
        private TradeBrokers m_Broker;

        private const int POS_QUANTITY = 1;
        private const int POS_COST = 2;
        private const int POS_PRICE = 3;
        private const int POS_COMMISSION = 4;

        private const int ORDER_STATUS = 2;
        private const int ORDER_ACTION = 3;
        private const int ORDER_QUANTITY = 4;

        private delegate void _updateAccountInfoInvoker(AccountInfoTypes infoType, string xmlData);

        public FAccount()
        {
            InitializeComponent();
        }

        private void FAccount_Load(object sender, EventArgs e)
        {
            MinimumSize = new Size(Width, 300);
            MaximumSize = new Size(Width, 900);
            lvxPositions.ContextMenuStrip = MBlash.g_BlashWin.msContextPopup;
            nfgAccount.SetCellTextWidth(InfoGrid.ResizeMode.Percent, 25);
            nfgAccount.LabelSpacing = 5;
        }

        public void SetBroker(TradeBrokers broker)
        {
            m_Broker = broker;
            Text = broker == TradeBrokers.AMTRADE ? "TD Ameritrade" : "InteractiveBroker";
        }

        private bool _isItemSelected(string action, string status)
        {
            action = action.ToLower();
            status = status.ToLower();

            bool actionSelected = (chkAllBuy.Checked && action.Contains("buy")) ||
                                  (chkAllSell.Checked && action.Contains("sell"));

            if (status.Contains("fill")) return actionSelected && chkAllFilled.Checked;
            if (status.Contains("cancel")) return actionSelected && chkAllCanceled.Checked;
            return actionSelected;
        }

        private void _addNodeText(ListViewItem item, int index, XmlNode node)
        {
            MTools.AddSubItem(item, index, node?.InnerText ?? "");
        }

        private string _nodeText(XmlNode node) => node?.InnerText;

        private void _setupAccountInfo(AccountInfoTypes infoType)
        {
        }

        private void _processAccountInfo(SessionRequest request)
        {
            string xmlData = request.Result?.ToString();
            var infoType = (AccountInfoTypes)(int)request.GetData("InfoType");
            if (InvokeRequired)
                BeginInvoke(new _updateAccountInfoInvoker(_updateAccountInfo), new object[] { infoType, xmlData });
            else
                _updateAccountInfo(infoType, xmlData);
        }

        private void _updateAccountInfo(AccountInfoTypes infoType, string xmlData)
        {
            var xmlDoc = new XmlDocument();
            try
            {
                xmlDoc.LoadXml(xmlData);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                return;
            }

            XmlNode node;
            XmlNodeList nodelist;
            ListViewItem item;

            switch (infoType)
            {
                case AccountInfoTypes.Balances:
                    node = xmlDoc.SelectSingleNode("/BALANCES");
                    nodelist = m_Broker == TradeBrokers.AMTRADE
                        ? node.SelectNodes("Entry")
                        : node.ChildNodes;
                    nfgAccount.ClearItems();
                    nfgAccount.Columns = 3;
                    nfgAccount.Rows = (short)Math.Ceiling(nodelist.Count / 3d);
                    foreach (XmlNode entryNode in nodelist)
                    {
                        if (m_Broker == TradeBrokers.AMTRADE)
                            nfgAccount.AddItem(entryNode.SelectSingleNode("Name").InnerText + ":", entryNode.SelectSingleNode("Current").InnerText);
                        else
                            nfgAccount.AddItem(entryNode.Name + ":", entryNode.InnerText);
                    }
                    break;

                case AccountInfoTypes.Positions:
                    lvxPositions.Items.Clear();
                    node = xmlDoc.SelectSingleNode("/POSITIONS");
                    nodelist = node.SelectNodes("POSITION");
                    foreach (XmlNode entryNode in nodelist)
                    {
                        item = lvxPositions.Items.Add(entryNode.SelectSingleNode("Symbol").InnerText);
                        _addNodeText(item, POS_QUANTITY, entryNode.SelectSingleNode("Quantity"));
                        MTools.AddSubItem(item, POS_COST, decimal.Parse(entryNode.SelectSingleNode("Cost").InnerText).QuoteFormat());
                        _addNodeText(item, POS_PRICE, entryNode.SelectSingleNode("ClosePrice"));
                        _addNodeText(item, POS_COMMISSION, entryNode.SelectSingleNode("Commission"));

                        int shares = int.Parse(entryNode.SelectSingleNode("Quantity").InnerText);
                        float cost = float.Parse(entryNode.SelectSingleNode("Cost").InnerText);
                        float value, pnl;

                        if (m_Broker == TradeBrokers.AMTRADE)
                        {
                            float commission = float.Parse(entryNode.SelectSingleNode("Commission").InnerText);
                            float price = float.Parse(entryNode.SelectSingleNode("ClosePrice").InnerText);
                            value = price * shares;
                            pnl = (price - cost) * shares - commission;
                        }
                        else
                        {
                            value = float.Parse(entryNode.SelectSingleNode("Value").InnerText);
                            pnl = value - cost * shares;
                        }

                        MTools.AddSubItem(item, 5, $"{value:0.00}");
                        MTools.AddSubItem(item, 6, $"{pnl:0.00}");
                        _addNodeText(item, 7, entryNode.SelectSingleNode("PositionType"));
                    }
                    break;

                case AccountInfoTypes.Transactions:
                    lvxOrders.Items.Clear();
                    node = xmlDoc.SelectSingleNode("/TRANSACTIONS");
                    nodelist = node.SelectNodes("ORDER");
                    foreach (XmlNode entryNode in nodelist)
                    {
                        if (!_isItemSelected(entryNode.SelectSingleNode("Action").InnerText, entryNode.SelectSingleNode("OrderStatus").InnerText))
                            continue;

                        item = lvxOrders.Items.Add(entryNode.SelectSingleNode("OrderID").InnerText);
                        _addNodeText(item, 1, entryNode.SelectSingleNode("Symbol"));
                        _addNodeText(item, ORDER_STATUS, entryNode.SelectSingleNode("OrderStatus"));
                        _addNodeText(item, ORDER_ACTION, entryNode.SelectSingleNode("Action"));
                        _addNodeText(item, ORDER_QUANTITY, entryNode.SelectSingleNode("Quantity"));
                        _addNodeText(item, 5, entryNode.SelectSingleNode("LimitPrice"));
                        _addNodeText(item, 6, entryNode.SelectSingleNode("FillPrice"));
                        MTools.AddSubItem(item, 7, $"{_nodeText(entryNode.SelectSingleNode("FillDate"))} {_nodeText(entryNode.SelectSingleNode("FillTime"))}");
                        _addNodeText(item, 8, entryNode.SelectSingleNode("FilledQuantity"));
                        _addNodeText(item, 9, entryNode.SelectSingleNode("TIF"));
                        MTools.AddSubItem(item, 10, $"{_nodeText(entryNode.SelectSingleNode("TIFDate"))} {_nodeText(entryNode.SelectSingleNode("TIFTime"))}");
                    }
                    break;
            }
        }

        private void _setCheckItem()
        {
            foreach (ListViewItem item in lvxOrders.Items)
            {
                if (item.SubItems[ORDER_STATUS].Text.ToLower().Contains("submit"))
                {
                    string action = item.SubItems[ORDER_ACTION].Text.ToLower();
                    item.Checked = (action == "sell" && chkAllSell.Checked) ||
                                   (action == "buy" && chkAllBuy.Checked);
                }
                else
                {
                    item.Checked = false;
                }
            }
        }

        private void cmdClose_Click(object sender, EventArgs e) => Close();
        private void cmdRefresh_Click(object sender, EventArgs e) { }
        private void cmdLogin_Click(object sender, EventArgs e) { }

        private void cmdCancel_Click(object sender, EventArgs e)
        {
            int checkCount = lvxOrders.GetCheckCount();
            if (checkCount == 0) { MessageBox.Show("No selected item to cancel."); return; }

            var orderIds = new string[checkCount];
            int i = 0;
            foreach (ListViewItem item in lvxOrders.Items)
            {
                if (item.Checked) orderIds[i++] = item.Text;
            }
        }

        private void cmdModify_Click(object sender, EventArgs e)
        {
            if (lvxOrders.GetCheckCount() != 1) { MessageBox.Show("Please select only one item."); return; }

            foreach (ListViewItem item in lvxOrders.Items)
            {
                if (!item.Checked) continue;
                var f = new FOrder
                {
                    Broker = m_Broker,
                    OrderId = item.Text,
                    ActionType = item.SubItems[ORDER_ACTION].Text == "BUY" ? ActionTypes.Buy : ActionTypes.Sell
                };
                f.Show(this);
                return;
            }
        }

        private void cmdPlaceOrder_Click(object sender, EventArgs e)
        {
            if (lvxPositions.Items.Count == 0 || lvxPositions.SelectedItems.Count == 0)
            {
                MessageBox.Show("Please select an item in position list.");
                return;
            }

            ListViewItem item = lvxPositions.SelectedItems[0];
            var f = new FOrder
            {
                Broker = m_Broker,
                ActionType = item.SubItems[7].Text == "LONG" ? ActionTypes.Sell : ActionTypes.Buy
            };
            ((IStockWin)f).StockName = item.Text;
            f.Show(this);
        }

        private void lvxPositions_ItemDoubleClick(ListViewItem item)
        {
            if (item == null) return;

            int quantity = int.Parse(item.SubItems[POS_QUANTITY].Text);
            var f = new FOrder { Broker = m_Broker, Quantity = quantity };
            ((IStockWin)f).StockName = item.Text;

            if (quantity > 0) f.ActionType = ActionTypes.Sell;
            else if (quantity < 0) f.ActionType = ActionTypes.Cover;

            f.DisableActions();
            f.ShowDialog();
        }

        private void lvxPositions_ItemLeftClick(ListViewItem item, ListViewItem.ListViewSubItem subItem)
        {
            if (!string.IsNullOrEmpty(item.Text))
                CostCalculator.SetBase(float.Parse(item.SubItems[POS_COST].Text), int.Parse(item.SubItems[POS_QUANTITY].Text));
        }

        private void lvxPositions_ItemRightClick(ListViewItem item, Point point)
        {
            if (!item.Text.Contains("."))
            {
                Form win = this;
                MBlash.ShowPopupMenu(win, item.Text);
            }
        }

        private void chkAllBuy_CheckedChanged(object sender, EventArgs e) => _setupAccountInfo(AccountInfoTypes.Transactions);
        private void chkAllSell_CheckedChanged(object sender, EventArgs e) => _setupAccountInfo(AccountInfoTypes.Transactions);
        private void chkShowCanceled_CheckedChanged(object sender, EventArgs e) => _setupAccountInfo(AccountInfoTypes.Transactions);
        private void chkAllFilled_CheckedChanged(object sender, EventArgs e) => _setupAccountInfo(AccountInfoTypes.Transactions);
        private void cmdSelectAll_Click(object sender, EventArgs e) => _setCheckItem();
    }
}

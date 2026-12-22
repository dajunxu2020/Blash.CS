using System;
using System.Diagnostics;
using System.Drawing;
using System.Windows.Forms;

namespace Blash
{
    public partial class FAccount : Form
    {
        [DebuggerNonUserCode]
        protected override void Dispose(bool disposing)
        {
            if (disposing && components is not null)
                components.Dispose();
            base.Dispose(disposing);
        }

        private System.ComponentModel.IContainer components;

        [DebuggerStepThrough]
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            SplitContainer1 = new SplitContainer();
            lvxPositions = new UI.ListViewEx();
            lvxPositions.ItemDoubleClick += lvxPositions_ItemDoubleClick;
            lvxPositions.ItemLeftClick += lvxPositions_ItemLeftClick;
            lvxPositions.ItemRightClick += lvxPositions_ItemRightClick;
            _PositionName = new ColumnHeader();
            _PositionShares = new ColumnHeader();
            _PositionCost = new ColumnHeader();
            _PositionPrice = new ColumnHeader();
            _PositionCommission = new ColumnHeader();
            _PositionValue = new ColumnHeader();
            _PositionPNL = new ColumnHeader();
            _PositionType = new ColumnHeader();
            lvxOrders = new UI.ListViewEx();
            _TransID = new ColumnHeader();
            _TransName = new ColumnHeader();
            _TransStatus = new ColumnHeader();
            _TransAction = new ColumnHeader();
            _TransShares = new ColumnHeader();
            _TransLimitPrice = new ColumnHeader();
            _TransFillPrice = new ColumnHeader();
            _TransFillTime = new ColumnHeader();
            _TransFillShares = new ColumnHeader();
            _TransTIF = new ColumnHeader();
            _TransTIFTime = new ColumnHeader();
            cmdModify = new Button();
            cmdModify.Click += new EventHandler(cmdModify_Click);
            cmdCancel = new Button();
            cmdCancel.Click += new EventHandler(cmdCancel_Click);
            cmdClose = new Button();
            cmdClose.Click += new EventHandler(cmdClose_Click);
            cmdRefresh = new Button();
            cmdRefresh.Click += new EventHandler(cmdRefresh_Click);
            tmrRefresh = new System.Windows.Forms.Timer(components);
            cmdLogin = new Button();
            cmdLogin.Click += new EventHandler(cmdLogin_Click);
            cmdPlaceOrder = new Button();
            cmdPlaceOrder.Click += new EventHandler(cmdPlaceOrder_Click);
            nfgAccount = new UI.InfoGrid();
            chkAllBuy = new CheckBox();
            chkAllBuy.CheckedChanged += new EventHandler(chkAllBuy_CheckedChanged);
            chkAllSell = new CheckBox();
            chkAllSell.CheckedChanged += new EventHandler(chkAllSell_CheckedChanged);
            chkAllCanceled = new CheckBox();
            chkAllCanceled.CheckedChanged += new EventHandler(chkShowCanceled_CheckedChanged);
            chkAllFilled = new CheckBox();
            chkAllFilled.CheckedChanged += new EventHandler(chkAllFilled_CheckedChanged);
            cmdSelectAll = new Button();
            cmdSelectAll.Click += new EventHandler(cmdSelectAll_Click);
            CostCalculator = new CalculatorControl();
            SplitContainer1.Panel1.SuspendLayout();
            SplitContainer1.Panel2.SuspendLayout();
            SplitContainer1.SuspendLayout();
            SuspendLayout();
            // 
            // SplitContainer1
            // 
            SplitContainer1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            SplitContainer1.Location = new Point(12, 206);
            SplitContainer1.Name = "SplitContainer1";
            SplitContainer1.Orientation = Orientation.Horizontal;
            SplitContainer1.Panel1.Controls.Add(lvxPositions);
            SplitContainer1.Panel2.Controls.Add(lvxOrders);
            SplitContainer1.Size = new Size(689, 259);
            SplitContainer1.SplitterDistance = 112;
            SplitContainer1.TabIndex = 3;
            // 
            // lvxPositions
            // 
            lvxPositions.Columns.AddRange(new ColumnHeader[] { _PositionName, _PositionShares, _PositionCost, _PositionPrice, _PositionCommission, _PositionValue, _PositionPNL, _PositionType });
            lvxPositions.DefaultSortType = UI.ListViewExSortType.Automatic;
            lvxPositions.Dock = DockStyle.Fill;
            lvxPositions.FullRowSelect = true;
            lvxPositions.GridLines = true;
            lvxPositions.Location = new Point(0, 0);
            lvxPositions.Name = "lvxPositions";
            lvxPositions.Size = new Size(689, 112);
            lvxPositions.TabIndex = 4;
            lvxPositions.TooltipStyle = UI.ListViewExTooltipStyle.None;
            lvxPositions.UseCompatibleStateImageBehavior = false;
            lvxPositions.View = View.Details;
            // 
            // _PositionName
            // 
            _PositionName.Text = "Name";
            _PositionName.Width = 79;
            // 
            // _PositionShares
            // 
            _PositionShares.Text = "Num. of Shares";
            _PositionShares.TextAlign = HorizontalAlignment.Right;
            _PositionShares.Width = 85;
            // 
            // _PositionCost
            // 
            _PositionCost.Text = "Cost Basis";
            _PositionCost.TextAlign = HorizontalAlignment.Right;
            _PositionCost.Width = 91;
            // 
            // _PositionPrice
            // 
            _PositionPrice.Text = "Last Price";
            _PositionPrice.TextAlign = HorizontalAlignment.Right;
            _PositionPrice.Width = 90;
            // 
            // _PositionCommission
            // 
            _PositionCommission.Text = "Commission";
            _PositionCommission.TextAlign = HorizontalAlignment.Right;
            _PositionCommission.Width = 98;
            // 
            // _PositionValue
            // 
            _PositionValue.Text = "Market Value";
            _PositionValue.TextAlign = HorizontalAlignment.Right;
            _PositionValue.Width = 88;
            // 
            // _PositionPNL
            // 
            _PositionPNL.Text = "PNL";
            _PositionPNL.TextAlign = HorizontalAlignment.Right;
            // 
            // _PositionType
            // 
            _PositionType.Text = "Type";
            _PositionType.TextAlign = HorizontalAlignment.Center;
            _PositionType.Width = 51;
            // 
            // lvxOrders
            // 
            lvxOrders.CheckBoxes = true;
            lvxOrders.Columns.AddRange(new ColumnHeader[] { _TransID, _TransName, _TransStatus, _TransAction, _TransShares, _TransLimitPrice, _TransFillPrice, _TransFillTime, _TransFillShares, _TransTIF, _TransTIFTime });
            lvxOrders.DefaultSortType = UI.ListViewExSortType.Automatic;
            lvxOrders.Dock = DockStyle.Fill;
            lvxOrders.FullRowSelect = true;
            lvxOrders.GridLines = true;
            lvxOrders.Location = new Point(0, 0);
            lvxOrders.Name = "lvxOrders";
            lvxOrders.Size = new Size(689, 143);
            lvxOrders.TabIndex = 4;
            lvxOrders.TooltipStyle = UI.ListViewExTooltipStyle.None;
            lvxOrders.UseCompatibleStateImageBehavior = false;
            lvxOrders.View = View.Details;
            // 
            // _TransID
            // 
            _TransID.Text = "ID";
            _TransID.Width = 80;
            // 
            // _TransName
            // 
            _TransName.Text = "Name";
            _TransName.Width = 54;
            // 
            // _TransStatus
            // 
            _TransStatus.Text = "Status";
            _TransStatus.TextAlign = HorizontalAlignment.Center;
            _TransStatus.Width = 68;
            // 
            // _TransAction
            // 
            _TransAction.Text = "Action";
            _TransAction.TextAlign = HorizontalAlignment.Center;
            _TransAction.Width = 64;
            // 
            // _TransShares
            // 
            _TransShares.Text = "Shares";
            _TransShares.TextAlign = HorizontalAlignment.Right;
            _TransShares.Width = 51;
            // 
            // _TransLimitPrice
            // 
            _TransLimitPrice.Text = "Limit$";
            _TransLimitPrice.TextAlign = HorizontalAlignment.Right;
            _TransLimitPrice.Width = 56;
            // 
            // _TransFillPrice
            // 
            _TransFillPrice.Text = "Filled$";
            _TransFillPrice.TextAlign = HorizontalAlignment.Right;
            _TransFillPrice.Width = 52;
            // 
            // _TransFillTime
            // 
            _TransFillTime.Text = "Filled Time";
            _TransFillTime.TextAlign = HorizontalAlignment.Right;
            _TransFillTime.Width = 72;
            // 
            // _TransFillShares
            // 
            _TransFillShares.Text = "Filled";
            _TransFillShares.TextAlign = HorizontalAlignment.Right;
            _TransFillShares.Width = 52;
            // 
            // _TransTIF
            // 
            _TransTIF.Text = "TIF";
            _TransTIF.TextAlign = HorizontalAlignment.Center;
            _TransTIF.Width = 47;
            // 
            // _TransTIFTime
            // 
            _TransTIFTime.Text = "TIF Time";
            _TransTIFTime.TextAlign = HorizontalAlignment.Center;
            _TransTIFTime.Width = 67;
            // 
            // cmdModify
            // 
            cmdModify.Anchor = AnchorStyles.Bottom;
            cmdModify.Location = new Point(386, 621);
            cmdModify.Name = "cmdModify";
            cmdModify.Size = new Size(94, 24);
            cmdModify.TabIndex = 4;
            cmdModify.Text = "Modify Order";
            cmdModify.UseVisualStyleBackColor = true;
            // 
            // cmdCancel
            // 
            cmdCancel.Anchor = AnchorStyles.Bottom;
            cmdCancel.Location = new Point(486, 621);
            cmdCancel.Name = "cmdCancel";
            cmdCancel.Size = new Size(95, 24);
            cmdCancel.TabIndex = 5;
            cmdCancel.Text = "Cancel Order";
            cmdCancel.UseVisualStyleBackColor = true;
            // 
            // cmdClose
            // 
            cmdClose.Anchor = AnchorStyles.Bottom;
            cmdClose.Location = new Point(614, 621);
            cmdClose.Name = "cmdClose";
            cmdClose.Size = new Size(83, 24);
            cmdClose.TabIndex = 6;
            cmdClose.Text = "Close";
            cmdClose.UseVisualStyleBackColor = true;
            // 
            // cmdRefresh
            // 
            cmdRefresh.Anchor = AnchorStyles.Bottom;
            cmdRefresh.Location = new Point(14, 621);
            cmdRefresh.Name = "cmdRefresh";
            cmdRefresh.Size = new Size(83, 24);
            cmdRefresh.TabIndex = 7;
            cmdRefresh.Text = "Refresh";
            cmdRefresh.UseVisualStyleBackColor = true;
            // 
            // cmdLogin
            // 
            cmdLogin.Anchor = AnchorStyles.Bottom;
            cmdLogin.Location = new Point(197, 621);
            cmdLogin.Name = "cmdLogin";
            cmdLogin.Size = new Size(83, 24);
            cmdLogin.TabIndex = 8;
            cmdLogin.Text = "Login";
            cmdLogin.UseVisualStyleBackColor = true;
            // 
            // cmdPlaceOrder
            // 
            cmdPlaceOrder.Anchor = AnchorStyles.Bottom;
            cmdPlaceOrder.Location = new Point(286, 621);
            cmdPlaceOrder.Name = "cmdPlaceOrder";
            cmdPlaceOrder.Size = new Size(94, 24);
            cmdPlaceOrder.TabIndex = 9;
            cmdPlaceOrder.Text = "Place Order";
            cmdPlaceOrder.UseVisualStyleBackColor = true;
            // 
            // nfgAccount
            // 
            nfgAccount.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            nfgAccount.Caption = "Account";
            nfgAccount.Columns = (short)3;
            nfgAccount.Direction = FlowDirection.LeftToRight;
            nfgAccount.LabelSpacing = 0.0f;
            nfgAccount.Location = new Point(6, -4);
            nfgAccount.Name = "nfgAccount";
            nfgAccount.Rows = (short)5;
            nfgAccount.Size = new Size(698, 204);
            nfgAccount.TabIndex = 0;
            nfgAccount.TextAlign = HorizontalAlignment.Right;
            // 
            // chkAllBuy
            // 
            chkAllBuy.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            chkAllBuy.AutoSize = true;
            chkAllBuy.Checked = true;
            chkAllBuy.CheckState = CheckState.Checked;
            chkAllBuy.Location = new Point(12, 474);
            chkAllBuy.Name = "chkAllBuy";
            chkAllBuy.Size = new Size(58, 17);
            chkAllBuy.TabIndex = 10;
            chkAllBuy.Text = "All Buy";
            chkAllBuy.UseVisualStyleBackColor = true;
            // 
            // chkAllSell
            // 
            chkAllSell.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            chkAllSell.AutoSize = true;
            chkAllSell.Checked = true;
            chkAllSell.CheckState = CheckState.Checked;
            chkAllSell.Location = new Point(89, 474);
            chkAllSell.Name = "chkAllSell";
            chkAllSell.Size = new Size(57, 17);
            chkAllSell.TabIndex = 11;
            chkAllSell.Text = "All Sell";
            chkAllSell.UseVisualStyleBackColor = true;
            // 
            // chkAllCanceled
            // 
            chkAllCanceled.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            chkAllCanceled.AutoSize = true;
            chkAllCanceled.Location = new Point(256, 474);
            chkAllCanceled.Name = "chkAllCanceled";
            chkAllCanceled.Size = new Size(85, 17);
            chkAllCanceled.TabIndex = 14;
            chkAllCanceled.Text = "All Canceled";
            chkAllCanceled.UseVisualStyleBackColor = true;
            // 
            // chkAllFilled
            // 
            chkAllFilled.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            chkAllFilled.AutoSize = true;
            chkAllFilled.Checked = true;
            chkAllFilled.CheckState = CheckState.Checked;
            chkAllFilled.Location = new Point(164, 474);
            chkAllFilled.Name = "chkAllFilled";
            chkAllFilled.Size = new Size(64, 17);
            chkAllFilled.TabIndex = 16;
            chkAllFilled.Text = "All Filled";
            chkAllFilled.UseVisualStyleBackColor = true;
            // 
            // cmdSelectAll
            // 
            cmdSelectAll.Anchor = AnchorStyles.Bottom;
            cmdSelectAll.Location = new Point(621, 471);
            cmdSelectAll.Name = "cmdSelectAll";
            cmdSelectAll.Size = new Size(83, 24);
            cmdSelectAll.TabIndex = 17;
            cmdSelectAll.Text = "Select All";
            cmdSelectAll.UseVisualStyleBackColor = true;
            // 
            // CostCalculator
            // 
            CostCalculator.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            CostCalculator.Location = new Point(52, 497);
            CostCalculator.Name = "CostCalculator";
            CostCalculator.Size = new Size(638, 118);
            CostCalculator.TabIndex = 13;
            // 
            // FAccount
            // 
            AutoScaleDimensions = new SizeF(6.0f, 13.0f);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(716, 660);
            Controls.Add(cmdSelectAll);
            Controls.Add(chkAllFilled);
            Controls.Add(chkAllCanceled);
            Controls.Add(CostCalculator);
            Controls.Add(chkAllSell);
            Controls.Add(chkAllBuy);
            Controls.Add(cmdPlaceOrder);
            Controls.Add(cmdLogin);
            Controls.Add(cmdRefresh);
            Controls.Add(cmdClose);
            Controls.Add(cmdCancel);
            Controls.Add(cmdModify);
            Controls.Add(SplitContainer1);
            Controls.Add(nfgAccount);
            MaximizeBox = false;
            Name = "FAccount";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Account";
            SplitContainer1.Panel1.ResumeLayout(false);
            SplitContainer1.Panel2.ResumeLayout(false);
            SplitContainer1.ResumeLayout(false);
            Load += new EventHandler(FAccount_Load);
            ResumeLayout(false);
            PerformLayout();
        }

        internal UI.InfoGrid nfgAccount;
        internal SplitContainer SplitContainer1;
        internal UI.ListViewEx lvxPositions;
        internal UI.ListViewEx lvxOrders;
        internal ColumnHeader _PositionName;
        internal ColumnHeader _PositionShares;
        internal ColumnHeader _PositionCost;
        internal ColumnHeader _PositionPrice;
        internal ColumnHeader _PositionCommission;
        internal ColumnHeader _PositionValue;
        internal ColumnHeader _TransID;
        internal ColumnHeader _TransName;
        internal ColumnHeader _TransStatus;
        internal ColumnHeader _TransAction;
        internal ColumnHeader _TransShares;
        internal ColumnHeader _TransLimitPrice;
        internal ColumnHeader _TransFillPrice;
        internal ColumnHeader _TransFillTime;
        internal ColumnHeader _TransFillShares;
        internal ColumnHeader _TransTIF;
        internal ColumnHeader _TransTIFTime;
        internal Button cmdModify;
        internal Button cmdCancel;
        internal Button cmdClose;
        internal Button cmdRefresh;
        internal System.Windows.Forms.Timer tmrRefresh;
        internal ColumnHeader _PositionPNL;
        internal Button cmdLogin;
        internal Button cmdPlaceOrder;
        internal ColumnHeader _PositionType;
        internal CheckBox chkAllBuy;
        internal CheckBox chkAllSell;
        internal CalculatorControl CostCalculator;
        internal CheckBox chkAllCanceled;
        internal CheckBox chkAllFilled;
        internal Button cmdSelectAll;
    }
}

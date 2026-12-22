using System.Diagnostics;
using System.Drawing;
using System.Windows.Forms;
using UI;

namespace Blash
{
    internal partial class FVipHelper
    {
        [DebuggerNonUserCode()]
        public FVipHelper() : base()
        {
            // This call is required by the Windows Form Designer.
            InitializeComponent();
        }
        // Form overrides dispose to clean up the component list.
        [DebuggerNonUserCode()]
        protected override void Dispose(bool Disposing)
        {
            if (Disposing)
            {
                if (components is not null)
                {
                    components.Dispose();
                }
            }
            base.Dispose(Disposing);
        }
        // Required by the Windows Form Designer
        private System.ComponentModel.IContainer components;
        public Button cmdClose;
        // NOTE: The following procedure is required by the Windows Form Designer
        // It can be modified using the Windows Form Designer.
        // Do not modify it using the code editor.
        [DebuggerStepThrough()]
        private void InitializeComponent()
        {
            cmdClose = new Button();
            cmdClose.Click += new EventHandler(cmdClose_Click);
            lvxBalances = new UI.ListViewEx();
            _lvxTransactions_Name = new ColumnHeader();
            _lvxTransactions_Units = new ColumnHeader();
            _lvxTransactions_Price = new ColumnHeader();
            _lvxTransactions_Balance = new ColumnHeader();
            lvxTransactions = new UI.ListViewEx();
            _lvwTrans_Date = new ColumnHeader();
            _lvwTrans_Name = new ColumnHeader();
            _lvwTrans_Activity = new ColumnHeader();
            _lvwTrans_Units = new ColumnHeader();
            _lvwTrans_Price = new ColumnHeader();
            _lvwTrans_Amount = new ColumnHeader();
            _lvwTrans_HeldUnits = new ColumnHeader();
            cmdLogin = new Button();
            cmdLogin.Click += new EventHandler(cmdLogin_Click);
            cmdDownloadTrans = new Button();
            cmdDownloadTrans.Click += new EventHandler(cmdDownloadTrans_Click);
            cboAccounts = new ComboBox();
            cboAccounts.SelectedIndexChanged += new EventHandler(cboAccounts_SelectedIndexChanged);
            Label1 = new Label();
            Label3 = new Label();
            txtAuthCode = new TextBox();
            cboFunds = new ComboBox();
            cboFunds.SelectedIndexChanged += new EventHandler(cboFunds_SelectedIndexChanged);
            cboActivities = new ComboBox();
            cboActivities.SelectedIndexChanged += new EventHandler(cboActivities_SelectedIndexChanged);
            drTrans = new UI.XDateRange();
            drTrans.Change += drTrans_Change;
            Label4 = new Label();
            Label5 = new Label();
            Label6 = new Label();
            cmdUpdate = new Button();
            cmdUpdate.Click += new EventHandler(cmdUpdate_Click);
            chkHeldUnits = new CheckBox();
            chkHeldUnits.CheckedChanged += new EventHandler(chkHeldUnits_CheckedChanged);
            txtCost = new TextBox();
            Label7 = new Label();
            Label8 = new Label();
            txtMature = new TextBox();
            Label9 = new Label();
            txtPrice = new TextBox();
            cmdWeb = new Button();
            cmdWeb.Click += new EventHandler(cmdWeb_Click);
            cmdDownloadPrices = new Button();
            cmdDownloadPrices.Click += new EventHandler(cmdDownloadPrices_Click);
            cmdOpenChart = new Button();
            cmdOpenChart.Click += new EventHandler(cmdOpenChart_Click);
            SuspendLayout();
            // 
            // cmdClose
            // 
            cmdClose.BackColor = SystemColors.Control;
            cmdClose.Cursor = Cursors.Default;
            cmdClose.ForeColor = SystemColors.ControlText;
            cmdClose.Location = new Point(484, 592);
            cmdClose.Name = "cmdClose";
            cmdClose.RightToLeft = RightToLeft.No;
            cmdClose.Size = new Size(89, 25);
            cmdClose.TabIndex = 4;
            cmdClose.Text = "Close";
            cmdClose.UseVisualStyleBackColor = false;
            // 
            // lvxBalances
            // 
            lvxBalances.Columns.AddRange(new ColumnHeader[] { _lvxTransactions_Name, _lvxTransactions_Units, _lvxTransactions_Price, _lvxTransactions_Balance });
            lvxBalances.DefaultSortType = UI.ListViewExSortType.Automatic;
            lvxBalances.FullRowSelect = true;
            lvxBalances.GridLines = true;
            lvxBalances.Location = new Point(29, 51);
            lvxBalances.Name = "lvxBalances";
            lvxBalances.Size = new Size(544, 164);
            lvxBalances.TabIndex = 7;
            lvxBalances.TooltipStyle = UI.ListViewExTooltipStyle.None;
            lvxBalances.UseCompatibleStateImageBehavior = false;
            lvxBalances.View = View.Details;
            // 
            // _lvxTransactions_Name
            // 
            _lvxTransactions_Name.Text = "Fund Name";
            _lvxTransactions_Name.Width = 198;
            // 
            // _lvxTransactions_Units
            // 
            _lvxTransactions_Units.Text = "Units";
            _lvxTransactions_Units.TextAlign = HorizontalAlignment.Right;
            _lvxTransactions_Units.Width = 95;
            // 
            // _lvxTransactions_Price
            // 
            _lvxTransactions_Price.Text = "Price";
            _lvxTransactions_Price.TextAlign = HorizontalAlignment.Right;
            _lvxTransactions_Price.Width = 83;
            // 
            // _lvxTransactions_Balance
            // 
            _lvxTransactions_Balance.Text = "Balance";
            _lvxTransactions_Balance.TextAlign = HorizontalAlignment.Right;
            _lvxTransactions_Balance.Width = 84;
            // 
            // lvxTransactions
            // 
            lvxTransactions.Columns.AddRange(new ColumnHeader[] { _lvwTrans_Date, _lvwTrans_Name, _lvwTrans_Activity, _lvwTrans_Units, _lvwTrans_Price, _lvwTrans_Amount, _lvwTrans_HeldUnits });
            lvxTransactions.DefaultSortType = UI.ListViewExSortType.Automatic;
            lvxTransactions.FullRowSelect = true;
            lvxTransactions.GridLines = true;
            lvxTransactions.Location = new Point(29, 296);
            lvxTransactions.Name = "lvxTransactions";
            lvxTransactions.Size = new Size(544, 238);
            lvxTransactions.TabIndex = 8;
            lvxTransactions.TooltipStyle = UI.ListViewExTooltipStyle.None;
            lvxTransactions.UseCompatibleStateImageBehavior = false;
            lvxTransactions.View = View.Details;
            // 
            // _lvwTrans_Date
            // 
            _lvwTrans_Date.Text = "Date";
            _lvwTrans_Date.Width = 75;
            // 
            // _lvwTrans_Name
            // 
            _lvwTrans_Name.Text = "Fund Name";
            _lvwTrans_Name.Width = 126;
            // 
            // _lvwTrans_Activity
            // 
            _lvwTrans_Activity.Text = "Activity";
            _lvwTrans_Activity.Width = 81;
            // 
            // _lvwTrans_Units
            // 
            _lvwTrans_Units.Text = "# of Units";
            _lvwTrans_Units.TextAlign = HorizontalAlignment.Right;
            // 
            // _lvwTrans_Price
            // 
            _lvwTrans_Price.Text = "Price";
            _lvwTrans_Price.TextAlign = HorizontalAlignment.Right;
            _lvwTrans_Price.Width = 48;
            // 
            // _lvwTrans_Amount
            // 
            _lvwTrans_Amount.Text = "Amount";
            _lvwTrans_Amount.TextAlign = HorizontalAlignment.Right;
            _lvwTrans_Amount.Width = 71;
            // 
            // _lvwTrans_HeldUnits
            // 
            _lvwTrans_HeldUnits.Text = "# of Held";
            _lvwTrans_HeldUnits.TextAlign = HorizontalAlignment.Right;
            // 
            // cmdLogin
            // 
            cmdLogin.BackColor = SystemColors.Control;
            cmdLogin.Cursor = Cursors.Default;
            cmdLogin.ForeColor = SystemColors.ControlText;
            cmdLogin.Location = new Point(276, 8);
            cmdLogin.Name = "cmdLogin";
            cmdLogin.RightToLeft = RightToLeft.No;
            cmdLogin.Size = new Size(71, 25);
            cmdLogin.TabIndex = 9;
            cmdLogin.Text = "Login";
            cmdLogin.UseVisualStyleBackColor = false;
            // 
            // cmdDownloadTrans
            // 
            cmdDownloadTrans.BackColor = SystemColors.Control;
            cmdDownloadTrans.Cursor = Cursors.Default;
            cmdDownloadTrans.Enabled = false;
            cmdDownloadTrans.ForeColor = SystemColors.ControlText;
            cmdDownloadTrans.Location = new Point(32, 592);
            cmdDownloadTrans.Name = "cmdDownloadTrans";
            cmdDownloadTrans.RightToLeft = RightToLeft.No;
            cmdDownloadTrans.Size = new Size(135, 25);
            cmdDownloadTrans.TabIndex = 11;
            cmdDownloadTrans.Text = "Download Transactions";
            cmdDownloadTrans.UseVisualStyleBackColor = false;
            // 
            // cboAccounts
            // 
            cboAccounts.DropDownStyle = ComboBoxStyle.DropDownList;
            cboAccounts.FormattingEnabled = true;
            cboAccounts.Location = new Point(85, 11);
            cboAccounts.Name = "cboAccounts";
            cboAccounts.Size = new Size(99, 21);
            cboAccounts.TabIndex = 12;
            // 
            // Label1
            // 
            Label1.AutoSize = true;
            Label1.Location = new Point(29, 14);
            Label1.Name = "Label1";
            Label1.Size = new Size(50, 13);
            Label1.TabIndex = 13;
            Label1.Text = "Account:";
            // 
            // Label3
            // 
            Label3.AutoSize = true;
            Label3.Font = new Font("Microsoft Sans Serif", 8.25f, FontStyle.Bold, GraphicsUnit.Point, 0);
            Label3.Location = new Point(27, 242);
            Label3.Name = "Label3";
            Label3.Size = new Size(84, 13);
            Label3.TabIndex = 15;
            Label3.Text = "Transactions:";
            // 
            // txtAuthCode
            // 
            txtAuthCode.Location = new Point(191, 11);
            txtAuthCode.Name = "txtAuthCode";
            txtAuthCode.PasswordChar = '*';
            txtAuthCode.Size = new Size(79, 20);
            txtAuthCode.TabIndex = 16;
            // 
            // cboFunds
            // 
            cboFunds.DropDownStyle = ComboBoxStyle.DropDownList;
            cboFunds.FormattingEnabled = true;
            cboFunds.Location = new Point(220, 234);
            cboFunds.Name = "cboFunds";
            cboFunds.Size = new Size(148, 21);
            cboFunds.TabIndex = 17;
            // 
            // cboActivities
            // 
            cboActivities.DropDownStyle = ComboBoxStyle.DropDownList;
            cboActivities.FormattingEnabled = true;
            cboActivities.Location = new Point(220, 261);
            cboActivities.Name = "cboActivities";
            cboActivities.Size = new Size(148, 21);
            cboActivities.TabIndex = 18;
            // 
            // drTrans
            // 
            drTrans.BegDate = new DateTime(2007, 8, 11, 0, 0, 0, 0);
            drTrans.Caption = "Select Date";
            drTrans.EndDate = new DateTime(2007, 8, 11, 0, 0, 0, 0);
            drTrans.Location = new Point(384, 221);
            drTrans.MaxDate = new DateTime(9998, 12, 31, 0, 0, 0, 0);
            drTrans.MinDate = new DateTime(1753, 1, 1, 0, 0, 0, 0);
            drTrans.Name = "drTrans";
            drTrans.Size = new Size(189, 69);
            drTrans.TabIndex = 19;
            // 
            // Label4
            // 
            Label4.AutoSize = true;
            Label4.Location = new Point(245, 301);
            Label4.Name = "Label4";
            Label4.Size = new Size(50, 13);
            Label4.TabIndex = 20;
            Label4.Text = "Account:";
            // 
            // Label5
            // 
            Label5.AutoSize = true;
            Label5.Location = new Point(162, 237);
            Label5.Name = "Label5";
            Label5.Size = new Size(39, 13);
            Label5.TabIndex = 21;
            Label5.Text = "Funds:";
            Label5.TextAlign = ContentAlignment.MiddleRight;
            // 
            // Label6
            // 
            Label6.AutoSize = true;
            Label6.Location = new Point(162, 264);
            Label6.Name = "Label6";
            Label6.Size = new Size(52, 13);
            Label6.TabIndex = 22;
            Label6.Text = "Activities:";
            Label6.TextAlign = ContentAlignment.MiddleRight;
            // 
            // cmdUpdate
            // 
            cmdUpdate.BackColor = SystemColors.Control;
            cmdUpdate.Cursor = Cursors.Default;
            cmdUpdate.Enabled = false;
            cmdUpdate.ForeColor = SystemColors.ControlText;
            cmdUpdate.Location = new Point(29, 542);
            cmdUpdate.Name = "cmdUpdate";
            cmdUpdate.RightToLeft = RightToLeft.No;
            cmdUpdate.Size = new Size(123, 25);
            cmdUpdate.TabIndex = 23;
            cmdUpdate.Text = "Update Held Units";
            cmdUpdate.UseVisualStyleBackColor = false;
            // 
            // chkHeldUnits
            // 
            chkHeldUnits.AutoSize = true;
            chkHeldUnits.Location = new Point(30, 262);
            chkHeldUnits.Name = "chkHeldUnits";
            chkHeldUnits.Size = new Size(131, 17);
            chkHeldUnits.TabIndex = 24;
            chkHeldUnits.Text = "/w Positive Held Units";
            chkHeldUnits.UseVisualStyleBackColor = true;
            // 
            // txtCost
            // 
            txtCost.BorderStyle = BorderStyle.FixedSingle;
            txtCost.Location = new Point(313, 547);
            txtCost.Name = "txtCost";
            txtCost.Size = new Size(71, 20);
            txtCost.TabIndex = 25;
            txtCost.TextAlign = HorizontalAlignment.Right;
            // 
            // Label7
            // 
            Label7.AutoSize = true;
            Label7.Location = new Point(276, 551);
            Label7.Name = "Label7";
            Label7.Size = new Size(31, 13);
            Label7.TabIndex = 26;
            Label7.Text = "Cost:";
            // 
            // Label8
            // 
            Label8.AutoSize = true;
            Label8.Location = new Point(158, 551);
            Label8.Name = "Label8";
            Label8.Size = new Size(43, 13);
            Label8.TabIndex = 28;
            Label8.Text = "Mature:";
            // 
            // txtMature
            // 
            txtMature.BorderStyle = BorderStyle.FixedSingle;
            txtMature.Location = new Point(207, 547);
            txtMature.Name = "txtMature";
            txtMature.Size = new Size(61, 20);
            txtMature.TabIndex = 27;
            txtMature.TextAlign = HorizontalAlignment.Right;
            // 
            // Label9
            // 
            Label9.AutoSize = true;
            Label9.Location = new Point(392, 551);
            Label9.Name = "Label9";
            Label9.Size = new Size(34, 13);
            Label9.TabIndex = 30;
            Label9.Text = "Price:";
            // 
            // txtPrice
            // 
            txtPrice.BorderStyle = BorderStyle.FixedSingle;
            txtPrice.Location = new Point(429, 547);
            txtPrice.Name = "txtPrice";
            txtPrice.Size = new Size(50, 20);
            txtPrice.TabIndex = 29;
            txtPrice.TextAlign = HorizontalAlignment.Right;
            // 
            // cmdWeb
            // 
            cmdWeb.BackColor = SystemColors.Control;
            cmdWeb.Cursor = Cursors.Default;
            cmdWeb.ForeColor = SystemColors.ControlText;
            cmdWeb.Location = new Point(355, 8);
            cmdWeb.Name = "cmdWeb";
            cmdWeb.RightToLeft = RightToLeft.No;
            cmdWeb.Size = new Size(71, 25);
            cmdWeb.TabIndex = 31;
            cmdWeb.Text = "Web";
            cmdWeb.UseVisualStyleBackColor = false;
            // 
            // cmdDownloadPrices
            // 
            cmdDownloadPrices.BackColor = SystemColors.Control;
            cmdDownloadPrices.Cursor = Cursors.Default;
            cmdDownloadPrices.Enabled = false;
            cmdDownloadPrices.ForeColor = SystemColors.ControlText;
            cmdDownloadPrices.Location = new Point(191, 592);
            cmdDownloadPrices.Name = "cmdDownloadPrices";
            cmdDownloadPrices.RightToLeft = RightToLeft.No;
            cmdDownloadPrices.Size = new Size(135, 25);
            cmdDownloadPrices.TabIndex = 32;
            cmdDownloadPrices.Text = "Download Fund Prices";
            cmdDownloadPrices.UseVisualStyleBackColor = false;
            // 
            // cmdOpenChart
            // 
            cmdOpenChart.BackColor = SystemColors.Control;
            cmdOpenChart.Cursor = Cursors.Default;
            cmdOpenChart.ForeColor = SystemColors.ControlText;
            cmdOpenChart.Location = new Point(332, 592);
            cmdOpenChart.Name = "cmdOpenChart";
            cmdOpenChart.RightToLeft = RightToLeft.No;
            cmdOpenChart.Size = new Size(135, 25);
            cmdOpenChart.TabIndex = 33;
            cmdOpenChart.Text = "Open Chart";
            cmdOpenChart.UseVisualStyleBackColor = false;
            // 
            // FVipHelper
            // 
            AutoScaleDimensions = new SizeF(6.0f, 13.0f);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.Control;
            ClientSize = new Size(588, 629);
            Controls.Add(cmdOpenChart);
            Controls.Add(cmdDownloadPrices);
            Controls.Add(cmdWeb);
            Controls.Add(Label9);
            Controls.Add(txtPrice);
            Controls.Add(Label8);
            Controls.Add(txtMature);
            Controls.Add(Label7);
            Controls.Add(txtCost);
            Controls.Add(chkHeldUnits);
            Controls.Add(cmdUpdate);
            Controls.Add(Label6);
            Controls.Add(Label5);
            Controls.Add(Label4);
            Controls.Add(drTrans);
            Controls.Add(cboActivities);
            Controls.Add(cboFunds);
            Controls.Add(txtAuthCode);
            Controls.Add(Label3);
            Controls.Add(Label1);
            Controls.Add(cboAccounts);
            Controls.Add(cmdDownloadTrans);
            Controls.Add(cmdLogin);
            Controls.Add(lvxTransactions);
            Controls.Add(lvxBalances);
            Controls.Add(cmdClose);
            Cursor = Cursors.Default;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            Location = new Point(3, 22);
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FVipHelper";
            RightToLeft = RightToLeft.No;
            StartPosition = FormStartPosition.CenterScreen;
            Text = "VIP Account";
            Load += new EventHandler(FVipHelper_Load);
            ResumeLayout(false);
            PerformLayout();

        }
        internal UI.ListViewEx lvxBalances;
        internal ColumnHeader _lvxTransactions_Name;
        internal ColumnHeader _lvxTransactions_Units;
        internal ColumnHeader _lvxTransactions_Price;
        internal ColumnHeader _lvxTransactions_Balance;
        internal UI.ListViewEx lvxTransactions;
        internal ColumnHeader _lvwTrans_Date;
        internal ColumnHeader _lvwTrans_Name;
        internal ColumnHeader _lvwTrans_Activity;
        internal ColumnHeader _lvwTrans_Units;
        internal ColumnHeader _lvwTrans_Price;
        internal ColumnHeader _lvwTrans_Amount;
        public Button cmdLogin;
        public Button cmdDownloadTrans;
        internal ComboBox cboAccounts;
        internal Label Label1;
        internal Label Label3;
        internal TextBox txtAuthCode;
        internal ComboBox cboFunds;
        internal ComboBox cboActivities;
        internal UI.XDateRange drTrans;
        internal Label Label4;
        internal Label Label5;
        internal Label Label6;
        internal ColumnHeader _lvwTrans_HeldUnits;
        public Button cmdUpdate;
        internal CheckBox chkHeldUnits;
        internal TextBox txtCost;
        internal Label Label7;
        internal Label Label8;
        internal TextBox txtMature;
        internal Label Label9;
        internal TextBox txtPrice;
        public Button cmdWeb;
        public Button cmdDownloadPrices;
        public Button cmdOpenChart;
    }
}
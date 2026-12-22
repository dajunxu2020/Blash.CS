using System.Diagnostics;
using System.Drawing;
using System.Windows.Forms;
using DBExt;
using UI;

namespace Blash
{
    public partial class FPnL : FormExt
    {

        // Form overrides dispose to clean up the component list.
        [DebuggerNonUserCode()]
        protected override void Dispose(bool disposing)
        {
            try
            {
                if (disposing && components is not null)
                {
                    components.Dispose();
                }
            }
            finally
            {
                base.Dispose(disposing);
            }
        }

        // Required by the Windows Form Designer
        private System.ComponentModel.IContainer components;

        // NOTE: The following procedure is required by the Windows Form Designer
        // It can be modified using the Windows Form Designer.  
        // Do not modify it using the code editor.
        [DebuggerStepThrough()]
        private void InitializeComponent()
        {
            var resources = new System.ComponentModel.ComponentResourceManager(typeof(FPnL));
            lvxPositions = new UI.ListViewEx();
            lvxPositions.ItemDoubleClick += lvxPositions_ItemDoubleClick;
            lvxPositions.ItemLeftClick += lvxPositions_ItemLeftClick;
            lvxPositions.ItemRightClick += lvxPositions_ItemRightClick;
            _lvxPositions_ID = new ColumnHeader();
            _lvxPositions_Name = new ColumnHeader();
            _lvxPositions_OpenDate = new ColumnHeader();
            _lvxPositions_LastDate = new ColumnHeader();
            _lvxPositions_Num = new ColumnHeader();
            _lvxPositions_Shares = new ColumnHeader();
            _lvxPositions_Basis = new ColumnHeader();
            _lvxPositions_Price = new ColumnHeader();
            _lvxPositions_Value = new ColumnHeader();
            _lvxPositions_RAmount = new ColumnHeader();
            _lvxPositions_Realized = new ColumnHeader();
            _lvxPositions_MTM = new ColumnHeader();
            _lvxPositions_Fees = new ColumnHeader();
            _lvxPositions_Dividend = new ColumnHeader();
            _lvxPositions_Gain = new ColumnHeader();
            _lvxPositions_Perform = new ColumnHeader();
            lvxTransactions = new UI.ListViewEx();
            _lvxTransactions_ID = new ColumnHeader();
            _lvxTransactions_DateTime = new ColumnHeader();
            _lvxTransactions_Symbol = new ColumnHeader();
            _lvxTransactions_Action = new ColumnHeader();
            _lvxTransactions_Shares = new ColumnHeader();
            _lvxTransactions_Price = new ColumnHeader();
            _lvxTransactions_Fees = new ColumnHeader();
            _lvxTransactions_Amount = new ColumnHeader();
            _lvxTransactions_Note = new ColumnHeader();
            Label1 = new Label();
            Label3 = new Label();
            chkOpen = new CheckBox();
            chkOpen.CheckedChanged += new EventHandler(_checkedChanged);
            chkClosed = new CheckBox();
            chkClosed.CheckedChanged += new EventHandler(_checkedChanged);
            drPositions = new UI.XDateRange();
            drPositions.Change += drPositions_Change;
            cmdMergeTrans = new Button();
            cmdMergeTrans.Click += new EventHandler(cmdMerge_Click);
            cmdClose = new Button();
            cmdClose.Click += new EventHandler(cmdClose_Click);
            Label2 = new Label();
            txtPNL = new TextBox();
            GroupBox1 = new GroupBox();
            optTransResolved = new RadioButton();
            optTransResolved.CheckedChanged += new EventHandler(optTransResolved_CheckedChanged);
            optTransUnresolved = new RadioButton();
            optTransUnresolved.CheckedChanged += new EventHandler(optTransUnresolved_CheckedChanged);
            cmdUpdate = new Button();
            cmdUpdate.Click += new EventHandler(cmdUpdate_Click);
            cmdImportIB = new Button();
            cmdImportIB.Click += new EventHandler(cmdImportIB_Click);
            cmdAddTrans = new Button();
            cmdAddTrans.Click += new EventHandler(cmdAddTrans_Click);
            cmdReCalc = new Button();
            cmdReCalc.Click += new EventHandler(cmdReCalc_Click);
            cmdDelTrans = new Button();
            cmdDelTrans.Click += new EventHandler(cmdDelTrans_Click);
            cboStocks = new ComboBox();
            cboStocks.SelectedIndexChanged += new EventHandler(cboStocks_SelectedIndexChanged);
            GroupBox2 = new GroupBox();
            GroupBox3 = new GroupBox();
            GroupBox4 = new GroupBox();
            optLastDate = new RadioButton();
            optLastDate.CheckedChanged += new EventHandler(optDate_CheckedChanged);
            optFirstDate = new RadioButton();
            optFirstDate.Click += new EventHandler(optDate_CheckedChanged);
            GroupBox5 = new GroupBox();
            cboAccounts = new ComboBox();
            cboAccounts.SelectedIndexChanged += new EventHandler(cboAccounts_SelectedIndexChanged);
            txtValue = new TextBox();
            Label4 = new Label();
            txtCount = new TextBox();
            Label5 = new Label();
            cmdEditor = new Button();
            cmdEditor.Click += new EventHandler(cmdEditor_Click);
            txtMTM = new TextBox();
            Label6 = new Label();
            txtCashUsage = new TextBox();
            cmdCashUsage = new Button();
            cmdCashUsage.Click += new EventHandler(cmdCashUsage_Click);
            cmdGetIBTrans = new Button();
            cmdGetIBTrans.Click += new EventHandler(cmdGetIBTrans_Click);
            cmdTax = new Button();
            cmdTax.Click += new EventHandler(cmdTax_Click);
            cmdImportTD = new Button();
            cmdImportTD.Click += new EventHandler(cmdImportTD_Click);
            GroupBox1.SuspendLayout();
            GroupBox2.SuspendLayout();
            GroupBox3.SuspendLayout();
            GroupBox4.SuspendLayout();
            GroupBox5.SuspendLayout();
            SuspendLayout();
            // 
            // lvxPositions
            // 
            lvxPositions.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;

            lvxPositions.Columns.AddRange(new ColumnHeader[] { _lvxPositions_ID, _lvxPositions_Name, _lvxPositions_OpenDate, _lvxPositions_LastDate, _lvxPositions_Num, _lvxPositions_Shares, _lvxPositions_Basis, _lvxPositions_Price, _lvxPositions_Value, _lvxPositions_RAmount, _lvxPositions_Realized, _lvxPositions_MTM, _lvxPositions_Fees, _lvxPositions_Dividend, _lvxPositions_Gain, _lvxPositions_Perform });
            lvxPositions.DefaultSortType = UI.ListViewExSortType.Automatic;
            lvxPositions.FullRowSelect = true;
            lvxPositions.GridLines = true;
            lvxPositions.HideSelection = false;
            lvxPositions.Location = new Point(12, 295);
            lvxPositions.Name = "lvxPositions";
            lvxPositions.Size = new Size(843, 247);
            lvxPositions.TabIndex = 1;
            lvxPositions.TooltipStyle = UI.ListViewExTooltipStyle.None;
            lvxPositions.UseCompatibleStateImageBehavior = false;
            lvxPositions.View = View.Details;
            // 
            // _lvxPositions_ID
            // 
            _lvxPositions_ID.Text = "ID";
            _lvxPositions_ID.Width = 44;
            // 
            // _lvxPositions_Name
            // 
            _lvxPositions_Name.Text = "Name";
            _lvxPositions_Name.Width = 49;
            // 
            // _lvxPositions_OpenDate
            // 
            _lvxPositions_OpenDate.Text = "Open Date";
            _lvxPositions_OpenDate.TextAlign = HorizontalAlignment.Center;
            _lvxPositions_OpenDate.Width = 75;
            // 
            // _lvxPositions_LastDate
            // 
            _lvxPositions_LastDate.Text = "Last Date";
            _lvxPositions_LastDate.TextAlign = HorizontalAlignment.Center;
            _lvxPositions_LastDate.Width = 75;
            // 
            // _lvxPositions_Num
            // 
            _lvxPositions_Num.Text = "Num";
            _lvxPositions_Num.TextAlign = HorizontalAlignment.Center;
            _lvxPositions_Num.Width = 34;
            // 
            // _lvxPositions_Shares
            // 
            _lvxPositions_Shares.Text = "Shares";
            _lvxPositions_Shares.TextAlign = HorizontalAlignment.Right;
            _lvxPositions_Shares.Width = 47;
            // 
            // _lvxPositions_Basis
            // 
            _lvxPositions_Basis.Text = "Basis";
            _lvxPositions_Basis.TextAlign = HorizontalAlignment.Right;
            _lvxPositions_Basis.Width = 45;
            // 
            // _lvxPositions_Price
            // 
            _lvxPositions_Price.Text = "Price";
            _lvxPositions_Price.TextAlign = HorizontalAlignment.Right;
            _lvxPositions_Price.Width = 45;
            // 
            // _lvxPositions_Value
            // 
            _lvxPositions_Value.Text = "Value";
            _lvxPositions_Value.TextAlign = HorizontalAlignment.Right;
            _lvxPositions_Value.Width = 53;
            // 
            // _lvxPositions_RAmount
            // 
            _lvxPositions_RAmount.Text = "R.Amount";
            _lvxPositions_RAmount.TextAlign = HorizontalAlignment.Right;
            _lvxPositions_RAmount.Width = 66;
            // 
            // _lvxPositions_Realized
            // 
            _lvxPositions_Realized.Text = "R.Gain";
            _lvxPositions_Realized.TextAlign = HorizontalAlignment.Right;
            _lvxPositions_Realized.Width = 48;
            // 
            // _lvxPositions_MTM
            // 
            _lvxPositions_MTM.Text = "MTM";
            _lvxPositions_MTM.TextAlign = HorizontalAlignment.Right;
            _lvxPositions_MTM.Width = 51;
            // 
            // _lvxPositions_Fees
            // 
            _lvxPositions_Fees.Text = "Fees";
            _lvxPositions_Fees.TextAlign = HorizontalAlignment.Right;
            _lvxPositions_Fees.Width = 41;
            // 
            // _lvxPositions_Dividend
            // 
            _lvxPositions_Dividend.Text = "Dividend";
            _lvxPositions_Dividend.TextAlign = HorizontalAlignment.Right;
            _lvxPositions_Dividend.Width = 55;
            // 
            // _lvxPositions_Gain
            // 
            _lvxPositions_Gain.Text = "Gain";
            _lvxPositions_Gain.TextAlign = HorizontalAlignment.Right;
            _lvxPositions_Gain.Width = 49;
            // 
            // _lvxPositions_Perform
            // 
            _lvxPositions_Perform.Text = "P%";
            _lvxPositions_Perform.TextAlign = HorizontalAlignment.Right;
            _lvxPositions_Perform.Width = 39;
            // 
            // lvxTransactions
            // 
            lvxTransactions.CheckBoxes = true;
            lvxTransactions.Columns.AddRange(new ColumnHeader[] { _lvxTransactions_ID, _lvxTransactions_DateTime, _lvxTransactions_Symbol, _lvxTransactions_Action, _lvxTransactions_Shares, _lvxTransactions_Price, _lvxTransactions_Fees, _lvxTransactions_Amount, _lvxTransactions_Note });
            lvxTransactions.DefaultSortType = UI.ListViewExSortType.Automatic;
            lvxTransactions.FullRowSelect = true;
            lvxTransactions.GridLines = true;
            lvxTransactions.Location = new Point(12, 51);
            lvxTransactions.Name = "lvxTransactions";
            lvxTransactions.Size = new Size(840, 140);
            lvxTransactions.TabIndex = 2;
            lvxTransactions.TooltipStyle = UI.ListViewExTooltipStyle.None;
            lvxTransactions.UseCompatibleStateImageBehavior = false;
            lvxTransactions.View = View.Details;
            // 
            // _lvxTransactions_ID
            // 
            _lvxTransactions_ID.Text = "ID";
            // 
            // _lvxTransactions_DateTime
            // 
            _lvxTransactions_DateTime.Text = "Date / Time";
            _lvxTransactions_DateTime.Width = 130;
            // 
            // _lvxTransactions_Symbol
            // 
            _lvxTransactions_Symbol.Text = "Name";
            _lvxTransactions_Symbol.Width = 48;
            // 
            // _lvxTransactions_Action
            // 
            _lvxTransactions_Action.Text = "Action";
            _lvxTransactions_Action.Width = 52;
            // 
            // _lvxTransactions_Shares
            // 
            _lvxTransactions_Shares.Text = "Shares";
            _lvxTransactions_Shares.TextAlign = HorizontalAlignment.Right;
            // 
            // _lvxTransactions_Price
            // 
            _lvxTransactions_Price.Text = "Price";
            _lvxTransactions_Price.TextAlign = HorizontalAlignment.Right;
            _lvxTransactions_Price.Width = 48;
            // 
            // _lvxTransactions_Fees
            // 
            _lvxTransactions_Fees.Text = "Fees";
            _lvxTransactions_Fees.TextAlign = HorizontalAlignment.Right;
            _lvxTransactions_Fees.Width = 39;
            // 
            // _lvxTransactions_Amount
            // 
            _lvxTransactions_Amount.Text = "Amount";
            _lvxTransactions_Amount.TextAlign = HorizontalAlignment.Right;
            _lvxTransactions_Amount.Width = 68;
            // 
            // _lvxTransactions_Note
            // 
            _lvxTransactions_Note.Text = "Note";
            _lvxTransactions_Note.Width = 308;
            // 
            // Label1
            // 
            Label1.AutoSize = true;
            Label1.Font = new Font("Microsoft Sans Serif", 8.25f, FontStyle.Bold, GraphicsUnit.Point, 0);
            Label1.Location = new Point(12, 24);
            Label1.Name = "Label1";
            Label1.Size = new Size(80, 13);
            Label1.TabIndex = 3;
            Label1.Text = "Transactions";
            // 
            // Label3
            // 
            Label3.AutoSize = true;
            Label3.Font = new Font("Microsoft Sans Serif", 8.25f, FontStyle.Bold, GraphicsUnit.Point, 0);
            Label3.Location = new Point(12, 228);
            Label3.Name = "Label3";
            Label3.Size = new Size(58, 13);
            Label3.TabIndex = 5;
            Label3.Text = "Positions";
            // 
            // chkOpen
            // 
            chkOpen.AutoSize = true;
            chkOpen.Checked = true;
            chkOpen.CheckState = CheckState.Checked;
            chkOpen.Location = new Point(6, 19);
            chkOpen.Name = "chkOpen";
            chkOpen.Size = new Size(52, 17);
            chkOpen.TabIndex = 6;
            chkOpen.Text = "Open";
            chkOpen.UseVisualStyleBackColor = true;
            // 
            // chkClosed
            // 
            chkClosed.AutoSize = true;
            chkClosed.Location = new Point(64, 19);
            chkClosed.Name = "chkClosed";
            chkClosed.Size = new Size(58, 17);
            chkClosed.TabIndex = 7;
            chkClosed.Text = "Closed";
            chkClosed.UseVisualStyleBackColor = true;
            // 
            // drPositions
            // 
            drPositions.BegDate = new DateTime(2007, 8, 11, 0, 0, 0, 0);
            drPositions.Caption = "Select Date";
            drPositions.EndDate = new DateTime(2007, 8, 11, 0, 0, 0, 0);
            drPositions.Location = new Point(12, 244);
            drPositions.MaxDate = new DateTime(9998, 12, 31, 0, 0, 0, 0);
            drPositions.MinDate = new DateTime(1753, 1, 1, 0, 0, 0, 0);
            drPositions.Name = "drPositions";
            drPositions.Size = new Size(373, 45);
            drPositions.TabIndex = 8;
            // 
            // cmdMergeTrans
            // 
            cmdMergeTrans.Location = new Point(499, 197);
            cmdMergeTrans.Name = "cmdMergeTrans";
            cmdMergeTrans.Size = new Size(112, 23);
            cmdMergeTrans.TabIndex = 9;
            cmdMergeTrans.Text = "Merge Transaction";
            cmdMergeTrans.UseVisualStyleBackColor = true;
            // 
            // cmdClose
            // 
            cmdClose.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            cmdClose.Location = new Point(800, 550);
            cmdClose.Name = "cmdClose";
            cmdClose.Size = new Size(56, 28);
            cmdClose.TabIndex = 12;
            cmdClose.Text = "Close";
            cmdClose.UseVisualStyleBackColor = true;
            // 
            // Label2
            // 
            Label2.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            Label2.AutoSize = true;
            Label2.Location = new Point(691, 559);
            Label2.Name = "Label2";
            Label2.Size = new Size(29, 13);
            Label2.TabIndex = 13;
            Label2.Text = "G/L:";
            Label2.TextAlign = ContentAlignment.MiddleRight;
            // 
            // txtPNL
            // 
            txtPNL.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            txtPNL.BackColor = SystemColors.ActiveCaptionText;
            txtPNL.BorderStyle = BorderStyle.FixedSingle;
            txtPNL.Location = new Point(726, 556);
            txtPNL.Name = "txtPNL";
            txtPNL.ReadOnly = true;
            txtPNL.Size = new Size(68, 20);
            txtPNL.TabIndex = 14;
            txtPNL.TextAlign = HorizontalAlignment.Right;
            // 
            // GroupBox1
            // 
            GroupBox1.Controls.Add(optTransResolved);
            GroupBox1.Controls.Add(optTransUnresolved);
            GroupBox1.Location = new Point(651, 12);
            GroupBox1.Name = "GroupBox1";
            GroupBox1.Size = new Size(201, 28);
            GroupBox1.TabIndex = 15;
            GroupBox1.TabStop = false;
            // 
            // optTransResolved
            // 
            optTransResolved.AutoSize = true;
            optTransResolved.Checked = true;
            optTransResolved.Font = new Font("Microsoft Sans Serif", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0);
            optTransResolved.Location = new Point(125, 9);
            optTransResolved.Name = "optTransResolved";
            optTransResolved.Size = new Size(70, 17);
            optTransResolved.TabIndex = 1;
            optTransResolved.TabStop = true;
            optTransResolved.Text = "Resolved";
            optTransResolved.UseVisualStyleBackColor = true;
            // 
            // optTransUnresolved
            // 
            optTransUnresolved.AutoSize = true;
            optTransUnresolved.Font = new Font("Microsoft Sans Serif", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0);
            optTransUnresolved.Location = new Point(16, 9);
            optTransUnresolved.Name = "optTransUnresolved";
            optTransUnresolved.Size = new Size(79, 17);
            optTransUnresolved.TabIndex = 0;
            optTransUnresolved.Text = "Unresolved";
            optTransUnresolved.UseVisualStyleBackColor = true;
            // 
            // cmdUpdate
            // 
            cmdUpdate.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            cmdUpdate.Location = new Point(12, 550);
            cmdUpdate.Name = "cmdUpdate";
            cmdUpdate.Size = new Size(90, 28);
            cmdUpdate.TabIndex = 16;
            cmdUpdate.Text = "Update";
            cmdUpdate.UseVisualStyleBackColor = true;
            // 
            // cmdImportIB
            // 
            cmdImportIB.Location = new Point(12, 197);
            cmdImportIB.Name = "cmdImportIB";
            cmdImportIB.Size = new Size(112, 23);
            cmdImportIB.TabIndex = 17;
            cmdImportIB.Text = "Import IB Trans";
            cmdImportIB.UseVisualStyleBackColor = true;
            // 
            // cmdAddTrans
            // 
            cmdAddTrans.Location = new Point(740, 197);
            cmdAddTrans.Name = "cmdAddTrans";
            cmdAddTrans.Size = new Size(112, 23);
            cmdAddTrans.TabIndex = 18;
            cmdAddTrans.Text = "Add Trans to Pos";
            cmdAddTrans.UseVisualStyleBackColor = true;
            // 
            // cmdReCalc
            // 
            cmdReCalc.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            cmdReCalc.Location = new Point(119, 550);
            cmdReCalc.Name = "cmdReCalc";
            cmdReCalc.Size = new Size(90, 28);
            cmdReCalc.TabIndex = 19;
            cmdReCalc.Text = "ReCalc Position";
            cmdReCalc.UseVisualStyleBackColor = true;
            // 
            // cmdDelTrans
            // 
            cmdDelTrans.Location = new Point(622, 197);
            cmdDelTrans.Name = "cmdDelTrans";
            cmdDelTrans.Size = new Size(112, 23);
            cmdDelTrans.TabIndex = 20;
            cmdDelTrans.Text = "Del Trans from Pos";
            cmdDelTrans.UseVisualStyleBackColor = true;
            // 
            // cboStocks
            // 
            cboStocks.DropDownStyle = ComboBoxStyle.DropDownList;
            cboStocks.FormattingEnabled = true;
            cboStocks.Location = new Point(13, 16);
            cboStocks.Name = "cboStocks";
            cboStocks.Size = new Size(68, 21);
            cboStocks.TabIndex = 21;
            // 
            // GroupBox2
            // 
            GroupBox2.Controls.Add(cboStocks);
            GroupBox2.Location = new Point(616, 247);
            GroupBox2.Name = "GroupBox2";
            GroupBox2.Size = new Size(90, 42);
            GroupBox2.TabIndex = 22;
            GroupBox2.TabStop = false;
            GroupBox2.Text = "Symbols";
            // 
            // GroupBox3
            // 
            GroupBox3.Controls.Add(chkClosed);
            GroupBox3.Controls.Add(chkOpen);
            GroupBox3.Location = new Point(723, 248);
            GroupBox3.Name = "GroupBox3";
            GroupBox3.Size = new Size(129, 41);
            GroupBox3.TabIndex = 23;
            GroupBox3.TabStop = false;
            GroupBox3.Text = "Select Type";
            // 
            // GroupBox4
            // 
            GroupBox4.Controls.Add(optLastDate);
            GroupBox4.Controls.Add(optFirstDate);
            GroupBox4.Location = new Point(391, 246);
            GroupBox4.Name = "GroupBox4";
            GroupBox4.Size = new Size(92, 43);
            GroupBox4.TabIndex = 24;
            GroupBox4.TabStop = false;
            // 
            // optLastDate
            // 
            optLastDate.AutoSize = true;
            optLastDate.Font = new Font("Microsoft Sans Serif", 6.75f, FontStyle.Regular, GraphicsUnit.Point, 0);
            optLastDate.Location = new Point(6, 25);
            optLastDate.Name = "optLastDate";
            optLastDate.Size = new Size(76, 16);
            optLastDate.TabIndex = 1;
            optLastDate.Text = "By Last Date";
            optLastDate.UseVisualStyleBackColor = true;
            // 
            // optFirstDate
            // 
            optFirstDate.AutoSize = true;
            optFirstDate.Checked = true;
            optFirstDate.Font = new Font("Microsoft Sans Serif", 6.75f, FontStyle.Regular, GraphicsUnit.Point, 0);
            optFirstDate.Location = new Point(6, 9);
            optFirstDate.Name = "optFirstDate";
            optFirstDate.Size = new Size(77, 16);
            optFirstDate.TabIndex = 0;
            optFirstDate.TabStop = true;
            optFirstDate.Text = "By First Date";
            optFirstDate.UseVisualStyleBackColor = true;
            // 
            // GroupBox5
            // 
            GroupBox5.Controls.Add(cboAccounts);
            GroupBox5.Location = new Point(499, 247);
            GroupBox5.Name = "GroupBox5";
            GroupBox5.Size = new Size(100, 42);
            GroupBox5.TabIndex = 25;
            GroupBox5.TabStop = false;
            GroupBox5.Text = "Accounts";
            // 
            // cboAccounts
            // 
            cboAccounts.DropDownStyle = ComboBoxStyle.DropDownList;
            cboAccounts.FormattingEnabled = true;
            cboAccounts.Location = new Point(9, 16);
            cboAccounts.Name = "cboAccounts";
            cboAccounts.Size = new Size(84, 21);
            cboAccounts.TabIndex = 21;
            // 
            // txtValue
            // 
            txtValue.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            txtValue.BackColor = SystemColors.Control;
            txtValue.BorderStyle = BorderStyle.FixedSingle;
            txtValue.Location = new Point(404, 557);
            txtValue.Name = "txtValue";
            txtValue.ReadOnly = true;
            txtValue.Size = new Size(66, 20);
            txtValue.TabIndex = 27;
            txtValue.TextAlign = HorizontalAlignment.Right;
            // 
            // Label4
            // 
            Label4.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            Label4.AutoSize = true;
            Label4.Location = new Point(361, 559);
            Label4.Name = "Label4";
            Label4.Size = new Size(37, 13);
            Label4.TabIndex = 26;
            Label4.Text = "Value:";
            Label4.TextAlign = ContentAlignment.MiddleRight;
            // 
            // txtCount
            // 
            txtCount.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            txtCount.BackColor = SystemColors.ButtonFace;
            txtCount.BorderStyle = BorderStyle.FixedSingle;
            txtCount.Location = new Point(508, 556);
            txtCount.Name = "txtCount";
            txtCount.ReadOnly = true;
            txtCount.Size = new Size(32, 20);
            txtCount.TabIndex = 29;
            txtCount.TextAlign = HorizontalAlignment.Center;
            // 
            // Label5
            // 
            Label5.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            Label5.AutoSize = true;
            Label5.Location = new Point(473, 559);
            Label5.Name = "Label5";
            Label5.Size = new Size(38, 13);
            Label5.TabIndex = 28;
            Label5.Text = "Count:";
            Label5.TextAlign = ContentAlignment.MiddleRight;
            // 
            // cmdEditor
            // 
            cmdEditor.Location = new Point(381, 197);
            cmdEditor.Name = "cmdEditor";
            cmdEditor.Size = new Size(112, 23);
            cmdEditor.TabIndex = 30;
            cmdEditor.Text = "Transaction Editor...";
            cmdEditor.UseVisualStyleBackColor = true;
            // 
            // txtMTM
            // 
            txtMTM.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            txtMTM.BackColor = SystemColors.ActiveCaptionText;
            txtMTM.BorderStyle = BorderStyle.FixedSingle;
            txtMTM.Location = new Point(587, 556);
            txtMTM.Name = "txtMTM";
            txtMTM.ReadOnly = true;
            txtMTM.Size = new Size(54, 20);
            txtMTM.TabIndex = 32;
            txtMTM.TextAlign = HorizontalAlignment.Right;
            // 
            // Label6
            // 
            Label6.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            Label6.AutoSize = true;
            Label6.Location = new Point(546, 559);
            Label6.Name = "Label6";
            Label6.Size = new Size(35, 13);
            Label6.TabIndex = 31;
            Label6.Text = "MTM:";
            Label6.TextAlign = ContentAlignment.MiddleRight;
            // 
            // txtCashUsage
            // 
            txtCashUsage.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            txtCashUsage.BackColor = SystemColors.Control;
            txtCashUsage.BorderStyle = BorderStyle.FixedSingle;
            txtCashUsage.Location = new Point(291, 556);
            txtCashUsage.Name = "txtCashUsage";
            txtCashUsage.ReadOnly = true;
            txtCashUsage.Size = new Size(64, 20);
            txtCashUsage.TabIndex = 33;
            txtCashUsage.TextAlign = HorizontalAlignment.Right;
            // 
            // cmdCashUsage
            // 
            cmdCashUsage.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            cmdCashUsage.Location = new Point(215, 551);
            cmdCashUsage.Name = "cmdCashUsage";
            cmdCashUsage.Size = new Size(67, 28);
            cmdCashUsage.TabIndex = 34;
            cmdCashUsage.Text = "Calc Use";
            cmdCashUsage.UseVisualStyleBackColor = true;
            // 
            // cmdGetIBTrans
            // 
            cmdGetIBTrans.Location = new Point(130, 197);
            cmdGetIBTrans.Name = "cmdGetIBTrans";
            cmdGetIBTrans.Size = new Size(112, 23);
            cmdGetIBTrans.TabIndex = 35;
            cmdGetIBTrans.Text = "Download IB Trans";
            cmdGetIBTrans.UseVisualStyleBackColor = true;
            // 
            // cmdTax
            // 
            cmdTax.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            cmdTax.Location = new Point(647, 551);
            cmdTax.Name = "cmdTax";
            cmdTax.Size = new Size(38, 28);
            cmdTax.TabIndex = 36;
            cmdTax.Text = "Tax";
            cmdTax.UseVisualStyleBackColor = true;
            // 
            // cmdImportTD
            // 
            cmdImportTD.Location = new Point(248, 197);
            cmdImportTD.Name = "cmdImportTD";
            cmdImportTD.Size = new Size(112, 23);
            cmdImportTD.TabIndex = 37;
            cmdImportTD.Text = "Import TD Trans";
            cmdImportTD.UseVisualStyleBackColor = true;
            // 
            // FPnL
            // 
            AutoScaleDimensions = new SizeF(6.0f, 13.0f);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(868, 586);
            Controls.Add(cmdImportTD);
            Controls.Add(cmdTax);
            Controls.Add(cmdGetIBTrans);
            Controls.Add(cmdCashUsage);
            Controls.Add(txtCashUsage);
            Controls.Add(txtMTM);
            Controls.Add(Label6);
            Controls.Add(cmdEditor);
            Controls.Add(txtCount);
            Controls.Add(Label5);
            Controls.Add(txtValue);
            Controls.Add(Label4);
            Controls.Add(GroupBox5);
            Controls.Add(GroupBox4);
            Controls.Add(GroupBox3);
            Controls.Add(GroupBox2);
            Controls.Add(cmdDelTrans);
            Controls.Add(cmdReCalc);
            Controls.Add(cmdAddTrans);
            Controls.Add(cmdImportIB);
            Controls.Add(cmdUpdate);
            Controls.Add(GroupBox1);
            Controls.Add(txtPNL);
            Controls.Add(Label2);
            Controls.Add(cmdClose);
            Controls.Add(cmdMergeTrans);
            Controls.Add(drPositions);
            Controls.Add(Label3);
            Controls.Add(Label1);
            Controls.Add(lvxTransactions);
            Controls.Add(lvxPositions);
            Icon = (Icon)resources.GetObject("$this.Icon");
            MaximizeBox = false;
            Name = "FPnL";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Profit and Loss";
            GroupBox1.ResumeLayout(false);
            GroupBox1.PerformLayout();
            GroupBox2.ResumeLayout(false);
            GroupBox3.ResumeLayout(false);
            GroupBox3.PerformLayout();
            GroupBox4.ResumeLayout(false);
            GroupBox4.PerformLayout();
            GroupBox5.ResumeLayout(false);
            Load += new EventHandler(FPnL_Load);
            ResumeLayout(false);
            PerformLayout();

        }
        internal UI.ListViewEx lvxPositions;
        internal UI.ListViewEx lvxTransactions;
        internal Label Label1;
        internal Label Label3;
        internal CheckBox chkOpen;
        internal CheckBox chkClosed;
        internal UI.XDateRange drPositions;
        internal Button cmdMergeTrans;
        internal Button cmdClose;
        internal ColumnHeader _lvxPositions_ID;
        internal ColumnHeader _lvxPositions_Name;
        internal ColumnHeader _lvxPositions_OpenDate;
        internal ColumnHeader _lvxPositions_LastDate;
        internal ColumnHeader _lvxPositions_Num;
        internal ColumnHeader _lvxPositions_Shares;
        internal Label Label2;
        internal TextBox txtPNL;
        internal ColumnHeader _lvxPositions_MTM;
        internal ColumnHeader _lvxPositions_Basis;
        internal ColumnHeader _lvxPositions_Price;
        internal ColumnHeader _lvxPositions_Perform;
        internal GroupBox GroupBox1;
        internal RadioButton optTransResolved;
        internal RadioButton optTransUnresolved;
        internal ColumnHeader _lvxPositions_Realized;
        internal ColumnHeader _lvxPositions_Gain;
        internal Button cmdUpdate;
        internal Button cmdImportIB;
        internal Button cmdAddTrans;
        internal Button cmdReCalc;
        internal Button cmdDelTrans;
        internal ComboBox cboStocks;
        internal GroupBox GroupBox2;
        internal GroupBox GroupBox3;
        internal GroupBox GroupBox4;
        internal RadioButton optLastDate;
        internal RadioButton optFirstDate;
        internal GroupBox GroupBox5;
        internal ComboBox cboAccounts;
        internal ColumnHeader _lvxPositions_Dividend;
        internal ColumnHeader _lvxPositions_Value;
        internal TextBox txtValue;
        internal Label Label4;
        internal TextBox txtCount;
        internal Label Label5;
        internal Button cmdEditor;
        internal ColumnHeader _lvxTransactions_ID;
        internal ColumnHeader _lvxTransactions_DateTime;
        internal ColumnHeader _lvxTransactions_Symbol;
        internal ColumnHeader _lvxTransactions_Action;
        internal ColumnHeader _lvxTransactions_Shares;
        internal ColumnHeader _lvxTransactions_Price;
        internal ColumnHeader _lvxTransactions_Fees;
        internal ColumnHeader _lvxPositions_RAmount;
        internal TextBox txtMTM;
        internal Label Label6;
        internal ColumnHeader _lvxTransactions_Amount;
        internal ColumnHeader _lvxTransactions_Note;
        internal ColumnHeader _lvxPositions_Fees;
        internal TextBox txtCashUsage;
        internal Button cmdCashUsage;
        internal Button cmdGetIBTrans;
        internal Button cmdTax;
        internal Button cmdImportTD;
    }
}
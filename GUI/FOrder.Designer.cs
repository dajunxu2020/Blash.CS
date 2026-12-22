using System.Diagnostics;
using System.Drawing;
using System.Windows.Forms;
using DBExt;

namespace Blash
{
    public partial class FOrder : Form
    {

        // Form overrides dispose to clean up the component list.
        [DebuggerNonUserCode()]
        protected override void Dispose(bool disposing)
        {
            if (disposing && components is not null)
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        // Required by the Windows Form Designer
        private System.ComponentModel.IContainer components;

        // NOTE: The following procedure is required by the Windows Form Designer
        // It can be modified using the Windows Form Designer.  
        // Do not modify it using the code editor.
        [DebuggerStepThrough()]
        private void InitializeComponent()
        {
            lblName = new Label();
            grpActions = new GroupBox();
            optShort = new RadioButton();
            optSell = new RadioButton();
            optBuy = new RadioButton();
            nudLimit = new NumericUpDown();
            nudLimit.ValueChanged += new EventHandler(nudLimit_ValueChanged);
            Label1 = new Label();
            cmdSubmit = new Button();
            cmdSubmit.Click += new EventHandler(cmdSubmit_Click);
            cmdCancel = new Button();
            cmdCancel.Click += new EventHandler(cmdCancel_Click);
            grpTIF = new GroupBox();
            dtpOrder = new DateTimePicker();
            optDate = new RadioButton();
            optDate.CheckedChanged += new EventHandler(optDAY_CheckedChanged);
            optDAY = new RadioButton();
            optDAY.CheckedChanged += new EventHandler(optDAY_CheckedChanged);
            optGTC = new RadioButton();
            optGTC.CheckedChanged += new EventHandler(optDAY_CheckedChanged);
            Label2 = new Label();
            nudQuantity = new NumericUpDown();
            nudQuantity.ValueChanged += new EventHandler(nudQuantity_ValueChanged);
            cmdAutoFill = new Button();
            cmdAutoFill.Click += new EventHandler(cmdAutoFill_Click);
            cboPriceLevels = new ComboBox();
            cboPriceLevels.SelectedIndexChanged += new EventHandler(cboPriceLevels_SelectedIndexChanged);
            txtLast = new TextBox();
            nudAmount = new NumericUpDown();
            Label4 = new Label();
            grpAccount = new GroupBox();
            optAmtrd = new RadioButton();
            optAmtrd.CheckedChanged += new EventHandler(optBroker_CheckedChanged);
            optIB = new RadioButton();
            optIB.CheckedChanged += new EventHandler(optBroker_CheckedChanged);
            GroupBox1 = new GroupBox();
            optIntra = new RadioButton();
            optIntra.CheckedChanged += new EventHandler(optQuoteType_CheckedChanged);
            optDaily = new RadioButton();
            optDaily.CheckedChanged += new EventHandler(optQuoteType_CheckedChanged);
            GroupBox2 = new GroupBox();
            Label3 = new Label();
            lblCost = new Label();
            tmrQuote = new AdjustableTimer();
            tmrQuote.Tick += new AdjustableTimer.TickEventHandler(tmrQuote_Tick);
            chkRealTime = new CheckBox();
            grpActions.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudLimit).BeginInit();
            grpTIF.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudQuantity).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudAmount).BeginInit();
            grpAccount.SuspendLayout();
            GroupBox1.SuspendLayout();
            GroupBox2.SuspendLayout();
            SuspendLayout();
            // 
            // lblName
            // 
            lblName.AutoSize = true;
            lblName.BackColor = SystemColors.ButtonFace;
            lblName.BorderStyle = BorderStyle.FixedSingle;
            lblName.Font = new Font("Microsoft Sans Serif", 15.0f, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblName.Location = new Point(133, 16);
            lblName.Name = "lblName";
            lblName.Size = new Size(70, 27);
            lblName.TabIndex = 0;
            lblName.Text = "Name";
            lblName.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // grpActions
            // 
            grpActions.Controls.Add(optShort);
            grpActions.Controls.Add(optSell);
            grpActions.Controls.Add(optBuy);
            grpActions.Location = new Point(218, 71);
            grpActions.Name = "grpActions";
            grpActions.Size = new Size(201, 45);
            grpActions.TabIndex = 1;
            grpActions.TabStop = false;
            grpActions.Text = "Type";
            // 
            // optShort
            // 
            optShort.AutoSize = true;
            optShort.Location = new Point(128, 19);
            optShort.Name = "optShort";
            optShort.Size = new Size(50, 17);
            optShort.TabIndex = 2;
            optShort.TabStop = true;
            optShort.Text = "Short";
            optShort.UseVisualStyleBackColor = true;
            // 
            // optSell
            // 
            optSell.AutoSize = true;
            optSell.Location = new Point(80, 19);
            optSell.Name = "optSell";
            optSell.Size = new Size(42, 17);
            optSell.TabIndex = 1;
            optSell.TabStop = true;
            optSell.Text = "Sell";
            optSell.UseVisualStyleBackColor = true;
            // 
            // optBuy
            // 
            optBuy.AutoSize = true;
            optBuy.Location = new Point(31, 19);
            optBuy.Name = "optBuy";
            optBuy.Size = new Size(43, 17);
            optBuy.TabIndex = 0;
            optBuy.TabStop = true;
            optBuy.Text = "Buy";
            optBuy.UseVisualStyleBackColor = true;
            // 
            // nudLimit
            // 
            nudLimit.BackColor = Color.Yellow;
            nudLimit.DecimalPlaces = 2;
            nudLimit.Font = new Font("Microsoft Sans Serif", 12.0f, FontStyle.Bold, GraphicsUnit.Point, 0);
            nudLimit.Increment = new decimal(new int[] { 1, 0, 0, 131072 });
            nudLimit.Location = new Point(74, 38);
            nudLimit.Maximum = new decimal(new int[] { 500, 0, 0, 0 });
            nudLimit.Name = "nudLimit";
            nudLimit.Size = new Size(84, 26);
            nudLimit.TabIndex = 2;
            nudLimit.TextAlign = HorizontalAlignment.Center;
            // 
            // Label1
            // 
            Label1.AutoSize = true;
            Label1.Font = new Font("Microsoft Sans Serif", 9.75f, FontStyle.Bold, GraphicsUnit.Point, 0);
            Label1.Location = new Point(24, 43);
            Label1.Name = "Label1";
            Label1.Size = new Size(48, 16);
            Label1.TabIndex = 3;
            Label1.Text = "Price:";
            Label1.TextAlign = ContentAlignment.MiddleRight;
            // 
            // cmdSubmit
            // 
            cmdSubmit.Location = new Point(240, 427);
            cmdSubmit.Name = "cmdSubmit";
            cmdSubmit.Size = new Size(91, 31);
            cmdSubmit.TabIndex = 4;
            cmdSubmit.Text = "Submit";
            cmdSubmit.UseVisualStyleBackColor = true;
            // 
            // cmdCancel
            // 
            cmdCancel.Location = new Point(120, 427);
            cmdCancel.Name = "cmdCancel";
            cmdCancel.Size = new Size(91, 31);
            cmdCancel.TabIndex = 5;
            cmdCancel.Text = "Cancel";
            cmdCancel.UseVisualStyleBackColor = true;
            // 
            // grpTIF
            // 
            grpTIF.BackColor = SystemColors.Control;
            grpTIF.Controls.Add(dtpOrder);
            grpTIF.Controls.Add(optDate);
            grpTIF.Controls.Add(optDAY);
            grpTIF.Controls.Add(optGTC);
            grpTIF.Location = new Point(29, 330);
            grpTIF.Name = "grpTIF";
            grpTIF.Size = new Size(390, 71);
            grpTIF.TabIndex = 6;
            grpTIF.TabStop = false;
            grpTIF.Text = "Time In Force";
            // 
            // dtpOrder
            // 
            dtpOrder.CustomFormat = "ddd MM/dd/yy";
            dtpOrder.Enabled = false;
            dtpOrder.Format = DateTimePickerFormat.Custom;
            dtpOrder.Location = new Point(265, 29);
            dtpOrder.Name = "dtpOrder";
            dtpOrder.Size = new Size(106, 20);
            dtpOrder.TabIndex = 3;
            // 
            // optDate
            // 
            optDate.AutoSize = true;
            optDate.Location = new Point(211, 31);
            optDate.Name = "optDate";
            optDate.Size = new Size(48, 17);
            optDate.TabIndex = 2;
            optDate.Text = "GTD";
            optDate.UseVisualStyleBackColor = true;
            // 
            // optDAY
            // 
            optDAY.AutoSize = true;
            optDAY.Checked = true;
            optDAY.Location = new Point(33, 31);
            optDAY.Name = "optDAY";
            optDAY.Size = new Size(47, 17);
            optDAY.TabIndex = 1;
            optDAY.TabStop = true;
            optDAY.Text = "DAY";
            optDAY.UseVisualStyleBackColor = true;
            // 
            // optGTC
            // 
            optGTC.AutoSize = true;
            optGTC.Location = new Point(123, 31);
            optGTC.Name = "optGTC";
            optGTC.Size = new Size(47, 17);
            optGTC.TabIndex = 0;
            optGTC.Text = "GTC";
            optGTC.UseVisualStyleBackColor = true;
            // 
            // Label2
            // 
            Label2.AutoSize = true;
            Label2.Font = new Font("Microsoft Sans Serif", 9.75f, FontStyle.Bold, GraphicsUnit.Point, 0);
            Label2.Location = new Point(174, 43);
            Label2.Name = "Label2";
            Label2.Size = new Size(61, 16);
            Label2.TabIndex = 7;
            Label2.Text = "Shares:";
            Label2.TextAlign = ContentAlignment.MiddleRight;
            // 
            // nudQuantity
            // 
            nudQuantity.BackColor = Color.Yellow;
            nudQuantity.Font = new Font("Microsoft Sans Serif", 12.0f, FontStyle.Bold, GraphicsUnit.Point, 0);
            nudQuantity.Increment = new decimal(new int[] { 5, 0, 0, 0 });
            nudQuantity.Location = new Point(236, 38);
            nudQuantity.Maximum = new decimal(new int[] { 1000, 0, 0, 0 });
            nudQuantity.Name = "nudQuantity";
            nudQuantity.Size = new Size(66, 26);
            nudQuantity.TabIndex = 8;
            nudQuantity.TextAlign = HorizontalAlignment.Center;
            // 
            // cmdAutoFill
            // 
            cmdAutoFill.Font = new Font("Microsoft Sans Serif", 8.25f, FontStyle.Bold, GraphicsUnit.Point, 0);
            cmdAutoFill.Location = new Point(309, 38);
            cmdAutoFill.Name = "cmdAutoFill";
            cmdAutoFill.Size = new Size(62, 27);
            cmdAutoFill.TabIndex = 9;
            cmdAutoFill.Text = "AutoFill";
            cmdAutoFill.UseVisualStyleBackColor = true;
            // 
            // cboPriceLevels
            // 
            cboPriceLevels.DropDownHeight = 300;
            cboPriceLevels.DropDownStyle = ComboBoxStyle.DropDownList;
            cboPriceLevels.FormattingEnabled = true;
            cboPriceLevels.IntegralHeight = false;
            cboPriceLevels.Location = new Point(182, 24);
            cboPriceLevels.MaxDropDownItems = 24;
            cboPriceLevels.Name = "cboPriceLevels";
            cboPriceLevels.Size = new Size(191, 21);
            cboPriceLevels.TabIndex = 11;
            // 
            // txtLast
            // 
            txtLast.BorderStyle = BorderStyle.FixedSingle;
            txtLast.Font = new Font("Microsoft Sans Serif", 12.0f, FontStyle.Bold, GraphicsUnit.Point, 0);
            txtLast.Location = new Point(218, 16);
            txtLast.Name = "txtLast";
            txtLast.Size = new Size(84, 26);
            txtLast.TabIndex = 12;
            txtLast.TextAlign = HorizontalAlignment.Right;
            // 
            // nudAmount
            // 
            nudAmount.Increment = new decimal(new int[] { 100, 0, 0, 0 });
            nudAmount.Location = new Point(58, 25);
            nudAmount.Maximum = new decimal(new int[] { 10000, 0, 0, 0 });
            nudAmount.Minimum = new decimal(new int[] { 1000, 0, 0, 0 });
            nudAmount.Name = "nudAmount";
            nudAmount.Size = new Size(65, 20);
            nudAmount.TabIndex = 14;
            nudAmount.TextAlign = HorizontalAlignment.Center;
            nudAmount.Value = new decimal(new int[] { 1800, 0, 0, 0 });
            // 
            // Label4
            // 
            Label4.AutoSize = true;
            Label4.Location = new Point(12, 27);
            Label4.Name = "Label4";
            Label4.Size = new Size(46, 13);
            Label4.TabIndex = 13;
            Label4.Text = "Amout $";
            // 
            // grpAccount
            // 
            grpAccount.Controls.Add(optAmtrd);
            grpAccount.Controls.Add(optIB);
            grpAccount.Location = new Point(29, 71);
            grpAccount.Name = "grpAccount";
            grpAccount.Size = new Size(170, 45);
            grpAccount.TabIndex = 15;
            grpAccount.TabStop = false;
            grpAccount.Text = "Account";
            // 
            // optAmtrd
            // 
            optAmtrd.AutoSize = true;
            optAmtrd.Location = new Point(91, 19);
            optAmtrd.Name = "optAmtrd";
            optAmtrd.Size = new Size(52, 17);
            optAmtrd.TabIndex = 1;
            optAmtrd.Text = "Amtrd";
            optAmtrd.UseVisualStyleBackColor = true;
            // 
            // optIB
            // 
            optIB.AutoSize = true;
            optIB.Checked = true;
            optIB.Location = new Point(33, 19);
            optIB.Name = "optIB";
            optIB.Size = new Size(35, 17);
            optIB.TabIndex = 0;
            optIB.TabStop = true;
            optIB.Text = "IB";
            optIB.UseVisualStyleBackColor = true;
            // 
            // GroupBox1
            // 
            GroupBox1.Controls.Add(optIntra);
            GroupBox1.Controls.Add(optDaily);
            GroupBox1.Controls.Add(cboPriceLevels);
            GroupBox1.Controls.Add(nudAmount);
            GroupBox1.Controls.Add(Label4);
            GroupBox1.Location = new Point(29, 131);
            GroupBox1.Name = "GroupBox1";
            GroupBox1.Size = new Size(390, 61);
            GroupBox1.TabIndex = 16;
            GroupBox1.TabStop = false;
            GroupBox1.Text = "Suggestion";
            // 
            // optIntra
            // 
            optIntra.AutoSize = true;
            optIntra.Font = new Font("Microsoft Sans Serif", 6.75f, FontStyle.Regular, GraphicsUnit.Point, 0);
            optIntra.Location = new Point(135, 34);
            optIntra.Name = "optIntra";
            optIntra.Size = new Size(42, 16);
            optIntra.TabIndex = 16;
            optIntra.TabStop = true;
            optIntra.Text = "Intra";
            optIntra.UseVisualStyleBackColor = true;
            // 
            // optDaily
            // 
            optDaily.AutoSize = true;
            optDaily.Font = new Font("Microsoft Sans Serif", 6.75f, FontStyle.Regular, GraphicsUnit.Point, 0);
            optDaily.Location = new Point(135, 18);
            optDaily.Name = "optDaily";
            optDaily.Size = new Size(44, 16);
            optDaily.TabIndex = 15;
            optDaily.TabStop = true;
            optDaily.Text = "Daily";
            optDaily.UseVisualStyleBackColor = true;
            // 
            // GroupBox2
            // 
            GroupBox2.BackColor = SystemColors.Control;
            GroupBox2.Controls.Add(chkRealTime);
            GroupBox2.Controls.Add(Label3);
            GroupBox2.Controls.Add(lblCost);
            GroupBox2.Controls.Add(cmdAutoFill);
            GroupBox2.Controls.Add(nudLimit);
            GroupBox2.Controls.Add(Label1);
            GroupBox2.Controls.Add(Label2);
            GroupBox2.Controls.Add(nudQuantity);
            GroupBox2.Location = new Point(29, 213);
            GroupBox2.Name = "GroupBox2";
            GroupBox2.Size = new Size(390, 100);
            GroupBox2.TabIndex = 17;
            GroupBox2.TabStop = false;
            GroupBox2.Text = "Order";
            // 
            // Label3
            // 
            Label3.AutoSize = true;
            Label3.Font = new Font("Microsoft Sans Serif", 9.75f, FontStyle.Bold, GraphicsUnit.Point, 0);
            Label3.Location = new Point(187, 73);
            Label3.Name = "Label3";
            Label3.Size = new Size(43, 16);
            Label3.TabIndex = 11;
            Label3.Text = "Cost:";
            Label3.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblCost
            // 
            lblCost.AutoSize = true;
            lblCost.BackColor = SystemColors.ButtonFace;
            lblCost.Font = new Font("Microsoft Sans Serif", 12.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblCost.Location = new Point(236, 70);
            lblCost.Name = "lblCost";
            lblCost.Size = new Size(49, 20);
            lblCost.TabIndex = 10;
            lblCost.Text = "$0.00";
            lblCost.TextAlign = ContentAlignment.MiddleRight;
            // 
            // tmrQuote
            // 
            tmrQuote.Caption = "Timer";
            tmrQuote.Enabled = false;
            tmrQuote.Interval = 100;
            tmrQuote.Location = new Point(315, 17);
            tmrQuote.Name = "tmrQuote";
            tmrQuote.Size = new Size(104, 25);
            tmrQuote.TabIndex = 18;
            // 
            // chkRealTime
            // 
            chkRealTime.AutoSize = true;
            chkRealTime.Location = new Point(74, 72);
            chkRealTime.Name = "chkRealTime";
            chkRealTime.Size = new Size(74, 17);
            chkRealTime.TabIndex = 12;
            chkRealTime.Text = "Real Time";
            chkRealTime.UseVisualStyleBackColor = true;
            // 
            // FOrder
            // 
            AutoScaleDimensions = new SizeF(6.0f, 13.0f);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(445, 487);
            Controls.Add(tmrQuote);
            Controls.Add(GroupBox2);
            Controls.Add(GroupBox1);
            Controls.Add(grpAccount);
            Controls.Add(txtLast);
            Controls.Add(grpTIF);
            Controls.Add(cmdCancel);
            Controls.Add(cmdSubmit);
            Controls.Add(grpActions);
            Controls.Add(lblName);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            Name = "FOrder";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Order";
            grpActions.ResumeLayout(false);
            grpActions.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudLimit).EndInit();
            grpTIF.ResumeLayout(false);
            grpTIF.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudQuantity).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudAmount).EndInit();
            grpAccount.ResumeLayout(false);
            grpAccount.PerformLayout();
            GroupBox1.ResumeLayout(false);
            GroupBox1.PerformLayout();
            GroupBox2.ResumeLayout(false);
            GroupBox2.PerformLayout();
            FormClosing += new FormClosingEventHandler(FOrder_FormClosing);
            Load += new EventHandler(FOrder_Load);
            ResumeLayout(false);
            PerformLayout();

        }
        internal Label lblName;
        internal GroupBox grpActions;
        internal RadioButton optSell;
        internal RadioButton optBuy;
        internal NumericUpDown nudLimit;
        internal Label Label1;
        internal Button cmdSubmit;
        internal Button cmdCancel;
        internal GroupBox grpTIF;
        internal RadioButton optDAY;
        internal RadioButton optGTC;
        internal Label Label2;
        internal NumericUpDown nudQuantity;
        internal RadioButton optDate;
        internal DateTimePicker dtpOrder;
        internal RadioButton optShort;
        internal Button cmdAutoFill;
        internal ComboBox cboPriceLevels;
        internal TextBox txtLast;
        internal NumericUpDown nudAmount;
        internal Label Label4;
        internal GroupBox grpAccount;
        internal RadioButton optAmtrd;
        internal RadioButton optIB;
        internal GroupBox GroupBox1;
        internal GroupBox GroupBox2;
        internal RadioButton optIntra;
        internal RadioButton optDaily;
        internal AdjustableTimer tmrQuote;
        internal Label Label3;
        internal Label lblCost;
        internal CheckBox chkRealTime;
    }
}
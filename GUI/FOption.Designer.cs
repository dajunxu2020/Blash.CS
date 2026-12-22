using System.Diagnostics;
using System.Drawing;
using System.Windows.Forms;
using DBExt;

namespace Blash
{
    public partial class FOption : Form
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
            lvxCalls = new UI.ListViewEx();
            _lvxOption_Date = new ColumnHeader();
            _lvxOption_DatesExp = new ColumnHeader();
            _lvxOption_Strike = new ColumnHeader();
            _lvxOption_Ask = new ColumnHeader();
            _lvxOption_Bid = new ColumnHeader();
            _lvxOption_Price = new ColumnHeader();
            _lvxOption_OpenInt = new ColumnHeader();
            _lvxOption_Volume = new ColumnHeader();
            _lvxOption_Value = new ColumnHeader();
            _lvxOption_Cost = new ColumnHeader();
            _lvxOption_Ratio = new ColumnHeader();
            nudPrice = new NumericUpDown();
            cmdGetChains = new Button();
            cmdGetChains.Click += new EventHandler(cmdGetPrice_Click);
            cmdYahoo = new Button();
            cmdYahoo.Click += new EventHandler(cmdYahoo_Click);
            cmdClose = new Button();
            cmdClose.Click += new EventHandler(cmdClose_Click);
            Label1 = new Label();
            Label2 = new Label();
            txtSymbol = new TextBox();
            Label5 = new Label();
            cmdGet = new Button();
            cmdCalc = new Button();
            cmdCalc.Click += new EventHandler(cmdCalc_Click);
            Label6 = new Label();
            GroupBox1 = new GroupBox();
            nudExcludeValue = new NumericUpDown();
            chkExcludeValue = new CheckBox();
            chkExcludeValue.CheckedChanged += new EventHandler(chkExcludeValue_CheckedChanged);
            nudExcludeVolume = new NumericUpDown();
            chkExcludeVolume = new CheckBox();
            chkExcludeVolume.CheckedChanged += new EventHandler(chkExcludeVolume_CheckedChanged);
            nudExcludeOpenInt = new NumericUpDown();
            chkExcludeOpenInt = new CheckBox();
            chkExcludeOpenInt.CheckedChanged += new EventHandler(chkExcludeOpenInt_CheckedChanged);
            cboMaxStrikes = new ComboBox();
            cboMaxStrikes.SelectedIndexChanged += new EventHandler(cboMaxStrikes_SelectedIndexChanged);
            nudExcludeBid = new NumericUpDown();
            chkExcludeBid = new CheckBox();
            chkExcludeBid.CheckedChanged += new EventHandler(chkExclude_CheckedChanged);
            cboMinStrikes = new ComboBox();
            cboMinStrikes.SelectedIndexChanged += new EventHandler(cboMinStrikes_SelectedIndexChanged);
            Label8 = new Label();
            Label7 = new Label();
            cboMaxExpDates = new ComboBox();
            cboMaxExpDates.SelectedIndexChanged += new EventHandler(cboMaxExpDates_SelectedIndexChanged);
            cboMinExpDates = new ComboBox();
            cboMinExpDates.SelectedIndexChanged += new EventHandler(cboMinExpDates_SelectedIndexChanged);
            optCalls = new RadioButton();
            optCalls.CheckedChanged += new EventHandler(optCalls_CheckedChanged);
            optPuts = new RadioButton();
            optPuts.CheckedChanged += new EventHandler(optPuts_CheckedChanged);
            txtCount = new TextBox();
            cmdIV = new Button();
            cmdIV.Click += new EventHandler(cmdIV_Click);
            cboExpDate = new ComboBox();
            ((System.ComponentModel.ISupportInitialize)nudPrice).BeginInit();
            GroupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudExcludeValue).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudExcludeVolume).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudExcludeOpenInt).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudExcludeBid).BeginInit();
            SuspendLayout();
            // 
            // lvxCalls
            // 
            lvxCalls.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;

            lvxCalls.Columns.AddRange(new ColumnHeader[] { _lvxOption_Date, _lvxOption_DatesExp, _lvxOption_Strike, _lvxOption_Ask, _lvxOption_Bid, _lvxOption_Price, _lvxOption_OpenInt, _lvxOption_Volume, _lvxOption_Value, _lvxOption_Cost, _lvxOption_Ratio });
            lvxCalls.DefaultSortType = UI.ListViewExSortType.Automatic;
            lvxCalls.FullRowSelect = true;
            lvxCalls.GridLines = true;
            lvxCalls.Location = new Point(32, 170);
            lvxCalls.Margin = new Padding(4, 4, 4, 4);
            lvxCalls.Name = "lvxCalls";
            lvxCalls.Size = new Size(908, 441);
            lvxCalls.TabIndex = 8;
            lvxCalls.TooltipStyle = UI.ListViewExTooltipStyle.None;
            lvxCalls.UseCompatibleStateImageBehavior = false;
            // 
            // _lvxOption_Date
            // 
            _lvxOption_Date.Text = "ExpDate";
            _lvxOption_Date.Width = 90;
            // 
            // _lvxOption_DatesExp
            // 
            _lvxOption_DatesExp.Text = "Days";
            _lvxOption_DatesExp.TextAlign = HorizontalAlignment.Right;
            _lvxOption_DatesExp.Width = 50;
            // 
            // _lvxOption_Strike
            // 
            _lvxOption_Strike.Text = "Strike";
            _lvxOption_Strike.TextAlign = HorizontalAlignment.Right;
            // 
            // _lvxOption_Ask
            // 
            _lvxOption_Ask.Text = "Ask";
            _lvxOption_Ask.TextAlign = HorizontalAlignment.Right;
            _lvxOption_Ask.Width = 55;
            // 
            // _lvxOption_Bid
            // 
            _lvxOption_Bid.Text = "Bid";
            _lvxOption_Bid.TextAlign = HorizontalAlignment.Right;
            _lvxOption_Bid.Width = 55;
            // 
            // _lvxOption_Price
            // 
            _lvxOption_Price.Text = "Price";
            _lvxOption_Price.TextAlign = HorizontalAlignment.Right;
            _lvxOption_Price.Width = 55;
            // 
            // _lvxOption_OpenInt
            // 
            _lvxOption_OpenInt.Text = "OpenInt";
            _lvxOption_OpenInt.TextAlign = HorizontalAlignment.Right;
            // 
            // _lvxOption_Volume
            // 
            _lvxOption_Volume.Text = "Volume";
            _lvxOption_Volume.TextAlign = HorizontalAlignment.Right;
            // 
            // _lvxOption_Value
            // 
            _lvxOption_Value.Text = "Value";
            _lvxOption_Value.TextAlign = HorizontalAlignment.Right;
            // 
            // _lvxOption_Cost
            // 
            _lvxOption_Cost.Text = "Cost";
            _lvxOption_Cost.TextAlign = HorizontalAlignment.Right;
            _lvxOption_Cost.Width = 55;
            // 
            // _lvxOption_Ratio
            // 
            _lvxOption_Ratio.Text = "Ratio";
            _lvxOption_Ratio.TextAlign = HorizontalAlignment.Right;
            _lvxOption_Ratio.Width = 45;
            // 
            // nudPrice
            // 
            nudPrice.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            nudPrice.DecimalPlaces = 2;
            nudPrice.Increment = new decimal(new int[] { 1, 0, 0, 131072 });
            nudPrice.Location = new Point(117, 642);
            nudPrice.Margin = new Padding(4, 4, 4, 4);
            nudPrice.Maximum = new decimal(new int[] { 20000, 0, 0, 0 });
            nudPrice.Name = "nudPrice";
            nudPrice.Size = new Size(87, 22);
            nudPrice.TabIndex = 10;
            nudPrice.TextAlign = HorizontalAlignment.Right;
            // 
            // cmdGetChains
            // 
            cmdGetChains.Location = new Point(233, 78);
            cmdGetChains.Margin = new Padding(4, 4, 4, 4);
            cmdGetChains.Name = "cmdGetChains";
            cmdGetChains.Size = new Size(140, 30);
            cmdGetChains.TabIndex = 11;
            cmdGetChains.Text = "Get Chains";
            cmdGetChains.UseVisualStyleBackColor = true;
            // 
            // cmdYahoo
            // 
            cmdYahoo.Location = new Point(32, 78);
            cmdYahoo.Margin = new Padding(4, 4, 4, 4);
            cmdYahoo.Name = "cmdYahoo";
            cmdYahoo.Size = new Size(113, 30);
            cmdYahoo.TabIndex = 12;
            cmdYahoo.Text = "Yahoo";
            cmdYahoo.UseVisualStyleBackColor = true;
            // 
            // cmdClose
            // 
            cmdClose.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            cmdClose.Location = new Point(841, 642);
            cmdClose.Margin = new Padding(4, 4, 4, 4);
            cmdClose.Name = "cmdClose";
            cmdClose.Size = new Size(100, 31);
            cmdClose.TabIndex = 13;
            cmdClose.Text = "Close";
            cmdClose.UseVisualStyleBackColor = true;
            // 
            // Label1
            // 
            Label1.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            Label1.AutoSize = true;
            Label1.Location = new Point(35, 646);
            Label1.Margin = new Padding(4, 0, 4, 0);
            Label1.Name = "Label1";
            Label1.Size = new Size(73, 17);
            Label1.TabIndex = 15;
            Label1.Text = "Spot Price";
            // 
            // Label2
            // 
            Label2.AutoSize = true;
            Label2.Location = new Point(29, 26);
            Label2.Margin = new Padding(4, 0, 4, 0);
            Label2.Name = "Label2";
            Label2.Size = new Size(70, 17);
            Label2.TabIndex = 16;
            Label2.Text = "Min Strike";
            // 
            // txtSymbol
            // 
            txtSymbol.BorderStyle = BorderStyle.FixedSingle;
            txtSymbol.Location = new Point(32, 33);
            txtSymbol.Margin = new Padding(4, 4, 4, 4);
            txtSymbol.Name = "txtSymbol";
            txtSymbol.Size = new Size(113, 22);
            txtSymbol.TabIndex = 20;
            txtSymbol.TextAlign = HorizontalAlignment.Center;
            // 
            // Label5
            // 
            Label5.AutoSize = true;
            Label5.Location = new Point(157, 38);
            Label5.Margin = new Padding(4, 0, 4, 0);
            Label5.Name = "Label5";
            Label5.Size = new Size(65, 17);
            Label5.TabIndex = 23;
            Label5.Text = "Exp Date";
            // 
            // cmdGet
            // 
            cmdGet.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            cmdGet.Location = new Point(216, 639);
            cmdGet.Margin = new Padding(4, 4, 4, 4);
            cmdGet.Name = "cmdGet";
            cmdGet.Size = new Size(60, 30);
            cmdGet.TabIndex = 25;
            cmdGet.Text = "Get";
            cmdGet.UseVisualStyleBackColor = true;
            // 
            // cmdCalc
            // 
            cmdCalc.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            cmdCalc.Location = new Point(432, 642);
            cmdCalc.Margin = new Padding(4, 4, 4, 4);
            cmdCalc.Name = "cmdCalc";
            cmdCalc.Size = new Size(100, 30);
            cmdCalc.TabIndex = 26;
            cmdCalc.Text = "Calculate";
            cmdCalc.UseVisualStyleBackColor = true;
            // 
            // Label6
            // 
            Label6.AutoSize = true;
            Label6.Location = new Point(29, 55);
            Label6.Margin = new Padding(4, 0, 4, 0);
            Label6.Name = "Label6";
            Label6.Size = new Size(73, 17);
            Label6.TabIndex = 28;
            Label6.Text = "Max Strike";
            // 
            // GroupBox1
            // 
            GroupBox1.Controls.Add(nudExcludeValue);
            GroupBox1.Controls.Add(chkExcludeValue);
            GroupBox1.Controls.Add(nudExcludeVolume);
            GroupBox1.Controls.Add(chkExcludeVolume);
            GroupBox1.Controls.Add(nudExcludeOpenInt);
            GroupBox1.Controls.Add(chkExcludeOpenInt);
            GroupBox1.Controls.Add(cboMaxStrikes);
            GroupBox1.Controls.Add(nudExcludeBid);
            GroupBox1.Controls.Add(chkExcludeBid);
            GroupBox1.Controls.Add(cboMinStrikes);
            GroupBox1.Controls.Add(Label8);
            GroupBox1.Controls.Add(Label7);
            GroupBox1.Controls.Add(cboMaxExpDates);
            GroupBox1.Controls.Add(cboMinExpDates);
            GroupBox1.Controls.Add(Label6);
            GroupBox1.Controls.Add(Label2);
            GroupBox1.Location = new Point(399, 10);
            GroupBox1.Margin = new Padding(4, 4, 4, 4);
            GroupBox1.Name = "GroupBox1";
            GroupBox1.Padding = new Padding(4, 4, 4, 4);
            GroupBox1.Size = new Size(543, 145);
            GroupBox1.TabIndex = 30;
            GroupBox1.TabStop = false;
            GroupBox1.Text = "Selection";
            // 
            // nudExcludeValue
            // 
            nudExcludeValue.DecimalPlaces = 2;
            nudExcludeValue.Increment = new decimal(new int[] { 1, 0, 0, 131072 });
            nudExcludeValue.Location = new Point(453, 116);
            nudExcludeValue.Margin = new Padding(4, 4, 4, 4);
            nudExcludeValue.Maximum = new decimal(new int[] { 20000, 0, 0, 0 });
            nudExcludeValue.Name = "nudExcludeValue";
            nudExcludeValue.Size = new Size(67, 22);
            nudExcludeValue.TabIndex = 41;
            nudExcludeValue.TextAlign = HorizontalAlignment.Right;
            nudExcludeValue.Value = new decimal(new int[] { 1, 0, 0, 65536 });
            // 
            // chkExcludeValue
            // 
            chkExcludeValue.AutoSize = true;
            chkExcludeValue.Location = new Point(292, 117);
            chkExcludeValue.Margin = new Padding(4, 4, 4, 4);
            chkExcludeValue.Name = "chkExcludeValue";
            chkExcludeValue.Size = new Size(139, 21);
            chkExcludeValue.TabIndex = 40;
            chkExcludeValue.Text = "Exclude Value <=";
            chkExcludeValue.UseVisualStyleBackColor = true;
            // 
            // nudExcludeVolume
            // 
            nudExcludeVolume.Increment = new decimal(new int[] { 5, 0, 0, 0 });
            nudExcludeVolume.Location = new Point(451, 85);
            nudExcludeVolume.Margin = new Padding(4, 4, 4, 4);
            nudExcludeVolume.Maximum = new decimal(new int[] { 20000, 0, 0, 0 });
            nudExcludeVolume.Name = "nudExcludeVolume";
            nudExcludeVolume.Size = new Size(69, 22);
            nudExcludeVolume.TabIndex = 39;
            nudExcludeVolume.TextAlign = HorizontalAlignment.Right;
            nudExcludeVolume.Value = new decimal(new int[] { 5, 0, 0, 0 });
            // 
            // chkExcludeVolume
            // 
            chkExcludeVolume.AutoSize = true;
            chkExcludeVolume.Location = new Point(292, 86);
            chkExcludeVolume.Margin = new Padding(4, 4, 4, 4);
            chkExcludeVolume.Name = "chkExcludeVolume";
            chkExcludeVolume.Size = new Size(150, 21);
            chkExcludeVolume.TabIndex = 38;
            chkExcludeVolume.Text = "Exclude Volume <=";
            chkExcludeVolume.UseVisualStyleBackColor = true;
            // 
            // nudExcludeOpenInt
            // 
            nudExcludeOpenInt.Increment = new decimal(new int[] { 10, 0, 0, 0 });
            nudExcludeOpenInt.Location = new Point(195, 82);
            nudExcludeOpenInt.Margin = new Padding(4, 4, 4, 4);
            nudExcludeOpenInt.Maximum = new decimal(new int[] { 20000, 0, 0, 0 });
            nudExcludeOpenInt.Name = "nudExcludeOpenInt";
            nudExcludeOpenInt.Size = new Size(68, 22);
            nudExcludeOpenInt.TabIndex = 37;
            nudExcludeOpenInt.TextAlign = HorizontalAlignment.Right;
            nudExcludeOpenInt.Value = new decimal(new int[] { 10, 0, 0, 0 });
            // 
            // chkExcludeOpenInt
            // 
            chkExcludeOpenInt.AutoSize = true;
            chkExcludeOpenInt.Location = new Point(35, 84);
            chkExcludeOpenInt.Margin = new Padding(4, 4, 4, 4);
            chkExcludeOpenInt.Name = "chkExcludeOpenInt";
            chkExcludeOpenInt.Size = new Size(153, 21);
            chkExcludeOpenInt.TabIndex = 36;
            chkExcludeOpenInt.Text = "Exclude OpenInt <=";
            chkExcludeOpenInt.UseVisualStyleBackColor = true;
            // 
            // cboMaxStrikes
            // 
            cboMaxStrikes.DropDownStyle = ComboBoxStyle.DropDownList;
            cboMaxStrikes.FormattingEnabled = true;
            cboMaxStrikes.Location = new Point(125, 49);
            cboMaxStrikes.Margin = new Padding(4, 4, 4, 4);
            cboMaxStrikes.Name = "cboMaxStrikes";
            cboMaxStrikes.Size = new Size(107, 24);
            cboMaxStrikes.TabIndex = 35;
            // 
            // nudExcludeBid
            // 
            nudExcludeBid.DecimalPlaces = 2;
            nudExcludeBid.Increment = new decimal(new int[] { 1, 0, 0, 131072 });
            nudExcludeBid.Location = new Point(196, 114);
            nudExcludeBid.Margin = new Padding(4, 4, 4, 4);
            nudExcludeBid.Maximum = new decimal(new int[] { 20000, 0, 0, 0 });
            nudExcludeBid.Name = "nudExcludeBid";
            nudExcludeBid.Size = new Size(67, 22);
            nudExcludeBid.TabIndex = 35;
            nudExcludeBid.TextAlign = HorizontalAlignment.Right;
            // 
            // chkExcludeBid
            // 
            chkExcludeBid.AutoSize = true;
            chkExcludeBid.Location = new Point(35, 116);
            chkExcludeBid.Margin = new Padding(4, 4, 4, 4);
            chkExcludeBid.Name = "chkExcludeBid";
            chkExcludeBid.Size = new Size(147, 21);
            chkExcludeBid.TabIndex = 34;
            chkExcludeBid.Text = "Exclude NullBid <=";
            chkExcludeBid.UseVisualStyleBackColor = true;
            // 
            // cboMinStrikes
            // 
            cboMinStrikes.DropDownStyle = ComboBoxStyle.DropDownList;
            cboMinStrikes.FormattingEnabled = true;
            cboMinStrikes.Location = new Point(125, 16);
            cboMinStrikes.Margin = new Padding(4, 4, 4, 4);
            cboMinStrikes.Name = "cboMinStrikes";
            cboMinStrikes.Size = new Size(107, 24);
            cboMinStrikes.TabIndex = 34;
            // 
            // Label8
            // 
            Label8.AutoSize = true;
            Label8.Location = new Point(292, 55);
            Label8.Margin = new Padding(4, 0, 4, 0);
            Label8.Name = "Label8";
            Label8.Size = new Size(90, 17);
            Label8.TabIndex = 33;
            Label8.Text = "Max ExpDate";
            // 
            // Label7
            // 
            Label7.AutoSize = true;
            Label7.Location = new Point(292, 22);
            Label7.Margin = new Padding(4, 0, 4, 0);
            Label7.Name = "Label7";
            Label7.Size = new Size(87, 17);
            Label7.TabIndex = 32;
            Label7.Text = "Min ExpDate";
            // 
            // cboMaxExpDates
            // 
            cboMaxExpDates.DropDownStyle = ComboBoxStyle.DropDownList;
            cboMaxExpDates.FormattingEnabled = true;
            cboMaxExpDates.Location = new Point(391, 52);
            cboMaxExpDates.Margin = new Padding(4, 4, 4, 4);
            cboMaxExpDates.Name = "cboMaxExpDates";
            cboMaxExpDates.Size = new Size(128, 24);
            cboMaxExpDates.TabIndex = 31;
            // 
            // cboMinExpDates
            // 
            cboMinExpDates.DropDownStyle = ComboBoxStyle.DropDownList;
            cboMinExpDates.FormattingEnabled = true;
            cboMinExpDates.Location = new Point(391, 18);
            cboMinExpDates.Margin = new Padding(4, 4, 4, 4);
            cboMinExpDates.Name = "cboMinExpDates";
            cboMinExpDates.Size = new Size(128, 24);
            cboMinExpDates.TabIndex = 30;
            // 
            // optCalls
            // 
            optCalls.AutoSize = true;
            optCalls.Checked = true;
            optCalls.Location = new Point(32, 130);
            optCalls.Margin = new Padding(4, 4, 4, 4);
            optCalls.Name = "optCalls";
            optCalls.Size = new Size(59, 21);
            optCalls.TabIndex = 31;
            optCalls.TabStop = true;
            optCalls.Text = "Calls";
            optCalls.UseVisualStyleBackColor = true;
            // 
            // optPuts
            // 
            optPuts.AutoSize = true;
            optPuts.Location = new Point(117, 130);
            optPuts.Margin = new Padding(4, 4, 4, 4);
            optPuts.Name = "optPuts";
            optPuts.Size = new Size(57, 21);
            optPuts.TabIndex = 32;
            optPuts.Text = "Puts";
            optPuts.UseVisualStyleBackColor = true;
            // 
            // txtCount
            // 
            txtCount.BorderStyle = BorderStyle.FixedSingle;
            txtCount.Location = new Point(233, 130);
            txtCount.Margin = new Padding(4, 4, 4, 4);
            txtCount.Name = "txtCount";
            txtCount.Size = new Size(113, 22);
            txtCount.TabIndex = 33;
            txtCount.TextAlign = HorizontalAlignment.Center;
            // 
            // cmdIV
            // 
            cmdIV.Location = new Point(700, 644);
            cmdIV.Margin = new Padding(4, 4, 4, 4);
            cmdIV.Name = "cmdIV";
            cmdIV.Size = new Size(113, 30);
            cmdIV.TabIndex = 36;
            cmdIV.Text = "IV";
            cmdIV.UseVisualStyleBackColor = true;
            // 
            // cboExpDate
            // 
            cboExpDate.DropDownStyle = ComboBoxStyle.DropDownList;
            cboExpDate.FormattingEnabled = true;
            cboExpDate.Location = new Point(233, 32);
            cboExpDate.Margin = new Padding(4);
            cboExpDate.Name = "cboExpDate";
            cboExpDate.Size = new Size(140, 24);
            cboExpDate.TabIndex = 37;
            // 
            // FOption
            // 
            AutoScaleDimensions = new SizeF(8.0f, 16.0f);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(965, 688);
            Controls.Add(cboExpDate);
            Controls.Add(cmdIV);
            Controls.Add(txtCount);
            Controls.Add(optPuts);
            Controls.Add(optCalls);
            Controls.Add(GroupBox1);
            Controls.Add(cmdCalc);
            Controls.Add(cmdGet);
            Controls.Add(Label5);
            Controls.Add(txtSymbol);
            Controls.Add(Label1);
            Controls.Add(cmdClose);
            Controls.Add(cmdYahoo);
            Controls.Add(cmdGetChains);
            Controls.Add(nudPrice);
            Controls.Add(lvxCalls);
            Margin = new Padding(4, 4, 4, 4);
            Name = "FOption";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Option Chain";
            ((System.ComponentModel.ISupportInitialize)nudPrice).EndInit();
            GroupBox1.ResumeLayout(false);
            GroupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudExcludeValue).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudExcludeVolume).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudExcludeOpenInt).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudExcludeBid).EndInit();
            Load += new EventHandler(FOption_Load);
            ResumeLayout(false);
            PerformLayout();

        }
        internal UI.ListViewEx lvxCalls;
        internal ColumnHeader _lvxOption_Date;
        internal ColumnHeader _lvxOption_DatesExp;
        internal ColumnHeader _lvxOption_Price;
        internal ColumnHeader _lvxOption_Cost;
        internal NumericUpDown nudPrice;
        internal Button cmdGetChains;
        internal Button cmdYahoo;
        internal Button cmdClose;
        internal Label Label1;
        internal Label Label2;
        internal ColumnHeader _lvxOption_Strike;
        internal TextBox txtSymbol;
        internal Label Label5;
        internal ColumnHeader _lvxOption_Ask;
        internal ColumnHeader _lvxOption_Bid;
        internal ColumnHeader _lvxOption_Value;
        internal ColumnHeader _lvxOption_Volume;
        internal ColumnHeader _lvxOption_OpenInt;
        internal Button cmdGet;
        internal Button cmdCalc;
        internal Label Label6;
        internal GroupBox GroupBox1;
        internal ComboBox cboMaxStrikes;
        internal ComboBox cboMinStrikes;
        internal Label Label8;
        internal Label Label7;
        internal ComboBox cboMaxExpDates;
        internal ComboBox cboMinExpDates;
        internal RadioButton optCalls;
        internal RadioButton optPuts;
        internal TextBox txtCount;
        internal CheckBox chkExcludeBid;
        internal NumericUpDown nudExcludeBid;
        internal ColumnHeader _lvxOption_Ratio;
        internal Button cmdIV;
        internal NumericUpDown nudExcludeVolume;
        internal CheckBox chkExcludeVolume;
        internal NumericUpDown nudExcludeOpenInt;
        internal CheckBox chkExcludeOpenInt;
        internal NumericUpDown nudExcludeValue;
        internal CheckBox chkExcludeValue;
        internal ComboBox cboExpDate;
    }
}
using System;
using System.Diagnostics;
using System.Drawing;
using System.Windows.Forms;
using Stock;
using UI;

namespace Blash
{
    internal partial class FData
    {
        #region Windows Form Designer generated code 
        [DebuggerNonUserCode()]
        public FData() : base()
        {
            InitializeComponent();
            MdiParent = MBlash.g_BlashWin;
            MBlash.g_BlashWin.Show();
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
        public TextBox txtWap;
        public Button cmdFixSpike;
        public Button cmdDelete;
        public CheckBox chkVol;
        public TextBox txtTop;
        public Button cmdApplyRatio;
        public TextBox txtBot;
        public Button cmdUpdate;
        public TextBox txtHigh;
        public TextBox txtLow;
        public TextBox txtOpen;
        public TextBox txtLast;
        public TextBox txtVol;
        public Button cmdAdd;
        public Label Label1;
        public Label Line1;
        public Label _lblDateTime_3;
        public Label Label5;
        public Label Label4;
        public Label _Label3_2;
        public Label Label6;
        public Label Label7;
        public GroupBox fraEdit;
        public RadioButton _optDataType_1;
        public RadioButton _optDataType_0;
        public XDateRange xdrRange;
        public ColumnHeader _lvwData_ColumnHeader_1;
        public ColumnHeader _lvwData_ColumnHeader_2;
        public ColumnHeader _lvwData_ColumnHeader_3;
        public ColumnHeader _lvwData_ColumnHeader_4;
        public ColumnHeader _lvwData_ColumnHeader_5;
        public ColumnHeader _lvwData_ColumnHeader_6;
        public ColumnHeader _lvwData_ColumnHeader_7;
        public ListViewEx lvwData;
        // NOTE: The following procedure is required by the Windows Form Designer
        // It can be modified using the Windows Form Designer.
        // Do not modify it using the code editor.
        [DebuggerStepThrough()]
        private void InitializeComponent()
        {
            var resources = new System.ComponentModel.ComponentResourceManager(typeof(FData));
            fraEdit = new GroupBox();
            cmdCalcWap = new Button();
            cmdCalcWap.Click += new EventHandler(cmdCalcWap_Click);
            cmdFindGap = new Button();
            cmdFindGap.Click += new EventHandler(cmdFindGap_Click);
            cmdFindSpike = new Button();
            cmdFindSpike.Click += new EventHandler(cmdFindSpike_Click);
            cmdGetData = new Button();
            cmdGetData.Click += new EventHandler(cmdGetData_Click);
            dtpDate = new DateTimePicker();
            txtWap = new TextBox();
            cmdFixSpike = new Button();
            cmdFixSpike.Click += new EventHandler(cmdFixSpike_Click);
            cmdDelete = new Button();
            cmdDelete.Click += new EventHandler(cmdDelete_Click);
            chkVol = new CheckBox();
            txtTop = new TextBox();
            cmdApplyRatio = new Button();
            cmdApplyRatio.Click += new EventHandler(cmdApplyRatio_Click);
            txtBot = new TextBox();
            cmdUpdate = new Button();
            cmdUpdate.Click += new EventHandler(cmdUpdate_Click);
            txtHigh = new TextBox();
            txtLow = new TextBox();
            txtOpen = new TextBox();
            txtLast = new TextBox();
            txtVol = new TextBox();
            cmdAdd = new Button();
            cmdAdd.Click += new EventHandler(cmdAdd_Click);
            Label1 = new Label();
            Line1 = new Label();
            _lblDateTime_3 = new Label();
            Label5 = new Label();
            Label4 = new Label();
            _Label3_2 = new Label();
            Label6 = new Label();
            Label7 = new Label();
            _optDataType_1 = new RadioButton();
            _optDataType_1.CheckedChanged += new EventHandler(optDataType_CheckedChanged);
            _optDataType_0 = new RadioButton();
            _optDataType_0.CheckedChanged += new EventHandler(optDataType_CheckedChanged);
            xdrRange = new UI.XDateRange();
            xdrRange.Change += xdrRange_Change;
            lvwData = new UI.ListViewEx();
            lvwData.ItemActivate += lvwData_ItemActivate;
            _lvwData_ColumnHeader_1 = new ColumnHeader();
            _lvwData_ColumnHeader_2 = new ColumnHeader();
            _lvwData_ColumnHeader_3 = new ColumnHeader();
            _lvwData_ColumnHeader_4 = new ColumnHeader();
            _lvwData_ColumnHeader_5 = new ColumnHeader();
            _lvwData_ColumnHeader_6 = new ColumnHeader();
            _lvwData_ColumnHeader_7 = new ColumnHeader();
            ofDialog = new OpenFileDialog();
            cmdLoad = new Button();
            cmdLoad.Click += new EventHandler(cmdLoad_Click);
            cmdSave = new Button();
            cmdSave.Click += new EventHandler(cmdSave_Click);
            cboDPs = new ComboBox();
            cboDSs = new ComboBox();
            Label2 = new Label();
            Label3 = new Label();
            chkZeroVol = new CheckBox();
            GroupBox1 = new GroupBox();
            nudNew = new NumericUpDown();
            nudNew.ValueChanged += new EventHandler(nudNew_ValueChanged);
            nudOld = new NumericUpDown();
            nudOld.ValueChanged += new EventHandler(nudOld_ValueChanged);
            Label14 = new Label();
            lblVN = new Label();
            lblVO = new Label();
            Label11 = new Label();
            lblPN = new Label();
            lblPO = new Label();
            Label10 = new Label();
            chkPrice = new CheckBox();
            chkPrice.CheckedChanged += new EventHandler(chkPrice_CheckedChanged);
            dtpBatchDate = new DateTimePicker();
            Label9 = new Label();
            Label8 = new Label();
            chkBatchVol = new CheckBox();
            chkBatchVol.CheckedChanged += new EventHandler(chkBatchVol_CheckedChanged);
            cmdApplyRatioBatch = new Button();
            cmdApplyRatioBatch.Click += new EventHandler(cmdApplyRatioBatch_Click);
            lblVolTotal = new Label();
            txtVolTotal = new TextBox();
            lblCount = new Label();
            fraEdit.SuspendLayout();
            GroupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudNew).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudOld).BeginInit();
            SuspendLayout();
            // 
            // fraEdit
            // 
            fraEdit.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            fraEdit.BackColor = SystemColors.Control;
            fraEdit.Controls.Add(cmdCalcWap);
            fraEdit.Controls.Add(cmdFindGap);
            fraEdit.Controls.Add(cmdFindSpike);
            fraEdit.Controls.Add(cmdGetData);
            fraEdit.Controls.Add(dtpDate);
            fraEdit.Controls.Add(txtWap);
            fraEdit.Controls.Add(cmdFixSpike);
            fraEdit.Controls.Add(cmdDelete);
            fraEdit.Controls.Add(chkVol);
            fraEdit.Controls.Add(txtTop);
            fraEdit.Controls.Add(cmdApplyRatio);
            fraEdit.Controls.Add(txtBot);
            fraEdit.Controls.Add(cmdUpdate);
            fraEdit.Controls.Add(txtHigh);
            fraEdit.Controls.Add(txtLow);
            fraEdit.Controls.Add(txtOpen);
            fraEdit.Controls.Add(txtLast);
            fraEdit.Controls.Add(txtVol);
            fraEdit.Controls.Add(cmdAdd);
            fraEdit.Controls.Add(Label1);
            fraEdit.Controls.Add(Line1);
            fraEdit.Controls.Add(_lblDateTime_3);
            fraEdit.Controls.Add(Label5);
            fraEdit.Controls.Add(Label4);
            fraEdit.Controls.Add(_Label3_2);
            fraEdit.Controls.Add(Label6);
            fraEdit.Controls.Add(Label7);
            fraEdit.ForeColor = SystemColors.ControlText;
            fraEdit.Location = new Point(16, 447);
            fraEdit.Name = "fraEdit";
            fraEdit.RightToLeft = RightToLeft.No;
            fraEdit.Size = new Size(466, 137);
            fraEdit.TabIndex = 7;
            fraEdit.TabStop = false;
            fraEdit.Text = "Edit Quote";
            // 
            // cmdCalcWap
            // 
            cmdCalcWap.BackColor = SystemColors.Control;
            cmdCalcWap.Cursor = Cursors.Default;
            cmdCalcWap.ForeColor = SystemColors.ControlText;
            cmdCalcWap.Location = new Point(315, 65);
            cmdCalcWap.Name = "cmdCalcWap";
            cmdCalcWap.RightToLeft = RightToLeft.No;
            cmdCalcWap.Size = new Size(63, 21);
            cmdCalcWap.TabIndex = 39;
            cmdCalcWap.Text = "Calc Wap";
            cmdCalcWap.UseVisualStyleBackColor = false;
            // 
            // cmdFindGap
            // 
            cmdFindGap.BackColor = SystemColors.Control;
            cmdFindGap.Cursor = Cursors.Default;
            cmdFindGap.ForeColor = SystemColors.ControlText;
            cmdFindGap.Location = new Point(105, 104);
            cmdFindGap.Name = "cmdFindGap";
            cmdFindGap.RightToLeft = RightToLeft.No;
            cmdFindGap.Size = new Size(72, 25);
            cmdFindGap.TabIndex = 38;
            cmdFindGap.Text = "Find Gap";
            cmdFindGap.UseVisualStyleBackColor = false;
            // 
            // cmdFindSpike
            // 
            cmdFindSpike.BackColor = SystemColors.Control;
            cmdFindSpike.Cursor = Cursors.Default;
            cmdFindSpike.Enabled = false;
            cmdFindSpike.ForeColor = SystemColors.ControlText;
            cmdFindSpike.Location = new Point(8, 104);
            cmdFindSpike.Name = "cmdFindSpike";
            cmdFindSpike.RightToLeft = RightToLeft.No;
            cmdFindSpike.Size = new Size(72, 25);
            cmdFindSpike.TabIndex = 37;
            cmdFindSpike.Text = "Find Spike";
            cmdFindSpike.UseVisualStyleBackColor = false;
            // 
            // cmdGetData
            // 
            cmdGetData.BackColor = SystemColors.Control;
            cmdGetData.Cursor = Cursors.Default;
            cmdGetData.ForeColor = SystemColors.ControlText;
            cmdGetData.Location = new Point(8, 64);
            cmdGetData.Name = "cmdGetData";
            cmdGetData.RightToLeft = RightToLeft.No;
            cmdGetData.Size = new Size(65, 21);
            cmdGetData.TabIndex = 36;
            cmdGetData.Text = "Get Quote";
            cmdGetData.UseVisualStyleBackColor = false;
            // 
            // dtpDate
            // 
            dtpDate.CustomFormat = "MM/dd/yyyy hh:mm";
            dtpDate.Format = DateTimePickerFormat.Custom;
            dtpDate.Location = new Point(8, 38);
            dtpDate.Name = "dtpDate";
            dtpDate.Size = new Size(117, 20);
            dtpDate.TabIndex = 35;
            // 
            // txtWap
            // 
            txtWap.AcceptsReturn = true;
            txtWap.BackColor = SystemColors.Window;
            txtWap.Cursor = Cursors.IBeam;
            txtWap.ForeColor = SystemColors.WindowText;
            txtWap.Location = new Point(336, 36);
            txtWap.MaxLength = 0;
            txtWap.Name = "txtWap";
            txtWap.RightToLeft = RightToLeft.No;
            txtWap.Size = new Size(45, 20);
            txtWap.TabIndex = 32;
            txtWap.TextAlign = HorizontalAlignment.Right;
            // 
            // cmdFixSpike
            // 
            cmdFixSpike.BackColor = SystemColors.Control;
            cmdFixSpike.Cursor = Cursors.Default;
            cmdFixSpike.Enabled = false;
            cmdFixSpike.ForeColor = SystemColors.ControlText;
            cmdFixSpike.Location = new Point(387, 64);
            cmdFixSpike.Name = "cmdFixSpike";
            cmdFixSpike.RightToLeft = RightToLeft.No;
            cmdFixSpike.Size = new Size(68, 21);
            cmdFixSpike.TabIndex = 28;
            cmdFixSpike.Text = "Fix Spike";
            cmdFixSpike.UseVisualStyleBackColor = false;
            // 
            // cmdDelete
            // 
            cmdDelete.BackColor = SystemColors.Control;
            cmdDelete.Cursor = Cursors.Default;
            cmdDelete.Enabled = false;
            cmdDelete.ForeColor = SystemColors.ControlText;
            cmdDelete.Location = new Point(203, 104);
            cmdDelete.Name = "cmdDelete";
            cmdDelete.RightToLeft = RightToLeft.No;
            cmdDelete.Size = new Size(72, 25);
            cmdDelete.TabIndex = 27;
            cmdDelete.Text = "Delete";
            cmdDelete.UseVisualStyleBackColor = false;
            // 
            // chkVol
            // 
            chkVol.AutoSize = true;
            chkVol.BackColor = SystemColors.Control;
            chkVol.Checked = true;
            chkVol.CheckState = CheckState.Checked;
            chkVol.Cursor = Cursors.Default;
            chkVol.ForeColor = SystemColors.ControlText;
            chkVol.Location = new Point(212, 67);
            chkVol.Name = "chkVol";
            chkVol.RightToLeft = RightToLeft.No;
            chkVol.Size = new Size(67, 17);
            chkVol.TabIndex = 26;
            chkVol.Text = "Incl. Vol.";
            chkVol.UseVisualStyleBackColor = false;
            // 
            // txtTop
            // 
            txtTop.AcceptsReturn = true;
            txtTop.BackColor = SystemColors.Window;
            txtTop.Cursor = Cursors.IBeam;
            txtTop.ForeColor = SystemColors.WindowText;
            txtTop.Location = new Point(161, 66);
            txtTop.MaxLength = 0;
            txtTop.Name = "txtTop";
            txtTop.RightToLeft = RightToLeft.No;
            txtTop.Size = new Size(16, 20);
            txtTop.TabIndex = 24;
            txtTop.Text = "1";
            // 
            // cmdApplyRatio
            // 
            cmdApplyRatio.BackColor = SystemColors.Control;
            cmdApplyRatio.Cursor = Cursors.Default;
            cmdApplyRatio.ForeColor = SystemColors.ControlText;
            cmdApplyRatio.Location = new Point(89, 64);
            cmdApplyRatio.Name = "cmdApplyRatio";
            cmdApplyRatio.RightToLeft = RightToLeft.No;
            cmdApplyRatio.Size = new Size(68, 21);
            cmdApplyRatio.TabIndex = 23;
            cmdApplyRatio.Text = "Appy Ratio";
            cmdApplyRatio.UseVisualStyleBackColor = false;
            // 
            // txtBot
            // 
            txtBot.AcceptsReturn = true;
            txtBot.BackColor = SystemColors.Window;
            txtBot.Cursor = Cursors.IBeam;
            txtBot.ForeColor = SystemColors.WindowText;
            txtBot.Location = new Point(185, 66);
            txtBot.MaxLength = 0;
            txtBot.Name = "txtBot";
            txtBot.RightToLeft = RightToLeft.No;
            txtBot.Size = new Size(16, 20);
            txtBot.TabIndex = 22;
            txtBot.Text = "1";
            // 
            // cmdUpdate
            // 
            cmdUpdate.BackColor = SystemColors.Control;
            cmdUpdate.Cursor = Cursors.Default;
            cmdUpdate.ForeColor = SystemColors.ControlText;
            cmdUpdate.Location = new Point(384, 104);
            cmdUpdate.Name = "cmdUpdate";
            cmdUpdate.RightToLeft = RightToLeft.No;
            cmdUpdate.Size = new Size(72, 25);
            cmdUpdate.TabIndex = 14;
            cmdUpdate.Text = "Update";
            cmdUpdate.UseVisualStyleBackColor = false;
            // 
            // txtHigh
            // 
            txtHigh.AcceptsReturn = true;
            txtHigh.BackColor = SystemColors.Window;
            txtHigh.Cursor = Cursors.IBeam;
            txtHigh.ForeColor = SystemColors.WindowText;
            txtHigh.Location = new Point(183, 36);
            txtHigh.MaxLength = 0;
            txtHigh.Name = "txtHigh";
            txtHigh.RightToLeft = RightToLeft.No;
            txtHigh.Size = new Size(45, 20);
            txtHigh.TabIndex = 13;
            txtHigh.TextAlign = HorizontalAlignment.Right;
            // 
            // txtLow
            // 
            txtLow.AcceptsReturn = true;
            txtLow.BackColor = SystemColors.Window;
            txtLow.Cursor = Cursors.IBeam;
            txtLow.ForeColor = SystemColors.WindowText;
            txtLow.Location = new Point(234, 36);
            txtLow.MaxLength = 0;
            txtLow.Name = "txtLow";
            txtLow.RightToLeft = RightToLeft.No;
            txtLow.Size = new Size(45, 20);
            txtLow.TabIndex = 12;
            txtLow.TextAlign = HorizontalAlignment.Right;
            // 
            // txtOpen
            // 
            txtOpen.AcceptsReturn = true;
            txtOpen.BackColor = SystemColors.Window;
            txtOpen.Cursor = Cursors.IBeam;
            txtOpen.ForeColor = SystemColors.WindowText;
            txtOpen.Location = new Point(132, 36);
            txtOpen.MaxLength = 0;
            txtOpen.Name = "txtOpen";
            txtOpen.RightToLeft = RightToLeft.No;
            txtOpen.Size = new Size(45, 20);
            txtOpen.TabIndex = 11;
            txtOpen.TextAlign = HorizontalAlignment.Right;
            // 
            // txtLast
            // 
            txtLast.AcceptsReturn = true;
            txtLast.BackColor = SystemColors.Window;
            txtLast.Cursor = Cursors.IBeam;
            txtLast.ForeColor = SystemColors.WindowText;
            txtLast.Location = new Point(285, 36);
            txtLast.MaxLength = 0;
            txtLast.Name = "txtLast";
            txtLast.RightToLeft = RightToLeft.No;
            txtLast.Size = new Size(45, 20);
            txtLast.TabIndex = 10;
            txtLast.TextAlign = HorizontalAlignment.Right;
            // 
            // txtVol
            // 
            txtVol.AcceptsReturn = true;
            txtVol.BackColor = SystemColors.Window;
            txtVol.Cursor = Cursors.IBeam;
            txtVol.ForeColor = SystemColors.WindowText;
            txtVol.Location = new Point(392, 36);
            txtVol.MaxLength = 0;
            txtVol.Name = "txtVol";
            txtVol.RightToLeft = RightToLeft.No;
            txtVol.Size = new Size(55, 20);
            txtVol.TabIndex = 9;
            txtVol.TextAlign = HorizontalAlignment.Right;
            // 
            // cmdAdd
            // 
            cmdAdd.BackColor = SystemColors.Control;
            cmdAdd.Cursor = Cursors.Default;
            cmdAdd.ForeColor = SystemColors.ControlText;
            cmdAdd.Location = new Point(294, 104);
            cmdAdd.Name = "cmdAdd";
            cmdAdd.RightToLeft = RightToLeft.No;
            cmdAdd.Size = new Size(72, 25);
            cmdAdd.TabIndex = 8;
            cmdAdd.Text = "Add";
            cmdAdd.UseVisualStyleBackColor = false;
            // 
            // Label1
            // 
            Label1.BackColor = SystemColors.Control;
            Label1.Cursor = Cursors.Default;
            Label1.ForeColor = SystemColors.ControlText;
            Label1.Location = new Point(345, 20);
            Label1.Name = "Label1";
            Label1.RightToLeft = RightToLeft.No;
            Label1.Size = new Size(33, 13);
            Label1.TabIndex = 33;
            Label1.Text = "Wap";
            // 
            // Line1
            // 
            Line1.BackColor = Color.FromArgb(0, 192, 0);
            Line1.Location = new Point(9, 91);
            Line1.Name = "Line1";
            Line1.Size = new Size(450, 2);
            Line1.TabIndex = 34;
            // 
            // _lblDateTime_3
            // 
            _lblDateTime_3.AutoSize = true;
            _lblDateTime_3.BackColor = SystemColors.Control;
            _lblDateTime_3.Cursor = Cursors.Default;
            _lblDateTime_3.ForeColor = SystemColors.ControlText;
            _lblDateTime_3.Location = new Point(12, 20);
            _lblDateTime_3.Name = "_lblDateTime_3";
            _lblDateTime_3.RightToLeft = RightToLeft.No;
            _lblDateTime_3.Size = new Size(30, 13);
            _lblDateTime_3.TabIndex = 20;
            _lblDateTime_3.Text = "Date";
            // 
            // Label5
            // 
            Label5.BackColor = SystemColors.Control;
            Label5.Cursor = Cursors.Default;
            Label5.ForeColor = SystemColors.ControlText;
            Label5.Location = new Point(189, 20);
            Label5.Name = "Label5";
            Label5.RightToLeft = RightToLeft.No;
            Label5.Size = new Size(33, 13);
            Label5.TabIndex = 19;
            Label5.Text = "High";
            // 
            // Label4
            // 
            Label4.BackColor = SystemColors.Control;
            Label4.Cursor = Cursors.Default;
            Label4.ForeColor = SystemColors.ControlText;
            Label4.Location = new Point(242, 20);
            Label4.Name = "Label4";
            Label4.RightToLeft = RightToLeft.No;
            Label4.Size = new Size(33, 13);
            Label4.TabIndex = 18;
            Label4.Text = "Low";
            // 
            // _Label3_2
            // 
            _Label3_2.BackColor = SystemColors.Control;
            _Label3_2.Cursor = Cursors.Default;
            _Label3_2.ForeColor = SystemColors.ControlText;
            _Label3_2.Location = new Point(136, 20);
            _Label3_2.Name = "_Label3_2";
            _Label3_2.RightToLeft = RightToLeft.No;
            _Label3_2.Size = new Size(33, 13);
            _Label3_2.TabIndex = 17;
            _Label3_2.Text = "Open";
            // 
            // Label6
            // 
            Label6.BackColor = SystemColors.Control;
            Label6.Cursor = Cursors.Default;
            Label6.ForeColor = SystemColors.ControlText;
            Label6.Location = new Point(297, 20);
            Label6.Name = "Label6";
            Label6.RightToLeft = RightToLeft.No;
            Label6.Size = new Size(33, 13);
            Label6.TabIndex = 16;
            Label6.Text = "Close";
            // 
            // Label7
            // 
            Label7.AutoSize = true;
            Label7.BackColor = SystemColors.Control;
            Label7.Cursor = Cursors.Default;
            Label7.ForeColor = SystemColors.ControlText;
            Label7.Location = new Point(405, 20);
            Label7.Name = "Label7";
            Label7.RightToLeft = RightToLeft.No;
            Label7.Size = new Size(42, 13);
            Label7.TabIndex = 15;
            Label7.Text = "Volume";
            // 
            // _optDataType_1
            // 
            _optDataType_1.AutoSize = true;
            _optDataType_1.BackColor = SystemColors.Control;
            _optDataType_1.Cursor = Cursors.Default;
            _optDataType_1.ForeColor = SystemColors.ControlText;
            _optDataType_1.Location = new Point(15, 33);
            _optDataType_1.Name = "_optDataType_1";
            _optDataType_1.RightToLeft = RightToLeft.No;
            _optDataType_1.Size = new Size(63, 17);
            _optDataType_1.TabIndex = 4;
            _optDataType_1.TabStop = true;
            _optDataType_1.Text = "Intraday";
            _optDataType_1.UseVisualStyleBackColor = false;
            // 
            // _optDataType_0
            // 
            _optDataType_0.AutoSize = true;
            _optDataType_0.BackColor = SystemColors.Control;
            _optDataType_0.Checked = true;
            _optDataType_0.Cursor = Cursors.Default;
            _optDataType_0.ForeColor = SystemColors.ControlText;
            _optDataType_0.Location = new Point(16, 14);
            _optDataType_0.Name = "_optDataType_0";
            _optDataType_0.RightToLeft = RightToLeft.No;
            _optDataType_0.Size = new Size(48, 17);
            _optDataType_0.TabIndex = 3;
            _optDataType_0.TabStop = true;
            _optDataType_0.Text = "Daily";
            _optDataType_0.UseVisualStyleBackColor = false;
            // 
            // xdrRange
            // 
            xdrRange.BegDate = new DateTime(1753, 1, 1, 0, 0, 0, 0);
            xdrRange.Caption = "Select Date";
            xdrRange.EndDate = new DateTime(2006, 10, 29, 0, 0, 0, 0);
            xdrRange.Location = new Point(102, 6);
            xdrRange.MaxDate = new DateTime(2007, 5, 20, 14, 44, 57, 839);
            xdrRange.MinDate = new DateTime(1753, 1, 1, 0, 0, 0, 0);
            xdrRange.Name = "xdrRange";
            xdrRange.Size = new Size(189, 69);
            xdrRange.TabIndex = 1;
            // 
            // lvwData
            // 
            lvwData.Activation = ItemActivation.OneClick;
            lvwData.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            lvwData.BackColor = SystemColors.Window;
            lvwData.Columns.AddRange(new ColumnHeader[] { _lvwData_ColumnHeader_1, _lvwData_ColumnHeader_2, _lvwData_ColumnHeader_3, _lvwData_ColumnHeader_4, _lvwData_ColumnHeader_5, _lvwData_ColumnHeader_6, _lvwData_ColumnHeader_7 });
            lvwData.DefaultSortType = UI.ListViewExSortType.Automatic;
            lvwData.ForeColor = SystemColors.WindowText;
            lvwData.FullRowSelect = true;
            lvwData.GridLines = true;
            lvwData.HideSelection = false;
            lvwData.LabelEdit = true;
            lvwData.LabelWrap = false;
            lvwData.Location = new Point(14, 104);
            lvwData.MultiSelect = false;
            lvwData.Name = "lvwData";
            lvwData.Size = new Size(468, 288);
            lvwData.TabIndex = 0;
            lvwData.TooltipStyle = UI.ListViewExTooltipStyle.None;
            lvwData.UseCompatibleStateImageBehavior = false;
            lvwData.View = View.Details;
            // 
            // _lvwData_ColumnHeader_1
            // 
            _lvwData_ColumnHeader_1.Text = "Date";
            _lvwData_ColumnHeader_1.Width = 90;
            // 
            // _lvwData_ColumnHeader_2
            // 
            _lvwData_ColumnHeader_2.Text = "Open";
            _lvwData_ColumnHeader_2.TextAlign = HorizontalAlignment.Right;
            _lvwData_ColumnHeader_2.Width = 55;
            // 
            // _lvwData_ColumnHeader_3
            // 
            _lvwData_ColumnHeader_3.Text = "High";
            _lvwData_ColumnHeader_3.TextAlign = HorizontalAlignment.Right;
            _lvwData_ColumnHeader_3.Width = 55;
            // 
            // _lvwData_ColumnHeader_4
            // 
            _lvwData_ColumnHeader_4.Text = "Low";
            _lvwData_ColumnHeader_4.TextAlign = HorizontalAlignment.Right;
            _lvwData_ColumnHeader_4.Width = 55;
            // 
            // _lvwData_ColumnHeader_5
            // 
            _lvwData_ColumnHeader_5.Text = "Close";
            _lvwData_ColumnHeader_5.TextAlign = HorizontalAlignment.Right;
            _lvwData_ColumnHeader_5.Width = 55;
            // 
            // _lvwData_ColumnHeader_6
            // 
            _lvwData_ColumnHeader_6.Text = "WAP";
            _lvwData_ColumnHeader_6.TextAlign = HorizontalAlignment.Right;
            _lvwData_ColumnHeader_6.Width = 55;
            // 
            // _lvwData_ColumnHeader_7
            // 
            _lvwData_ColumnHeader_7.Text = "Volume";
            _lvwData_ColumnHeader_7.TextAlign = HorizontalAlignment.Right;
            _lvwData_ColumnHeader_7.Width = 70;
            // 
            // cmdLoad
            // 
            cmdLoad.Location = new Point(424, 12);
            cmdLoad.Name = "cmdLoad";
            cmdLoad.Size = new Size(69, 28);
            cmdLoad.TabIndex = 8;
            cmdLoad.Text = "Load";
            cmdLoad.UseVisualStyleBackColor = true;
            // 
            // cmdSave
            // 
            cmdSave.Enabled = false;
            cmdSave.Location = new Point(424, 46);
            cmdSave.Name = "cmdSave";
            cmdSave.Size = new Size(69, 27);
            cmdSave.TabIndex = 9;
            cmdSave.Text = "Save";
            cmdSave.UseVisualStyleBackColor = true;
            // 
            // cboDPs
            // 
            cboDPs.DropDownStyle = ComboBoxStyle.DropDownList;
            cboDPs.FormattingEnabled = true;
            cboDPs.Location = new Point(331, 17);
            cboDPs.Name = "cboDPs";
            cboDPs.Size = new Size(86, 21);
            cboDPs.TabIndex = 10;
            // 
            // cboDSs
            // 
            cboDSs.DropDownStyle = ComboBoxStyle.DropDownList;
            cboDSs.FormattingEnabled = true;
            cboDSs.Location = new Point(331, 50);
            cboDSs.Name = "cboDSs";
            cboDSs.Size = new Size(86, 21);
            cboDSs.TabIndex = 12;
            // 
            // Label2
            // 
            Label2.AutoSize = true;
            Label2.Location = new Point(294, 22);
            Label2.Name = "Label2";
            Label2.Size = new Size(33, 13);
            Label2.TabIndex = 13;
            Label2.Text = "From:";
            // 
            // Label3
            // 
            Label3.AutoSize = true;
            Label3.Location = new Point(302, 53);
            Label3.Name = "Label3";
            Label3.Size = new Size(23, 13);
            Label3.TabIndex = 14;
            Label3.Text = "To:";
            // 
            // chkZeroVol
            // 
            chkZeroVol.AutoSize = true;
            chkZeroVol.BackColor = SystemColors.Control;
            chkZeroVol.Cursor = Cursors.Default;
            chkZeroVol.ForeColor = SystemColors.ControlText;
            chkZeroVol.Location = new Point(16, 57);
            chkZeroVol.Name = "chkZeroVol";
            chkZeroVol.RightToLeft = RightToLeft.No;
            chkZeroVol.Size = new Size(70, 17);
            chkZeroVol.TabIndex = 27;
            chkZeroVol.Text = "0 Volume";
            chkZeroVol.UseVisualStyleBackColor = false;
            // 
            // GroupBox1
            // 
            GroupBox1.Controls.Add(nudNew);
            GroupBox1.Controls.Add(nudOld);
            GroupBox1.Controls.Add(Label14);
            GroupBox1.Controls.Add(lblVN);
            GroupBox1.Controls.Add(lblVO);
            GroupBox1.Controls.Add(Label11);
            GroupBox1.Controls.Add(lblPN);
            GroupBox1.Controls.Add(lblPO);
            GroupBox1.Controls.Add(Label10);
            GroupBox1.Controls.Add(chkPrice);
            GroupBox1.Controls.Add(dtpBatchDate);
            GroupBox1.Controls.Add(Label9);
            GroupBox1.Controls.Add(Label8);
            GroupBox1.Controls.Add(chkBatchVol);
            GroupBox1.Controls.Add(cmdApplyRatioBatch);
            GroupBox1.Location = new Point(12, 398);
            GroupBox1.Name = "GroupBox1";
            GroupBox1.Size = new Size(470, 49);
            GroupBox1.TabIndex = 29;
            GroupBox1.TabStop = false;
            GroupBox1.Text = "Batch Quotes";
            // 
            // nudNew
            // 
            nudNew.Location = new Point(202, 23);
            nudNew.Maximum = new decimal(new int[] { 999, 0, 0, 0 });
            nudNew.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudNew.Name = "nudNew";
            nudNew.Size = new Size(39, 20);
            nudNew.TabIndex = 46;
            nudNew.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // nudOld
            // 
            nudOld.Location = new Point(158, 23);
            nudOld.Maximum = new decimal(new int[] { 999, 0, 0, 0 });
            nudOld.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudOld.Name = "nudOld";
            nudOld.Size = new Size(38, 20);
            nudOld.TabIndex = 45;
            nudOld.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // Label14
            // 
            Label14.AutoSize = true;
            Label14.BackColor = SystemColors.Control;
            Label14.Cursor = Cursors.Default;
            Label14.ForeColor = SystemColors.ControlText;
            Label14.Location = new Point(358, 10);
            Label14.Name = "Label14";
            Label14.RightToLeft = RightToLeft.No;
            Label14.Size = new Size(12, 13);
            Label14.TabIndex = 44;
            Label14.Text = "/";
            // 
            // lblVN
            // 
            lblVN.AutoSize = true;
            lblVN.BackColor = SystemColors.Control;
            lblVN.Cursor = Cursors.Default;
            lblVN.ForeColor = SystemColors.ControlText;
            lblVN.Location = new Point(369, 10);
            lblVN.Name = "lblVN";
            lblVN.RightToLeft = RightToLeft.No;
            lblVN.Size = new Size(15, 13);
            lblVN.TabIndex = 43;
            lblVN.Text = "N";
            // 
            // lblVO
            // 
            lblVO.AutoSize = true;
            lblVO.BackColor = SystemColors.Control;
            lblVO.Cursor = Cursors.Default;
            lblVO.ForeColor = SystemColors.ControlText;
            lblVO.Location = new Point(345, 10);
            lblVO.Name = "lblVO";
            lblVO.RightToLeft = RightToLeft.No;
            lblVO.Size = new Size(15, 13);
            lblVO.TabIndex = 42;
            lblVO.Text = "O";
            // 
            // Label11
            // 
            Label11.AutoSize = true;
            Label11.BackColor = SystemColors.Control;
            Label11.Cursor = Cursors.Default;
            Label11.ForeColor = SystemColors.ControlText;
            Label11.Location = new Point(290, 10);
            Label11.Name = "Label11";
            Label11.RightToLeft = RightToLeft.No;
            Label11.Size = new Size(12, 13);
            Label11.TabIndex = 41;
            Label11.Text = "/";
            // 
            // lblPN
            // 
            lblPN.AutoSize = true;
            lblPN.BackColor = SystemColors.Control;
            lblPN.Cursor = Cursors.Default;
            lblPN.ForeColor = SystemColors.ControlText;
            lblPN.Location = new Point(301, 10);
            lblPN.Name = "lblPN";
            lblPN.RightToLeft = RightToLeft.No;
            lblPN.Size = new Size(15, 13);
            lblPN.TabIndex = 40;
            lblPN.Text = "N";
            // 
            // lblPO
            // 
            lblPO.AutoSize = true;
            lblPO.BackColor = SystemColors.Control;
            lblPO.Cursor = Cursors.Default;
            lblPO.ForeColor = SystemColors.ControlText;
            lblPO.Location = new Point(272, 10);
            lblPO.Name = "lblPO";
            lblPO.RightToLeft = RightToLeft.No;
            lblPO.Size = new Size(15, 13);
            lblPO.TabIndex = 39;
            lblPO.Text = "O";
            // 
            // Label10
            // 
            Label10.AutoSize = true;
            Label10.BackColor = SystemColors.Control;
            Label10.Cursor = Cursors.Default;
            Label10.ForeColor = SystemColors.ControlText;
            Label10.Location = new Point(189, 10);
            Label10.Name = "Label10";
            Label10.RightToLeft = RightToLeft.No;
            Label10.Size = new Size(12, 13);
            Label10.TabIndex = 38;
            Label10.Text = "/";
            // 
            // chkPrice
            // 
            chkPrice.AutoSize = true;
            chkPrice.BackColor = SystemColors.Control;
            chkPrice.Checked = true;
            chkPrice.CheckState = CheckState.Checked;
            chkPrice.Cursor = Cursors.Default;
            chkPrice.ForeColor = SystemColors.ControlText;
            chkPrice.Location = new Point(256, 25);
            chkPrice.Name = "chkPrice";
            chkPrice.RightToLeft = RightToLeft.No;
            chkPrice.Size = new Size(66, 17);
            chkPrice.TabIndex = 37;
            chkPrice.Text = "To Price";
            chkPrice.UseVisualStyleBackColor = false;
            // 
            // dtpBatchDate
            // 
            dtpBatchDate.CustomFormat = "MM/dd/yyyy (ddd)";
            dtpBatchDate.Format = DateTimePickerFormat.Custom;
            dtpBatchDate.Location = new Point(16, 18);
            dtpBatchDate.Name = "dtpBatchDate";
            dtpBatchDate.Size = new Size(117, 20);
            dtpBatchDate.TabIndex = 36;
            // 
            // Label9
            // 
            Label9.AutoSize = true;
            Label9.BackColor = SystemColors.Control;
            Label9.Cursor = Cursors.Default;
            Label9.ForeColor = SystemColors.ControlText;
            Label9.Location = new Point(206, 10);
            Label9.Name = "Label9";
            Label9.RightToLeft = RightToLeft.No;
            Label9.Size = new Size(15, 13);
            Label9.TabIndex = 35;
            Label9.Text = "N";
            // 
            // Label8
            // 
            Label8.AutoSize = true;
            Label8.BackColor = SystemColors.Control;
            Label8.Cursor = Cursors.Default;
            Label8.ForeColor = SystemColors.ControlText;
            Label8.Location = new Point(169, 10);
            Label8.Name = "Label8";
            Label8.RightToLeft = RightToLeft.No;
            Label8.Size = new Size(15, 13);
            Label8.TabIndex = 34;
            Label8.Text = "O";
            // 
            // chkBatchVol
            // 
            chkBatchVol.AutoSize = true;
            chkBatchVol.BackColor = SystemColors.Control;
            chkBatchVol.Checked = true;
            chkBatchVol.CheckState = CheckState.Checked;
            chkBatchVol.Cursor = Cursors.Default;
            chkBatchVol.ForeColor = SystemColors.ControlText;
            chkBatchVol.Location = new Point(326, 26);
            chkBatchVol.Name = "chkBatchVol";
            chkBatchVol.RightToLeft = RightToLeft.No;
            chkBatchVol.Size = new Size(60, 17);
            chkBatchVol.TabIndex = 32;
            chkBatchVol.Text = "To Vol.";
            chkBatchVol.UseVisualStyleBackColor = false;
            // 
            // cmdApplyRatioBatch
            // 
            cmdApplyRatioBatch.BackColor = SystemColors.Control;
            cmdApplyRatioBatch.Cursor = Cursors.Default;
            cmdApplyRatioBatch.ForeColor = SystemColors.ControlText;
            cmdApplyRatioBatch.Location = new Point(395, 20);
            cmdApplyRatioBatch.Name = "cmdApplyRatioBatch";
            cmdApplyRatioBatch.RightToLeft = RightToLeft.No;
            cmdApplyRatioBatch.Size = new Size(68, 21);
            cmdApplyRatioBatch.TabIndex = 30;
            cmdApplyRatioBatch.Text = "Appy Ratio";
            cmdApplyRatioBatch.UseVisualStyleBackColor = false;
            // 
            // lblVolTotal
            // 
            lblVolTotal.AutoSize = true;
            lblVolTotal.Location = new Point(320, 82);
            lblVolTotal.Name = "lblVolTotal";
            lblVolTotal.Size = new Size(52, 13);
            lblVolTotal.TabIndex = 30;
            lblVolTotal.Text = "Vol Total:";
            // 
            // txtVolTotal
            // 
            txtVolTotal.Location = new Point(378, 79);
            txtVolTotal.Name = "txtVolTotal";
            txtVolTotal.Size = new Size(74, 20);
            txtVolTotal.TabIndex = 31;
            // 
            // lblCount
            // 
            lblCount.AutoSize = true;
            lblCount.Location = new Point(13, 82);
            lblCount.Name = "lblCount";
            lblCount.Size = new Size(14, 13);
            lblCount.TabIndex = 32;
            lblCount.Text = "#";
            // 
            // FData
            // 
            AutoScaleDimensions = new SizeF(6.0f, 13.0f);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.Control;
            ClientSize = new Size(500, 585);
            Controls.Add(lblCount);
            Controls.Add(txtVolTotal);
            Controls.Add(lblVolTotal);
            Controls.Add(GroupBox1);
            Controls.Add(chkZeroVol);
            Controls.Add(Label3);
            Controls.Add(Label2);
            Controls.Add(cboDSs);
            Controls.Add(cboDPs);
            Controls.Add(cmdLoad);
            Controls.Add(cmdSave);
            Controls.Add(fraEdit);
            Controls.Add(_optDataType_1);
            Controls.Add(_optDataType_0);
            Controls.Add(lvwData);
            Controls.Add(xdrRange);
            Cursor = Cursors.Default;
            Icon = (Icon)resources.GetObject("$this.Icon");
            Location = new Point(3, 22);
            MaximizeBox = false;
            Name = "FData";
            RightToLeft = RightToLeft.No;
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Data Editor";
            fraEdit.ResumeLayout(false);
            fraEdit.PerformLayout();
            GroupBox1.ResumeLayout(false);
            GroupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudNew).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudOld).EndInit();
            Load += new EventHandler(FData_Load);
            ResumeLayout(false);
            PerformLayout();

        }
        internal DateTimePicker dtpDate;
        internal OpenFileDialog ofDialog;
        internal Button cmdLoad;
        internal Button cmdSave;
        internal ComboBox cboDPs;
        internal ComboBox cboDSs;
        public Button cmdGetData;
        public Button cmdFindGap;
        public Button cmdFindSpike;
        internal Label Label2;
        internal Label Label3;
        public CheckBox chkZeroVol;
        public Button cmdCalcWap;
        internal GroupBox GroupBox1;
        public CheckBox chkBatchVol;
        public Button cmdApplyRatioBatch;
        public Label Label9;
        public Label Label8;
        internal DateTimePicker dtpBatchDate;
        internal Label lblVolTotal;
        internal TextBox txtVolTotal;
        internal Label lblCount;
        public CheckBox chkPrice;
        public Label Label10;
        public Label Label14;
        public Label lblVN;
        public Label lblVO;
        public Label Label11;
        public Label lblPN;
        public Label lblPO;
        internal NumericUpDown nudOld;
        internal NumericUpDown nudNew;
        #endregion
    }
}
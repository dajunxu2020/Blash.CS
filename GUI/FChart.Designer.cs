using System;
using System.Diagnostics;
using System.Drawing;
using System.Windows.Forms;
using DBExt;
using Stock;
using UI;
using Winsock;

namespace Blash
{
    [Microsoft.VisualBasic.CompilerServices.DesignerGenerated()]
    internal partial class FChart
    {
        #region Windows Form Designer generated code 
        [DebuggerNonUserCode()]
        public FChart() : base()
        {
            // This call is required by the Windows Form Designer.
            InitializeComponent();
            // This form is an MDI child.
            // This code simulates the VB6 
            // functionality of automatically
            // loading and showing an MDI
            // child's parent.
            _initControls();
            // Me.Visible = True
            // Me.MdiParent = Blash.mdiBLASH
            // Blash.mdiBLASH.Show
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
        public ToolTip m_InfoTip;
        // NOTE: The following procedure is required by the Windows Form Designer
        // It can be modified using the Windows Form Designer.
        // Do not modify it using the code editor.
        [DebuggerStepThrough()]
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            var resources = new System.ComponentModel.ComponentResourceManager(typeof(FChart));
            m_InfoTip = new ToolTip(components);
            cmdInfo = new Button();
            cmdInfo.MouseDown += new MouseEventHandler(cmdInfo_MouseDown);
            cmdInfo.Click += new EventHandler(cmdInfo_Click);
            cmdRedraw = new Button();
            cmdRedraw.Click += new EventHandler(cmdRedraw_Click);
            hscDate = new HScrollBar();
            fraOptions = new GroupBox();
            dsDate = new UI.DateSelector();
            dsDate.ValueChanged += dsDate_ValueChanged;
            cboPeriods = new ComboBox();
            cboPeriods.SelectedIndexChanged += new EventHandler(cboPeriods_SelectedIndexChanged);
            _optDayOpt_1 = new RadioButton();
            _optDayOpt_1.CheckedChanged += new EventHandler(optDayOpt1_CheckedChanged);
            _optDayOpt_0 = new RadioButton();
            _optDayOpt_0.CheckedChanged += new EventHandler(optDayOpt0_CheckedChanged);
            cboChartStyles = new ComboBox();
            cboChartStyles.SelectedIndexChanged += new EventHandler(cboChartStyles_SelectedIndexChanged);
            fraDaily = new GroupBox();
            _optDays_0 = new RadioButton();
            _optDays_0.CheckedChanged += new EventHandler(optDays_CheckedChanged);
            cboDays = new ComboBox();
            cboDays.SelectedIndexChanged += new EventHandler(cboDays_SelectedIndexChanged);
            _optDays_6 = new RadioButton();
            _optDays_6.CheckedChanged += new EventHandler(optDays_CheckedChanged);
            _optDays_5 = new RadioButton();
            _optDays_5.CheckedChanged += new EventHandler(optDays_CheckedChanged);
            _optDays_4 = new RadioButton();
            _optDays_4.CheckedChanged += new EventHandler(optDays_CheckedChanged);
            _optDays_3 = new RadioButton();
            _optDays_3.CheckedChanged += new EventHandler(optDays_CheckedChanged);
            _optDays_2 = new RadioButton();
            _optDays_2.CheckedChanged += new EventHandler(optDays_CheckedChanged);
            _optDays_1 = new RadioButton();
            _optDays_1.CheckedChanged += new EventHandler(optDays_CheckedChanged);
            fraIntra = new GroupBox();
            _optIntra_1 = new RadioButton();
            _optIntra_1.CheckedChanged += new EventHandler(optIntra_CheckedChanged);
            _optIntra_2 = new RadioButton();
            _optIntra_2.CheckedChanged += new EventHandler(optIntra_CheckedChanged);
            _optIntra_3 = new RadioButton();
            _optIntra_3.CheckedChanged += new EventHandler(optIntra_CheckedChanged);
            _optIntra_4 = new RadioButton();
            _optIntra_4.CheckedChanged += new EventHandler(optIntra_CheckedChanged);
            _optIntra_5 = new RadioButton();
            _optIntra_5.CheckedChanged += new EventHandler(optIntra_CheckedChanged);
            _optIntra_6 = new RadioButton();
            _optIntra_6.CheckedChanged += new EventHandler(optIntra_CheckedChanged);
            _optIntra_0 = new RadioButton();
            _optIntra_0.CheckedChanged += new EventHandler(optIntra_CheckedChanged);
            cboIntra = new ComboBox();
            cboIntra.SelectedIndexChanged += new EventHandler(cboIntra_SelectedIndexChanged);
            cmdClone = new Button();
            cmdClone.Click += new EventHandler(cmdClone_Click);
            fraZoom = new GroupBox();
            cmdQuoteAxisDn = new Button();
            cmdQuoteAxisDn.Click += new EventHandler(cmdQuoteAxisDn_Click);
            cmdQuoteAxisUp = new Button();
            cmdQuoteAxisUp.Click += new EventHandler(cmdQuoteAxisUp_Click);
            fraActions = new GroupBox();
            Label2 = new Label();
            nudAccuracy = new NumericUpDown();
            nudAccuracy.ValueChanged += new EventHandler(nudAccuracy_ValueChanged);
            chkDVWap = new CheckBox();
            chkDVWap.CheckedChanged += new EventHandler(chkVWap_CheckedChanged);
            Label1 = new Label();
            cboLimit = new ComboBox();
            cboLimit.SelectedIndexChanged += new EventHandler(cboLimit_SelectedIndexChanged);
            chkDPL = new CheckBox();
            chkDPL.CheckedChanged += new EventHandler(chkDPL_CheckedChanged);
            tmrUpdate = new AdjustableTimer();
            tmrUpdate.Tick += new AdjustableTimer.TickEventHandler(tmrUpdate_Tick);
            grpChart = new GroupBox();
            xscStock = new Stock.ChartControl();
            xscStock.Backfill += new Stock.ChartControl.BackfillEventHandler(xscStock_Backfill);
            fraOptions.SuspendLayout();
            fraDaily.SuspendLayout();
            fraIntra.SuspendLayout();
            fraZoom.SuspendLayout();
            fraActions.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudAccuracy).BeginInit();
            grpChart.SuspendLayout();
            SuspendLayout();
            // 
            // m_InfoTip
            // 
            m_InfoTip.AutomaticDelay = 5000;
            m_InfoTip.AutoPopDelay = 50000;
            m_InfoTip.InitialDelay = 500;
            m_InfoTip.IsBalloon = true;
            m_InfoTip.ReshowDelay = 1000;
            m_InfoTip.ShowAlways = true;
            // 
            // cmdInfo
            // 
            cmdInfo.BackColor = SystemColors.Control;
            cmdInfo.Cursor = Cursors.Default;
            cmdInfo.ForeColor = SystemColors.ControlText;
            cmdInfo.Location = new Point(93, 11);
            cmdInfo.Name = "cmdInfo";
            cmdInfo.RightToLeft = RightToLeft.No;
            cmdInfo.Size = new Size(63, 24);
            cmdInfo.TabIndex = 42;
            cmdInfo.Text = "Info";
            cmdInfo.UseVisualStyleBackColor = false;
            // 
            // cmdRedraw
            // 
            cmdRedraw.BackColor = SystemColors.Control;
            cmdRedraw.Cursor = Cursors.Default;
            cmdRedraw.ForeColor = SystemColors.ControlText;
            cmdRedraw.Location = new Point(537, 12);
            cmdRedraw.Name = "cmdRedraw";
            cmdRedraw.RightToLeft = RightToLeft.No;
            cmdRedraw.Size = new Size(63, 24);
            cmdRedraw.TabIndex = 40;
            cmdRedraw.Text = "Refresh";
            cmdRedraw.UseVisualStyleBackColor = false;
            // 
            // hscDate
            // 
            hscDate.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            hscDate.Location = new Point(3, 348);
            hscDate.Maximum = 30;
            hscDate.Name = "hscDate";
            hscDate.Size = new Size(865, 17);
            hscDate.TabIndex = 43;
            // 
            // fraOptions
            // 
            fraOptions.BackColor = SystemColors.Control;
            fraOptions.Controls.Add(dsDate);
            fraOptions.Controls.Add(cboPeriods);
            fraOptions.Controls.Add(_optDayOpt_1);
            fraOptions.Controls.Add(_optDayOpt_0);
            fraOptions.Controls.Add(cboChartStyles);
            fraOptions.ForeColor = SystemColors.ControlText;
            fraOptions.Location = new Point(9, 2);
            fraOptions.Name = "fraOptions";
            fraOptions.RightToLeft = RightToLeft.No;
            fraOptions.Size = new Size(366, 38);
            fraOptions.TabIndex = 45;
            fraOptions.TabStop = false;
            // 
            // dsDate
            // 
            dsDate.Location = new Point(153, 12);
            dsDate.Name = "dsDate";
            dsDate.Size = new Size(106, 23);
            dsDate.TabIndex = 54;
            dsDate.Value = new DateTime(0L);
            // 
            // cboPeriods
            // 
            cboPeriods.BackColor = SystemColors.Window;
            cboPeriods.Cursor = Cursors.Default;
            cboPeriods.DropDownStyle = ComboBoxStyle.DropDownList;
            cboPeriods.ForeColor = SystemColors.WindowText;
            cboPeriods.Location = new Point(88, 12);
            cboPeriods.Name = "cboPeriods";
            cboPeriods.RightToLeft = RightToLeft.No;
            cboPeriods.Size = new Size(65, 21);
            cboPeriods.TabIndex = 30;
            // 
            // _optDayOpt_1
            // 
            _optDayOpt_1.AutoSize = true;
            _optDayOpt_1.BackColor = SystemColors.Control;
            _optDayOpt_1.Cursor = Cursors.Default;
            _optDayOpt_1.ForeColor = SystemColors.ControlText;
            _optDayOpt_1.Location = new Point(310, 15);
            _optDayOpt_1.Name = "_optDayOpt_1";
            _optDayOpt_1.RightToLeft = RightToLeft.No;
            _optDayOpt_1.Size = new Size(46, 17);
            _optDayOpt_1.TabIndex = 15;
            _optDayOpt_1.TabStop = true;
            _optDayOpt_1.Text = "Intra";
            _optDayOpt_1.UseVisualStyleBackColor = false;
            // 
            // _optDayOpt_0
            // 
            _optDayOpt_0.AutoSize = true;
            _optDayOpt_0.BackColor = SystemColors.Control;
            _optDayOpt_0.Checked = true;
            _optDayOpt_0.Cursor = Cursors.Default;
            _optDayOpt_0.ForeColor = SystemColors.ControlText;
            _optDayOpt_0.Location = new Point(265, 14);
            _optDayOpt_0.Name = "_optDayOpt_0";
            _optDayOpt_0.RightToLeft = RightToLeft.No;
            _optDayOpt_0.Size = new Size(44, 17);
            _optDayOpt_0.TabIndex = 14;
            _optDayOpt_0.TabStop = true;
            _optDayOpt_0.Text = "Day";
            _optDayOpt_0.UseVisualStyleBackColor = false;
            // 
            // cboChartStyles
            // 
            cboChartStyles.BackColor = SystemColors.Window;
            cboChartStyles.Cursor = Cursors.Default;
            cboChartStyles.DropDownStyle = ComboBoxStyle.DropDownList;
            cboChartStyles.ForeColor = SystemColors.WindowText;
            cboChartStyles.Location = new Point(8, 12);
            cboChartStyles.Name = "cboChartStyles";
            cboChartStyles.RightToLeft = RightToLeft.No;
            cboChartStyles.Size = new Size(77, 21);
            cboChartStyles.TabIndex = 12;
            // 
            // fraDaily
            // 
            fraDaily.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            fraDaily.BackColor = SystemColors.Control;
            fraDaily.Controls.Add(_optDays_0);
            fraDaily.Controls.Add(cboDays);
            fraDaily.Controls.Add(_optDays_6);
            fraDaily.Controls.Add(_optDays_5);
            fraDaily.Controls.Add(_optDays_4);
            fraDaily.Controls.Add(_optDays_3);
            fraDaily.Controls.Add(_optDays_2);
            fraDaily.Controls.Add(_optDays_1);
            fraDaily.ForeColor = SystemColors.ControlText;
            fraDaily.Location = new Point(379, 2);
            fraDaily.Name = "fraDaily";
            fraDaily.RightToLeft = RightToLeft.No;
            fraDaily.Size = new Size(501, 38);
            fraDaily.TabIndex = 46;
            fraDaily.TabStop = false;
            // 
            // _optDays_0
            // 
            _optDays_0.AutoSize = true;
            _optDays_0.BackColor = SystemColors.Control;
            _optDays_0.Cursor = Cursors.Default;
            _optDays_0.ForeColor = SystemColors.ControlText;
            _optDays_0.Location = new Point(6, 15);
            _optDays_0.Name = "_optDays_0";
            _optDays_0.RightToLeft = RightToLeft.No;
            _optDays_0.Size = new Size(54, 17);
            _optDays_0.TabIndex = 8;
            _optDays_0.TabStop = true;
            _optDays_0.Text = "1 mon";
            _optDays_0.UseVisualStyleBackColor = false;
            // 
            // cboDays
            // 
            cboDays.BackColor = SystemColors.Window;
            cboDays.Cursor = Cursors.Default;
            cboDays.DropDownStyle = ComboBoxStyle.DropDownList;
            cboDays.ForeColor = SystemColors.WindowText;
            cboDays.Location = new Point(436, 12);
            cboDays.Name = "cboDays";
            cboDays.RightToLeft = RightToLeft.No;
            cboDays.Size = new Size(61, 21);
            cboDays.TabIndex = 7;
            // 
            // _optDays_6
            // 
            _optDays_6.AutoSize = true;
            _optDays_6.BackColor = SystemColors.Control;
            _optDays_6.Cursor = Cursors.Default;
            _optDays_6.ForeColor = SystemColors.ControlText;
            _optDays_6.Location = new Point(368, 16);
            _optDays_6.Name = "_optDays_6";
            _optDays_6.RightToLeft = RightToLeft.No;
            _optDays_6.Size = new Size(53, 17);
            _optDays_6.TabIndex = 6;
            _optDays_6.TabStop = true;
            _optDays_6.Text = "7 mos";
            _optDays_6.UseVisualStyleBackColor = false;
            // 
            // _optDays_5
            // 
            _optDays_5.AutoSize = true;
            _optDays_5.BackColor = SystemColors.Control;
            _optDays_5.Cursor = Cursors.Default;
            _optDays_5.ForeColor = SystemColors.ControlText;
            _optDays_5.Location = new Point(308, 16);
            _optDays_5.Name = "_optDays_5";
            _optDays_5.RightToLeft = RightToLeft.No;
            _optDays_5.Size = new Size(53, 17);
            _optDays_5.TabIndex = 5;
            _optDays_5.TabStop = true;
            _optDays_5.Text = "6 mos";
            _optDays_5.UseVisualStyleBackColor = false;
            // 
            // _optDays_4
            // 
            _optDays_4.AutoSize = true;
            _optDays_4.BackColor = SystemColors.Control;
            _optDays_4.Cursor = Cursors.Default;
            _optDays_4.ForeColor = SystemColors.ControlText;
            _optDays_4.Location = new Point(250, 16);
            _optDays_4.Name = "_optDays_4";
            _optDays_4.RightToLeft = RightToLeft.No;
            _optDays_4.Size = new Size(53, 17);
            _optDays_4.TabIndex = 4;
            _optDays_4.TabStop = true;
            _optDays_4.Text = "5 mos";
            _optDays_4.UseVisualStyleBackColor = false;
            // 
            // _optDays_3
            // 
            _optDays_3.AutoSize = true;
            _optDays_3.BackColor = SystemColors.Control;
            _optDays_3.Checked = true;
            _optDays_3.Cursor = Cursors.Default;
            _optDays_3.ForeColor = SystemColors.ControlText;
            _optDays_3.Location = new Point(192, 15);
            _optDays_3.Name = "_optDays_3";
            _optDays_3.RightToLeft = RightToLeft.No;
            _optDays_3.Size = new Size(53, 17);
            _optDays_3.TabIndex = 3;
            _optDays_3.TabStop = true;
            _optDays_3.Text = "4 mos";
            _optDays_3.UseVisualStyleBackColor = false;
            // 
            // _optDays_2
            // 
            _optDays_2.AutoSize = true;
            _optDays_2.BackColor = SystemColors.Control;
            _optDays_2.Cursor = Cursors.Default;
            _optDays_2.ForeColor = SystemColors.ControlText;
            _optDays_2.Location = new Point(128, 15);
            _optDays_2.Name = "_optDays_2";
            _optDays_2.RightToLeft = RightToLeft.No;
            _optDays_2.Size = new Size(53, 17);
            _optDays_2.TabIndex = 2;
            _optDays_2.TabStop = true;
            _optDays_2.Text = "3 mos";
            _optDays_2.UseVisualStyleBackColor = false;
            // 
            // _optDays_1
            // 
            _optDays_1.AutoSize = true;
            _optDays_1.BackColor = SystemColors.Control;
            _optDays_1.Cursor = Cursors.Default;
            _optDays_1.ForeColor = SystemColors.ControlText;
            _optDays_1.Location = new Point(64, 15);
            _optDays_1.Name = "_optDays_1";
            _optDays_1.RightToLeft = RightToLeft.No;
            _optDays_1.Size = new Size(53, 17);
            _optDays_1.TabIndex = 1;
            _optDays_1.TabStop = true;
            _optDays_1.Text = "2 mos";
            _optDays_1.UseVisualStyleBackColor = false;
            // 
            // fraIntra
            // 
            fraIntra.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            fraIntra.BackColor = SystemColors.Control;
            fraIntra.Controls.Add(_optIntra_1);
            fraIntra.Controls.Add(_optIntra_2);
            fraIntra.Controls.Add(_optIntra_3);
            fraIntra.Controls.Add(_optIntra_4);
            fraIntra.Controls.Add(_optIntra_5);
            fraIntra.Controls.Add(_optIntra_6);
            fraIntra.Controls.Add(_optIntra_0);
            fraIntra.Controls.Add(cboIntra);
            fraIntra.ForeColor = SystemColors.ControlText;
            fraIntra.Location = new Point(379, 2);
            fraIntra.Name = "fraIntra";
            fraIntra.RightToLeft = RightToLeft.No;
            fraIntra.Size = new Size(501, 38);
            fraIntra.TabIndex = 47;
            fraIntra.TabStop = false;
            // 
            // _optIntra_1
            // 
            _optIntra_1.AutoSize = true;
            _optIntra_1.BackColor = SystemColors.Control;
            _optIntra_1.Cursor = Cursors.Default;
            _optIntra_1.ForeColor = SystemColors.ControlText;
            _optIntra_1.Location = new Point(126, 15);
            _optIntra_1.Name = "_optIntra_1";
            _optIntra_1.RightToLeft = RightToLeft.No;
            _optIntra_1.Size = new Size(56, 17);
            _optIntra_1.TabIndex = 24;
            _optIntra_1.TabStop = true;
            _optIntra_1.Text = "2 days";
            _optIntra_1.UseVisualStyleBackColor = false;
            // 
            // _optIntra_2
            // 
            _optIntra_2.AutoSize = true;
            _optIntra_2.BackColor = SystemColors.Control;
            _optIntra_2.Checked = true;
            _optIntra_2.Cursor = Cursors.Default;
            _optIntra_2.ForeColor = SystemColors.ControlText;
            _optIntra_2.Location = new Point(188, 15);
            _optIntra_2.Name = "_optIntra_2";
            _optIntra_2.RightToLeft = RightToLeft.No;
            _optIntra_2.Size = new Size(56, 17);
            _optIntra_2.TabIndex = 23;
            _optIntra_2.TabStop = true;
            _optIntra_2.Text = "3 days";
            _optIntra_2.UseVisualStyleBackColor = false;
            // 
            // _optIntra_3
            // 
            _optIntra_3.AutoSize = true;
            _optIntra_3.BackColor = SystemColors.Control;
            _optIntra_3.Cursor = Cursors.Default;
            _optIntra_3.ForeColor = SystemColors.ControlText;
            _optIntra_3.Location = new Point(6, 15);
            _optIntra_3.Name = "_optIntra_3";
            _optIntra_3.RightToLeft = RightToLeft.No;
            _optIntra_3.Size = new Size(55, 17);
            _optIntra_3.TabIndex = 22;
            _optIntra_3.TabStop = true;
            _optIntra_3.Text = "Today";
            _optIntra_3.UseVisualStyleBackColor = false;
            // 
            // _optIntra_4
            // 
            _optIntra_4.AutoSize = true;
            _optIntra_4.BackColor = SystemColors.Control;
            _optIntra_4.Cursor = Cursors.Default;
            _optIntra_4.ForeColor = SystemColors.ControlText;
            _optIntra_4.Location = new Point(250, 15);
            _optIntra_4.Name = "_optIntra_4";
            _optIntra_4.RightToLeft = RightToLeft.No;
            _optIntra_4.Size = new Size(56, 17);
            _optIntra_4.TabIndex = 21;
            _optIntra_4.TabStop = true;
            _optIntra_4.Text = "5 days";
            _optIntra_4.UseVisualStyleBackColor = false;
            // 
            // _optIntra_5
            // 
            _optIntra_5.AutoSize = true;
            _optIntra_5.BackColor = SystemColors.Control;
            _optIntra_5.Cursor = Cursors.Default;
            _optIntra_5.ForeColor = SystemColors.ControlText;
            _optIntra_5.Location = new Point(308, 15);
            _optIntra_5.Name = "_optIntra_5";
            _optIntra_5.RightToLeft = RightToLeft.No;
            _optIntra_5.Size = new Size(56, 17);
            _optIntra_5.TabIndex = 20;
            _optIntra_5.TabStop = true;
            _optIntra_5.Text = "7 days";
            _optIntra_5.UseVisualStyleBackColor = false;
            // 
            // _optIntra_6
            // 
            _optIntra_6.AutoSize = true;
            _optIntra_6.BackColor = SystemColors.Control;
            _optIntra_6.Cursor = Cursors.Default;
            _optIntra_6.ForeColor = SystemColors.ControlText;
            _optIntra_6.Location = new Point(368, 15);
            _optIntra_6.Name = "_optIntra_6";
            _optIntra_6.RightToLeft = RightToLeft.No;
            _optIntra_6.Size = new Size(62, 17);
            _optIntra_6.TabIndex = 19;
            _optIntra_6.TabStop = true;
            _optIntra_6.Text = "10 days";
            _optIntra_6.UseVisualStyleBackColor = false;
            // 
            // _optIntra_0
            // 
            _optIntra_0.AutoSize = true;
            _optIntra_0.BackColor = SystemColors.Control;
            _optIntra_0.Cursor = Cursors.Default;
            _optIntra_0.ForeColor = SystemColors.ControlText;
            _optIntra_0.Location = new Point(65, 15);
            _optIntra_0.Name = "_optIntra_0";
            _optIntra_0.RightToLeft = RightToLeft.No;
            _optIntra_0.Size = new Size(51, 17);
            _optIntra_0.TabIndex = 17;
            _optIntra_0.TabStop = true;
            _optIntra_0.Text = "1 day";
            _optIntra_0.UseVisualStyleBackColor = false;
            // 
            // cboIntra
            // 
            cboIntra.BackColor = SystemColors.Window;
            cboIntra.Cursor = Cursors.Default;
            cboIntra.DropDownStyle = ComboBoxStyle.DropDownList;
            cboIntra.ForeColor = SystemColors.WindowText;
            cboIntra.Location = new Point(436, 12);
            cboIntra.Name = "cboIntra";
            cboIntra.RightToLeft = RightToLeft.No;
            cboIntra.Size = new Size(61, 21);
            cboIntra.TabIndex = 18;
            // 
            // cmdClone
            // 
            cmdClone.BackColor = SystemColors.Control;
            cmdClone.Cursor = Cursors.Default;
            cmdClone.ForeColor = SystemColors.ControlText;
            cmdClone.Location = new Point(162, 11);
            cmdClone.Name = "cmdClone";
            cmdClone.RightToLeft = RightToLeft.No;
            cmdClone.Size = new Size(63, 24);
            cmdClone.TabIndex = 51;
            cmdClone.Text = "Clone";
            cmdClone.UseVisualStyleBackColor = false;
            // 
            // fraZoom
            // 
            fraZoom.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            fraZoom.BackColor = SystemColors.Control;
            fraZoom.Controls.Add(cmdQuoteAxisDn);
            fraZoom.Controls.Add(cmdQuoteAxisUp);
            fraZoom.ForeColor = SystemColors.ControlText;
            fraZoom.Location = new Point(9, 410);
            fraZoom.Name = "fraZoom";
            fraZoom.RightToLeft = RightToLeft.No;
            fraZoom.Size = new Size(128, 41);
            fraZoom.TabIndex = 49;
            fraZoom.TabStop = false;
            // 
            // cmdQuoteAxisDn
            // 
            cmdQuoteAxisDn.BackColor = SystemColors.Control;
            cmdQuoteAxisDn.Cursor = Cursors.Default;
            cmdQuoteAxisDn.ForeColor = SystemColors.ControlText;
            cmdQuoteAxisDn.Location = new Point(64, 12);
            cmdQuoteAxisDn.Name = "cmdQuoteAxisDn";
            cmdQuoteAxisDn.RightToLeft = RightToLeft.No;
            cmdQuoteAxisDn.Size = new Size(49, 21);
            cmdQuoteAxisDn.TabIndex = 33;
            cmdQuoteAxisDn.Text = "Larger";
            cmdQuoteAxisDn.UseVisualStyleBackColor = false;
            // 
            // cmdQuoteAxisUp
            // 
            cmdQuoteAxisUp.BackColor = SystemColors.Control;
            cmdQuoteAxisUp.Cursor = Cursors.Default;
            cmdQuoteAxisUp.ForeColor = SystemColors.ControlText;
            cmdQuoteAxisUp.Location = new Point(8, 12);
            cmdQuoteAxisUp.Name = "cmdQuoteAxisUp";
            cmdQuoteAxisUp.RightToLeft = RightToLeft.No;
            cmdQuoteAxisUp.Size = new Size(49, 21);
            cmdQuoteAxisUp.TabIndex = 32;
            cmdQuoteAxisUp.Text = "Smaller";
            cmdQuoteAxisUp.UseVisualStyleBackColor = false;
            // 
            // fraActions
            // 
            fraActions.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            fraActions.Controls.Add(Label2);
            fraActions.Controls.Add(nudAccuracy);
            fraActions.Controls.Add(chkDVWap);
            fraActions.Controls.Add(Label1);
            fraActions.Controls.Add(cboLimit);
            fraActions.Controls.Add(chkDPL);
            fraActions.Controls.Add(cmdClone);
            fraActions.Controls.Add(tmrUpdate);
            fraActions.Controls.Add(cmdRedraw);
            fraActions.Controls.Add(cmdInfo);
            fraActions.Location = new Point(274, 410);
            fraActions.Name = "fraActions";
            fraActions.Size = new Size(606, 41);
            fraActions.TabIndex = 52;
            fraActions.TabStop = false;
            // 
            // Label2
            // 
            Label2.AutoSize = true;
            Label2.Location = new Point(451, 18);
            Label2.Name = "Label2";
            Label2.Size = new Size(28, 13);
            Label2.TabIndex = 62;
            Label2.Text = "PL%";
            // 
            // nudAccuracy
            // 
            nudAccuracy.Location = new Point(485, 14);
            nudAccuracy.Maximum = new decimal(new int[] { 50, 0, 0, 0 });
            nudAccuracy.Name = "nudAccuracy";
            nudAccuracy.Size = new Size(41, 20);
            nudAccuracy.TabIndex = 61;
            nudAccuracy.Value = new decimal(new int[] { 5, 0, 0, 0 });
            // 
            // chkDVWap
            // 
            chkDVWap.AutoSize = true;
            chkDVWap.Location = new Point(284, 16);
            chkDVWap.Name = "chkDVWap";
            chkDVWap.Size = new Size(59, 17);
            chkDVWap.TabIndex = 60;
            chkDVWap.Text = "DWAP";
            chkDVWap.UseVisualStyleBackColor = true;
            // 
            // Label1
            // 
            Label1.AutoSize = true;
            Label1.Location = new Point(6, 16);
            Label1.Name = "Label1";
            Label1.Size = new Size(28, 13);
            Label1.TabIndex = 59;
            Label1.Text = "Bars";
            // 
            // cboLimit
            // 
            cboLimit.BackColor = SystemColors.Window;
            cboLimit.Cursor = Cursors.Default;
            cboLimit.DropDownStyle = ComboBoxStyle.DropDownList;
            cboLimit.ForeColor = SystemColors.WindowText;
            cboLimit.Location = new Point(40, 12);
            cboLimit.Name = "cboLimit";
            cboLimit.RightToLeft = RightToLeft.No;
            cboLimit.Size = new Size(47, 21);
            cboLimit.TabIndex = 58;
            // 
            // chkDPL
            // 
            chkDPL.AutoSize = true;
            chkDPL.Location = new Point(231, 16);
            chkDPL.Name = "chkDPL";
            chkDPL.Size = new Size(47, 17);
            chkDPL.TabIndex = 55;
            chkDPL.Text = "DPL";
            chkDPL.UseVisualStyleBackColor = true;
            // 
            // tmrUpdate
            // 
            tmrUpdate.Caption = "Timer";
            tmrUpdate.Enabled = false;
            tmrUpdate.Interval = 100000000;
            tmrUpdate.Location = new Point(341, 12);
            tmrUpdate.Name = "tmrUpdate";
            tmrUpdate.Size = new Size(104, 25);
            tmrUpdate.TabIndex = 54;
            // 
            // grpChart
            // 
            grpChart.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;

            grpChart.Controls.Add(hscDate);
            grpChart.Controls.Add(xscStock);
            grpChart.Location = new Point(9, 40);
            grpChart.Name = "grpChart";
            grpChart.Size = new Size(871, 368);
            grpChart.TabIndex = 53;
            grpChart.TabStop = false;
            // 
            // xscStock
            // 
            xscStock.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;

            xscStock.BackColor = Color.White;
            xscStock.BackfillDuration = 0;
            xscStock.BorderStyle = BorderStyle.FixedSingle;
            xscStock.ChartMode = TimeMode.Tick;
            xscStock.ChartUnit = TimeFrame.Tick;
            xscStock.EnableQuoteTip = true;
            xscStock.LevelHitPrecision = 0.005f;
            xscStock.Location = new Point(3, 10);
            xscStock.Name = "xscStock";
            xscStock.PriceLabeling = LevelLabel.Bands;
            xscStock.Security = (Stock.SecurityInfo)null;
            xscStock.ShowCallbackMenuItems = false;
            xscStock.ShowFiblines = false;
            xscStock.SimpleMode = false;
            xscStock.Size = new Size(865, 335);
            xscStock.TabIndex = 44;
            // 
            // FChart
            // 
            AutoScaleDimensions = new SizeF(6.0f, 13.0f);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.Control;
            ClientSize = new Size(890, 453);
            Controls.Add(fraOptions);
            Controls.Add(fraDaily);
            Controls.Add(fraIntra);
            Controls.Add(grpChart);
            Controls.Add(fraActions);
            Controls.Add(fraZoom);
            Cursor = Cursors.Default;
            Icon = (Icon)resources.GetObject("$this.Icon");
            Location = new Point(100, 25);
            Name = "FChart";
            RightToLeft = RightToLeft.No;
            ShowInTaskbar = false;
            Text = "Chart";
            fraOptions.ResumeLayout(false);
            fraOptions.PerformLayout();
            fraDaily.ResumeLayout(false);
            fraDaily.PerformLayout();
            fraIntra.ResumeLayout(false);
            fraIntra.PerformLayout();
            fraZoom.ResumeLayout(false);
            fraActions.ResumeLayout(false);
            fraActions.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudAccuracy).EndInit();
            grpChart.ResumeLayout(false);
            Load += new EventHandler(FChart_Load);
            FormClosed += new FormClosedEventHandler(FChart_FormClosed);
            SizeChanged += new EventHandler(FChart_SizeChanged);
            ResumeLayout(false);

        }
        public Button cmdInfo;
        public Button cmdRedraw;
        public HScrollBar hscDate;
        internal Stock.ChartControl xscStock;
        public GroupBox fraOptions;
        public ComboBox cboPeriods;
        public RadioButton _optDayOpt_1;
        public RadioButton _optDayOpt_0;
        public ComboBox cboChartStyles;
        public GroupBox fraDaily;
        public RadioButton _optDays_0;
        public ComboBox cboDays;
        public RadioButton _optDays_6;
        public RadioButton _optDays_5;
        public RadioButton _optDays_4;
        public RadioButton _optDays_3;
        public RadioButton _optDays_2;
        public RadioButton _optDays_1;
        public GroupBox fraIntra;
        public RadioButton _optIntra_1;
        public RadioButton _optIntra_2;
        public RadioButton _optIntra_3;
        public RadioButton _optIntra_4;
        public RadioButton _optIntra_5;
        public RadioButton _optIntra_6;
        public ComboBox cboIntra;
        public RadioButton _optIntra_0;
        public GroupBox fraZoom;
        public Button cmdQuoteAxisDn;
        public Button cmdQuoteAxisUp;
        public Button cmdClone;
        internal GroupBox fraActions;
        internal GroupBox grpChart;
        internal AdjustableTimer tmrUpdate;
        internal UI.DateSelector dsDate;
        internal CheckBox chkDPL;
        public ComboBox cboLimit;
        internal Label Label1;
        internal CheckBox chkDVWap;
        internal Label Label2;
        internal NumericUpDown nudAccuracy;
        #endregion

    }
}
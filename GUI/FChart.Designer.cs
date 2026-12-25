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
            m_InfoTip = new ToolTip(components);
            cmdInfo = new Button();
            cmdRedraw = new Button();
            hscDate = new HScrollBar();
            fraOptions = new GroupBox();
            cboPeriods = new ComboBox();
            _optDayOpt_1 = new RadioButton();
            _optDayOpt_0 = new RadioButton();
            cboChartStyles = new ComboBox();
            dsDate = new DateSelector();
            fraDaily = new GroupBox();
            _optDays_0 = new RadioButton();
            cboDays = new ComboBox();
            _optDays_6 = new RadioButton();
            _optDays_5 = new RadioButton();
            _optDays_4 = new RadioButton();
            _optDays_3 = new RadioButton();
            _optDays_2 = new RadioButton();
            _optDays_1 = new RadioButton();
            fraIntra = new GroupBox();
            _optIntra_1 = new RadioButton();
            _optIntra_2 = new RadioButton();
            _optIntra_3 = new RadioButton();
            _optIntra_4 = new RadioButton();
            _optIntra_5 = new RadioButton();
            _optIntra_6 = new RadioButton();
            _optIntra_0 = new RadioButton();
            cboIntra = new ComboBox();
            cmdClone = new Button();
            fraZoom = new GroupBox();
            cmdQuoteAxisDn = new Button();
            cmdQuoteAxisUp = new Button();
            fraActions = new GroupBox();
            Label2 = new Label();
            nudAccuracy = new NumericUpDown();
            chkDVWap = new CheckBox();
            Label1 = new Label();
            cboLimit = new ComboBox();
            chkDPL = new CheckBox();
            tmrUpdate = new AdjustableTimer();
            grpChart = new GroupBox();
            tlrDateRange = new TimelineRangeControl();
            xscStock = new ChartControl();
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
            cmdInfo.ForeColor = SystemColors.ControlText;
            cmdInfo.Location = new Point(108, 13);
            cmdInfo.Margin = new Padding(4, 3, 4, 3);
            cmdInfo.Name = "cmdInfo";
            cmdInfo.RightToLeft = RightToLeft.No;
            cmdInfo.Size = new Size(74, 28);
            cmdInfo.TabIndex = 42;
            cmdInfo.Text = "Info";
            cmdInfo.UseVisualStyleBackColor = false;
            cmdInfo.Click += cmdInfo_Click;
            cmdInfo.MouseDown += cmdInfo_MouseDown;
            // 
            // cmdRedraw
            // 
            cmdRedraw.BackColor = SystemColors.Control;
            cmdRedraw.ForeColor = SystemColors.ControlText;
            cmdRedraw.Location = new Point(626, 14);
            cmdRedraw.Margin = new Padding(4, 3, 4, 3);
            cmdRedraw.Name = "cmdRedraw";
            cmdRedraw.RightToLeft = RightToLeft.No;
            cmdRedraw.Size = new Size(74, 28);
            cmdRedraw.TabIndex = 40;
            cmdRedraw.Text = "Refresh";
            cmdRedraw.UseVisualStyleBackColor = false;
            cmdRedraw.Click += cmdRedraw_Click;
            // 
            // hscDate
            // 
            hscDate.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            hscDate.Location = new Point(4, 529);
            hscDate.Maximum = 30;
            hscDate.Name = "hscDate";
            hscDate.Size = new Size(1037, 17);
            hscDate.TabIndex = 43;
            // 
            // fraOptions
            // 
            fraOptions.BackColor = SystemColors.Control;
            fraOptions.Controls.Add(cboPeriods);
            fraOptions.Controls.Add(_optDayOpt_1);
            fraOptions.Controls.Add(_optDayOpt_0);
            fraOptions.Controls.Add(cboChartStyles);
            fraOptions.ForeColor = SystemColors.ControlText;
            fraOptions.Location = new Point(10, 4);
            fraOptions.Margin = new Padding(4, 3, 4, 3);
            fraOptions.Name = "fraOptions";
            fraOptions.Padding = new Padding(4, 3, 4, 3);
            fraOptions.RightToLeft = RightToLeft.No;
            fraOptions.Size = new Size(295, 44);
            fraOptions.TabIndex = 45;
            fraOptions.TabStop = false;
            // 
            // cboPeriods
            // 
            cboPeriods.BackColor = SystemColors.Window;
            cboPeriods.DropDownStyle = ComboBoxStyle.DropDownList;
            cboPeriods.ForeColor = SystemColors.WindowText;
            cboPeriods.Location = new Point(103, 14);
            cboPeriods.Margin = new Padding(4, 3, 4, 3);
            cboPeriods.Name = "cboPeriods";
            cboPeriods.RightToLeft = RightToLeft.No;
            cboPeriods.Size = new Size(75, 23);
            cboPeriods.TabIndex = 30;
            cboPeriods.SelectedIndexChanged += cboPeriods_SelectedIndexChanged;
            // 
            // _optDayOpt_1
            // 
            _optDayOpt_1.AutoSize = true;
            _optDayOpt_1.BackColor = SystemColors.Control;
            _optDayOpt_1.ForeColor = SystemColors.ControlText;
            _optDayOpt_1.Location = new Point(239, 15);
            _optDayOpt_1.Margin = new Padding(4, 3, 4, 3);
            _optDayOpt_1.Name = "_optDayOpt_1";
            _optDayOpt_1.RightToLeft = RightToLeft.No;
            _optDayOpt_1.Size = new Size(49, 19);
            _optDayOpt_1.TabIndex = 15;
            _optDayOpt_1.TabStop = true;
            _optDayOpt_1.Text = "Intra";
            _optDayOpt_1.UseVisualStyleBackColor = false;
            _optDayOpt_1.CheckedChanged += optDayOpt1_CheckedChanged;
            // 
            // _optDayOpt_0
            // 
            _optDayOpt_0.AutoSize = true;
            _optDayOpt_0.BackColor = SystemColors.Control;
            _optDayOpt_0.Checked = true;
            _optDayOpt_0.ForeColor = SystemColors.ControlText;
            _optDayOpt_0.Location = new Point(186, 14);
            _optDayOpt_0.Margin = new Padding(4, 3, 4, 3);
            _optDayOpt_0.Name = "_optDayOpt_0";
            _optDayOpt_0.RightToLeft = RightToLeft.No;
            _optDayOpt_0.Size = new Size(45, 19);
            _optDayOpt_0.TabIndex = 14;
            _optDayOpt_0.TabStop = true;
            _optDayOpt_0.Text = "Day";
            _optDayOpt_0.UseVisualStyleBackColor = false;
            _optDayOpt_0.CheckedChanged += optDayOpt0_CheckedChanged;
            // 
            // cboChartStyles
            // 
            cboChartStyles.BackColor = SystemColors.Window;
            cboChartStyles.DropDownStyle = ComboBoxStyle.DropDownList;
            cboChartStyles.ForeColor = SystemColors.WindowText;
            cboChartStyles.Location = new Point(9, 14);
            cboChartStyles.Margin = new Padding(4, 3, 4, 3);
            cboChartStyles.Name = "cboChartStyles";
            cboChartStyles.RightToLeft = RightToLeft.No;
            cboChartStyles.Size = new Size(89, 23);
            cboChartStyles.TabIndex = 12;
            cboChartStyles.SelectedIndexChanged += cboChartStyles_SelectedIndexChanged;
            // 
            // dsDate
            // 
            dsDate.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            dsDate.Location = new Point(920, 19);
            dsDate.Margin = new Padding(5, 3, 5, 3);
            dsDate.Name = "dsDate";
            dsDate.Size = new Size(137, 27);
            dsDate.TabIndex = 54;
            dsDate.ValueChanged += dsDate_ValueChanged;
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
            fraDaily.Location = new Point(327, 5);
            fraDaily.Margin = new Padding(4, 3, 4, 3);
            fraDaily.Name = "fraDaily";
            fraDaily.Padding = new Padding(4, 3, 4, 3);
            fraDaily.RightToLeft = RightToLeft.No;
            fraDaily.Size = new Size(584, 44);
            fraDaily.TabIndex = 46;
            fraDaily.TabStop = false;
            // 
            // _optDays_0
            // 
            _optDays_0.AutoSize = true;
            _optDays_0.BackColor = SystemColors.Control;
            _optDays_0.ForeColor = SystemColors.ControlText;
            _optDays_0.Location = new Point(7, 17);
            _optDays_0.Margin = new Padding(4, 3, 4, 3);
            _optDays_0.Name = "_optDays_0";
            _optDays_0.RightToLeft = RightToLeft.No;
            _optDays_0.Size = new Size(59, 19);
            _optDays_0.TabIndex = 8;
            _optDays_0.TabStop = true;
            _optDays_0.Text = "2 mon";
            _optDays_0.UseVisualStyleBackColor = false;
            _optDays_0.CheckedChanged += optDays_CheckedChanged;
            // 
            // cboDays
            // 
            cboDays.BackColor = SystemColors.Window;
            cboDays.DropDownStyle = ComboBoxStyle.DropDownList;
            cboDays.ForeColor = SystemColors.WindowText;
            cboDays.Location = new Point(509, 13);
            cboDays.Margin = new Padding(4, 3, 4, 3);
            cboDays.Name = "cboDays";
            cboDays.RightToLeft = RightToLeft.No;
            cboDays.Size = new Size(70, 23);
            cboDays.TabIndex = 7;
            cboDays.SelectedIndexChanged += cboDays_SelectedIndexChanged;
            // 
            // _optDays_6
            // 
            _optDays_6.AutoSize = true;
            _optDays_6.BackColor = SystemColors.Control;
            _optDays_6.ForeColor = SystemColors.ControlText;
            _optDays_6.Location = new Point(434, 17);
            _optDays_6.Margin = new Padding(4, 3, 4, 3);
            _optDays_6.Name = "_optDays_6";
            _optDays_6.RightToLeft = RightToLeft.No;
            _optDays_6.Size = new Size(39, 19);
            _optDays_6.TabIndex = 6;
            _optDays_6.TabStop = true;
            _optDays_6.Text = "All";
            _optDays_6.UseVisualStyleBackColor = false;
            _optDays_6.CheckedChanged += optDays_CheckedChanged;
            // 
            // _optDays_5
            // 
            _optDays_5.AutoSize = true;
            _optDays_5.BackColor = SystemColors.Control;
            _optDays_5.ForeColor = SystemColors.ControlText;
            _optDays_5.Location = new Point(359, 18);
            _optDays_5.Margin = new Padding(4, 3, 4, 3);
            _optDays_5.Name = "_optDays_5";
            _optDays_5.RightToLeft = RightToLeft.No;
            _optDays_5.Size = new Size(67, 19);
            _optDays_5.TabIndex = 5;
            _optDays_5.TabStop = true;
            _optDays_5.Text = "10 years";
            _optDays_5.UseVisualStyleBackColor = false;
            _optDays_5.CheckedChanged += optDays_CheckedChanged;
            // 
            // _optDays_4
            // 
            _optDays_4.AutoSize = true;
            _optDays_4.BackColor = SystemColors.Control;
            _optDays_4.ForeColor = SystemColors.ControlText;
            _optDays_4.Location = new Point(292, 18);
            _optDays_4.Margin = new Padding(4, 3, 4, 3);
            _optDays_4.Name = "_optDays_4";
            _optDays_4.RightToLeft = RightToLeft.No;
            _optDays_4.Size = new Size(58, 19);
            _optDays_4.TabIndex = 4;
            _optDays_4.TabStop = true;
            _optDays_4.Text = "5years";
            _optDays_4.UseVisualStyleBackColor = false;
            _optDays_4.CheckedChanged += optDays_CheckedChanged;
            // 
            // _optDays_3
            // 
            _optDays_3.AutoSize = true;
            _optDays_3.BackColor = SystemColors.Control;
            _optDays_3.Checked = true;
            _optDays_3.ForeColor = SystemColors.ControlText;
            _optDays_3.Location = new Point(224, 17);
            _optDays_3.Margin = new Padding(4, 3, 4, 3);
            _optDays_3.Name = "_optDays_3";
            _optDays_3.RightToLeft = RightToLeft.No;
            _optDays_3.Size = new Size(63, 19);
            _optDays_3.TabIndex = 3;
            _optDays_3.TabStop = true;
            _optDays_3.Text = "36 mos";
            _optDays_3.UseVisualStyleBackColor = false;
            _optDays_3.CheckedChanged += optDays_CheckedChanged;
            // 
            // _optDays_2
            // 
            _optDays_2.AutoSize = true;
            _optDays_2.BackColor = SystemColors.Control;
            _optDays_2.ForeColor = SystemColors.ControlText;
            _optDays_2.Location = new Point(149, 17);
            _optDays_2.Margin = new Padding(4, 3, 4, 3);
            _optDays_2.Name = "_optDays_2";
            _optDays_2.RightToLeft = RightToLeft.No;
            _optDays_2.Size = new Size(63, 19);
            _optDays_2.TabIndex = 2;
            _optDays_2.TabStop = true;
            _optDays_2.Text = "12 mos";
            _optDays_2.UseVisualStyleBackColor = false;
            _optDays_2.CheckedChanged += optDays_CheckedChanged;
            // 
            // _optDays_1
            // 
            _optDays_1.AutoSize = true;
            _optDays_1.BackColor = SystemColors.Control;
            _optDays_1.ForeColor = SystemColors.ControlText;
            _optDays_1.Location = new Point(75, 17);
            _optDays_1.Margin = new Padding(4, 3, 4, 3);
            _optDays_1.Name = "_optDays_1";
            _optDays_1.RightToLeft = RightToLeft.No;
            _optDays_1.Size = new Size(57, 19);
            _optDays_1.TabIndex = 1;
            _optDays_1.TabStop = true;
            _optDays_1.Text = "6 mos";
            _optDays_1.UseVisualStyleBackColor = false;
            _optDays_1.CheckedChanged += optDays_CheckedChanged;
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
            fraIntra.Location = new Point(327, 3);
            fraIntra.Margin = new Padding(4, 3, 4, 3);
            fraIntra.Name = "fraIntra";
            fraIntra.Padding = new Padding(4, 3, 4, 3);
            fraIntra.RightToLeft = RightToLeft.No;
            fraIntra.Size = new Size(584, 44);
            fraIntra.TabIndex = 47;
            fraIntra.TabStop = false;
            // 
            // _optIntra_1
            // 
            _optIntra_1.AutoSize = true;
            _optIntra_1.BackColor = SystemColors.Control;
            _optIntra_1.ForeColor = SystemColors.ControlText;
            _optIntra_1.Location = new Point(147, 17);
            _optIntra_1.Margin = new Padding(4, 3, 4, 3);
            _optIntra_1.Name = "_optIntra_1";
            _optIntra_1.RightToLeft = RightToLeft.No;
            _optIntra_1.Size = new Size(58, 19);
            _optIntra_1.TabIndex = 24;
            _optIntra_1.TabStop = true;
            _optIntra_1.Text = "5 days";
            _optIntra_1.UseVisualStyleBackColor = false;
            _optIntra_1.CheckedChanged += optIntra_CheckedChanged;
            // 
            // _optIntra_2
            // 
            _optIntra_2.AutoSize = true;
            _optIntra_2.BackColor = SystemColors.Control;
            _optIntra_2.Checked = true;
            _optIntra_2.ForeColor = SystemColors.ControlText;
            _optIntra_2.Location = new Point(219, 17);
            _optIntra_2.Margin = new Padding(4, 3, 4, 3);
            _optIntra_2.Name = "_optIntra_2";
            _optIntra_2.RightToLeft = RightToLeft.No;
            _optIntra_2.Size = new Size(64, 19);
            _optIntra_2.TabIndex = 23;
            _optIntra_2.TabStop = true;
            _optIntra_2.Text = "10 days";
            _optIntra_2.UseVisualStyleBackColor = false;
            _optIntra_2.CheckedChanged += optIntra_CheckedChanged;
            // 
            // _optIntra_3
            // 
            _optIntra_3.AutoSize = true;
            _optIntra_3.BackColor = SystemColors.Control;
            _optIntra_3.ForeColor = SystemColors.ControlText;
            _optIntra_3.Location = new Point(7, 17);
            _optIntra_3.Margin = new Padding(4, 3, 4, 3);
            _optIntra_3.Name = "_optIntra_3";
            _optIntra_3.RightToLeft = RightToLeft.No;
            _optIntra_3.Size = new Size(54, 19);
            _optIntra_3.TabIndex = 22;
            _optIntra_3.TabStop = true;
            _optIntra_3.Text = "1 Day";
            _optIntra_3.UseVisualStyleBackColor = false;
            _optIntra_3.CheckedChanged += optIntra_CheckedChanged;
            // 
            // _optIntra_4
            // 
            _optIntra_4.AutoSize = true;
            _optIntra_4.BackColor = SystemColors.Control;
            _optIntra_4.ForeColor = SystemColors.ControlText;
            _optIntra_4.Location = new Point(292, 17);
            _optIntra_4.Margin = new Padding(4, 3, 4, 3);
            _optIntra_4.Name = "_optIntra_4";
            _optIntra_4.RightToLeft = RightToLeft.No;
            _optIntra_4.Size = new Size(64, 19);
            _optIntra_4.TabIndex = 21;
            _optIntra_4.TabStop = true;
            _optIntra_4.Text = "15 days";
            _optIntra_4.UseVisualStyleBackColor = false;
            _optIntra_4.CheckedChanged += optIntra_CheckedChanged;
            // 
            // _optIntra_5
            // 
            _optIntra_5.AutoSize = true;
            _optIntra_5.BackColor = SystemColors.Control;
            _optIntra_5.ForeColor = SystemColors.ControlText;
            _optIntra_5.Location = new Point(359, 17);
            _optIntra_5.Margin = new Padding(4, 3, 4, 3);
            _optIntra_5.Name = "_optIntra_5";
            _optIntra_5.RightToLeft = RightToLeft.No;
            _optIntra_5.Size = new Size(64, 19);
            _optIntra_5.TabIndex = 20;
            _optIntra_5.TabStop = true;
            _optIntra_5.Text = "20 days";
            _optIntra_5.UseVisualStyleBackColor = false;
            _optIntra_5.CheckedChanged += optIntra_CheckedChanged;
            // 
            // _optIntra_6
            // 
            _optIntra_6.AutoSize = true;
            _optIntra_6.BackColor = SystemColors.Control;
            _optIntra_6.ForeColor = SystemColors.ControlText;
            _optIntra_6.Location = new Point(429, 17);
            _optIntra_6.Margin = new Padding(4, 3, 4, 3);
            _optIntra_6.Name = "_optIntra_6";
            _optIntra_6.RightToLeft = RightToLeft.No;
            _optIntra_6.Size = new Size(64, 19);
            _optIntra_6.TabIndex = 19;
            _optIntra_6.TabStop = true;
            _optIntra_6.Text = "45 days";
            _optIntra_6.UseVisualStyleBackColor = false;
            _optIntra_6.CheckedChanged += optIntra_CheckedChanged;
            // 
            // _optIntra_0
            // 
            _optIntra_0.AutoSize = true;
            _optIntra_0.BackColor = SystemColors.Control;
            _optIntra_0.ForeColor = SystemColors.ControlText;
            _optIntra_0.Location = new Point(76, 17);
            _optIntra_0.Margin = new Padding(4, 3, 4, 3);
            _optIntra_0.Name = "_optIntra_0";
            _optIntra_0.RightToLeft = RightToLeft.No;
            _optIntra_0.Size = new Size(58, 19);
            _optIntra_0.TabIndex = 17;
            _optIntra_0.TabStop = true;
            _optIntra_0.Text = "2 days";
            _optIntra_0.UseVisualStyleBackColor = false;
            _optIntra_0.CheckedChanged += optIntra_CheckedChanged;
            // 
            // cboIntra
            // 
            cboIntra.BackColor = SystemColors.Window;
            cboIntra.DropDownStyle = ComboBoxStyle.DropDownList;
            cboIntra.ForeColor = SystemColors.WindowText;
            cboIntra.Location = new Point(509, 14);
            cboIntra.Margin = new Padding(4, 3, 4, 3);
            cboIntra.Name = "cboIntra";
            cboIntra.RightToLeft = RightToLeft.No;
            cboIntra.Size = new Size(70, 23);
            cboIntra.TabIndex = 18;
            cboIntra.SelectedIndexChanged += cboIntra_SelectedIndexChanged;
            // 
            // cmdClone
            // 
            cmdClone.BackColor = SystemColors.Control;
            cmdClone.ForeColor = SystemColors.ControlText;
            cmdClone.Location = new Point(189, 13);
            cmdClone.Margin = new Padding(4, 3, 4, 3);
            cmdClone.Name = "cmdClone";
            cmdClone.RightToLeft = RightToLeft.No;
            cmdClone.Size = new Size(74, 28);
            cmdClone.TabIndex = 51;
            cmdClone.Text = "Clone";
            cmdClone.UseVisualStyleBackColor = false;
            cmdClone.Click += cmdClone_Click;
            // 
            // fraZoom
            // 
            fraZoom.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            fraZoom.BackColor = SystemColors.Control;
            fraZoom.Controls.Add(cmdQuoteAxisDn);
            fraZoom.Controls.Add(cmdQuoteAxisUp);
            fraZoom.ForeColor = SystemColors.ControlText;
            fraZoom.Location = new Point(10, 600);
            fraZoom.Margin = new Padding(4, 3, 4, 3);
            fraZoom.Name = "fraZoom";
            fraZoom.Padding = new Padding(4, 3, 4, 3);
            fraZoom.RightToLeft = RightToLeft.No;
            fraZoom.Size = new Size(149, 47);
            fraZoom.TabIndex = 49;
            fraZoom.TabStop = false;
            // 
            // cmdQuoteAxisDn
            // 
            cmdQuoteAxisDn.BackColor = SystemColors.Control;
            cmdQuoteAxisDn.ForeColor = SystemColors.ControlText;
            cmdQuoteAxisDn.Location = new Point(75, 14);
            cmdQuoteAxisDn.Margin = new Padding(4, 3, 4, 3);
            cmdQuoteAxisDn.Name = "cmdQuoteAxisDn";
            cmdQuoteAxisDn.RightToLeft = RightToLeft.No;
            cmdQuoteAxisDn.Size = new Size(57, 24);
            cmdQuoteAxisDn.TabIndex = 33;
            cmdQuoteAxisDn.Text = "Larger";
            cmdQuoteAxisDn.UseVisualStyleBackColor = false;
            cmdQuoteAxisDn.Click += cmdQuoteAxisDn_Click;
            // 
            // cmdQuoteAxisUp
            // 
            cmdQuoteAxisUp.BackColor = SystemColors.Control;
            cmdQuoteAxisUp.ForeColor = SystemColors.ControlText;
            cmdQuoteAxisUp.Location = new Point(9, 14);
            cmdQuoteAxisUp.Margin = new Padding(4, 3, 4, 3);
            cmdQuoteAxisUp.Name = "cmdQuoteAxisUp";
            cmdQuoteAxisUp.RightToLeft = RightToLeft.No;
            cmdQuoteAxisUp.Size = new Size(57, 24);
            cmdQuoteAxisUp.TabIndex = 32;
            cmdQuoteAxisUp.Text = "Smaller";
            cmdQuoteAxisUp.UseVisualStyleBackColor = false;
            cmdQuoteAxisUp.Click += cmdQuoteAxisUp_Click;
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
            fraActions.Location = new Point(348, 600);
            fraActions.Margin = new Padding(4, 3, 4, 3);
            fraActions.Name = "fraActions";
            fraActions.Padding = new Padding(4, 3, 4, 3);
            fraActions.Size = new Size(707, 47);
            fraActions.TabIndex = 52;
            fraActions.TabStop = false;
            // 
            // Label2
            // 
            Label2.AutoSize = true;
            Label2.Location = new Point(526, 21);
            Label2.Margin = new Padding(4, 0, 4, 0);
            Label2.Name = "Label2";
            Label2.Size = new Size(30, 15);
            Label2.TabIndex = 62;
            Label2.Text = "PL%";
            // 
            // nudAccuracy
            // 
            nudAccuracy.Location = new Point(566, 16);
            nudAccuracy.Margin = new Padding(4, 3, 4, 3);
            nudAccuracy.Maximum = new decimal(new int[] { 50, 0, 0, 0 });
            nudAccuracy.Name = "nudAccuracy";
            nudAccuracy.Size = new Size(48, 23);
            nudAccuracy.TabIndex = 61;
            nudAccuracy.Value = new decimal(new int[] { 5, 0, 0, 0 });
            nudAccuracy.ValueChanged += nudAccuracy_ValueChanged;
            // 
            // chkDVWap
            // 
            chkDVWap.AutoSize = true;
            chkDVWap.Location = new Point(331, 18);
            chkDVWap.Margin = new Padding(4, 3, 4, 3);
            chkDVWap.Name = "chkDVWap";
            chkDVWap.Size = new Size(60, 19);
            chkDVWap.TabIndex = 60;
            chkDVWap.Text = "DWAP";
            chkDVWap.UseVisualStyleBackColor = true;
            chkDVWap.CheckedChanged += chkVWap_CheckedChanged;
            // 
            // Label1
            // 
            Label1.AutoSize = true;
            Label1.Location = new Point(7, 18);
            Label1.Margin = new Padding(4, 0, 4, 0);
            Label1.Name = "Label1";
            Label1.Size = new Size(29, 15);
            Label1.TabIndex = 59;
            Label1.Text = "Bars";
            // 
            // cboLimit
            // 
            cboLimit.BackColor = SystemColors.Window;
            cboLimit.DropDownStyle = ComboBoxStyle.DropDownList;
            cboLimit.ForeColor = SystemColors.WindowText;
            cboLimit.Location = new Point(47, 14);
            cboLimit.Margin = new Padding(4, 3, 4, 3);
            cboLimit.Name = "cboLimit";
            cboLimit.RightToLeft = RightToLeft.No;
            cboLimit.Size = new Size(54, 23);
            cboLimit.TabIndex = 58;
            cboLimit.SelectedIndexChanged += cboLimit_SelectedIndexChanged;
            // 
            // chkDPL
            // 
            chkDPL.AutoSize = true;
            chkDPL.Location = new Point(270, 18);
            chkDPL.Margin = new Padding(4, 3, 4, 3);
            chkDPL.Name = "chkDPL";
            chkDPL.Size = new Size(47, 19);
            chkDPL.TabIndex = 55;
            chkDPL.Text = "DPL";
            chkDPL.UseVisualStyleBackColor = true;
            chkDPL.CheckedChanged += chkDPL_CheckedChanged;
            // 
            // tmrUpdate
            // 
            tmrUpdate.Location = new Point(398, 14);
            tmrUpdate.Margin = new Padding(5, 3, 5, 3);
            tmrUpdate.Name = "tmrUpdate";
            tmrUpdate.Size = new Size(116, 27);
            tmrUpdate.TabIndex = 54;
            tmrUpdate.Tick += tmrUpdate_Tick;
            // 
            // grpChart
            // 
            grpChart.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            grpChart.Controls.Add(tlrDateRange);
            grpChart.Controls.Add(hscDate);
            grpChart.Controls.Add(xscStock);
            grpChart.Location = new Point(10, 46);
            grpChart.Margin = new Padding(4, 3, 4, 3);
            grpChart.Name = "grpChart";
            grpChart.Padding = new Padding(4, 3, 4, 3);
            grpChart.Size = new Size(1044, 552);
            grpChart.TabIndex = 53;
            grpChart.TabStop = false;
            // 
            // tlrDateRange
            // 
            tlrDateRange.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            tlrDateRange.BackColor = Color.White;
            tlrDateRange.Font = new Font("Segoe UI", 8.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            tlrDateRange.Location = new Point(4, 486);
            tlrDateRange.MinimumSize = new Size(300, 40);
            tlrDateRange.Name = "tlrDateRange";
            tlrDateRange.Size = new Size(1037, 40);
            tlrDateRange.TabIndex = 45;
            tlrDateRange.Theme = TimelineTheme.Light;
            // 
            // xscStock
            // 
            xscStock.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            xscStock.BackColor = Color.White;
            xscStock.BorderStyle = BorderStyle.FixedSingle;
            xscStock.Location = new Point(4, 12);
            xscStock.Margin = new Padding(4, 3, 4, 3);
            xscStock.Name = "xscStock";
            xscStock.Size = new Size(1037, 468);
            xscStock.TabIndex = 44;
            xscStock.Backfill += xscStock_Backfill;
            // 
            // FChart
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.Control;
            ClientSize = new Size(1066, 650);
            Controls.Add(dsDate);
            Controls.Add(fraOptions);
            Controls.Add(fraDaily);
            Controls.Add(fraIntra);
            Controls.Add(grpChart);
            Controls.Add(fraActions);
            Controls.Add(fraZoom);
            Location = new Point(100, 25);
            Margin = new Padding(4, 3, 4, 3);
            Name = "FChart";
            RightToLeft = RightToLeft.No;
            ShowInTaskbar = false;
            Text = "Chart";
            FormClosed += FChart_FormClosed;
            Load += FChart_Load;
            SizeChanged += FChart_SizeChanged;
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

        private TimelineRangeControl tlrDateRange;
    }
}
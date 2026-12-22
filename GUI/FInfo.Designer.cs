using System;
using System.Diagnostics;
using System.Drawing;
using System.Windows.Forms;
using Stock;
using UI;

namespace Blash
{
    internal partial class FInfo
    {
        #region Windows Form Designer generated code 
        [DebuggerNonUserCode()]
        public FInfo() : base()
        {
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
        public Button cmdUpdateData;
        public GroupBox Frame6;
        public Button cmdGetEarnDate;
        public Button cmdSaveEarnDate;
        public Label Label6;
        public GroupBox Frame1;
        public XDateRange xdrIntraday;
        public Button cmdDownloadQuotes;
        public GroupBox Frame2;
        public TabPage _tabStock_Data;
        public TabControl tabStock;
        public Button cmdClose;
        // NOTE: The following procedure is required by the Windows Form Designer
        // It can be modified using the Windows Form Designer.
        // Do not modify it using the code editor.
        [DebuggerStepThrough()]
        private void InitializeComponent()
        {
            var resources = new System.ComponentModel.ComponentResourceManager(typeof(FInfo));
            cmdUpdateData = new Button();
            cmdUpdateData.Click += new EventHandler(cmdUpdateData_Click);
            tabStock = new TabControl();
            _tabStock_Info = new TabPage();
            lblInfoBody = new Label();
            lblInfoTitle = new Label();
            _tabStock_Data = new TabPage();
            Frame6 = new GroupBox();
            txtLeverage3 = new TextBox();
            Label3 = new Label();
            txtLeverage2 = new TextBox();
            Label2 = new Label();
            Label1 = new Label();
            txtLeverage1 = new TextBox();
            cmdCalcPerformace = new Button();
            cmdCalcPerformace.Click += new EventHandler(cmdCalcPerformace_Click);
            drLeverage = new UI.XDateRange();
            Frame1 = new GroupBox();
            dtpDate = new DateTimePicker();
            cmdGetEarnDate = new Button();
            cmdGetEarnDate.Click += new EventHandler(cmdGetEarnDate_Click);
            cmdSaveEarnDate = new Button();
            cmdSaveEarnDate.Click += new EventHandler(cmdSaveEarnDate_Click);
            Label6 = new Label();
            Frame2 = new GroupBox();
            cboDPs = new ComboBox();
            cmdReLoadQuotes = new Button();
            cmdReLoadQuotes.Click += new EventHandler(cmdDeleteQuotes_Click);
            xdrIntraday = new UI.XDateRange();
            xdrIntraday.Change += xdrIntraday_Change;
            cmdDownloadQuotes = new Button();
            cmdDownloadQuotes.Click += new EventHandler(cmdIntra_Click);
            _tabStock_History = new TabPage();
            cmdSummary = new Button();
            lnkWebsite = new LinkLabel();
            lnkWebsite.LinkClicked += new LinkLabelLinkClickedEventHandler(lnkWebsite_LinkClicked);
            lvwHistoryTypes = new UI.ListViewEx();
            lvwHistoryTypes.ItemLeftClick += lvwHistoryTypes_ItemLeftClick;
            _lvwHistory_Type = new ColumnHeader();
            cmdGetData = new Button();
            cmdGetData.Click += new EventHandler(cmdGetData_Click);
            lvwHistoryValues = new ListView();
            _lvwHistory_Value = new ColumnHeader();
            _lvwHistory_Date = new ColumnHeader();
            _tabStock_BandTrend = new TabPage();
            GroupBox3 = new GroupBox();
            tvwBand = new TreeView();
            GroupBox2 = new GroupBox();
            tvwTrend = new TreeView();
            _tabStock_Backtesting = new TabPage();
            GroupBox1 = new GroupBox();
            cmdRun = new Button();
            cmdRun.Click += new EventHandler(cmdRun_Click);
            drBacktesting = new UI.XDateRange();
            Label4 = new Label();
            cboFreq = new ComboBox();
            lvxBackTesting = new UI.ListViewEx();
            _lvwBacktesting_Date = new ColumnHeader();
            _lvwBacktesting_Trend = new ColumnHeader();
            _lvwBacktesting_Length = new ColumnHeader();
            _lvwBacktesting_Neutral = new ColumnHeader();
            cmdClose = new Button();
            cmdClose.Click += new EventHandler(cmdClose_Click);
            cmdShowChart = new Button();
            cmdShowChart.Click += new EventHandler(cmdShowChart_Click);
            tabStock.SuspendLayout();
            _tabStock_Info.SuspendLayout();
            _tabStock_Data.SuspendLayout();
            Frame6.SuspendLayout();
            Frame1.SuspendLayout();
            Frame2.SuspendLayout();
            _tabStock_History.SuspendLayout();
            _tabStock_BandTrend.SuspendLayout();
            GroupBox3.SuspendLayout();
            GroupBox2.SuspendLayout();
            _tabStock_Backtesting.SuspendLayout();
            GroupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // cmdUpdateData
            // 
            cmdUpdateData.BackColor = SystemColors.Control;
            cmdUpdateData.Cursor = Cursors.Default;
            cmdUpdateData.ForeColor = SystemColors.ControlText;
            cmdUpdateData.Location = new Point(8, 386);
            cmdUpdateData.Name = "cmdUpdateData";
            cmdUpdateData.RightToLeft = RightToLeft.No;
            cmdUpdateData.Size = new Size(105, 33);
            cmdUpdateData.TabIndex = 11;
            cmdUpdateData.Text = "Update Data";
            cmdUpdateData.UseVisualStyleBackColor = false;
            // 
            // tabStock
            // 
            tabStock.Appearance = TabAppearance.FlatButtons;
            tabStock.Controls.Add(_tabStock_Info);
            tabStock.Controls.Add(_tabStock_Data);
            tabStock.Controls.Add(_tabStock_History);
            tabStock.Controls.Add(_tabStock_BandTrend);
            tabStock.Controls.Add(_tabStock_Backtesting);
            tabStock.ItemSize = new Size(42, 18);
            tabStock.Location = new Point(8, 16);
            tabStock.Name = "tabStock";
            tabStock.SelectedIndex = 0;
            tabStock.Size = new Size(449, 364);
            tabStock.TabIndex = 0;
            // 
            // _tabStock_Info
            // 
            _tabStock_Info.BackColor = Color.LightYellow;
            _tabStock_Info.Controls.Add(lblInfoBody);
            _tabStock_Info.Controls.Add(lblInfoTitle);
            _tabStock_Info.Location = new Point(4, 22);
            _tabStock_Info.Name = "_tabStock_Info";
            _tabStock_Info.Size = new Size(441, 338);
            _tabStock_Info.TabIndex = 3;
            _tabStock_Info.Text = "Info";
            _tabStock_Info.UseVisualStyleBackColor = true;
            // 
            // lblInfoBody
            // 
            lblInfoBody.Font = new Font("Courier New", 9.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblInfoBody.ForeColor = Color.Blue;
            lblInfoBody.Location = new Point(16, 55);
            lblInfoBody.Name = "lblInfoBody";
            lblInfoBody.Size = new Size(409, 239);
            lblInfoBody.TabIndex = 1;
            lblInfoBody.Text = "#infoBody";
            // 
            // lblInfoTitle
            // 
            lblInfoTitle.Font = new Font("Microsoft Sans Serif", 9.75f, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblInfoTitle.ForeColor = Color.Red;
            lblInfoTitle.Location = new Point(19, 18);
            lblInfoTitle.Name = "lblInfoTitle";
            lblInfoTitle.Size = new Size(406, 23);
            lblInfoTitle.TabIndex = 0;
            lblInfoTitle.Text = "Title";
            lblInfoTitle.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // _tabStock_Data
            // 
            _tabStock_Data.Controls.Add(Frame6);
            _tabStock_Data.Controls.Add(Frame1);
            _tabStock_Data.Controls.Add(Frame2);
            _tabStock_Data.Location = new Point(4, 22);
            _tabStock_Data.Name = "_tabStock_Data";
            _tabStock_Data.Size = new Size(441, 338);
            _tabStock_Data.TabIndex = 0;
            _tabStock_Data.Text = "Data";
            _tabStock_Data.UseVisualStyleBackColor = true;
            // 
            // Frame6
            // 
            Frame6.BackColor = SystemColors.Control;
            Frame6.Controls.Add(txtLeverage3);
            Frame6.Controls.Add(Label3);
            Frame6.Controls.Add(txtLeverage2);
            Frame6.Controls.Add(Label2);
            Frame6.Controls.Add(Label1);
            Frame6.Controls.Add(txtLeverage1);
            Frame6.Controls.Add(cmdCalcPerformace);
            Frame6.Controls.Add(drLeverage);
            Frame6.ForeColor = SystemColors.ControlText;
            Frame6.Location = new Point(12, 60);
            Frame6.Name = "Frame6";
            Frame6.RightToLeft = RightToLeft.No;
            Frame6.Size = new Size(413, 124);
            Frame6.TabIndex = 4;
            Frame6.TabStop = false;
            Frame6.Text = "Leveraged Performance";
            // 
            // txtLeverage3
            // 
            txtLeverage3.BorderStyle = BorderStyle.FixedSingle;
            txtLeverage3.Location = new Point(258, 80);
            txtLeverage3.Name = "txtLeverage3";
            txtLeverage3.Size = new Size(107, 20);
            txtLeverage3.TabIndex = 22;
            // 
            // Label3
            // 
            Label3.AutoSize = true;
            Label3.Location = new Point(229, 82);
            Label3.Name = "Label3";
            Label3.Size = new Size(26, 13);
            Label3.TabIndex = 21;
            Label3.Text = "3 X:";
            // 
            // txtLeverage2
            // 
            txtLeverage2.BorderStyle = BorderStyle.FixedSingle;
            txtLeverage2.Location = new Point(258, 54);
            txtLeverage2.Name = "txtLeverage2";
            txtLeverage2.Size = new Size(107, 20);
            txtLeverage2.TabIndex = 20;
            // 
            // Label2
            // 
            Label2.AutoSize = true;
            Label2.Location = new Point(229, 56);
            Label2.Name = "Label2";
            Label2.Size = new Size(26, 13);
            Label2.TabIndex = 19;
            Label2.Text = "2 X:";
            // 
            // Label1
            // 
            Label1.AutoSize = true;
            Label1.Location = new Point(229, 30);
            Label1.Name = "Label1";
            Label1.Size = new Size(26, 13);
            Label1.TabIndex = 18;
            Label1.Text = "1 X:";
            // 
            // txtLeverage1
            // 
            txtLeverage1.BorderStyle = BorderStyle.FixedSingle;
            txtLeverage1.Location = new Point(258, 27);
            txtLeverage1.Name = "txtLeverage1";
            txtLeverage1.Size = new Size(107, 20);
            txtLeverage1.TabIndex = 17;
            // 
            // cmdCalcPerformace
            // 
            cmdCalcPerformace.BackColor = SystemColors.Control;
            cmdCalcPerformace.Cursor = Cursors.Default;
            cmdCalcPerformace.ForeColor = SystemColors.ControlText;
            cmdCalcPerformace.Location = new Point(43, 93);
            cmdCalcPerformace.Name = "cmdCalcPerformace";
            cmdCalcPerformace.RightToLeft = RightToLeft.No;
            cmdCalcPerformace.Size = new Size(130, 21);
            cmdCalcPerformace.TabIndex = 16;
            cmdCalcPerformace.Text = "Calc Performance";
            cmdCalcPerformace.UseVisualStyleBackColor = false;
            // 
            // drLeverage
            // 
            drLeverage.BegDate = new DateTime(1753, 1, 1, 0, 0, 0, 0);
            drLeverage.Caption = "";
            drLeverage.EndDate = new DateTime(2006, 11, 5, 0, 0, 0, 0);
            drLeverage.Location = new Point(6, 18);
            drLeverage.MaxDate = new DateTime(9998, 12, 31, 0, 0, 0, 0);
            drLeverage.MinDate = new DateTime(1753, 1, 1, 0, 0, 0, 0);
            drLeverage.Name = "drLeverage";
            drLeverage.Size = new Size(189, 69);
            drLeverage.TabIndex = 15;
            // 
            // Frame1
            // 
            Frame1.BackColor = SystemColors.Control;
            Frame1.Controls.Add(dtpDate);
            Frame1.Controls.Add(cmdGetEarnDate);
            Frame1.Controls.Add(cmdSaveEarnDate);
            Frame1.Controls.Add(Label6);
            Frame1.ForeColor = SystemColors.ControlText;
            Frame1.Location = new Point(16, 3);
            Frame1.Name = "Frame1";
            Frame1.RightToLeft = RightToLeft.No;
            Frame1.Size = new Size(409, 51);
            Frame1.TabIndex = 6;
            Frame1.TabStop = false;
            Frame1.Text = "Earning Info";
            // 
            // dtpDate
            // 
            dtpDate.Format = DateTimePickerFormat.Short;
            dtpDate.Location = new Point(76, 22);
            dtpDate.Name = "dtpDate";
            dtpDate.Size = new Size(93, 20);
            dtpDate.TabIndex = 11;
            // 
            // cmdGetEarnDate
            // 
            cmdGetEarnDate.BackColor = SystemColors.Control;
            cmdGetEarnDate.Cursor = Cursors.Default;
            cmdGetEarnDate.ForeColor = SystemColors.ControlText;
            cmdGetEarnDate.Location = new Point(300, 21);
            cmdGetEarnDate.Name = "cmdGetEarnDate";
            cmdGetEarnDate.RightToLeft = RightToLeft.No;
            cmdGetEarnDate.Size = new Size(61, 21);
            cmdGetEarnDate.TabIndex = 10;
            cmdGetEarnDate.Text = "Get";
            cmdGetEarnDate.UseVisualStyleBackColor = false;
            // 
            // cmdSaveEarnDate
            // 
            cmdSaveEarnDate.BackColor = SystemColors.Control;
            cmdSaveEarnDate.Cursor = Cursors.Default;
            cmdSaveEarnDate.ForeColor = SystemColors.ControlText;
            cmdSaveEarnDate.Location = new Point(216, 21);
            cmdSaveEarnDate.Name = "cmdSaveEarnDate";
            cmdSaveEarnDate.RightToLeft = RightToLeft.No;
            cmdSaveEarnDate.Size = new Size(61, 21);
            cmdSaveEarnDate.TabIndex = 7;
            cmdSaveEarnDate.Text = "Save";
            cmdSaveEarnDate.UseVisualStyleBackColor = false;
            // 
            // Label6
            // 
            Label6.AutoSize = true;
            Label6.BackColor = SystemColors.Control;
            Label6.Cursor = Cursors.Default;
            Label6.ForeColor = SystemColors.ControlText;
            Label6.Location = new Point(12, 25);
            Label6.Name = "Label6";
            Label6.RightToLeft = RightToLeft.No;
            Label6.Size = new Size(58, 13);
            Label6.TabIndex = 9;
            Label6.Text = "Next Date:";
            // 
            // Frame2
            // 
            Frame2.BackColor = SystemColors.Control;
            Frame2.Controls.Add(cboDPs);
            Frame2.Controls.Add(cmdReLoadQuotes);
            Frame2.Controls.Add(xdrIntraday);
            Frame2.Controls.Add(cmdDownloadQuotes);
            Frame2.ForeColor = SystemColors.ControlText;
            Frame2.Location = new Point(12, 191);
            Frame2.Name = "Frame2";
            Frame2.RightToLeft = RightToLeft.No;
            Frame2.Size = new Size(413, 131);
            Frame2.TabIndex = 12;
            Frame2.TabStop = false;
            Frame2.Text = "Intra Quotes Download";
            // 
            // cboDPs
            // 
            cboDPs.DropDownStyle = ComboBoxStyle.DropDownList;
            cboDPs.FormattingEnabled = true;
            cboDPs.Location = new Point(20, 85);
            cboDPs.Name = "cboDPs";
            cboDPs.Size = new Size(120, 21);
            cboDPs.TabIndex = 18;
            // 
            // cmdReLoadQuotes
            // 
            cmdReLoadQuotes.BackColor = SystemColors.Control;
            cmdReLoadQuotes.Cursor = Cursors.Default;
            cmdReLoadQuotes.ForeColor = SystemColors.ControlText;
            cmdReLoadQuotes.Location = new Point(273, 85);
            cmdReLoadQuotes.Name = "cmdReLoadQuotes";
            cmdReLoadQuotes.RightToLeft = RightToLeft.No;
            cmdReLoadQuotes.Size = new Size(116, 21);
            cmdReLoadQuotes.TabIndex = 17;
            cmdReLoadQuotes.Text = "Reload Quotes";
            cmdReLoadQuotes.UseVisualStyleBackColor = false;
            // 
            // xdrIntraday
            // 
            xdrIntraday.BegDate = new DateTime(1753, 1, 1, 0, 0, 0, 0);
            xdrIntraday.Caption = "Select Date";
            xdrIntraday.EndDate = new DateTime(2006, 11, 5, 0, 0, 0, 0);
            xdrIntraday.Location = new Point(16, 18);
            xdrIntraday.MaxDate = new DateTime(9998, 12, 31, 0, 0, 0, 0);
            xdrIntraday.MinDate = new DateTime(1753, 1, 1, 0, 0, 0, 0);
            xdrIntraday.Name = "xdrIntraday";
            xdrIntraday.Size = new Size(373, 45);
            xdrIntraday.TabIndex = 14;
            // 
            // cmdDownloadQuotes
            // 
            cmdDownloadQuotes.BackColor = SystemColors.Control;
            cmdDownloadQuotes.Cursor = Cursors.Default;
            cmdDownloadQuotes.ForeColor = SystemColors.ControlText;
            cmdDownloadQuotes.Location = new Point(151, 85);
            cmdDownloadQuotes.Name = "cmdDownloadQuotes";
            cmdDownloadQuotes.RightToLeft = RightToLeft.No;
            cmdDownloadQuotes.Size = new Size(116, 21);
            cmdDownloadQuotes.TabIndex = 13;
            cmdDownloadQuotes.Text = "Download Quotes";
            cmdDownloadQuotes.UseVisualStyleBackColor = false;
            // 
            // _tabStock_History
            // 
            _tabStock_History.Controls.Add(cmdSummary);
            _tabStock_History.Controls.Add(lnkWebsite);
            _tabStock_History.Controls.Add(lvwHistoryTypes);
            _tabStock_History.Controls.Add(cmdGetData);
            _tabStock_History.Controls.Add(lvwHistoryValues);
            _tabStock_History.Location = new Point(4, 22);
            _tabStock_History.Name = "_tabStock_History";
            _tabStock_History.Size = new Size(441, 338);
            _tabStock_History.TabIndex = 4;
            _tabStock_History.Text = "History";
            _tabStock_History.UseVisualStyleBackColor = true;
            // 
            // cmdSummary
            // 
            cmdSummary.Enabled = false;
            cmdSummary.Location = new Point(353, 298);
            cmdSummary.Name = "cmdSummary";
            cmdSummary.Size = new Size(66, 22);
            cmdSummary.TabIndex = 16;
            cmdSummary.Text = "Summary...";
            cmdSummary.UseVisualStyleBackColor = true;
            // 
            // lnkWebsite
            // 
            lnkWebsite.AutoSize = true;
            lnkWebsite.Enabled = false;
            lnkWebsite.Location = new Point(207, 303);
            lnkWebsite.Name = "lnkWebsite";
            lnkWebsite.Size = new Size(43, 13);
            lnkWebsite.TabIndex = 15;
            lnkWebsite.TabStop = true;
            lnkWebsite.Text = "website";
            // 
            // lvwHistoryTypes
            // 
            lvwHistoryTypes.Columns.AddRange(new ColumnHeader[] { _lvwHistory_Type });
            lvwHistoryTypes.DefaultSortType = UI.ListViewExSortType.Automatic;
            lvwHistoryTypes.Location = new Point(25, 3);
            lvwHistoryTypes.Name = "lvwHistoryTypes";
            lvwHistoryTypes.Size = new Size(159, 285);
            lvwHistoryTypes.TabIndex = 14;
            lvwHistoryTypes.TooltipStyle = UI.ListViewExTooltipStyle.None;
            lvwHistoryTypes.UseCompatibleStateImageBehavior = false;
            lvwHistoryTypes.View = View.Details;
            // 
            // _lvwHistory_Type
            // 
            _lvwHistory_Type.Text = "Name";
            _lvwHistory_Type.Width = 133;
            // 
            // cmdGetData
            // 
            cmdGetData.BackColor = SystemColors.Control;
            cmdGetData.Cursor = Cursors.Default;
            cmdGetData.ForeColor = SystemColors.ControlText;
            cmdGetData.Location = new Point(52, 298);
            cmdGetData.Name = "cmdGetData";
            cmdGetData.RightToLeft = RightToLeft.No;
            cmdGetData.Size = new Size(121, 26);
            cmdGetData.TabIndex = 13;
            cmdGetData.Text = "Get Data";
            cmdGetData.UseVisualStyleBackColor = false;
            // 
            // lvwHistoryValues
            // 
            lvwHistoryValues.Columns.AddRange(new ColumnHeader[] { _lvwHistory_Value, _lvwHistory_Date });
            lvwHistoryValues.Location = new Point(201, 3);
            lvwHistoryValues.Name = "lvwHistoryValues";
            lvwHistoryValues.Size = new Size(218, 285);
            lvwHistoryValues.TabIndex = 1;
            lvwHistoryValues.UseCompatibleStateImageBehavior = false;
            lvwHistoryValues.View = View.Details;
            // 
            // _lvwHistory_Value
            // 
            _lvwHistory_Value.Text = "Value";
            _lvwHistory_Value.Width = 93;
            // 
            // _lvwHistory_Date
            // 
            _lvwHistory_Date.Text = "Date";
            _lvwHistory_Date.Width = 95;
            // 
            // _tabStock_BandTrend
            // 
            _tabStock_BandTrend.Controls.Add(GroupBox3);
            _tabStock_BandTrend.Controls.Add(GroupBox2);
            _tabStock_BandTrend.Location = new Point(4, 22);
            _tabStock_BandTrend.Name = "_tabStock_BandTrend";
            _tabStock_BandTrend.Padding = new Padding(3);
            _tabStock_BandTrend.Size = new Size(441, 338);
            _tabStock_BandTrend.TabIndex = 5;
            _tabStock_BandTrend.Text = "Band/Trend";
            _tabStock_BandTrend.UseVisualStyleBackColor = true;
            // 
            // GroupBox3
            // 
            GroupBox3.Controls.Add(tvwBand);
            GroupBox3.Location = new Point(6, 7);
            GroupBox3.Name = "GroupBox3";
            GroupBox3.Size = new Size(206, 325);
            GroupBox3.TabIndex = 18;
            GroupBox3.TabStop = false;
            GroupBox3.Text = "Band";
            // 
            // tvwBand
            // 
            tvwBand.Font = new Font("Courier New", 10.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
            tvwBand.Location = new Point(10, 17);
            tvwBand.Name = "tvwBand";
            tvwBand.Size = new Size(190, 301);
            tvwBand.TabIndex = 0;
            // 
            // GroupBox2
            // 
            GroupBox2.Controls.Add(tvwTrend);
            GroupBox2.Location = new Point(223, 6);
            GroupBox2.Name = "GroupBox2";
            GroupBox2.Size = new Size(206, 325);
            GroupBox2.TabIndex = 17;
            GroupBox2.TabStop = false;
            GroupBox2.Text = "Trend";
            // 
            // tvwTrend
            // 
            tvwTrend.Font = new Font("Courier New", 10.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
            tvwTrend.Location = new Point(10, 17);
            tvwTrend.Name = "tvwTrend";
            tvwTrend.Size = new Size(190, 301);
            tvwTrend.TabIndex = 0;
            // 
            // _tabStock_Backtesting
            // 
            _tabStock_Backtesting.Controls.Add(GroupBox1);
            _tabStock_Backtesting.Location = new Point(4, 22);
            _tabStock_Backtesting.Name = "_tabStock_Backtesting";
            _tabStock_Backtesting.Size = new Size(441, 338);
            _tabStock_Backtesting.TabIndex = 6;
            _tabStock_Backtesting.Text = "Backtesting";
            _tabStock_Backtesting.UseVisualStyleBackColor = true;
            // 
            // GroupBox1
            // 
            GroupBox1.Controls.Add(cmdRun);
            GroupBox1.Controls.Add(drBacktesting);
            GroupBox1.Controls.Add(Label4);
            GroupBox1.Controls.Add(cboFreq);
            GroupBox1.Controls.Add(lvxBackTesting);
            GroupBox1.Location = new Point(115, 5);
            GroupBox1.Name = "GroupBox1";
            GroupBox1.Size = new Size(211, 329);
            GroupBox1.TabIndex = 17;
            GroupBox1.TabStop = false;
            GroupBox1.Text = "Trend Tracing";
            // 
            // cmdRun
            // 
            cmdRun.Location = new Point(136, 19);
            cmdRun.Name = "cmdRun";
            cmdRun.Size = new Size(59, 20);
            cmdRun.TabIndex = 19;
            cmdRun.Text = "Run";
            cmdRun.UseVisualStyleBackColor = true;
            // 
            // drBacktesting
            // 
            drBacktesting.BegDate = new DateTime(1753, 1, 1, 0, 0, 0, 0);
            drBacktesting.Caption = "Select Date";
            drBacktesting.EndDate = new DateTime(2006, 11, 5, 0, 0, 0, 0);
            drBacktesting.Location = new Point(6, 46);
            drBacktesting.MaxDate = new DateTime(9998, 12, 31, 0, 0, 0, 0);
            drBacktesting.MinDate = new DateTime(1753, 1, 1, 0, 0, 0, 0);
            drBacktesting.Name = "drBacktesting";
            drBacktesting.Size = new Size(189, 69);
            drBacktesting.TabIndex = 18;
            // 
            // Label4
            // 
            Label4.AutoSize = true;
            Label4.Location = new Point(6, 22);
            Label4.Name = "Label4";
            Label4.Size = new Size(28, 13);
            Label4.TabIndex = 17;
            Label4.Text = "Freq";
            // 
            // cboFreq
            // 
            cboFreq.DropDownStyle = ComboBoxStyle.DropDownList;
            cboFreq.FormattingEnabled = true;
            cboFreq.Location = new Point(54, 19);
            cboFreq.Name = "cboFreq";
            cboFreq.Size = new Size(76, 21);
            cboFreq.TabIndex = 16;
            // 
            // lvxBackTesting
            // 
            lvxBackTesting.Columns.AddRange(new ColumnHeader[] { _lvwBacktesting_Date, _lvwBacktesting_Trend, _lvwBacktesting_Length, _lvwBacktesting_Neutral });
            lvxBackTesting.DefaultSortType = UI.ListViewExSortType.Automatic;
            lvxBackTesting.Location = new Point(6, 121);
            lvxBackTesting.Name = "lvxBackTesting";
            lvxBackTesting.Size = new Size(189, 200);
            lvxBackTesting.TabIndex = 15;
            lvxBackTesting.TooltipStyle = UI.ListViewExTooltipStyle.None;
            lvxBackTesting.UseCompatibleStateImageBehavior = false;
            lvxBackTesting.View = View.Details;
            // 
            // _lvwBacktesting_Date
            // 
            _lvwBacktesting_Date.Text = "Date";
            _lvwBacktesting_Date.Width = 55;
            // 
            // _lvwBacktesting_Trend
            // 
            _lvwBacktesting_Trend.Text = "Trend";
            _lvwBacktesting_Trend.TextAlign = HorizontalAlignment.Center;
            _lvwBacktesting_Trend.Width = 40;
            // 
            // _lvwBacktesting_Length
            // 
            _lvwBacktesting_Length.Text = "Len";
            _lvwBacktesting_Length.TextAlign = HorizontalAlignment.Center;
            _lvwBacktesting_Length.Width = 37;
            // 
            // _lvwBacktesting_Neutral
            // 
            _lvwBacktesting_Neutral.Text = "N";
            _lvwBacktesting_Neutral.TextAlign = HorizontalAlignment.Center;
            _lvwBacktesting_Neutral.Width = 31;
            // 
            // cmdClose
            // 
            cmdClose.BackColor = SystemColors.Control;
            cmdClose.Cursor = Cursors.Default;
            cmdClose.ForeColor = SystemColors.ControlText;
            cmdClose.Location = new Point(348, 386);
            cmdClose.Name = "cmdClose";
            cmdClose.RightToLeft = RightToLeft.No;
            cmdClose.Size = new Size(105, 33);
            cmdClose.TabIndex = 2;
            cmdClose.Text = "Close";
            cmdClose.UseVisualStyleBackColor = false;
            // 
            // cmdShowChart
            // 
            cmdShowChart.BackColor = SystemColors.Control;
            cmdShowChart.Cursor = Cursors.Default;
            cmdShowChart.ForeColor = SystemColors.ControlText;
            cmdShowChart.Location = new Point(119, 386);
            cmdShowChart.Name = "cmdShowChart";
            cmdShowChart.RightToLeft = RightToLeft.No;
            cmdShowChart.Size = new Size(105, 33);
            cmdShowChart.TabIndex = 12;
            cmdShowChart.Text = "Show Chart";
            cmdShowChart.UseVisualStyleBackColor = false;
            // 
            // FInfo
            // 
            AutoScaleDimensions = new SizeF(6.0f, 13.0f);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.Control;
            ClientSize = new Size(467, 452);
            Controls.Add(cmdShowChart);
            Controls.Add(cmdUpdateData);
            Controls.Add(tabStock);
            Controls.Add(cmdClose);
            Cursor = Cursors.Default;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            Icon = (Icon)resources.GetObject("$this.Icon");
            Location = new Point(3, 30);
            MaximizeBox = false;
            Name = "FInfo";
            RightToLeft = RightToLeft.No;
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Info";
            tabStock.ResumeLayout(false);
            _tabStock_Info.ResumeLayout(false);
            _tabStock_Data.ResumeLayout(false);
            Frame6.ResumeLayout(false);
            Frame6.PerformLayout();
            Frame1.ResumeLayout(false);
            Frame1.PerformLayout();
            Frame2.ResumeLayout(false);
            _tabStock_History.ResumeLayout(false);
            _tabStock_History.PerformLayout();
            _tabStock_BandTrend.ResumeLayout(false);
            GroupBox3.ResumeLayout(false);
            GroupBox2.ResumeLayout(false);
            _tabStock_Backtesting.ResumeLayout(false);
            GroupBox1.ResumeLayout(false);
            GroupBox1.PerformLayout();
            Load += new EventHandler(FInfo_Load);
            ResumeLayout(false);

        }
        internal DateTimePicker dtpDate;
        public Button cmdShowChart;
        internal TabPage _tabStock_Info;
        internal Label lblInfoTitle;
        internal Label lblInfoBody;
        internal TabPage _tabStock_History;
        internal ListView lvwHistoryValues;
        internal ColumnHeader _lvwHistory_Date;
        public Button cmdGetData;
        internal ColumnHeader _lvwHistory_Value;
        internal UI.ListViewEx lvwHistoryTypes;
        internal ColumnHeader _lvwHistory_Type;
        public UI.XDateRange drLeverage;
        public Button cmdCalcPerformace;
        internal Label Label1;
        internal TextBox txtLeverage1;
        internal TextBox txtLeverage3;
        internal Label Label3;
        internal TextBox txtLeverage2;
        internal Label Label2;
        public Button cmdReLoadQuotes;
        internal TabPage _tabStock_BandTrend;
        internal GroupBox GroupBox2;
        internal TreeView tvwTrend;
        internal TabPage _tabStock_Backtesting;
        internal GroupBox GroupBox3;
        internal TreeView tvwBand;
        internal GroupBox GroupBox1;
        internal Button cmdRun;
        public UI.XDateRange drBacktesting;
        internal Label Label4;
        internal ComboBox cboFreq;
        internal UI.ListViewEx lvxBackTesting;
        internal ColumnHeader _lvwBacktesting_Date;
        internal ColumnHeader _lvwBacktesting_Trend;
        internal ColumnHeader _lvwBacktesting_Length;
        internal ColumnHeader _lvwBacktesting_Neutral;
        internal ComboBox cboDPs;
        internal LinkLabel lnkWebsite;
        internal Button cmdSummary;
        #endregion
    }
}
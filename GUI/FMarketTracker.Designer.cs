using System;
using System.Diagnostics;
using System.Drawing;
using System.Windows.Forms;
using DBExt;
using Stock;

namespace Blash
{
    public partial class FMarketTracker : Form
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
            _lvxTrackerList = new UI.ListViewEx();
            _lvxTrackerList.ItemChecked += lvxTrackerList_ItemChecked;
            _lvxTrackerList.ItemRightClick += lvxTrackerList_ItemRightClick;
            __lvxTracker_Name = new ColumnHeader();
            _lvxTracker_MomentDaily = new ColumnHeader();
            _lvxTracker_01d = new ColumnHeader();
            _lvxTracker_MomentIntra = new ColumnHeader();
            _lvxTracker_60m = new ColumnHeader();
            _lvxTracker_30m = new ColumnHeader();
            _lvxTracker_15m = new ColumnHeader();
            _lvxTracker_10m = new ColumnHeader();
            _lvxTracker_05m = new ColumnHeader();
            _lvxTracker_Gain = new ColumnHeader();
            _lvxTracker_Hit = new ColumnHeader();
            _lvxTracker_Last = new ColumnHeader();
            _lvxTracker_Change = new ColumnHeader();
            splitChart = new SplitContainer();
            splitRef = new SplitContainer();
            splitTrack = new SplitContainer();
            cmdOpenRefs = new Button();
            cmdOpenRefs.Click += new EventHandler(cmdOpenRefs_Click);
            cmdClose = new Button();
            cmdClose.Click += new EventHandler(cmdClose_Click);
            cboList = new ComboBox();
            cboList.SelectedIndexChanged += new EventHandler(cboList_SelectedIndexChanged);
            cboMomentumDaily = new ComboBox();
            cboMomentumDaily.SelectedIndexChanged += new EventHandler(cboFreq_SelectedIndexChanged);
            cmdInit = new Button();
            cmdInit.Click += new EventHandler(cmdInit_Click);
            cmdOpenTracks = new Button();
            cmdCloseTracks = new Button();
            cmdCloseTracks.Click += new EventHandler(cmdCloseTracks_Click);
            Label1 = new Label();
            Label2 = new Label();
            cboMomentumIntra = new ComboBox();
            cboMomentumIntra.SelectedIndexChanged += new EventHandler(cboMomentumIntra_SelectedIndexChanged);
            Label3 = new Label();
            Label4 = new Label();
            cboRules = new ComboBox();
            cboRules.SelectedIndexChanged += new EventHandler(cboRules_SelectedIndexChanged);
            Label5 = new Label();
            cboSortings = new ComboBox();
            cboSortings.SelectedIndexChanged += new EventHandler(cboSortings_SelectedIndexChanged);
            tabRefTopCharts = new ChartTabControl();
            tabRefBotCharts = new ChartTabControl();
            tabTrackTopCharts = new ChartTabControl();
            tabTrackBotCharts = new ChartTabControl();
            splitChart.Panel1.SuspendLayout();
            splitChart.Panel2.SuspendLayout();
            splitChart.SuspendLayout();
            splitRef.Panel1.SuspendLayout();
            splitRef.Panel2.SuspendLayout();
            splitRef.SuspendLayout();
            splitTrack.Panel1.SuspendLayout();
            splitTrack.Panel2.SuspendLayout();
            splitTrack.SuspendLayout();
            SuspendLayout();
            // 
            // lvxTrackerList
            // 
            _lvxTrackerList.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Right;
            _lvxTrackerList.BackColor = SystemColors.Window;
            _lvxTrackerList.CheckBoxes = true;
            _lvxTrackerList.Columns.AddRange(new ColumnHeader[] { __lvxTracker_Name, _lvxTracker_MomentDaily, _lvxTracker_01d, _lvxTracker_MomentIntra, _lvxTracker_60m, _lvxTracker_30m, _lvxTracker_15m, _lvxTracker_10m, _lvxTracker_05m, _lvxTracker_Gain, _lvxTracker_Hit, _lvxTracker_Last, _lvxTracker_Change });
            _lvxTrackerList.DefaultSortType = UI.ListViewExSortType.Automatic;
            _lvxTrackerList.ForeColor = SystemColors.WindowText;
            _lvxTrackerList.FullRowSelect = true;
            _lvxTrackerList.GridLines = true;
            _lvxTrackerList.HideSelection = false;
            _lvxTrackerList.LabelWrap = false;
            _lvxTrackerList.Location = new Point(859, 46);
            _lvxTrackerList.Name = "_lvxTrackerList";
            _lvxTrackerList.Size = new Size(480, 541);
            _lvxTrackerList.TabIndex = 1;
            _lvxTrackerList.TooltipStyle = UI.ListViewExTooltipStyle.None;
            _lvxTrackerList.UseCompatibleStateImageBehavior = false;
            _lvxTrackerList.View = View.Details;
            // 
            // _lvxTracker_Name
            // 
            __lvxTracker_Name.Text = "Name";
            __lvxTracker_Name.Width = 63;
            // 
            // _lvxTracker_MomentDaily
            // 
            _lvxTracker_MomentDaily.Text = "Md";
            _lvxTracker_MomentDaily.TextAlign = HorizontalAlignment.Center;
            _lvxTracker_MomentDaily.Width = 27;
            // 
            // _lvxTracker_01d
            // 
            _lvxTracker_01d.Text = "1d";
            _lvxTracker_01d.TextAlign = HorizontalAlignment.Center;
            _lvxTracker_01d.Width = 29;
            // 
            // _lvxTracker_MomentIntra
            // 
            _lvxTracker_MomentIntra.Text = "Mi";
            _lvxTracker_MomentIntra.TextAlign = HorizontalAlignment.Center;
            _lvxTracker_MomentIntra.Width = 27;
            // 
            // _lvxTracker_60m
            // 
            _lvxTracker_60m.Text = "1h";
            _lvxTracker_60m.TextAlign = HorizontalAlignment.Center;
            _lvxTracker_60m.Width = 29;
            // 
            // _lvxTracker_30m
            // 
            _lvxTracker_30m.Text = "30";
            _lvxTracker_30m.TextAlign = HorizontalAlignment.Center;
            _lvxTracker_30m.Width = 29;
            // 
            // _lvxTracker_15m
            // 
            _lvxTracker_15m.Text = "15";
            _lvxTracker_15m.TextAlign = HorizontalAlignment.Center;
            _lvxTracker_15m.Width = 1;
            // 
            // _lvxTracker_10m
            // 
            _lvxTracker_10m.Text = "10";
            _lvxTracker_10m.TextAlign = HorizontalAlignment.Center;
            _lvxTracker_10m.Width = 29;
            // 
            // _lvxTracker_05m
            // 
            _lvxTracker_05m.Text = "05";
            _lvxTracker_05m.TextAlign = HorizontalAlignment.Center;
            _lvxTracker_05m.Width = 29;
            // 
            // _lvxTracker_Gain
            // 
            _lvxTracker_Gain.Text = "Gain";
            _lvxTracker_Gain.TextAlign = HorizontalAlignment.Center;
            _lvxTracker_Gain.Width = 45;
            // 
            // _lvxTracker_Hit
            // 
            _lvxTracker_Hit.Text = "Hit";
            _lvxTracker_Hit.TextAlign = HorizontalAlignment.Center;
            _lvxTracker_Hit.Width = 30;
            // 
            // _lvxTracker_Last
            // 
            _lvxTracker_Last.Text = "Last";
            _lvxTracker_Last.TextAlign = HorizontalAlignment.Right;
            _lvxTracker_Last.Width = 48;
            // 
            // _lvxTracker_Change
            // 
            _lvxTracker_Change.Text = "Chg%";
            _lvxTracker_Change.TextAlign = HorizontalAlignment.Right;
            _lvxTracker_Change.Width = 45;
            // 
            // splitChart
            // 
            splitChart.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;

            splitChart.Location = new Point(7, 12);
            splitChart.Name = "splitChart";
            // 
            // splitChart.Panel1
            // 
            splitChart.Panel1.Controls.Add(splitRef);
            // 
            // splitChart.Panel2
            // 
            splitChart.Panel2.Controls.Add(splitTrack);
            splitChart.Size = new Size(846, 604);
            splitChart.SplitterDistance = 406;
            splitChart.SplitterWidth = 8;
            splitChart.TabIndex = 2;
            // 
            // splitRef
            // 
            splitRef.Dock = DockStyle.Fill;
            splitRef.Location = new Point(0, 0);
            splitRef.Name = "splitRef";
            splitRef.Orientation = Orientation.Horizontal;
            // 
            // splitRef.Panel1
            // 
            splitRef.Panel1.Controls.Add(tabRefTopCharts);
            // 
            // splitRef.Panel2
            // 
            splitRef.Panel2.Controls.Add(tabRefBotCharts);
            splitRef.Size = new Size(406, 604);
            splitRef.SplitterDistance = 298;
            splitRef.SplitterWidth = 6;
            splitRef.TabIndex = 1;
            // 
            // splitTrack
            // 
            splitTrack.Dock = DockStyle.Fill;
            splitTrack.Location = new Point(0, 0);
            splitTrack.Name = "splitTrack";
            splitTrack.Orientation = Orientation.Horizontal;
            // 
            // splitTrack.Panel1
            // 
            splitTrack.Panel1.Controls.Add(tabTrackTopCharts);
            // 
            // splitTrack.Panel2
            // 
            splitTrack.Panel2.Controls.Add(tabTrackBotCharts);
            splitTrack.Size = new Size(432, 604);
            splitTrack.SplitterDistance = 298;
            splitTrack.SplitterWidth = 6;
            splitTrack.TabIndex = 1;
            // 
            // cmdOpenRefs
            // 
            cmdOpenRefs.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            cmdOpenRefs.Location = new Point(861, 593);
            cmdOpenRefs.Name = "cmdOpenRefs";
            cmdOpenRefs.Size = new Size(78, 23);
            cmdOpenRefs.TabIndex = 3;
            cmdOpenRefs.Text = "Open Refs";
            cmdOpenRefs.UseVisualStyleBackColor = true;
            // 
            // cmdClose
            // 
            cmdClose.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            cmdClose.Location = new Point(1268, 593);
            cmdClose.Name = "cmdClose";
            cmdClose.Size = new Size(75, 23);
            cmdClose.TabIndex = 4;
            cmdClose.Text = "Close";
            cmdClose.UseVisualStyleBackColor = true;
            // 
            // cboList
            // 
            cboList.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            cboList.DropDownStyle = ComboBoxStyle.DropDownList;
            cboList.FormattingEnabled = true;
            cboList.Location = new Point(863, 19);
            cboList.Name = "cboList";
            cboList.Size = new Size(100, 21);
            cboList.TabIndex = 5;
            // 
            // cboMomentumDaily
            // 
            cboMomentumDaily.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            cboMomentumDaily.DropDownStyle = ComboBoxStyle.DropDownList;
            cboMomentumDaily.FormattingEnabled = true;
            cboMomentumDaily.Location = new Point(969, 19);
            cboMomentumDaily.Name = "cboMomentumDaily";
            cboMomentumDaily.Size = new Size(57, 21);
            cboMomentumDaily.TabIndex = 6;
            // 
            // cmdInit
            // 
            cmdInit.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            cmdInit.Location = new Point(1153, 593);
            cmdInit.Name = "cmdInit";
            cmdInit.Size = new Size(75, 23);
            cmdInit.TabIndex = 7;
            cmdInit.Text = "Initialize";
            cmdInit.UseVisualStyleBackColor = true;
            // 
            // cmdOpenTracks
            // 
            cmdOpenTracks.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            cmdOpenTracks.Location = new Point(948, 593);
            cmdOpenTracks.Name = "cmdOpenTracks";
            cmdOpenTracks.Size = new Size(78, 23);
            cmdOpenTracks.TabIndex = 8;
            cmdOpenTracks.Text = "Open Tracks";
            cmdOpenTracks.UseVisualStyleBackColor = true;
            // 
            // cmdCloseTracks
            // 
            cmdCloseTracks.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            cmdCloseTracks.Location = new Point(1031, 593);
            cmdCloseTracks.Name = "cmdCloseTracks";
            cmdCloseTracks.Size = new Size(78, 23);
            cmdCloseTracks.TabIndex = 9;
            cmdCloseTracks.Text = "Close Tracks";
            cmdCloseTracks.UseVisualStyleBackColor = true;
            // 
            // Label1
            // 
            Label1.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            Label1.AutoSize = true;
            Label1.Location = new Point(971, 3);
            Label1.Name = "Label1";
            Label1.Size = new Size(51, 13);
            Label1.TabIndex = 10;
            Label1.Text = "Daily Mnt";
            // 
            // Label2
            // 
            Label2.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            Label2.AutoSize = true;
            Label2.Location = new Point(1041, 3);
            Label2.Name = "Label2";
            Label2.Size = new Size(49, 13);
            Label2.TabIndex = 12;
            Label2.Text = "Intra Mnt";
            // 
            // cboMomentumIntra
            // 
            cboMomentumIntra.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            cboMomentumIntra.DropDownStyle = ComboBoxStyle.DropDownList;
            cboMomentumIntra.FormattingEnabled = true;
            cboMomentumIntra.Location = new Point(1039, 19);
            cboMomentumIntra.Name = "cboMomentumIntra";
            cboMomentumIntra.Size = new Size(57, 21);
            cboMomentumIntra.TabIndex = 11;
            // 
            // Label3
            // 
            Label3.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            Label3.AutoSize = true;
            Label3.Location = new Point(860, 3);
            Label3.Name = "Label3";
            Label3.Size = new Size(23, 13);
            Label3.TabIndex = 13;
            Label3.Text = "List";
            // 
            // Label4
            // 
            Label4.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            Label4.AutoSize = true;
            Label4.Location = new Point(1112, 3);
            Label4.Name = "Label4";
            Label4.Size = new Size(59, 13);
            Label4.TabIndex = 15;
            Label4.Text = "Filter Rules";
            // 
            // cboRules
            // 
            cboRules.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            cboRules.DropDownStyle = ComboBoxStyle.DropDownList;
            cboRules.FormattingEnabled = true;
            cboRules.Location = new Point(1115, 19);
            cboRules.Name = "cboRules";
            cboRules.Size = new Size(100, 21);
            cboRules.TabIndex = 14;
            // 
            // Label5
            // 
            Label5.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            Label5.AutoSize = true;
            Label5.Location = new Point(1234, 3);
            Label5.Name = "Label5";
            Label5.Size = new Size(40, 13);
            Label5.TabIndex = 17;
            Label5.Text = "Sorting";
            // 
            // cboSortings
            // 
            cboSortings.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            cboSortings.DropDownStyle = ComboBoxStyle.DropDownList;
            cboSortings.FormattingEnabled = true;
            cboSortings.Location = new Point(1237, 19);
            cboSortings.Name = "cboSortings";
            cboSortings.Size = new Size(100, 21);
            cboSortings.TabIndex = 16;
            // 
            // tabRefTopCharts
            // 
            tabRefTopCharts.Dock = DockStyle.Fill;
            tabRefTopCharts.DrawMode = TabDrawMode.OwnerDrawFixed;
            tabRefTopCharts.Font = new Font("Microsoft Sans Serif", 9.75f, FontStyle.Bold, GraphicsUnit.Point, 0);
            tabRefTopCharts.Location = new Point(0, 0);
            tabRefTopCharts.Name = "tabRefTopCharts";
            tabRefTopCharts.SelectedIndex = 0;
            tabRefTopCharts.Size = new Size(406, 298);
            tabRefTopCharts.TabIndex = 1;
            // 
            // tabRefBotCharts
            // 
            tabRefBotCharts.Dock = DockStyle.Fill;
            tabRefBotCharts.DrawMode = TabDrawMode.OwnerDrawFixed;
            tabRefBotCharts.Font = new Font("Microsoft Sans Serif", 9.75f, FontStyle.Bold, GraphicsUnit.Point, 0);
            tabRefBotCharts.Location = new Point(0, 0);
            tabRefBotCharts.Name = "tabRefBotCharts";
            tabRefBotCharts.SelectedIndex = 0;
            tabRefBotCharts.Size = new Size(406, 300);
            tabRefBotCharts.TabIndex = 2;
            // 
            // tabTrackTopCharts
            // 
            tabTrackTopCharts.Dock = DockStyle.Fill;
            tabTrackTopCharts.DrawMode = TabDrawMode.OwnerDrawFixed;
            tabTrackTopCharts.Font = new Font("Microsoft Sans Serif", 9.75f, FontStyle.Bold, GraphicsUnit.Point, 0);
            tabTrackTopCharts.Location = new Point(0, 0);
            tabTrackTopCharts.Name = "tabTrackTopCharts";
            tabTrackTopCharts.SelectedIndex = 0;
            tabTrackTopCharts.Size = new Size(432, 298);
            tabTrackTopCharts.TabIndex = 1;
            // 
            // tabTrackBotCharts
            // 
            tabTrackBotCharts.Dock = DockStyle.Fill;
            tabTrackBotCharts.DrawMode = TabDrawMode.OwnerDrawFixed;
            tabTrackBotCharts.Font = new Font("Microsoft Sans Serif", 9.75f, FontStyle.Bold, GraphicsUnit.Point, 0);
            tabTrackBotCharts.Location = new Point(0, 0);
            tabTrackBotCharts.Name = "tabTrackBotCharts";
            tabTrackBotCharts.SelectedIndex = 0;
            tabTrackBotCharts.Size = new Size(432, 300);
            tabTrackBotCharts.TabIndex = 2;
            // 
            // FMarketTracker
            // 
            AutoScaleDimensions = new SizeF(6.0f, 13.0f);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1349, 628);
            Controls.Add(Label5);
            Controls.Add(cboSortings);
            Controls.Add(Label4);
            Controls.Add(cboRules);
            Controls.Add(Label3);
            Controls.Add(Label2);
            Controls.Add(cboMomentumIntra);
            Controls.Add(Label1);
            Controls.Add(cmdCloseTracks);
            Controls.Add(cmdOpenTracks);
            Controls.Add(cmdInit);
            Controls.Add(cboMomentumDaily);
            Controls.Add(cboList);
            Controls.Add(cmdClose);
            Controls.Add(cmdOpenRefs);
            Controls.Add(splitChart);
            Controls.Add(_lvxTrackerList);
            Name = "FMarketTracker";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Intraday Tracker";
            splitChart.Panel1.ResumeLayout(false);
            splitChart.Panel2.ResumeLayout(false);
            splitChart.ResumeLayout(false);
            splitRef.Panel1.ResumeLayout(false);
            splitRef.Panel2.ResumeLayout(false);
            splitRef.ResumeLayout(false);
            splitTrack.Panel1.ResumeLayout(false);
            splitTrack.Panel2.ResumeLayout(false);
            splitTrack.ResumeLayout(false);
            FormClosing += new FormClosingEventHandler(FMarketTracker_FormClosing);
            Load += new EventHandler(FMarketTracker_Load);
            ResumeLayout(false);
            PerformLayout();

        }
        private UI.ListViewEx _lvxTrackerList;
        public UI.ListViewEx lvxTrackerList => _lvxTrackerList;

        private ColumnHeader __lvxTracker_Name;
        public ColumnHeader _lvxTracker_Name => __lvxTracker_Name;
        internal ColumnHeader _lvxTracker_Change;
        internal SplitContainer splitChart;
        internal Button cmdOpenRefs;
        internal Button cmdClose;
        internal SplitContainer splitRef;
        internal ChartTabControl tabRefTopCharts;
        internal ChartTabControl tabRefBotCharts;
        internal SplitContainer splitTrack;
        internal ChartTabControl tabTrackTopCharts;
        internal ChartTabControl tabTrackBotCharts;
        internal ColumnHeader _lvxTracker_01d;
        internal ColumnHeader _lvxTracker_Hit;
        internal ColumnHeader _lvxTracker_Last;
        internal ComboBox cboList;
        internal ComboBox cboMomentumDaily;
        internal Button cmdInit;
        internal Button cmdOpenTracks;
        internal Button cmdCloseTracks;
        internal ColumnHeader _lvxTracker_10m;
        internal ColumnHeader _lvxTracker_MomentDaily;
        internal ColumnHeader _lvxTracker_Gain;
        internal ColumnHeader _lvxTracker_05m;
        internal ColumnHeader _lvxTracker_60m;
        internal ColumnHeader _lvxTracker_30m;
        internal ColumnHeader _lvxTracker_15m;
        internal ColumnHeader _lvxTracker_MomentIntra;
        internal Label Label1;
        internal Label Label2;
        internal ComboBox cboMomentumIntra;
        internal Label Label3;
        internal Label Label4;
        internal ComboBox cboRules;
        internal Label Label5;
        internal ComboBox cboSortings;
    }
}
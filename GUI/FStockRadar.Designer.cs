using System.Diagnostics;
using System.Drawing;
using System.Windows.Forms;
using UI;

namespace Blash
{
    internal partial class FStockRadar : FormExt
    {
        [DebuggerNonUserCode()]
        public FStockRadar() : base()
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
        public CheckBox chk01Day;
        public CheckBox chk05Day;
        public CheckBox chk20Day;
        public GroupBox fraTimeFrame;
        public ComboBox cboQtLists;
        public GroupBox fraPort;
        public Button cmdClose;
        public Button cmdScan;
        public ColumnHeader _lvwScanner_Name;
        public ColumnHeader _lvwScanner_Last;
        public ColumnHeader _lvwScanner_Ask;
        public ColumnHeader _lvwScanner_Bid;
        public ColumnHeader _lvwScanner_Volume;
        public ColumnHeader _lvwScanner_Sector;
        public ColumnHeader _lvwScanner_Industry;
        public ColumnHeader _lvwScanner_20D;
        public ColumnHeader _lvwScanner_05D;
        public ColumnHeader _lvwScanner_01D;
        public ColumnHeader _lvwScanner_Change;
        public ColumnHeader _lvwScanner_LB;
        public ListViewEx lvwScanner;
        // NOTE: The following procedure is required by the Windows Form Designer
        // It can be modified using the Windows Form Designer.
        // Do not modify it using the code editor.
        [DebuggerStepThrough()]
        private void InitializeComponent()
        {
            var resources = new System.ComponentModel.ComponentResourceManager(typeof(FStockRadar));
            fraTimeFrame = new GroupBox();
            chk01Day = new CheckBox();
            chk05Day = new CheckBox();
            chk20Day = new CheckBox();
            fraPort = new GroupBox();
            optWatchLists = new RadioButton();
            cboWatchLists = new ComboBox();
            cboWatchLists.SelectedIndexChanged += new EventHandler(cboWatchLists_SelectedIndexChanged);
            optTrackLists = new RadioButton();
            optTrackLists.CheckedChanged += new EventHandler(optLists_CheckedChanged);
            optQTLists = new RadioButton();
            optQTLists.CheckedChanged += new EventHandler(optLists_CheckedChanged);
            cboTrackLists = new ComboBox();
            cboTrackLists.SelectedIndexChanged += new EventHandler(cboTrackLists_SelectedIndexChanged);
            cboQtLists = new ComboBox();
            cboQtLists.SelectedIndexChanged += new EventHandler(cboQtPortNames_SelectedIndexChanged);
            cmdClose = new Button();
            cmdClose.Click += new EventHandler(cmdClose_Click);
            cmdScan = new Button();
            cmdScan.Click += new EventHandler(cmdScan_Click);
            lvwScanner = new UI.ListViewEx();
            lvwScanner.ItemDoubleClick += lvxScanner_ItemDoubleClick;
            lvwScanner.ItemRightClick += lvxScanner_ItemRightClick;
            _lvwScanner_Name = new ColumnHeader();
            _lvwScanner_LB = new ColumnHeader();
            _lvwScanner_01D = new ColumnHeader();
            _lvwScanner_UB = new ColumnHeader();
            _lvwScanner_05D = new ColumnHeader();
            _lvwScanner_20D = new ColumnHeader();
            _lvwScanner_Weight = new ColumnHeader();
            _lvwScanner_Sector = new ColumnHeader();
            _lvwScanner_Industry = new ColumnHeader();
            _lvwScanner_Bar = new ColumnHeader();
            _lvwScanner_Open = new ColumnHeader();
            _lvwScanner_High = new ColumnHeader();
            _lvwScanner_Low = new ColumnHeader();
            _lvwScanner_Volume = new ColumnHeader();
            _lvwScanner_Bid = new ColumnHeader();
            _lvwScanner_Ask = new ColumnHeader();
            _lvwScanner_Sig = new ColumnHeader();
            _lvwScanner_Last = new ColumnHeader();
            _lvwScanner_Change = new ColumnHeader();
            tmrScanner = new AdjustableTimer();
            tmrScanner.Tick += new AdjustableTimer.TickEventHandler(tmrScanner_Tick);
            fraTimeFrame.SuspendLayout();
            fraPort.SuspendLayout();
            SuspendLayout();
            // 
            // fraTimeFrame
            // 
            fraTimeFrame.BackColor = SystemColors.Control;
            fraTimeFrame.Controls.Add(chk01Day);
            fraTimeFrame.Controls.Add(chk05Day);
            fraTimeFrame.Controls.Add(chk20Day);
            fraTimeFrame.ForeColor = SystemColors.ControlText;
            fraTimeFrame.Location = new Point(677, 0);
            fraTimeFrame.Name = "fraTimeFrame";
            fraTimeFrame.RightToLeft = RightToLeft.No;
            fraTimeFrame.Size = new Size(205, 45);
            fraTimeFrame.TabIndex = 7;
            fraTimeFrame.TabStop = false;
            // 
            // chk01Day
            // 
            chk01Day.BackColor = SystemColors.Control;
            chk01Day.Checked = true;
            chk01Day.CheckState = CheckState.Checked;
            chk01Day.Cursor = Cursors.Default;
            chk01Day.ForeColor = SystemColors.ControlText;
            chk01Day.Location = new Point(133, 15);
            chk01Day.Name = "chk01Day";
            chk01Day.RightToLeft = RightToLeft.No;
            chk01Day.Size = new Size(54, 25);
            chk01Day.TabIndex = 15;
            chk01Day.Text = "1-Day";
            chk01Day.UseVisualStyleBackColor = false;
            // 
            // chk05Day
            // 
            chk05Day.BackColor = SystemColors.Control;
            chk05Day.Checked = true;
            chk05Day.CheckState = CheckState.Checked;
            chk05Day.Cursor = Cursors.Default;
            chk05Day.ForeColor = SystemColors.ControlText;
            chk05Day.Location = new Point(73, 15);
            chk05Day.Name = "chk05Day";
            chk05Day.RightToLeft = RightToLeft.No;
            chk05Day.Size = new Size(54, 25);
            chk05Day.TabIndex = 14;
            chk05Day.Text = "5-Day";
            chk05Day.UseVisualStyleBackColor = false;
            // 
            // chk20Day
            // 
            chk20Day.BackColor = SystemColors.Control;
            chk20Day.Cursor = Cursors.Default;
            chk20Day.ForeColor = SystemColors.ControlText;
            chk20Day.Location = new Point(6, 15);
            chk20Day.Name = "chk20Day";
            chk20Day.RightToLeft = RightToLeft.No;
            chk20Day.Size = new Size(61, 25);
            chk20Day.TabIndex = 8;
            chk20Day.Text = "20-Day";
            chk20Day.UseVisualStyleBackColor = false;
            // 
            // fraPort
            // 
            fraPort.BackColor = SystemColors.Control;
            fraPort.Controls.Add(optWatchLists);
            fraPort.Controls.Add(cboWatchLists);
            fraPort.Controls.Add(optTrackLists);
            fraPort.Controls.Add(optQTLists);
            fraPort.Controls.Add(cboTrackLists);
            fraPort.Controls.Add(cboQtLists);
            fraPort.ForeColor = SystemColors.ControlText;
            fraPort.Location = new Point(116, 0);
            fraPort.Name = "fraPort";
            fraPort.RightToLeft = RightToLeft.No;
            fraPort.Size = new Size(555, 45);
            fraPort.TabIndex = 4;
            fraPort.TabStop = false;
            // 
            // optWatchLists
            // 
            optWatchLists.AutoSize = true;
            optWatchLists.Location = new Point(371, 17);
            optWatchLists.Name = "optWatchLists";
            optWatchLists.Size = new Size(57, 17);
            optWatchLists.TabIndex = 29;
            optWatchLists.Text = "Watch";
            optWatchLists.UseVisualStyleBackColor = true;
            // 
            // cboWatchLists
            // 
            cboWatchLists.BackColor = SystemColors.Window;
            cboWatchLists.Cursor = Cursors.Default;
            cboWatchLists.DropDownStyle = ComboBoxStyle.DropDownList;
            cboWatchLists.Enabled = false;
            cboWatchLists.ForeColor = SystemColors.WindowText;
            cboWatchLists.Location = new Point(434, 15);
            cboWatchLists.Name = "cboWatchLists";
            cboWatchLists.RightToLeft = RightToLeft.No;
            cboWatchLists.Size = new Size(112, 21);
            cboWatchLists.TabIndex = 28;
            // 
            // optTrackLists
            // 
            optTrackLists.AutoSize = true;
            optTrackLists.Location = new Point(187, 17);
            optTrackLists.Name = "optTrackLists";
            optTrackLists.Size = new Size(77, 17);
            optTrackLists.TabIndex = 23;
            optTrackLists.Text = "Track Lists";
            optTrackLists.UseVisualStyleBackColor = true;
            // 
            // optQTLists
            // 
            optQTLists.AutoSize = true;
            optQTLists.Checked = true;
            optQTLists.Location = new Point(16, 17);
            optQTLists.Name = "optQTLists";
            optQTLists.Size = new Size(64, 17);
            optQTLists.TabIndex = 22;
            optQTLists.TabStop = true;
            optQTLists.Text = "QT Lists";
            optQTLists.UseVisualStyleBackColor = true;
            // 
            // cboTrackLists
            // 
            cboTrackLists.BackColor = SystemColors.Window;
            cboTrackLists.Cursor = Cursors.Default;
            cboTrackLists.DropDownStyle = ComboBoxStyle.DropDownList;
            cboTrackLists.Enabled = false;
            cboTrackLists.ForeColor = SystemColors.WindowText;
            cboTrackLists.Location = new Point(270, 16);
            cboTrackLists.Name = "cboTrackLists";
            cboTrackLists.RightToLeft = RightToLeft.No;
            cboTrackLists.Size = new Size(86, 21);
            cboTrackLists.TabIndex = 21;
            // 
            // cboQtLists
            // 
            cboQtLists.BackColor = SystemColors.Window;
            cboQtLists.Cursor = Cursors.Default;
            cboQtLists.DropDownStyle = ComboBoxStyle.DropDownList;
            cboQtLists.ForeColor = SystemColors.WindowText;
            cboQtLists.Location = new Point(86, 16);
            cboQtLists.Name = "cboQtLists";
            cboQtLists.RightToLeft = RightToLeft.No;
            cboQtLists.Size = new Size(86, 21);
            cboQtLists.TabIndex = 20;
            // 
            // cmdClose
            // 
            cmdClose.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            cmdClose.BackColor = SystemColors.Control;
            cmdClose.Cursor = Cursors.Default;
            cmdClose.ForeColor = SystemColors.ControlText;
            cmdClose.Location = new Point(966, 15);
            cmdClose.Name = "cmdClose";
            cmdClose.RightToLeft = RightToLeft.No;
            cmdClose.Size = new Size(61, 25);
            cmdClose.TabIndex = 3;
            cmdClose.Text = "Close";
            cmdClose.UseVisualStyleBackColor = false;
            // 
            // cmdScan
            // 
            cmdScan.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            cmdScan.BackColor = SystemColors.Control;
            cmdScan.Cursor = Cursors.Default;
            cmdScan.ForeColor = SystemColors.ControlText;
            cmdScan.Location = new Point(899, 15);
            cmdScan.Name = "cmdScan";
            cmdScan.RightToLeft = RightToLeft.No;
            cmdScan.Size = new Size(61, 25);
            cmdScan.TabIndex = 2;
            cmdScan.Text = "Scan";
            cmdScan.UseVisualStyleBackColor = false;
            // 
            // lvwScanner
            // 
            lvwScanner.AllowColumnReorder = true;
            lvwScanner.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;

            lvwScanner.BackColor = Color.White;
            lvwScanner.Columns.AddRange(new ColumnHeader[] { _lvwScanner_Name, _lvwScanner_LB, _lvwScanner_01D, _lvwScanner_UB, _lvwScanner_05D, _lvwScanner_20D, _lvwScanner_Weight, _lvwScanner_Sector, _lvwScanner_Industry, _lvwScanner_Bar, _lvwScanner_Open, _lvwScanner_High, _lvwScanner_Low, _lvwScanner_Volume, _lvwScanner_Bid, _lvwScanner_Ask, _lvwScanner_Sig, _lvwScanner_Last, _lvwScanner_Change });
            lvwScanner.DefaultSortType = UI.ListViewExSortType.Automatic;
            lvwScanner.Font = new Font("Arial", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0);
            lvwScanner.ForeColor = Color.Black;
            lvwScanner.FullRowSelect = true;
            lvwScanner.GridLines = true;
            lvwScanner.Location = new Point(9, 51);
            lvwScanner.Name = "lvwScanner";
            lvwScanner.Size = new Size(1018, 435);
            lvwScanner.TabIndex = 0;
            lvwScanner.TooltipStyle = UI.ListViewExTooltipStyle.None;
            lvwScanner.UseCompatibleStateImageBehavior = false;
            lvwScanner.View = View.Details;
            // 
            // _lvwScanner_Name
            // 
            _lvwScanner_Name.Text = "Name";
            _lvwScanner_Name.Width = 58;
            // 
            // _lvwScanner_LB
            // 
            _lvwScanner_LB.Text = "LB%";
            _lvwScanner_LB.TextAlign = HorizontalAlignment.Right;
            _lvwScanner_LB.Width = 44;
            // 
            // _lvwScanner_01D
            // 
            _lvwScanner_01D.Text = "Day";
            _lvwScanner_01D.TextAlign = HorizontalAlignment.Right;
            _lvwScanner_01D.Width = 40;
            // 
            // _lvwScanner_UB
            // 
            _lvwScanner_UB.Text = "UB%";
            _lvwScanner_UB.TextAlign = HorizontalAlignment.Right;
            _lvwScanner_UB.Width = 42;
            // 
            // _lvwScanner_05D
            // 
            _lvwScanner_05D.Text = "5-Days";
            _lvwScanner_05D.TextAlign = HorizontalAlignment.Right;
            _lvwScanner_05D.Width = 50;
            // 
            // _lvwScanner_20D
            // 
            _lvwScanner_20D.Text = "20-Days";
            _lvwScanner_20D.TextAlign = HorizontalAlignment.Right;
            _lvwScanner_20D.Width = 55;
            // 
            // _lvwScanner_Weight
            // 
            _lvwScanner_Weight.Text = "Wt";
            _lvwScanner_Weight.TextAlign = HorizontalAlignment.Center;
            _lvwScanner_Weight.Width = 30;
            // 
            // _lvwScanner_Sector
            // 
            _lvwScanner_Sector.Text = "Sector";
            _lvwScanner_Sector.Width = 96;
            // 
            // _lvwScanner_Industry
            // 
            _lvwScanner_Industry.Text = "Industry";
            _lvwScanner_Industry.Width = 105;
            // 
            // _lvwScanner_Bar
            // 
            _lvwScanner_Bar.Text = "Bar";
            _lvwScanner_Bar.TextAlign = HorizontalAlignment.Right;
            _lvwScanner_Bar.Width = 37;
            // 
            // _lvwScanner_Open
            // 
            _lvwScanner_Open.Text = "Open";
            _lvwScanner_Open.TextAlign = HorizontalAlignment.Right;
            _lvwScanner_Open.Width = 48;
            // 
            // _lvwScanner_High
            // 
            _lvwScanner_High.Text = "High";
            _lvwScanner_High.TextAlign = HorizontalAlignment.Right;
            _lvwScanner_High.Width = 48;
            // 
            // _lvwScanner_Low
            // 
            _lvwScanner_Low.Text = "Low";
            _lvwScanner_Low.TextAlign = HorizontalAlignment.Right;
            _lvwScanner_Low.Width = 50;
            // 
            // _lvwScanner_Volume
            // 
            _lvwScanner_Volume.Text = "Volume";
            _lvwScanner_Volume.TextAlign = HorizontalAlignment.Right;
            _lvwScanner_Volume.Width = 69;
            // 
            // _lvwScanner_Bid
            // 
            _lvwScanner_Bid.Text = "Bid";
            _lvwScanner_Bid.TextAlign = HorizontalAlignment.Right;
            _lvwScanner_Bid.Width = 47;
            // 
            // _lvwScanner_Ask
            // 
            _lvwScanner_Ask.Text = "Ask";
            _lvwScanner_Ask.TextAlign = HorizontalAlignment.Right;
            _lvwScanner_Ask.Width = 48;
            // 
            // _lvwScanner_Sig
            // 
            _lvwScanner_Sig.Text = "Sig";
            _lvwScanner_Sig.TextAlign = HorizontalAlignment.Center;
            _lvwScanner_Sig.Width = 30;
            // 
            // _lvwScanner_Last
            // 
            _lvwScanner_Last.Text = "Last";
            _lvwScanner_Last.TextAlign = HorizontalAlignment.Right;
            _lvwScanner_Last.Width = 48;
            // 
            // _lvwScanner_Change
            // 
            _lvwScanner_Change.Text = "Chg%";
            _lvwScanner_Change.TextAlign = HorizontalAlignment.Right;
            _lvwScanner_Change.Width = 45;
            // 
            // tmrScanner
            // 
            tmrScanner.Caption = "Timer";
            tmrScanner.Enabled = false;
            tmrScanner.Interval = 100;
            tmrScanner.Location = new Point(9, 15);
            tmrScanner.Name = "tmrScanner";
            tmrScanner.Size = new Size(104, 25);
            tmrScanner.TabIndex = 8;
            // 
            // FStockRadar
            // 
            AutoScaleDimensions = new SizeF(6.0f, 13.0f);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.Control;
            ClientSize = new Size(1039, 500);
            Controls.Add(tmrScanner);
            Controls.Add(fraTimeFrame);
            Controls.Add(fraPort);
            Controls.Add(cmdClose);
            Controls.Add(cmdScan);
            Controls.Add(lvwScanner);
            Cursor = Cursors.Default;
            Icon = (Icon)resources.GetObject("$this.Icon");
            Location = new Point(4, 26);
            MaximizeBox = false;
            Name = "FStockRadar";
            RightToLeft = RightToLeft.No;
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Radar";
            fraTimeFrame.ResumeLayout(false);
            fraPort.ResumeLayout(false);
            fraPort.PerformLayout();
            FormClosing += new FormClosingEventHandler(FStockRadar_FormClosing);
            Load += new EventHandler(FStockRadar_Load);
            ResumeLayout(false);

        }
        internal ColumnHeader _lvwScanner_UB;
        internal ColumnHeader _lvwScanner_Open;
        internal ColumnHeader _lvwScanner_Low;
        internal ColumnHeader _lvwScanner_High;
        internal ColumnHeader _lvwScanner_Bar;
        internal RadioButton optTrackLists;
        internal RadioButton optQTLists;
        public ComboBox cboTrackLists;
        internal RadioButton optWatchLists;
        public ComboBox cboWatchLists;
        internal ColumnHeader _lvwScanner_Weight;
        internal ColumnHeader _lvwScanner_Sig;
        internal AdjustableTimer tmrScanner;
    }
}
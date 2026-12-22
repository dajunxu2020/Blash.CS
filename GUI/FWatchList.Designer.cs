using System.Diagnostics;
using System.Drawing;
using System.Windows.Forms;
using UI;

namespace Blash
{
    internal partial class FWatchList
    {
        [DebuggerNonUserCode()]
        public FWatchList() : base()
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
        public Button cmdEditFilter;
        public ComboBox cboFilters;
        public ComboBox cboWatchType;
        public ColumnHeader _lvwWatchList_Name;
        public ColumnHeader _lvwWatchList_EarnDate;
        public ColumnHeader _lvwWatchList_Sector;
        public ColumnHeader _lvwWatchList_Industry;
        public ColumnHeader _lvwWatchList_T;
        public ColumnHeader _lvwWatchList_W;
        public ColumnHeader _lvwWatchList_AO;
        public ColumnHeader _lvwWatchList_B;
        public ColumnHeader _lvwWatchList_Tgt;
        public ColumnHeader _lvwWatchList_Price;
        public ColumnHeader _lvwWatchList_Chg;
        public ColumnHeader _lvwWatchList_MSN;
        public ColumnHeader _lvwWatchList_Scouter;
        public ColumnHeader _lvwWatchList_TS;
        public ColumnHeader _lvwWatchList_BO;
        public ColumnHeader _lvwWatchList_ShortRate;
        public ColumnHeader _lvwWatchList_Rnk01d;
        public ColumnHeader _lvwWatchList_Rnk60m;
        public ColumnHeader _lvwWatchList_Lvl05;
        public ColumnHeader _lvwWatchList_Rt1;
        public ColumnHeader _lvwWatchList_Min60m;
        public ListViewEx lvwWatchList;
        public Label lblCount;
        public GroupBox fraNew;
        // NOTE: The following procedure is required by the Windows Form Designer
        // It can be modified using the Windows Form Designer.
        // Do not modify it using the code editor.
        [DebuggerStepThrough()]
        private void InitializeComponent()
        {
            var resources = new System.ComponentModel.ComponentResourceManager(typeof(FWatchList));
            fraNew = new GroupBox();
            optWatchType = new RadioButton();
            optWatchType.CheckedChanged += new EventHandler(optType_CheckedChanged);
            optTrackType = new RadioButton();
            optTrackType.CheckedChanged += new EventHandler(optType_CheckedChanged);
            cboTrackType = new ComboBox();
            cboTrackType.SelectedIndexChanged += new EventHandler(cboTrackType_SelectedIndexChanged);
            chkShowTip = new CheckBox();
            chkShowTip.CheckedChanged += new EventHandler(chkShowTip_CheckedChanged);
            cmdEditFilter = new Button();
            cboFilters = new ComboBox();
            cboFilters.SelectedIndexChanged += new EventHandler(cboTrackType_SelectedIndexChanged);
            cboWatchType = new ComboBox();
            cboWatchType.SelectedIndexChanged += new EventHandler(cboTrackType_SelectedIndexChanged);
            lvwWatchList = new UI.ListViewEx();
            lvwWatchList.ItemDoubleClick += lvwWatchList_ItemDoubleClick;
            lvwWatchList.ItemDrag += lvwWatchList_ItemDrag;
            lvwWatchList.ItemRightClick += lvwWatchList_ItemRightClick;
            lvwWatchList.RetrieveVirtualItem += lvwWatchList_RetrieveVirtualItem;
            _lvwWatchList_Name = new ColumnHeader();
            _lvwWatchList_EarnDate = new ColumnHeader();
            _lvwWatchList_Sector = new ColumnHeader();
            _lvwWatchList_Industry = new ColumnHeader();
            _lvwWatchList_T = new ColumnHeader();
            _lvwWatchList_W = new ColumnHeader();
            _lvwWatchList_AO = new ColumnHeader();
            _lvwWatchList_B = new ColumnHeader();
            _lvwWatchList_Tgt = new ColumnHeader();
            _lvwWatchList_ExDate = new ColumnHeader();
            _lvwWatchList_Yield = new ColumnHeader();
            _lvwWatchList_MSN = new ColumnHeader();
            _lvwWatchList_Scouter = new ColumnHeader();
            _lvwWatchList_TS = new ColumnHeader();
            _lvwWatchList_BO = new ColumnHeader();
            _lvwWatchList_Rnk20d = new ColumnHeader();
            _lvwWatchList_Rnk05d = new ColumnHeader();
            _lvwWatchList_Rnk01d = new ColumnHeader();
            _lvwWatchList_Rnk60m = new ColumnHeader();
            _lvwWatchList_Min60m = new ColumnHeader();
            _lvwWatchList_Bar05 = new ColumnHeader();
            _lvwWatchList_Bar01 = new ColumnHeader();
            _lvwWatchList_Price = new ColumnHeader();
            _lvwWatchList_Lvl01 = new ColumnHeader();
            _lvwWatchList_Lvl05 = new ColumnHeader();
            _lvwWatchList_Lvl20 = new ColumnHeader();
            _lvwWatchList_ShortRate = new ColumnHeader();
            _lvwWatchList_Rt25 = new ColumnHeader();
            _lvwWatchList_Rt10 = new ColumnHeader();
            _lvwWatchList_Rt2 = new ColumnHeader();
            _lvwWatchList_Rt1 = new ColumnHeader();
            _lvwWatchList_Chg = new ColumnHeader();
            lblCount = new Label();
            fraNew.SuspendLayout();
            SuspendLayout();
            // 
            // fraNew
            // 
            fraNew.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;

            fraNew.BackColor = SystemColors.Control;
            fraNew.Controls.Add(optWatchType);
            fraNew.Controls.Add(optTrackType);
            fraNew.Controls.Add(cboTrackType);
            fraNew.Controls.Add(chkShowTip);
            fraNew.Controls.Add(cmdEditFilter);
            fraNew.Controls.Add(cboFilters);
            fraNew.Controls.Add(cboWatchType);
            fraNew.Controls.Add(lvwWatchList);
            fraNew.Controls.Add(lblCount);
            fraNew.ForeColor = SystemColors.ControlText;
            fraNew.Location = new Point(4, 4);
            fraNew.Name = "fraNew";
            fraNew.RightToLeft = RightToLeft.No;
            fraNew.Size = new Size(1288, 536);
            fraNew.TabIndex = 5;
            fraNew.TabStop = false;
            fraNew.Text = "Watch List";
            // 
            // optWatchType
            // 
            optWatchType.AutoSize = true;
            optWatchType.Location = new Point(180, 20);
            optWatchType.Name = "optWatchType";
            optWatchType.Size = new Size(57, 17);
            optWatchType.TabIndex = 27;
            optWatchType.Text = "Watch";
            optWatchType.UseVisualStyleBackColor = true;
            // 
            // optTrackType
            // 
            optTrackType.AutoSize = true;
            optTrackType.Checked = true;
            optTrackType.Location = new Point(18, 20);
            optTrackType.Name = "optTrackType";
            optTrackType.Size = new Size(53, 17);
            optTrackType.TabIndex = 26;
            optTrackType.TabStop = true;
            optTrackType.Text = "Track";
            optTrackType.UseVisualStyleBackColor = true;
            // 
            // cboTrackType
            // 
            cboTrackType.BackColor = SystemColors.Window;
            cboTrackType.Cursor = Cursors.Default;
            cboTrackType.DropDownStyle = ComboBoxStyle.DropDownList;
            cboTrackType.ForeColor = SystemColors.WindowText;
            cboTrackType.Location = new Point(77, 18);
            cboTrackType.Name = "cboTrackType";
            cboTrackType.RightToLeft = RightToLeft.No;
            cboTrackType.Size = new Size(97, 21);
            cboTrackType.TabIndex = 25;
            // 
            // chkShowTip
            // 
            chkShowTip.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            chkShowTip.BackColor = SystemColors.Control;
            chkShowTip.Cursor = Cursors.Default;
            chkShowTip.ForeColor = SystemColors.ControlText;
            chkShowTip.Location = new Point(1176, 19);
            chkShowTip.Name = "chkShowTip";
            chkShowTip.RightToLeft = RightToLeft.No;
            chkShowTip.Size = new Size(92, 18);
            chkShowTip.TabIndex = 24;
            chkShowTip.Text = "Show ToolTip";
            chkShowTip.UseVisualStyleBackColor = false;
            // 
            // cmdEditFilter
            // 
            cmdEditFilter.BackColor = SystemColors.Control;
            cmdEditFilter.Cursor = Cursors.Default;
            cmdEditFilter.ForeColor = SystemColors.ControlText;
            cmdEditFilter.Location = new Point(812, 17);
            cmdEditFilter.Name = "cmdEditFilter";
            cmdEditFilter.RightToLeft = RightToLeft.No;
            cmdEditFilter.Size = new Size(33, 25);
            cmdEditFilter.TabIndex = 18;
            cmdEditFilter.Text = "Edit";
            cmdEditFilter.UseVisualStyleBackColor = false;
            cmdEditFilter.Visible = false;
            // 
            // cboFilters
            // 
            cboFilters.BackColor = SystemColors.Window;
            cboFilters.Cursor = Cursors.Default;
            cboFilters.DropDownStyle = ComboBoxStyle.DropDownList;
            cboFilters.ForeColor = SystemColors.WindowText;
            cboFilters.Location = new Point(710, 20);
            cboFilters.Name = "cboFilters";
            cboFilters.RightToLeft = RightToLeft.No;
            cboFilters.Size = new Size(85, 21);
            cboFilters.TabIndex = 17;
            cboFilters.Visible = false;
            // 
            // cboWatchType
            // 
            cboWatchType.BackColor = SystemColors.Window;
            cboWatchType.Cursor = Cursors.Default;
            cboWatchType.DropDownStyle = ComboBoxStyle.DropDownList;
            cboWatchType.Enabled = false;
            cboWatchType.ForeColor = SystemColors.WindowText;
            cboWatchType.Location = new Point(243, 18);
            cboWatchType.Name = "cboWatchType";
            cboWatchType.RightToLeft = RightToLeft.No;
            cboWatchType.Size = new Size(118, 21);
            cboWatchType.TabIndex = 11;
            // 
            // lvwWatchList
            // 
            lvwWatchList.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;

            lvwWatchList.BackColor = SystemColors.Window;
            lvwWatchList.Columns.AddRange(new ColumnHeader[] { _lvwWatchList_Name, _lvwWatchList_EarnDate, _lvwWatchList_Sector, _lvwWatchList_Industry, _lvwWatchList_T, _lvwWatchList_W, _lvwWatchList_AO, _lvwWatchList_B, _lvwWatchList_Tgt, _lvwWatchList_ExDate, _lvwWatchList_Yield, _lvwWatchList_MSN, _lvwWatchList_Scouter, _lvwWatchList_TS, _lvwWatchList_BO, _lvwWatchList_Rnk20d, _lvwWatchList_Rnk05d, _lvwWatchList_Rnk01d, _lvwWatchList_Rnk60m, _lvwWatchList_Min60m, _lvwWatchList_Bar05, _lvwWatchList_Bar01, _lvwWatchList_Price, _lvwWatchList_Lvl01, _lvwWatchList_Lvl05, _lvwWatchList_Lvl20, _lvwWatchList_ShortRate, _lvwWatchList_Rt25, _lvwWatchList_Rt10, _lvwWatchList_Rt2, _lvwWatchList_Rt1, _lvwWatchList_Chg });
            lvwWatchList.DefaultSortType = UI.ListViewExSortType.Automatic;
            lvwWatchList.ForeColor = SystemColors.WindowText;
            lvwWatchList.FullRowSelect = true;
            lvwWatchList.GridLines = true;
            lvwWatchList.Location = new Point(8, 47);
            lvwWatchList.Name = "lvwWatchList";
            lvwWatchList.Size = new Size(1274, 480);
            lvwWatchList.TabIndex = 6;
            lvwWatchList.TooltipStyle = UI.ListViewExTooltipStyle.None;
            lvwWatchList.UseCompatibleStateImageBehavior = false;
            lvwWatchList.View = View.Details;
            // 
            // _lvwWatchList_Name
            // 
            _lvwWatchList_Name.Text = "Name";
            // 
            // _lvwWatchList_EarnDate
            // 
            _lvwWatchList_EarnDate.Text = "Earn Date";
            _lvwWatchList_EarnDate.TextAlign = HorizontalAlignment.Center;
            _lvwWatchList_EarnDate.Width = 66;
            // 
            // _lvwWatchList_Sector
            // 
            _lvwWatchList_Sector.Text = "Sector";
            _lvwWatchList_Sector.Width = 62;
            // 
            // _lvwWatchList_Industry
            // 
            _lvwWatchList_Industry.Text = "Industry";
            _lvwWatchList_Industry.Width = 73;
            // 
            // _lvwWatchList_T
            // 
            _lvwWatchList_T.Text = "T";
            _lvwWatchList_T.TextAlign = HorizontalAlignment.Right;
            _lvwWatchList_T.Width = 27;
            // 
            // _lvwWatchList_W
            // 
            _lvwWatchList_W.Text = "W";
            _lvwWatchList_W.TextAlign = HorizontalAlignment.Right;
            _lvwWatchList_W.Width = 26;
            // 
            // _lvwWatchList_AO
            // 
            _lvwWatchList_AO.Text = "AO";
            _lvwWatchList_AO.TextAlign = HorizontalAlignment.Right;
            _lvwWatchList_AO.Width = 28;
            // 
            // _lvwWatchList_B
            // 
            _lvwWatchList_B.Text = "B";
            _lvwWatchList_B.TextAlign = HorizontalAlignment.Right;
            _lvwWatchList_B.Width = 24;
            // 
            // _lvwWatchList_Tgt
            // 
            _lvwWatchList_Tgt.Text = "Tgt%";
            _lvwWatchList_Tgt.TextAlign = HorizontalAlignment.Right;
            _lvwWatchList_Tgt.Width = 36;
            // 
            // _lvwWatchList_ExDate
            // 
            _lvwWatchList_ExDate.Text = "Ex-Dv Date";
            _lvwWatchList_ExDate.TextAlign = HorizontalAlignment.Center;
            _lvwWatchList_ExDate.Width = 67;
            // 
            // _lvwWatchList_Yield
            // 
            _lvwWatchList_Yield.Text = "Yld%";
            _lvwWatchList_Yield.TextAlign = HorizontalAlignment.Right;
            _lvwWatchList_Yield.Width = 35;
            // 
            // _lvwWatchList_MSN
            // 
            _lvwWatchList_MSN.Text = "MSN";
            _lvwWatchList_MSN.TextAlign = HorizontalAlignment.Center;
            _lvwWatchList_MSN.Width = 37;
            // 
            // _lvwWatchList_Scouter
            // 
            _lvwWatchList_Scouter.Text = "Sct";
            _lvwWatchList_Scouter.Width = 30;
            // 
            // _lvwWatchList_TS
            // 
            _lvwWatchList_TS.Text = "TS";
            _lvwWatchList_TS.Width = 26;
            // 
            // _lvwWatchList_BO
            // 
            _lvwWatchList_BO.Text = "BO";
            _lvwWatchList_BO.TextAlign = HorizontalAlignment.Right;
            _lvwWatchList_BO.Width = 35;
            // 
            // _lvwWatchList_Rnk20d
            // 
            _lvwWatchList_Rnk20d.Text = "20d";
            _lvwWatchList_Rnk20d.TextAlign = HorizontalAlignment.Right;
            _lvwWatchList_Rnk20d.Width = 31;
            // 
            // _lvwWatchList_Rnk05d
            // 
            _lvwWatchList_Rnk05d.Text = "5d";
            _lvwWatchList_Rnk05d.TextAlign = HorizontalAlignment.Right;
            _lvwWatchList_Rnk05d.Width = 31;
            // 
            // _lvwWatchList_Rnk01d
            // 
            _lvwWatchList_Rnk01d.Text = "1d";
            _lvwWatchList_Rnk01d.TextAlign = HorizontalAlignment.Right;
            _lvwWatchList_Rnk01d.Width = 31;
            // 
            // _lvwWatchList_Rnk60m
            // 
            _lvwWatchList_Rnk60m.Text = "60m";
            _lvwWatchList_Rnk60m.TextAlign = HorizontalAlignment.Right;
            _lvwWatchList_Rnk60m.Width = 36;
            // 
            // _lvwWatchList_Min60m
            // 
            _lvwWatchList_Min60m.Text = "min";
            _lvwWatchList_Min60m.TextAlign = HorizontalAlignment.Right;
            _lvwWatchList_Min60m.Width = 33;
            // 
            // _lvwWatchList_Bar05
            // 
            _lvwWatchList_Bar05.Text = "B05";
            _lvwWatchList_Bar05.TextAlign = HorizontalAlignment.Right;
            _lvwWatchList_Bar05.Width = 36;
            // 
            // _lvwWatchList_Bar01
            // 
            _lvwWatchList_Bar01.Text = "B01";
            _lvwWatchList_Bar01.TextAlign = HorizontalAlignment.Right;
            _lvwWatchList_Bar01.Width = 36;
            // 
            // _lvwWatchList_Price
            // 
            _lvwWatchList_Price.Text = "Price";
            _lvwWatchList_Price.TextAlign = HorizontalAlignment.Right;
            _lvwWatchList_Price.Width = 48;
            // 
            // _lvwWatchList_Lvl01
            // 
            _lvwWatchList_Lvl01.Text = "L01";
            _lvwWatchList_Lvl01.TextAlign = HorizontalAlignment.Right;
            _lvwWatchList_Lvl01.Width = 40;
            // 
            // _lvwWatchList_Lvl05
            // 
            _lvwWatchList_Lvl05.Text = "L05";
            _lvwWatchList_Lvl05.TextAlign = HorizontalAlignment.Right;
            _lvwWatchList_Lvl05.Width = 40;
            // 
            // _lvwWatchList_Lvl20
            // 
            _lvwWatchList_Lvl20.Text = "L20";
            _lvwWatchList_Lvl20.TextAlign = HorizontalAlignment.Right;
            _lvwWatchList_Lvl20.Width = 40;
            // 
            // _lvwWatchList_ShortRate
            // 
            _lvwWatchList_ShortRate.Text = "Sh%";
            _lvwWatchList_ShortRate.TextAlign = HorizontalAlignment.Right;
            _lvwWatchList_ShortRate.Width = 36;
            // 
            // _lvwWatchList_Rt25
            // 
            _lvwWatchList_Rt25.Text = "Rt25";
            _lvwWatchList_Rt25.TextAlign = HorizontalAlignment.Right;
            _lvwWatchList_Rt25.Width = 36;
            // 
            // _lvwWatchList_Rt10
            // 
            _lvwWatchList_Rt10.Text = "Rt10";
            _lvwWatchList_Rt10.TextAlign = HorizontalAlignment.Right;
            _lvwWatchList_Rt10.Width = 37;
            // 
            // _lvwWatchList_Rt2
            // 
            _lvwWatchList_Rt2.Text = "Rt2";
            _lvwWatchList_Rt2.TextAlign = HorizontalAlignment.Right;
            _lvwWatchList_Rt2.Width = 33;
            // 
            // _lvwWatchList_Rt1
            // 
            _lvwWatchList_Rt1.Text = "Rt1";
            _lvwWatchList_Rt1.TextAlign = HorizontalAlignment.Right;
            _lvwWatchList_Rt1.Width = 33;
            // 
            // _lvwWatchList_Chg
            // 
            _lvwWatchList_Chg.Text = "Chg%";
            _lvwWatchList_Chg.TextAlign = HorizontalAlignment.Right;
            _lvwWatchList_Chg.Width = 40;
            // 
            // lblCount
            // 
            lblCount.BackColor = SystemColors.Control;
            lblCount.BorderStyle = BorderStyle.Fixed3D;
            lblCount.Cursor = Cursors.Default;
            lblCount.ForeColor = SystemColors.ControlText;
            lblCount.Location = new Point(454, 19);
            lblCount.Name = "lblCount";
            lblCount.RightToLeft = RightToLeft.No;
            lblCount.Size = new Size(65, 18);
            lblCount.TabIndex = 15;
            lblCount.TextAlign = ContentAlignment.TopCenter;
            // 
            // FWatchList
            // 
            AutoScaleDimensions = new SizeF(6.0f, 13.0f);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.Control;
            ClientSize = new Size(1297, 548);
            Controls.Add(fraNew);
            Cursor = Cursors.Default;
            Icon = (Icon)resources.GetObject("$this.Icon");
            Location = new Point(4, 31);
            Name = "FWatchList";
            RightToLeft = RightToLeft.No;
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Watch and Track";
            fraNew.ResumeLayout(false);
            fraNew.PerformLayout();
            Load += new EventHandler(FWatchList_Load);
            FormClosed += new FormClosedEventHandler(FWatchList_FormClosed);
            ResumeLayout(false);

        }
        internal ColumnHeader _lvwWatchList_Bar05;
        internal ColumnHeader _lvwWatchList_Rnk05d;
        internal ColumnHeader _lvwWatchList_Bar01;
        internal ColumnHeader _lvwWatchList_Yield;
        internal ColumnHeader _lvwWatchList_ExDate;
        internal ColumnHeader _lvwWatchList_Lvl01;
        internal ColumnHeader _lvwWatchList_Lvl20;
        internal ColumnHeader _lvwWatchList_Rnk20d;
        public CheckBox chkShowTip;
        internal ColumnHeader _lvwWatchList_Rt25;
        internal ColumnHeader _lvwWatchList_Rt10;
        internal ColumnHeader _lvwWatchList_Rt2;
        public ComboBox cboTrackType;
        internal RadioButton optWatchType;
        internal RadioButton optTrackType;
    }
}
using System.Diagnostics;
using System.Drawing;
using System.Windows.Forms;
using UI;

namespace Blash
{
    internal partial class FSectorRadar
    {
        [DebuggerNonUserCode()]
        public FSectorRadar() : base()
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
        public Button cmdChart;
        public CheckBox chkZeroRow;
        public PictureBox picDelete;
        public PictureBox picThumbdown;
        public PictureBox picThumbup;
        public ImageList imgStocks;
        public Button cmdHideStock;
        public Button cmdUpdate;
        public Button cmdLeadLag;
        public Button cmdUpdateStock;
        public ColumnHeader _lvwSectorData_Industry;
        public ColumnHeader _lvwSectorData_Sector;
        public ColumnHeader _lvwSectorData_Num;
        public ColumnHeader _lvwSectorData_Long;
        public ColumnHeader _lvwSectorData_Short;
        public ColumnHeader _lvwSectorData_PE;
        public ColumnHeader _lvwSectorData_ROE;
        public ListViewEx lvwSectorData;
        public ColumnHeader _lvwSectorStocks_Name;
        public ColumnHeader _lvwSectorStocks_EarnDate;
        public ColumnHeader _lvwSectorStocks_M;
        public ColumnHeader _lvwSectorStocks_W;
        public ColumnHeader _lvwSectorStocks_PR;
        public ColumnHeader _lvwSectorStocks_MSN;
        public ColumnHeader _lvwSectorStocks_Rt100;
        public ColumnHeader _lvwSectorStocks_Rt20;
        public ColumnHeader _lvwSectorStocks_BOR;
        public ColumnHeader _lvwSectorStocks_PE;
        public ColumnHeader _lvwSectorStocks_PB;
        public ListViewEx lvwSectorStocks;
        // NOTE: The following procedure is required by the Windows Form Designer
        // It can be modified using the Windows Form Designer.
        // Do not modify it using the code editor.
        [DebuggerStepThrough()]
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            var resources = new System.ComponentModel.ComponentResourceManager(typeof(FSectorRadar));
            cmdChart = new Button();
            cmdChart.Click += new EventHandler(cmdChart_Click);
            chkZeroRow = new CheckBox();
            chkZeroRow.CheckStateChanged += new EventHandler(chkZeroRow_CheckStateChanged);
            picDelete = new PictureBox();
            picDelete.DragDrop += new DragEventHandler(picDelete_OLEDragDrop);
            picDelete.DragEnter += new DragEventHandler(picRating_DragEnter);
            picThumbdown = new PictureBox();
            picThumbdown.DragDrop += new DragEventHandler(picThumbdown_OLEDragDrop);
            picThumbdown.DragEnter += new DragEventHandler(picRating_DragEnter);
            picThumbup = new PictureBox();
            picThumbup.DragDrop += new DragEventHandler(picThumbup_OLEDragDrop);
            picThumbup.DragEnter += new DragEventHandler(picRating_DragEnter);
            imgStocks = new ImageList(components);
            cmdHideStock = new Button();
            cmdUpdate = new Button();
            cmdUpdate.Click += new EventHandler(cmdUpdate_Click);
            cmdLeadLag = new Button();
            cmdLeadLag.Click += new EventHandler(cmdLeadLag_Click);
            cmdUpdateStock = new Button();
            cmdUpdateStock.Click += new EventHandler(cmdUpdateStock_Click);
            lvwSectorData = new UI.ListViewEx();
            lvwSectorData.ItemLeftClick += lvwSectorData_ItemClick;
            lvwSectorData.ItemDoubleClick += lvwSectorData_ItemDoubleClick;
            _lvwSectorData_Industry = new ColumnHeader();
            _lvwSectorData_Sector = new ColumnHeader();
            _lvwSectorData_Num = new ColumnHeader();
            _lvwSectorData_Long = new ColumnHeader();
            _lvwSectorData_Short = new ColumnHeader();
            _lvwSectorData_PE = new ColumnHeader();
            _lvwSectorData_ROE = new ColumnHeader();
            _lvwSectorData_Yield = new ColumnHeader();
            _lvwSectorData_Profit = new ColumnHeader();
            _lvwSectorData_PB = new ColumnHeader();
            _lvwSectorData_Debt = new ColumnHeader();
            _lvwSectorData_Change = new ColumnHeader();
            _lvwSectorData_Time = new ColumnHeader();
            lvwSectorStocks = new UI.ListViewEx();
            lvwSectorStocks.ItemDoubleClick += lvwSectorStocks_ItemDoubleClick;
            lvwSectorStocks.ItemRightClick += lvwSectorStocks_ItemRightClick;
            lvwSectorStocks.ItemDrag += lvwSectorStocks_ItemDrag;
            _lvwSectorStocks_Name = new ColumnHeader();
            _lvwSectorStocks_EarnDate = new ColumnHeader();
            _lvwSectorStocks_M = new ColumnHeader();
            _lvwSectorStocks_W = new ColumnHeader();
            _lvwSectorStocks_PR = new ColumnHeader();
            _lvwSectorStocks_MSN = new ColumnHeader();
            _lvwSectorStocks_BOR = new ColumnHeader();
            _lvwSectorStocks_Rt100 = new ColumnHeader();
            _lvwSectorStocks_Rt20 = new ColumnHeader();
            _lvwSectorStocks_Bar = new ColumnHeader();
            _lvwSectorStocks_Beta = new ColumnHeader();
            _lvwSectorStocks_PE = new ColumnHeader();
            _lvwSectorStocks_PB = new ColumnHeader();
            _lvwSectorStocks_Debt = new ColumnHeader();
            _lvwSectorStocks_ROE = new ColumnHeader();
            _lvwSectorStocks_ShortRatio = new ColumnHeader();
            _lvwSectorStocks_Yield = new ColumnHeader();
            _lvwSectorStocks_Growth = new ColumnHeader();
            _lvwSectorStocks_PEG = new ColumnHeader();
            _lvwSectorStocks_Price = new ColumnHeader();
            _lvwSectorStocks_TS = new ColumnHeader();
            _lvwSectorStocks_Scouter = new ColumnHeader();
            _lvwSectorStocks_Track = new ColumnHeader();
            _lvwSectorStocks_Chg = new ColumnHeader();
            SplitContainer1 = new SplitContainer();
            ((System.ComponentModel.ISupportInitialize)picDelete).BeginInit();
            ((System.ComponentModel.ISupportInitialize)picThumbdown).BeginInit();
            ((System.ComponentModel.ISupportInitialize)picThumbup).BeginInit();
            SplitContainer1.Panel1.SuspendLayout();
            SplitContainer1.Panel2.SuspendLayout();
            SplitContainer1.SuspendLayout();
            SuspendLayout();
            // 
            // cmdChart
            // 
            cmdChart.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            cmdChart.BackColor = SystemColors.Control;
            cmdChart.Cursor = Cursors.Default;
            cmdChart.ForeColor = SystemColors.ControlText;
            cmdChart.Location = new Point(740, 203);
            cmdChart.Name = "cmdChart";
            cmdChart.RightToLeft = RightToLeft.No;
            cmdChart.Size = new Size(101, 25);
            cmdChart.TabIndex = 10;
            cmdChart.Text = "Chart";
            cmdChart.UseVisualStyleBackColor = false;
            // 
            // chkZeroRow
            // 
            chkZeroRow.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            chkZeroRow.BackColor = SystemColors.Control;
            chkZeroRow.Cursor = Cursors.Default;
            chkZeroRow.ForeColor = SystemColors.ControlText;
            chkZeroRow.Location = new Point(9, 203);
            chkZeroRow.Name = "chkZeroRow";
            chkZeroRow.RightToLeft = RightToLeft.No;
            chkZeroRow.Size = new Size(108, 21);
            chkZeroRow.TabIndex = 9;
            chkZeroRow.Text = "Show Zero Row";
            chkZeroRow.UseVisualStyleBackColor = false;
            // 
            // picDelete
            // 
            picDelete.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            picDelete.BackColor = SystemColors.Control;
            picDelete.Cursor = Cursors.Default;
            picDelete.ForeColor = SystemColors.ControlText;
            picDelete.Image = (Image)resources.GetObject("picDelete.Image");
            picDelete.Location = new Point(92, 192);
            picDelete.Name = "picDelete";
            picDelete.RightToLeft = RightToLeft.No;
            picDelete.Size = new Size(32, 32);
            picDelete.SizeMode = PictureBoxSizeMode.AutoSize;
            picDelete.TabIndex = 8;
            picDelete.TabStop = false;
            // 
            // picThumbdown
            // 
            picThumbdown.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            picThumbdown.BackColor = SystemColors.Control;
            picThumbdown.Cursor = Cursors.Default;
            picThumbdown.ForeColor = SystemColors.ControlText;
            picThumbdown.Image = (Image)resources.GetObject("picThumbdown.Image");
            picThumbdown.Location = new Point(54, 192);
            picThumbdown.Name = "picThumbdown";
            picThumbdown.RightToLeft = RightToLeft.No;
            picThumbdown.Size = new Size(32, 32);
            picThumbdown.SizeMode = PictureBoxSizeMode.AutoSize;
            picThumbdown.TabIndex = 7;
            picThumbdown.TabStop = false;
            // 
            // picThumbup
            // 
            picThumbup.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            picThumbup.BackColor = SystemColors.Control;
            picThumbup.Cursor = Cursors.Default;
            picThumbup.ForeColor = SystemColors.ControlText;
            picThumbup.Image = (Image)resources.GetObject("picThumbup.Image");
            picThumbup.Location = new Point(16, 192);
            picThumbup.Name = "picThumbup";
            picThumbup.RightToLeft = RightToLeft.No;
            picThumbup.Size = new Size(32, 32);
            picThumbup.SizeMode = PictureBoxSizeMode.AutoSize;
            picThumbup.TabIndex = 6;
            picThumbup.TabStop = false;
            // 
            // imgStocks
            // 
            imgStocks.ImageStream = (ImageListStreamer)resources.GetObject("imgStocks.ImageStream");
            imgStocks.TransparentColor = Color.FromArgb(192, 192, 192);
            imgStocks.Images.SetKeyName(0, "GOOD");
            imgStocks.Images.SetKeyName(1, "BAD");
            // 
            // cmdHideStock
            // 
            cmdHideStock.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            cmdHideStock.BackColor = SystemColors.Control;
            cmdHideStock.Cursor = Cursors.Default;
            cmdHideStock.ForeColor = SystemColors.ControlText;
            cmdHideStock.Location = new Point(508, 203);
            cmdHideStock.Name = "cmdHideStock";
            cmdHideStock.RightToLeft = RightToLeft.No;
            cmdHideStock.Size = new Size(101, 25);
            cmdHideStock.TabIndex = 5;
            cmdHideStock.Text = "Hide Stock";
            cmdHideStock.UseVisualStyleBackColor = false;
            cmdHideStock.Visible = false;
            // 
            // cmdUpdate
            // 
            cmdUpdate.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            cmdUpdate.BackColor = SystemColors.Control;
            cmdUpdate.Cursor = Cursors.Default;
            cmdUpdate.ForeColor = SystemColors.ControlText;
            cmdUpdate.Location = new Point(853, 203);
            cmdUpdate.Name = "cmdUpdate";
            cmdUpdate.RightToLeft = RightToLeft.No;
            cmdUpdate.Size = new Size(101, 25);
            cmdUpdate.TabIndex = 3;
            cmdUpdate.Text = "Scan Industry";
            cmdUpdate.UseVisualStyleBackColor = false;
            // 
            // cmdLeadLag
            // 
            cmdLeadLag.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            cmdLeadLag.BackColor = SystemColors.Control;
            cmdLeadLag.Cursor = Cursors.Default;
            cmdLeadLag.ForeColor = SystemColors.ControlText;
            cmdLeadLag.Location = new Point(624, 203);
            cmdLeadLag.Name = "cmdLeadLag";
            cmdLeadLag.RightToLeft = RightToLeft.No;
            cmdLeadLag.Size = new Size(101, 25);
            cmdLeadLag.TabIndex = 2;
            cmdLeadLag.Text = "Leaders/Laggers";
            cmdLeadLag.UseVisualStyleBackColor = false;
            // 
            // cmdUpdateStock
            // 
            cmdUpdateStock.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            cmdUpdateStock.BackColor = SystemColors.Control;
            cmdUpdateStock.Cursor = Cursors.Default;
            cmdUpdateStock.ForeColor = SystemColors.ControlText;
            cmdUpdateStock.Location = new Point(853, 192);
            cmdUpdateStock.Name = "cmdUpdateStock";
            cmdUpdateStock.RightToLeft = RightToLeft.No;
            cmdUpdateStock.Size = new Size(101, 25);
            cmdUpdateStock.TabIndex = 1;
            cmdUpdateStock.Text = "Scan Stock";
            cmdUpdateStock.UseVisualStyleBackColor = false;
            // 
            // lvwSectorData
            // 
            lvwSectorData.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            lvwSectorData.BackColor = SystemColors.Window;
            lvwSectorData.Columns.AddRange(new ColumnHeader[] { _lvwSectorData_Industry, _lvwSectorData_Sector, _lvwSectorData_Num, _lvwSectorData_Long, _lvwSectorData_Short, _lvwSectorData_PE, _lvwSectorData_ROE, _lvwSectorData_Yield, _lvwSectorData_Profit, _lvwSectorData_PB, _lvwSectorData_Debt, _lvwSectorData_Change, _lvwSectorData_Time });
            lvwSectorData.DefaultSortType = UI.ListViewExSortType.Automatic;
            lvwSectorData.ForeColor = SystemColors.WindowText;
            lvwSectorData.FullRowSelect = true;
            lvwSectorData.GridLines = true;
            lvwSectorData.HideSelection = false;
            lvwSectorData.LabelWrap = false;
            lvwSectorData.Location = new Point(3, 3);
            lvwSectorData.Name = "lvwSectorData";
            lvwSectorData.Size = new Size(951, 192);
            lvwSectorData.SmallImageList = imgStocks;
            lvwSectorData.TabIndex = 0;
            lvwSectorData.TooltipStyle = UI.ListViewExTooltipStyle.None;
            lvwSectorData.UseCompatibleStateImageBehavior = false;
            lvwSectorData.View = View.Details;
            // 
            // _lvwSectorData_Industry
            // 
            _lvwSectorData_Industry.Text = "Industry Name";
            _lvwSectorData_Industry.Width = 245;
            // 
            // _lvwSectorData_Sector
            // 
            _lvwSectorData_Sector.Text = "Sector Name";
            _lvwSectorData_Sector.Width = 112;
            // 
            // _lvwSectorData_Num
            // 
            _lvwSectorData_Num.Text = "Num";
            _lvwSectorData_Num.TextAlign = HorizontalAlignment.Right;
            _lvwSectorData_Num.Width = 35;
            // 
            // _lvwSectorData_Long
            // 
            _lvwSectorData_Long.Text = "L#";
            _lvwSectorData_Long.TextAlign = HorizontalAlignment.Right;
            _lvwSectorData_Long.Width = 30;
            // 
            // _lvwSectorData_Short
            // 
            _lvwSectorData_Short.Text = "S#";
            _lvwSectorData_Short.TextAlign = HorizontalAlignment.Right;
            _lvwSectorData_Short.Width = 30;
            // 
            // _lvwSectorData_PE
            // 
            _lvwSectorData_PE.Text = "P/E";
            _lvwSectorData_PE.TextAlign = HorizontalAlignment.Right;
            _lvwSectorData_PE.Width = 41;
            // 
            // _lvwSectorData_ROE
            // 
            _lvwSectorData_ROE.Text = "ROE";
            _lvwSectorData_ROE.TextAlign = HorizontalAlignment.Right;
            _lvwSectorData_ROE.Width = 35;
            // 
            // _lvwSectorData_Yield
            // 
            _lvwSectorData_Yield.Text = "Yld%";
            _lvwSectorData_Yield.TextAlign = HorizontalAlignment.Right;
            _lvwSectorData_Yield.Width = 36;
            // 
            // _lvwSectorData_Profit
            // 
            _lvwSectorData_Profit.Text = "Profit";
            _lvwSectorData_Profit.TextAlign = HorizontalAlignment.Right;
            _lvwSectorData_Profit.Width = 36;
            // 
            // _lvwSectorData_PB
            // 
            _lvwSectorData_PB.Text = "P/B";
            _lvwSectorData_PB.TextAlign = HorizontalAlignment.Right;
            _lvwSectorData_PB.Width = 43;
            // 
            // _lvwSectorData_Debt
            // 
            _lvwSectorData_Debt.Text = "Dbt%";
            _lvwSectorData_Debt.TextAlign = HorizontalAlignment.Right;
            _lvwSectorData_Debt.Width = 38;
            // 
            // _lvwSectorData_Change
            // 
            _lvwSectorData_Change.Text = "Chg%";
            _lvwSectorData_Change.TextAlign = HorizontalAlignment.Right;
            _lvwSectorData_Change.Width = 40;
            // 
            // _lvwSectorData_Time
            // 
            _lvwSectorData_Time.Text = "Time";
            _lvwSectorData_Time.TextAlign = HorizontalAlignment.Right;
            _lvwSectorData_Time.Width = 42;
            // 
            // lvwSectorStocks
            // 
            lvwSectorStocks.AllowDrop = true;
            lvwSectorStocks.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            lvwSectorStocks.BackColor = SystemColors.Window;
            lvwSectorStocks.Columns.AddRange(new ColumnHeader[] { _lvwSectorStocks_Name, _lvwSectorStocks_EarnDate, _lvwSectorStocks_M, _lvwSectorStocks_W, _lvwSectorStocks_PR, _lvwSectorStocks_MSN, _lvwSectorStocks_BOR, _lvwSectorStocks_TS, _lvwSectorStocks_Scouter, _lvwSectorStocks_Rt100, _lvwSectorStocks_Rt20, _lvwSectorStocks_Bar, _lvwSectorStocks_Beta, _lvwSectorStocks_PE, _lvwSectorStocks_PB, _lvwSectorStocks_Debt, _lvwSectorStocks_ROE, _lvwSectorStocks_ShortRatio, _lvwSectorStocks_Yield, _lvwSectorStocks_Growth, _lvwSectorStocks_PEG, _lvwSectorStocks_Price, _lvwSectorStocks_Track, _lvwSectorStocks_Chg });
            lvwSectorStocks.DefaultSortType = UI.ListViewExSortType.Automatic;
            lvwSectorStocks.ForeColor = SystemColors.WindowText;
            lvwSectorStocks.FullRowSelect = true;
            lvwSectorStocks.GridLines = true;
            lvwSectorStocks.HideSelection = false;
            lvwSectorStocks.LabelWrap = false;
            lvwSectorStocks.Location = new Point(3, 3);
            lvwSectorStocks.Name = "lvwSectorStocks";
            lvwSectorStocks.Size = new Size(951, 183);
            lvwSectorStocks.SmallImageList = imgStocks;
            lvwSectorStocks.TabIndex = 4;
            lvwSectorStocks.TooltipStyle = UI.ListViewExTooltipStyle.None;
            lvwSectorStocks.UseCompatibleStateImageBehavior = false;
            lvwSectorStocks.View = View.Details;
            // 
            // _lvwSectorStocks_Name
            // 
            _lvwSectorStocks_Name.Text = "Name";
            _lvwSectorStocks_Name.Width = 70;
            // 
            // _lvwSectorStocks_EarnDate
            // 
            _lvwSectorStocks_EarnDate.Text = "Earn Date";
            _lvwSectorStocks_EarnDate.TextAlign = HorizontalAlignment.Center;
            // 
            // _lvwSectorStocks_M
            // 
            _lvwSectorStocks_M.Text = "M";
            _lvwSectorStocks_M.TextAlign = HorizontalAlignment.Right;
            _lvwSectorStocks_M.Width = 28;
            // 
            // _lvwSectorStocks_W
            // 
            _lvwSectorStocks_W.Text = "W";
            _lvwSectorStocks_W.TextAlign = HorizontalAlignment.Right;
            _lvwSectorStocks_W.Width = 29;
            // 
            // _lvwSectorStocks_PR
            // 
            _lvwSectorStocks_PR.Text = "PR";
            _lvwSectorStocks_PR.TextAlign = HorizontalAlignment.Right;
            _lvwSectorStocks_PR.Width = 27;
            // 
            // _lvwSectorStocks_MSN
            // 
            _lvwSectorStocks_MSN.Text = "MSN";
            _lvwSectorStocks_MSN.TextAlign = HorizontalAlignment.Center;
            _lvwSectorStocks_MSN.Width = 40;
            // 
            // _lvwSectorStocks_BOR
            // 
            _lvwSectorStocks_BOR.Text = "BOR";
            _lvwSectorStocks_BOR.TextAlign = HorizontalAlignment.Right;
            _lvwSectorStocks_BOR.Width = 39;
            // 
            // _lvwSectorStocks_Rt100
            // 
            _lvwSectorStocks_Rt100.Text = "Rt100";
            _lvwSectorStocks_Rt100.TextAlign = HorizontalAlignment.Right;
            _lvwSectorStocks_Rt100.Width = 42;
            // 
            // _lvwSectorStocks_Rt20
            // 
            _lvwSectorStocks_Rt20.Text = "Rt20";
            _lvwSectorStocks_Rt20.TextAlign = HorizontalAlignment.Right;
            _lvwSectorStocks_Rt20.Width = 35;
            // 
            // _lvwSectorStocks_Bar
            // 
            _lvwSectorStocks_Bar.Text = "Bar";
            _lvwSectorStocks_Bar.TextAlign = HorizontalAlignment.Right;
            _lvwSectorStocks_Bar.Width = 30;
            // 
            // _lvwSectorStocks_Beta
            // 
            _lvwSectorStocks_Beta.Text = "Bta";
            _lvwSectorStocks_Beta.TextAlign = HorizontalAlignment.Right;
            _lvwSectorStocks_Beta.Width = 30;
            // 
            // _lvwSectorStocks_PE
            // 
            _lvwSectorStocks_PE.Text = "P/E";
            _lvwSectorStocks_PE.TextAlign = HorizontalAlignment.Right;
            _lvwSectorStocks_PE.Width = 39;
            // 
            // _lvwSectorStocks_PB
            // 
            _lvwSectorStocks_PB.Text = "P/B";
            _lvwSectorStocks_PB.TextAlign = HorizontalAlignment.Right;
            _lvwSectorStocks_PB.Width = 37;
            // 
            // _lvwSectorStocks_Debt
            // 
            _lvwSectorStocks_Debt.Text = "Debt";
            _lvwSectorStocks_Debt.TextAlign = HorizontalAlignment.Right;
            _lvwSectorStocks_Debt.Width = 40;
            // 
            // _lvwSectorStocks_ROE
            // 
            _lvwSectorStocks_ROE.Text = "ROE";
            _lvwSectorStocks_ROE.TextAlign = HorizontalAlignment.Right;
            _lvwSectorStocks_ROE.Width = 41;
            // 
            // _lvwSectorStocks_ShortRatio
            // 
            _lvwSectorStocks_ShortRatio.Text = "Sht%";
            _lvwSectorStocks_ShortRatio.TextAlign = HorizontalAlignment.Right;
            _lvwSectorStocks_ShortRatio.Width = 37;
            // 
            // _lvwSectorStocks_Yield
            // 
            _lvwSectorStocks_Yield.Text = "Yld%";
            _lvwSectorStocks_Yield.TextAlign = HorizontalAlignment.Right;
            _lvwSectorStocks_Yield.Width = 36;
            // 
            // _lvwSectorStocks_Growth
            // 
            _lvwSectorStocks_Growth.Text = "Grwth";
            _lvwSectorStocks_Growth.TextAlign = HorizontalAlignment.Right;
            _lvwSectorStocks_Growth.Width = 40;
            // 
            // _lvwSectorStocks_PEG
            // 
            _lvwSectorStocks_PEG.Text = "Peg";
            _lvwSectorStocks_PEG.TextAlign = HorizontalAlignment.Right;
            _lvwSectorStocks_PEG.Width = 32;
            // 
            // _lvwSectorStocks_Price
            // 
            _lvwSectorStocks_Price.Text = "Price";
            _lvwSectorStocks_Price.TextAlign = HorizontalAlignment.Right;
            _lvwSectorStocks_Price.Width = 47;
            // 
            // _lvwSectorStocks_TS
            // 
            _lvwSectorStocks_TS.Text = "TS";
            _lvwSectorStocks_TS.Width = 31;
            // 
            // _lvwSectorStocks_Scouter
            // 
            _lvwSectorStocks_Scouter.Text = "Sct";
            _lvwSectorStocks_Scouter.Width = 30;
            // 
            // _lvwSectorStocks_Track
            // 
            _lvwSectorStocks_Track.Text = "Trk";
            _lvwSectorStocks_Track.Width = 28;
            // 
            // _lvwSectorStocks_Chg
            // 
            _lvwSectorStocks_Chg.Text = "Chg%";
            _lvwSectorStocks_Chg.TextAlign = HorizontalAlignment.Right;
            _lvwSectorStocks_Chg.Width = 40;
            // 
            // SplitContainer1
            // 
            SplitContainer1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            SplitContainer1.Location = new Point(3, 3);
            SplitContainer1.Name = "SplitContainer1";
            SplitContainer1.Orientation = Orientation.Horizontal;
            // 
            // SplitContainer1.Panel1
            // 
            SplitContainer1.Panel1.Controls.Add(cmdUpdate);
            SplitContainer1.Panel1.Controls.Add(chkZeroRow);
            SplitContainer1.Panel1.Controls.Add(cmdChart);
            SplitContainer1.Panel1.Controls.Add(cmdHideStock);
            SplitContainer1.Panel1.Controls.Add(cmdLeadLag);
            SplitContainer1.Panel1.Controls.Add(lvwSectorData);
            // 
            // SplitContainer1.Panel2
            // 
            SplitContainer1.Panel2.Controls.Add(picDelete);
            SplitContainer1.Panel2.Controls.Add(picThumbdown);
            SplitContainer1.Panel2.Controls.Add(picThumbup);
            SplitContainer1.Panel2.Controls.Add(cmdUpdateStock);
            SplitContainer1.Panel2.Controls.Add(lvwSectorStocks);
            SplitContainer1.Size = new Size(960, 462);
            SplitContainer1.SplitterDistance = 231;
            SplitContainer1.TabIndex = 11;
            // 
            // FSectorRadar
            // 
            AutoScaleDimensions = new SizeF(6.0f, 13.0f);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.Control;
            ClientSize = new Size(967, 468);
            Controls.Add(SplitContainer1);
            Cursor = Cursors.Default;
            Icon = (Icon)resources.GetObject("$this.Icon");
            Location = new Point(3, 25);
            MaximizeBox = false;
            Name = "FSectorRadar";
            RightToLeft = RightToLeft.No;
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Sector/Industry Scanner";
            ((System.ComponentModel.ISupportInitialize)picDelete).EndInit();
            ((System.ComponentModel.ISupportInitialize)picThumbdown).EndInit();
            ((System.ComponentModel.ISupportInitialize)picThumbup).EndInit();
            SplitContainer1.Panel1.ResumeLayout(false);
            SplitContainer1.Panel2.ResumeLayout(false);
            SplitContainer1.Panel2.PerformLayout();
            SplitContainer1.ResumeLayout(false);
            Load += new EventHandler(FSectorRadar_Load);
            FormClosed += new FormClosedEventHandler(FSectorRadar_FormClosed);
            ResumeLayout(false);

        }
        internal ColumnHeader _lvwSectorStocks_Debt;
        internal ColumnHeader _lvwSectorStocks_ROE;
        internal ColumnHeader _lvwSectorStocks_ShortRatio;
        internal ColumnHeader _lvwSectorStocks_Yield;
        internal ColumnHeader _lvwSectorStocks_Growth;
        internal ColumnHeader _lvwSectorStocks_Price;
        internal ColumnHeader _lvwSectorStocks_Chg;
        internal ColumnHeader _lvwSectorData_Yield;
        internal ColumnHeader _lvwSectorData_Profit;
        internal ColumnHeader _lvwSectorData_PB;
        internal ColumnHeader _lvwSectorData_Debt;
        internal ColumnHeader _lvwSectorData_Change;
        internal ColumnHeader _lvwSectorData_Time;
        internal ColumnHeader _lvwSectorStocks_TS;
        internal ColumnHeader _lvwSectorStocks_Scouter;
        internal ColumnHeader _lvwSectorStocks_Track;
        internal ColumnHeader _lvwSectorStocks_PEG;
        internal ColumnHeader _lvwSectorStocks_Bar;
        internal ColumnHeader _lvwSectorStocks_Beta;
        internal SplitContainer SplitContainer1;
    }
}
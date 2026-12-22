using System.Diagnostics;
using System.Drawing;
using System.Windows.Forms;
using UI;

namespace Blash
{
    internal partial class mdiBLASH
    {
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
        internal ToolStripStatusLabel pnlNumber;
        internal ToolStripProgressBar prgServer;
        internal ToolStripStatusLabel pnlDate;
        internal ToolStripStatusLabel pnlBuild;
        internal StatusStrip stbStock;
        internal ToolStripMenuItem _mnuFile_0;
        internal ToolStripMenuItem _mnuFile_1;
        internal ToolStripMenuItem _mnuFile_2;
        internal ToolStripSeparator _mnuFile_3;
        internal ToolStripMenuItem _mnuFile_4;
        internal ToolStripMenuItem _mnuFile_5;
        internal ToolStripMenuItem _mnuFile_6;
        internal ToolStripMenuItem _mnuFile_7;
        internal ToolStripSeparator _mnuFile_8;
        internal ToolStripMenuItem _mnuFile_9;
        internal ToolStripMenuItem _mnuFile_10;
        internal ToolStripMenuItem _mnuFile_11;
        internal ToolStripSeparator _mnuFile_12;
        internal ToolStripMenuItem _mnuFile_13;
        internal ToolStripMenuItem _mnuFile_14;
        internal ToolStripSeparator _mnuFile_15;
        internal ToolStripMenuItem _mnuFile_16;
        internal ToolStripMenuItem _mnuFile_17;
        internal ToolStripMenuItem mnuFileTitle;
        internal ToolStripMenuItem _mnuTool_0;
        internal ToolStripMenuItem _mnuTool_1;
        internal ToolStripSeparator _mnuTool_2;
        internal ToolStripMenuItem _mnuTool_3;
        internal ToolStripMenuItem _mnuTool_4;
        internal ToolStripSeparator _mnuTool_5;
        internal ToolStripMenuItem _mnuTool_6;
        internal ToolStripMenuItem _mnuTool_7;
        internal ToolStripMenuItem mnuToolTitle;
        internal ToolStripMenuItem _mnuWindow_0;
        internal ToolStripMenuItem _mnuWindow_1;
        internal ToolStripMenuItem _mnuWindow_2;
        internal ToolStripSeparator _mnuWindow_3;
        internal ToolStripMenuItem _mnuWindow_4;
        internal ToolStripMenuItem mnuWindowTitle;
        internal MenuStrip msMain;
        // NOTE: The following procedure is required by the Windows Form Designer
        // It can be modified using the Windows Form Designer.
        // Do not modify it using the code editor.
        [DebuggerStepThrough()]
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            var resources = new System.ComponentModel.ComponentResourceManager(typeof(mdiBLASH));
            prgServer = new ToolStripProgressBar();
            stbStock = new StatusStrip();
            pnlNumber = new ToolStripStatusLabel();
            pnlDate = new ToolStripStatusLabel();
            pnlMode = new ToolStripStatusLabel();
            pnlMode.MouseDown += new MouseEventHandler(pnlMode_MouseDown);
            tsStreamer = new ToolStripStatusLabel();
            tsStreamer.DoubleClick += new EventHandler(tsStreamer_DoubleClick);
            pnlPadding = new ToolStripStatusLabel();
            pnlBuild = new ToolStripStatusLabel();
            _mnuFile_0 = new ToolStripMenuItem();
            _mnuFile_0.Click += new EventHandler(mnuFile_Click);
            _mnuFile_1 = new ToolStripMenuItem();
            _mnuFile_1.Click += new EventHandler(mnuFile_Click);
            _mnuFile_2 = new ToolStripMenuItem();
            _mnuFile_2.Click += new EventHandler(mnuFile_Click);
            _mnuFile_4 = new ToolStripMenuItem();
            _mnuFile_4.Click += new EventHandler(mnuFile_Click);
            _mnuFile_5 = new ToolStripMenuItem();
            _mnuFile_5.Click += new EventHandler(mnuFile_Click);
            _mnuFile_6 = new ToolStripMenuItem();
            _mnuFile_6.Click += new EventHandler(mnuFile_Click);
            _mnuFile_7 = new ToolStripMenuItem();
            _mnuFile_7.Click += new EventHandler(mnuFile_Click);
            _mnuFile_9 = new ToolStripMenuItem();
            _mnuFile_9.Click += new EventHandler(mnuFile_Click);
            mnuGetSecurities = new ToolStripMenuItem();
            mnuGetSecurities.Click += new EventHandler(mnuGetSecurities_Click);
            mnuGetSecurities.MouseEnter += new EventHandler(mnuGetSecurities_MouseEnter);
            mnuGetETFs = new ToolStripMenuItem();
            mnuGetETFs.Click += new EventHandler(mnuGetETFs_Click);
            mnuGetAddresses = new ToolStripMenuItem();
            mnuGetAddresses.Click += new EventHandler(mnuGetAddresses_Click);
            mnuGetSplits = new ToolStripMenuItem();
            mnuGetSplits.Click += new EventHandler(mnuGetSplits_Click);
            mnuGetERs = new ToolStripMenuItem();
            mnuGetERs.Click += new EventHandler(mnuGetERs_Click);
            mnuGetRatings = new ToolStripMenuItem();
            mnuGetRatings.Click += new EventHandler(mnuGetRatings_Click);
            _mnuFile_10 = new ToolStripMenuItem();
            _mnuFile_10.Click += new EventHandler(mnuFile_Click);
            _mnuFile_11 = new ToolStripMenuItem();
            _mnuFile_11.Click += new EventHandler(mnuFile_Click);
            _mnuFile_13 = new ToolStripMenuItem();
            _mnuFile_13.Click += new EventHandler(mnuFile_Click);
            _mnuFile_14 = new ToolStripMenuItem();
            _mnuFile_14.Click += new EventHandler(mnuFile_Click);
            _mnuFile_16 = new ToolStripMenuItem();
            _mnuFile_16.Click += new EventHandler(mnuFile_Click);
            _mnuFile_17 = new ToolStripMenuItem();
            _mnuFile_17.Click += new EventHandler(mnuFile_Click);
            _mnuTool_0 = new ToolStripMenuItem();
            _mnuTool_0.Click += new EventHandler(mnuTool_Click);
            _mnuTool_1 = new ToolStripMenuItem();
            _mnuTool_1.Click += new EventHandler(mnuTool_Click);
            _mnuTool_3 = new ToolStripMenuItem();
            _mnuTool_3.Click += new EventHandler(mnuTool_Click);
            _mnuTool_4 = new ToolStripMenuItem();
            _mnuTool_4.Click += new EventHandler(mnuTool_Click);
            _mnuTool_6 = new ToolStripMenuItem();
            _mnuTool_6.Click += new EventHandler(mnuTool_Click);
            _mnuTool_7 = new ToolStripMenuItem();
            _mnuTool_7.Click += new EventHandler(mnuTool_Click);
            _mnuWindow_0 = new ToolStripMenuItem();
            _mnuWindow_0.Click += new EventHandler(mnuWindow_Click);
            _mnuWindow_1 = new ToolStripMenuItem();
            _mnuWindow_1.Click += new EventHandler(mnuWindow_Click);
            _mnuWindow_2 = new ToolStripMenuItem();
            _mnuWindow_2.Click += new EventHandler(mnuWindow_Click);
            _mnuWindow_4 = new ToolStripMenuItem();
            _mnuWindow_4.Click += new EventHandler(mnuWindow_Click);
            msMain = new MenuStrip();
            mnuFileTitle = new ToolStripMenuItem();
            _mnuFile_3 = new ToolStripSeparator();
            _mnuFile_3.Click += new EventHandler(mnuFile_Click);
            _mnuFile_8 = new ToolStripSeparator();
            _mnuFile_8.Click += new EventHandler(mnuFile_Click);
            _mnuFile_12 = new ToolStripSeparator();
            _mnuFile_12.Click += new EventHandler(mnuFile_Click);
            _mnuFile_15 = new ToolStripSeparator();
            _mnuFile_15.Click += new EventHandler(mnuFile_Click);
            mnuToolTitle = new ToolStripMenuItem();
            _mnuTool_9 = new ToolStripMenuItem();
            _mnuTool_9.Click += new EventHandler(mnuTool_Click);
            _mnuTool_2 = new ToolStripSeparator();
            _mnuTool_2.Click += new EventHandler(mnuTool_Click);
            _mnuToolMarketTracker = new ToolStripMenuItem();
            _mnuToolMarketTracker.Click += new EventHandler(_mnuToolMarketTracker_Click);
            _mnuTool_5 = new ToolStripSeparator();
            _mnuTool_5.Click += new EventHandler(mnuTool_Click);
            _mnuToolChinaMarket = new ToolStripMenuItem();
            _mnuToolOtherStocks = new ToolStripMenuItem();
            ToolStripSeparator10 = new ToolStripSeparator();
            _mnuTool_8 = new ToolStripMenuItem();
            _mnuTool_8.Click += new EventHandler(mnuTool_Click);
            ToolStripSeparator1 = new ToolStripSeparator();
            _mnuTool_10 = new ToolStripMenuItem();
            _mnuTool_10.Click += new EventHandler(mnuTool_Click);
            _mnuNewLinks = new ToolStripMenuItem();
            mnuData = new ToolStripMenuItem();
            mnuDataServer = new ToolStripMenuItem();
            mnuDataServer.Click += new EventHandler(mnuServerMenuItem_Click);
            ToolStripSeparator2 = new ToolStripSeparator();
            mnuDataConnect = new ToolStripMenuItem();
            mnuDataConnect.Click += new EventHandler(mnuConnectMenuItem_Click);
            mnuDataDisconnect = new ToolStripMenuItem();
            mnuDataDisconnect.Click += new EventHandler(mnuDisconnectMenuItem_Click);
            mnuDataRestartServer = new ToolStripMenuItem();
            mnuDataRestartServer.Click += new EventHandler(mnuDataRestartServer_Click);
            ToolStripSeparator5 = new ToolStripSeparator();
            mnuDBAdmin = new ToolStripMenuItem();
            mnuRefreshLinks = new ToolStripMenuItem();
            mnuRefreshLinks.Click += new EventHandler(mnuRefreshLinks_Click);
            ToolStripSeparator4 = new ToolStripSeparator();
            mnuDataAccount = new ToolStripMenuItem();
            mnuDataIBTrd = new ToolStripMenuItem();
            mnuDataIBTrd.Click += new EventHandler(mnuIBTrd_Click);
            mnuDataAmtrd = new ToolStripMenuItem();
            mnuDataAmtrd.Click += new EventHandler(mnuAccountAmtrd_Click);
            ToolStripSeparator3 = new ToolStripSeparator();
            mnuDataSuspend = new ToolStripMenuItem();
            mnuHostStandby = new ToolStripMenuItem();
            mnuHostStandby.Click += new EventHandler(mnuSuspendStandby_Click);
            mnuHostHibernate = new ToolStripMenuItem();
            mnuHostHibernate.Click += new EventHandler(mnuSuspendHibernate_Click);
            mnuHostReboot = new ToolStripMenuItem();
            mnuHostReboot.Click += new EventHandler(mnuHostReboot_Click);
            mnuHostShutdown = new ToolStripMenuItem();
            mnuHostShutdown.Click += new EventHandler(mnuHostShutdown_Click);
            ToolStripSeparator6 = new ToolStripSeparator();
            mnuDataUpdate = new ToolStripMenuItem();
            mnuDataUpdate.Click += new EventHandler(mnuUpdateMenuItem_Click);
            mnuWindowTitle = new ToolStripMenuItem();
            _mnuWindow_3 = new ToolStripSeparator();
            _mnuWindow_3.Click += new EventHandler(mnuWindow_Click);
            _mnuWindow_5 = new ToolStripMenuItem();
            _mnuWindow_5.Click += new EventHandler(mnuWindow_Click);
            _mnuWindow_6 = new ToolStripMenuItem();
            _mnuWindow_6.Click += new EventHandler(mnuWindow_Click);
            ToolStripSeparator8 = new ToolStripSeparator();
            _mnuWindow_7 = new ToolStripMenuItem();
            _mnuWindow_7.Click += new EventHandler(mnuWindow_Click);
            _mnuWindow_8 = new ToolStripMenuItem();
            _mnuWindow_8.Click += new EventHandler(mnuWindow_Click);
            ToolStripSeparator9 = new ToolStripSeparator();
            Panel1 = new Panel();
            tabStocks = new TabControl();
            _tabStocks_TabPage0 = new TabPage();
            lvwProfile = new UI.ListViewEx();
            lvwProfile.ItemDoubleClick += lvwProfile_ItemDoubleClick;
            lvwProfile.ItemRightClick += lvwProfile_ItemRightClick;
            lvwProfile.ItemActivate += lvwProfile_ItemActivate;
            lvwProfile.ItemCheck += lvwProfile_ItemCheck;
            lvwProfile.ItemDrag += ItemDrag;
            _lvwProfile_ColumnHeader_1 = new ColumnHeader();
            _lvwProfile_ColumnHeader_2 = new ColumnHeader();
            _lvwProfile_ColumnHeader_3 = new ColumnHeader();
            _lvwProfile_ColumnHeader_4 = new ColumnHeader();
            _lvwProfile_ColumnHeader_5 = new ColumnHeader();
            msContextPopup = new ContextMenuStrip(components);
            msContextPopup.Closing += new ToolStripDropDownClosingEventHandler(msContextPopup_Closing);
            msContextPopup.Opening += new System.ComponentModel.CancelEventHandler(msContextPopup_Opening);
            mnuChartTabClose = new ToolStripMenuItem();
            mnuChartTabSep = new ToolStripSeparator();
            _mnuContext_0 = new ToolStripMenuItem();
            _mnuContext_0.Click += new EventHandler(mnuContext_Click);
            _mnuContext_1 = new ToolStripMenuItem();
            _mnuContext_1.Click += new EventHandler(mnuContext_Click);
            _mnuContext_2 = new ToolStripMenuItem();
            _mnuContext_2.Click += new EventHandler(mnuContext_Click);
            _mnuContext_24 = new ToolStripSeparator();
            _mnuTrackList = new ToolStripMenuItem();
            _mnuTrackList.DropDownOpening += new EventHandler(_mnuTrackList_Click);
            _mnuTrackNow = new ToolStripMenuItem();
            _mnuTrackNow.Click += new EventHandler(_mnuTrackNow_Click);
            _mnuContext_3 = new ToolStripSeparator();
            _mnuContext_3.Click += new EventHandler(mnuContext_Click);
            _mnuContext_4 = new ToolStripMenuItem();
            _mnuContext_4.Click += new EventHandler(mnuContext_Click);
            _mnuContext_5 = new ToolStripMenuItem();
            _mnuContext_5.Click += new EventHandler(mnuContext_Click);
            _mnuContext_6 = new ToolStripSeparator();
            _mnuContext_6.Click += new EventHandler(mnuContext_Click);
            _mnuContext_7 = new ToolStripMenuItem();
            _mnuContext_7.Click += new EventHandler(mnuContext_Click);
            _mnuContext_8 = new ToolStripSeparator();
            _mnuContext_8.Click += new EventHandler(mnuContext_Click);
            _mnuContext_29 = new ToolStripMenuItem();
            _mnuContext_29.Click += new EventHandler(mnuContext_Click);
            _mnuContext_25 = new ToolStripMenuItem();
            _mnuContext_25.Click += new EventHandler(mnuContext_Click);
            _mnuContext_23 = new ToolStripMenuItem();
            _mnuContext_23.Click += new EventHandler(mnuContext_Click);
            _mnuContext_9 = new ToolStripSeparator();
            _mnuContext_9.Click += new EventHandler(mnuContext_Click);
            _mnuContext_26 = new ToolStripMenuItem();
            _mnuContext_26.Click += new EventHandler(mnuContext_Click);
            _mnuContext_10 = new ToolStripMenuItem();
            _mnuContext_10.Click += new EventHandler(mnuContext_Click);
            _mnuContext_27 = new ToolStripMenuItem();
            _mnuContext_27.Click += new EventHandler(mnuContext_Click);
            ToolStripSeparator7 = new ToolStripSeparator();
            _mnuContext_28 = new ToolStripMenuItem();
            _mnuContext_28.Click += new EventHandler(mnuContext_Click);
            _mnuContext_11 = new ToolStripMenuItem();
            _mnuContext_11.Click += new EventHandler(mnuContext_Click);
            _mnuContext_19 = new ToolStripMenuItem();
            _mnuContext_19.Click += new EventHandler(mnuContext_Click);
            _mnuContext_12 = new ToolStripSeparator();
            _mnuContext_12.Click += new EventHandler(mnuContext_Click);
            _mnuContext_13 = new ToolStripMenuItem();
            _mnuContext_13.Click += new EventHandler(mnuContext_Click);
            _mnuContext_14 = new ToolStripMenuItem();
            _mnuContext_14.Click += new EventHandler(mnuContext_Click);
            _mnuContext_30 = new ToolStripMenuItem();
            _mnuContext_30.Click += new EventHandler(mnuContext_Click);
            _mnuContext_15 = new ToolStripMenuItem();
            _mnuContext_15.Click += new EventHandler(mnuContext_Click);
            _mnuContext_16 = new ToolStripMenuItem();
            _mnuContext_16.Click += new EventHandler(mnuContext_Click);
            _mnuContext_17 = new ToolStripMenuItem();
            _mnuContext_17.Click += new EventHandler(mnuContext_Click);
            _mnuContext_18 = new ToolStripMenuItem();
            _mnuContext_18.Click += new EventHandler(mnuContext_Click);
            _mnuContext_20 = new ToolStripSeparator();
            _mnuContext_21 = new ToolStripMenuItem();
            _mnuContext_21.Click += new EventHandler(mnuContext_Click);
            _mnuContext_22 = new ToolStripMenuItem();
            _mnuContext_22.Click += new EventHandler(mnuContext_Click);
            _tabStocks_TabPage1 = new TabPage();
            lvwPerformance = new UI.ListViewEx();
            lvwPerformance.ItemDoubleClick += lvwStocks_ItemDoubleClick;
            lvwPerformance.ItemRightClick += lvwStocks_ItemRightClick;
            lvwPerformance.ItemActivate += lvwStocks_ItemActivate;
            lvwPerformance.ItemDrag += ItemDrag;
            _lvwStocks_Name = new ColumnHeader();
            _lvwStocks_Rt20 = new ColumnHeader();
            _lvwStocks_Rt05 = new ColumnHeader();
            _lvwStocks_Tgt = new ColumnHeader();
            _lvwStocks_MSN = new ColumnHeader();
            _lvwStocks_VChng = new ColumnHeader();
            _lvwStocks_Rt00 = new ColumnHeader();
            _lvwStocks_RSI = new ColumnHeader();
            _tabStocks_TabPage2 = new TabPage();
            lvwTrend = new UI.ListViewEx();
            lvwTrend.ItemDoubleClick += lvwAll_ItemDoubleClick;
            lvwTrend.ItemRightClick += lvwAll_ItemRightClick;
            lvwTrend.ItemActivate += lvwAll_ItemActivate;
            lvwTrend.ItemCheck += lvwAll_ItemCheck;
            lvwTrend.ItemDrag += ItemDrag;
            _lvwTrend_Name = new ColumnHeader();
            _lvwTrend_Monthly = new ColumnHeader();
            _lvwTrend_Weekly = new ColumnHeader();
            _lvwTrend_Daily = new ColumnHeader();
            _lvwTrend_Energy = new ColumnHeader();
            _lvwTrend_Energy30m = new ColumnHeader();
            _lvwTrend_Energy20m = new ColumnHeader();
            _lvwTrend_RSI = new ColumnHeader();
            _lvwTrend_EarnDate = new ColumnHeader();
            Splitter1 = new Splitter();
            wskClient = new Winsock.Winsock();
            ToolStripContainer1 = new ToolStripContainer();
            tsControls = new ToolStrip();
            tstTrackTypes = new ToolStripComboBox();
            tstTrackTypes.SelectedIndexChanged += new EventHandler(tstTrackTypes_SelectedIndexChanged);
            tstScreenTypes = new ToolStripComboBox();
            tstScreenTypes.SelectedIndexChanged += new EventHandler(tstScreenTypes_SelectedIndexChanged);
            tstStock = new ToolStripComboBox();
            tstStock.TextChanged += new EventHandler(cboStock_TextChanged);
            tstStock.KeyPress += new KeyPressEventHandler(cboStock_KeyPress);
            cmdData = new ToolStripButton();
            cmdData.Click += new EventHandler(cmdData_Click);
            cmdChart = new ToolStripButton();
            cmdChart.Click += new EventHandler(cmdChart_Click);
            cmdUpdateChart = new ToolStripButton();
            cmdUpdateChart.MouseDown += new MouseEventHandler(tsControls_Click);
            tmrMain = new System.Windows.Forms.Timer(components);
            tmrMain.Tick += new EventHandler(tmrMain_Tick);
            msStreamer = new ContextMenuStrip(components);
            stbStock.SuspendLayout();
            msMain.SuspendLayout();
            Panel1.SuspendLayout();
            tabStocks.SuspendLayout();
            _tabStocks_TabPage0.SuspendLayout();
            msContextPopup.SuspendLayout();
            _tabStocks_TabPage1.SuspendLayout();
            _tabStocks_TabPage2.SuspendLayout();
            ToolStripContainer1.ContentPanel.SuspendLayout();
            ToolStripContainer1.SuspendLayout();
            tsControls.SuspendLayout();
            SuspendLayout();
            // 
            // prgServer
            // 
            prgServer.BackColor = SystemColors.ButtonFace;
            prgServer.Margin = new Padding(0, 2, 0, 2);
            prgServer.Name = "prgServer";
            prgServer.Size = new Size(90, 20);
            prgServer.Step = 1;
            prgServer.Style = ProgressBarStyle.Continuous;
            prgServer.Visible = false;
            // 
            // stbStock
            // 
            stbStock.ImageScalingSize = new Size(20, 20);
            stbStock.Items.AddRange(new ToolStripItem[] { pnlNumber, pnlDate, pnlMode, tsStreamer, prgServer, pnlPadding, pnlBuild });
            stbStock.Location = new Point(346, 729);
            stbStock.Name = "stbStock";
            stbStock.ShowItemToolTips = true;
            stbStock.Size = new Size(682, 24);
            stbStock.TabIndex = 1;
            // 
            // pnlNumber
            // 
            pnlNumber.BackColor = SystemColors.Control;
            pnlNumber.BorderSides = ToolStripStatusLabelBorderSides.Left | ToolStripStatusLabelBorderSides.Top | ToolStripStatusLabelBorderSides.Right | ToolStripStatusLabelBorderSides.Bottom;

            pnlNumber.BorderStyle = Border3DStyle.SunkenOuter;
            pnlNumber.Margin = new Padding(0);
            pnlNumber.Name = "pnlNumber";
            pnlNumber.Size = new Size(76, 24);
            pnlNumber.Text = "Number#";
            pnlNumber.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // pnlDate
            // 
            pnlDate.BackColor = SystemColors.Control;
            pnlDate.BorderSides = ToolStripStatusLabelBorderSides.Left | ToolStripStatusLabelBorderSides.Top | ToolStripStatusLabelBorderSides.Right | ToolStripStatusLabelBorderSides.Bottom;

            pnlDate.BorderStyle = Border3DStyle.SunkenOuter;
            pnlDate.Margin = new Padding(0);
            pnlDate.Name = "pnlDate";
            pnlDate.Size = new Size(45, 24);
            pnlDate.Text = "Date";
            pnlDate.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // pnlMode
            // 
            pnlMode.AutoSize = false;
            pnlMode.BackColor = SystemColors.Control;
            pnlMode.BorderSides = ToolStripStatusLabelBorderSides.Left | ToolStripStatusLabelBorderSides.Top | ToolStripStatusLabelBorderSides.Right | ToolStripStatusLabelBorderSides.Bottom;

            pnlMode.BorderStyle = Border3DStyle.SunkenOuter;
            pnlMode.Margin = new Padding(0);
            pnlMode.Name = "pnlMode";
            pnlMode.Size = new Size(100, 24);
            pnlMode.Text = "Disconnected";
            // 
            // tsStreamer
            // 
            tsStreamer.AutoSize = false;
            tsStreamer.BackColor = SystemColors.ButtonFace;
            tsStreamer.BorderSides = ToolStripStatusLabelBorderSides.Left | ToolStripStatusLabelBorderSides.Top | ToolStripStatusLabelBorderSides.Right | ToolStripStatusLabelBorderSides.Bottom;

            tsStreamer.BorderStyle = Border3DStyle.SunkenOuter;
            tsStreamer.DoubleClickEnabled = true;
            tsStreamer.Margin = new Padding(0);
            tsStreamer.Name = "tsStreamer";
            tsStreamer.Size = new Size(90, 24);
            tsStreamer.Text = "Streamer";
            // 
            // pnlPadding
            // 
            pnlPadding.AutoSize = false;
            pnlPadding.BackColor = SystemColors.Control;
            pnlPadding.BorderSides = ToolStripStatusLabelBorderSides.Left | ToolStripStatusLabelBorderSides.Top | ToolStripStatusLabelBorderSides.Right | ToolStripStatusLabelBorderSides.Bottom;

            pnlPadding.BorderStyle = Border3DStyle.SunkenOuter;
            pnlPadding.Margin = new Padding(0);
            pnlPadding.Name = "pnlPadding";
            pnlPadding.Size = new Size(356, 24);
            pnlPadding.Spring = true;
            // 
            // pnlBuild
            // 
            pnlBuild.BackColor = SystemColors.Control;
            pnlBuild.BorderSides = ToolStripStatusLabelBorderSides.Left | ToolStripStatusLabelBorderSides.Top | ToolStripStatusLabelBorderSides.Right | ToolStripStatusLabelBorderSides.Bottom;

            pnlBuild.BorderStyle = Border3DStyle.SunkenOuter;
            pnlBuild.Margin = new Padding(0);
            pnlBuild.Name = "pnlBuild";
            pnlBuild.Size = new Size(47, 24);
            pnlBuild.Text = "Build";
            pnlBuild.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // _mnuFile_0
            // 
            _mnuFile_0.Name = "_mnuFile_0";
            _mnuFile_0.Size = new Size(216, 26);
            _mnuFile_0.Text = "&Collect Data";
            // 
            // _mnuFile_1
            // 
            _mnuFile_1.Name = "_mnuFile_1";
            _mnuFile_1.Size = new Size(216, 26);
            _mnuFile_1.Text = "&Download Quotes";
            // 
            // _mnuFile_2
            // 
            _mnuFile_2.Name = "_mnuFile_2";
            _mnuFile_2.Size = new Size(216, 26);
            _mnuFile_2.Text = "&Download Weekly";
            // 
            // _mnuFile_4
            // 
            _mnuFile_4.Name = "_mnuFile_4";
            _mnuFile_4.Size = new Size(216, 26);
            _mnuFile_4.Text = "&Add";
            // 
            // _mnuFile_5
            // 
            _mnuFile_5.Name = "_mnuFile_5";
            _mnuFile_5.Size = new Size(216, 26);
            _mnuFile_5.Text = "&Update";
            // 
            // _mnuFile_6
            // 
            _mnuFile_6.Name = "_mnuFile_6";
            _mnuFile_6.Size = new Size(216, 26);
            _mnuFile_6.Text = "Re&name";
            // 
            // _mnuFile_7
            // 
            _mnuFile_7.Name = "_mnuFile_7";
            _mnuFile_7.Size = new Size(216, 26);
            _mnuFile_7.Text = "Dele&te";
            // 
            // _mnuFile_9
            // 
            _mnuFile_9.DropDownItems.AddRange(new ToolStripItem[] { mnuGetSecurities, mnuGetETFs, mnuGetAddresses, mnuGetSplits, mnuGetERs, mnuGetRatings });
            _mnuFile_9.Name = "_mnuFile_9";
            _mnuFile_9.Size = new Size(216, 26);
            _mnuFile_9.Text = "&Other Download";
            // 
            // mnuGetSecurities
            // 
            mnuGetSecurities.Name = "mnuGetSecurities";
            mnuGetSecurities.Size = new Size(155, 26);
            mnuGetSecurities.Text = "&Securities";
            // 
            // mnuGetETFs
            // 
            mnuGetETFs.Name = "mnuGetETFs";
            mnuGetETFs.Size = new Size(155, 26);
            mnuGetETFs.Text = "&ETFs";
            // 
            // mnuGetAddresses
            // 
            mnuGetAddresses.Name = "mnuGetAddresses";
            mnuGetAddresses.Size = new Size(155, 26);
            mnuGetAddresses.Text = "&Profile";
            // 
            // mnuGetSplits
            // 
            mnuGetSplits.Name = "mnuGetSplits";
            mnuGetSplits.Size = new Size(155, 26);
            mnuGetSplits.Text = "&Splits";
            // 
            // mnuGetERs
            // 
            mnuGetERs.Name = "mnuGetERs";
            mnuGetERs.Size = new Size(155, 26);
            mnuGetERs.Text = "E&Rs";
            // 
            // mnuGetRatings
            // 
            mnuGetRatings.Name = "mnuGetRatings";
            mnuGetRatings.Size = new Size(155, 26);
            mnuGetRatings.Text = "Ratings";
            // 
            // _mnuFile_10
            // 
            _mnuFile_10.Name = "_mnuFile_10";
            _mnuFile_10.Size = new Size(216, 26);
            _mnuFile_10.Text = "&Test";
            // 
            // _mnuFile_11
            // 
            _mnuFile_11.Name = "_mnuFile_11";
            _mnuFile_11.Size = new Size(216, 26);
            _mnuFile_11.Text = "S&plit";
            // 
            // _mnuFile_13
            // 
            _mnuFile_13.Name = "_mnuFile_13";
            _mnuFile_13.Size = new Size(216, 26);
            _mnuFile_13.Text = "&Update Info";
            // 
            // _mnuFile_14
            // 
            _mnuFile_14.Name = "_mnuFile_14";
            _mnuFile_14.Size = new Size(216, 26);
            _mnuFile_14.Text = "Find Missing Dates";
            // 
            // _mnuFile_16
            // 
            _mnuFile_16.Name = "_mnuFile_16";
            _mnuFile_16.Size = new Size(216, 26);
            _mnuFile_16.Text = "&Clear Cache";
            // 
            // _mnuFile_17
            // 
            _mnuFile_17.Name = "_mnuFile_17";
            _mnuFile_17.Size = new Size(216, 26);
            _mnuFile_17.Text = "Re&fresh";
            // 
            // _mnuTool_0
            // 
            _mnuTool_0.Name = "_mnuTool_0";
            _mnuTool_0.Size = new Size(201, 26);
            _mnuTool_0.Text = "&Calculator";
            // 
            // _mnuTool_1
            // 
            _mnuTool_1.Name = "_mnuTool_1";
            _mnuTool_1.Size = new Size(201, 26);
            _mnuTool_1.Text = "&Boeing VIP";
            // 
            // _mnuTool_3
            // 
            _mnuTool_3.Name = "_mnuTool_3";
            _mnuTool_3.Size = new Size(201, 26);
            _mnuTool_3.Text = "&Industry Scanner";
            // 
            // _mnuTool_4
            // 
            _mnuTool_4.Name = "_mnuTool_4";
            _mnuTool_4.Size = new Size(201, 26);
            _mnuTool_4.Text = "&Stock Radar";
            // 
            // _mnuTool_6
            // 
            _mnuTool_6.Name = "_mnuTool_6";
            _mnuTool_6.Size = new Size(201, 26);
            _mnuTool_6.Text = "&Watch List";
            // 
            // _mnuTool_7
            // 
            _mnuTool_7.Name = "_mnuTool_7";
            _mnuTool_7.Size = new Size(201, 26);
            _mnuTool_7.Text = "&Market Calendar";
            // 
            // _mnuWindow_0
            // 
            _mnuWindow_0.Name = "_mnuWindow_0";
            _mnuWindow_0.Size = new Size(201, 26);
            _mnuWindow_0.Text = "Tile Horizontally";
            // 
            // _mnuWindow_1
            // 
            _mnuWindow_1.Name = "_mnuWindow_1";
            _mnuWindow_1.Size = new Size(201, 26);
            _mnuWindow_1.Text = "Tile Vertically";
            // 
            // _mnuWindow_2
            // 
            _mnuWindow_2.Name = "_mnuWindow_2";
            _mnuWindow_2.Size = new Size(201, 26);
            _mnuWindow_2.Text = "&Cascade";
            // 
            // _mnuWindow_4
            // 
            _mnuWindow_4.Name = "_mnuWindow_4";
            _mnuWindow_4.Size = new Size(201, 26);
            _mnuWindow_4.Text = "&Close All";
            // 
            // msMain
            // 
            msMain.Dock = DockStyle.None;
            msMain.GripStyle = ToolStripGripStyle.Visible;
            msMain.ImageScalingSize = new Size(20, 20);
            msMain.Items.AddRange(new ToolStripItem[] { mnuFileTitle, mnuToolTitle, _mnuNewLinks, mnuData, mnuWindowTitle });
            msMain.Location = new Point(3, 3);
            msMain.MdiWindowListItem = mnuWindowTitle;
            msMain.Name = "msMain";
            msMain.Size = new Size(306, 30);
            msMain.TabIndex = 2;
            // 
            // mnuFileTitle
            // 
            mnuFileTitle.DropDownItems.AddRange(new ToolStripItem[] { _mnuFile_0, _mnuFile_1, _mnuFile_2, _mnuFile_3, _mnuFile_4, _mnuFile_5, _mnuFile_6, _mnuFile_7, _mnuFile_8, _mnuFile_9, _mnuFile_10, _mnuFile_11, _mnuFile_12, _mnuFile_13, _mnuFile_14, _mnuFile_15, _mnuFile_16, _mnuFile_17 });
            mnuFileTitle.MergeAction = MergeAction.Remove;
            mnuFileTitle.Name = "mnuFileTitle";
            mnuFileTitle.Size = new Size(46, 26);
            mnuFileTitle.Text = "&File";
            // 
            // _mnuFile_3
            // 
            _mnuFile_3.Name = "_mnuFile_3";
            _mnuFile_3.Size = new Size(213, 6);
            // 
            // _mnuFile_8
            // 
            _mnuFile_8.Name = "_mnuFile_8";
            _mnuFile_8.Size = new Size(213, 6);
            // 
            // _mnuFile_12
            // 
            _mnuFile_12.Name = "_mnuFile_12";
            _mnuFile_12.Size = new Size(213, 6);
            // 
            // _mnuFile_15
            // 
            _mnuFile_15.Name = "_mnuFile_15";
            _mnuFile_15.Size = new Size(213, 6);
            // 
            // mnuToolTitle
            // 
            mnuToolTitle.DropDownItems.AddRange(new ToolStripItem[] { _mnuTool_0, _mnuTool_9, _mnuTool_1, _mnuTool_2, _mnuTool_3, _mnuToolMarketTracker, _mnuTool_4, _mnuTool_5, _mnuToolChinaMarket, _mnuToolOtherStocks, ToolStripSeparator10, _mnuTool_7, _mnuTool_8, ToolStripSeparator1, _mnuTool_10, _mnuTool_6 });
            mnuToolTitle.MergeAction = MergeAction.Remove;
            mnuToolTitle.Name = "mnuToolTitle";
            mnuToolTitle.Size = new Size(58, 26);
            mnuToolTitle.Text = "&Tools";
            // 
            // _mnuTool_9
            // 
            _mnuTool_9.Name = "_mnuTool_9";
            _mnuTool_9.Size = new Size(201, 26);
            _mnuTool_9.Text = "Gain and Loss";
            // 
            // _mnuTool_2
            // 
            _mnuTool_2.Name = "_mnuTool_2";
            _mnuTool_2.Size = new Size(198, 6);
            // 
            // _mnuToolMarketTracker
            // 
            _mnuToolMarketTracker.Name = "_mnuToolMarketTracker";
            _mnuToolMarketTracker.Size = new Size(201, 26);
            _mnuToolMarketTracker.Text = "Intraday Trac&ker";
            // 
            // _mnuTool_5
            // 
            _mnuTool_5.Name = "_mnuTool_5";
            _mnuTool_5.Size = new Size(198, 6);
            // 
            // _mnuToolChinaMarket
            // 
            _mnuToolChinaMarket.Name = "_mnuToolChinaMarket";
            _mnuToolChinaMarket.Size = new Size(201, 26);
            _mnuToolChinaMarket.Text = "China Market";
            // 
            // _mnuToolOtherStocks
            // 
            _mnuToolOtherStocks.Name = "_mnuToolOtherStocks";
            _mnuToolOtherStocks.Size = new Size(201, 26);
            _mnuToolOtherStocks.Text = "Indices and Int'l";
            // 
            // ToolStripSeparator10
            // 
            ToolStripSeparator10.Name = "ToolStripSeparator10";
            ToolStripSeparator10.Size = new Size(198, 6);
            // 
            // _mnuTool_8
            // 
            _mnuTool_8.Name = "_mnuTool_8";
            _mnuTool_8.Size = new Size(201, 26);
            _mnuTool_8.Text = "QT Portfolio";
            // 
            // ToolStripSeparator1
            // 
            ToolStripSeparator1.Name = "ToolStripSeparator1";
            ToolStripSeparator1.Size = new Size(198, 6);
            // 
            // _mnuTool_10
            // 
            _mnuTool_10.Name = "_mnuTool_10";
            _mnuTool_10.Size = new Size(201, 26);
            _mnuTool_10.Text = "Track Pad";
            // 
            // _mnuNewLinks
            // 
            _mnuNewLinks.Name = "_mnuNewLinks";
            _mnuNewLinks.Size = new Size(55, 26);
            _mnuNewLinks.Text = "Links";
            // 
            // mnuData
            // 
            mnuData.DropDownItems.AddRange(new ToolStripItem[] { mnuDataServer, ToolStripSeparator2, mnuDataConnect, mnuDataDisconnect, mnuDataRestartServer, ToolStripSeparator5, mnuDBAdmin, ToolStripSeparator4, mnuDataAccount, ToolStripSeparator3, mnuDataSuspend, ToolStripSeparator6, mnuDataUpdate });
            mnuData.Name = "mnuData";
            mnuData.Size = new Size(55, 26);
            mnuData.Text = "&Data";
            // 
            // mnuDataServer
            // 
            mnuDataServer.Name = "mnuDataServer";
            mnuDataServer.Size = new Size(210, 26);
            mnuDataServer.Text = "&Server Mode";
            // 
            // ToolStripSeparator2
            // 
            ToolStripSeparator2.Name = "ToolStripSeparator2";
            ToolStripSeparator2.Size = new Size(207, 6);
            // 
            // mnuDataConnect
            // 
            mnuDataConnect.Name = "mnuDataConnect";
            mnuDataConnect.Size = new Size(210, 26);
            mnuDataConnect.Text = "&Connect Server";
            // 
            // mnuDataDisconnect
            // 
            mnuDataDisconnect.Name = "mnuDataDisconnect";
            mnuDataDisconnect.Size = new Size(210, 26);
            mnuDataDisconnect.Text = "Disconnect";
            // 
            // mnuDataRestartServer
            // 
            mnuDataRestartServer.Name = "mnuDataRestartServer";
            mnuDataRestartServer.Size = new Size(210, 26);
            mnuDataRestartServer.Text = "Restart Server";
            // 
            // ToolStripSeparator5
            // 
            ToolStripSeparator5.Name = "ToolStripSeparator5";
            ToolStripSeparator5.Size = new Size(207, 6);
            // 
            // mnuDBAdmin
            // 
            mnuDBAdmin.DropDownItems.AddRange(new ToolStripItem[] { mnuRefreshLinks });
            mnuDBAdmin.Name = "mnuDBAdmin";
            mnuDBAdmin.Size = new Size(210, 26);
            mnuDBAdmin.Text = "DB Admin";
            // 
            // mnuRefreshLinks
            // 
            mnuRefreshLinks.Name = "mnuRefreshLinks";
            mnuRefreshLinks.Size = new Size(177, 26);
            mnuRefreshLinks.Text = "Refresh Links";
            // 
            // ToolStripSeparator4
            // 
            ToolStripSeparator4.Name = "ToolStripSeparator4";
            ToolStripSeparator4.Size = new Size(207, 6);
            // 
            // mnuDataAccount
            // 
            mnuDataAccount.DropDownItems.AddRange(new ToolStripItem[] { mnuDataIBTrd, mnuDataAmtrd });
            mnuDataAccount.Enabled = false;
            mnuDataAccount.Name = "mnuDataAccount";
            mnuDataAccount.Size = new Size(210, 26);
            mnuDataAccount.Text = "Accounts";
            // 
            // mnuDataIBTrd
            // 
            mnuDataIBTrd.Name = "mnuDataIBTrd";
            mnuDataIBTrd.Size = new Size(204, 26);
            mnuDataIBTrd.Text = "InteractiveBroker";
            // 
            // mnuDataAmtrd
            // 
            mnuDataAmtrd.Name = "mnuDataAmtrd";
            mnuDataAmtrd.Size = new Size(204, 26);
            mnuDataAmtrd.Text = "TD Ameritrade";
            // 
            // ToolStripSeparator3
            // 
            ToolStripSeparator3.Name = "ToolStripSeparator3";
            ToolStripSeparator3.Size = new Size(207, 6);
            // 
            // mnuDataSuspend
            // 
            mnuDataSuspend.DropDownItems.AddRange(new ToolStripItem[] { mnuHostStandby, mnuHostHibernate, mnuHostReboot, mnuHostShutdown });
            mnuDataSuspend.Enabled = false;
            mnuDataSuspend.Name = "mnuDataSuspend";
            mnuDataSuspend.Size = new Size(210, 26);
            mnuDataSuspend.Text = "Server Control";
            // 
            // mnuHostStandby
            // 
            mnuHostStandby.Name = "mnuHostStandby";
            mnuHostStandby.Size = new Size(158, 26);
            mnuHostStandby.Text = "Standby";
            // 
            // mnuHostHibernate
            // 
            mnuHostHibernate.Name = "mnuHostHibernate";
            mnuHostHibernate.Size = new Size(158, 26);
            mnuHostHibernate.Text = "Hibernate";
            // 
            // mnuHostReboot
            // 
            mnuHostReboot.Name = "mnuHostReboot";
            mnuHostReboot.Size = new Size(158, 26);
            mnuHostReboot.Text = "Reboot";
            // 
            // mnuHostShutdown
            // 
            mnuHostShutdown.Name = "mnuHostShutdown";
            mnuHostShutdown.Size = new Size(158, 26);
            mnuHostShutdown.Text = "Shutdown";
            // 
            // ToolStripSeparator6
            // 
            ToolStripSeparator6.Name = "ToolStripSeparator6";
            ToolStripSeparator6.Size = new Size(207, 6);
            // 
            // mnuDataUpdate
            // 
            mnuDataUpdate.Enabled = false;
            mnuDataUpdate.Name = "mnuDataUpdate";
            mnuDataUpdate.Size = new Size(210, 26);
            mnuDataUpdate.Text = "Update MasterDB";
            // 
            // mnuWindowTitle
            // 
            mnuWindowTitle.DropDownItems.AddRange(new ToolStripItem[] { _mnuWindow_0, _mnuWindow_1, _mnuWindow_2, _mnuWindow_3, _mnuWindow_5, _mnuWindow_6, ToolStripSeparator8, _mnuWindow_7, _mnuWindow_8, ToolStripSeparator9, _mnuWindow_4 });
            mnuWindowTitle.MergeAction = MergeAction.Remove;
            mnuWindowTitle.Name = "mnuWindowTitle";
            mnuWindowTitle.Size = new Size(78, 26);
            mnuWindowTitle.Text = "&Window";
            // 
            // _mnuWindow_3
            // 
            _mnuWindow_3.Name = "_mnuWindow_3";
            _mnuWindow_3.Size = new Size(198, 6);
            // 
            // _mnuWindow_5
            // 
            _mnuWindow_5.Name = "_mnuWindow_5";
            _mnuWindow_5.Size = new Size(201, 26);
            _mnuWindow_5.Text = "Attach All";
            // 
            // _mnuWindow_6
            // 
            _mnuWindow_6.Name = "_mnuWindow_6";
            _mnuWindow_6.Size = new Size(201, 26);
            _mnuWindow_6.Text = "Detach All";
            // 
            // ToolStripSeparator8
            // 
            ToolStripSeparator8.Name = "ToolStripSeparator8";
            ToolStripSeparator8.Size = new Size(198, 6);
            // 
            // _mnuWindow_7
            // 
            _mnuWindow_7.Name = "_mnuWindow_7";
            _mnuWindow_7.Size = new Size(201, 26);
            _mnuWindow_7.Text = "Minimize All";
            // 
            // _mnuWindow_8
            // 
            _mnuWindow_8.Name = "_mnuWindow_8";
            _mnuWindow_8.Size = new Size(201, 26);
            _mnuWindow_8.Text = "Restore All";
            // 
            // ToolStripSeparator9
            // 
            ToolStripSeparator9.Name = "ToolStripSeparator9";
            ToolStripSeparator9.Size = new Size(198, 6);
            // 
            // Panel1
            // 
            Panel1.BackColor = SystemColors.ButtonFace;
            Panel1.Controls.Add(tabStocks);
            Panel1.Dock = DockStyle.Left;
            Panel1.Location = new Point(0, 0);
            Panel1.Name = "Panel1";
            Panel1.Size = new Size(346, 753);
            Panel1.TabIndex = 4;
            // 
            // tabStocks
            // 
            tabStocks.Alignment = TabAlignment.Bottom;
            tabStocks.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;

            tabStocks.Controls.Add(_tabStocks_TabPage0);
            tabStocks.Controls.Add(_tabStocks_TabPage1);
            tabStocks.Controls.Add(_tabStocks_TabPage2);
            tabStocks.ItemSize = new Size(42, 18);
            tabStocks.Location = new Point(3, 3);
            tabStocks.Name = "tabStocks";
            tabStocks.SelectedIndex = 0;
            tabStocks.Size = new Size(343, 747);
            tabStocks.TabIndex = 0;
            // 
            // _tabStocks_TabPage0
            // 
            _tabStocks_TabPage0.Controls.Add(lvwProfile);
            _tabStocks_TabPage0.Location = new Point(4, 4);
            _tabStocks_TabPage0.Name = "_tabStocks_TabPage0";
            _tabStocks_TabPage0.Size = new Size(335, 721);
            _tabStocks_TabPage0.TabIndex = 0;
            _tabStocks_TabPage0.Text = "Daily Overview";
            // 
            // lvwProfile
            // 
            lvwProfile.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;

            lvwProfile.BackColor = SystemColors.Window;
            lvwProfile.Columns.AddRange(new ColumnHeader[] { _lvwProfile_ColumnHeader_1, _lvwProfile_ColumnHeader_2, _lvwProfile_ColumnHeader_3, _lvwProfile_ColumnHeader_4, _lvwProfile_ColumnHeader_5 });
            lvwProfile.ContextMenuStrip = msContextPopup;
            lvwProfile.DefaultSortType = UI.ListViewExSortType.Automatic;
            lvwProfile.ForeColor = SystemColors.WindowText;
            lvwProfile.FullRowSelect = true;
            lvwProfile.GridLines = true;
            lvwProfile.HideSelection = false;
            lvwProfile.Location = new Point(0, 0);
            lvwProfile.MultiSelect = false;
            lvwProfile.Name = "lvwProfile";
            lvwProfile.Size = new Size(332, 718);
            lvwProfile.TabIndex = 5;
            lvwProfile.TooltipStyle = UI.ListViewExTooltipStyle.None;
            lvwProfile.UseCompatibleStateImageBehavior = false;
            lvwProfile.View = View.LargeIcon;
            // 
            // _lvwProfile_ColumnHeader_1
            // 
            _lvwProfile_ColumnHeader_1.Text = "Name";
            _lvwProfile_ColumnHeader_1.Width = 50;
            // 
            // _lvwProfile_ColumnHeader_2
            // 
            _lvwProfile_ColumnHeader_2.Text = "Sector";
            _lvwProfile_ColumnHeader_2.Width = 80;
            // 
            // _lvwProfile_ColumnHeader_3
            // 
            _lvwProfile_ColumnHeader_3.Text = "Industry";
            _lvwProfile_ColumnHeader_3.Width = 90;
            // 
            // _lvwProfile_ColumnHeader_4
            // 
            _lvwProfile_ColumnHeader_4.Text = "Price";
            _lvwProfile_ColumnHeader_4.TextAlign = HorizontalAlignment.Right;
            _lvwProfile_ColumnHeader_4.Width = 45;
            // 
            // _lvwProfile_ColumnHeader_5
            // 
            _lvwProfile_ColumnHeader_5.Text = "+ - %";
            _lvwProfile_ColumnHeader_5.TextAlign = HorizontalAlignment.Right;
            _lvwProfile_ColumnHeader_5.Width = 40;
            // 
            // msContextPopup
            // 
            msContextPopup.ImageScalingSize = new Size(20, 20);
            msContextPopup.Items.AddRange(new ToolStripItem[] { mnuChartTabClose, mnuChartTabSep, _mnuContext_0, _mnuContext_1, _mnuContext_2, _mnuContext_24, _mnuTrackList, _mnuTrackNow, _mnuContext_3, _mnuContext_4, _mnuContext_5, _mnuContext_6, _mnuContext_7, _mnuContext_8, _mnuContext_29, _mnuContext_25, _mnuContext_23, _mnuContext_9, _mnuContext_26, _mnuContext_10, _mnuContext_27, ToolStripSeparator7, _mnuContext_28, _mnuContext_11, _mnuContext_19, _mnuContext_12, _mnuContext_13, _mnuContext_14, _mnuContext_30, _mnuContext_15, _mnuContext_16, _mnuContext_17, _mnuContext_18, _mnuContext_20, _mnuContext_21, _mnuContext_22 });
            msContextPopup.Name = "msContextPopup";
            msContextPopup.Size = new Size(197, 706);
            // 
            // mnuChartTabClose
            // 
            mnuChartTabClose.Name = "mnuChartTabClose";
            mnuChartTabClose.Size = new Size(196, 24);
            mnuChartTabClose.Text = "Close";
            mnuChartTabClose.Visible = false;
            // 
            // mnuChartTabSep
            // 
            mnuChartTabSep.Name = "mnuChartTabSep";
            mnuChartTabSep.Size = new Size(193, 6);
            mnuChartTabSep.Visible = false;
            // 
            // _mnuContext_0
            // 
            _mnuContext_0.Name = "_mnuContext_0";
            _mnuContext_0.Size = new Size(196, 24);
            _mnuContext_0.Text = "&Chart";
            // 
            // _mnuContext_1
            // 
            _mnuContext_1.Name = "_mnuContext_1";
            _mnuContext_1.Size = new Size(196, 24);
            _mnuContext_1.Text = "&Data";
            // 
            // _mnuContext_2
            // 
            _mnuContext_2.Name = "_mnuContext_2";
            _mnuContext_2.Size = new Size(196, 24);
            _mnuContext_2.Text = "&Info";
            // 
            // _mnuContext_24
            // 
            _mnuContext_24.Name = "_mnuContext_24";
            _mnuContext_24.Size = new Size(193, 6);
            // 
            // _mnuTrackList
            // 
            _mnuTrackList.Name = "_mnuTrackList";
            _mnuTrackList.Size = new Size(196, 24);
            _mnuTrackList.Text = "Track List";
            // 
            // _mnuTrackNow
            // 
            _mnuTrackNow.Name = "_mnuTrackNow";
            _mnuTrackNow.Size = new Size(196, 24);
            _mnuTrackNow.Text = "Watch Today";
            // 
            // _mnuContext_3
            // 
            _mnuContext_3.Name = "_mnuContext_3";
            _mnuContext_3.Size = new Size(193, 6);
            // 
            // _mnuContext_4
            // 
            _mnuContext_4.Name = "_mnuContext_4";
            _mnuContext_4.Size = new Size(196, 24);
            _mnuContext_4.Text = "Price Levels";
            // 
            // _mnuContext_5
            // 
            _mnuContext_5.Name = "_mnuContext_5";
            _mnuContext_5.Size = new Size(196, 24);
            _mnuContext_5.Text = "&BigChart";
            // 
            // _mnuContext_6
            // 
            _mnuContext_6.Name = "_mnuContext_6";
            _mnuContext_6.Size = new Size(193, 6);
            // 
            // _mnuContext_7
            // 
            _mnuContext_7.Name = "_mnuContext_7";
            _mnuContext_7.Size = new Size(196, 24);
            _mnuContext_7.Text = "In&dustry";
            // 
            // _mnuContext_8
            // 
            _mnuContext_8.Name = "_mnuContext_8";
            _mnuContext_8.Size = new Size(193, 6);
            // 
            // _mnuContext_29
            // 
            _mnuContext_29.Name = "_mnuContext_29";
            _mnuContext_29.Size = new Size(196, 24);
            _mnuContext_29.Text = "Sync Quotes";
            // 
            // _mnuContext_25
            // 
            _mnuContext_25.Name = "_mnuContext_25";
            _mnuContext_25.Size = new Size(196, 24);
            _mnuContext_25.Text = "Backfill";
            // 
            // _mnuContext_23
            // 
            _mnuContext_23.Name = "_mnuContext_23";
            _mnuContext_23.Size = new Size(196, 24);
            _mnuContext_23.Text = "Order";
            // 
            // _mnuContext_9
            // 
            _mnuContext_9.Name = "_mnuContext_9";
            _mnuContext_9.Size = new Size(193, 6);
            // 
            // _mnuContext_26
            // 
            _mnuContext_26.Name = "_mnuContext_26";
            _mnuContext_26.Size = new Size(196, 24);
            _mnuContext_26.Text = "Premarket Quotes";
            // 
            // _mnuContext_10
            // 
            _mnuContext_10.Name = "_mnuContext_10";
            _mnuContext_10.Size = new Size(196, 24);
            _mnuContext_10.Text = "Afterhour Quotes";
            // 
            // _mnuContext_27
            // 
            _mnuContext_27.Name = "_mnuContext_27";
            _mnuContext_27.Size = new Size(196, 24);
            _mnuContext_27.Text = "Fool CAPS";
            // 
            // ToolStripSeparator7
            // 
            ToolStripSeparator7.Name = "ToolStripSeparator7";
            ToolStripSeparator7.Size = new Size(193, 6);
            // 
            // _mnuContext_28
            // 
            _mnuContext_28.Name = "_mnuContext_28";
            _mnuContext_28.Size = new Size(196, 24);
            _mnuContext_28.Text = "Insider";
            // 
            // _mnuContext_11
            // 
            _mnuContext_11.Name = "_mnuContext_11";
            _mnuContext_11.Size = new Size(196, 24);
            _mnuContext_11.Text = "&Surprise";
            // 
            // _mnuContext_19
            // 
            _mnuContext_19.Name = "_mnuContext_19";
            _mnuContext_19.Size = new Size(196, 24);
            _mnuContext_19.Text = "Ke&y Stats";
            // 
            // _mnuContext_12
            // 
            _mnuContext_12.Name = "_mnuContext_12";
            _mnuContext_12.Size = new Size(193, 6);
            // 
            // _mnuContext_13
            // 
            _mnuContext_13.Name = "_mnuContext_13";
            _mnuContext_13.Size = new Size(196, 24);
            _mnuContext_13.Text = "S&ummary";
            // 
            // _mnuContext_14
            // 
            _mnuContext_14.Name = "_mnuContext_14";
            _mnuContext_14.Size = new Size(196, 24);
            _mnuContext_14.Text = "&Profile";
            // 
            // _mnuContext_30
            // 
            _mnuContext_30.Name = "_mnuContext_30";
            _mnuContext_30.Size = new Size(196, 24);
            _mnuContext_30.Text = "Options";
            // 
            // _mnuContext_15
            // 
            _mnuContext_15.Name = "_mnuContext_15";
            _mnuContext_15.Size = new Size(196, 24);
            _mnuContext_15.Text = "&Financials";
            // 
            // _mnuContext_16
            // 
            _mnuContext_16.Name = "_mnuContext_16";
            _mnuContext_16.Size = new Size(196, 24);
            _mnuContext_16.Text = "&Analysts";
            // 
            // _mnuContext_17
            // 
            _mnuContext_17.Name = "_mnuContext_17";
            _mnuContext_17.Size = new Size(196, 24);
            _mnuContext_17.Text = "Ms&g Board";
            // 
            // _mnuContext_18
            // 
            _mnuContext_18.Name = "_mnuContext_18";
            _mnuContext_18.Size = new Size(196, 24);
            _mnuContext_18.Text = "&Holders";
            // 
            // _mnuContext_20
            // 
            _mnuContext_20.Name = "_mnuContext_20";
            _mnuContext_20.Size = new Size(193, 6);
            // 
            // _mnuContext_21
            // 
            _mnuContext_21.Name = "_mnuContext_21";
            _mnuContext_21.Size = new Size(196, 24);
            _mnuContext_21.Text = "&Google";
            // 
            // _mnuContext_22
            // 
            _mnuContext_22.Name = "_mnuContext_22";
            _mnuContext_22.Size = new Size(196, 24);
            _mnuContext_22.Text = "E&arnings";
            // 
            // _tabStocks_TabPage1
            // 
            _tabStocks_TabPage1.Controls.Add(lvwPerformance);
            _tabStocks_TabPage1.Location = new Point(4, 4);
            _tabStocks_TabPage1.Name = "_tabStocks_TabPage1";
            _tabStocks_TabPage1.Size = new Size(335, 721);
            _tabStocks_TabPage1.TabIndex = 1;
            _tabStocks_TabPage1.Text = "Performance";
            // 
            // lvwPerformance
            // 
            lvwPerformance.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;

            lvwPerformance.BackColor = SystemColors.Window;
            lvwPerformance.Columns.AddRange(new ColumnHeader[] { _lvwStocks_Name, _lvwStocks_Rt20, _lvwStocks_Rt05, _lvwStocks_Tgt, _lvwStocks_MSN, _lvwStocks_VChng, _lvwStocks_Rt00, _lvwStocks_RSI });
            lvwPerformance.ContextMenuStrip = msContextPopup;
            lvwPerformance.DefaultSortType = UI.ListViewExSortType.Automatic;
            lvwPerformance.ForeColor = SystemColors.WindowText;
            lvwPerformance.FullRowSelect = true;
            lvwPerformance.GridLines = true;
            lvwPerformance.HideSelection = false;
            lvwPerformance.Location = new Point(0, 0);
            lvwPerformance.MultiSelect = false;
            lvwPerformance.Name = "lvwPerformance";
            lvwPerformance.Size = new Size(335, 718);
            lvwPerformance.TabIndex = 6;
            lvwPerformance.TooltipStyle = UI.ListViewExTooltipStyle.None;
            lvwPerformance.UseCompatibleStateImageBehavior = false;
            lvwPerformance.View = View.LargeIcon;
            // 
            // _lvwStocks_Name
            // 
            _lvwStocks_Name.Text = "Name";
            _lvwStocks_Name.Width = 50;
            // 
            // _lvwStocks_Rt20
            // 
            _lvwStocks_Rt20.Text = "Rt20";
            _lvwStocks_Rt20.TextAlign = HorizontalAlignment.Right;
            _lvwStocks_Rt20.Width = 41;
            // 
            // _lvwStocks_Rt05
            // 
            _lvwStocks_Rt05.Text = "Rt05";
            _lvwStocks_Rt05.TextAlign = HorizontalAlignment.Right;
            _lvwStocks_Rt05.Width = 41;
            // 
            // _lvwStocks_Tgt
            // 
            _lvwStocks_Tgt.Text = "Tgt%";
            _lvwStocks_Tgt.TextAlign = HorizontalAlignment.Right;
            _lvwStocks_Tgt.Width = 38;
            // 
            // _lvwStocks_MSN
            // 
            _lvwStocks_MSN.Text = "MSN";
            _lvwStocks_MSN.TextAlign = HorizontalAlignment.Right;
            _lvwStocks_MSN.Width = 36;
            // 
            // _lvwStocks_VChng
            // 
            _lvwStocks_VChng.Text = "V%";
            _lvwStocks_VChng.TextAlign = HorizontalAlignment.Right;
            _lvwStocks_VChng.Width = 34;
            // 
            // _lvwStocks_Rt00
            // 
            _lvwStocks_Rt00.Text = "Rt100";
            _lvwStocks_Rt00.TextAlign = HorizontalAlignment.Right;
            _lvwStocks_Rt00.Width = 34;
            // 
            // _lvwStocks_RSI
            // 
            _lvwStocks_RSI.Text = "BAR";
            _lvwStocks_RSI.TextAlign = HorizontalAlignment.Right;
            _lvwStocks_RSI.Width = 35;
            // 
            // _tabStocks_TabPage2
            // 
            _tabStocks_TabPage2.Controls.Add(lvwTrend);
            _tabStocks_TabPage2.Location = new Point(4, 4);
            _tabStocks_TabPage2.Name = "_tabStocks_TabPage2";
            _tabStocks_TabPage2.Size = new Size(335, 721);
            _tabStocks_TabPage2.TabIndex = 2;
            _tabStocks_TabPage2.Text = "Trend";
            // 
            // lvwTrend
            // 
            lvwTrend.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;

            lvwTrend.BackColor = SystemColors.Window;
            lvwTrend.Columns.AddRange(new ColumnHeader[] { _lvwTrend_Name, _lvwTrend_Monthly, _lvwTrend_Weekly, _lvwTrend_Daily, _lvwTrend_Energy, _lvwTrend_Energy30m, _lvwTrend_Energy20m, _lvwTrend_RSI, _lvwTrend_EarnDate });
            lvwTrend.ContextMenuStrip = msContextPopup;
            lvwTrend.DefaultSortType = UI.ListViewExSortType.Automatic;
            lvwTrend.ForeColor = SystemColors.WindowText;
            lvwTrend.FullRowSelect = true;
            lvwTrend.GridLines = true;
            lvwTrend.HideSelection = false;
            lvwTrend.Location = new Point(1, 0);
            lvwTrend.MultiSelect = false;
            lvwTrend.Name = "lvwTrend";
            lvwTrend.Size = new Size(335, 715);
            lvwTrend.TabIndex = 7;
            lvwTrend.TooltipStyle = UI.ListViewExTooltipStyle.None;
            lvwTrend.UseCompatibleStateImageBehavior = false;
            lvwTrend.View = View.LargeIcon;
            // 
            // _lvwTrend_Name
            // 
            _lvwTrend_Name.Text = "Name";
            _lvwTrend_Name.Width = 50;
            // 
            // _lvwTrend_Monthly
            // 
            _lvwTrend_Monthly.Text = "M";
            _lvwTrend_Monthly.TextAlign = HorizontalAlignment.Right;
            _lvwTrend_Monthly.Width = 25;
            // 
            // _lvwTrend_Weekly
            // 
            _lvwTrend_Weekly.Text = "W";
            _lvwTrend_Weekly.TextAlign = HorizontalAlignment.Right;
            _lvwTrend_Weekly.Width = 23;
            // 
            // _lvwTrend_Daily
            // 
            _lvwTrend_Daily.Text = "TD";
            _lvwTrend_Daily.TextAlign = HorizontalAlignment.Right;
            _lvwTrend_Daily.Width = 28;
            // 
            // _lvwTrend_Energy
            // 
            _lvwTrend_Energy.Text = "Egy";
            _lvwTrend_Energy.TextAlign = HorizontalAlignment.Right;
            _lvwTrend_Energy.Width = 37;
            // 
            // _lvwTrend_Energy30m
            // 
            _lvwTrend_Energy30m.Text = "30";
            _lvwTrend_Energy30m.TextAlign = HorizontalAlignment.Right;
            _lvwTrend_Energy30m.Width = 31;
            // 
            // _lvwTrend_Energy20m
            // 
            _lvwTrend_Energy20m.Text = "20";
            _lvwTrend_Energy20m.TextAlign = HorizontalAlignment.Right;
            _lvwTrend_Energy20m.Width = 31;
            // 
            // _lvwTrend_RSI
            // 
            _lvwTrend_RSI.Text = "RSI";
            _lvwTrend_RSI.TextAlign = HorizontalAlignment.Right;
            _lvwTrend_RSI.Width = 28;
            // 
            // _lvwTrend_EarnDate
            // 
            _lvwTrend_EarnDate.Text = "Earning";
            _lvwTrend_EarnDate.TextAlign = HorizontalAlignment.Right;
            // 
            // Splitter1
            // 
            Splitter1.BackColor = Color.FromArgb(64, 64, 64);
            Splitter1.Location = new Point(346, 0);
            Splitter1.Name = "Splitter1";
            Splitter1.Size = new Size(3, 729);
            Splitter1.TabIndex = 5;
            Splitter1.TabStop = false;
            // 
            // wskClient
            // 
            wskClient.BufferSize = 8192;
            wskClient.Compression = Winsock.WinsockCompression.Modes.Always;
            wskClient.LegacySupport = false;
            wskClient.LocalPort = 8080;
            wskClient.MaxPendingConnections = 1;
            wskClient.Protocol = Winsock.WinsockProtocols.Tcp;
            wskClient.RemoteHost = "localhost";
            wskClient.RemotePort = 8080;
            // 
            // ToolStripContainer1
            // 
            ToolStripContainer1.BottomToolStripPanelVisible = false;
            // 
            // ToolStripContainer1.ContentPanel
            // 
            ToolStripContainer1.ContentPanel.BackColor = SystemColors.ButtonFace;
            ToolStripContainer1.ContentPanel.Controls.Add(msMain);
            ToolStripContainer1.ContentPanel.Controls.Add(tsControls);
            ToolStripContainer1.ContentPanel.Size = new Size(679, 30);
            ToolStripContainer1.Dock = DockStyle.Top;
            ToolStripContainer1.LeftToolStripPanelVisible = false;
            ToolStripContainer1.Location = new Point(349, 0);
            ToolStripContainer1.Name = "ToolStripContainer1";
            ToolStripContainer1.Size = new Size(679, 30);
            ToolStripContainer1.TabIndex = 18;
            ToolStripContainer1.Text = "ToolStripContainer1";
            ToolStripContainer1.TopToolStripPanelVisible = false;
            // 
            // tsControls
            // 
            tsControls.ContextMenuStrip = msContextPopup;
            tsControls.Dock = DockStyle.None;
            tsControls.ImageScalingSize = new Size(20, 20);
            tsControls.Items.AddRange(new ToolStripItem[] { tstTrackTypes, tstScreenTypes, tstStock, cmdData, cmdChart, cmdUpdateChart });
            tsControls.Location = new Point(250, 3);
            tsControls.Name = "tsControls";
            tsControls.Size = new Size(381, 31);
            tsControls.TabIndex = 3;
            // 
            // tstTrackTypes
            // 
            tstTrackTypes.DropDownStyle = ComboBoxStyle.DropDownList;
            tstTrackTypes.Name = "tstTrackTypes";
            tstTrackTypes.Size = new Size(100, 31);
            // 
            // tstScreenTypes
            // 
            tstScreenTypes.DropDownStyle = ComboBoxStyle.DropDownList;
            tstScreenTypes.DropDownWidth = 100;
            tstScreenTypes.Name = "tstScreenTypes";
            tstScreenTypes.Size = new Size(100, 31);
            // 
            // tstStock
            // 
            tstStock.DropDownHeight = 120;
            tstStock.DropDownWidth = 50;
            tstStock.IntegralHeight = false;
            tstStock.Name = "tstStock";
            tstStock.Size = new Size(75, 31);
            // 
            // cmdData
            // 
            cmdData.DisplayStyle = ToolStripItemDisplayStyle.Image;
            cmdData.Image = (Image)resources.GetObject("cmdData.Image");
            cmdData.ImageTransparentColor = Color.Magenta;
            cmdData.Name = "cmdData";
            cmdData.Size = new Size(29, 28);
            cmdData.Text = "Data";
            cmdData.ToolTipText = "Data";
            // 
            // cmdChart
            // 
            cmdChart.DisplayStyle = ToolStripItemDisplayStyle.Image;
            cmdChart.Image = (Image)resources.GetObject("cmdChart.Image");
            cmdChart.ImageTransparentColor = Color.Magenta;
            cmdChart.Name = "cmdChart";
            cmdChart.Size = new Size(29, 28);
            cmdChart.Text = "Chart";
            cmdChart.ToolTipText = "Chart";
            // 
            // cmdUpdateChart
            // 
            cmdUpdateChart.DisplayStyle = ToolStripItemDisplayStyle.Image;
            cmdUpdateChart.Image = (Image)resources.GetObject("cmdUpdateChart.Image");
            cmdUpdateChart.ImageTransparentColor = Color.Magenta;
            cmdUpdateChart.Name = "cmdUpdateChart";
            cmdUpdateChart.Size = new Size(29, 28);
            cmdUpdateChart.Text = "Update Chart";
            // 
            // tmrMain
            // 
            // 
            // msStreamer
            // 
            msStreamer.ImageScalingSize = new Size(20, 20);
            msStreamer.Name = "msStreamer";
            msStreamer.Size = new Size(61, 4);
            // 
            // mdiBLASH
            // 
            BackColor = Color.FromArgb(128, 128, 255);
            ClientSize = new Size(1028, 753);
            Controls.Add(ToolStripContainer1);
            Controls.Add(Splitter1);
            Controls.Add(stbStock);
            Controls.Add(Panel1);
            Cursor = Cursors.Default;
            Icon = (Icon)resources.GetObject("$this.Icon");
            IsMdiContainer = true;
            Location = new Point(11, 38);
            Name = "mdiBLASH";
            RightToLeft = RightToLeft.No;
            StartPosition = FormStartPosition.CenterScreen;
            Text = "BLASH";
            stbStock.ResumeLayout(false);
            stbStock.PerformLayout();
            msMain.ResumeLayout(false);
            msMain.PerformLayout();
            Panel1.ResumeLayout(false);
            tabStocks.ResumeLayout(false);
            _tabStocks_TabPage0.ResumeLayout(false);
            msContextPopup.ResumeLayout(false);
            _tabStocks_TabPage1.ResumeLayout(false);
            _tabStocks_TabPage2.ResumeLayout(false);
            ToolStripContainer1.ContentPanel.ResumeLayout(false);
            ToolStripContainer1.ContentPanel.PerformLayout();
            ToolStripContainer1.ResumeLayout(false);
            ToolStripContainer1.PerformLayout();
            tsControls.ResumeLayout(false);
            tsControls.PerformLayout();
            Load += new EventHandler(mdiBLASH_Load);
            FormClosing += new FormClosingEventHandler(mdiBLASH_FormClosing);
            FormClosed += new FormClosedEventHandler(mdiBLASH_FormClosed);
            Shown += new EventHandler(mdiBLASH_Shown);
            ResumeLayout(false);
            PerformLayout();

        }
        internal Panel Panel1;
        internal Splitter Splitter1;
        internal TabControl tabStocks;
        internal TabPage _tabStocks_TabPage0;
        internal ListViewEx lvwProfile;
        internal ColumnHeader _lvwProfile_ColumnHeader_1;
        internal ColumnHeader _lvwProfile_ColumnHeader_2;
        internal ColumnHeader _lvwProfile_ColumnHeader_3;
        internal ColumnHeader _lvwProfile_ColumnHeader_4;
        internal ColumnHeader _lvwProfile_ColumnHeader_5;
        internal TabPage _tabStocks_TabPage1;
        internal ListViewEx lvwPerformance;
        internal ColumnHeader _lvwStocks_Name;
        internal ColumnHeader _lvwStocks_Rt20;
        internal ColumnHeader _lvwStocks_RSI;
        internal ColumnHeader _lvwStocks_Tgt;
        internal ColumnHeader _lvwStocks_MSN;
        internal ColumnHeader _lvwStocks_VChng;
        internal ColumnHeader _lvwStocks_Rt00;
        internal ColumnHeader _lvwStocks_Rt05;
        internal TabPage _tabStocks_TabPage2;
        internal ListViewEx lvwTrend;
        internal ColumnHeader _lvwTrend_Name;
        internal ColumnHeader _lvwTrend_Energy;
        internal ColumnHeader _lvwTrend_Monthly;
        internal ColumnHeader _lvwTrend_Weekly;
        internal ColumnHeader _lvwTrend_Daily;
        internal ColumnHeader _lvwTrend_Energy30m;
        internal ColumnHeader _lvwTrend_RSI;
        internal ContextMenuStrip msContextPopup;
        internal ToolStripMenuItem _mnuContext_0;
        internal ToolStripMenuItem _mnuContext_1;
        internal ToolStripMenuItem _mnuContext_2;
        internal ToolStripSeparator _mnuContext_3;
        internal ToolStripMenuItem _mnuContext_4;
        internal ToolStripMenuItem _mnuContext_5;
        internal ToolStripSeparator _mnuContext_6;
        internal ToolStripMenuItem _mnuContext_7;
        internal ToolStripSeparator _mnuContext_8;
        internal ToolStripSeparator _mnuContext_9;
        internal ToolStripMenuItem _mnuContext_10;
        internal ToolStripMenuItem _mnuContext_11;
        internal ToolStripSeparator _mnuContext_12;
        internal ToolStripMenuItem _mnuContext_13;
        internal ToolStripMenuItem _mnuContext_14;
        internal ToolStripMenuItem _mnuContext_15;
        internal ToolStripMenuItem _mnuContext_16;
        internal ToolStripMenuItem _mnuContext_17;
        internal ToolStripMenuItem _mnuContext_18;
        internal ToolStripSeparator _mnuContext_20;
        internal ToolStripMenuItem _mnuContext_21;
        internal ToolStripMenuItem _mnuContext_22;
        internal ToolStripMenuItem _mnuContext_19;
        internal ToolStripSeparator ToolStripSeparator1;
        internal ColumnHeader _lvwTrend_EarnDate;
        internal Winsock.Winsock wskClient;
        internal ToolStripMenuItem mnuData;
        internal ToolStripMenuItem mnuDataServer;
        internal ToolStripMenuItem mnuDataConnect;
        internal ToolStripMenuItem mnuDataDisconnect;
        internal ToolStripMenuItem mnuDataUpdate;
        internal ToolStripSeparator ToolStripSeparator2;
        internal ToolStripSeparator ToolStripSeparator3;
        internal ToolStripContainer ToolStripContainer1;
        internal ToolStrip tsControls;
        internal ToolStripComboBox tstScreenTypes;
        internal ToolStripComboBox tstStock;
        internal ToolStripButton cmdData;
        internal ToolStripButton cmdChart;
        internal ToolStripMenuItem mnuGetSecurities;
        internal ToolStripMenuItem mnuGetSplits;
        internal ToolStripMenuItem mnuGetERs;
        internal ToolStripMenuItem mnuGetETFs;
        internal ToolStripMenuItem mnuGetAddresses;
        internal ToolStripMenuItem _mnuTool_8;
        internal ToolStripMenuItem _mnuContext_23;
        internal ToolStripSeparator ToolStripSeparator4;
        internal ToolStripMenuItem mnuDataAccount;
        internal ToolStripMenuItem mnuDataIBTrd;
        internal ToolStripMenuItem mnuDataAmtrd;
        internal ToolStripButton cmdUpdateChart;
        internal ToolStripMenuItem _mnuTool_9;
        internal ToolStripSeparator _mnuContext_24;
        internal ToolStripMenuItem _mnuTrackList;
        internal ToolStripMenuItem _mnuToolOtherStocks;
        internal ToolStripMenuItem mnuDBAdmin;
        internal ToolStripSeparator ToolStripSeparator5;
        internal ToolStripMenuItem mnuRefreshLinks;
        internal ToolStripMenuItem mnuGetRatings;
        internal ToolStripMenuItem _mnuTrackNow;
        internal ToolStripMenuItem _mnuTool_10;
        internal ToolStripMenuItem _mnuContext_25;
        internal ToolStripMenuItem _mnuContext_26;
        internal ToolStripMenuItem mnuDataRestartServer;
        internal ToolStripMenuItem _mnuContext_27;
        internal ToolStripSeparator ToolStripSeparator7;
        internal ToolStripMenuItem _mnuContext_28;
        internal ToolStripComboBox tstTrackTypes;
        internal ToolStripStatusLabel pnlMode;
        internal ToolStripMenuItem _mnuWindow_5;
        internal ToolStripMenuItem _mnuWindow_6;
        internal ToolStripSeparator ToolStripSeparator8;
        internal ToolStripMenuItem _mnuWindow_7;
        internal ToolStripMenuItem _mnuWindow_8;
        internal ToolStripSeparator ToolStripSeparator9;
        internal ToolStripMenuItem _mnuNewLinks;
        internal System.Windows.Forms.Timer tmrMain;
        internal ToolStripMenuItem mnuDataSuspend;
        internal ToolStripSeparator ToolStripSeparator6;
        internal ToolStripMenuItem mnuHostHibernate;
        internal ToolStripMenuItem mnuHostStandby;
        internal ToolStripMenuItem mnuHostReboot;
        internal ToolStripMenuItem mnuHostShutdown;
        internal ToolStripMenuItem _mnuToolMarketTracker;
        internal ToolStripStatusLabel tsStreamer;
        internal ToolStripMenuItem mnuChartTabClose;
        internal ToolStripSeparator mnuChartTabSep;
        internal ToolStripMenuItem _mnuToolChinaMarket;
        internal ToolStripSeparator ToolStripSeparator10;
        internal ToolStripMenuItem _mnuContext_29;
        internal ToolStripMenuItem _mnuContext_30;
        internal ContextMenuStrip msStreamer;
        internal ToolStripStatusLabel pnlPadding;
        internal ColumnHeader _lvwTrend_Energy20m;
    }
}
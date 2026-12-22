using System;
using System.Diagnostics;
using System.Drawing;
using System.Windows.Forms;

namespace Stock
{
    public partial class ChartControl
    {
        #region Windows Form Designer generated code 
        [DebuggerNonUserCode()]
        public ChartControl() : base()
        {
            // This call is required by the Windows Form Designer.
            InitializeComponent();
            UserControl_Initialize();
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
        public ToolTip m_QuoteTooltip;
        internal Label[] lblLevel;
        internal Label[] lnBase;
        internal Label[] lnLevel;
        internal Label shpHandle;
        // NOTE: The following procedure is required by the Windows Form Designer
        // It can be modified using the Windows Form Designer.
        // Do not modify it using the code editor.
        [DebuggerStepThrough()]
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            m_QuoteTooltip = new ToolTip(components);
            cmsChart = new ContextMenuStrip(components);
            cmsChart.Opening += new System.ComponentModel.CancelEventHandler(cmsChart_Opening);
            mnuDataDay = new ToolStripMenuItem();
            mnuDataDay.Click += new EventHandler(mnuDataDay_Click);
            mnuDataIntraday = new ToolStripMenuItem();
            mnuDataIntraday.Click += new EventHandler(mnuDataIntraday_Click);
            mnuDataTick = new ToolStripMenuItem();
            mnuDataTick.Click += new EventHandler(mnuDataTick_Click);
            mnuChartScaleSep = new ToolStripSeparator();
            mnuChartBarSize = new ToolStripMenuItem();
            mnuChartDuration = new ToolStripMenuItem();
            mnuChartStyle = new ToolStripMenuItem();
            mnuChartStyleBarChart = new ToolStripMenuItem();
            mnuChartStyleBarChart.Click += new EventHandler(mnuChartStyleBarChart_Click);
            mnuChartStyleCandleStick = new ToolStripMenuItem();
            mnuChartStyleCandleStick.Click += new EventHandler(mnuChartStyleCandleStick_Click);
            mnuChartStyleCrosshair = new ToolStripMenuItem();
            mnuChartStyleCrosshair.Click += new EventHandler(mnuChartStyleCrosshair_Click);
            mnuChartStyleLineChart = new ToolStripMenuItem();
            mnuChartStyleLineChart.Click += new EventHandler(mnuChartStyleLineChart_Click);
            mnuPriceLevels = new ToolStripMenuItem();
            mnuChartOptionSep = new ToolStripSeparator();
            mnuBackfill = new ToolStripMenuItem();
            mnuBackfill.Click += new EventHandler(mnuBackfill_Click);
            mnuChartBackfillSep = new ToolStripSeparator();
            mnuEnableVWap = new ToolStripMenuItem();
            mnuEnableVWap.Click += new EventHandler(mnuEnableVWap_Click);
            mnuEnableFib = new ToolStripMenuItem();
            mnuEnableFib.Click += new EventHandler(mnuEnableFib_Click);
            mnuEnableDelta = new ToolStripMenuItem();
            mnuEnableDelta.Click += new EventHandler(mnuEnableDelta_Click);
            mnuEnableTip = new ToolStripMenuItem();
            mnuEnableTip.Click += new EventHandler(mnuEnableTip_Click);
            ToolStripSeparator4 = new ToolStripSeparator();
            mnuInfo = new ToolStripMenuItem();
            mnuFilterSpike = new ToolStripMenuItem();
            mnuFilterSpike.Click += new EventHandler(mnuFilterSpike_Click);
            mnuZoomIn = new ToolStripMenuItem();
            mnuZoomIn.Click += new EventHandler(mnuZoomIn_Click);
            mnuZoomOut = new ToolStripMenuItem();
            mnuZoomOut.Click += new EventHandler(mnuZoomOut_Click);
            mnuWmfSep = new ToolStripSeparator();
            mnuCopy = new ToolStripMenuItem();
            mnuCopy.Click += new EventHandler(mnuCopy_Click);
            mnuSaveAs = new ToolStripMenuItem();
            mnuSaveAs.Click += new EventHandler(mnuSaveAs_Click);
            mnuPrint = new ToolStripMenuItem();
            mnuPrint.Click += new EventHandler(mnuPrint_Click);
            cmsChart.SuspendLayout();
            SuspendLayout();
            // 
            // m_QuoteTooltip
            // 
            m_QuoteTooltip.IsBalloon = true;
            // 
            // cmsChart
            // 
            cmsChart.Items.AddRange(new ToolStripItem[] { mnuDataDay, mnuDataIntraday, mnuDataTick, mnuChartScaleSep, mnuChartBarSize, mnuChartDuration, mnuChartStyle, mnuPriceLevels, mnuChartOptionSep, mnuBackfill, mnuChartBackfillSep, mnuEnableVWap, mnuEnableFib, mnuEnableDelta, mnuEnableTip, ToolStripSeparator4, mnuInfo, mnuFilterSpike, mnuZoomIn, mnuZoomOut, mnuWmfSep, mnuCopy, mnuSaveAs, mnuPrint });
            cmsChart.Name = "cmsChart";
            cmsChart.Size = new Size(161, 358);
            // 
            // mnuDataDay
            // 
            mnuDataDay.Name = "mnuDataDay";
            mnuDataDay.Size = new Size(160, 22);
            mnuDataDay.Text = "Day";
            // 
            // mnuDataIntraday
            // 
            mnuDataIntraday.Name = "mnuDataIntraday";
            mnuDataIntraday.Size = new Size(160, 22);
            mnuDataIntraday.Text = "Intraday";
            // 
            // mnuDataTick
            // 
            mnuDataTick.Name = "mnuDataTick";
            mnuDataTick.Size = new Size(160, 22);
            mnuDataTick.Text = "Tick";
            mnuDataTick.Visible = false;
            // 
            // mnuChartScaleSep
            // 
            mnuChartScaleSep.Name = "mnuChartScaleSep";
            mnuChartScaleSep.Size = new Size(157, 6);
            // 
            // mnuChartBarSize
            // 
            mnuChartBarSize.Name = "mnuChartBarSize";
            mnuChartBarSize.Size = new Size(160, 22);
            mnuChartBarSize.Text = "Chart Bar Size";
            // 
            // mnuChartDuration
            // 
            mnuChartDuration.Name = "mnuChartDuration";
            mnuChartDuration.Size = new Size(160, 22);
            mnuChartDuration.Text = "Chart Duration";
            // 
            // mnuChartStyle
            // 
            mnuChartStyle.DropDownItems.AddRange(new ToolStripItem[] { mnuChartStyleBarChart, mnuChartStyleCandleStick, mnuChartStyleCrosshair, mnuChartStyleLineChart });
            mnuChartStyle.Name = "mnuChartStyle";
            mnuChartStyle.Size = new Size(160, 22);
            mnuChartStyle.Text = "Chart Style";
            // 
            // mnuChartStyleBarChart
            // 
            mnuChartStyleBarChart.Name = "mnuChartStyleBarChart";
            mnuChartStyleBarChart.Size = new Size(134, 22);
            mnuChartStyleBarChart.Text = "Bar Chart";
            // 
            // mnuChartStyleCandleStick
            // 
            mnuChartStyleCandleStick.Name = "mnuChartStyleCandleStick";
            mnuChartStyleCandleStick.Size = new Size(134, 22);
            mnuChartStyleCandleStick.Text = "Candlestick";
            // 
            // mnuChartStyleCrosshair
            // 
            mnuChartStyleCrosshair.Name = "mnuChartStyleCrosshair";
            mnuChartStyleCrosshair.Size = new Size(134, 22);
            mnuChartStyleCrosshair.Text = "Crosshair";
            // 
            // mnuChartStyleLineChart
            // 
            mnuChartStyleLineChart.Name = "mnuChartStyleLineChart";
            mnuChartStyleLineChart.Size = new Size(134, 22);
            mnuChartStyleLineChart.Text = "Line Chart";
            // 
            // mnuPriceLevels
            // 
            mnuPriceLevels.Name = "mnuPriceLevels";
            mnuPriceLevels.Size = new Size(160, 22);
            mnuPriceLevels.Text = "Price Levels";
            // 
            // mnuChartOptionSep
            // 
            mnuChartOptionSep.Name = "mnuChartOptionSep";
            mnuChartOptionSep.Size = new Size(157, 6);
            // 
            // mnuBackfill
            // 
            mnuBackfill.Name = "mnuBackfill";
            mnuBackfill.Size = new Size(160, 22);
            mnuBackfill.Text = "Backfill";
            // 
            // mnuChartBackfillSep
            // 
            mnuChartBackfillSep.Name = "mnuChartBackfillSep";
            mnuChartBackfillSep.Size = new Size(157, 6);
            // 
            // mnuEnableVWap
            // 
            mnuEnableVWap.Name = "mnuEnableVWap";
            mnuEnableVWap.Size = new Size(160, 22);
            mnuEnableVWap.Text = "Enable VWap";

            // mnuEnableFib
            // 
            mnuEnableFib.Name = "mnuEnableFib";
            mnuEnableFib.Size = new Size(160, 22);
            mnuEnableFib.Text = "Enable FibLines";

            // mnuEnableDelta
            // 
            mnuEnableDelta.Name = "mnuEnableFib";
            mnuEnableDelta.Size = new Size(160, 22);
            mnuEnableDelta.Text = "Enable Delta";

            // 
            // mnuEnableTip
            // 
            mnuEnableTip.Name = "mnuEnableTip";
            mnuEnableTip.Size = new Size(160, 22);
            mnuEnableTip.Text = "Enable Tip";
            // 
            // ToolStripSeparator4
            // 
            ToolStripSeparator4.Name = "ToolStripSeparator4";
            ToolStripSeparator4.Size = new Size(157, 6);
            // 
            // mnuInfo
            // 
            mnuInfo.Name = "mnuInfo";
            mnuInfo.Size = new Size(160, 22);
            mnuInfo.Text = "Show Info";
            // 
            // mnuFilterSpike
            // 
            mnuFilterSpike.Name = "mnuFilterSpike";
            mnuFilterSpike.Size = new Size(160, 22);
            mnuFilterSpike.Text = "Filter Spikes";
            // 
            // mnuZoomIn
            // 
            mnuZoomIn.Name = "mnuZoomIn";
            mnuZoomIn.Size = new Size(160, 22);
            mnuZoomIn.Text = "Zoom In +";
            // 
            // mnuZoomOut
            // 
            mnuZoomOut.Name = "mnuZoomOut";
            mnuZoomOut.Size = new Size(160, 22);
            mnuZoomOut.Text = "Zoom Out -";
            // 
            // mnuWmfSep
            // 
            mnuWmfSep.Name = "mnuWmfSep";
            mnuWmfSep.Size = new Size(157, 6);
            // 
            // mnuCopy
            // 
            mnuCopy.Name = "mnuCopy";
            mnuCopy.Size = new Size(160, 22);
            mnuCopy.Text = "Copy";
            // 
            // mnuSaveAs
            // 
            mnuSaveAs.Name = "mnuSaveAs";
            mnuSaveAs.Size = new Size(160, 22);
            mnuSaveAs.Text = "Save As...";
            // 
            // mnuPrint
            // 
            mnuPrint.Name = "mnuPrint";
            mnuPrint.Size = new Size(160, 22);
            mnuPrint.Text = "Print...";
            // 
            // StockChart
            // 
            BackColor = Color.White;
            BorderStyle = BorderStyle.FixedSingle;
            ContextMenuStrip = cmsChart;
            DoubleBuffered = true;
            Name = "ChartControl";
            Size = new Size(346, 260);
            cmsChart.ResumeLayout(false);
            MouseDown += new MouseEventHandler(StockChart_MouseDown);
            MouseMove += new MouseEventHandler(StockChart_MouseMove);
            MouseUp += new MouseEventHandler(StockChart_MouseUp);
            Paint += new PaintEventHandler(StockChart_Paint);
            Resize += new EventHandler(StockChart_Resize);
            ResumeLayout(false);

        }
        internal ContextMenuStrip cmsChart;
        internal ToolStripMenuItem mnuDataTick;
        internal ToolStripMenuItem mnuChartStyle;
        internal ToolStripMenuItem mnuChartStyleBarChart;
        internal ToolStripMenuItem mnuChartStyleCandleStick;
        internal ToolStripMenuItem mnuChartStyleCrosshair;
        internal ToolStripMenuItem mnuChartStyleLineChart;
        internal ToolStripMenuItem mnuDataIntraday;
        internal ToolStripMenuItem mnuDataDay;
        internal ToolStripSeparator mnuChartScaleSep;
        internal ToolStripMenuItem mnuChartDuration;
        internal ToolStripMenuItem mnuChartBarSize;
        internal ToolStripSeparator mnuChartOptionSep;
        internal ToolStripMenuItem mnuFilterSpike;
        internal ToolStripMenuItem mnuEnableVWap;
        internal ToolStripMenuItem mnuEnableFib;
        internal ToolStripMenuItem mnuEnableDelta;
        internal ToolStripMenuItem mnuZoomIn;
        internal ToolStripMenuItem mnuZoomOut;
        internal ToolStripMenuItem mnuPriceLevels;
        internal ToolStripMenuItem mnuInfo;
        internal ToolStripSeparator mnuChartBackfillSep;
        internal ToolStripMenuItem mnuBackfill;
        internal ToolStripMenuItem mnuEnableTip;
        internal ToolStripSeparator ToolStripSeparator4;
        internal ToolStripMenuItem mnuCopy;
        internal ToolStripMenuItem mnuSaveAs;
        internal ToolStripMenuItem mnuPrint;
        internal ToolStripSeparator mnuWmfSep;
        #endregion
    }
}
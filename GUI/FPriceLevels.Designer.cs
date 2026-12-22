using System.Diagnostics;
using System.Drawing;
using System.Windows.Forms;
using DBExt;
using UI;

namespace Blash
{
    internal partial class FPriceLevels
    {
        [DebuggerNonUserCode()]
        public FPriceLevels() : base()
        {
            InitializeComponent();
            MdiParent = MBlash.g_BlashWin;
            MBlash.g_BlashWin.Show();
        }

        [DebuggerNonUserCode()]
        protected override void Dispose(bool disposing)
        {
            if (disposing && components is not null)
                components.Dispose();
            base.Dispose(disposing);
        }

        private System.ComponentModel.IContainer components;

        public ColumnHeader _lvwPrice_Levels;
        public ListViewEx lvwPrice;

        [DebuggerStepThrough()]
        private void InitializeComponent()
        {
            lvwPrice = new UI.ListViewEx();
            lvwPrice.ItemLeftClick += lvwPrice_ItemLeftClick;
            _lvwPrice_Levels = new ColumnHeader();
            _lvwPrice_Weight = new ColumnHeader();
            _lvwPrice_Gap = new ColumnHeader();
            _lvwPrice_01Day = new ColumnHeader();
            _lvwPrice_05Day = new ColumnHeader();
            _lvwPrice_20Day = new ColumnHeader();
            _lvwPrice_Delta = new ColumnHeader();
            _lvwPrice_Diff = new ColumnHeader();
            _lvwPrice_Percent = new ColumnHeader();
            cmdUpdate = new Button();
            cmdUpdate.Click += new EventHandler(cmdUpdate_Click);
            cmdClose = new Button();
            cmdClose.Click += new EventHandler(cmdClose_Click);
            cmdChart = new Button();
            cmdChart.Click += new EventHandler(cmdChart_Click);
            nudAccuracy = new NumericUpDown();
            nudAccuracy.ValueChanged += new EventHandler(nudAccuracy_ValueChanged);
            Label1 = new Label();
            cmdOrder = new Button();
            cmdOrder.Click += new EventHandler(cmdOrder_Click);
            dtDate = new DateTimePicker();
            dtDate.ValueChanged += new EventHandler(dtDate_ValueChanged);
            CostCalculator = new CalculatorControl();
            ((System.ComponentModel.ISupportInitialize)nudAccuracy).BeginInit();
            SuspendLayout();
            // 
            // lvwPrice
            // 
            lvwPrice.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lvwPrice.BackColor = SystemColors.Window;
            lvwPrice.Columns.AddRange(new ColumnHeader[] { _lvwPrice_Levels, _lvwPrice_Weight, _lvwPrice_Gap, _lvwPrice_01Day, _lvwPrice_05Day, _lvwPrice_20Day, _lvwPrice_Delta, _lvwPrice_Diff, _lvwPrice_Percent });
            lvwPrice.DefaultSortType = UI.ListViewExSortType.Automatic;
            lvwPrice.Font = new Font("Courier New", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0);
            lvwPrice.ForeColor = SystemColors.WindowText;
            lvwPrice.FullRowSelect = true;
            lvwPrice.GridLines = true;
            lvwPrice.HideSelection = false;
            lvwPrice.LabelEdit = true;
            lvwPrice.LabelWrap = false;
            lvwPrice.Location = new Point(12, 12);
            lvwPrice.Name = "lvwPrice";
            lvwPrice.Size = new Size(800, 458);
            lvwPrice.TabIndex = 0;
            lvwPrice.TooltipStyle = UI.ListViewExTooltipStyle.None;
            lvwPrice.UseCompatibleStateImageBehavior = false;
            lvwPrice.View = View.Details;
            // 
            // _lvwPrice_Levels
            // 
            _lvwPrice_Levels.Text = "Levels";
            _lvwPrice_Levels.Width = 80;
            // 
            // _lvwPrice_Weight
            // 
            _lvwPrice_Weight.Text = "#";
            _lvwPrice_Weight.TextAlign = HorizontalAlignment.Center;
            _lvwPrice_Weight.Width = 25;
            // 
            // _lvwPrice_Gap
            // 
            _lvwPrice_Gap.Text = "Gap";
            _lvwPrice_Gap.TextAlign = HorizontalAlignment.Center;
            // 
            // _lvwPrice_01Day
            // 
            _lvwPrice_01Day.Text = "1-Day";
            _lvwPrice_01Day.Width = 135;
            // 
            // _lvwPrice_05Day
            // 
            _lvwPrice_05Day.Text = "5-Day";
            _lvwPrice_05Day.Width = 135;
            // 
            // _lvwPrice_20Day
            // 
            _lvwPrice_20Day.Text = "20-Day";
            _lvwPrice_20Day.Width = 135;
            // 
            // _lvwPrice_Delta
            // 
            _lvwPrice_Delta.Text = "Delta";
            _lvwPrice_Delta.TextAlign = HorizontalAlignment.Right;
            _lvwPrice_Delta.Width = 63;
            // 
            // _lvwPrice_Diff
            // 
            _lvwPrice_Diff.Text = "Diff";
            _lvwPrice_Diff.TextAlign = HorizontalAlignment.Right;
            _lvwPrice_Diff.Width = 70;
            // 
            // _lvwPrice_Percent
            // 
            _lvwPrice_Percent.Text = "Diff %";
            _lvwPrice_Percent.TextAlign = HorizontalAlignment.Right;
            _lvwPrice_Percent.Width = 66;
            // 
            // cmdUpdate
            // 
            cmdUpdate.Location = new Point(584, 601);
            cmdUpdate.Name = "cmdUpdate";
            cmdUpdate.Size = new Size(96, 28);
            cmdUpdate.TabIndex = 1;
            cmdUpdate.Text = "Update";
            cmdUpdate.UseVisualStyleBackColor = true;
            // 
            // cmdClose
            // 
            cmdClose.Location = new Point(716, 601);
            cmdClose.Name = "cmdClose";
            cmdClose.Size = new Size(96, 28);
            cmdClose.TabIndex = 2;
            cmdClose.Text = "Close";
            cmdClose.UseVisualStyleBackColor = true;
            // 
            // cmdChart
            // 
            cmdChart.Location = new Point(304, 601);
            cmdChart.Name = "cmdChart";
            cmdChart.Size = new Size(96, 28);
            cmdChart.TabIndex = 3;
            cmdChart.Text = "Chart";
            cmdChart.UseVisualStyleBackColor = true;
            // 
            // nudAccuracy
            // 
            nudAccuracy.Increment = new decimal(new int[] { 5, 0, 0, 0 });
            nudAccuracy.Location = new Point(117, 606);
            nudAccuracy.Maximum = new decimal(new int[] { 50, 0, 0, 0 });
            nudAccuracy.Name = "nudAccuracy";
            nudAccuracy.Size = new Size(41, 20);
            nudAccuracy.TabIndex = 4;
            nudAccuracy.Value = new decimal(new int[] { 5, 0, 0, 0 });
            // 
            // Label1
            // 
            Label1.AutoSize = true;
            Label1.Location = new Point(15, 608);
            Label1.Name = "Label1";
            Label1.Size = new Size(96, 13);
            Label1.TabIndex = 5;
            Label1.Text = "Accuracy (1/1000)";
            // 
            // cmdOrder
            // 
            cmdOrder.Location = new Point(453, 601);
            cmdOrder.Name = "cmdOrder";
            cmdOrder.Size = new Size(96, 28);
            cmdOrder.TabIndex = 6;
            cmdOrder.Text = "Order";
            cmdOrder.UseVisualStyleBackColor = true;
            // 
            // dtDate
            // 
            dtDate.CustomFormat = "M/dd/yyyy ddd";
            dtDate.Format = DateTimePickerFormat.Custom;
            dtDate.Location = new Point(181, 606);
            dtDate.Name = "dtDate";
            dtDate.Size = new Size(110, 20);
            dtDate.TabIndex = 7;
            // 
            // CostCalculator
            // 
            CostCalculator.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            CostCalculator.Location = new Point(89, 474);
            CostCalculator.Name = "CostCalculator";
            CostCalculator.Size = new Size(638, 118);
            CostCalculator.TabIndex = 14;
            // 
            // FPriceLevels
            // 
            AutoScaleDimensions = new SizeF(6.0f, 13.0f);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.Control;
            ClientSize = new Size(824, 652);
            Controls.Add(CostCalculator);
            Controls.Add(dtDate);
            Controls.Add(cmdOrder);
            Controls.Add(Label1);
            Controls.Add(nudAccuracy);
            Controls.Add(cmdChart);
            Controls.Add(cmdClose);
            Controls.Add(cmdUpdate);
            Controls.Add(lvwPrice);
            Cursor = Cursors.Default;
            Location = new Point(3, 30);
            MaximizeBox = false;
            Name = "FPriceLevels";
            RightToLeft = RightToLeft.No;
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Price Levels";
            ((System.ComponentModel.ISupportInitialize)nudAccuracy).EndInit();
            Load += new EventHandler(FPriceLevels_Load);
            ResumeLayout(false);
            PerformLayout();
        }

        internal Button cmdUpdate;
        internal Button cmdClose;
        internal ColumnHeader _lvwPrice_Weight;
        internal ColumnHeader _lvwPrice_Diff;
        internal ColumnHeader _lvwPrice_Delta;
        internal ColumnHeader _lvwPrice_01Day;
        internal ColumnHeader _lvwPrice_05Day;
        internal ColumnHeader _lvwPrice_20Day;
        internal Button cmdChart;
        internal NumericUpDown nudAccuracy;
        internal Label Label1;
        internal ColumnHeader _lvwPrice_Gap;
        internal Button cmdOrder;
        internal DateTimePicker dtDate;
        internal ColumnHeader _lvwPrice_Percent;
        internal CalculatorControl CostCalculator;
    }
}

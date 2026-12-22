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
    internal partial class FBigChart
    {

        /* TODO ERROR: Skipped DefineDirectiveTrivia
        #Const USE_DRAWPANE = 0
        */
        #region Windows Form Designer generated code 
        [DebuggerNonUserCode()]
        public FBigChart() : base()
        {
            // This call is required by the Windows Form Designer.
            InitializeComponent();
            // This form is an MDI child.
            // This code simulates the VB6 
            // functionality of automatically
            // loading and showing an MDI
            // child's parent.
            MdiParent = MBlash.g_BlashWin;
            MBlash.g_BlashWin?.Show();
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
        public ToolTip ToolTip1;
        /* TODO ERROR: Skipped IfDirectiveTrivia
        #If USE_DRAWPANE Then
        *//* TODO ERROR: Skipped DisabledTextTrivia
            Public WithEvents xdpFib As XDrawPane
        *//* TODO ERROR: Skipped EndIfDirectiveTrivia
        #End If
        */
        public ComboBox cboSize;
        public ComboBox cboColor;
        public ComboBox cboType;
        public Label Label6;
        public Label Label4;
        public Label Label5;
        public GroupBox fraStyle;
        public NumericUpDown xnsMA;
        public ComboBox cboMA;
        public ComboBox cboLoIndex;
        public ComboBox cboUpper;
        public ComboBox cboFreq;
        public ComboBox cboTime;
        public ComboBox cboLower;
        public Label Label3;
        public Label Label2;
        public Label Label1;
        public GroupBox fraSettings;
        public Button cmdClose;
        public WebBrowser wbBigChart;
        // NOTE: The following procedure is required by the Windows Form Designer
        // It can be modified using the Windows Form Designer.
        // Do not modify it using the code editor.
        [DebuggerStepThrough()]
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            var resources = new System.ComponentModel.ComponentResourceManager(typeof(FBigChart));
            ToolTip1 = new ToolTip(components);
            fraStyle = new GroupBox();
            cboSize = new ComboBox();
            cboSize.SelectedIndexChanged += new EventHandler(cboSize_SelectedIndexChanged);
            cboColor = new ComboBox();
            cboColor.SelectedIndexChanged += new EventHandler(cboColor_SelectedIndexChanged);
            cboType = new ComboBox();
            cboType.SelectedIndexChanged += new EventHandler(cboType_SelectedIndexChanged);
            Label6 = new Label();
            Label4 = new Label();
            Label5 = new Label();
            fraSettings = new GroupBox();
            xnsMA = new NumericUpDown();
            cboMA = new ComboBox();
            cboMA.SelectedIndexChanged += new EventHandler(cboMA_SelectedIndexChanged);
            cboLoIndex = new ComboBox();
            cboLoIndex.SelectedIndexChanged += new EventHandler(cboLoIndex_SelectedIndexChanged);
            cboUpper = new ComboBox();
            cboUpper.SelectedIndexChanged += new EventHandler(cboUpper_SelectedIndexChanged);
            cboFreq = new ComboBox();
            cboFreq.SelectedIndexChanged += new EventHandler(cboFreq_SelectedIndexChanged);
            cboTime = new ComboBox();
            cboTime.SelectedIndexChanged += new EventHandler(cboTime_SelectedIndexChanged);
            cboLower = new ComboBox();
            cboLower.SelectedIndexChanged += new EventHandler(cboLower_SelectedIndexChanged);
            Label3 = new Label();
            Label2 = new Label();
            Label1 = new Label();
            cmdClose = new Button();
            cmdClose.Click += new EventHandler(cmdClose_Click);
            wbBigChart = new WebBrowser();
            fraStyle.SuspendLayout();
            fraSettings.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)xnsMA).BeginInit();
            SuspendLayout();
            // 
            // fraStyle
            // 
            fraStyle.BackColor = SystemColors.Control;
            fraStyle.Controls.Add(cboSize);
            fraStyle.Controls.Add(cboColor);
            fraStyle.Controls.Add(cboType);
            fraStyle.Controls.Add(Label6);
            fraStyle.Controls.Add(Label4);
            fraStyle.Controls.Add(Label5);
            fraStyle.ForeColor = SystemColors.ControlText;
            fraStyle.Location = new Point(8, 424);
            fraStyle.Name = "fraStyle";
            fraStyle.RightToLeft = RightToLeft.No;
            fraStyle.Size = new Size(373, 37);
            fraStyle.TabIndex = 11;
            fraStyle.TabStop = false;
            // 
            // cboSize
            // 
            cboSize.BackColor = SystemColors.Window;
            cboSize.Cursor = Cursors.Default;
            cboSize.DropDownStyle = ComboBoxStyle.DropDownList;
            cboSize.ForeColor = SystemColors.WindowText;
            cboSize.Location = new Point(288, 12);
            cboSize.Name = "cboSize";
            cboSize.RightToLeft = RightToLeft.No;
            cboSize.Size = new Size(73, 21);
            cboSize.TabIndex = 16;
            // 
            // cboColor
            // 
            cboColor.BackColor = SystemColors.Window;
            cboColor.Cursor = Cursors.Default;
            cboColor.DropDownStyle = ComboBoxStyle.DropDownList;
            cboColor.ForeColor = SystemColors.WindowText;
            cboColor.Location = new Point(164, 12);
            cboColor.Name = "cboColor";
            cboColor.RightToLeft = RightToLeft.No;
            cboColor.Size = new Size(73, 21);
            cboColor.TabIndex = 14;
            // 
            // cboType
            // 
            cboType.BackColor = SystemColors.Window;
            cboType.Cursor = Cursors.Default;
            cboType.DropDownStyle = ComboBoxStyle.DropDownList;
            cboType.ForeColor = SystemColors.WindowText;
            cboType.Location = new Point(40, 12);
            cboType.Name = "cboType";
            cboType.RightToLeft = RightToLeft.No;
            cboType.Size = new Size(73, 21);
            cboType.TabIndex = 12;
            // 
            // Label6
            // 
            Label6.AutoSize = true;
            Label6.BackColor = SystemColors.Control;
            Label6.Cursor = Cursors.Default;
            Label6.ForeColor = SystemColors.ControlText;
            Label6.Location = new Point(252, 16);
            Label6.Name = "Label6";
            Label6.RightToLeft = RightToLeft.No;
            Label6.Size = new Size(30, 13);
            Label6.TabIndex = 17;
            Label6.Text = "Size:";
            // 
            // Label4
            // 
            Label4.AutoSize = true;
            Label4.BackColor = SystemColors.Control;
            Label4.Cursor = Cursors.Default;
            Label4.ForeColor = SystemColors.ControlText;
            Label4.Location = new Point(128, 16);
            Label4.Name = "Label4";
            Label4.RightToLeft = RightToLeft.No;
            Label4.Size = new Size(34, 13);
            Label4.TabIndex = 15;
            Label4.Text = "Color:";
            // 
            // Label5
            // 
            Label5.AutoSize = true;
            Label5.BackColor = SystemColors.Control;
            Label5.Cursor = Cursors.Default;
            Label5.ForeColor = SystemColors.ControlText;
            Label5.Location = new Point(8, 16);
            Label5.Name = "Label5";
            Label5.RightToLeft = RightToLeft.No;
            Label5.Size = new Size(33, 13);
            Label5.TabIndex = 13;
            Label5.Text = "Style:";
            // 
            // fraSettings
            // 
            fraSettings.BackColor = SystemColors.Control;
            fraSettings.Controls.Add(xnsMA);
            fraSettings.Controls.Add(cboMA);
            fraSettings.Controls.Add(cboLoIndex);
            fraSettings.Controls.Add(cboUpper);
            fraSettings.Controls.Add(cboFreq);
            fraSettings.Controls.Add(cboTime);
            fraSettings.Controls.Add(cboLower);
            fraSettings.Controls.Add(Label3);
            fraSettings.Controls.Add(Label2);
            fraSettings.Controls.Add(Label1);
            fraSettings.ForeColor = SystemColors.ControlText;
            fraSettings.Location = new Point(8, 4);
            fraSettings.Name = "fraSettings";
            fraSettings.RightToLeft = RightToLeft.No;
            fraSettings.Size = new Size(621, 41);
            fraSettings.TabIndex = 2;
            fraSettings.TabStop = false;
            // 
            // xnsMA
            // 
            xnsMA.Location = new Point(396, 12);
            xnsMA.Name = "xnsMA";
            xnsMA.Size = new Size(40, 20);
            xnsMA.TabIndex = 19;
            // 
            // cboMA
            // 
            cboMA.BackColor = SystemColors.Window;
            cboMA.Cursor = Cursors.Default;
            cboMA.DropDownStyle = ComboBoxStyle.DropDownList;
            cboMA.ForeColor = SystemColors.WindowText;
            cboMA.Location = new Point(324, 12);
            cboMA.Name = "cboMA";
            cboMA.RightToLeft = RightToLeft.No;
            cboMA.Size = new Size(69, 21);
            cboMA.TabIndex = 18;
            // 
            // cboLoIndex
            // 
            cboLoIndex.BackColor = SystemColors.Window;
            cboLoIndex.Cursor = Cursors.Default;
            cboLoIndex.DropDownStyle = ComboBoxStyle.DropDownList;
            cboLoIndex.ForeColor = SystemColors.WindowText;
            cboLoIndex.Location = new Point(444, 12);
            cboLoIndex.Name = "cboLoIndex";
            cboLoIndex.RightToLeft = RightToLeft.No;
            cboLoIndex.Size = new Size(58, 21);
            cboLoIndex.TabIndex = 10;
            // 
            // cboUpper
            // 
            cboUpper.BackColor = SystemColors.Window;
            cboUpper.Cursor = Cursors.Default;
            cboUpper.DropDownStyle = ComboBoxStyle.DropDownList;
            cboUpper.ForeColor = SystemColors.WindowText;
            cboUpper.Location = new Point(248, 12);
            cboUpper.Name = "cboUpper";
            cboUpper.RightToLeft = RightToLeft.No;
            cboUpper.Size = new Size(73, 21);
            cboUpper.TabIndex = 7;
            // 
            // cboFreq
            // 
            cboFreq.BackColor = SystemColors.Window;
            cboFreq.Cursor = Cursors.Default;
            cboFreq.DropDownStyle = ComboBoxStyle.DropDownList;
            cboFreq.ForeColor = SystemColors.WindowText;
            cboFreq.Location = new Point(144, 12);
            cboFreq.Name = "cboFreq";
            cboFreq.RightToLeft = RightToLeft.No;
            cboFreq.Size = new Size(61, 21);
            cboFreq.TabIndex = 5;
            // 
            // cboTime
            // 
            cboTime.BackColor = SystemColors.Window;
            cboTime.Cursor = Cursors.Default;
            cboTime.DropDownStyle = ComboBoxStyle.DropDownList;
            cboTime.ForeColor = SystemColors.WindowText;
            cboTime.Location = new Point(40, 12);
            cboTime.Name = "cboTime";
            cboTime.RightToLeft = RightToLeft.No;
            cboTime.Size = new Size(69, 21);
            cboTime.TabIndex = 3;
            // 
            // cboLower
            // 
            cboLower.BackColor = SystemColors.Window;
            cboLower.Cursor = Cursors.Default;
            cboLower.DropDownStyle = ComboBoxStyle.DropDownList;
            cboLower.ForeColor = SystemColors.WindowText;
            cboLower.Location = new Point(508, 12);
            cboLower.Name = "cboLower";
            cboLower.RightToLeft = RightToLeft.No;
            cboLower.Size = new Size(101, 21);
            cboLower.TabIndex = 9;
            // 
            // Label3
            // 
            Label3.AutoSize = true;
            Label3.BackColor = SystemColors.Control;
            Label3.Cursor = Cursors.Default;
            Label3.ForeColor = SystemColors.ControlText;
            Label3.Location = new Point(212, 16);
            Label3.Name = "Label3";
            Label3.RightToLeft = RightToLeft.No;
            Label3.Size = new Size(39, 13);
            Label3.TabIndex = 8;
            Label3.Text = "Upper:";
            // 
            // Label2
            // 
            Label2.AutoSize = true;
            Label2.BackColor = SystemColors.Control;
            Label2.Cursor = Cursors.Default;
            Label2.ForeColor = SystemColors.ControlText;
            Label2.Location = new Point(116, 16);
            Label2.Name = "Label2";
            Label2.RightToLeft = RightToLeft.No;
            Label2.Size = new Size(31, 13);
            Label2.TabIndex = 6;
            Label2.Text = "Freq:";
            // 
            // Label1
            // 
            Label1.AutoSize = true;
            Label1.BackColor = SystemColors.Control;
            Label1.Cursor = Cursors.Default;
            Label1.ForeColor = SystemColors.ControlText;
            Label1.Location = new Point(8, 16);
            Label1.Name = "Label1";
            Label1.RightToLeft = RightToLeft.No;
            Label1.Size = new Size(33, 13);
            Label1.TabIndex = 4;
            Label1.Text = "Time:";
            // 
            // cmdClose
            // 
            cmdClose.BackColor = SystemColors.Control;
            cmdClose.Cursor = Cursors.Default;
            cmdClose.ForeColor = SystemColors.ControlText;
            cmdClose.Location = new Point(532, 428);
            cmdClose.Name = "cmdClose";
            cmdClose.RightToLeft = RightToLeft.No;
            cmdClose.Size = new Size(97, 29);
            cmdClose.TabIndex = 1;
            cmdClose.Text = "Close";
            cmdClose.UseVisualStyleBackColor = false;
            // 
            // wbBigChart
            // 
            wbBigChart.Location = new Point(8, 52);
            wbBigChart.Name = "wbBigChart";
            wbBigChart.Size = new Size(621, 369);
            wbBigChart.TabIndex = 0;
            // 
            // FBigChart
            // 
            AutoScaleDimensions = new SizeF(6.0f, 13.0f);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.Control;
            ClientSize = new Size(637, 468);
            Controls.Add(fraStyle);
            Controls.Add(fraSettings);
            Controls.Add(cmdClose);
            Controls.Add(wbBigChart);
            Cursor = Cursors.Default;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            Icon = (Icon)resources.GetObject("$this.Icon");
            Location = new Point(3, 30);
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FBigChart";
            RightToLeft = RightToLeft.No;
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterScreen;
            Text = "BigChart";
            fraStyle.ResumeLayout(false);
            fraStyle.PerformLayout();
            fraSettings.ResumeLayout(false);
            fraSettings.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)xnsMA).EndInit();
            Load += new EventHandler(FBigChart_Load);
            Resize += new EventHandler(FBigChart_Resize);
            ResumeLayout(false);

        }
        #endregion
    }
}
using System.Diagnostics;
using System.Drawing;
using System.Windows.Forms;
using UI;

namespace Blash
{
    internal partial class FTools
    {
        [DebuggerNonUserCode()]
        public FTools() : base()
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
        public ToolTip ToolTip1;
        public Button cmdConverge;
        public ColumnHeader _lvwOutput_ColumnHeader_1;
        public ColumnHeader _lvwOutput_ColumnHeader_2;
        public ColumnHeader _lvwOutput_ColumnHeader_3;
        public ColumnHeader _lvwOutput_ColumnHeader_4;
        public ListViewEx lvwOutput;
        public Button cmdClose;
        public Button cmdCalc;
        public TextBox txtBaseAmt;
        public XFinanceTerm xftWithdraw;
        public XFinanceTerm xftInvest;
        public Label Label3;
        // NOTE: The following procedure is required by the Windows Form Designer
        // It can be modified using the Windows Form Designer.
        // Do not modify it using the code editor.
        [DebuggerStepThrough()]
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            var resources = new System.ComponentModel.ComponentResourceManager(typeof(FTools));
            ToolTip1 = new ToolTip(components);
            cmdConverge = new Button();
            cmdConverge.Click += new EventHandler(cmdConverge_Click);
            lvwOutput = new UI.ListViewEx();
            _lvwOutput_ColumnHeader_1 = new ColumnHeader();
            _lvwOutput_ColumnHeader_2 = new ColumnHeader();
            _lvwOutput_ColumnHeader_3 = new ColumnHeader();
            _lvwOutput_ColumnHeader_4 = new ColumnHeader();
            cmdClose = new Button();
            cmdClose.Click += new EventHandler(cmdClose_Click);
            cmdCalc = new Button();
            cmdCalc.Click += new EventHandler(cmdCalc_Click);
            txtBaseAmt = new TextBox();
            xftWithdraw = new UI.XFinanceTerm();
            xftInvest = new UI.XFinanceTerm();
            Label3 = new Label();
            SuspendLayout();
            // 
            // cmdConverge
            // 
            cmdConverge.BackColor = SystemColors.Control;
            cmdConverge.Cursor = Cursors.Default;
            cmdConverge.ForeColor = SystemColors.ControlText;
            cmdConverge.Location = new Point(104, 348);
            cmdConverge.Name = "cmdConverge";
            cmdConverge.RightToLeft = RightToLeft.No;
            cmdConverge.Size = new Size(69, 29);
            cmdConverge.TabIndex = 3;
            cmdConverge.Text = "Converge";
            cmdConverge.UseVisualStyleBackColor = false;
            // 
            // lvwOutput
            // 
            lvwOutput.BackColor = SystemColors.Window;
            lvwOutput.Columns.AddRange(new ColumnHeader[] { _lvwOutput_ColumnHeader_1, _lvwOutput_ColumnHeader_2, _lvwOutput_ColumnHeader_3, _lvwOutput_ColumnHeader_4 });
            lvwOutput.DefaultSortType = UI.ListViewExSortType.Automatic;
            lvwOutput.ForeColor = SystemColors.WindowText;
            lvwOutput.FullRowSelect = true;
            lvwOutput.GridLines = true;
            lvwOutput.HideSelection = false;
            lvwOutput.LabelEdit = true;
            lvwOutput.LabelWrap = false;
            lvwOutput.Location = new Point(180, 4);
            lvwOutput.Name = "lvwOutput";
            lvwOutput.Size = new Size(309, 329);
            lvwOutput.TabIndex = 1;
            lvwOutput.TooltipStyle = UI.ListViewExTooltipStyle.None;
            lvwOutput.UseCompatibleStateImageBehavior = false;
            lvwOutput.View = View.Details;
            // 
            // _lvwOutput_ColumnHeader_1
            // 
            _lvwOutput_ColumnHeader_1.Text = "Term";
            _lvwOutput_ColumnHeader_1.Width = 65;
            // 
            // _lvwOutput_ColumnHeader_2
            // 
            _lvwOutput_ColumnHeader_2.Text = "Amount";
            _lvwOutput_ColumnHeader_2.TextAlign = HorizontalAlignment.Right;
            _lvwOutput_ColumnHeader_2.Width = 68;
            // 
            // _lvwOutput_ColumnHeader_3
            // 
            _lvwOutput_ColumnHeader_3.Text = "Invest";
            _lvwOutput_ColumnHeader_3.TextAlign = HorizontalAlignment.Right;
            _lvwOutput_ColumnHeader_3.Width = 69;
            // 
            // _lvwOutput_ColumnHeader_4
            // 
            _lvwOutput_ColumnHeader_4.Text = "Gain";
            _lvwOutput_ColumnHeader_4.TextAlign = HorizontalAlignment.Right;
            _lvwOutput_ColumnHeader_4.Width = 79;
            // 
            // cmdClose
            // 
            cmdClose.BackColor = SystemColors.Control;
            cmdClose.Cursor = Cursors.Default;
            cmdClose.ForeColor = SystemColors.ControlText;
            cmdClose.Location = new Point(420, 348);
            cmdClose.Name = "cmdClose";
            cmdClose.RightToLeft = RightToLeft.No;
            cmdClose.Size = new Size(69, 29);
            cmdClose.TabIndex = 4;
            cmdClose.Text = "Close";
            cmdClose.UseVisualStyleBackColor = false;
            // 
            // cmdCalc
            // 
            cmdCalc.BackColor = SystemColors.Control;
            cmdCalc.Cursor = Cursors.Default;
            cmdCalc.ForeColor = SystemColors.ControlText;
            cmdCalc.Location = new Point(16, 348);
            cmdCalc.Name = "cmdCalc";
            cmdCalc.RightToLeft = RightToLeft.No;
            cmdCalc.Size = new Size(69, 29);
            cmdCalc.TabIndex = 2;
            cmdCalc.Text = "Calculate";
            cmdCalc.UseVisualStyleBackColor = false;
            // 
            // txtBaseAmt
            // 
            txtBaseAmt.AcceptsReturn = true;
            txtBaseAmt.BackColor = SystemColors.Window;
            txtBaseAmt.Cursor = Cursors.IBeam;
            txtBaseAmt.ForeColor = SystemColors.WindowText;
            txtBaseAmt.Location = new Point(100, 8);
            txtBaseAmt.MaxLength = 0;
            txtBaseAmt.Name = "txtBaseAmt";
            txtBaseAmt.RightToLeft = RightToLeft.No;
            txtBaseAmt.Size = new Size(61, 20);
            txtBaseAmt.TabIndex = 0;
            txtBaseAmt.Text = "220000";
            txtBaseAmt.TextAlign = HorizontalAlignment.Right;
            // 
            // xftWithdraw
            // 
            xftWithdraw.Amount = new decimal(new int[] { 0, 0, 0, 131072 });
            xftWithdraw.Caption = "";
            xftWithdraw.Location = new Point(8, 192);
            xftWithdraw.Name = "xftWithdraw";
            xftWithdraw.NumSubTerms = 1;
            xftWithdraw.NumTerms = 25;
            xftWithdraw.Rate = 0.12f;
            xftWithdraw.Size = new Size(165, 145);
            xftWithdraw.TabIndex = 6;
            // 
            // xftInvest
            // 
            xftInvest.Amount = new decimal(new int[] { 0, 0, 0, 131072 });
            xftInvest.Caption = "";
            xftInvest.Location = new Point(8, 36);
            xftInvest.Name = "xftInvest";
            xftInvest.NumSubTerms = 1;
            xftInvest.NumTerms = 25;
            xftInvest.Rate = 0.12f;
            xftInvest.Size = new Size(165, 149);
            xftInvest.TabIndex = 7;
            // 
            // Label3
            // 
            Label3.AutoSize = true;
            Label3.BackColor = SystemColors.Control;
            Label3.Cursor = Cursors.Default;
            Label3.ForeColor = SystemColors.ControlText;
            Label3.Location = new Point(16, 12);
            Label3.Name = "Label3";
            Label3.RightToLeft = RightToLeft.No;
            Label3.Size = new Size(73, 13);
            Label3.TabIndex = 5;
            Label3.Text = "Base Amount:";
            // 
            // FTools
            // 
            AutoScaleDimensions = new SizeF(6.0f, 13.0f);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.Control;
            ClientSize = new Size(498, 385);
            Controls.Add(cmdConverge);
            Controls.Add(lvwOutput);
            Controls.Add(cmdClose);
            Controls.Add(cmdCalc);
            Controls.Add(txtBaseAmt);
            Controls.Add(xftWithdraw);
            Controls.Add(xftInvest);
            Controls.Add(Label3);
            Cursor = Cursors.Default;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            Icon = (Icon)resources.GetObject("$this.Icon");
            Location = new Point(3, 22);
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FTools";
            RightToLeft = RightToLeft.No;
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Calculator";
            Load += new EventHandler(FTools_Load);
            ResumeLayout(false);
            PerformLayout();

        }
    }
}
using System.Diagnostics;
using System.Drawing;
using System.Windows.Forms;

namespace UI
{
    [Microsoft.VisualBasic.CompilerServices.DesignerGenerated()]
    public partial class XFinanceTerm
    {
        #region Windows Form Designer generated code 
        [DebuggerNonUserCode()]
        public XFinanceTerm() : base()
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
        internal TextBox txtSubTerms;
        internal TextBox txtTerms;
        internal TextBox txtRate;
        internal TextBox txtAmt;
        internal Label Label7;
        internal Label Label1;
        internal Label Label2;
        internal Label Label4;
        internal GroupBox fraTitle;
        // NOTE: The following procedure is required by the Windows Form Designer
        // It can be modified using the Windows Form Designer.
        // Do not modify it using the code editor.
        [DebuggerStepThrough()]
        private void InitializeComponent()
        {
            var resources = new System.Resources.ResourceManager(typeof(XFinanceTerm));
            components = new System.ComponentModel.Container();
            ToolTip1 = new ToolTip(components);
            fraTitle = new GroupBox();
            txtSubTerms = new TextBox();
            txtTerms = new TextBox();
            txtRate = new TextBox();
            txtAmt = new TextBox();
            Label7 = new Label();
            Label1 = new Label();
            Label2 = new Label();
            Label4 = new Label();
            fraTitle.SuspendLayout();
            SuspendLayout();
            ToolTip1.Active = true;
            ClientSize = new Size(163, 144);
            Location = new Point(0, 0);
            Name = "XFinanceTerm";
            fraTitle.Size = new Size(161, 141);
            fraTitle.Location = new Point(0, 0);
            fraTitle.TabIndex = 4;
            fraTitle.BackColor = SystemColors.Control;
            fraTitle.Enabled = true;
            fraTitle.ForeColor = SystemColors.ControlText;
            fraTitle.RightToLeft = RightToLeft.No;
            fraTitle.Visible = true;
            fraTitle.Name = "fraTitle";
            txtSubTerms.AutoSize = false;
            txtSubTerms.TextAlign = HorizontalAlignment.Right;
            txtSubTerms.Size = new Size(45, 21);
            txtSubTerms.Location = new Point(104, 48);
            txtSubTerms.TabIndex = 1;
            txtSubTerms.Text = "1";
            txtSubTerms.AcceptsReturn = true;
            txtSubTerms.BackColor = SystemColors.Window;
            txtSubTerms.CausesValidation = true;
            txtSubTerms.Enabled = true;
            txtSubTerms.ForeColor = SystemColors.WindowText;
            txtSubTerms.HideSelection = true;
            txtSubTerms.ReadOnly = false;
            txtSubTerms.MaxLength = 0;
            txtSubTerms.Cursor = Cursors.IBeam;
            txtSubTerms.Multiline = false;
            txtSubTerms.RightToLeft = RightToLeft.No;
            txtSubTerms.ScrollBars = ScrollBars.None;
            txtSubTerms.TabStop = true;
            txtSubTerms.Visible = true;
            txtSubTerms.BorderStyle = BorderStyle.Fixed3D;
            txtSubTerms.Name = "txtSubTerms";
            txtTerms.AutoSize = false;
            txtTerms.TextAlign = HorizontalAlignment.Right;
            txtTerms.Size = new Size(45, 21);
            txtTerms.Location = new Point(104, 24);
            txtTerms.TabIndex = 0;
            txtTerms.Text = "25";
            txtTerms.AcceptsReturn = true;
            txtTerms.BackColor = SystemColors.Window;
            txtTerms.CausesValidation = true;
            txtTerms.Enabled = true;
            txtTerms.ForeColor = SystemColors.WindowText;
            txtTerms.HideSelection = true;
            txtTerms.ReadOnly = false;
            txtTerms.MaxLength = 0;
            txtTerms.Cursor = Cursors.IBeam;
            txtTerms.Multiline = false;
            txtTerms.RightToLeft = RightToLeft.No;
            txtTerms.ScrollBars = ScrollBars.None;
            txtTerms.TabStop = true;
            txtTerms.Visible = true;
            txtTerms.BorderStyle = BorderStyle.Fixed3D;
            txtTerms.Name = "txtTerms";
            txtRate.AutoSize = false;
            txtRate.TextAlign = HorizontalAlignment.Right;
            txtRate.Size = new Size(45, 21);
            txtRate.Location = new Point(104, 76);
            txtRate.TabIndex = 2;
            txtRate.Text = "12";
            txtRate.AcceptsReturn = true;
            txtRate.BackColor = SystemColors.Window;
            txtRate.CausesValidation = true;
            txtRate.Enabled = true;
            txtRate.ForeColor = SystemColors.WindowText;
            txtRate.HideSelection = true;
            txtRate.ReadOnly = false;
            txtRate.MaxLength = 0;
            txtRate.Cursor = Cursors.IBeam;
            txtRate.Multiline = false;
            txtRate.RightToLeft = RightToLeft.No;
            txtRate.ScrollBars = ScrollBars.None;
            txtRate.TabStop = true;
            txtRate.Visible = true;
            txtRate.BorderStyle = BorderStyle.Fixed3D;
            txtRate.Name = "txtRate";
            txtAmt.AutoSize = false;
            txtAmt.TextAlign = HorizontalAlignment.Right;
            txtAmt.Size = new Size(45, 21);
            txtAmt.Location = new Point(104, 104);
            txtAmt.TabIndex = 3;
            txtAmt.Text = "0";
            txtAmt.AcceptsReturn = true;
            txtAmt.BackColor = SystemColors.Window;
            txtAmt.CausesValidation = true;
            txtAmt.Enabled = true;
            txtAmt.ForeColor = SystemColors.WindowText;
            txtAmt.HideSelection = true;
            txtAmt.ReadOnly = false;
            txtAmt.MaxLength = 0;
            txtAmt.Cursor = Cursors.IBeam;
            txtAmt.Multiline = false;
            txtAmt.RightToLeft = RightToLeft.No;
            txtAmt.ScrollBars = ScrollBars.None;
            txtAmt.TabStop = true;
            txtAmt.Visible = true;
            txtAmt.BorderStyle = BorderStyle.Fixed3D;
            txtAmt.Name = "txtAmt";
            Label7.TextAlign = ContentAlignment.TopRight;
            Label7.Text = "Terms in Year:";
            Label7.Size = new Size(68, 13);
            Label7.Location = new Point(14, 52);
            Label7.TabIndex = 8;
            Label7.BackColor = SystemColors.Control;
            Label7.Enabled = true;
            Label7.ForeColor = SystemColors.ControlText;
            Label7.Cursor = Cursors.Default;
            Label7.RightToLeft = RightToLeft.No;
            Label7.UseMnemonic = true;
            Label7.Visible = true;
            Label7.AutoSize = true;
            Label7.BorderStyle = BorderStyle.None;
            Label7.Name = "Label7";
            Label1.TextAlign = ContentAlignment.TopRight;
            Label1.Text = "Num of Years:";
            Label1.Size = new Size(67, 13);
            Label1.Location = new Point(15, 28);
            Label1.TabIndex = 7;
            Label1.BackColor = SystemColors.Control;
            Label1.Enabled = true;
            Label1.ForeColor = SystemColors.ControlText;
            Label1.Cursor = Cursors.Default;
            Label1.RightToLeft = RightToLeft.No;
            Label1.UseMnemonic = true;
            Label1.Visible = true;
            Label1.AutoSize = true;
            Label1.BorderStyle = BorderStyle.None;
            Label1.Name = "Label1";
            Label2.TextAlign = ContentAlignment.TopRight;
            Label2.Text = "Yearly Rate (%):";
            Label2.Size = new Size(75, 13);
            Label2.Location = new Point(7, 80);
            Label2.TabIndex = 6;
            Label2.BackColor = SystemColors.Control;
            Label2.Enabled = true;
            Label2.ForeColor = SystemColors.ControlText;
            Label2.Cursor = Cursors.Default;
            Label2.RightToLeft = RightToLeft.No;
            Label2.UseMnemonic = true;
            Label2.Visible = true;
            Label2.AutoSize = true;
            Label2.BorderStyle = BorderStyle.None;
            Label2.Name = "Label2";
            Label4.TextAlign = ContentAlignment.TopRight;
            Label4.Text = "Term Invest ($):";
            Label4.Size = new Size(74, 13);
            Label4.Location = new Point(8, 108);
            Label4.TabIndex = 5;
            Label4.BackColor = SystemColors.Control;
            Label4.Enabled = true;
            Label4.ForeColor = SystemColors.ControlText;
            Label4.Cursor = Cursors.Default;
            Label4.RightToLeft = RightToLeft.No;
            Label4.UseMnemonic = true;
            Label4.Visible = true;
            Label4.AutoSize = true;
            Label4.BorderStyle = BorderStyle.None;
            Label4.Name = "Label4";
            Controls.Add(fraTitle);
            fraTitle.Controls.Add(txtSubTerms);
            fraTitle.Controls.Add(txtTerms);
            fraTitle.Controls.Add(txtRate);
            fraTitle.Controls.Add(txtAmt);
            fraTitle.Controls.Add(Label7);
            fraTitle.Controls.Add(Label1);
            fraTitle.Controls.Add(Label2);
            fraTitle.Controls.Add(Label4);
            fraTitle.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }
        #endregion
    }
}
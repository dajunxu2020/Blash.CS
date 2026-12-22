using System;
using System.Diagnostics;
using System.Drawing;
using System.Windows.Forms;

namespace UI
{
    [Microsoft.VisualBasic.CompilerServices.DesignerGenerated()]
    public partial class XNumRange
    {
        #region Windows Form Designer generated code 
        [DebuggerNonUserCode()]
        public XNumRange() : base()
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
        internal CheckBox chkMax;
        internal NumericUpDown xnsMin;
        internal CheckBox chkMin;
        internal NumericUpDown xnsMax;
        internal GroupBox fraNumRange;
        // NOTE: The following procedure is required by the Windows Form Designer
        // It can be modified using the Windows Form Designer.
        // Do not modify it using the code editor.
        [DebuggerStepThrough()]
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            ToolTip1 = new ToolTip(components);
            fraNumRange = new GroupBox();
            chkMax = new CheckBox();
            chkMax.CheckStateChanged += new EventHandler(chkMax_CheckStateChanged);
            xnsMin = new NumericUpDown();
            xnsMin.ValueChanged += new EventHandler(xnsMin_ValueChanged);
            chkMin = new CheckBox();
            chkMin.CheckStateChanged += new EventHandler(chkMin_CheckStateChanged);
            xnsMax = new NumericUpDown();
            xnsMax.ValueChanged += new EventHandler(xnsMax_ValueChanged);
            fraNumRange.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)xnsMin).BeginInit();
            ((System.ComponentModel.ISupportInitialize)xnsMax).BeginInit();
            SuspendLayout();
            // 
            // fraNumRange
            // 
            fraNumRange.BackColor = SystemColors.Control;
            fraNumRange.Controls.Add(chkMax);
            fraNumRange.Controls.Add(xnsMin);
            fraNumRange.Controls.Add(chkMin);
            fraNumRange.Controls.Add(xnsMax);
            fraNumRange.ForeColor = SystemColors.ControlText;
            fraNumRange.Location = new Point(8, 8);
            fraNumRange.Name = "fraNumRange";
            fraNumRange.RightToLeft = RightToLeft.No;
            fraNumRange.Size = new Size(279, 49);
            fraNumRange.TabIndex = 0;
            fraNumRange.TabStop = false;
            fraNumRange.Text = "Title";
            // 
            // chkMax
            // 
            chkMax.AutoSize = true;
            chkMax.BackColor = SystemColors.Control;
            chkMax.Checked = true;
            chkMax.CheckState = CheckState.Checked;
            chkMax.Cursor = Cursors.Default;
            chkMax.ForeColor = SystemColors.ControlText;
            chkMax.Location = new Point(145, 19);
            chkMax.Name = "chkMax";
            chkMax.RightToLeft = RightToLeft.No;
            chkMax.Size = new Size(46, 17);
            chkMax.TabIndex = 3;
            chkMax.Text = "Max";
            chkMax.UseVisualStyleBackColor = false;
            // 
            // xnsMin
            // 
            xnsMin.Location = new Point(57, 18);
            xnsMin.Name = "xnsMin";
            xnsMin.Size = new Size(66, 20);
            xnsMin.TabIndex = 2;
            // 
            // chkMin
            // 
            chkMin.AutoSize = true;
            chkMin.BackColor = SystemColors.Control;
            chkMin.Checked = true;
            chkMin.CheckState = CheckState.Checked;
            chkMin.Cursor = Cursors.Default;
            chkMin.ForeColor = SystemColors.ControlText;
            chkMin.Location = new Point(8, 19);
            chkMin.Name = "chkMin";
            chkMin.RightToLeft = RightToLeft.No;
            chkMin.Size = new Size(43, 17);
            chkMin.TabIndex = 1;
            chkMin.Text = "Min";
            chkMin.UseVisualStyleBackColor = false;
            // 
            // xnsMax
            // 
            xnsMax.Location = new Point(197, 16);
            xnsMax.Name = "xnsMax";
            xnsMax.Size = new Size(68, 20);
            xnsMax.TabIndex = 4;
            // 
            // XNumRange
            // 
            Controls.Add(fraNumRange);
            Name = "XNumRange";
            Size = new Size(297, 70);
            fraNumRange.ResumeLayout(false);
            fraNumRange.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)xnsMin).EndInit();
            ((System.ComponentModel.ISupportInitialize)xnsMax).EndInit();
            Resize += new EventHandler(XNumRange_Resize);
            ResumeLayout(false);

        }
        #endregion
    }
}
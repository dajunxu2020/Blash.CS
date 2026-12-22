using System;
using System.Diagnostics;
using System.Drawing;
using System.Windows.Forms;

namespace UI
{
    [Microsoft.VisualBasic.CompilerServices.DesignerGenerated()]
    public partial class XDateRange
    {
        #region Windows Form Designer generated code 
        [DebuggerNonUserCode()]
        public XDateRange() : base()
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
        public ToolTip ToolTip1;
        internal CheckBox chkEndDate;
        internal CheckBox chkBegDate;
        internal DateTimePicker dtpDate2;
        internal DateTimePicker dtpDate1;
        internal GroupBox fraTitle;
        // NOTE: The following procedure is required by the Windows Form Designer
        // It can be modified using the Windows Form Designer.
        // Do not modify it using the code editor.
        [DebuggerStepThrough()]
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            ToolTip1 = new ToolTip(components);
            fraTitle = new GroupBox();
            chkEndDate = new CheckBox();
            chkBegDate = new CheckBox();
            dtpDate2 = new DateTimePicker();
            dtpDate2.ValueChanged += new EventHandler(dtpDate2_ValueChanged);
            dtpDate1 = new DateTimePicker();
            dtpDate1.ValueChanged += new EventHandler(dtpDate1_ValueChanged);
            fraTitle.SuspendLayout();
            SuspendLayout();
            // 
            // fraTitle
            // 
            fraTitle.BackColor = SystemColors.Control;
            fraTitle.Controls.Add(chkEndDate);
            fraTitle.Controls.Add(chkBegDate);
            fraTitle.Controls.Add(dtpDate2);
            fraTitle.Controls.Add(dtpDate1);
            fraTitle.ForeColor = SystemColors.ControlText;
            fraTitle.Location = new Point(0, 0);
            fraTitle.Name = "fraTitle";
            fraTitle.RightToLeft = RightToLeft.No;
            fraTitle.Size = new Size(191, 72);
            fraTitle.TabIndex = 0;
            fraTitle.TabStop = false;
            fraTitle.Text = "Select Date";
            // 
            // chkEndDate
            // 
            chkEndDate.BackColor = SystemColors.Control;
            chkEndDate.Checked = true;
            chkEndDate.CheckState = CheckState.Checked;
            chkEndDate.Cursor = Cursors.Default;
            chkEndDate.ForeColor = SystemColors.ControlText;
            chkEndDate.Location = new Point(12, 43);
            chkEndDate.Name = "chkEndDate";
            chkEndDate.RightToLeft = RightToLeft.No;
            chkEndDate.Size = new Size(65, 19);
            chkEndDate.TabIndex = 2;
            chkEndDate.Text = "End Date";
            chkEndDate.UseVisualStyleBackColor = false;
            // 
            // chkBegDate
            // 
            chkBegDate.BackColor = SystemColors.Control;
            chkBegDate.Checked = true;
            chkBegDate.CheckState = CheckState.Checked;
            chkBegDate.Cursor = Cursors.Default;
            chkBegDate.ForeColor = SystemColors.ControlText;
            chkBegDate.Location = new Point(12, 20);
            chkBegDate.Name = "chkBegDate";
            chkBegDate.RightToLeft = RightToLeft.No;
            chkBegDate.Size = new Size(69, 18);
            chkBegDate.TabIndex = 1;
            chkBegDate.Text = "Start Date";
            chkBegDate.UseVisualStyleBackColor = false;
            // 
            // dtpDate2
            // 
            dtpDate2.CustomFormat = "MM/dd/yyyy";
            dtpDate2.Format = DateTimePickerFormat.Custom;
            dtpDate2.Location = new Point(88, 43);
            dtpDate2.Name = "dtpDate2";
            dtpDate2.Size = new Size(89, 20);
            dtpDate2.TabIndex = 3;
            // 
            // dtpDate1
            // 
            dtpDate1.CustomFormat = "MM/dd/yyyy";
            dtpDate1.Format = DateTimePickerFormat.Custom;
            dtpDate1.Location = new Point(88, 16);
            dtpDate1.Name = "dtpDate1";
            dtpDate1.Size = new Size(89, 20);
            dtpDate1.TabIndex = 4;
            // 
            // XDateRange
            // 
            Controls.Add(fraTitle);
            Name = "XDateRange";
            Size = new Size(191, 72);
            fraTitle.ResumeLayout(false);
            Resize += new EventHandler(XDateRange_Resize);
            ResumeLayout(false);

        }
        #endregion
    }
}
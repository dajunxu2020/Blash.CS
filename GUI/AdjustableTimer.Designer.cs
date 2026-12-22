using System;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using DBExt;
using Stock;
using UI;
using Winsock;

namespace Blash
{
    [Microsoft.VisualBasic.CompilerServices.DesignerGenerated()]
    public partial class AdjustableTimer : UserControl
    {

        // UserControl overrides dispose to clean up the component list.
        [DebuggerNonUserCode()]
        protected override void Dispose(bool disposing)
        {
            try
            {
                if (disposing && components is not null)
                {
                    components.Dispose();
                }
            }
            finally
            {
                base.Dispose(disposing);
            }
        }

        // Required by the Windows Form Designer
        private System.ComponentModel.IContainer components;

        // NOTE: The following procedure is required by the Windows Form Designer
        // It can be modified using the Windows Form Designer.  
        // Do not modify it using the code editor.
        [DebuggerStepThrough()]
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            _chkAuto = new CheckBox();
            _chkAuto.CheckStateChanged += new EventHandler(chkAuto_CheckStateChanged);
            tmrAdjust = new System.Windows.Forms.Timer(components);
            tmrAdjust.Tick += new EventHandler(tmrAdjust_Tick);
            cboIntervals = new ComboBox();
            cboIntervals.SelectedIndexChanged += new EventHandler(cboIntervals_SelectedIndexChanged);
            cboIntervals.TextChanged += new EventHandler(cboIntervals_TextChanged);
            SuspendLayout();
            // 
            // chkAuto
            // 
            _chkAuto.AutoSize = true;
            _chkAuto.BackColor = SystemColors.Control;
            _chkAuto.Cursor = Cursors.Default;
            _chkAuto.ForeColor = SystemColors.ControlText;
            _chkAuto.Location = new Point(3, 5);
            _chkAuto.Name = "_chkAuto";
            _chkAuto.RightToLeft = RightToLeft.No;
            _chkAuto.Size = new Size(52, 17);
            _chkAuto.TabIndex = 9;
            _chkAuto.Text = "Timer";
            _chkAuto.UseVisualStyleBackColor = false;
            // 
            // tmrAdjust
            // 
            // 
            // cboIntervals
            // 
            cboIntervals.FormattingEnabled = true;
            cboIntervals.Location = new Point(54, 3);
            cboIntervals.Name = "cboIntervals";
            cboIntervals.Size = new Size(46, 21);
            cboIntervals.TabIndex = 10;
            // 
            // AdjustableTimer
            // 
            AutoScaleDimensions = new SizeF(6.0f, 13.0f);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(cboIntervals);
            Controls.Add(_chkAuto);
            Name = "AdjustableTimer";
            Size = new Size(105, 28);
            Resize += new EventHandler(AdjustableTimer_Resize);
            ResumeLayout(false);
            PerformLayout();

        }
        private CheckBox _chkAuto;

        [System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)]
        public virtual CheckBox chkAuto
        {
            [MethodImpl(MethodImplOptions.Synchronized)]
            get
            {
                return _chkAuto;
            }

            [MethodImpl(MethodImplOptions.Synchronized)]
            set
            {
                if (_chkAuto != null)
                {
                    _chkAuto.CheckStateChanged -= chkAuto_CheckStateChanged;
                }

                _chkAuto = value;
                if (_chkAuto != null)
                {
                    _chkAuto.CheckStateChanged += chkAuto_CheckStateChanged;
                }
            }
        }
        internal System.Windows.Forms.Timer tmrAdjust;
        internal ComboBox cboIntervals;

    }
}
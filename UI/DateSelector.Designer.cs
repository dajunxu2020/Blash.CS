using System;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;

namespace UI
{
    [Microsoft.VisualBasic.CompilerServices.DesignerGenerated()]
    public partial class DateSelector : UserControl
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
            udDate = new NumericUpDown();
            udDate.ValueChanged += new EventHandler(udDate_ValueChanged);
            _dtpDate = new DateTimePicker();
            _dtpDate.ValueChanged += new EventHandler(dtpDate_ValueChanged);
            ((System.ComponentModel.ISupportInitialize)udDate).BeginInit();
            SuspendLayout();
            // 
            // udDate
            // 
            udDate.Location = new Point(86, 1);
            udDate.Name = "udDate";
            udDate.Size = new Size(20, 20);
            udDate.TabIndex = 33;
            // 
            // dtpDate
            // 
            _dtpDate.CustomFormat = "MM/dd/yyyy";
            _dtpDate.Format = DateTimePickerFormat.Custom;
            _dtpDate.Location = new Point(0, 1);
            _dtpDate.Name = "_dtpDate";
            _dtpDate.Size = new Size(85, 20);
            _dtpDate.TabIndex = 32;
            _dtpDate.Value = new DateTime(2008, 12, 1, 0, 0, 0, 0);
            // 
            // DateSelector
            // 
            AutoScaleDimensions = new SizeF(6.0f, 13.0f);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(udDate);
            Controls.Add(_dtpDate);
            Name = "DateSelector";
            Size = new Size(106, 23);
            ((System.ComponentModel.ISupportInitialize)udDate).EndInit();
            ResumeLayout(false);

        }
        internal NumericUpDown udDate;
        private DateTimePicker _dtpDate;

        public virtual DateTimePicker dtpDate
        {
            [MethodImpl(MethodImplOptions.Synchronized)]
            get
            {
                return _dtpDate;
            }

            [MethodImpl(MethodImplOptions.Synchronized)]
            set
            {
                if (_dtpDate != null)
                {
                    _dtpDate.ValueChanged -= dtpDate_ValueChanged;
                }

                _dtpDate = value;
                if (_dtpDate != null)
                {
                    _dtpDate.ValueChanged += dtpDate_ValueChanged;
                }
            }
        }

    }
}
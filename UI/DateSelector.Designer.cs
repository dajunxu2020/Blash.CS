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
            _dtpDate = new DateTimePicker();
            ((System.ComponentModel.ISupportInitialize)udDate).BeginInit();
            SuspendLayout();
            // 
            // udDate
            // 
            udDate.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            udDate.Location = new Point(100, 1);
            udDate.Margin = new Padding(4, 3, 4, 3);
            udDate.Name = "udDate";
            udDate.Size = new Size(34, 23);
            udDate.TabIndex = 33;
            udDate.TextAlign = HorizontalAlignment.Center;
            udDate.ValueChanged += udDate_ValueChanged;
            // 
            // _dtpDate
            // 
            _dtpDate.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            _dtpDate.CustomFormat = "MM/dd/yyyy";
            _dtpDate.Format = DateTimePickerFormat.Custom;
            _dtpDate.Location = new Point(0, 1);
            _dtpDate.Margin = new Padding(4, 3, 4, 3);
            _dtpDate.Name = "_dtpDate";
            _dtpDate.Size = new Size(98, 23);
            _dtpDate.TabIndex = 32;
            _dtpDate.Value = new DateTime(2008, 12, 1, 0, 0, 0, 0);
            _dtpDate.ValueChanged += dtpDate_ValueChanged;
            // 
            // DateSelector
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(udDate);
            Controls.Add(_dtpDate);
            Margin = new Padding(4, 3, 4, 3);
            Name = "DateSelector";
            Size = new Size(139, 27);
            ((System.ComponentModel.ISupportInitialize)udDate).EndInit();
            ResumeLayout(false);

        }
        internal NumericUpDown udDate;
        private DateTimePicker _dtpDate;

        [System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)]
        [System.ComponentModel.Browsable(false)]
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
using System.Diagnostics;
using System.Drawing;
using System.Windows.Forms;
using UI;

namespace Blash
{
    public partial class FShutdown : Form
    {

        // Form overrides dispose to clean up the component list.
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
            Label1 = new Label();
            lblCountdown = new Label();
            cmdCancel = new Button();
            cmdCancel.Click += new EventHandler(cmdCancel_Click);
            cmdSet = new Button();
            cmdSet.Click += new EventHandler(cmdSet_Click);
            cboDelays = new ComboBox();
            Label2 = new Label();
            Label3 = new Label();
            tmrCountDown = new System.Windows.Forms.Timer(components);
            tmrCountDown.Tick += new EventHandler(tmrCountDown_Tick);
            SuspendLayout();
            // 
            // Label1
            // 
            Label1.AutoSize = true;
            Label1.Font = new Font("Microsoft Sans Serif", 12.0f, FontStyle.Bold, GraphicsUnit.Point, 0);
            Label1.ForeColor = Color.Red;
            Label1.Location = new Point(52, 21);
            Label1.Name = "Label1";
            Label1.Size = new Size(249, 20);
            Label1.TabIndex = 0;
            Label1.Text = "The computer will shutdown in";
            // 
            // lblCountdown
            // 
            lblCountdown.Font = new Font("Microsoft Sans Serif", 15.75f, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblCountdown.ForeColor = Color.Blue;
            lblCountdown.Location = new Point(89, 66);
            lblCountdown.Name = "lblCountdown";
            lblCountdown.Size = new Size(174, 25);
            lblCountdown.TabIndex = 1;
            lblCountdown.Text = "#:#";
            lblCountdown.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // cmdCancel
            // 
            cmdCancel.Font = new Font("Microsoft Sans Serif", 8.25f, FontStyle.Bold, GraphicsUnit.Point, 0);
            cmdCancel.Location = new Point(112, 181);
            cmdCancel.Name = "cmdCancel";
            cmdCancel.Size = new Size(140, 28);
            cmdCancel.TabIndex = 2;
            cmdCancel.Text = "Cancel Shutdown";
            cmdCancel.UseVisualStyleBackColor = true;
            // 
            // cmdSet
            // 
            cmdSet.FlatStyle = FlatStyle.Flat;
            cmdSet.Font = new Font("Microsoft Sans Serif", 8.25f, FontStyle.Bold, GraphicsUnit.Point, 0);
            cmdSet.ForeColor = Color.OrangeRed;
            cmdSet.Location = new Point(241, 122);
            cmdSet.Name = "cmdSet";
            cmdSet.Size = new Size(60, 25);
            cmdSet.TabIndex = 4;
            cmdSet.Text = "Set";
            cmdSet.UseVisualStyleBackColor = true;
            // 
            // cboDelays
            // 
            cboDelays.FlatStyle = FlatStyle.Flat;
            cboDelays.Font = new Font("Microsoft Sans Serif", 8.25f, FontStyle.Bold, GraphicsUnit.Point, 0);
            cboDelays.ForeColor = Color.OrangeRed;
            cboDelays.FormattingEnabled = true;
            cboDelays.Location = new Point(150, 125);
            cboDelays.Name = "cboDelays";
            cboDelays.Size = new Size(47, 21);
            cboDelays.TabIndex = 5;
            // 
            // Label2
            // 
            Label2.AutoSize = true;
            Label2.Font = new Font("Microsoft Sans Serif", 8.25f, FontStyle.Bold, GraphicsUnit.Point, 0);
            Label2.ForeColor = Color.BlueViolet;
            Label2.Location = new Point(69, 128);
            Label2.Name = "Label2";
            Label2.Size = new Size(68, 13);
            Label2.TabIndex = 6;
            Label2.Text = "Snooze for";
            // 
            // Label3
            // 
            Label3.AutoSize = true;
            Label3.Font = new Font("Microsoft Sans Serif", 8.25f, FontStyle.Bold, GraphicsUnit.Point, 0);
            Label3.ForeColor = Color.BlueViolet;
            Label3.Location = new Point(205, 128);
            Label3.Name = "Label3";
            Label3.Size = new Size(32, 13);
            Label3.TabIndex = 7;
            Label3.Text = "mins";
            // 
            // tmrCountDown
            // 
            tmrCountDown.Interval = 1000;
            // 
            // FShutdown
            // 
            AcceptButton = cmdCancel;
            AutoScaleDimensions = new SizeF(6.0f, 13.0f);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(357, 242);
            ControlBox = false;
            Controls.Add(Label3);
            Controls.Add(Label2);
            Controls.Add(cboDelays);
            Controls.Add(cmdSet);
            Controls.Add(cmdCancel);
            Controls.Add(lblCountdown);
            Controls.Add(Label1);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Name = "FShutdown";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Shutdown";
            TopMost = true;
            Load += new EventHandler(FShutdown_Load);
            ResumeLayout(false);
            PerformLayout();

        }
        internal Label Label1;
        internal Label lblCountdown;
        internal Button cmdCancel;
        internal Button cmdSet;
        internal ComboBox cboDelays;
        internal Label Label2;
        internal Label Label3;
        internal System.Windows.Forms.Timer tmrCountDown;
    }
}
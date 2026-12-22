using System.Diagnostics;
using System.Drawing;
using System.Windows.Forms;

namespace Blash
{
    internal partial class FProgressDialog : Form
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
            lvwLog = new ListView();
            colLog1 = new ColumnHeader();
            colLog2 = new ColumnHeader();
            pnlStatus = new Panel();
            lblEnd = new Label();
            Label6 = new Label();
            lblBeg = new Label();
            cmdCancel = new Button();
            cmdCancel.Click += new EventHandler(cmdCancel_Click);
            Label4 = new Label();
            cmdOk = new Button();
            cmdOk.Click += new EventHandler(cmdOk_Click);
            lblTimeLeft = new Label();
            Label1 = new Label();
            Label2 = new Label();
            lblElapse = new Label();
            pnlProgress = new Panel();
            lblCounter = new Label();
            pbrProgress = new ProgressBar();
            lblPercent = new Label();
            lblMsg = new Label();
            tmrClock = new System.Windows.Forms.Timer(components);
            tmrClock.Tick += new EventHandler(tmrClock_Tick);
            pnlProgress1 = new Panel();
            lblCounter1 = new Label();
            pbrProgress1 = new ProgressBar();
            lblPercent1 = new Label();
            lblMsg1 = new Label();
            pnlProgress2 = new Panel();
            lblCounter2 = new Label();
            pbrProgress2 = new ProgressBar();
            lblPercent2 = new Label();
            lblMsg2 = new Label();
            pnlStatus.SuspendLayout();
            pnlProgress.SuspendLayout();
            pnlProgress1.SuspendLayout();
            pnlProgress2.SuspendLayout();
            SuspendLayout();
            // 
            // lvwLog
            // 
            lvwLog.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            lvwLog.Columns.AddRange(new ColumnHeader[] { colLog1, colLog2 });
            lvwLog.FullRowSelect = true;
            lvwLog.Location = new Point(12, 135);
            lvwLog.Name = "lvwLog";
            lvwLog.Size = new Size(579, 179);
            lvwLog.TabIndex = 1;
            lvwLog.UseCompatibleStateImageBehavior = false;
            lvwLog.View = View.Details;
            // 
            // colLog1
            // 
            colLog1.Text = "Time";
            colLog1.Width = 70;
            // 
            // colLog2
            // 
            colLog2.Text = "Message";
            colLog2.Width = 480;
            // 
            // pnlStatus
            // 
            pnlStatus.BorderStyle = BorderStyle.FixedSingle;
            pnlStatus.Controls.Add(lblEnd);
            pnlStatus.Controls.Add(Label6);
            pnlStatus.Controls.Add(lblBeg);
            pnlStatus.Controls.Add(cmdCancel);
            pnlStatus.Controls.Add(Label4);
            pnlStatus.Controls.Add(cmdOk);
            pnlStatus.Controls.Add(lblTimeLeft);
            pnlStatus.Controls.Add(Label1);
            pnlStatus.Controls.Add(Label2);
            pnlStatus.Controls.Add(lblElapse);
            pnlStatus.Location = new Point(12, 77);
            pnlStatus.Name = "pnlStatus";
            pnlStatus.Size = new Size(580, 52);
            pnlStatus.TabIndex = 2;
            // 
            // lblEnd
            // 
            lblEnd.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            lblEnd.BackColor = SystemColors.Control;
            lblEnd.Cursor = Cursors.Default;
            lblEnd.Font = new Font("Microsoft Sans Serif", 8.25f, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblEnd.ForeColor = SystemColors.ControlText;
            lblEnd.Location = new Point(415, 20);
            lblEnd.Name = "lblEnd";
            lblEnd.RightToLeft = RightToLeft.No;
            lblEnd.Size = new Size(57, 13);
            lblEnd.TabIndex = 23;
            lblEnd.Text = "00:00:00";
            // 
            // Label6
            // 
            Label6.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            Label6.AutoSize = true;
            Label6.BackColor = SystemColors.Control;
            Label6.Cursor = Cursors.Default;
            Label6.ForeColor = SystemColors.ControlText;
            Label6.Location = new Point(390, 20);
            Label6.Name = "Label6";
            Label6.RightToLeft = RightToLeft.No;
            Label6.Size = new Size(29, 13);
            Label6.TabIndex = 22;
            Label6.Text = "End:";
            // 
            // lblBeg
            // 
            lblBeg.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            lblBeg.BackColor = SystemColors.Control;
            lblBeg.Cursor = Cursors.Default;
            lblBeg.Font = new Font("Microsoft Sans Serif", 8.25f, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblBeg.ForeColor = SystemColors.ControlText;
            lblBeg.Location = new Point(327, 20);
            lblBeg.Name = "lblBeg";
            lblBeg.RightToLeft = RightToLeft.No;
            lblBeg.Size = new Size(57, 13);
            lblBeg.TabIndex = 21;
            lblBeg.Text = "00:00:00";
            // 
            // cmdCancel
            // 
            cmdCancel.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            cmdCancel.BackColor = SystemColors.Control;
            cmdCancel.Cursor = Cursors.Default;
            cmdCancel.ForeColor = SystemColors.ControlText;
            cmdCancel.Location = new Point(494, 1);
            cmdCancel.Name = "cmdCancel";
            cmdCancel.RightToLeft = RightToLeft.No;
            cmdCancel.Size = new Size(72, 22);
            cmdCancel.TabIndex = 17;
            cmdCancel.Text = "Cancel";
            cmdCancel.UseVisualStyleBackColor = false;
            // 
            // Label4
            // 
            Label4.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            Label4.AutoSize = true;
            Label4.BackColor = SystemColors.Control;
            Label4.Cursor = Cursors.Default;
            Label4.ForeColor = SystemColors.ControlText;
            Label4.Location = new Point(288, 20);
            Label4.Name = "Label4";
            Label4.RightToLeft = RightToLeft.No;
            Label4.Size = new Size(37, 13);
            Label4.TabIndex = 20;
            Label4.Text = "Begin:";
            // 
            // cmdOk
            // 
            cmdOk.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            cmdOk.BackColor = SystemColors.Control;
            cmdOk.Cursor = Cursors.Default;
            cmdOk.ForeColor = SystemColors.ControlText;
            cmdOk.Location = new Point(494, 15);
            cmdOk.Name = "cmdOk";
            cmdOk.RightToLeft = RightToLeft.No;
            cmdOk.Size = new Size(72, 22);
            cmdOk.TabIndex = 16;
            cmdOk.Text = "OK";
            cmdOk.UseVisualStyleBackColor = false;
            // 
            // lblTimeLeft
            // 
            lblTimeLeft.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            lblTimeLeft.BackColor = SystemColors.Control;
            lblTimeLeft.Cursor = Cursors.Default;
            lblTimeLeft.Font = new Font("Microsoft Sans Serif", 8.25f, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTimeLeft.ForeColor = SystemColors.ControlText;
            lblTimeLeft.Location = new Point(212, 20);
            lblTimeLeft.Name = "lblTimeLeft";
            lblTimeLeft.RightToLeft = RightToLeft.No;
            lblTimeLeft.Size = new Size(58, 13);
            lblTimeLeft.TabIndex = 19;
            lblTimeLeft.Text = "00:00:00";
            // 
            // Label1
            // 
            Label1.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            Label1.AutoSize = true;
            Label1.BackColor = SystemColors.Control;
            Label1.Cursor = Cursors.Default;
            Label1.ForeColor = SystemColors.ControlText;
            Label1.Location = new Point(156, 20);
            Label1.Name = "Label1";
            Label1.RightToLeft = RightToLeft.No;
            Label1.Size = new Size(54, 13);
            Label1.TabIndex = 18;
            Label1.Text = "Time Left:";
            // 
            // Label2
            // 
            Label2.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            Label2.AutoSize = true;
            Label2.BackColor = SystemColors.Control;
            Label2.Cursor = Cursors.Default;
            Label2.ForeColor = SystemColors.ControlText;
            Label2.Location = new Point(12, 20);
            Label2.Name = "Label2";
            Label2.RightToLeft = RightToLeft.No;
            Label2.Size = new Size(74, 13);
            Label2.TabIndex = 15;
            Label2.Text = "Time Elapsed:";
            // 
            // lblElapse
            // 
            lblElapse.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            lblElapse.BackColor = SystemColors.Control;
            lblElapse.Cursor = Cursors.Default;
            lblElapse.Font = new Font("Microsoft Sans Serif", 8.25f, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblElapse.ForeColor = SystemColors.ControlText;
            lblElapse.Location = new Point(88, 20);
            lblElapse.Name = "lblElapse";
            lblElapse.RightToLeft = RightToLeft.No;
            lblElapse.Size = new Size(62, 13);
            lblElapse.TabIndex = 14;
            lblElapse.Text = "00:00:00";
            // 
            // pnlProgress
            // 
            pnlProgress.Controls.Add(lblCounter);
            pnlProgress.Controls.Add(pbrProgress);
            pnlProgress.Controls.Add(lblPercent);
            pnlProgress.Controls.Add(lblMsg);
            pnlProgress.Location = new Point(12, 3);
            pnlProgress.Name = "pnlProgress";
            pnlProgress.Size = new Size(580, 71);
            pnlProgress.TabIndex = 3;
            // 
            // lblCounter
            // 
            lblCounter.BackColor = Color.FromArgb(192, 192, 0);
            lblCounter.Cursor = Cursors.Default;
            lblCounter.Font = new Font("Microsoft Sans Serif", 9.0f, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblCounter.ForeColor = Color.White;
            lblCounter.Location = new Point(494, 36);
            lblCounter.Name = "lblCounter";
            lblCounter.RightToLeft = RightToLeft.No;
            lblCounter.Size = new Size(75, 21);
            lblCounter.TabIndex = 13;
            lblCounter.Text = "#/#";
            lblCounter.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // pbrProgress
            // 
            pbrProgress.Location = new Point(12, 36);
            pbrProgress.Name = "pbrProgress";
            pbrProgress.Size = new Size(420, 20);
            pbrProgress.Step = 1;
            pbrProgress.Style = ProgressBarStyle.Continuous;
            pbrProgress.TabIndex = 10;
            // 
            // lblPercent
            // 
            lblPercent.BackColor = SystemColors.Control;
            lblPercent.Cursor = Cursors.Default;
            lblPercent.Font = new Font("Microsoft Sans Serif", 9.0f, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblPercent.ForeColor = Color.FromArgb(0, 0, 64);
            lblPercent.Location = new Point(437, 40);
            lblPercent.Name = "lblPercent";
            lblPercent.RightToLeft = RightToLeft.No;
            lblPercent.Size = new Size(42, 15);
            lblPercent.TabIndex = 12;
            lblPercent.Text = "0%";
            lblPercent.TextAlign = ContentAlignment.TopCenter;
            // 
            // lblMsg
            // 
            lblMsg.BackColor = Color.Transparent;
            lblMsg.Cursor = Cursors.Default;
            lblMsg.Font = new Font("Microsoft Sans Serif", 9.0f, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblMsg.ForeColor = Color.MediumBlue;
            lblMsg.Location = new Point(12, 12);
            lblMsg.Name = "lblMsg";
            lblMsg.RightToLeft = RightToLeft.No;
            lblMsg.Size = new Size(420, 20);
            lblMsg.TabIndex = 11;
            lblMsg.Text = "Task Level 1...";
            // 
            // tmrClock
            // 
            // 
            // pnlProgress1
            // 
            pnlProgress1.Controls.Add(lblCounter1);
            pnlProgress1.Controls.Add(pbrProgress1);
            pnlProgress1.Controls.Add(lblPercent1);
            pnlProgress1.Controls.Add(lblMsg1);
            pnlProgress1.Location = new Point(12, 172);
            pnlProgress1.Name = "pnlProgress1";
            pnlProgress1.Size = new Size(580, 52);
            pnlProgress1.TabIndex = 4;
            // 
            // lblCounter1
            // 
            lblCounter1.BackColor = Color.FromArgb(210, 210, 0);
            lblCounter1.Cursor = Cursors.Default;
            lblCounter1.Font = new Font("Microsoft Sans Serif", 8.25f, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblCounter1.ForeColor = Color.White;
            lblCounter1.Location = new Point(494, 30);
            lblCounter1.Name = "lblCounter1";
            lblCounter1.RightToLeft = RightToLeft.No;
            lblCounter1.Size = new Size(75, 15);
            lblCounter1.TabIndex = 13;
            lblCounter1.Text = "#/#";
            lblCounter1.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // pbrProgress1
            // 
            pbrProgress1.Location = new Point(32, 30);
            pbrProgress1.Name = "pbrProgress1";
            pbrProgress1.Size = new Size(400, 15);
            pbrProgress1.Step = 1;
            pbrProgress1.Style = ProgressBarStyle.Continuous;
            pbrProgress1.TabIndex = 10;
            // 
            // lblPercent1
            // 
            lblPercent1.BackColor = SystemColors.Control;
            lblPercent1.Cursor = Cursors.Default;
            lblPercent1.Font = new Font("Microsoft Sans Serif", 8.25f, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblPercent1.ForeColor = Color.FromArgb(0, 0, 64);
            lblPercent1.Location = new Point(437, 30);
            lblPercent1.Name = "lblPercent1";
            lblPercent1.RightToLeft = RightToLeft.No;
            lblPercent1.Size = new Size(42, 15);
            lblPercent1.TabIndex = 12;
            lblPercent1.Text = "0%";
            lblPercent1.TextAlign = ContentAlignment.TopCenter;
            // 
            // lblMsg1
            // 
            lblMsg1.BackColor = Color.Transparent;
            lblMsg1.Cursor = Cursors.Default;
            lblMsg1.Font = new Font("Microsoft Sans Serif", 8.25f, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblMsg1.ForeColor = Color.Blue;
            lblMsg1.Location = new Point(32, 12);
            lblMsg1.Name = "lblMsg1";
            lblMsg1.RightToLeft = RightToLeft.No;
            lblMsg1.Size = new Size(400, 15);
            lblMsg1.TabIndex = 11;
            lblMsg1.Text = "Task Level 2... (Use font size 8)";
            // 
            // pnlProgress2
            // 
            pnlProgress2.Controls.Add(lblCounter2);
            pnlProgress2.Controls.Add(pbrProgress2);
            pnlProgress2.Controls.Add(lblPercent2);
            pnlProgress2.Controls.Add(lblMsg2);
            pnlProgress2.Location = new Point(11, 247);
            pnlProgress2.Name = "pnlProgress2";
            pnlProgress2.Size = new Size(580, 48);
            pnlProgress2.TabIndex = 5;
            // 
            // lblCounter2
            // 
            lblCounter2.BackColor = Color.FromArgb(240, 240, 0);
            lblCounter2.Cursor = Cursors.Default;
            lblCounter2.Font = new Font("Microsoft Sans Serif", 6.75f, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblCounter2.ForeColor = Color.White;
            lblCounter2.Location = new Point(494, 28);
            lblCounter2.Name = "lblCounter2";
            lblCounter2.RightToLeft = RightToLeft.No;
            lblCounter2.Size = new Size(75, 10);
            lblCounter2.TabIndex = 13;
            lblCounter2.Text = "#/#";
            lblCounter2.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // pbrProgress2
            // 
            pbrProgress2.Location = new Point(53, 27);
            pbrProgress2.Name = "pbrProgress2";
            pbrProgress2.Size = new Size(380, 10);
            pbrProgress2.Step = 1;
            pbrProgress2.Style = ProgressBarStyle.Continuous;
            pbrProgress2.TabIndex = 10;
            // 
            // lblPercent2
            // 
            lblPercent2.BackColor = SystemColors.Control;
            lblPercent2.Cursor = Cursors.Default;
            lblPercent2.Font = new Font("Microsoft Sans Serif", 6.75f, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblPercent2.ForeColor = Color.FromArgb(0, 0, 64);
            lblPercent2.Location = new Point(438, 27);
            lblPercent2.Name = "lblPercent2";
            lblPercent2.RightToLeft = RightToLeft.No;
            lblPercent2.Size = new Size(42, 11);
            lblPercent2.TabIndex = 12;
            lblPercent2.Text = "0%";
            lblPercent2.TextAlign = ContentAlignment.TopCenter;
            // 
            // lblMsg2
            // 
            lblMsg2.BackColor = Color.Transparent;
            lblMsg2.Cursor = Cursors.Default;
            lblMsg2.Font = new Font("Microsoft Sans Serif", 6.75f, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblMsg2.ForeColor = Color.RoyalBlue;
            lblMsg2.Location = new Point(53, 12);
            lblMsg2.Name = "lblMsg2";
            lblMsg2.RightToLeft = RightToLeft.No;
            lblMsg2.Size = new Size(380, 10);
            lblMsg2.TabIndex = 11;
            lblMsg2.Text = "Task Level 3... (Use smallest fonts)";
            // 
            // FProgressDialog
            // 
            AutoScaleDimensions = new SizeF(6.0f, 13.0f);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(600, 321);
            ControlBox = false;
            Controls.Add(pnlProgress2);
            Controls.Add(pnlProgress1);
            Controls.Add(pnlProgress);
            Controls.Add(pnlStatus);
            Controls.Add(lvwLog);
            Name = "FProgressDialog";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Progress...";
            pnlStatus.ResumeLayout(false);
            pnlStatus.PerformLayout();
            pnlProgress.ResumeLayout(false);
            pnlProgress1.ResumeLayout(false);
            pnlProgress2.ResumeLayout(false);
            FormClosing += new FormClosingEventHandler(FProgressDialog_FormClosing);
            Load += new EventHandler(FProgressDialog_Load);
            ResumeLayout(false);

        }
        internal ListView lvwLog;
        internal ColumnHeader colLog1;
        internal ColumnHeader colLog2;
        internal Panel pnlStatus;
        internal Label lblEnd;
        internal Label Label6;
        internal Label lblBeg;
        internal Label Label4;
        internal Button cmdCancel;
        internal Button cmdOk;
        internal Label lblTimeLeft;
        internal Label Label1;
        internal Label Label2;
        internal Label lblElapse;
        internal Panel pnlProgress;
        internal Label lblCounter;
        internal ProgressBar pbrProgress;
        internal Label lblPercent;
        internal Label lblMsg;
        internal System.Windows.Forms.Timer tmrClock;
        internal Panel pnlProgress1;
        internal Label lblCounter1;
        internal ProgressBar pbrProgress1;
        internal Label lblPercent1;
        internal Label lblMsg1;
        internal Panel pnlProgress2;
        internal Label lblCounter2;
        internal ProgressBar pbrProgress2;
        internal Label lblPercent2;
        internal Label lblMsg2;
    }
}
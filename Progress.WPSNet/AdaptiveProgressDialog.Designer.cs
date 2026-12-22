namespace WPSNET.Common
{
    partial class AdaptiveProgressDialog
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            pbTask = new ProgressBar();
            bkwTask = new System.ComponentModel.BackgroundWorker();
            tmrTask = new System.Windows.Forms.Timer(components);
            cmdOK = new Button();
            cmdCancel = new Button();
            lblMessage = new Label();
            lblPercent = new Label();
            cmdClose = new Button();
            SuspendLayout();
            // 
            // pbTask
            // 
            pbTask.Location = new Point(73, 61);
            pbTask.Margin = new Padding(3, 2, 3, 2);
            pbTask.Name = "pbTask";
            pbTask.Size = new Size(434, 22);
            pbTask.TabIndex = 0;
            // 
            // bkwTask
            // 
            bkwTask.DoWork += bkwTask_DoWork;
            bkwTask.RunWorkerCompleted += bkwTask_RunWorkerCompleted;
            // 
            // tmrTask
            // 
            tmrTask.Tick += tmrTask_Tick;
            // 
            // cmdOK
            // 
            cmdOK.DialogResult = DialogResult.OK;
            cmdOK.Location = new Point(333, 118);
            cmdOK.Margin = new Padding(3, 2, 3, 2);
            cmdOK.Name = "cmdOK";
            cmdOK.Size = new Size(82, 22);
            cmdOK.TabIndex = 1;
            cmdOK.Text = "Start";
            cmdOK.UseVisualStyleBackColor = true;
            cmdOK.Click += cmdOK_Click;
            // 
            // cmdCancel
            // 
            cmdCancel.DialogResult = DialogResult.Cancel;
            cmdCancel.Enabled = false;
            cmdCancel.Location = new Point(421, 118);
            cmdCancel.Margin = new Padding(3, 2, 3, 2);
            cmdCancel.Name = "cmdCancel";
            cmdCancel.Size = new Size(82, 22);
            cmdCancel.TabIndex = 2;
            cmdCancel.Text = "Cancel";
            cmdCancel.UseVisualStyleBackColor = true;
            cmdCancel.Click += cmdCancel_Click;
            // 
            // lblMessage
            // 
            lblMessage.AutoSize = true;
            lblMessage.Location = new Point(73, 35);
            lblMessage.Name = "lblMessage";
            lblMessage.Size = new Size(78, 15);
            lblMessage.TabIndex = 3;
            lblMessage.Text = "Task Message";
            // 
            // lblPercent
            // 
            lblPercent.AutoSize = true;
            lblPercent.Location = new Point(518, 64);
            lblPercent.Name = "lblPercent";
            lblPercent.Size = new Size(24, 15);
            lblPercent.TabIndex = 4;
            lblPercent.Text = "#%";
            // 
            // cmdClose
            // 
            cmdClose.DialogResult = DialogResult.OK;
            cmdClose.Location = new Point(543, 118);
            cmdClose.Margin = new Padding(3, 2, 3, 2);
            cmdClose.Name = "cmdClose";
            cmdClose.Size = new Size(82, 22);
            cmdClose.TabIndex = 5;
            cmdClose.Text = "Close";
            cmdClose.UseVisualStyleBackColor = true;
            cmdClose.Click += cmdClose_Click;
            // 
            // TimerProgressForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(637, 187);
            ControlBox = false;
            Controls.Add(cmdClose);
            Controls.Add(lblPercent);
            Controls.Add(lblMessage);
            Controls.Add(cmdCancel);
            Controls.Add(cmdOK);
            Controls.Add(pbTask);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            Margin = new Padding(3, 2, 3, 2);
            MaximizeBox = false;
            Name = "TimerProgressForm";
            ShowInTaskbar = false;
            SizeGripStyle = SizeGripStyle.Show;
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Task Name";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ProgressBar pbTask;
        private System.ComponentModel.BackgroundWorker bkwTask;
        private System.Windows.Forms.Timer tmrTask;
        private Button cmdOK;
        private Button cmdCancel;
        private Label lblMessage;
        private Label lblPercent;
        private Button cmdClose;
    }
}

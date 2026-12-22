namespace WPSNET.UI
{
    partial class ProgressDialog
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            cmdCancel = new Button();
            ibpBackgroundWorker = new InfoProgressBar();
            SuspendLayout();
            // 
            // cmdCancel
            // 
            cmdCancel.DialogResult = DialogResult.Cancel;
            cmdCancel.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cmdCancel.Location = new Point(449, 103);
            cmdCancel.Name = "cmdCancel";
            cmdCancel.Size = new Size(137, 35);
            cmdCancel.TabIndex = 1;
            cmdCancel.Text = "Cancel";
            cmdCancel.UseVisualStyleBackColor = true;
            cmdCancel.Click += cmdCancel_Click;
            // 
            // ibpBackgroundWorker
            // 
            ibpBackgroundWorker.BackColor = Color.White;
            ibpBackgroundWorker.DisplayMode = ProgressBarDisplayMode.TextAndPercentage;
            ibpBackgroundWorker.Location = new Point(25, 51);
            ibpBackgroundWorker.Name = "ibpBackgroundWorker";
            ibpBackgroundWorker.ProgressColor = Color.LawnGreen;
            ibpBackgroundWorker.Size = new Size(561, 23);
            ibpBackgroundWorker.TabIndex = 2;
            ibpBackgroundWorker.Text = "Wait...";
            ibpBackgroundWorker.TextAlign = HorizontalAlignment.Right;
            ibpBackgroundWorker.TextColor = Color.RoyalBlue;
            ibpBackgroundWorker.TextFont = new Font("Times New Roman", 15.75F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            // 
            // ProgressDialog
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(607, 150);
            ControlBox = false;
            Controls.Add(ibpBackgroundWorker);
            Controls.Add(cmdCancel);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Name = "ProgressDialog";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "ProgressDialog";
            ResumeLayout(false);
        }

        #endregion

        private Button button1;
        private Button cmdCancel;
        private InfoProgressBar ibpBackgroundWorker;
    }
}
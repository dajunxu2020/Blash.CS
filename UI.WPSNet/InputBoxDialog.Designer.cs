namespace WPSNET.UI
{
    partial class InputBoxDialog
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
            lblText = new Label();
            cmdOK = new Button();
            cmdCancel = new Button();
            grpActions = new GroupBox();
            txtInput = new TextBox();
            grpActions.SuspendLayout();
            SuspendLayout();
            // 
            // lblText
            // 
            lblText.AutoSize = true;
            lblText.Location = new Point(55, 58);
            lblText.Name = "lblText";
            lblText.Size = new Size(16, 15);
            lblText.TabIndex = 0;
            lblText.Text = "...";
            // 
            // cmdOK
            // 
            cmdOK.DialogResult = DialogResult.OK;
            cmdOK.Location = new Point(40, 16);
            cmdOK.Name = "cmdOK";
            cmdOK.Size = new Size(75, 23);
            cmdOK.TabIndex = 1;
            cmdOK.Text = "OK";
            cmdOK.UseVisualStyleBackColor = true;
            // 
            // cmdCancel
            // 
            cmdCancel.DialogResult = DialogResult.Cancel;
            cmdCancel.Location = new Point(141, 16);
            cmdCancel.Name = "cmdCancel";
            cmdCancel.Size = new Size(75, 23);
            cmdCancel.TabIndex = 2;
            cmdCancel.Text = "Cancel";
            cmdCancel.UseVisualStyleBackColor = true;
            // 
            // grpActions
            // 
            grpActions.Controls.Add(cmdOK);
            grpActions.Controls.Add(cmdCancel);
            grpActions.Location = new Point(55, 204);
            grpActions.Name = "grpActions";
            grpActions.Size = new Size(254, 45);
            grpActions.TabIndex = 3;
            grpActions.TabStop = false;
            // 
            // txtInput
            // 
            txtInput.Location = new Point(55, 165);
            txtInput.Name = "txtInput";
            txtInput.Size = new Size(254, 23);
            txtInput.TabIndex = 4;
            // 
            // InputBoxDialog
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(377, 286);
            Controls.Add(txtInput);
            Controls.Add(grpActions);
            Controls.Add(lblText);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            Name = "InputBoxDialog";
            StartPosition = FormStartPosition.CenterScreen;
            grpActions.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblText;
        private Button cmdOK;
        private Button cmdCancel;
        private GroupBox grpActions;
        private TextBox txtInput;
    }
}
namespace WPSNET.UI
{
    partial class AlertMessageBox
    {
        private System.ComponentModel.IContainer components = null;

        private PictureBox pictureIcon;
        private Label lblMessage;
        private Label lblError;
        private TableLayoutPanel contentPanel;
        private FlowLayoutPanel buttonPanel;
        private TextBox txtDetails;
        private Button btnCopy;
        private Button btnDetails;
        private Button btnOK;
        private Button btnCancel;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            pictureIcon = new PictureBox();
            lblMessage = new Label();
            lblError = new Label();
            contentPanel = new TableLayoutPanel();
            buttonPanel = new FlowLayoutPanel();
            btnCancel = new Button();
            btnOK = new Button();
            btnCopy = new Button();
            btnDetails = new Button();
            txtDetails = new TextBox();
            ((System.ComponentModel.ISupportInitialize)pictureIcon).BeginInit();
            contentPanel.SuspendLayout();
            buttonPanel.SuspendLayout();
            SuspendLayout();
            // 
            // pictureIcon
            // 
            pictureIcon.Location = new Point(13, 18);
            pictureIcon.Name = "pictureIcon";
            pictureIcon.Size = new Size(48, 48);
            pictureIcon.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureIcon.TabIndex = 0;
            pictureIcon.TabStop = false;
            pictureIcon.Visible = false;
            // 
            // lblMessage
            // 
            lblMessage.Anchor = AnchorStyles.Left;
            lblMessage.AutoSize = true;
            lblMessage.Font = new Font("Segoe UI", 13F);
            lblMessage.Location = new Point(67, 29);
            lblMessage.MaximumSize = new Size(500, 0);
            lblMessage.Name = "lblMessage";
            lblMessage.Size = new Size(92, 25);
            lblMessage.TabIndex = 1;
            lblMessage.Text = "[Message]";
            // 
            // lblError
            // 
            lblError.AutoSize = true;
            lblError.Dock = DockStyle.Top;
            lblError.Font = new Font("Segoe UI", 11F);
            lblError.ForeColor = Color.Red;
            lblError.Location = new Point(67, 74);
            lblError.Margin = new Padding(3, 5, 3, 3);
            lblError.MaximumSize = new Size(500, 0);
            lblError.Name = "lblError";
            lblError.Size = new Size(500, 20);
            lblError.TabIndex = 2;
            lblError.Text = "[Error]";
            lblError.TextAlign = ContentAlignment.MiddleLeft;
            lblError.Visible = false;
            // 
            // contentPanel
            // 
            contentPanel.AutoSize = true;
            contentPanel.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            contentPanel.ColumnCount = 2;
            contentPanel.ColumnStyles.Add(new ColumnStyle());
            contentPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            contentPanel.Controls.Add(pictureIcon, 0, 0);
            contentPanel.Controls.Add(lblMessage, 1, 0);
            contentPanel.Controls.Add(lblError, 1, 1);
            contentPanel.Dock = DockStyle.Top;
            contentPanel.Location = new Point(10, 10);
            contentPanel.Name = "contentPanel";
            contentPanel.Padding = new Padding(10, 15, 10, 5);
            contentPanel.RowCount = 2;
            contentPanel.RowStyles.Add(new RowStyle());
            contentPanel.RowStyles.Add(new RowStyle());
            contentPanel.Size = new Size(583, 102);
            contentPanel.TabIndex = 0;
            // 
            // buttonPanel
            // 
            buttonPanel.AutoSize = true;
            buttonPanel.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            buttonPanel.Controls.Add(btnCancel);
            buttonPanel.Controls.Add(btnOK);
            buttonPanel.Controls.Add(btnCopy);
            buttonPanel.Controls.Add(btnDetails);
            buttonPanel.Dock = DockStyle.Top;
            buttonPanel.FlowDirection = FlowDirection.RightToLeft;
            buttonPanel.Location = new Point(10, 112);
            buttonPanel.Name = "buttonPanel";
            buttonPanel.Padding = new Padding(0, 5, 10, 10);
            buttonPanel.Size = new Size(583, 56);
            buttonPanel.TabIndex = 1;
            // 
            // btnCancel
            // 
            btnCancel.DialogResult = DialogResult.Cancel;
            btnCancel.Font = new Font("Segoe UI", 11F);
            btnCancel.Location = new Point(470, 8);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(100, 35);
            btnCancel.TabIndex = 1;
            btnCancel.Text = "Cancel";
            // 
            // btnOK
            // 
            btnOK.DialogResult = DialogResult.OK;
            btnOK.Font = new Font("Segoe UI", 11F);
            btnOK.Location = new Point(364, 8);
            btnOK.Name = "btnOK";
            btnOK.Size = new Size(100, 35);
            btnOK.TabIndex = 0;
            btnOK.Text = "OK";
            // 
            // btnCopy
            // 
            btnCopy.Font = new Font("Segoe UI", 11F);
            btnCopy.Location = new Point(258, 8);
            btnCopy.Name = "btnCopy";
            btnCopy.Size = new Size(100, 35);
            btnCopy.TabIndex = 2;
            btnCopy.Text = "Copy";
            btnCopy.Visible = false;
            // 
            // btnDetails
            // 
            btnDetails.Font = new Font("Segoe UI", 11F);
            btnDetails.Location = new Point(152, 8);
            btnDetails.Name = "btnDetails";
            btnDetails.Size = new Size(100, 35);
            btnDetails.TabIndex = 3;
            btnDetails.Text = "Details >>";
            btnDetails.Visible = false;
            // 
            // txtDetails
            // 
            txtDetails.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            txtDetails.Font = new Font("Consolas", 9F);
            txtDetails.Location = new Point(13, 174);
            txtDetails.Multiline = true;
            txtDetails.Name = "txtDetails";
            txtDetails.ReadOnly = true;
            txtDetails.ScrollBars = ScrollBars.Both;
            txtDetails.Size = new Size(583, 167);
            txtDetails.TabIndex = 2;
            txtDetails.Visible = false;
            txtDetails.WordWrap = false;
            // 
            // AlertMessageBox
            // 
            AcceptButton = btnOK;
            CancelButton = btnCancel;
            ClientSize = new Size(603, 354);
            Controls.Add(txtDetails);
            Controls.Add(buttonPanel);
            Controls.Add(contentPanel);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            KeyPreview = true;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "AlertMessageBox";
            Padding = new Padding(10);
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterScreen;
            ((System.ComponentModel.ISupportInitialize)pictureIcon).EndInit();
            contentPanel.ResumeLayout(false);
            contentPanel.PerformLayout();
            buttonPanel.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }
    }
}

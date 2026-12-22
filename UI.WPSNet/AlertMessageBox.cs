using System.Reflection;
using System.Text;

namespace WPSNET.UI
{
    public partial class AlertMessageBox : Form
    {
        private int _collapsedHeight;
        private const int DetailHeight = 150;

        public AlertMessageBox(
            string message,
            string title,
            MessageBoxButtons buttons,
            MessageBoxIcon icon,
            string? details,
            string? errorMessage,
            Image? customIcon = null,
            int timeoutSeconds = 0,
            DialogResult timeoutResult = DialogResult.Cancel)
        {
            InitializeComponent();

            this.Text = title;
            lblMessage.Text = message;

            if (customIcon != null)
                SetCustomIcon(customIcon);
            else
                SetIcon(icon);
            SetFormIcon();
            SetErrorMessage(errorMessage);
            SetButtons(buttons);
            SetDetails(details);

            this.Load += (s, e) =>
            {
                int contentHeight = contentPanel.Height + buttonPanel.Height + this.Padding.Top + this.Padding.Bottom;
                int borderHeight = this.Height - this.ClientSize.Height;
                _collapsedHeight = contentHeight + borderHeight;
                this.Height = _collapsedHeight;
                this.MinimumSize = new Size(this.Width, _collapsedHeight);
                this.MaximumSize = new Size(this.Width, _collapsedHeight);
            };

            this.KeyDown += OnKeyDown;

            if (timeoutSeconds > 0)
                SetupAutoClose(timeoutSeconds, timeoutResult);
        }

        private void SetupAutoClose(int seconds, DialogResult result)
        {
            int remaining = seconds;
            string originalTitle = this.Text;

            var timer = new System.Windows.Forms.Timer { Interval = 1000 };
            timer.Tick += (s, e) =>
            {
                remaining--;
                this.Text = $"{originalTitle} (closing in {remaining}s)";
                if (remaining <= 0)
                {
                    timer.Stop();
                    this.DialogResult = result;
                    this.Close();
                }
            };

            this.Shown += (s, e) =>
            {
                this.Text = $"{originalTitle} (closing in {remaining}s)";
                timer.Start();
            };
            this.FormClosed += (s, e) => timer.Dispose();
        }

        private void SetFormIcon()
        {
            var asm = Assembly.GetExecutingAssembly();
            var iconRes = Array.Find(asm.GetManifestResourceNames(), n => n.EndsWith("wpsnet.ico"));
            if (iconRes != null)
                this.Icon = new Icon(asm.GetManifestResourceStream(iconRes)!);
        }

        private void SetCustomIcon(Image image)
        {
            pictureIcon.Image = image;
            pictureIcon.Visible = true;
        }

        private void SetIcon(MessageBoxIcon icon)
        {
            switch (icon)
            {
                case MessageBoxIcon.Information:
                    pictureIcon.Image = SystemIcons.Information.ToBitmap();
                    break;
                case MessageBoxIcon.Warning:
                    pictureIcon.Image = SystemIcons.Warning.ToBitmap();
                    break;
                case MessageBoxIcon.Error:
                    pictureIcon.Image = SystemIcons.Error.ToBitmap();
                    break;
                case MessageBoxIcon.Question:
                    pictureIcon.Image = SystemIcons.Question.ToBitmap();
                    break;
                default:
                    pictureIcon.Visible = false;
                    return;
            }
            pictureIcon.Visible = true;
        }

        private void SetErrorMessage(string? errorMessage)
        {
            if (errorMessage == null) return;
            lblError.Text = errorMessage;
            lblError.Visible = true;
        }

        private void SetDetails(string? details)
        {
            if (details == null) return;

            txtDetails.Text = details;
            btnDetails.Visible = true;

            btnCopy.Click += (s, e) => Clipboard.SetText(txtDetails.Text);

            btnDetails.Click += (s, e) =>
            {
                bool expanding = !txtDetails.Visible;
                btnDetails.Text = expanding ? "<< Hide" : "More >>";
                if (expanding)
                {
                    int expandedHeight = _collapsedHeight + DetailHeight;
                    this.MaximumSize = new Size(this.Width, expandedHeight);
                    this.Height = expandedHeight;
                    txtDetails.Location = new Point(10, contentPanel.Height + buttonPanel.Height);
                    txtDetails.Size = new Size(this.ClientSize.Width - 20, DetailHeight - 10);
                    txtDetails.Visible = true;
                    btnCopy.Visible = true;
                }
                else
                {
                    txtDetails.Visible = false;
                    btnCopy.Visible = false;
                    this.MaximumSize = new Size(this.Width, _collapsedHeight);
                    this.Height = _collapsedHeight;
                }
            };
        }

        private void SetButtons(MessageBoxButtons buttons)
        {
            buttonPanel.Controls.Clear();
            buttonPanel.Controls.Add(btnDetails);
            this.AcceptButton = null;
            this.CancelButton = null;

            switch (buttons)
            {
                case MessageBoxButtons.OK:
                    AddButton("OK", DialogResult.OK);
                    break;
                case MessageBoxButtons.OKCancel:
                    AddButton("Cancel", DialogResult.Cancel);
                    AddButton("OK", DialogResult.OK);
                    break;
                case MessageBoxButtons.YesNo:
                    AddButton("No", DialogResult.No);
                    AddButton("Yes", DialogResult.Yes);
                    break;
                case MessageBoxButtons.YesNoCancel:
                    AddButton("Cancel", DialogResult.Cancel);
                    AddButton("No", DialogResult.No);
                    AddButton("Yes", DialogResult.Yes);
                    break;
            }

            buttonPanel.Controls.Add(btnCopy);
        }

        private void AddButton(string text, DialogResult result)
        {
            Button btn = new Button();
            btn.Text = text;
            btn.Width = 100;
            btn.Height = 35;
            btn.DialogResult = result;
            btn.Font = new Font("Segoe UI", 11);
            buttonPanel.Controls.Add(btn);

            if (result == DialogResult.OK || result == DialogResult.Yes)
                this.AcceptButton = btn;
            if (result == DialogResult.Cancel)
                this.CancelButton = btn;
        }

        private void OnKeyDown(object? sender, KeyEventArgs e)
        {
            if (e.Control && e.KeyCode == Keys.C)
            {
                StringBuilder sb = new StringBuilder();
                sb.AppendLine(this.Text);
                sb.AppendLine(new string('-', 30));
                sb.AppendLine(lblMessage.Text);
                Clipboard.SetText(sb.ToString());
            }
        }
    }
}

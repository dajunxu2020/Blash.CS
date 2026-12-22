namespace WPSNET.UI
{
    public partial class InputBoxDialog : Form
    {
        public InputBoxDialog(string text)
        {
            InitializeComponent();
            Size sz = grpActions.Size;
            lblText.AutoSize = true;
            lblText.Text = text;
            if (lblText.Size.Width > sz.Width)
            {
                int h = lblText.Height * lblText.Width / sz.Width + lblText.Height * 2;
                lblText.AutoSize = false;
                lblText.Width = sz.Width;
                lblText.Height = h;
            }
            lblText.Left = (this.Width - lblText.Width) / 2;
        }


        public string GetText()
        {
            return txtInput.Text;
        }
    }
}
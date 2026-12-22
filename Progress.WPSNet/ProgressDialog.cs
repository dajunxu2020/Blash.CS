using WPSNET.Common;


namespace WPSNET.UI
{
    public partial class ProgressDialog : Form
    {

        private CancellationTokenSource? _cts = null;

        public CancellationToken? Token
        {
            get { return _cts?.Token; }
        }

        public InfoProgressBar InfoProgress { get { return ibpBackgroundWorker; } }

        public ProgressMonitor Monitor { get; private set; }

        public ProgressDialog(string Name, bool supportCancel)
        {
            InitializeComponent();

            this.Text = Name;

            if (supportCancel) { _cts = new CancellationTokenSource(); cmdCancel.Visible = true; }

            Button? cancelButton = supportCancel ? cmdCancel : null;

            this.Monitor = new ProgressMonitor(Name, ibpBackgroundWorker, this, ibpBackgroundWorker, cancelButton);

            cmdCancel.Enabled = supportCancel;
        }

        private void cmdCancel_Click(object sender, EventArgs e)
        {
            _cts?.Cancel();
            this.Close();
        }
    }
}

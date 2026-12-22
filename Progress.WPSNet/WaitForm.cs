using System;
using System.Threading;
using System.Windows.Forms;

namespace WPSNET.UI
{
    public partial class WaitForm : IDisposable
    {
        private readonly Form? _ownerForm;
        private Thread? _thread;
        private ManualResetEventSlim _ready = new(false);

        // using (new WaitForm("message", this)) { /* long process */ }
        public WaitForm(string message, IWin32Window? owner = null)
        {
            _ownerForm = owner as Form;
            if (_ownerForm != null) _ownerForm.Enabled = false;
            Application.UseWaitCursor = true;

            _thread = new Thread(() =>
            {
                InitializeComponent();
                this.SetMessage(message);
                this.Shown += (s, e) => _ready.Set();
                Application.Run(this);
            });
            _thread.SetApartmentState(ApartmentState.STA);
            _thread.IsBackground = true;
            _thread.Start();
            _ready.Wait();
        }

        public void SetMessage(string msg)
        {
            if (this.InvokeRequired)
            {
                this.Invoke(() => SetMessage(msg));
                return;
            }
            lblMsg.Text = msg;
            //lblMsg.Center(this);
        }

        private void WaitForm_Load(object sender, EventArgs e)
        {
        }

        private void WaitForm_Shown(object sender, EventArgs e)
        {
        }

        private void reset()
        {
            Application.UseWaitCursor = false;
            if (_ownerForm != null && _ownerForm.IsHandleCreated)
                _ownerForm.BeginInvoke(() => _ownerForm.Enabled = true);
        }

        private void WaitForm_FormClosed(object sender, FormClosedEventArgs e)
        {
            reset();
        }

        private void WaitForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            e.Cancel = false;
        }

        void IDisposable.Dispose()
        {
            CloseForm();
            GC.SuppressFinalize(this);
        }
    }

}

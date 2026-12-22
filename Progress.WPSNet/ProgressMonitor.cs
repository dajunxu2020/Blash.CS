using System.ComponentModel;

namespace WPSNET.Common
{

    public class ProgressMonitor
    {
        private BackgroundWorker _worker;

        private ProgressBar _progressBar;
        private Button? _cancelButton;

        private Control? _message;
        private Form? _title;

        public string Name { get; private set; }

        public uint Maximum { get; private set; }

        public uint Value { get; set; }

        public string Title
        {
            get
            {
                return _title?.Text ?? string.Empty;
            }
            set
            {
                if (_title != null) _title.Text = value;
            }
        }

        public string Message
        {
            get
            {
                return _message?.Text ?? string.Empty;
            }
            set
            {
                if (_message != null) _message.Text = value;
            }
        }

        private bool cancelEnabled
        {
            get
            {
                if (_cancelButton != null)
                    return _cancelButton.Enabled;
                return false;
            }
            set
            {
                if (_cancelButton != null)
                    _cancelButton.Enabled = value;
            }
        }

        public ProgressMonitor(string name, ProgressBar progressBar, Form? title = null, Control? message = null, Button? cancelButton = null)
        {
            this.Name = name;
            _progressBar = progressBar;

            _progressBar.Minimum = 0;
            _progressBar.Maximum = 100;
            this.Reset();
            _worker = new BackgroundWorker();
            _worker.ProgressChanged += _worker_ProgressChanged;
            _worker.RunWorkerCompleted += _worker_RunWorkerCompleted;
            _cancelButton = cancelButton; 
            if (_cancelButton != null)
            {
                _worker.WorkerSupportsCancellation = true;
                _cancelButton.Click += _cancelButton_Click;
            }
            this.cancelEnabled = false;
            _message = message;
            _title = title;
            this.Title = this.Name;
        }

        private void _cancelButton_Click(object? sender, EventArgs e)
        {
            _worker.CancelAsync();
        }

        public void Reset()
        {
            this.Message = string.Empty;
            _progressBar.Value = 0;
            this.Value = 0;
            this.cancelEnabled = true;
        }

        public void Start(uint max, DoWorkEventHandler? doWork, object? arguments = null)
        {
            this.Reset();
            this.Maximum = max;
            _worker.WorkerReportsProgress = (max > 0);

            _worker.DoWork -= doWork;
            _worker.DoWork += doWork;
            _worker.RunWorkerAsync(arguments);
        }

        public void Advance(string? message = null, uint steps = 1)
        {
            uint val = this.Value + steps;
            if (val > this.Maximum)
                val = this.Maximum;
            this.Value = val;
            if (string.IsNullOrEmpty(message))
                _worker.ReportProgress((int)(val * 100 / this.Maximum));
            else
                _worker.ReportProgress((int)(val * 100 / this.Maximum), message);
        }


        private void _worker_RunWorkerCompleted(object? sender, RunWorkerCompletedEventArgs e)
        {
            if (e.Error != null)
            {
                this.Message = $"{this.Name} failed at {_progressBar.Value}% - {(e.Error as Exception).Message}"; 
            }
            else if (e.Cancelled)
            {
                this.Message = $"{this.Name} was canceled at {_progressBar.Value}%.";
            }
            else
            {
                this.Message = $"{this.Name} was completed.";
                _progressBar.Value = 100;
                _title?.Close();
            }
            this.cancelEnabled = false;
           
            
        }

        private void _worker_ProgressChanged(object? sender, ProgressChangedEventArgs e)
        {
            _progressBar.Value = e.ProgressPercentage;

            this.Message = e.UserState?.ToString() ?? string.Empty;
        }

    }
}

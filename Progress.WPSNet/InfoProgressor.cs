using WPSNET.Common;

namespace WPSNET.UI
{

    public class ProgressValue
    {
        public int Step { get; private set; }

        public int Maximum { get; private set; }

        public string Message { get; private set; } = string.Empty;

        public int Percentage { get; private set; }

        public object? Data { get; private set; }

        public ProgressValue(int maximum)
        {
            this.Step = 0;
            this.Maximum = maximum;
        }

        public ProgressValue(string Message)
        {
            this.Message = Message;
            this.Maximum = 0;
            this.Step = 1;
        }

        public ProgressValue(string Message, int percent, object? obj = null)
        {
            this.Message = Message;
            this.Percentage = percent;
            this.Data = obj;
        }

    }

    public class StepProgress
    {
        private int _step = 0;
        private readonly IProgress<ProgressValue>? _progress;
        private int _totalSteps;
        public CancellationToken? Token { get; private set; }


        public StepProgress(int totalSteps, IProgress<ProgressValue>? progress = null)
        {
            _progress = progress;
            _totalSteps = totalSteps;
        }

        public StepProgress(int totalSteps, InfoProgressor2 ipUI)
        {
            _progress = ipUI.CreateProgressor();
            this.Token = ipUI.Token;
            _totalSteps = totalSteps;
        }

        public void Report(string message, object? data = null)
        {
            _progress?.Report(new ProgressValue(message, 100 * _step / _totalSteps, data));
            _step++;
        }

        public void UpdateSteps(int steps)
        {
            _totalSteps = steps;
            _step = 0;
        }

        public void AddSteps(int steps)
        {
            _totalSteps += steps;
        }

    }

    public class InfoProgressor2 : IDisposable
    {

        private IWin32Window? _owner = null;

        private InfoProgressBar _progressBar;

        private ProgressDialog? _progressDialog = null;

        public Progress<ProgressValue> CreateProgressor()
        {
            return new Progress<ProgressValue>(x =>
            {
                this.Update(x.Message, x.Percentage);
            });
        }

        private void _initializeProgressBar()
        {
            _progressBar.Maximum = 100;
            _progressBar.Minimum = 0;
            _progressBar.Step = 1;
            _progressBar.Value = 0;
        }

        public InfoProgressor2(InfoProgressBar bar, IWin32Window? owner = null)
        {
            _progressBar = bar;
            _initializeProgressBar();
            _owner = owner;
        }


        public InfoProgressor2(string name, bool supportCancel, IWin32Window? owner = null)
        {
            _progressDialog = new ProgressDialog(name, supportCancel);
            _progressBar = _progressDialog.InfoProgress;
            _initializeProgressBar();
        }

        public CancellationToken? Token { get { return _progressDialog?.Token; } }

        private void closeDialog()
        {
            _progressBar.Value = _progressBar.Maximum;
            _progressBar.Visible = false;
            if (_progressDialog == null || _progressDialog.IsDisposed)
                return;
            _progressDialog.Visible = false;
            _progressDialog.Close();
        }
        private void showDialog()
        {

            if (!_progressBar.Visible)
            {
                _progressBar.Visible = true;
            }

            if (_progressDialog == null || _progressDialog.IsDisposed || _progressDialog.Visible)
                return;

            try
            {
                _progressDialog.Show(_owner);
            }
            catch (Exception ex)
            {
                WPSAlert.Error(ex);
            }
        }

        public void Update(string Message, int percentage)
        {
            if (_progressDialog != null && _progressDialog.IsDisposed)
                return;

            if (string.IsNullOrEmpty(Message) || percentage == _progressBar.Maximum)
            {
                closeDialog();
            }
            else
            {
                _progressBar.Text = Message;
                _progressBar.Value = percentage < _progressBar.Maximum ? percentage : _progressBar.Maximum;
                showDialog();
            }
        }

        public void Dispose()
        {
            if (_progressDialog != null)
            {
                try
                {
                    _progressDialog.Close();
                }
                catch { }
                _progressDialog = null;
            }
            GC.SuppressFinalize(this);
        }
    }

}

#if false
    public class InfoProgressor
    {
        private InfoProgressBar _progressBar;

        private ProgressDialog? _progressDialog = null;

        public Progress<string> CreateProgressor()
        {
            return new Progress<string>(x => { this.Advance(x); });
        }

        public Progress<ProgressValue> CreateProgressor2()
        {
            return new Progress<ProgressValue>(x => { if (x.Step == 0) _progressBar.Maximum = x.Maximum; else this.Advance(x.Message); });
        }

        public InfoProgressor(InfoProgressBar bar, int maximum)
        {
            _progressBar = bar;
            _initializeProgressBar(maximum);
        }

        private void _initializeProgressBar(int maximum)
        {
            _progressBar.Maximum = maximum;
            _progressBar.Minimum = 0;
            _progressBar.Step = 1;
            _progressBar.Value = 0;
        }

        public InfoProgressor(string name, bool supportCancel, int maximum)
        {
            _progressDialog = new ProgressDialog(name, supportCancel);
            _progressBar = _progressDialog.InfoProgress;
            _initializeProgressBar(maximum);
        }

        public InfoProgressor(string name, bool supportCancel)
        {
            _progressDialog = new ProgressDialog(name, supportCancel);
            _progressBar = _progressDialog.InfoProgress;
            _initializeProgressBar(0);
        }

        public CancellationToken Token { get { return _progressDialog.Token; } }

        private bool _dialogClosed = false;
        private void _closeDialog()
        {
            _dialogClosed = true;
            if (_progressDialog == null)
                return;
            _progressDialog.Visible = false;
            _progressDialog.Close();

        }

        public void Show(Form? parentForm)
        {
            if (_progressDialog != null)
            {
                _progressDialog.Show(parentForm);
            }
        }

        public void Advance(string Message)
        {
            if (string.IsNullOrEmpty(Message))
            {
                _progressBar.Value = _progressBar.Maximum;
                _progressBar.Visible = false;
                if (_progressDialog != null)
                {
                    _closeDialog();
                }
            }
            else
            {
                if (!_progressBar.Visible)
                {
                    _progressBar.Visible = true;
                }
                _progressBar.Text = Message;
                _progressBar.PerformStep();
                if (_progressBar.Value == _progressBar.Maximum)
                {
                    _closeDialog();
                }
                if (_progressDialog != null && !_progressDialog.Visible)
                {
                    if (!_dialogClosed)
                    {
                        try
                        {
                            _progressDialog.ShowDialog();
                        }
                        catch (Exception ex)
                        {
                            WPSAlert.Error(ex);
                        }
                    }
                }
            }
        }


    }
#endif
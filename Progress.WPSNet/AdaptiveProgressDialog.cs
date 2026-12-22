using Microsoft.Win32;
using System.ComponentModel;

namespace WPSNET.Common
{
    public partial class AdaptiveProgressDialog : Form
    {

        public const string ProgressDialog_RegKey = @"SOFTWARE\Boeing\WBMPS\AdaptiveProgress";

        private RegistryKey? _regKey;
        private long _totalMilliSeconds = 0;
        private int _count = 0;
        private int _numTicks = 0;
        private DateTime _startTime;

        [System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)]
        public double EstimatedDuration { get; set; }

        private double AverageDuration
        {
            get
            {
                return this.EstimatedDuration;
            }
        }

        public AdaptiveProgressDialog()
        {
            InitializeComponent();
            _initialize();
            bkwTask.WorkerSupportsCancellation = true;
            tmrTask.Interval = 100;
            tmrTask.Enabled = false;
        }

        private void _initialize()
        {
            lblPercent.Text = "0%";
        }

        public void Start(string name, DoWorkEventHandler doWorkDelegate, object? args)
        {

            if (doWorkDelegate != null)
            {
                bkwTask.DoWork -= bkwTask_DoWork;
                bkwTask.DoWork -= doWorkDelegate;
                bkwTask.DoWork += doWorkDelegate;
            }

            _openTaskKey(name);

            this.Text = $"Running {name}";
            _initialize();
            _numTicks = (int)(this.AverageDuration / tmrTask.Interval);
            pbTask.Value = 0;
            pbTask.Maximum = _numTicks;
            pbTask.Minimum = 0;
            tmrTask.Enabled = true;
            _startTime = DateTime.Now;
            bkwTask.RunWorkerAsync(args);
        }

        private void _openTaskKey(string name)
        {
            try
            {
                string taskKey = $@"{ProgressDialog_RegKey}\{name}";
                _regKey = Registry.CurrentUser.OpenSubKey(taskKey, true);
                if (_regKey == null)
                    _regKey = Registry.CurrentUser.CreateSubKey(taskKey);
                _totalMilliSeconds = (long)_regKey.GetValue("TotalMilliSeconds", (long)0);
                _count = (int)_regKey.GetValue("Count", 0);
                this.EstimatedDuration = (int)_regKey.GetValue("EstimatedMilliSeconds", 25000);
            }
            catch
            {
            }
        }

        private void _updateLabel()
        {
            lblPercent.Text = $"{(int)(pbTask.Value * 100 / pbTask.Maximum)}%";
        }

        private void tmrTask_Tick(object sender, EventArgs e)
        {
            if (pbTask.Value >= pbTask.Maximum - 1)
                return;
            pbTask.Value += 1;
            _updateLabel();
        }

        private void bkwTask_DoWork(object? sender, System.ComponentModel.DoWorkEventArgs e)
        {

        }

        private void _saveStats()
        {
            _regKey!.SetValue("TotalMilliSeconds", _totalMilliSeconds, RegistryValueKind.QWord);
            _regKey.SetValue("EstimatedMilliSeconds", this.EstimatedDuration, RegistryValueKind.DWord);
            _regKey.SetValue("Count", _count, RegistryValueKind.DWord);
        }

        private void bkwTask_RunWorkerCompleted(object sender, System.ComponentModel.RunWorkerCompletedEventArgs e)
        {
            cmdCancel.Enabled = false;
            cmdOK.Enabled = true;
            tmrTask.Enabled = false;
            double duration = (DateTime.Now - _startTime).TotalMilliseconds;
            string ticks = $"{pbTask.Value}/{pbTask.Maximum}";
            double avgDuration = this.AverageDuration / 1000;
            pbTask.Value = pbTask.Maximum;

            if (e.Error == null && !e.Cancelled)
            {
                _totalMilliSeconds += (long)duration;
                _count += 1;
                this.EstimatedDuration = 0.382 * this.EstimatedDuration + 0.618 * duration;
                _updateLabel();
                _saveStats();
                //MessageBox.Show($"Actual time spent was {duration / 1000:0.00}s Ticks {ticks}, previous average time is {avgDuration:0.00}s");
            }
            else if (e.Cancelled)
            {
                WPSAlert.Info($"Job was canceled");
            }
            else if (e.Error != null)
            {
                WPSAlert.Error($"Actual time spent was {duration / 1000:0.00}s Ticks {ticks}, previous average time is {avgDuration:0.00}s", e.Error);
            }
            try
            {
                _regKey?.Close();
            }
            catch { }

        }

        public static void DummyDoWork(object? sender, System.ComponentModel.DoWorkEventArgs e)
        {
            for (int i = 0; i < 13; i++)
            {
                if ((sender as BackgroundWorker)!.CancellationPending)
                {
                    e.Cancel = true;
                    return;
                }
                Thread.Sleep(1000);
            }
        }

        private void cmdOK_Click(object sender, EventArgs e)
        {
            this.Start("CountingSeconds", DummyDoWork, null);
            cmdCancel.Enabled = true;
            cmdOK.Enabled = false;
        }

        private void cmdCancel_Click(object sender, EventArgs e)
        {
            cmdCancel.Enabled = false;
            cmdOK.Enabled = true;
            bkwTask.CancelAsync();
        }

        private void cmdClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

    }
}

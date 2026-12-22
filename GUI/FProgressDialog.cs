using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace Blash
{
    internal partial class FProgressDialog : IProgressMon
    {
        private const int Panel_Gap = 2;
        private const int Timer_Interval = 1000;
        private const int Max_Task = 3;

        private DateTime m_StartTime;
        private bool m_AutoClose;
        private bool m_Aborting;
        private bool m_Abortable;
        private bool m_LogPrompt = true;

        private VisualComponent[] TaskUIs;

        private struct VisualComponent
        {
            public Panel Box;
            public Label Message;
            public ProgressBar Progress;
            public Label Percentage;
            public Label Counter;
        }

        public FProgressDialog()
        {
            InitializeComponent();
            _initializeObject();
        }

        private void _initializeObject()
        {
            MinimumSize = new Size(Width, 300);
            MaximumSize = new Size(Width, 800);
            cmdCancel.Location = cmdOk.Location;

            TaskUIs = new VisualComponent[Max_Task];

            TaskUIs[0] = new VisualComponent { Box = pnlProgress,  Message = lblMsg,  Progress = pbrProgress,  Percentage = lblPercent,  Counter = lblCounter  };
            TaskUIs[1] = new VisualComponent { Box = pnlProgress1, Message = lblMsg1, Progress = pbrProgress1, Percentage = lblPercent1, Counter = lblCounter1 };
            TaskUIs[2] = new VisualComponent { Box = pnlProgress2, Message = lblMsg2, Progress = pbrProgress2, Percentage = lblPercent2, Counter = lblCounter2 };

            TaskUIs[1].Box.Visible = false;
            TaskUIs[2].Box.Visible = false;
        }

        private static string _formatElapsed(TimeSpan ts)
            => $"{(int)ts.TotalHours:00}:{ts.Minutes:00}:{ts.Seconds:00}";

        private void tmrClock_Tick(object sender, EventArgs e)
        {
            var elapsed = DateTime.Now - m_StartTime;
            lblElapse.Text = _formatElapsed(elapsed);

            if (pbrProgress.Maximum > 0 && pbrProgress.Value > 0)
            {
                var timeLeft = TimeSpan.FromSeconds((pbrProgress.Maximum / (double)pbrProgress.Value - 1d) * elapsed.TotalSeconds);
                lblTimeLeft.Text = _formatElapsed(timeLeft);
                lblEnd.Text = DateTime.Now.Add(timeLeft).ToString("HH:mm:ss");
            }
            else
            {
                lblTimeLeft.Text = "00:00:00";
            }
        }

        private void FProgressDialog_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (m_LogPrompt && lvwLog.Items.Count > 0)
            {
                var result = MessageBox.Show("Want to save log?", Text, MessageBoxButtons.YesNo);
                // TODO: implement log save if result == DialogResult.Yes
            }
        }

        private void FProgressDialog_Load(object sender, EventArgs e)
        {
            tmrClock.Interval = Timer_Interval;
        }

        private void _setButtonState(bool starting)
        {
            if (m_Abortable)
            {
                cmdCancel.Visible = starting;
                cmdOk.Visible = !starting;
            }
            else
            {
                cmdCancel.Visible = false;
                cmdOk.Enabled = !starting;
            }
        }

        private void cmdCancel_Click(object sender, EventArgs e)
        {
            m_Aborting = true;
            cmdCancel.Visible = false;
            cmdOk.Visible = true;
            cmdOk.Enabled = true;
        }

        private void cmdOk_Click(object sender, EventArgs e) => Close();

        bool IProgressMon.Abortable { set => m_Abortable = value; }
        bool IProgressMon.IsAborting => m_Aborting;
        bool IProgressMon.AutoClose  { set => m_AutoClose = value; }

        private void _doShowTaskPanel(int index, bool isVisible)
        {
            if (TaskUIs[index].Box.Visible == isVisible) return;

            var logAnchor    = lvwLog.Anchor;
            var statusAnchor = pnlStatus.Anchor;
            pnlStatus.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            lvwLog.Anchor    = AnchorStyles.Bottom | AnchorStyles.Left;

            TaskUIs[index].Box.Visible = isVisible;
            if (isVisible)
            {
                Height += TaskUIs[index].Box.Height + 2 * Panel_Gap;
                var loc = TaskUIs[index - 1].Box.Location;
                loc.Y += TaskUIs[index - 1].Box.Height + Panel_Gap;
                TaskUIs[index].Box.Location = loc;
            }
            else
            {
                Height -= TaskUIs[index].Box.Height + 2 * Panel_Gap;
            }

            lvwLog.Anchor    = logAnchor;
            pnlStatus.Anchor = statusAnchor;
        }

        private void _doSetMsg(int index, string value)
        {
            TaskUIs[index].Message.Text = value;
            Refresh();
        }

        void IProgressMon.SetMsg(string value, int index = 0)
        {
            if (InvokeRequired) Invoke(() => _doSetMsg(index, value));
            else _doSetMsg(index, value);
        }

        private void _doSetRange(int index, float minVal, float maxVal)
        {
            TaskUIs[index].Progress.Minimum = (int)Math.Round(minVal);
            TaskUIs[index].Progress.Maximum = (int)Math.Round(maxVal);
            TaskUIs[index].Counter.Text    = string.Empty;
            TaskUIs[index].Percentage.Text = string.Empty;
        }

        void IProgressMon.SetRange(float minVal, float maxVal, int index = 0)
        {
            if (InvokeRequired) Invoke(() => _doSetRange(index, minVal, maxVal));
            else _doSetRange(index, minVal, maxVal);
        }

        private void _doSetStart(int index)
        {
            var ui = TaskUIs[index];
            ui.Progress.Value  = 0;
            ui.Counter.Text    = $"{ui.Progress.Minimum}/{ui.Progress.Maximum}";
            ui.Percentage.Text = "0%";

            if (index == 0)
            {
                lblBeg.Text    = DateTime.Now.ToString("HH:mm:ss");
                lblEnd.Text    = string.Empty;
                m_StartTime    = DateTime.Now;
                _setButtonState(true);
                tmrClock.Enabled = true;
            }
            else
            {
                _doShowTaskPanel(index, true);
            }
        }

        void IProgressMon.SetStart(int index = 0)
        {
            if (InvokeRequired) Invoke(() => _doSetStart(index));
            else _doSetStart(index);
        }

        private void _doSetValue(int index, float value)
        {
            var ui = TaskUIs[index];
            ui.Progress.Value = (int)Math.Round(value);
            ui.Counter.Text   = $"{value}/{ui.Progress.Maximum}";
        }

        void IProgressMon.SetValue(float value, int index = 0)
        {
            if (InvokeRequired) Invoke(() => _doSetValue(index, value));
            else _doSetValue(index, value);
        }

        private void _doSetFinish(int index)
        {
            var ui = TaskUIs[index];
            ui.Progress.Value  = ui.Progress.Maximum;
            ui.Counter.Text    = $"{ui.Progress.Maximum}/{ui.Progress.Maximum}";
            ui.Percentage.Text = "100%";

            if (index == 0)
            {
                tmrClock.Enabled = false;
                _setButtonState(false);
                if (m_AutoClose) Close();
            }
            else
            {
                _doShowTaskPanel(index, false);
            }
        }

        void IProgressMon.SetFinish(int index = 0)
        {
            if (InvokeRequired) Invoke(() => _doSetFinish(index));
            else _doSetFinish(index);
        }

        private void _doAdvance(int index, int stepSize)
        {
            var ui = TaskUIs[index];
            if (ui.Progress.Value + stepSize < ui.Progress.Maximum)
            {
                ui.Progress.Value += stepSize;
                ui.Percentage.Text = $"{ui.Progress.Value / (double)ui.Progress.Maximum:0%}";
                ui.Counter.Text    = $"{ui.Progress.Value}/{ui.Progress.Maximum}";
            }
            else
            {
                _doSetFinish(index);
            }
        }

        void IProgressMon.Advance(int index = 0)
        {
            if (InvokeRequired) Invoke(() => _doAdvance(index, 1));
            else _doAdvance(index, 1);
        }

        void IProgressMon.Skip(int stepSize, int index = 0)
        {
            if (InvokeRequired) Invoke(() => _doAdvance(index, stepSize));
            else _doAdvance(index, stepSize);
        }

        void IProgressMon.SetAbort()
        {
            if (InvokeRequired) Invoke(() => cmdOk.Enabled = true);
            else cmdOk.Enabled = true;
        }

        private void _doLogMsg(string value)
        {
            var item = lvwLog.Items.Add(DateTime.Now.ToString("HH:mm:ss"));
            item.SubItems.Add(value);
            item.EnsureVisible();
        }

        void IProgressMon.LogMsg(string msg)
        {
            if (InvokeRequired) Invoke(() => _doLogMsg(msg));
            else _doLogMsg(msg);
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool LogPrompt { set => m_LogPrompt = value; }
    }
}

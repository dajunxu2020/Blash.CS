using System.ComponentModel;
using WPSNET.Common;

namespace Blash
{
    public partial class FShutdown
    {
        private int m_CountDownTicks;
        private int m_SnoozeTicks;

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public int Delay { get; set; } = 300;

        public FShutdown()
        {
            InitializeComponent();
        }

        private void cmdSet_Click(object sender, EventArgs e)
        {
            m_SnoozeTicks = cboDelays.Text.ToInt(0) * 60;
            m_CountDownTicks = 0;
            Hide();
        }

        private void _setupDelays()
        {
            cboDelays.Items.Clear();
            for (int i = 1; i <= 6; i++)
                cboDelays.Items.Add(i * 15);
            cboDelays.SelectedIndex = 0;
        }

        private void FShutdown_Load(object sender, EventArgs e) => _setupDelays();

        public void StartCountdown()
        {
            tmrCountDown.Enabled = true;
            tmrCountDown.Interval = 1000;
            m_CountDownTicks = Delay;
            m_SnoozeTicks = 0;
        }

        private void _stopTimer()
        {
            tmrCountDown.Stop();
            tmrCountDown.Enabled = false;
        }

        private void tmrCountDown_Tick(object sender, EventArgs e)
        {
            if (m_SnoozeTicks > 0)
            {
                if (--m_SnoozeTicks == 0)
                {
                    m_CountDownTicks = Delay;
                    Show();
                }
            }
            else if (m_CountDownTicks > 0)
            {
                --m_CountDownTicks;
                lblCountdown.Text = $"{m_CountDownTicks / 60} Mins {m_CountDownTicks % 60} Secs";
            }
            else
            {
                _stopTimer();
                Hide();
                Application.SetSuspendState(PowerState.Hibernate, true, false);
            }
        }

        private void cmdCancel_Click(object sender, EventArgs e)
        {
            _stopTimer();
            Close();
        }
    }
}
using System.Drawing;
using System.Threading;
using WPSNET.Common;
using Timer = System.Threading.Timer;

namespace Blash
{
    public delegate void DrawObjectDelegate(Color foreColor, Color backColor);

    public class BlinkWnd
    {
        private Color m_DefaultBackColor = Color.FromKnownColor(KnownColor.ButtonFace);
        private Color m_HilightBackColor = Color.YellowGreen;
        private Color m_DefaultForeColor = Color.FromKnownColor(KnownColor.WindowText);
        private Color m_HilightForeColor = Color.White;

        private readonly int m_Period;
        private readonly Timer m_Timer;
        private readonly DrawObjectDelegate m_DrawObjectInvoker;

        private int m_BlinkCount = 5;
        private int m_CountDown;

        public int FlashCount
        {
            get => m_BlinkCount;
            set => m_BlinkCount = value;
        }

        public BlinkWnd(DrawObjectDelegate setColorInvoker, int period = 500)
        {
            m_DrawObjectInvoker = setColorInvoker;
            m_Period = period;
            m_Timer = new Timer(_toggleColor, null, Timeout.Infinite, Timeout.Infinite);
        }

        ~BlinkWnd()
        {
            m_Timer.Dispose();
        }

        private void _toggleColor(object state)
        {
            if (m_CountDown % 2 == 0)
                m_DrawObjectInvoker(m_DefaultForeColor, m_DefaultBackColor);
            else
                m_DrawObjectInvoker(m_HilightForeColor, m_HilightBackColor);

            if (m_CountDown > 0)
                m_CountDown--;
            else
                Stop();
        }

        public void Start()
        {
            m_CountDown = m_BlinkCount * 2;
            m_Timer.Change(0, m_Period);
        }

        public void Stop()
        {
            try { m_Timer.Change(Timeout.Infinite, Timeout.Infinite); } catch { }
        }

        public void SetHilightBackColor(Color hilightColor) => m_HilightBackColor = hilightColor;

        public void SetDefaultBackColor(Color defaultColor) => m_DefaultBackColor = defaultColor;
    }
}

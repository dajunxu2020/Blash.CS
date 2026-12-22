using System;
using System.Drawing;
using System.Windows.Forms;
using WPSNET.Common;

namespace Blash
{
    internal partial class FAlert : Form, IAlert
    {
        private short m_Position;
        private short m_AlertType;
        private short m_TimeFrame;
        private string m_Symbol;
        private DateTime m_ExpireTime;

        public FAlert()
        {
            InitializeComponent();
        }

        private void FAlert_Load(object sender, EventArgs e)
        {
            xnsMins.Value = 5m;
        }

        private void cmdChart_Click(object sender, EventArgs e)
        {
            var chartUnit = default(Stock.TimeFrame);
            switch (m_TimeFrame)
            {
                case MBlash.FRAME_60MIN: chartUnit = Stock.TimeFrame.Day;   break;
                case MBlash.FRAME_05DAY: chartUnit = Stock.TimeFrame.Min10; break;
                case MBlash.FRAME_01DAY: chartUnit = Stock.TimeFrame.Hour;  break;
            }
            var chart = new FChart();
            chart.OpenChart(m_Symbol, chartUnit);
        }

        private void cmdInfo_Click(object sender, EventArgs e)
        {
            var f = new FInfo();
            ((IStockWin)f).StockName = m_Symbol;
            MBlash.OpenWindow(f, null);
        }

        private void cmdSuppress_Click(object sender, EventArgs e)
        {
            m_ExpireTime = DateTime.Now + TimeSpan.FromMinutes((double)xnsMins.Value);
            Hide();
        }

        // IAlert — explicit interface implementations

        private short AlertType { get => m_AlertType; set => m_AlertType = value; }
        short IAlert.AlertType  { get => AlertType;   set => AlertType = value; }

        DateTime IAlert.ExpireTime => m_ExpireTime;

        private new string Name
        {
            get => lblName.Text;
            set => m_Symbol = value;
        }
        string IAlert.Name { get => Name; set => Name = value; }

        private short Position { get => m_Position; set => m_Position = value; }
        short IAlert.Position  { get => Position;   set => Position = value; }

        private float Profit
        {
            get => float.Parse(lblProfit.Text.Replace("%", "")) / 100f;
            set => lblProfit.Text = value.ToString("0.0%");
        }
        float IAlert.Profit { get => Profit; set => Profit = value; }

        private decimal Target
        {
            get => decimal.Parse(txtPrice.Text);
            set => txtPrice.Text = MTools.FmtQuote(value);
        }
        decimal IAlert.Target { get => Target; set => Target = value; }

        private short TimeFrame { get => m_TimeFrame; set => m_TimeFrame = value; }
        short IAlert.TimeFrame  { get => TimeFrame;   set => TimeFrame = value; }

        private void TurnOn()
        {
            if (m_AlertType == MBlash.TRACK_BUY)
            {
                lblAction.Text = m_Position == 1 ? "BUY" : m_Position == 2 ? "BUY BUY" : "";
                BackColor = ColorTranslator.FromOle(0x80FFFF);
            }
            else if (m_AlertType == MBlash.TRACK_SELL)
            {
                lblAction.Text = m_Position == 1 ? "SELL" : m_Position == 2 ? "SELL SELL" : "";
                BackColor = ColorTranslator.FromOle(0xFFC0C0);
            }

            switch (m_TimeFrame)
            {
                case MBlash.FRAME_60MIN:  lblTime.Text = "Daily";  break;
                case MBlash.FRAME_01DAY:  lblTime.Text = "60-Min"; break;
                case MBlash.FRAME_20DAY:  lblTime.Text = "30-Min"; break;
                case MBlash.FRAME_05DAY:  lblTime.Text = "15-Min"; break;
            }

            lblName.Text = m_Symbol;
            Show(MBlash.g_BlashWin);
        }

        void IAlert.TurnOn()  => TurnOn();
        void IAlert.TurnOff() => Close();
    }
}

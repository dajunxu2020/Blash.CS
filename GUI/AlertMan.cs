using System;
using System.Collections.Generic;
using System.Threading;
using WPSNET.Common;
using Timer = System.Threading.Timer;

namespace Blash
{

    public class AlertMan
    {
        private readonly Dictionary<string, IAlert> m_Alerts = new Dictionary<string, IAlert>();
        private readonly Timer _alertTimer;

        public AlertMan()
        {
            _alertTimer = new Timer(AlertTimer_Tick, null, Timeout.Infinite, 5000);
        }

        ~AlertMan()
        {
            _alertTimer.Dispose();
        }

        private void AlertTimer_Tick(object state)
        {
            foreach (IAlert alert in m_Alerts.Values)
            {
                if (DateTime.Now > alert.ExpireTime)
                    alert.TurnOn();
            }
        }

        public void DeleteAlert(string name)
        {
            if (m_Alerts.TryGetValue(name, out IAlert alert))
            {
                alert.TurnOff();
                m_Alerts.Remove(name);
            }
        }

        private void SaveAlert(short id, short action, short timeFrame, decimal price, short position, float profit)
        {
        }

        public short CreateAlert(string name, short alertType, float price, float profit, short position, short timeFrame, short id = 0)
        {
            if (!m_Alerts.TryGetValue(name, out IAlert alert))
            {
                alert = new FAlert();
                m_Alerts[name] = alert;
            }
            alert.Name = name;
            alert.Position = position;
            alert.Profit = profit;
            alert.Target = (decimal)price;
            alert.TimeFrame = timeFrame;
            alert.AlertType = alertType;
            return default;
        }
    }
}

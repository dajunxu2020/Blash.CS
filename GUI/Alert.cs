using System;
using WPSNET.Common;

namespace Blash
{

    public enum AlertMessages
    {
        HitPrice = 1,
        ApproachResistent = 2,
        ApproachSupport = 3,
        BreakResistent = 4,
        BreakSupport = 5
    }

    public enum AlertMethods
    {
        Text = 0x1,
        PopUp = 0x2,
        Email = 0x4,
        Voice = 0x8
    }

    public enum AlertTriggers
    {
        TargetLong = 1,
        TargetShort = 2,
        PriceLevel = 3
    }

    public class Alert
    {
        public int ID { get; }
        public string Symbol { get; }
        public AlertMethods Method { get; }
        public AlertTriggers Trigger { get; }
        public bool Enabled { get; set; }
        public int RepeatInterval { get; set; }

        public Alert(AlertMethods method, AlertTriggers trigger, string symbol)
        {
            Method = method;
            Trigger = trigger;
            Symbol = symbol;
        }

        public virtual void SetData(object data) { }

        public void Show(int duration = 0) { }

        public void Hide() { }
    }

    interface IAlert
    {
        string Name { get; set; }
        decimal Target { get; set; }
        short AlertType { get; set; }
        float Profit { get; set; }
        short Position { get; set; }
        short TimeFrame { get; set; }
        DateTime ExpireTime { get; }
        void TurnOn();
        void TurnOff();
    }
}

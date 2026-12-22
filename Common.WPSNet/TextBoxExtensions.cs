using System.Collections.Concurrent;
using WPSNET.UI;

namespace WPSNET.Common
{
    public static class TextBoxExtensions
    {
        private static readonly ConcurrentDictionary<TextBox, System.Windows.Forms.Timer> _timers = new();

        public static void OnTextChangedDebounce(this TextBox textBox, Action action, int interval = 1000)
        {
            var timer = _timers.GetOrAdd(textBox, _ =>
            {
                var t = new System.Windows.Forms.Timer { Interval = interval };
                t.Tick += (s, args) =>
                {
                    t.Stop();
                    using (new WaitCursor())
                    {
                        action();
                    }
                };
                return t;
            });
            timer.Stop();
            timer.Start();
        }

        //AQ added below 9 lines
        public static void AllowIDOnly(this TextBox textBox)
        {
            textBox.KeyPress += (s, e) =>
            {
                if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
                {
                    e.Handled = true;
                }
            };
        }
    }
}

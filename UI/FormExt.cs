using System.Windows.Forms;

namespace UI
{
    public class FormExt : Form
    {
        public static Form MdiOwner { get; set; }

        protected override void WndProc(ref Message m)
        {
            const int WM_NCLBUTTONDBLCLK = 0xA3;
            if (m.Msg == WM_NCLBUTTONDBLCLK)
            {
                if (MdiParent is null)
                {
                    ShowInTaskbar = false;
                    MdiParent = MdiOwner;
                }
                else
                {
                    ShowInTaskbar = true;
                    MdiParent = null;
                }
            }
            else
            {
                base.WndProc(ref m);
            }
        }
    }
}

using System;
using System.Windows.Forms;

namespace WPSNET.UI
{
    // using (new WaitCursor()) { /* long process */ }
    // using (new WaitCursor(disableForm: true)) { /* long process */ }
    public class WaitCursor : IDisposable
    {
        private readonly Form? _form;

        public WaitCursor(bool disableForm = false)
        {
            if (disableForm)
            {
                _form = Form.ActiveForm;
                if (_form != null) _form.Enabled = false;
            }
            this.IsWaitCursor = true;
        }

        public void Dispose()
        {
            this.IsWaitCursor = false;
            if (_form != null) _form.Enabled = true;
        }

        public bool IsWaitCursor
        {
            get
            {
                return Application.UseWaitCursor;
            }
            set
            {
                if (Application.UseWaitCursor != value)
                {
                    Application.UseWaitCursor = value;
                    Cursor.Current = value ? Cursors.WaitCursor : Cursors.Default;
                }
            }
        }

    }
}
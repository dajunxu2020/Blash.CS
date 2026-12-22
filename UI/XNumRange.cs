using System.ComponentModel;
using System.Diagnostics;

namespace UI
{
    public partial class XNumRange : UserControl
    {

        private void chkMax_CheckStateChanged(object eventSender, EventArgs eventArgs)
        {
            xnsMax.Enabled = chkMax.CheckState == CheckState.Checked;
        }

        private void chkMin_CheckStateChanged(object eventSender, EventArgs eventArgs)
        {
            xnsMin.Enabled = xnsMin.Value == (decimal)CheckState.Checked;
        }

        private void XNumRange_Resize(object eventSender, EventArgs eventArgs)
        {
            const short MIN_WI = 160;
            int OneUnit;
            float FrameWidth;
            OneUnit = 2;
            FrameWidth = ClientRectangle.Width - 2 * OneUnit;
            FrameWidth = FrameWidth < MIN_WI ? MIN_WI : FrameWidth;
            Width = (int)Math.Round(FrameWidth + 2 * OneUnit);
            Height = fraNumRange.Height + 2 * OneUnit;
            fraNumRange.SetBounds(OneUnit, OneUnit, (int)Math.Round(FrameWidth), 0, BoundsSpecified.X | BoundsSpecified.Y | BoundsSpecified.Width);
            FrameWidth = FrameWidth - 2 * OneUnit;

            xnsMin.Left = chkMin.Left + chkMin.Width + OneUnit;
            xnsMin.Top = chkMin.Top;
            xnsMin.Width = (int)Math.Round((double)FrameWidth * 0.25d);


            xnsMax.Left = (int)Math.Round((double)FrameWidth * 0.7d);
            xnsMax.Width = (int)Math.Round((double)FrameWidth * 0.25d);
            xnsMax.Top = chkMin.Top;

            chkMax.SetBounds(xnsMax.Left - OneUnit - chkMax.Width, chkMin.Top, 0, 0, BoundsSpecified.X | BoundsSpecified.Y);

        }

        public void InitRange(decimal MinVal, decimal MaxVal, decimal Increment)
        {
            xnsMin.Increment = Increment;
            xnsMin.Minimum = MinVal;
            xnsMin.Maximum = MaxVal;
            xnsMin.Value = MinVal;

            xnsMax.Increment = Increment;
            xnsMax.Minimum = MinVal;
            xnsMax.Maximum = MaxVal;
            xnsMax.Value = MaxVal;
        }

        public bool UseMax
        {
            get
            {
                bool UseMaxRet = default;
                UseMaxRet = chkMax.CheckState == CheckState.Checked;
                return UseMaxRet;
            }
        }

        public bool UseMin
        {
            get
            {
                bool UseMinRet = default;
                UseMinRet = chkMin.CheckState == CheckState.Checked;
                return UseMinRet;
            }
        }


        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public decimal Max
        {
            get
            {
                return xnsMax.Value;
            }
            set
            {
                xnsMax.Value = value;
            }
        }


        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public decimal Min
        {
            get
            {
                return xnsMin.Value;
            }
            set
            {
                xnsMin.Value = value;
            }
        }


        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string Title
        {
            get
            {
                return fraNumRange.Text;
            }
            set
            {
                fraNumRange.Text = value;
            }
        }

        // UPGRADE_ISSUE: UserControl event UserControl.Show was not upgraded. Click for more: 'ms-help://MS.VSCC.v80/dv_commoner/local/redirect.htm?keyword="ABD9AF39-7E24-4AFF-AD8D-3675C1AA3054"'
        private void UserControl_Show()
        {
            Debug.Assert(chkMin.CheckState == CheckState.Checked, "");
            Debug.Assert(chkMax.CheckState == CheckState.Checked, "");
        }

        private void xnsMax_ValueChanged(object sender, EventArgs e)
        {

        }

        private void xnsMin_ValueChanged(object sender, EventArgs e)
        {

        }
    }
}
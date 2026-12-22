using System.ComponentModel;

namespace UI
{

    public partial class XDateRange : UserControl
    {

        public event ChangeEventHandler Change;

        public delegate void ChangeEventHandler(object Sender, EventArgs e);

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string Caption
        {
            get
            {
                string CaptionRet = default;
                CaptionRet = fraTitle.Text;
                return CaptionRet;
            }
            set
            {
                fraTitle.Text = value;
            }
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public DateTime BegDate
        {
            get
            {

                DateTime d = chkBegDate.CheckState == CheckState.Checked ? dtpDate1.Value : dtpDate1.MinDate;
                return d.Date;
            }
            set
            {
                if (chkBegDate.CheckState == CheckState.Checked)
                {
                    if (dtpDate1.Value == value)
                    {
                        return;
                    }
                    Change?.Invoke(this, null);
                }
                else
                {
                    chkBegDate.CheckState = CheckState.Checked;
                }
                dtpDate1.Value = value;
            }
        }


        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public DateTime EndDate
        {
            get
            { 
                DateTime d = chkEndDate.CheckState == CheckState.Checked ? dtpDate2.Value : dtpDate2.MaxDate;
                return d.Date;
            }
            set
            {
                if (chkEndDate.CheckState == CheckState.Checked)
                {
                    if (dtpDate2.Value == value)
                    {
                        return;
                    }
                    Change?.Invoke(this, null);
                }
                else
                {
                    chkEndDate.CheckState = CheckState.Checked;
                }
                dtpDate2.Value = value;
            }
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public DateTime MaxDate
        {
            get
            {
                return dtpDate2.MaxDate;
            }
            set
            {
                if (value > DateTimePicker.MaximumDateTime)
                {
                    return;
                }

                dtpDate1.MaxDate = value;
                dtpDate2.MaxDate = value;
            }
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public DateTime MinDate
        {
            get
            {
                return dtpDate1.MinDate;
            }
            set
            {
                if (value < DateTimePicker.MinimumDateTime)
                {
                    return;
                }
                dtpDate1.MaxDate = dtpDate2.MaxDate;
                dtpDate1.MinDate = value;
                dtpDate1.Value = value;
                dtpDate2.MinDate = value;
            }
        }

        /* TODO ERROR: Skipped IfDirectiveTrivia
        #If DONOT_COMPILE Then
        *//* TODO ERROR: Skipped DisabledTextTrivia
            'UPGRADE_WARNING: Event chkBegDate.CheckStateChanged may fire when form is initialized. Click for more: 'ms-help://MS.VSCC.v80/dv_commoner/local/redirect.htm?keyword="88B12AE1-6DE0-48A0-86F1-60C0686C026A"'
            Private Sub chkBegDate_CheckStateChanged(ByVal eventSender As System.Object, ByVal eventArgs As System.EventArgs) Handles chkBegDate.CheckStateChanged
                RaiseEvent Change(Me, Nothing)
            End Sub

            'UPGRADE_WARNING: Event chkEndDate.CheckStateChanged may fire when form is initialized. Click for more: 'ms-help://MS.VSCC.v80/dv_commoner/local/redirect.htm?keyword="88B12AE1-6DE0-48A0-86F1-60C0686C026A"'
            Private Sub chkEndDate_CheckStateChanged(ByVal eventSender As System.Object, ByVal eventArgs As System.EventArgs) Handles chkEndDate.CheckStateChanged
                RaiseEvent Change(Me, Nothing)
            End Sub
        *//* TODO ERROR: Skipped EndIfDirectiveTrivia
        #End If
        */
        private void dtpDate1_ValueChanged(object eventSender, EventArgs eventArgs)
        {
            dtpDate2.MinDate = dtpDate1.Value;
            Change?.Invoke(this, null);
        }

        private void dtpDate2_ValueChanged(object eventSender, EventArgs eventArgs)
        {
            dtpDate1.MaxDate = dtpDate2.Value;
            Change?.Invoke(this, null);
        }

        private void UserControl_Initialize()
        {
            // dtpDate2.MaxDate = DateTimePicker.MaximumDateTime()
            // dtpDate1.MinDate = DateTimePicker.MinimumDateTime()
        }

        private void XDateRange_Resize(object eventSender, EventArgs eventArgs)
        {
            const short szSensor = 4;

            const short szHorzH = 45;
            const short szHorzW = 373;

            const short szVertH = 69;
            const short szVertW = 189;

            const short szBorder = 1;

            if (Height < szHorzH + szSensor | Width > szHorzW - szSensor)
            {
                Width = szHorzW;
                Height = szHorzH;
                fraTitle.SetBounds(szBorder, szBorder, szHorzW - 2 * szBorder, szHorzH - 2 * szBorder);
                chkEndDate.SetBounds(200, chkBegDate.Top, 0, 0, BoundsSpecified.X | BoundsSpecified.Y);
                dtpDate2.SetBounds(272, dtpDate1.Top, 0, 0, BoundsSpecified.X | BoundsSpecified.Y);
            }
            else
            {
                Width = szVertW;
                Height = szVertH;
                fraTitle.SetBounds(szBorder, szBorder, szVertW - 2 * szBorder, szVertH - 2 * szBorder);
                chkEndDate.SetBounds(chkBegDate.Left, 44, 0, 0, BoundsSpecified.X | BoundsSpecified.Y);
                dtpDate2.SetBounds(dtpDate1.Left, 40, 0, 0, BoundsSpecified.X | BoundsSpecified.Y);
            }
        }


    }
}
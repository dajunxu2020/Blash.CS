using System.ComponentModel;

namespace UI
{
    public partial class XFinanceTerm : UserControl
    {


        // UPGRADE_NOTE: Rate was upgraded to Rate_Renamed. Click for more: 'ms-help://MS.VSCC.v80/dv_commoner/local/redirect.htm?keyword="A9E4979A-37FA-4718-9994-97DD76ED70A7"'
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public float Rate
        {
            get
            {
                float Rate_RenamedRet = default;
                float CompRate, SnglRate;
                if (NumSubTerms > 1)
                {
                    float.TryParse(txtRate.Text, out float compRateInput);
                CompRate = 1f + compRateInput / 100f;
                    SnglRate = (float)(Math.Log((double)CompRate) / NumSubTerms);
                    Rate_RenamedRet = (float)(Math.Exp((double)SnglRate) - 1d);
                }
                else if (float.TryParse(txtRate.Text, out float rateVal))
                {
                    Rate_RenamedRet = rateVal / 100f;
                }

                return Rate_RenamedRet;
            }
            set
            {
                txtRate.Text = value > 0f ? $"{value * 100f}" : "0";
            }
        }


        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public int NumTerms
        {
            get
            {
                int NumTermsRet = default;
                if (int.TryParse(txtTerms.Text, out int termsVal))
                {
                    NumTermsRet = termsVal * NumSubTerms;
                }

                return NumTermsRet;
            }
            set
            {
                txtTerms.Text = value > 0 ? $"{value}" : "0";
            }
        }


        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public int NumSubTerms
        {
            get
            {
                int NumSubTermsRet = default;
                if (int.TryParse(txtSubTerms.Text, out int subTermsVal))
                {
                    NumSubTermsRet = subTermsVal;
                }
                else
                {
                    NumSubTermsRet = 1;
                }

                return NumSubTermsRet;
            }
            set
            {
                txtTerms.Text = value > 1 ? $"{value}" : "1";
            }
        }


        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public decimal Amount
        {
            get
            {
                decimal AmountRet = default;
                if (decimal.TryParse(txtAmt.Text, out decimal amtVal))
                {
                    AmountRet = amtVal;
                }

                return AmountRet;
            }
            set
            {
                txtAmt.Text = value.ToString("#0.00");
            }
        }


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
    }
}
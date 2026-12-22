using System.Windows.Forms;


namespace Blash
{
    internal partial class FTools : Form
    {
        private void FTools_Load(object sender, EventArgs e)
        {
            xftInvest.Caption   = "Invest";
            xftWithdraw.Caption = "Withdraw";
            xftInvest.NumTerms  = 15;
            xftInvest.Rate      = 0.1f;
            xftWithdraw.Rate    = 0.08f;
        }

        private void cmdClose_Click(object sender, EventArgs e) => Close();

        private decimal a_CalcAmt(float rate, int numMonths, decimal investAmt, decimal withdrawAmt, decimal baseAmt, bool noPrint = false)
        {
            decimal amt  = baseAmt;
            decimal cost = baseAmt;
            for (int i = 0; i < numMonths; i++)
            {
                cost += investAmt;
                amt   = (decimal)((float)(amt - withdrawAmt + investAmt) + (float)amt * rate);
                if (!noPrint)
                    a_PrintAmt(amt, cost);
            }
            return amt;
        }

        private void a_PrintAmt(decimal amt, decimal investAmt)
        {
            short mo   = (short)(lvwOutput.Items.Count + 1);
            var item   = lvwOutput.Items.Add($"K{mo}", mo.ToString(), "");
            MTools.AddSubItem(item, 1, amt.ToString("#0.00"));
            MTools.AddSubItem(item, 2, investAmt.ToString("#0.00"));
            MTools.AddSubItem(item, 3, (amt - investAmt).ToString("#0.00"));
        }

        private void cmdCalc_Click(object sender, EventArgs e)
        {
            lvwOutput.Items.Clear();
            decimal amt = a_CalcAmt(xftInvest.Rate, xftInvest.NumTerms, xftInvest.Amount, 0m, decimal.Parse(txtBaseAmt.Text));
            a_CalcAmt(xftWithdraw.Rate, xftWithdraw.NumTerms, 0m, xftWithdraw.Amount, amt);
        }

        private void cmdConverge_Click(object sender, EventArgs e)
        {
            decimal baseAmt = a_CalcAmt(xftInvest.Rate, xftInvest.NumTerms, xftInvest.Amount, 0m, decimal.Parse(txtBaseAmt.Text), true);

            decimal payoutAmt = baseAmt / xftWithdraw.NumTerms;
            decimal amtDiff   = payoutAmt / 2m;
            decimal amtLeft   = 0m;
            do
            {
                if (amtLeft >= 0m)
                {
                    payoutAmt += amtDiff;
                }
                else
                {
                    amtDiff   /= 2m;
                    payoutAmt -= amtDiff;
                }
                amtLeft = a_CalcAmt(xftWithdraw.Rate, xftWithdraw.NumTerms, 0m, payoutAmt, baseAmt, true);
            }
            while ((double)amtDiff > 0.00001d && Math.Abs(amtLeft) > 1m);

            xftWithdraw.Amount = payoutAmt;
        }
    }
}

using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using DBExt;
using WPSNET.Common;

namespace Blash
{

    public partial class FOption
    {

        public class UnixTime
        {
            private readonly long _epoch;
            public UnixTime(string s) => _epoch = long.Parse(s);

            public override string ToString() => DataProvider.UnixTimestampToDate(_epoch.ToString()).ISO8601();
            public DateTime Value => DataProvider.UnixTimestampToDate(_epoch.ToString());
            public string Epoach => _epoch.ToString();
        }


        private List<StockOption> m_ChainList;
        private List<float> m_Strikes;
        private bool m_Initialized;
        private int m_SetupCalled = 0;

        private Blash.Security m_Security;
        // Private m_DpIV As DpIVolatility
        private const int Index_ExpDate = 0;
        private const int Index_Days = 1;
        private const int Index_Strike = 2;
        private const int Index_Ask = 3;
        private const int Index_Bid = 4;
        private const int Index_Price = 5;
        private const int Index_OpenInt = 6;
        private const int Index_Volume = 7;
        private const int Index_Value = 8;
        private const int Index_Cost = 9;
        private const int Index_Ratio = 10;

        public FOption()
        {
            InitializeComponent();
        }

        private DateTime _getExpDate()
        {
            UnixTime ut = (UnixTime)cboExpDate.SelectedItem;
            if (ut is null)
            {
                return default;
            }
            else
            {
                return ut.Value;
            }
        }

        public void SetData(string symbol)
        {
            m_Security = SecurityCache.Security(symbol);
            txtSymbol.Text = symbol;
        }

        private void cmdClose_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void cmdYahoo_Click(object sender, EventArgs e)
        {
            MTools.OpenHtmInBrowser($"http://finance.yahoo.com/q/op?s={txtSymbol.Text}&m={_getExpDate():yyyy-MM}");
        }

        // function strikev(obj) {
        // v = parseFloat(obj.value);
        // if (v<50) return 2.5;
        // if (v<=200) return 5;
        // return 10;
        // }
        private void _setupStrikeRange_(float minStrike, float MaxStrike)
        {
            /* TODO ERROR: Skipped IfDirectiveTrivia
            #If 0 Then
            *//* TODO ERROR: Skipped DisabledTextTrivia
                    Dim v As Single = (minStrike + MaxStrike) / 2
                    Dim increment As Single
                    If v < 20 Then
                        increment = 0.5
                        nudMinStrike.DecimalPlaces = 2
                        nudMaxStrike.DecimalPlaces = 2
                    ElseIf v < 100 Then
                        increment = 1
                        nudMinStrike.DecimalPlaces = 2
                        nudMaxStrike.DecimalPlaces = 2
                    ElseIf v <= 200 Then
                        increment = 5
                        nudMinStrike.DecimalPlaces = 1
                        nudMaxStrike.DecimalPlaces = 1
                    Else
                        increment = 10
                        nudMinStrike.DecimalPlaces = 0
                        nudMaxStrike.DecimalPlaces = 0
                    End If
                    nudMinStrike.Minimum = minStrike
                    nudMinStrike.Maximum = MaxStrike
                    nudMinStrike.Value = minStrike

                    nudMaxStrike.Minimum = minStrike
                    nudMaxStrike.Maximum = MaxStrike
                    nudMaxStrike.Value = MaxStrike
            *//* TODO ERROR: Skipped EndIfDirectiveTrivia
            #End If
            */
        }

        private void _setupExpDates(ComboBox cbo, List<DateTime> expDateList)
        {
            cbo.Items.Clear();
            foreach (var d in expDateList)
                cbo.Items.Add(d.ToString("MMM d,yyyy"));
        }

        private void _setupStrikes(ComboBox cbo, List<float> strikeList)
        {
            cbo.Items.Clear();
            foreach (var s in strikeList)
                cbo.Items.Add(s.ToString("#0.0"));
        }

        private void _getOptionChains(string symbol)
        {
            DpYahoo dp = (DpYahoo)DataSites.GetDataProvider(DataSite.Yahoo);

            Cursor = Cursors.WaitCursor;

            UnixTime ut = (UnixTime)cboExpDate.SelectedItem;

            string timeStamp = null;

            if (ut is not null)
            {
                timeStamp = ut.Epoach;
            }

            YahooOptionChain yc = (YahooOptionChain)dp.GetInfo("OPTIONCHAIN", symbol, timeStamp);

            m_ChainList = yc.OptionChain;

            var expDates = new List<DateTime>();
            var volumes = new List<int>();
            var openInts = new List<int>();

            m_Strikes = new List<float>();

            foreach (StockOption yod in m_ChainList)
            {
                if (yod.ExpirationDate == default)
                {
                    continue;
                }
                if (!expDates.Contains(yod.ExpirationDate))
                {
                    expDates.Add(yod.ExpirationDate);
                }
                if (!m_Strikes.Contains(yod.Strike))
                {
                    m_Strikes.Add(yod.Strike);
                }
                if (!volumes.Contains((int)Math.Round(yod.Volume)))
                {
                    volumes.Add((int)Math.Round(yod.Volume));
                }
                if (!openInts.Contains(yod.OpenInt))
                {
                    openInts.Add(yod.OpenInt);
                }
            }

            m_Strikes.Sort();
            expDates.Sort();

            volumes.Sort();
            openInts.Sort();

            nudExcludeVolume.Value = volumes[(int)Math.Round(volumes.Count * 0.1d)];
            nudExcludeOpenInt.Value = openInts[(int)Math.Round(openInts.Count * 0.1d)];

            _setupExpDates(cboMinExpDates, expDates);
            cboMinExpDates.SelectedIndex = 0;
            _setupExpDates(cboMaxExpDates, expDates);
            cboMaxExpDates.SelectedIndex = cboMaxExpDates.Items.Count - 1;

            _setupStrikes(cboMinStrikes, m_Strikes);
            _setupStrikes(cboMaxStrikes, m_Strikes);

            _setupStrikeRange();

            if (string.IsNullOrEmpty(timeStamp))
            {
                _setupExpDate(yc.ExpirationDateList);
                if (yc.ExpirationDateList.Count > 0)
                {
                    cboExpDate.SelectedIndex = 0;
                }
            }

            Cursor = Cursors.Default;


        }

        private void _setupStrikeRange()
        {

            if (m_Strikes is null || m_Strikes.Count == 0)
            {
                return;
            }

            int numOutMoney = (int)Math.Round(m_Strikes.Count * 0.05d);
            if (numOutMoney < 2)
            {
                numOutMoney = 2;
            }
            else if (numOutMoney > 10)
            {
                numOutMoney = 10;
            }
            int numInMoney = numOutMoney * 3;

            int index;
            int minIndex, maxIndex;

            if (optCalls.Checked)
            {
                index = _findIndexAbove((float)nudPrice.Value, m_Strikes);
                minIndex = index - numInMoney;
                maxIndex = index + numOutMoney;
            }
            else
            {
                index = _findIndexBelow((float)nudPrice.Value, m_Strikes);
                minIndex = index - numOutMoney;
                maxIndex = index + numInMoney;
            }

            if (minIndex < 0)
            {
                minIndex = 0;
            }
            if (maxIndex > m_Strikes.Count - 1)
            {
                maxIndex = m_Strikes.Count - 1;
            }

            cboMinStrikes.SelectedIndex = minIndex;
            cboMaxStrikes.SelectedIndex = maxIndex;
        }


        private int _findIndexAbove(float val, List<float> strikes)
        {
            for (int i = 0, loopTo = strikes.Count - 1; i <= loopTo; i++)
            {
                if (strikes[i] > val)
                {
                    return i;
                }
            }
            return -1;
        }

        private int _findIndexBelow(float val, List<float> strikes)
        {
            for (int i = strikes.Count - 1; i >= 0; i -= 1)
            {
                if (strikes[i] < val)
                {
                    return i;
                }
            }
            return -1;
        }

        private bool _isInMoney(float strike)
        {
            if (optCalls.Checked)
            {
                return strike <= (float)nudPrice.Value;
            }
            else if (optPuts.Checked)
            {
                return strike >= (float)nudPrice.Value;
            }

            return default;
        }

        private void _setupOptionList()
        {

            if (!m_Initialized)
            {
                return;
            }

            if (cboMaxExpDates.Items.Count == 0 || cboMaxStrikes.Items.Count == 0)
            {
                return;
            }

            var maxDate = DateTime.Parse(cboMaxExpDates.Items[cboMaxExpDates.SelectedIndex].ToString());
            var minDate = DateTime.Parse(cboMinExpDates.Items[cboMinExpDates.SelectedIndex].ToString());

            float maxStrike = float.Parse(cboMaxStrikes.Items[cboMaxStrikes.SelectedIndex].ToString());
            float minStrike = float.Parse(cboMinStrikes.Items[cboMinStrikes.SelectedIndex].ToString());

            lvxCalls.Items.Clear();

            ListViewItem item;
            float inactivePrice = 0f;

            foreach (StockOption yod in m_ChainList)
            {
                if (yod.ExpirationDate == default)
                {
                    continue;
                }
                if (optCalls.Checked && !yod.IsCall)
                {
                    continue;
                }
                if (optPuts.Checked && !yod.IsPut)
                {
                    continue;
                }
                if (yod.ExpirationDate > maxDate || yod.ExpirationDate < minDate)
                {
                    continue;
                }
                if (yod.Strike > maxStrike || yod.Strike < minStrike)
                {
                    continue;
                }
                if (yod.Bid == 0f)
                {
                    if (yod.Last > inactivePrice)
                    {
                        inactivePrice = yod.Last;
                    }
                }
                if (chkExcludeBid.Checked)
                {
                    if (yod.Bid == 0f && yod.Last <= (float)nudExcludeBid.Value)
                    {
                        continue;
                    }
                }
                if (chkExcludeVolume.Checked)
                {
                    if (yod.Volume <= (float)nudExcludeVolume.Value)
                    {
                        continue;
                    }
                }
                if (chkExcludeOpenInt.Checked)
                {
                    if (yod.OpenInt <= nudExcludeOpenInt.Value)
                    {
                        continue;
                    }
                }
                if (chkExcludeValue.Checked)
                {
                    if (yod.Bid <= (float)nudExcludeValue.Value && yod.Bid > 0f || yod.Last <= (float)nudExcludeValue.Value)
                    {
                        continue;
                    }
                }

                item = lvxCalls.Items.Add(yod.ExpirationDate.ToString("MMM d,yyyy"), yod.Symbol);
                if (_isInMoney(yod.Strike))
                {
                    item.BackColor = Color.LightYellow;
                }
                else
                {
                    item.BackColor = Color.Pink;
                }
                MTools.AddSubItem(item, Index_Days, $"{(yod.ExpirationDate - DateTime.Now).TotalDays:0}");
                MTools.AddSubItem(item, Index_Strike, ((decimal)yod.Strike).QuoteFormat());
                MTools.AddSubItem(item, Index_Ask,    ((decimal)yod.Ask).QuoteFormat());
                MTools.AddSubItem(item, Index_Bid,    ((decimal)yod.Bid).QuoteFormat());
                MTools.AddSubItem(item, Index_Volume, yod.Volume.ToString());
                MTools.AddSubItem(item, Index_OpenInt, yod.OpenInt.ToString());
                MTools.AddSubItem(item, Index_Price,  ((decimal)yod.Last).QuoteFormat());
                MTools.AddSubItem(item, Index_Value, "");
                MTools.AddSubItem(item, Index_Cost, "");
            }


            chkExcludeBid.Enabled = inactivePrice > 0f;
            nudExcludeBid.Enabled = inactivePrice > 0f;
            nudExcludeBid.Value = (decimal)inactivePrice;

            txtCount.Text = $"{lvxCalls.Items.Count}/{m_ChainList.Count}";

        }

        private void cmdGetPrice_Click(object sender, EventArgs e)
        {

            m_Security = SecurityCache.Security(txtSymbol.Text);
            nudPrice.Value = Convert.ToDecimal(MasterDB.GetSecurityData(m_Security.Symbol)["close"]);


            m_Initialized = false;
            _getOptionChains(txtSymbol.Text);
            m_Initialized = true;
            _setupOptionList();
        }

        private void FOption_Load(object sender, EventArgs e)
        {
            // txtSymbol.Text = "AMD"
            lvxCalls.View = View.Details;
            // m_DpIV = New DpIVolatility
            m_ChainList = new List<StockOption>();
        }

        private ListViewItem _findItem(DateTime expDate, float strike)
        {
            foreach (ListViewItem item in lvxCalls.Items)
            {
                var d = DateTime.Parse(item.SubItems[Index_ExpDate].Text);
                var s = float.Parse(item.SubItems[Index_Strike].Text);
                if (d == expDate && s == strike)
                    return item;
            }
            return null;
        }

        private void cmdCalc_Click(object sender, EventArgs e)
        {
            /* TODO ERROR: Skipped IfDirectiveTrivia
            #If False Then
            *//* TODO ERROR: Skipped DisabledTextTrivia
                    If Not m_DpIV.Login(txtSymbol.Text) Then
                        MsgBox("Failed to connect to IV website")
                        Exit Sub
                    End If

                    Me.Cursor = Cursors.WaitCursor

                    Dim ivList As List(Of OptionData)
                    Dim ht As Hashtable = New Hashtable
                    Dim expDateList As List(Of Date)
                    Dim key As Single

                    Dim item As ListViewItem

                    For Each item In lvxCalls.Items
                        key = item.SubItems(Index_Strike).Text
                        If ht.Contains(key) Then
                            expDateList = ht(key)
                        Else
                            expDateList = New List(Of Date)
                            ht.Add(key, expDateList)
                        End If
                        expDateList.Add(item.SubItems(Index_ExpDate).Text)
                    Next

                    Dim cost, ratio As Single
                    Dim spot As Single = nudPrice.Value
                    For Each key In ht.Keys
                        ivList = m_DpIV.GetInfo("Option", txtSymbol.Text, spot, key, ht(key))
                        If ivList Is Nothing Then
                            Continue For
                        End If
                        For i As Integer = 0 To ivList.Count - 1
                            item = _findItem(ivList(i).ExpDate, ivList(i).Strike)
                            If item IsNot Nothing Then
                                If optCalls.Checked Then
                                    AddSubItem(item, Index_Value, ivList(i).CallVal.ToString("0.00"))
                                    cost = ivList(i).CallVal - (spot - ivList(i).Strike)
                                    If cost > ivList(i).CallVal Then
                                        cost = ivList(i).CallVal
                                    End If
                                    ratio = cost / ivList(i).CallVal
                                Else
                                    AddSubItem(item, Index_Value, ivList(i).PutVal.ToString("0.00"))
                                    cost = ivList(i).PutVal - (ivList(i).Strike - spot)
                                    If cost > ivList(i).PutVal Then
                                        cost = ivList(i).PutVal
                                    End If
                                    ratio = cost / ivList(i).PutVal
                                End If
                                AddSubItem(item, Index_Cost, cost.ToString("0.00"))
                                AddSubItem(item, Index_Ratio, ratio.ToString("0%"))
                            End If
                        Next
                    Next

                    Me.Cursor = Cursors.Default
            *//* TODO ERROR: Skipped EndIfDirectiveTrivia
            #End If
            */
        }

        private void cboMinStrikes_SelectedIndexChanged(object sender, EventArgs e)
        {
            _setupOptionList();
        }

        private void cboMaxStrikes_SelectedIndexChanged(object sender, EventArgs e)
        {
            _setupOptionList();
        }

        private void cboMinExpDates_SelectedIndexChanged(object sender, EventArgs e)
        {
            _setupOptionList();
        }

        private void cboMaxExpDates_SelectedIndexChanged(object sender, EventArgs e)
        {
            _setupOptionList();
        }

        private void optCalls_CheckedChanged(object sender, EventArgs e)
        {
            if (m_Initialized)
            {
                m_Initialized = false;
                _setupStrikeRange();
                m_Initialized = true;
            }
            if (m_SetupCalled == 0 && m_Initialized)
            {
                _setupOptionList();
                m_SetupCalled += 1;
            }
            else
            {
                m_SetupCalled = 0;
            }
        }

        private void optPuts_CheckedChanged(object sender, EventArgs e)
        {
            if (m_Initialized)
            {
                m_Initialized = false;
                _setupStrikeRange();
                m_Initialized = true;
            }
            if (m_SetupCalled == 0 && m_Initialized)
            {
                _setupOptionList();
                m_SetupCalled += 1;
            }
            else
            {
                m_SetupCalled = 0;
            }
        }

        private void dtpExpDate_ValueChanged(object sender, EventArgs e)
        {
            m_ChainList = new List<StockOption>();
            lvxCalls.Items.Clear();
        }

        private void cmdIV_Click(object sender, EventArgs e)
        {
            MTools.OpenHtmInBrowser("http://www.ivolatility.com/calc/");
        }

        private void chkExclude_CheckedChanged(object sender, EventArgs e)
        {
            _setupOptionList();
        }

        private void chkExcludeVolume_CheckedChanged(object sender, EventArgs e)
        {
            _setupOptionList();
        }

        private void chkExcludeOpenInt_CheckedChanged(object sender, EventArgs e)
        {
            _setupOptionList();
        }

        private void chkExcludeValue_CheckedChanged(object sender, EventArgs e)
        {
            _setupOptionList();
        }


        private void _setupExpDate(List<string> unixTimes)
        {

            cboExpDate.Items.Clear();

            foreach (string s in unixTimes)
                cboExpDate.Items.Add(new UnixTime(s));

        }

    }
}
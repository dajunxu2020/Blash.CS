using System;
using System.Windows.Forms;

namespace Blash
{
    internal partial class FBigChart : Form, IStockWin
    {
        private struct WIN_SIZE
        {
            public float ChartW, ChartH, WinW, WinH;
        }

        private string m_Stock;
        private WIN_SIZE[] m_WinSizes = new WIN_SIZE[2];

        [System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)]
        public string Stock
        {
            get => m_Stock;
            set
            {
                Text = value + ": BigChart";
                m_Stock = value;
                a_GetBigChart();
            }
        }

        private void cboColor_SelectedIndexChanged(object sender, EventArgs e) => a_GetBigChart();
        private void cboFreq_SelectedIndexChanged(object sender, EventArgs e) => a_GetBigChart();
        private void cboLoIndex_SelectedIndexChanged(object sender, EventArgs e) { }

        private void cboLower_SelectedIndexChanged(object sender, EventArgs e)
        {
            int index = cboLoIndex.SelectedIndex;
            MTools.SetItemData(cboLoIndex, index, MTools.GetItemData(cboLower, cboLower.SelectedIndex));
            a_GetBigChart();
        }

        private void cboMA_SelectedIndexChanged(object sender, EventArgs e) => a_GetBigChart();
        private void cboSize_SelectedIndexChanged(object sender, EventArgs e) => a_GetBigChart();

        private void cboTime_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cboTime.SelectedIndex < 0) return;
            cboFreq.SelectedIndex = cboTime.Text.Contains("day")
                ? MTools.FindListIndex(cboFreq, "15-Min")
                : MTools.FindListIndex(cboFreq, "Daily");
        }

        private void cboType_SelectedIndexChanged(object sender, EventArgs e) => a_GetBigChart();
        private void cboUpper_SelectedIndexChanged(object sender, EventArgs e) => a_GetBigChart();
        private void cmdClose_Click(object sender, EventArgs e) => Close();

        private string a_ComboVal(ComboBox cbo)
        {
            int index = cbo.SelectedIndex;
            return index < 0 ? "" : MTools.GetItemData(cbo, index).ToString();
        }

        private string a_LowIndicators()
        {
            if (cboLoIndex.SelectedIndex < 0) return "";
            string retStr = "";
            for (int i = 1; i < cboLoIndex.Items.Count; i++)
            {
                int val = MTools.GetItemData(cboLoIndex, i);
                if (val > 0) retStr += $"&lf{i + 1}={val}";
            }
            return "&lf=" + MTools.GetItemData(cboLoIndex, 0) + retStr;
        }

        private string a_BigChartUrl()
        {
            if (string.IsNullOrEmpty(m_Stock)) return "";
            return "http://bigcharts.marketwatch.com/charts/big.chart?" +
                $"symb={m_Stock.ToLower()}" +
                $"&ma={a_ComboVal(cboMA)}&maval={xnsMA.Value}" +
                $"&uf={a_ComboVal(cboUpper)}" +
                a_LowIndicators() +
                $"&type={a_ComboVal(cboType)}" +
                $"&size={a_ComboVal(cboSize)}" +
                "&state=8" +
                $"&style={a_ComboVal(cboColor)}" +
                $"&time={a_ComboVal(cboTime)}" +
                $"&freq={a_ComboVal(cboFreq)}";
        }

        private void a_GetBigChart()
        {
            string url = a_BigChartUrl();
            if (!string.IsNullOrEmpty(url))
                wbBigChart.Navigate(new Uri(url));
        }

        private void a_SetupTime()
        {
            cboTime.Items.Clear();
            MTools.AddListItem(cboTime, "1 day", 1);
            MTools.AddListItem(cboTime, "2 days", 2);
            MTools.AddListItem(cboTime, "5 days", 3);
            MTools.AddListItem(cboTime, "10 days", 18);
            MTools.AddListItem(cboTime, "1 month", 4);
            MTools.AddListItem(cboTime, "2 months", 5);
            MTools.AddListItem(cboTime, "3 months", 6);
            MTools.AddListItem(cboTime, "6 months", 7);
            MTools.AddListItem(cboTime, "YTD", 19);
            MTools.AddListItem(cboTime, "1 year", 8);
            MTools.AddListItem(cboTime, "2 years", 9);
            MTools.AddListItem(cboTime, "3 years", 10);
            MTools.AddListItem(cboTime, "4 years", 11);
            MTools.AddListItem(cboTime, "5 years", 12);
            MTools.AddListItem(cboTime, "1 decade", 13);
            MTools.AddListItem(cboTime, "All Data", 20);
            MTools.SetComboBox(cboTime);
            cboTime.SelectedIndex = MTools.FindListIndex(cboTime, "2 days");
        }

        private void a_SetupFreq()
        {
            cboFreq.Items.Clear();
            MTools.AddListItem(cboFreq, "1-Min", 9);
            MTools.AddListItem(cboFreq, "5-Min", 6);
            MTools.AddListItem(cboFreq, "15-Min", 7);
            MTools.AddListItem(cboFreq, "Hourly", 8);
            MTools.AddListItem(cboFreq, "Daily", 1);
            MTools.AddListItem(cboFreq, "Weekly", 2);
            MTools.AddListItem(cboFreq, "Montly", 3);
            MTools.AddListItem(cboFreq, "Quarterly", 4);
            MTools.AddListItem(cboFreq, "Yearly", 5);
            MTools.SetComboBox(cboFreq);
        }

        private void a_SetupUpperIndicator()
        {
            cboUpper.Items.Clear();
            MTools.AddListItem(cboUpper, "None", 0);
            MTools.AddListItem(cboUpper, "Bollinger Bands", 8);
            MTools.AddListItem(cboUpper, "Vol/Price", 32);
            MTools.AddListItem(cboUpper, "Earnings", 2048);
            MTools.SetComboBox(cboUpper);
            cboUpper.SelectedIndex = MTools.FindListIndex(cboUpper, "Vol/Price");
        }

        private void a_SetupLowerIndicator()
        {
            cboLower.Items.Clear();
            MTools.AddListItem(cboLower, "-----", 0);
            MTools.AddListItem(cboLower, "Volume+", 268435456);
            MTools.AddListItem(cboLower, "RSI", 2);
            MTools.AddListItem(cboLower, "MACD", 4);
            MTools.AddListItem(cboLower, "OBV", 8);
            MTools.AddListItem(cboLower, "Fast Stochastic", 16);
            MTools.AddListItem(cboLower, "Slow Stochastic", 32);
            MTools.AddListItem(cboLower, "ROC", 128);
            MTools.AddListItem(cboLower, "Williams %R", 256);
            MTools.AddListItem(cboLower, "Money Flow", 512);
            MTools.AddListItem(cboLower, "DMI", 1024);
            MTools.AddListItem(cboLower, "Vol Accumulation", 4096);
            MTools.AddListItem(cboLower, "Volatility Fast", 8192);
            MTools.AddListItem(cboLower, "Volatility Slow", 16384);
            MTools.AddListItem(cboLower, "Momentum", 65536);
            MTools.AddListItem(cboLower, "Ult Oscillator", 131072);
            MTools.AddListItem(cboLower, "% Short Interest", 1073741824);
            MTools.AddListItem(cboLower, "Rolling EPS", 67108864);
            MTools.AddListItem(cboLower, "P/E Ratio", 16777216);
            MTools.AddListItem(cboLower, "P/E Ranges", 8388608);
            MTools.AddListItem(cboLower, "Rolling Dividend", 134217728);
            MTools.AddListItem(cboLower, "-----", 0);
            MTools.AddListItem(cboLower, "Yield", 33554432);
            MTools.AddListItem(cboLower, "Up/Down Ratio", 262144);
            MTools.AddListItem(cboLower, "Arms Index (TRIN)", 524288);
            MTools.AddListItem(cboLower, "A/D Line (Breadth)", 1048576);
            MTools.AddListItem(cboLower, "A/D Line (Daily)", 2097152);
            MTools.AddListItem(cboLower, "-----", 0);
            MTools.AddListItem(cboLower, "% Compare", 4194304);
            MTools.SetComboBox(cboLower);
            cboLower.SelectedIndex = MTools.FindListIndex(cboLower, "Volume+");
        }

        private void a_SetupType()
        {
            cboType.Items.Clear();
            MTools.AddListItem(cboType, "OHLC", 2);
            MTools.AddListItem(cboType, "Candlestick", 4);
            MTools.AddListItem(cboType, "Bar Charts", 16);
            MTools.SetComboBox(cboType);
            cboType.SelectedIndex = MTools.FindListIndex(cboType, "OHLC");
        }

        private void a_SetupLoIndex()
        {
            cboLoIndex.Items.Clear();
            MTools.AddListItem(cboLoIndex, "Low 1", 0);
            MTools.AddListItem(cboLoIndex, "Low 2", 0);
            MTools.AddListItem(cboLoIndex, "Low 3", 0);
            MTools.SetComboBox(cboLoIndex);
            cboLoIndex.SelectedIndex = MTools.FindListIndex(cboLoIndex, "Low 1");
        }

        private void a_SetupColor()
        {
            cboColor.Items.Clear();
            MTools.AddListItem(cboColor, "Default", 320);
            MTools.AddListItem(cboColor, "Black Grids", 330);
            MTools.AddListItem(cboColor, "Blue/White", 340);
            MTools.AddListItem(cboColor, "Black", 350);
            MTools.AddListItem(cboColor, "Globe", 360);
            MTools.AddListItem(cboColor, "Graph Paper", 370);
            MTools.AddListItem(cboColor, "Blue", 380);
            MTools.SetComboBox(cboColor);
            cboColor.SelectedIndex = MTools.FindListIndex(cboColor, "Blue/White");
        }

        private void a_SetupSize()
        {
            cboSize.Items.Clear();
            MTools.AddListItem(cboSize, "Small", 1);
            MTools.AddListItem(cboSize, "Medium", 2);
            MTools.AddListItem(cboSize, "Large", 3);
            MTools.AddListItem(cboSize, "Big", 4);
            MTools.SetComboBox(cboSize);
            cboSize.SelectedIndex = MTools.FindListIndex(cboSize, "Medium");
        }

        private void a_SetupMA()
        {
            cboMA.Items.Clear();
            MTools.AddListItem(cboMA, "No MA", 0);
            MTools.AddListItem(cboMA, "SMA", 1);
            MTools.AddListItem(cboMA, "SMA 2-line", 3);
            MTools.AddListItem(cboMA, "SMA 3-line", 4);
            MTools.AddListItem(cboMA, "EMA", 2);
            MTools.AddListItem(cboMA, "EMA 2-line", 5);
            MTools.AddListItem(cboMA, "EMA 3-line", 6);
            MTools.SetComboBox(cboMA);
            cboMA.SelectedIndex = MTools.FindListIndex(cboMA, "No MA");
        }

        private void FBigChart_Load(object sender, EventArgs e)
        {
            m_WinSizes[0].ChartW = 579f;
            m_WinSizes[0].ChartH = 335f;
            wbBigChart.Width = 621;
            wbBigChart.Height = 369;

            a_SetupColor();
            a_SetupType();
            a_SetupSize();
            a_SetupMA();
            a_SetupLoIndex();
            a_SetupUpperIndicator();
            a_SetupLowerIndicator();
            a_SetupFreq();
            a_SetupTime();
        }

        private void FBigChart_Resize(object sender, EventArgs e) { }

        [System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)]
        public string StockName
        {
            get => m_Stock;
            set => Stock = value;
        }

        public Form WinForm => this;
    }
}

using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using DBExt;
using Stock;

namespace Blash
{
    internal partial class FPriceLevels : Form, IStockWin
    {

        private const short LEVELS_PRICE = 0;
        private const short LEVELS_WEIGHT = 1;
        private const short LEVELS_GAP = 2;
        private const short LEVELS_BASE = 3;
        private const short LEVELS_2 = 4;
        private const short LEVELS_3 = 5;
        private const short LEVELS_DELTA = 6;
        private const short LEVELS_DIFF = 7;
        private const short LEVELS_PERCENT = 8;

        private string m_Symbol;
        private int m_PeriodBase;
        private Dictionary<TimeFrameValue, int> m_PeriodMap;

        private MarketCalendar m_Calendar;
        private Blash.Security m_Security;
        private SortedList<float, PriceLevel> m_PriceLevels;

        private delegate void _SetPriceLevelsInvoker(SingleQuote quote);

        private void _initPeriodMap()
        {
            m_PeriodMap = new Dictionary<TimeFrameValue, int>
            {
                { TimeFrame.Min1,  0 },
                { TimeFrame.Min2,  0 },
                { TimeFrame.Min5,  1 },
                { TimeFrame.Min10, 1 },
                { TimeFrame.Min15, 2 },
                { TimeFrame.Min30, 3 },
                { TimeFrame.Hour,  3 },
                { TimeFrame.Day,   4 },
                { TimeFrame.Week,  5 },
                { TimeFrame.Month, 6 },
                { 5,               5 },
                { 20,              6 }
            };
        }

        private void cmdClose_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void _setupPriceLevels(SingleQuote quote)
        {
            if (m_PeriodMap is null)
            {
                _initPeriodMap();
                m_PeriodBase = m_PeriodMap[TimeFrame.Day];
            }

            var rangeColor = Color.GreenYellow;
            var boundColor = Color.LightBlue;

            m_PriceLevels = dtDate.Value < m_Calendar.MaxHistoryDate()
                ? MBlash.GetSecurityPriceLevels(m_Security, dtDate.Value, (float)(nudAccuracy.Value / 1000m))
                : MBlash.GetStockPriceLevels(m_Symbol, (float)(nudAccuracy.Value / 1000m));

            lvwPrice.Items.Clear();
            float lastVal = 0f;

            foreach (float key in m_PriceLevels.Keys)
            {
                var pl = (PriceLevel)m_PriceLevels[key];
                var item = lvwPrice.Items.Add($"{pl.AvgPrice,8:0.00}");

                if (pl.LevelData.Length > 1)
                {
                    MTools.AddSubItem(item, LEVELS_WEIGHT, pl.LevelData.Length.ToString());
                    MTools.AddSubItem(item, LEVELS_GAP, MTools.FmtQuote((decimal)pl.Accuracy));
                }
                else
                {
                    MTools.AddSubItem(item, LEVELS_WEIGHT, "");
                    MTools.AddSubItem(item, LEVELS_GAP, "");
                }

                for (int i = 0; i < pl.LevelData.Length; i++)
                {
                    int index = LEVELS_BASE + m_PeriodMap[pl.LevelData[i].Period] - m_PeriodBase;
                    float fibVal = Fibonacci.Level(pl.LevelData[i].FibLevel);
                    MTools.AddSubItem(item, index, $"{fibVal,6:0.0%} : {MTools.FmtQuote((decimal)pl.LevelData[i].Price),-6}");
                }

                if (lastVal == 0f) lastVal = pl.AvgPrice;
                MTools.AddSubItem(item, LEVELS_DELTA, MTools.FmtQuote((decimal)(lastVal - pl.AvgPrice)));
                lastVal = pl.AvgPrice;
                MTools.AddSubItem(item, LEVELS_DIFF, MTools.FmtSignedNum(pl.AvgPrice - quote.C, "0.00"));
                MTools.AddSubItem(item, LEVELS_PERCENT, MTools.FmtSignedNum(pl.AvgPrice / quote.C - 1, "0.0%"));
            }

            int hiIndex = 0, loIndex = 0, hhIndex = 0, llIndex = 0;
            PriceLevels.GetBoundIndex(m_PriceLevels, quote, ref hiIndex, ref loIndex, ref hhIndex, ref llIndex);
            lvwPrice.Items[hiIndex].BackColor = rangeColor;
            lvwPrice.Items[loIndex].BackColor = rangeColor;
            lvwPrice.Items[hhIndex].BackColor = boundColor;
            lvwPrice.Items[llIndex].BackColor = boundColor;

            Text = $"{m_Symbol}: {lvwPrice.Items.Count} Price Levels {quote.C:0.00} ({quote.L:0.00}-{quote.H:0.00})";
        }

        [System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)]
        public string StockName
        {
            get => m_Symbol;
            set
            {
                m_Symbol = value;
                m_Security = SecurityCache.Security(m_Symbol);
                m_Calendar = m_Security.Market.Calendar;
                dtDate.MaxDate = m_Calendar.MaxHistoryDate();
                dtDate.MinDate = m_Security.DailyBeg;
                dtDate.Value = dtDate.MaxDate;
                _setupPriceLevels(MBlash.GetLastQuote(m_Symbol));
            }
        }

        [System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)]
        public Form WinForm => this;

        private void cmdUpdate_Click(object sender, EventArgs e)
        {
            _setupPriceLevels(MBlash.GetLastQuote(m_Symbol, true));
        }

        private void FPriceLevels_Load(object sender, EventArgs e)
        {
            MinimumSize = new System.Drawing.Size(Width, Height);
            MaximumSize = new System.Drawing.Size(830, Height);
            cmdUpdate.Enabled = MBlash.g_ClientSession.Active;
        }

        private void cmdChart_Click(object sender, EventArgs e)
        {
            var chartWnd = (FChart)MBlash.OpenStockWin(m_Symbol, "FChart", true);
            chartWnd.SetPriceLevels(m_PriceLevels);
        }

        private void nudAccuracy_ValueChanged(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(m_Symbol))
                _setupPriceLevels(MBlash.GetLastQuote(m_Symbol));
        }

        private void cmdOrder_Click(object sender, EventArgs e)
        {
            var fOrder = MBlash.g_BlashWin.FOrder;
            fOrder.StockName = m_Symbol;
            fOrder.SetPriceLevels(m_PriceLevels);
            fOrder.ShowDialog();
        }

        private void _processCacheQuotes(string symbol, bool intraday)
        {
            if (InvokeRequired)
                Invoke(new _SetPriceLevelsInvoker(_setupPriceLevels), MBlash.GetLastQuote(m_Symbol));
            else
                _setupPriceLevels(MBlash.GetLastQuote(m_Symbol));
        }

        private void dtDate_ValueChanged(object sender, EventArgs e)
        {
            if (m_Security is null) return;

            var begDate = m_Security.Market.Calendar.GetMaxDayBefore(dtDate.Value.Date, 450U);
            if (dtDate.Value < dtDate.MaxDate && m_Security.ResetCacheRequired(TimeFrame.Day, begDate))
            {
                m_Security.SetCacheQuotes(TimeFrame.Day, begDate, new Blash.ProcessCacheQuotes(_processCacheQuotes));
                return;
            }
            _setupPriceLevels(MBlash.GetLastQuote(m_Symbol));
        }

        private void lvwPrice_ItemLeftClick(ListViewItem item, ListViewItem.ListViewSubItem subItem)
        {
            if (item.Text == subItem.Text)
            {
                if (!string.IsNullOrEmpty(item.Text) && float.TryParse(item.Text, out float price))
                    CostCalculator.SetTargetPrice(price);
            }
            else
            {
                int index = subItem.Text.IndexOf(':');
                if (index > 0 && float.TryParse(subItem.Text[(index + 1)..], out float price))
                    CostCalculator.SetTargetPrice(price);
            }
        }
    }
}

using Stock;

namespace Blash
{
    internal partial class FMarketDates : Form
    {

        private MarketDate m_MarketDate;
        private MarketCalendar m_MarketCalendar;

        private bool m_Skipped = false;

        public bool Skipped
        {
            get
            {
                return m_Skipped;
            }
        }


        private void cmdSave_Click(object eventSender, EventArgs eventArgs)
        {
            DateTime d;

            d = mcMarketDates.SelectionStart;
            while (d <= mcMarketDates.SelectionEnd)
            {
                // If Not MarketCalendar.NotMarketDate(d) Then
                m_MarketCalendar.AddDate(d);
                // End If
                d = d.AddDays(1d);
            }

            _setupCalendar();
        }

        private void _setupCountries()
        {
            cboCountries.Items.Clear();
            MTools.AddListItem(cboCountries, "USA", 0);
            MTools.AddListItem(cboCountries, "PRC", 1);
            cboCountries.SelectedIndex = 0;
        }

        private void _setupCalendar()
        {
            DateTime NewDate;
            bool SelBeg = false;

            const int SEL_MAX = 7;
            mcMarketDates.MaxSelectionCount = 5;

            for (int i = 1; i <= SEL_MAX; i++)
            {
                NewDate = m_MarketCalendar.MaxDate.Date + new TimeSpan(i, 0, 0, 0);
                if (m_MarketDate.IsTradingDay(NewDate))
                {
                    if (SelBeg)
                    {
                        mcMarketDates.SelectionEnd = NewDate;
                    }
                    else
                    {
                        mcMarketDates.SelectionStart = NewDate;
                        SelBeg = true;
                    }
                }
                else if (SelBeg)
                {
                    break;
                }
            }
            _addHolidays();

            mcMarketDates.Refresh();

        }

        private void _addHolidays()
        {
            var d = mcMarketDates.SelectionStart;
            int y = d.Year;
            int m = d.Month;
            lvwHolidays.Items.Clear();

            var holidays = m_MarketDate.GetHolidays(new DateTime(y, m, 1), new DateTime(y, m, DateTime.DaysInMonth(y, m)));
            Holiday h;
            ListViewItem Item;

            foreach (DateTime currentD in holidays.Keys)
            {
                d = currentD;
                h = (Holiday)holidays[d];
                Item = lvwHolidays.Items.Add(h.Name);
                MTools.AddSubItem(Item, 1, d.ToString("ddd"));
                MTools.AddSubItem(Item, 2, d.ToString("MMM d/yy"));
            }
        }

        private void mvMarketDates_DateChanged(object sender, DateRangeEventArgs e)
        {
            _addHolidays();
        }

        private void chkShowYear_CheckedChanged(object sender, EventArgs e)
        {
            _addHolidays();
        }

        private void FMarketDates_Load(object sender, EventArgs e)
        {
            _setupCountries();
            string xmlFilePath;
            xmlFilePath = MBlash.g_Config.GetString("Data", "CalendarPRC");
            Markets.GetMarketDate("PRC").LoadHolidays(xmlFilePath);
        }

        private string _getCountryName()
        {
            string country = cboCountries.Text;
            return country;
        }

        private void cmdDownload_Click(object sender, EventArgs e)
        {
            DataProvider dp;
            QuoteSeries quotes;
            string country;
            string symbol;
            DateTime begDate, endDate;

            country = _getCountryName();

            begDate = m_MarketCalendar.MaxDate;
            begDate = begDate.AddDays(1d);

            endDate = DateTime.Now.Date;
            endDate = endDate.AddDays(1d);

            if (country == "PRC")
            {
                // dp = New DpSina
                dp = new DpYahoo();
                symbol = "SH000001";
            }
            else
            {
                dp = new DpYahoo();
                symbol = "^DJI";
            }

            quotes = dp.GetHistoryQuotes(symbol, false, begDate, endDate);

            int addcount = 0;
            if (quotes is not null && quotes.Count > 0)
            {
                for (int i = 0, loopTo = quotes.Count - 1; i <= loopTo; i++)
                {
                    m_MarketCalendar.AddDate(quotes[i].T.Date);
                    addcount += 1;
                }
            }

            _setupCalendar();

            MessageBox.Show($"{addcount} dates added to {country} table");
        }

        private void cboCountries_SelectedIndexChanged(object sender, EventArgs e)
        {
            string country = _getCountryName();
            if (!string.IsNullOrEmpty(country))
            {
                m_MarketCalendar = Markets.GetCalendar(country);
                m_MarketDate = Markets.GetMarketDate(country);
                _setupCalendar();
            }
        }

        private void cmdSkip_Click(object sender, EventArgs e)
        {
            m_Skipped = true;
            Hide();
        }

        private void cmdClose_Click(object sender, EventArgs e)
        {
            Close();
        }

    }
}
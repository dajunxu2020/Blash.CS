namespace Blash
{
    public class DpNasdaq : DataProvider
    {
        public const string URL_EarningCalendar = "https://www.nasdaq.com/earnings/report/{0}";
        public const string URL_PremarketQuotes = "https://www.nasdaq.com/symbol/{0}/premarket";
        public const string URL_AfterHoursQuotes = "https://www.nasdaq.com/symbol/{0}/after-hours";

        public override string SiteName
        {
            get
            {
                return "Nasdaq.com";
            }
        }
    }
}
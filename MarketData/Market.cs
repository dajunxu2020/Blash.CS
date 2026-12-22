using System;
using System.Collections.Generic;
using System.Linq;
using WPSNET.Common;

namespace Blash
{
    public class MarketDataProviders
    {
        protected DataSite[] m_LiveIntraQuoteSites;
        protected DataSite[] m_LiveQuoteSites;
        protected DataSite[] m_HistoryIntraQuoteSites;
        protected DataSite[] m_HistoryQuoteSites;
        protected DataSite[] m_DownloadIntraQuoteSites;
        protected DataSite[] m_DownloadQuoteSites;

        private DataProvider[] _SitesToProviders(DataSite[] sites) =>
            sites.Select(s => DataSites.GetDataProvider(s)).ToArray();

        public DataProvider[] get_LiveQuoteSites(bool Intraday) =>
            _SitesToProviders(Intraday ? m_LiveIntraQuoteSites : m_LiveQuoteSites);

        public DataProvider[] get_HistoryQuoteSites(bool Intraday) =>
            _SitesToProviders(Intraday ? m_HistoryIntraQuoteSites : m_HistoryQuoteSites);

        public DataProvider[] get_DownloadQuoteSites(bool Intraday) =>
            _SitesToProviders(Intraday ? m_DownloadIntraQuoteSites : m_DownloadQuoteSites);
    }

    public class MarketDataProvidersUSA : MarketDataProviders
    {
        public MarketDataProvidersUSA()
        {
            m_LiveIntraQuoteSites     = [DataSite.IntractiveBroker];
            m_HistoryIntraQuoteSites  = [DataSite.JetDB, DataSite.Google, DataSite.IntractiveBroker];
            m_DownloadIntraQuoteSites = [DataSite.IntractiveBroker];
            m_LiveQuoteSites          = [DataSite.Yahoo];
            m_HistoryQuoteSites       = [DataSite.JetDB, DataSite.Yahoo];
            m_DownloadQuoteSites      = [DataSite.Yahoo];
        }
    }

    public class MarketDataProvidersPRC : MarketDataProviders
    {
        public MarketDataProvidersPRC()
        {
            m_LiveIntraQuoteSites     = [DataSite.Sina];
            m_LiveQuoteSites          = m_LiveIntraQuoteSites;
            m_HistoryIntraQuoteSites  = [DataSite.JetDB, DataSite.Sina];
            m_HistoryQuoteSites       = m_HistoryIntraQuoteSites;
            m_DownloadIntraQuoteSites = m_LiveIntraQuoteSites;
            m_DownloadQuoteSites      = m_LiveQuoteSites;
        }
    }

    public class MarketInfo
    {
        public int                  ID;
        public MarketCalendar       Calendar;
        public MarketDate           MarketDate;
        public MarketDataProviders  MarketDataSites;
    }

    public class Markets
    {
        private static readonly Dictionary<string, MarketInfo> m_Markets = new Dictionary<string, MarketInfo>();

        public static void Add(int ID, string countryName, MarketCalendar mc, MarketDate md, MarketDataProviders mdps)
        {
            m_Markets[countryName] = new MarketInfo
            {
                ID              = ID,
                Calendar        = mc,
                MarketDate      = md,
                MarketDataSites = mdps
            };
        }

        public static MarketInfo          GetMarket(string countryName)              => m_Markets[countryName];
        public static MarketCalendar      GetCalendar(string countryName)            => m_Markets[countryName].Calendar;
        public static MarketDate          GetMarketDate(string countryName)          => m_Markets[countryName].MarketDate;
        public static MarketDataProviders GetMarketDataProviders(string countryName) => m_Markets[countryName].MarketDataSites;

        public static void Initialize()
        {
            var cal = new MarketCalendar("USA", new MarketTimeUSA());
            cal.LoadData();
            Add(0, "USA", cal, new MarketDateUSA(), new MarketDataProvidersUSA());

            cal = new MarketCalendar("PRC", new MarketTimePRC());
            cal.LoadData();
            Add(1, "PRC", cal, new MarketDatePRC(), new MarketDataProvidersPRC());
        }

        public static bool CheckCalendars() =>
            m_Markets.Values.All(m => m.Calendar.MaxDate >= DateTime.Now.Date);
    }
}

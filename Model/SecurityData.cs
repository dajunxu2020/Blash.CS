using System;
using System.Text.RegularExpressions;
using System.Xml;
using Stock;
using WPSNET.Common;

namespace Blash
{
    public class SecurityData
    {
        // NOTE: GetPowerRating has not worked since 2014 — tradingmarkets.com API removed
        [Obsolete("TradingMarkets.com API no longer available (deprecated 2014)")]
        public static int GetPowerRating(string symbol) => 0;

        public static int DownloadSplitTable(int numMonth)
        {
            var dp       = DataSites.GetDataProvider(DataSite.Yahoo);
            var splitTable = new XmlMap("SplitTable");
            DateTime begDate = MBlash.Calendar.MaxHistoryDate();

            for (int i = 1; i <= numMonth; i++)
            {
                var map = (XmlMap)dp.GetInfo("SPLITSTABLE", "", begDate);
                splitTable.AddNodes(map.GetNodes("Split"));
                begDate = begDate.AddMonths(-1);
            }

            return default;
        }

        public static XmlDocument GetXML(string symbol, object callbackObj = null)
        {
            if (MBlash.g_ClientSession.Active)
                return (XmlDocument)MBlash.g_ClientSession.GetData(SessionCommand.GetSecurityXML, symbol);

            return new SecurityXML(symbol).XmlDoc;
        }
    }
}

using Stock;
using System.Diagnostics;

namespace Blash
{
    public class DpInteractiveBroker : DataProvider
    {
        private const int Intraday_Batchsize = 5;

        private IBClient _IBClient;
        private string _host;
        private int _port;
        private int _clientID;

        public DpInteractiveBroker()
        {
            m_Calendar = Markets.GetCalendar("USA");
            _IBClient = new IBClient();
            _host = MBlash.g_Config.GetString("IB", "Host");
            _port = MBlash.g_Config.GetInt("IB", "Port", 0);
            _clientID = MBlash.g_Config.GetInt("IB", "ClientID", 0);
        }

        public IBClient Client => _IBClient;

        public override string SiteName => "IntractiveBrokers.com";
        public override int MaxIntradays => 750;

        public override int get_BatchSize(bool Intraday) => Intraday_Batchsize;



        public override bool Connect()
        {
            bool isRunning = Process.GetProcessesByName("tws").Length > 0  // Trader Workstation
              || Process.GetProcessesByName("ibgateway").Length > 0;  // IB Gateway
            if (!isRunning) return false;
             

            if (_IBClient.IsConected()) return true;

            _IBClient.Connect(_host, _port, _clientID);

            var msgThread = _IBClient.CreateThread();
            msgThread.IsBackground = true;
            if (_IBClient.ServerVersion > 0)
                msgThread.Start();

            try
            {
                _IBClient.WaitForConnection(3);
                return true;
            }
            catch { return false; }
        }

        protected override QuoteSeries GetBatchIntraQuotes(string Symbol, DateTime BegDate, DateTime EndDate, ref DateTime batchEndDate)
        {
            DateTime MaxDate = m_Calendar.NumToDate(m_Calendar.GetDateNum(BegDate) + Intraday_Batchsize - 1);
            EndDate = MaxDate < EndDate ? MaxDate : m_Calendar.GetMaxDayBefore(EndDate);
            batchEndDate = EndDate;

            try { return _IBClient.GetIntraQuotes(Symbol, BegDate, EndDate); }
            catch { return default; }
        }

        public override QuoteSeries GetLiveQuotes(string Symbol, DateTime BegTime, TimeFrameValue Freq = default, bool UseRTH = true) =>
            _IBClient.GetLiveQuotes(Symbol, BegTime);
    }
}

using IBApi;
using Stock;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Linq;
using System.Threading;
using WPSNET.Common;

namespace Blash
{
    public class IBTicker
    {
        private readonly ManualResetEvent _signal;
        private readonly string           _name;
        private readonly DateTime         _begDate;
        private readonly DateTime         _endDate;
        private readonly QuoteSeries      _quotes;
        private readonly bool             _realtime;

        public IBTicker(string tickerName, DateTime begDate, DateTime endDate, bool realtime)
        {
            _name     = tickerName;
            _signal   = new ManualResetEvent(false);
            _quotes   = new QuoteSeries();
            _begDate  = begDate;
            _endDate  = endDate;
            _realtime = realtime;
        }

        public string           Name      => _name;
        public QuoteSeries      Quotes    => _quotes;
        public ManualResetEvent Signal    => _signal;
        public bool             Streaming => _realtime;

        public Contract CreateContract() => new Contract
        {
            Symbol      = _name,
            SecType     = "STK",
            Currency    = "USD",
            Exchange    = "SMART",
            PrimaryExch = "ISLAND"
        };

        private SingleQuote _parseQuote(Bar bar)
        {
            var t = DateTime.ParseExact(bar.Time, "yyyyMMdd  HH:mm:ss", CultureInfo.InvariantCulture)
                            .AddHours(3d);
            return new SingleQuote((float)bar.Open, (float)bar.Low, (float)bar.High, (float)bar.WAP, (long)bar.Volume, t);
        }

        public void AddTick(Bar bar)
        {
            var q = _parseQuote(bar);
            _quotes.AddTick(q, TimeFrame.Min1);
        }

        public void AddBar(Bar bar)
        {
            var q = _parseQuote(bar);
            if (q.T.Date >= _begDate && q.T.Date <= _endDate)
                _quotes.AddQuote(q);
        }

        ~IBTicker() => Signal.Close();
    }

    public class IBReqID
    {
        private readonly int    _id;
        private static   int    _reqIDSeed = 1000;

        internal IBReqID(int value) => _id = value;

        public static IBReqID Create() => new IBReqID(_reqIDSeed++);

        public int ID => _id;

        public override int  GetHashCode() => _id;
        public override bool Equals(object obj) => obj is IBReqID other && other.ID == _id;
    }

    public class IBClient : DefaultEWrapper
    {
        private readonly EClientSocket                    _socketClient;
        private readonly EReaderSignal                    _eReaderSignal;
        private readonly Dictionary<IBReqID, IBTicker>   _tickers;
        private readonly IBStreamer                       _streamer;
        private int _nextOrderId;

        public IBClient()
        {
            _eReaderSignal = new EReaderMonitorSignal();
            _socketClient  = new EClientSocket(this, _eReaderSignal);
            _tickers       = new Dictionary<IBReqID, IBTicker>();
            _streamer      = new IBStreamer(this);
        }

        public Blash.Streamer Streamer      => _streamer;
        public int            ServerVersion => _socketClient.ServerVersion;
        public bool           IsConected()  => _socketClient.IsConnected();

        public Thread CreateThread() => new Thread(_messageHandler);

        public void Connect(string host, int port, int clientID)
        {
            if (!_socketClient.IsConnected())
                _socketClient.eConnect(host, port, clientID);
        }

        public void Disconnect()
        {
            _nextOrderId = 0;
            _socketClient.eDisconnect();
        }

        public void WaitForConnection(int timeOutSeconds = Timeout.Infinite)
        {
            var startTime = DateTime.Now;
            while (_nextOrderId == 0)
            {
                if (timeOutSeconds != Timeout.Infinite && timeOutSeconds > 0 &&
                    (DateTime.Now - startTime).Seconds > timeOutSeconds)
                    throw new Exception("IB connection timeout");
            }
            Console.WriteLine("Connected to IB Workstation");
        }

        private void _messageHandler()
        {
            var reader = new EReader(_socketClient, _eReaderSignal);
            reader.Start();
            while (_socketClient.IsConnected())
            {
                _eReaderSignal.waitForSignal();
                reader.processMsgs();
            }
        }

        private IBTicker _getTicker(int reqID)
        {
            var id = new IBReqID(reqID);
            return _tickers.TryGetValue(id, out var ticker) ? ticker : null;
        }

        private int _getTimeout(bool realtime) => realtime ? 2000 : 20000;

        private int _getReqID(string symbol, bool streaming) =>
            _tickers.FirstOrDefault(kv => kv.Value.Name == symbol && kv.Value.Streaming == streaming)
                    .Key?.ID ?? 0;

        private QuoteSeries _getOneMinuteQuotes(string symbol, DateTime BegDate, DateTime EndDate, bool realTime)
        {
            if (!_socketClient.IsConnected()) return default;

            var reqID    = IBReqID.Create();
            var ticker   = new IBTicker(symbol, BegDate, EndDate, realTime);
            _tickers.Add(reqID, ticker);

            var contract     = ticker.CreateContract();
            string duration  = $"{MBlash.Calendar.GetDateSpan(BegDate, EndDate)} D";
            bool keepUpToDate = realTime;
            string endDateTime = realTime ? null : $"{EndDate.Date:yyyyMMdd} 16:00:00 US/Eastern";

            ticker.Signal.Reset();
            _socketClient.reqHistoricalData(reqID.ID, contract, endDateTime, duration, "1 min", "TRADES", 1, 1, keepUpToDate, default);

            if (ticker.Signal.WaitOne(_getTimeout(realTime)))
            {
                _tickers.Remove(reqID);
                if (ticker.Quotes is not null)
                    Debug.Print($"downloaded {ticker.Quotes.Count} quotes for {ticker.Name}");
                return ticker.Quotes;
            }
            return default;
        }

        public QuoteSeries GetIntraQuotes(string symbol, DateTime BegDate, DateTime EndDate) =>
            _getOneMinuteQuotes(symbol, BegDate, EndDate, false);

        public QuoteSeries GetLiveQuotes(string symbol, DateTime BegTime) =>
            _getOneMinuteQuotes(symbol, DateTime.Now.Date.AddDays(-1), DateTime.Now, true);

        public void Subscribe(string symbol)
        {
            if (!_socketClient.IsConnected()) return;

            var reqID    = IBReqID.Create();
            var ticker   = new IBTicker(symbol, DateTime.Now.Date, DateTime.Now.Date, true);
            _tickers.Add(reqID, ticker);

            ticker.Signal.Reset();
            _socketClient.reqRealTimeBars(reqID.ID, ticker.CreateContract(), 5, "TRADES", true, default);
        }

        public void Unsubscribe(string symbol)
        {
            int reqID = _getReqID(symbol, true);
            if (reqID > 0) _socketClient.cancelRealTimeBars(reqID);
        }

        // --- EWrapper overrides ---

        public override void connectAck()
        {
            if (_socketClient.AsyncEConnect) _socketClient.startApi();
        }

        public override void connectionClosed()
        {
            try   { if (_socketClient.IsConnected()) _socketClient.Close(); }
            catch (Exception ex) { Debug.Print($"connectionClosed: {ex.Message}"); }
            _nextOrderId = 0;
        }

        public override void error(string str)   => Console.WriteLine(str);
        public override void error(Exception e)  => Console.WriteLine(e.Message);
        public override void error(int id, long errorTime, int errorCode, string errorMsg, string advancedOrderRejectJson) =>
            Console.WriteLine($"{errorCode} - {errorMsg} ({id})");

        public override void managedAccounts(string accountsList) => Console.WriteLine(accountsList);
        public override void nextValidId(int orderId)             => _nextOrderId = orderId;

        public override void historicalData(int reqId, Bar bar)
        {
            _getTicker(reqId)?.AddBar(bar);
        }

        public override void historicalDataUpdate(int reqId, Bar bar)
        {
            _getTicker(reqId)?.AddTick(bar);
        }

        public override void historicalDataEnd(int reqId, string start, string end)
        {
            var ticker = _getTicker(reqId);
            if (ticker is null) return;
            ticker.Quotes.Sort();
            ticker.Signal.Set();
        }

        public override void realtimeBar(int reqId, long time, double open, double high, double low, double close, decimal volume, decimal WAP, int count)
        {
            var t      = DataProvider.UnixTimestampToDate(time.ToString());
            var ticker = _getTicker(reqId);
            if (ticker is null) return;

            var quote = new SingleQuote((float)open, (float)low, (float)high, (float)close, (long)volume, t);
            quote.SetW((float)WAP);

            var tq = new Blash.TickQuotes();
            tq.Add(ticker.Name, quote);
            _streamer.BroadcastTick(tq);
        }

        ~IBClient() => Disconnect();
    }
}

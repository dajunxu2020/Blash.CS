using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Net;
using System.Threading;
using System.Windows.Forms;
using System.Xml;
using Stock;
using Winsock;
using WPSNET.Common;

namespace Blash
{
    public enum SessionCommand
    {
        GetQuotes                 = 1,
        GetMasterDB               = 2,
        ExecuteQtCommand          = 3,
        ChangeBufferSize          = 4,
        AddSplit                  = 5,
        AddQuote                  = 6,
        UpdateQuote               = 7,
        DeleteQuote               = 8,
        UpdateSecurity            = 9,
        UpdateIndustryRating      = 11,
        UpdateTrackType           = 12,
        StartTradeSession         = 15,
        ExecuteTradeCommand       = 16,
        GetAccountInfo            = 17,
        GetStream                 = 18,
        CancelStream              = 19,
        Backfill                  = 20,
        SaveQuotes                = 21,
        UpdateSecurityDailyWatch  = 25,
        UpdateDailyWatch          = 26,
        SyncQuotes                = 27,
        RedownloadSecurityQuotes  = 28,
        AddTransaction            = 30,
        MergeTransaction          = 31,
        UpdateTransaction         = 32,
        DeleteTransaction         = 33,
        UpdatePosition            = 35,
        UpdateDividend            = 36,
        UpdateTransPosition       = 39,
        UpdateBoeingTransactions  = 50,
        GetCashUsage              = 60,
        UpdateIBToken             = 70,
        GetSecurityXML            = 80,
        UpdateQTStatus            = 90,
        GetMultiQuotes            = 91,
        RestartServer             = 200,
        ComputerControl           = 201,
        UpdateSystemInfo          = 202,
        BroadcastMessage          = 203,
        RetResult                 = 255
    }

    public class ServerInfo
    {
        public DateTime DbSig;
        public bool     QTConnected;
        public int      DownloadThreshold;
    }

    public delegate void ProcessResult(SessionRequest request);

    public class SessionRequest
    {
        private ManualResetEvent           m_WaitEvent;
        private int                        m_TimeOut;
        private Dictionary<string, object> m_Data;
        public  ProcessResult              Process;
        public  object                     Result;
        public  bool                       Dummy;

        public bool IsWaiting => m_WaitEvent != null;

        public bool Wait()
        {
            if (m_TimeOut > 0) return m_WaitEvent.WaitOne(m_TimeOut, true);
            m_WaitEvent.WaitOne();
            return true;
        }

        public void Set() => m_WaitEvent.Set();

        public SessionRequest() { }

        public SessionRequest(ProcessResult resultHandler) => Process = resultHandler;

        public SessionRequest(bool initState, int timeout = 0)
        {
            m_TimeOut   = timeout;
            m_WaitEvent = new ManualResetEvent(initState);
        }

        public void AddData(string key, object value)
        {
            m_Data ??= new Dictionary<string, object>();
            m_Data[key] = value;
        }

        public object GetData(string key) => m_Data?[key];

        public void Execute(object resultObj)
        {
            Result = resultObj;
            if (m_WaitEvent != null) { m_WaitEvent.Set(); return; }
            if (Result == null) return;
            try   { Process(this); }
            catch (Exception ex) { Debug.Print(ex.Message); }
        }
    }

    public class SocketSession
    {
        public struct SessionStats
        {
            public int      packetSent;
            public int      packetRecv;
            public long     byteSent;
            public long     byteRecv;
            public int      numErrors;
            public DateTime start;
        }

        private struct PacketDataInfo
        {
            public int           ID;
            public SessionCommand Command;
        }

        private Winsock.Winsock                  wskSocket;
        private FServer                          m_ServerWin;
        private string                           m_RemoteHost;
        private int                              m_RemotePort;
        private Guid                             m_GUID;
        private int                              m_SessionID;
        private SessionStats                     m_Stats;
        private Dictionary<int, SessionRequest>  m_SessionRequests;
        private int                              m_PacketCounter;

        private void _addRequest(ref PacketData packet, SessionRequest result)
        {
            if (m_SessionRequests.Count > 100)
                throw new Exception("Too many packets pending");
            packet.ID = ++m_PacketCounter;
            m_SessionRequests[packet.ID] = result;
        }

        private SessionRequest _removeRequest(int id)
        {
            if (id <= 0 || !m_SessionRequests.TryGetValue(id, out var result)) return null;
            m_SessionRequests.Remove(id);
            return result;
        }

        public void ResetStats() => m_Stats = new SessionStats { start = DateTime.Now };

        private void _initInstance(Winsock.Winsock socket)
        {
            m_SessionRequests       = new Dictionary<int, SessionRequest>();
            wskSocket               = socket;
            wskSocket.DataArrival    += OnDataArrival;
            wskSocket.ErrorReceived  += OnErrorReceived;
            wskSocket.ReceiveComplete += OnReceiveComplete;
        }

        public SocketSession(Winsock.Winsock socket) => _initInstance(socket);

        public SocketSession(Winsock.Winsock socket, Form serverWin)
        {
            m_ServerWin = (FServer)serverWin;
            _initInstance(socket);
            wskSocket.SendComplete += OnSendComplete;
        }

        public SessionStats Stats      => m_Stats;
        public bool         Active     => wskSocket.State == WinsockStates.Connected;
        public Guid         GUID       { get => m_GUID;      set => m_GUID      = value; }
        public int          ID         { get => m_SessionID; set => m_SessionID = value; }
        public string       RemoteHost { get => m_RemoteHost; set => m_RemoteHost = value; }
        public int          RemotePort { get => m_RemotePort; set => m_RemotePort = value; }
        private string      _Source    => $"{m_RemoteHost}:{m_RemotePort}";

        public void ShowMsg(string msg, string title = null)
        {
            if (string.IsNullOrEmpty(msg)) return;
            if (m_ServerWin == null) MessageBox.Show(msg, title);
            else m_ServerWin.LogServer(m_SessionID, msg);
        }

        public void Execute(PacketData packet) => Execute(packet, null);

        public void Execute(PacketData inPacket, SessionRequest request)
        {
            if (!Active) return;
            if (request != null)
            {
                if (request.IsWaiting ^ (request.Process != null))
                    _addRequest(ref inPacket, request);
                if (request.Dummy)
                {
                    var outPacket = new PacketData
                    {
                        ID      = inPacket.ID,
                        Command = SessionCommand.RetResult
                    };
                    outPacket.AddData(inPacket.Command);
                    _processResult(outPacket);
                    return;
                }
            }
            wskSocket.Send(inPacket);
            m_Stats.packetSent++;
        }

        public void Execute(SessionCommand command, params object[] args)
        {
            SessionRequest dummy = null;
            Execute(ref dummy, command, args);
        }

        public void Execute(ref SessionRequest request, SessionCommand command, params object[] args)
        {
            var sendPacket = new PacketData { Command = command };
            QuoteSeries quotes;

            switch (command)
            {
                case SessionCommand.GetQuotes:  return;
                case SessionCommand.SaveQuotes: return;
                case SessionCommand.GetMasterDB:
                    sendPacket.AddData((bool)args[0]
                        ? new object[] { new DateTime(2001, 10, 1), _getDbFileSize() }
                        : new object[] { MBlash.GetDbSig(), _getDbFileSize() });
                    break;
                case SessionCommand.UpdateQuote:
                    quotes = new QuoteSeries();
                    quotes.AddQuote((SingleQuote)args[0]);
                    sendPacket.AddData(args[1], args[2]);
                    sendPacket.AddQuotes(quotes);
                    break;
                case SessionCommand.AddQuote:
                    quotes = new QuoteSeries();
                    quotes.AddQuote((SingleQuote)args[2]);
                    sendPacket.AddQuotes(quotes);
                    sendPacket.AddData(args[0], args[1]);
                    break;
                case SessionCommand.UpdateBoeingTransactions:
                    sendPacket.AddData(args[0], ((XmlDocument)args[1]).OuterXml); break;
                case SessionCommand.DeleteQuote:
                    sendPacket.AddData(args[0], args[1], args[2]); break;
                case SessionCommand.ChangeBufferSize:
                case SessionCommand.UpdateSecurity:
                case SessionCommand.UpdateDailyWatch:
                case SessionCommand.StartTradeSession:
                case SessionCommand.DeleteTransaction:
                case SessionCommand.RestartServer:
                case SessionCommand.UpdateIBToken:
                case SessionCommand.GetSecurityXML:
                case SessionCommand.ComputerControl:
                case SessionCommand.UpdateQTStatus:
                    sendPacket.AddData(args[0]); break;
                case SessionCommand.AddSplit:
                case SessionCommand.UpdateIndustryRating:
                case SessionCommand.UpdateTrackType:
                case SessionCommand.UpdateTransPosition:
                case SessionCommand.UpdatePosition:
                case SessionCommand.UpdateDividend:
                case SessionCommand.MergeTransaction:
                case SessionCommand.BroadcastMessage:
                    sendPacket.AddData(args[0], args[1]); break;
                case SessionCommand.UpdateSecurityDailyWatch:
                case SessionCommand.ExecuteTradeCommand:
                case SessionCommand.SyncQuotes:
                    sendPacket.AddData(args[0], args[1], args[2]); break;
                case SessionCommand.GetAccountInfo:
                    sendPacket.AddData(args[0], args[1]); break;
                case SessionCommand.Backfill:
                case SessionCommand.GetCashUsage:
                case SessionCommand.GetMultiQuotes:
                case SessionCommand.RedownloadSecurityQuotes:
                    sendPacket.AddData(args[0], args[1], args[2], args[3]); break;
                case SessionCommand.AddTransaction:
                case SessionCommand.UpdateTransaction:
                    sendPacket.AddData(args[0], args[1], args[2], args[3], args[4], args[5], args[6], args[7], args[8]); break;
                case SessionCommand.UpdateSystemInfo:
                    sendPacket.AddData(args[0], args[1], args[2], args[3], args[4]); break;
                default:
                    m_Stats.numErrors++;
                    wskSocket.Close();
                    ShowMsg($"Unknown command {command} being executed on the socket");
                    return;
            }
            Execute(sendPacket, request);
        }

        private void _process(PacketData recvPacket)
        {
            bool   bRet  = false;
            string msg   = string.Empty;
            string title = null;
            var    args  = recvPacket.Data;
            var    sendPacket  = new PacketData { ID = recvPacket.ID };
            var    packetInfo  = new PacketDataInfo { ID = recvPacket.ID, Command = recvPacket.Command };

            try
            {
                switch (recvPacket.Command)
                {
                    case SessionCommand.RetResult:
                        _processResult(recvPacket);
                        break;

                    case SessionCommand.GetQuotes:
                        var loadedQuotes = DataSites.LoadQuotes(
                            (string)args[0], (TimeFrameValue)args[1],
                            (DateTime)args[2], (DateTime)args[3],
                            (bool)args[4], (bool)args[5]);
                        if (loadedQuotes != null)
                        {
                            sendPacket.Command = SessionCommand.RetResult;
                            sendPacket.AddQuotes(loadedQuotes);
                            sendPacket.AddData(SessionCommand.GetQuotes, true, args[0]);
                            Execute(sendPacket);
                        }
                        else _sendResult(packetInfo, false, args[0]);
                        break;

                    case SessionCommand.GetMasterDB:
                        var dbSig = MBlash.GetDbSig();
                        if (dbSig <= (DateTime)args[0])
                        {
                            _sendResult(packetInfo, false);
                        }
                        else
                        {
                            var fileData  = new WinsockFileData();
                            string backup = MasterDB.DataSource + ".bak";
                            bool reset    = !File.Exists(backup) ||
                                new FileInfo(MasterDB.DataSource).Length > 1.1 * new FileInfo(backup).Length;
                            MasterDB.Disconnect();
                            if (reset) MBlash.JetDbExt.CompactDatabase(MasterDB.DataSource, "");
                            File.Copy(MasterDB.DataSource, backup, true);
                            fileData.ReadFile(backup);
                            MasterDB.Connect();
                            sendPacket.Command = SessionCommand.RetResult;
                            sendPacket.AddFile(fileData);
                            sendPacket.AddData(SessionCommand.GetMasterDB, true, MBlash.GetDbSig());
                            Execute(sendPacket);
                            msg = $"Sent '{fileData.FileName}'";
                        }
                        break;

                    case SessionCommand.SyncQuotes:
                        var syncData = new Dictionary<string, object>();
                        _addHistoryQuotes(syncData, (string)args[0], false, (DateTime)args[1]);
                        _addHistoryQuotes(syncData, (string)args[0], true,  (DateTime)args[2]);
                        sendPacket.Command = SessionCommand.RetResult;
                        if (syncData.Count > 0)
                        {
                            sendPacket.AddData(SessionCommand.SyncQuotes, 1, args[0], syncData);
                            msg = $"Synced quotes '{args[0]}'";
                        }
                        else
                        {
                            sendPacket.AddData(SessionCommand.SyncQuotes, 0, args[0]);
                            msg = $"Failed to sync '{args[0]}'";
                        }
                        Execute(sendPacket);
                        break;

                    case SessionCommand.UpdateQuote:
                        bRet = MBlash.g_DataJetDb.UpdateQuote((string)args[0], (bool)args[1], recvPacket.Quotes[0]);
                        _sendResult(packetInfo, bRet);
                        if (bRet) msg = $"Updated {args[0]} {((bool)args[1] ? "intra" : "daily")} quote of {recvPacket.Quotes[0].T:MM/dd/yyyy HH:mm:ss}";
                        break;

                    case SessionCommand.DeleteQuote:
                        bRet = MBlash.g_DataJetDb.DeleteQuote((string)args[0], (bool)args[1], (DateTime)args[2]);
                        _sendResult(packetInfo, bRet);
                        if (bRet) msg = $"Deleted {args[0]} {((bool)args[2] ? "intra" : "daily")} quote of {(DateTime)args[1]:MM/dd/yyyy HH:mm:ss}";
                        break;

                    case SessionCommand.ChangeBufferSize:
                        wskSocket.BufferSize = (int)args[0]; break;

                    case SessionCommand.AddSplit:
                        bRet = MasterDB.AddSplit((string)args[0], (DateTime)args[1], (short)args[2], (short)args[3]);
                        msg  = bRet
                            ? $"added split '{args[0]}' {(DateTime)args[1]:dd-MMM-yy} {args[2]}:{args[3]}"
                            : $"failed to add split '{args[0]}' {(DateTime)args[1]:dd-MMM-yy} {args[2]}:{args[3]}";
                        if (bRet) MBlash.SetDbSig();
                        _sendResult(packetInfo, bRet);
                        break;

                    case SessionCommand.UpdateSecurity:
                        DataJetDB.UpdateSecurityWaps((string)args[0]);
                        bRet = MasterDB.UpdateSecurity((string)args[0], true);
                        if (bRet) { MBlash.SetDbSig(); msg = $"updated '{args[0]}'"; }
                        _sendResult(packetInfo, bRet);
                        break;

                    case SessionCommand.AddQuote:
                        bRet = MBlash.g_DataJetDb.InsertQuote((string)args[0], (bool)args[1], recvPacket.Quotes[0]);
                        msg  = bRet ? $"added quote '{args[0]}'" : $"failed to add quote '{args[0]}'";
                        break;

                    case SessionCommand.UpdateIndustryRating:
                        bRet = MasterDB.UpdateIssueIndustryRating((string)args[0], (int)args[1]);
                        if (bRet) { MBlash.SetDbSig(); msg = $"updated '{args[0]}' industry rating to {args[1]}"; }
                        break;

                    case SessionCommand.UpdateTrackType:
                        bRet = MasterDB.UpdateSecurityTrackType((string)args[0], (int)args[1]);
                        if (bRet) { MBlash.SetDbSig(); msg = $"updated '{args[0]}' issue track type to {args[1]}"; }
                        break;

                    case SessionCommand.UpdateSecurityDailyWatch:
                        bRet = MasterDB.UpdateSecurityDailyWatch((string)args[0], (short)args[1], (float)args[2]);
                        if (bRet) { MBlash.SetDbSig(); msg = $"updated '{args[0]}' issue daily watch"; }
                        break;

                    case SessionCommand.UpdateDailyWatch:
                        bRet = MasterDB.DeleteDailyWatch((DateTime)args[0]);
                        msg  = bRet
                            ? $"Deleted all watches before {(DateTime)args[0]:MM/dd/yyyy}"
                            : $"Failed to delete watches before {(DateTime)args[0]:MM/dd/yyyy}";
                        if (bRet) MBlash.SetDbSig();
                        break;

                    case SessionCommand.AddTransaction:
                        bRet = MasterDB.AddTransaction((TradeBrokers)args[0], (string)args[1], (DateTime)args[2],
                            (string)args[3], (float)args[4], (int)args[5], (float)args[6], (float)args[7], (string)args[8]);
                        msg = bRet
                            ? $"Added {args[3]} '{args[1]}' {args[5]}shares@{args[4]} ID={args[8]}"
                            : $"Failed to add transID {args[8]}";
                        if (bRet) MBlash.SetDbSig();
                        break;

                    case SessionCommand.UpdateTransaction:
                        bRet = MasterDB.UpdateTransaction((int)args[0], (TradeBrokers)args[1], (string)args[2],
                            (DateTime)args[3], (string)args[4], (float)args[5], (int)args[6], (float)args[7], (float)args[8]);
                        msg = bRet ? $"Updated transID {args[0]}" : $"Failed to update transID {args[0]}";
                        if (bRet) MBlash.SetDbSig();
                        break;

                    case SessionCommand.DeleteTransaction:
                        bRet = MasterDB.DeleteTransaction((int)args[0]);
                        msg  = bRet ? $"Deleted transaction {args[0]}" : $"Failed to delete transID {args[0]}";
                        if (bRet) MBlash.SetDbSig();
                        break;

                    case SessionCommand.MergeTransaction:
                        bRet = MasterDB.MergeTransaction((int)args[0], (int)args[1]);
                        msg  = bRet
                            ? $"Set transaction ID to {args[0]} from {args[1]}"
                            : $"Failed to set transaction ID to {args[0]} from {args[1]}";
                        if (bRet) MBlash.SetDbSig();
                        break;

                    case SessionCommand.UpdateTransPosition:
                        bRet = MasterDB.UpdateTransPosition((int)args[0], (int)args[1]);
                        msg  = bRet
                            ? $"Transaction {args[0]} set to position {args[1]}"
                            : $"Failed to set transaction {args[0]} to position {args[1]}";
                        if (bRet) MBlash.SetDbSig();
                        break;

                    case SessionCommand.UpdatePosition:
                    {
                        string posLabel = (string)args[1] == "" ? "Updated" : $"Added {args[1]}";
                        string posVerb  = (string)args[1] == "" ? "update"  : $"add {args[1]}";
                        bRet = MasterDB.UpdatePosition((int)args[0], (string)args[1]);
                        msg  = bRet ? $"{posLabel} position {args[0]}" : $"Failed to {posVerb} position {args[0]}";
                        if (bRet) MBlash.SetDbSig();
                        break;
                    }

                    case SessionCommand.UpdateDividend:
                        bRet = MasterDB.UpdateDividend((int)args[0], (float)args[1]);
                        msg  = bRet
                            ? $"Set ${args[1]:0.00} dividend to position {args[0]}"
                            : $"Failed to set ${args[1]:0.00} dividend to position {args[0]}";
                        if (bRet) MBlash.SetDbSig();
                        break;

                    case SessionCommand.UpdateBoeingTransactions:
                    {
                        var xmlDoc = new XmlDocument();
                        xmlDoc.LoadXml((string)args[1]);
                        int iRet = MasterDB.UpdateBoeingTransactions((int)args[0], xmlDoc);
                        msg = iRet > 0 ? $"Added {iRet} BoeingVIP transactions." : "Failed to update Boeing transactions";
                        if (iRet > 0) MBlash.SetDbSig();
                        break;
                    }

                    case SessionCommand.RestartServer:
                        if (m_ServerWin != null && (int)args[0] == 6677) m_ServerWin.Restart();
                        break;

                    case SessionCommand.GetCashUsage:
                        float usage;
                        try   { usage = MasterDB.GetCashUsage((DateTime)args[0], (DateTime)args[1], (int)args[2], (string)args[3]); }
                        catch { usage = -1; }
                        _sendResult(packetInfo, usage);
                        break;

                    case SessionCommand.UpdateIBToken:
                        MBlash.UpdateIBToken((string)args[0]);
                        msg = "IB token was updated";
                        break;

                    case SessionCommand.GetSecurityXML:
                    {
                        var xmlDoc = SecurityData.GetXML((string)args[0]);
                        if (xmlDoc != null)
                        {
                            sendPacket.Command = SessionCommand.RetResult;
                            sendPacket.AddData(SessionCommand.GetSecurityXML, true, xmlDoc.OuterXml);
                            Execute(sendPacket);
                        }
                        else
                        {
                            _sendResult(packetInfo, false);
                            msg = $"Failed to get '{args[0]}'.xml";
                        }
                        break;
                    }

                    case SessionCommand.ComputerControl:
                        switch ((ComputerControl)args[0])
                        {
                            case ComputerControl.Suspend:   Application.SetSuspendState(PowerState.Suspend,   true, false); break;
                            case ComputerControl.Hibernate: Application.SetSuspendState(PowerState.Hibernate, true, false); break;
                            case ComputerControl.Reboot:    InternetHost.Reboot();   break;
                            case ComputerControl.Shutdown:  InternetHost.Shutdown(); break;
                        }
                        break;

                    case SessionCommand.SaveQuotes:
                    {
                        int count = DataSites.SaveQuotes((string)args[0], (bool)args[1], recvPacket.Quotes);
                        if ((bool)args[1]) MasterDB.UpdateSecurityIntraData((string)args[0], recvPacket.Quotes.Statistics.MinTime);
                        MasterDB.UpdateSecurityDaily((string)args[0], (bool)args[1]);
                        MBlash.SetDbSig();
                        _sendResult(packetInfo, count);
                        msg = $"Saved {count} {((bool)args[1] ? "intra" : "daily")} quotes for {args[0]}";
                        break;
                    }

                    case SessionCommand.BroadcastMessage:
                        if ((string)args[0] != "") title = (string)args[0];
                        msg = (string)args[1];
                        break;

                    case SessionCommand.RedownloadSecurityQuotes:
                    {
                        int nRows = MasterDB.RedownloadSecurityQuotes((string)args[0], (bool)args[1], (DateTime)args[2], (DateTime)args[3]);
                        _sendResult(packetInfo, nRows);
                        msg = $"Redownloaded {nRows} quotes for {args[0]}";
                        break;
                    }

                    default:
                        msg = $"Unknown command {recvPacket.Command} received from {_Source}";
                        break;
                }
            }
            catch (Exception ex)
            {
                msg = $"Error: {recvPacket.Command}, Detail: {ex.Message}";
                m_Stats.numErrors++;
            }
            ShowMsg(msg, title);
        }

        private void _processResult(PacketData recvPacket)
        {
            string   msg     = string.Empty;
            object[] allData = recvPacket.Data;
            var      cmd     = (SessionCommand)allData[0];
            var      request = _removeRequest(recvPacket.ID);

            object[] args = null;
            if (allData.Length > 1)
            {
                args = new object[allData.Length - 1];
                Array.Copy(allData, 1, args, 0, allData.Length - 1);
            }

            switch (cmd)
            {
                case SessionCommand.UpdateQuote:
                    msg = (bool)args[0] ? "Quote updated successfully" : "Failed to update quote";
                    break;

                case SessionCommand.GetQuotes:
                {
                    var col    = (Dictionary<string, object>)request.Result;
                    QuoteSeries quotes = col.TryGetValue("Quotes", out var q) ? (QuoteSeries)q : null;
                    if (args != null && (bool)args[0])
                    {
                        if (quotes == null) quotes = recvPacket.Quotes;
                        else quotes.AppendQuotes(recvPacket.Quotes);
                    }
                    if (quotes == null)
                    {
                        msg = $"Can't retrieve quotes for '{args[1]}'";
                    }
                    else
                    {
                        if (col.TryGetValue("Transform", out var tf))
                            quotes = quotes.Transform((TimeFrameValue)tf);
                        col["Quotes"] = quotes;
                        request.Execute(col);
                    }
                    break;
                }

                case SessionCommand.GetMasterDB:
                    if ((bool)args[0])
                    {
                        if (MessageBox.Show("Received new database file. Want to update?", "",
                            MessageBoxButtons.YesNo) != DialogResult.Yes) return;
                        MasterDB.Disconnect();
                        recvPacket.FileData.SaveFile(MasterDB.DataSource);
                        MBlash.SetDbSig((DateTime)args[1]);
                        MasterDB.Connect();
                        MasterDB.SetDownloadDate(MBlash.Calendar.MaxHistoryDate());
                        MBlash.g_BlashWin.SetupLists();
                    }
                    else msg = "Your current database is up to date";
                    break;

                case SessionCommand.SyncQuotes:
                    if ((int)args[0] == 0)
                    {
                        msg = $"Can't sync quote for {args[1]}";
                    }
                    else
                    {
                        var ht = (Dictionary<string, object>)args[2];
                        if (ht.TryGetValue("IntraData", out var intra)) _setQuotesData((string)args[1], true,  intra);
                        if (ht.TryGetValue("DailyData", out var daily))
                        {
                            _setQuotesData((string)args[1], false, daily);
                            if (daily is WinsockFileData) DataJetDB.RefreshLinks((string)args[1], true);
                        }
                        msg = $"Synced quotes for {args[1]}";
                    }
                    break;

                case SessionCommand.AddSplit:
                    msg = (bool)args[0] ? "Successfully added split ratio"  : "Failed to add split ratio";  break;
                case SessionCommand.UpdateSecurity:
                    msg = (bool)args[0] ? "Successfully updated issue"      : "Failed to update issue";      break;
                case SessionCommand.AddQuote:
                    msg = (bool)args[0] ? "Successfully added quote"        : "Failed to add quote";         break;
                case SessionCommand.DeleteQuote:
                    msg = (bool)args[0] ? "Successfully deleted quote"      : "Failed to delete quote";      break;

                case SessionCommand.ExecuteQtCommand:
                    request.Execute(args[0]); break;

                case SessionCommand.StartTradeSession:
                    request.Result = new object[] { args[0], args[1] };
                    request.Set();
                    break;

                case SessionCommand.ExecuteTradeCommand:
                    if (request != null) { request.Result = args[0]; request.Set(); }
                    break;

                case SessionCommand.GetAccountInfo:
                    request.Execute(args[0]); break;

                case SessionCommand.Backfill:
                    if ((bool)args[0]) request.Result = recvPacket.Quotes;
                    else { request.Result = null; msg = $"Can't retrieve quotes for '{args[1]}'"; }
                    request.Set();
                    break;

                case SessionCommand.GetCashUsage:
                    request.Result = args[0]; request.Set(); break;

                case SessionCommand.GetSecurityXML:
                {
                    if ((bool)args[0])
                    {
                        var xmlDoc = new XmlDocument();
                        xmlDoc.LoadXml((string)args[1]);
                        request.Result = xmlDoc;
                    }
                    else request.Result = null;
                    request.Set();
                    break;
                }

                case SessionCommand.SaveQuotes:
                    msg = $"{args[0]} quotes were saved on BLASH server."; break;

                case SessionCommand.GetMultiQuotes:
                    if ((int)args[0] > 0) request.Execute(args[1]);
                    else msg = "Failed to get multiple quotes";
                    break;

                case SessionCommand.RedownloadSecurityQuotes:
                    msg = (int)args[0] > 0 ? $"{args[0]} quotes redownloaded." : "No quotes redownloaded";
                    break;

                default:
                    msg = $"Unknown command {cmd} received from {_Source}"; break;
            }
            ShowMsg(msg);
        }

        private void _sendResult(PacketDataInfo packetInfo, params object[] args)
        {
            var sendPacket = new PacketData
            {
                Command = SessionCommand.RetResult,
                ID      = packetInfo.ID
            };
            sendPacket.AddData(args.Length switch
            {
                1 => new object[] { packetInfo.Command, args[0] },
                2 => new object[] { packetInfo.Command, args[0], args[1] },
                3 => new object[] { packetInfo.Command, args[0], args[1], args[2] },
                _ => throw new Exception("_sendResult: unsupported arg count")
            });
            Execute(sendPacket);
        }

        private string _getLocalIPAddress()
        {
            var hostEntry = Dns.GetHostEntry(Dns.GetHostName());
            foreach (IPAddress address in hostEntry.AddressList)
                if (address.AddressFamily == System.Net.Sockets.AddressFamily.InterNetwork)
                    return address.ToString();
            return string.Empty;
        }

        public void Connect()
        {
            string destIP = MBlash.g_Config.GetString("System", "QuoteServer");
            if (string.IsNullOrEmpty(destIP)) return;

            string localIP    = _getLocalIPAddress();
            string proxyMask  = MBlash.g_Config.GetString("System", "ProxyMask");
            bool   behindProxy = true;

            if (!string.IsNullOrEmpty(proxyMask))
            {
                int idx = localIP.IndexOf('.');
                idx = localIP.IndexOf('.', idx + 1);
                if (idx > 0)
                {
                    localIP    = localIP.Substring(0, idx);
                    behindProxy = proxyMask.Contains(localIP);
                }
                else behindProxy = false;
            }

            if (behindProxy)
            {
                var sockTunnel = Enum.TryParse<Tunnels>(MBlash.g_Config.GetString("System", "Tunnel"), out var t)
                    ? t : Tunnels.Direct;
                wskSocket.SetTunnel(sockTunnel);
                string proxyIP = MBlash.g_Config.GetString("System", "ProxyServer");
                if (!string.IsNullOrEmpty(proxyIP))
                {
                    wskSocket.Tunnel.Server = proxyIP;
                    wskSocket.Tunnel.Port   = ushort.TryParse(MBlash.g_Config.GetString("System", "ProxyPort"), out var pp) ? pp : (ushort)0;
                }
            }
            else wskSocket.SetTunnel(Tunnels.Direct);

            wskSocket.RemoteHost = destIP;
            wskSocket.RemotePort = ushort.TryParse(MBlash.g_Config.GetString("System", "ServerPort"), out var sp) ? sp : (ushort)0;
            wskSocket.Connect();
        }

        protected void OnDataArrival(object sender, WinsockDataArrivalEventArgs e)
        {
            object obj = wskSocket.Get();
            if (obj is PacketData pd)
            {
                m_Stats.packetRecv++;
                _process(pd);
            }
            else
            {
                m_Stats.numErrors++;
                ShowMsg(obj is string
                    ? $"{e.TotalBytes} bytes unknown string received from {_Source}"
                    : $"{e.TotalBytes} bytes unknown data received from {_Source}");
            }
        }

        protected void OnSendComplete(object sender, WinsockSendEventArgs e)       => m_Stats.byteSent += e.BytesTotal;
        protected void OnReceiveComplete(object sender, WinsockReceiveEventArgs e)  => m_Stats.byteRecv += e.BytesTotal;
        protected void OnErrorReceived(object sender, WinsockErrorReceivedEventArgs e)
        {
            m_Stats.numErrors++;
            ShowMsg($"{e.Message} ({_Source}-{e.Function})");
        }

        private TimeFrameValue _getTransformFreq(TimeFrameValue freq, Dictionary<string, object> col)
        {
            if (MBlash.IsIntradayTimeFrame(freq) ||
                (TimeFrame)freq == TimeFrame.Day  ||
                !col.ContainsKey("Transform"))
                return freq;
            return TimeFrame.Day;
        }

        public void GetRemoteQuotes(ProcessResult resultHandler, string symbol,
            TimeFrameValue freq, DateTime begDate, DateTime endDate,
            bool liveMode, bool rawData, object sessionData = null)
        {
            var request = new SessionRequest(resultHandler);
            request.AddData("TimeFrame", freq);
            if (sessionData != null) request.AddData("SessionData", sessionData);
            request.Result = DataSites.GetLocalQuotes(symbol, freq, ref begDate, endDate, rawData);
            if (begDate > endDate) request.Dummy = true;

            var packet = new PacketData { Command = SessionCommand.GetQuotes };
            packet.AddData(symbol, _getTransformFreq(freq, (Dictionary<string, object>)request.Result),
                begDate, endDate, liveMode, rawData);
            Execute(packet, request);
        }

        public object GetData(SessionCommand cmd, params object[] args)
        {
            var request = new SessionRequest(false, 5000);
            var packet  = new PacketData { Command = cmd };
            packet.AddData(args);
            Execute(packet, request);
            request.Wait();
            return request.Result;
        }

        public void ExecuteQtCmd(ref ProcessResult resultHandler, string apiName, string args)
        {
            var request = new SessionRequest(resultHandler);
            var packet  = new PacketData { Command = SessionCommand.ExecuteQtCommand };
            packet.AddData(apiName, args);
            Execute(packet, request);
        }

        public string ExecuteQtCmd(string apiName, string args)
        {
            var request = new SessionRequest(false, 5000);
            var packet  = new PacketData { Command = SessionCommand.ExecuteQtCommand };
            packet.AddData(apiName, args);
            Execute(packet, request);
            return request.Wait() ? (string)request.Result : null;
        }

        public bool TradeLogin(TradeBrokers broker, ref string info)
        {
            var request = new SessionRequest(false, 5000);
            Execute(ref request, SessionCommand.StartTradeSession, (object)broker);
            if (request.Wait())
            {
                info = (string)((object[])request.Result)[1];
                return (bool)((object[])request.Result)[0];
            }
            info = "Client session login timeout!";
            return false;
        }

        public string ExecuteTradeCmd(TradeBrokers broker, string action, string xmlData, bool noWait)
        {
            if (noWait) { Execute(SessionCommand.ExecuteTradeCommand, broker, action, xmlData); return null; }
            var request = new SessionRequest(false, 5000);
            Execute(ref request, SessionCommand.ExecuteTradeCommand, broker, action, xmlData);
            return request.Wait() ? (string)request.Result : "Trade session timed out";
        }

        public void GetAccountInfo(TradeBrokers broker, AccountInfoTypes infoType, ProcessResult resultHandler)
        {
            var request = new SessionRequest(resultHandler);
            request.AddData("InfoType", infoType);
            var packet = new PacketData { Command = SessionCommand.GetAccountInfo };
            packet.AddData(broker, infoType);
            Execute(packet, request);
        }

        private int _getDbFileSize() => (int)new FileInfo(MasterDB.DataSource).Length;

        private void _addHistoryQuotes(Dictionary<string, object> data, string symbol, bool intraday, DateTime endDate)
        {
            var    sec = SecurityCache.Security(symbol);
            var    cal = sec.Market.Calendar;
            string key = intraday ? "IntraData" : "DailyData";

            DateTime begDate = endDate == default
                ? default
                : cal.GetMinDayAfter(endDate.AddDays(1));

            if (begDate == default)
            {
                string secPath = DataJetDB.GetSecurityPath(symbol, intraday);
                if (!File.Exists(secPath)) return;
                var fileData = new WinsockFileData();
                fileData.ReadFile(secPath);
                data[key] = fileData;
            }
            else
            {
                TimeFrameValue freq = intraday ? TimeFrame.Min1 : TimeFrame.Day;
                var quotes = DataSites.LoadQuotes(symbol, freq, begDate, cal.MaxHistoryDate(), false, true);
                if (quotes != null && quotes.Count > 0)
                    data[key] = quotes;
            }
        }

        private void _setQuotesData(string symbol, bool intraday, object quotesData)
        {
            if (quotesData is WinsockFileData fileData)
                fileData.SaveFile(DataJetDB.GetSecurityPath(symbol, intraday));
            else if (quotesData is QuoteSeries quotes)
                MBlash.g_DataJetDb.InsertQuotes(symbol, intraday, quotes);
        }
    }
}

using System.Diagnostics;
using UI;
using Winsock;
using WPSNET.Common;

namespace Blash
{
    public partial class FServer
    {
        private delegate void LogServerInvoker(int SessionId, string Msg);

        private const int ITEM_ID = 0;
        private const int ITEM_HOST = 1;
        private const int ITEM_PORT = 2;
        private const int ITEM_START = 3;
        private const int ITEM_DURATION = 4;
        private const int ITEM_SENT = 5;
        private const int ITEM_RECV = 6;
        private const int ITEM_ERROR = 7;
        private const int ITEM_PROGRESS = 8;

        private WinsockCollection _wsksConnections;
        private WinsockCollection wsksConnections
        {
            get => _wsksConnections;
            set
            {
                if (_wsksConnections != null)
                {
                    _wsksConnections.CountChanged -= wsksConnections_CountChanged;
                    _wsksConnections.Disconnected -= wsksConnections_Disconnected;
                    _wsksConnections.ErrorReceived -= wsksConnections_OnErrorReceived;
                }
                _wsksConnections = value;
                if (_wsksConnections != null)
                {
                    _wsksConnections.CountChanged += wsksConnections_CountChanged;
                    _wsksConnections.Disconnected += wsksConnections_Disconnected;
                    _wsksConnections.ErrorReceived += wsksConnections_OnErrorReceived;
                }
            }
        }

        private readonly Dictionary<Guid, SocketSession> m_ServerSessions = new();
        private int m_SocketBufferSize;

        public FServer()
        {
            InitializeComponent();
        }

        private void _LogServer(int SessionId, string Msg)
        {
            var item = lvxLog.Items.Insert(0, DateTime.Now.ToString("MM/dd/yy HH:mm:ss"));
            MTools.AddSubItem(item, 1, SessionId == 0 ? "" : SessionId.ToString());
            MTools.AddSubItem(item, 2, Msg);
            if (lvxLog.Items.Count > 300)
                lvxLog.Items.RemoveAt(lvxLog.Items.Count - 1);
        }

        public void LogServer(int SessionId, string Msg)
        {
            if (InvokeRequired)
                Invoke(new LogServerInvoker(_LogServer), new object[] { SessionId, Msg });
            else
                _LogServer(SessionId, Msg);
        }

        private void cmdStart_Click(object sender, EventArgs e) => _startServer();
        private void cmdStop_Click(object sender, EventArgs e) => _stopServer();

        private void _startServer()
        {
            if (wskListen.Protocol == WinsockProtocols.Udp)
            {
                wsksConnections[0].Protocol = WinsockProtocols.Udp;
                wsksConnections[0].Listen();
            }
            else
            {
                wskListen.Listen();
            }
        }

        private void _stopServer()
        {
            if (wskListen.Protocol == WinsockProtocols.Udp)
                wsksConnections[0].Close();
            else
            {
                wskListen.Close();
                _disconnectAll();
            }
        }

        private void _disconnectAll()
        {
            foreach (Guid guid in wsksConnections)
                wsksConnections[guid].Close();
        }

        public void Restart()
        {
            _stopServer();
            _startServer();
        }

        public void BroadcastMsg(string Title, string Message)
        {
            var packet = new PacketData();
            packet.Command = SessionCommand.BroadcastMessage;
            packet.AddData(Title, Message);
            foreach (var session in m_ServerSessions.Values)
            {
                if (session.Active)
                    session.Execute(packet);
            }
        }

        private void _updateSessionProgress(object sender, double percent)
        {
            var session = _findSession(sender);
            var item = lvxSessions.Items[$"K{session.ID}"];
            var pb = lvxSessions.GetEmbeddedControl(ITEM_PROGRESS, item.Index) as ProgressBar;
            pb.Value = (int)Math.Round(percent);
        }

        private int _baseId = 0;
        private int _createNewId()
        {
            if (_baseId == 0)
                _baseId = (int)Math.Round(10000 * (MarketCalendar.DateToInt(DateTime.Now) - 8500)
                        + 100d * Math.Truncate(DateTime.Now.TimeOfDay.TotalMinutes / 16d + 10d));
            return ++_baseId;
        }

        private string _getDurationText(DateTime startTime)
        {
            var ts = DateTime.Now - startTime;
            return $"{(int)Math.Truncate(ts.TotalHours)}:{ts.Minutes:00}:{ts.Seconds:00}";
        }

        private void _updateSession(SocketSession session, bool addNew)
        {
            ListViewItem item;
            if (addNew)
            {
                item = lvxSessions.Items.Insert(0, $"K{session.ID}", $"{session.ID}", "");
                MTools.AddSubItem(item, ITEM_HOST, session.RemoteHost);
                MTools.AddSubItem(item, ITEM_PORT, session.RemotePort.ToString());
                MTools.AddSubItem(item, ITEM_START, $"{session.Stats.start:MM/dd HH:mm:ss}");
            }
            else
            {
                item = lvxSessions.Items[$"K{session.ID}"];
                if (item.ForeColor == Color.FromKnownColor(KnownColor.GrayText))
                    return;
            }

            MTools.AddSubItem(item, ITEM_DURATION, _getDurationText(session.Stats.start));
            MTools.AddSubItem(item, ITEM_SENT, session.Stats.packetSent.ToString());
            MTools.AddSubItem(item, ITEM_RECV, session.Stats.packetRecv.ToString());
            MTools.AddSubItem(item, ITEM_ERROR, session.Stats.numErrors.ToString());

            if (addNew)
            {
                var pb = new ProgressBar { Maximum = 100, Minimum = 0, Value = 0 };
                lvxSessions.AddEmbeddedControl(pb, ITEM_PROGRESS, 0);
            }
        }

        private SocketSession _findSession(object sender)
        {
            if (sender is not Winsock.Winsock wskServer) return null;
            Guid gid = wsksConnections.findGID(wskServer);
            if (gid == Guid.Empty) return null;
            m_ServerSessions.TryGetValue(gid, out var session);
            return session;
        }

        private bool _denyIP(string ip)
        {
            if (ip.Left(10) == "192.168.1.") return false;
            if (ip.Left(7) == "130.76.") return false;
            return false;
        }

        private void wskListen_ConnectionRequest(object sender, WinsockConnectionRequestEventArgs e)
        {
            if (_denyIP(e.ClientIP))
            {
                LogServer(0, $"Rejected connection from {e.ClientIP}");
                e.Cancel = true;
                return;
            }

            Guid gid = wsksConnections.Accept(e.Client);
            var socket = wsksConnections[gid];
            socket.BufferSize = m_SocketBufferSize;
            socket.Compression = WinsockCompression.Modes.Always;
            socket.Disconnected += OnDisconnected;

            var session = new SocketSession(socket, this)
            {
                RemoteHost = e.ClientIP,
                RemotePort = ((System.Net.IPEndPoint)e.Client.RemoteEndPoint).Port,
                GUID = gid,
                ID = _createNewId()
            };
            session.ResetStats();

            m_ServerSessions.Add(gid, session);
            _updateSession(session, true);

            LogServer(session.ID, $"Accepted connection from {session.RemoteHost}:{session.RemotePort}");
            session.Execute(SessionCommand.UpdateSystemInfo,
                MBlash.GetDbSig(),
                MBlash.ActiveStreamer().Active,
                MBlash.g_Config.GetString("Data", "PQAuthKey"),
                MBlash.g_Config.GetString("Data", "PQCacheKey"),
                MBlash.g_Config.GetString("Data", "PQKeyTimestamp"));
        }

        private void wskListen_StateChanged(object sender, WinsockStateChangedEventArgs e)
        {
            switch (wskListen.State)
            {
                case WinsockStates.Listening:
                    cmdStart.Enabled = false;
                    cmdStop.Enabled = true;
                    LogServer(0, "Server started");
                    break;
                case WinsockStates.Closed:
                    cmdStart.Enabled = true;
                    cmdStop.Enabled = false;
                    LogServer(0, "Server stopped");
                    break;
            }
        }

        private void wskListen_OnErrorReceived(object sender, WinsockErrorReceivedEventArgs e)
        {
            LogServer(0, $"Listener - {e.Function}: {e.Message}");
        }

        private void wsksConnections_CountChanged(object sender, WinsockCollectionCountChangedEventArgs e)
        {
            lblCount.Text = $"{e.NewCount}";
        }

        private void wsksConnections_Disconnected(object sender, EventArgs e)
        {
            Debug.Print(sender.ToString());
        }

        private void wsksConnections_OnErrorReceived(object sender, WinsockErrorReceivedEventArgs e)
        {
            var session = _findSession(sender);
            if (session is not null)
                LogServer(session.ID, $"{e.Message} ({e.Function})");
        }

        private void OnDisconnected(object sender, EventArgs e)
        {
            var session = _findSession(sender);
            if (session is null)
            {
                LogServer(0, "Disconnected unknown client");
                return;
            }
            LogServer(session.ID, $"Disconnected {session.RemoteHost}:{session.RemotePort}");

            var item = lvxSessions.Items[$"K{session.ID}"];
            item.ForeColor = Color.FromKnownColor(KnownColor.GrayText);
            lvxSessions.RemoveEmbeddedControl(lvxSessions.GetEmbeddedControl(ITEM_PROGRESS, item.Index));
            m_ServerSessions.Remove(session.GUID);
        }

        private void FServer_FormClosing(object sender, FormClosingEventArgs e)
        {
            _disconnectAll();
            MBlash.g_BlashWin.Show();
        }

        private void FServer_Load(object sender, EventArgs e)
        {
            MBlash.g_BlashServer = this;

            MinimumSize = new Size(Width, Height);
            MaximumSize = new Size(Width, 800);

            lvxSessions.DefaultSortType = ListViewExSortType.None;

            m_SocketBufferSize = MBlash.g_Config.GetValue<string>("System", "ServerBufferSize", "16384").ToInt(16384);
            wskListen.BufferSize = MBlash.g_Config.GetValue<string>("System", "ListenerBuffer", "1024").ToInt(1024);
            wskListen.LocalPort = MBlash.g_Config.GetString("System", "ServerPort").ToInt(0);
            wskListen.RemotePort = wskListen.LocalPort;
            lblPort.Text = $"{wskListen.LocalPort}";
            wsksConnections = new WinsockCollection(true);
            _startServer();

            DateTime minDate = default, maxDate = default;
            if (MasterDB.IsUpdated(ref minDate, ref maxDate))
            {
                lblData.BackColor = Color.GreenYellow;
                lblData.Text = $"Data: {maxDate:MM/dd (dddd)}";
            }
            else
            {
                lblData.BackColor = Color.Red;
                lblData.Text = $"Data: {minDate:MM/dd/yy} - {maxDate:MM/dd/yy}";
            }
        }

        private void cmdToggle_Click(object sender, EventArgs e)
        {
            if (MBlash.g_BlashWin.Visible)
            {
                MBlash.g_BlashWin.Hide();
                cmdToggle.Text = "Show Blash";
            }
            else
            {
                MBlash.g_BlashWin.Show();
                cmdToggle.Text = "Hide Blash";
            }
        }

        private void tmrStats_Tick(object sender, EventArgs e)
        {
            foreach (var session in m_ServerSessions.Values)
                _updateSession(session, false);
        }
    }
}

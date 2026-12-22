using System.ComponentModel;
using System.ComponentModel.Design;

namespace Winsock
{
    /// <History>
    /// 07.17.2007 - Modified the Accept method to properly update the LocalPort
    ///               in use, as well as OnStateChanged method for the same
    ///               reason (but for the Listener when port 0 is specified).
    /// 07.16.2007 - Fixed RaiseEventSafe to allow multiple event handlers.
    /// 07.12.2007 - Changed RemoteServer property to RemoteHost to match
    ///               the original VB6 name.
    ///              Also modified the OnConnected method to update the
    ///               RemoteHost/RemotePort properties before raising the
    ///               Connected event.  This keeps those properties accurate
    ///               to the remote computer whether it be client or server.
    /// 07.09.2007 - Added the Peek function, and enabled the HasData property.
    /// 07.06.2007 - Added the "RaiseEventSafe" method to reuse the event
    ///               calling routine, and also made it so an event won't
    ///               be fired twice.
    /// 06.12.2007 - Added RefreshProperties to "Protocol" allowing "LegacySupport"
    ///               to be refreshed (in the designer) if necessary.
    /// 
    /// </History>

    [ToolboxBitmap(typeof(Winsock), "Winsock.png")]
    [DefaultEvent("ErrorReceived")]
    [Designer(typeof(WinsockDesigner), typeof(IDesigner))]
    public class Winsock : Component
    {

        #region  Private Members 

        private WinsockMonitor m_Monitor; // Provides an interface to the socket
        private int m_LocalPort; // Port to listen on (when listening)
        private int m_maxListenPending; // Size of the listen queue
        private WinsockStates m_State; // Current socket state
                                       // Private m_remoteServer As String '              Server to connect to
                                       // Private m_remotePort As Integer '               Port on server to connect to
        private bool m_Legacy; // Use Legacy support?
        private int m_BufferSize; // Internal buffer size
        private WinsockProtocols m_Protocol; // Network protocol to use
        private bool m_DisconnectSuppress; // Suppresses the Disconnected event when disposing

        private WinsockCompression.Modes m_Compression; // how to compress packet data
        private Tunnel m_Tunnel;                      // SOCKS/Http proxy server 

        #endregion

        #region  Constructor/Disposer 

        /// <summary>
        /// Initializes a new instances of the <see cref="Winsock" /> class.
        /// </summary>
        public Winsock()
        {
            m_Compression = WinsockCompression.Modes.Auto;
            m_Tunnel = new Tunnel(this);
            m_Monitor = new WinsockMonitor(this);
            m_State = WinsockStates.Closed;
            m_LocalPort = 8080;
            m_maxListenPending = 1;
            m_Legacy = false;
            m_BufferSize = AsyncSocket.Buffer_Size;
            m_Protocol = WinsockProtocols.Tcp;
            m_DisconnectSuppress = false;
        }

        public void SetTunnel(Tunnels ProxyType)
        {
            if (ProxyType == Tunnels.SOCKS)
            {
                m_Tunnel = new SocksProxy(this);
            }
            else if (ProxyType == Tunnels.HttpTunnel)
            {
                m_Tunnel = new HttpTunnel(this);
            }
            else
            {
                m_Tunnel = new Tunnel(this);
            }
            m_Tunnel.RemoteHost = "localhost";
            m_Tunnel.RemotePort = 8080;
        }

        private bool disposedValue = false;        // To detect redundant calls
        /// <summary>
        /// Disposes of the connection safely - allowing the connection to close first.
        /// </summary>
        protected override void Dispose(bool disposing)
        {
            if (!disposedValue)
            {
                if (disposing)
                {
                    // TODO: free managed resources when explicitly called
                    if (State != WinsockStates.Closed && State != WinsockStates.Closing)
                    {
                        m_DisconnectSuppress = true;
                        Close();
                    }
                }

                // TODO: free shared unmanaged resources
            }
            disposedValue = true;
            base.Dispose(disposing);
        }

        #endregion

        #region  Events 

        /// <summary>
        /// Occurs when data arrives on the socket.
        /// </summary>
        /// <remarks>Raised only after all parts of the data have been collected.</remarks>
        public event DataArrivalEventHandler DataArrival;

        public delegate void DataArrivalEventHandler(object sender, WinsockDataArrivalEventArgs e);
        /// <summary>
        /// Occurs when sending of data is completed.
        /// </summary>
        public event SendCompleteEventHandler SendComplete;

        public delegate void SendCompleteEventHandler(object sender, WinsockSendEventArgs e);
        /// <summary>
        /// Occurs when disconnected from the remote computer (client and server).
        /// </summary>
        public event DisconnectedEventHandler Disconnected;

        public delegate void DisconnectedEventHandler(object sender, EventArgs e);
        /// <summary>
        /// Occurs when connection is achieved (client and server).
        /// </summary>
        public event ConnectedEventHandler Connected;

        public delegate void ConnectedEventHandler(object sender, WinsockConnectedEventArgs e);
        /// <summary>
        /// Occurs on the server when a client is attempting to connect.
        /// </summary>
        /// <remarks>Client registers connected at this point. Server must Accept in order for it to be connected.</remarks>
        public event ConnectionRequestEventHandler ConnectionRequest;

        public delegate void ConnectionRequestEventHandler(object sender, WinsockConnectionRequestEventArgs e);
        /// <summary>
        /// Occurs when an error is detected in the socket.
        /// </summary>
        /// <remarks>May also be raised on disconnected (depending on disconnect circumstance).</remarks>
        public event ErrorReceivedEventHandler ErrorReceived;

        public delegate void ErrorReceivedEventHandler(object sender, WinsockErrorReceivedEventArgs e);
        /// <summary>
        /// Occurs when the state of the socket changes.
        /// </summary>
        public event StateChangedEventHandler StateChanged;

        public delegate void StateChangedEventHandler(object sender, WinsockStateChangedEventArgs e);
        /// <summary>
        /// Occurs when the send buffer has been sent but not all the data has been sent yet.
        /// </summary>
        public event SendProgressEventHandler SendProgress;

        public delegate void SendProgressEventHandler(object sender, WinsockSendEventArgs e);

        /// <summary>
        /// Occurs when the receive buffer start receiving data but not has received any data yet.
        /// </summary>
        public event ReceiveStartingEventHandler ReceiveStarting;

        public delegate void ReceiveStartingEventHandler(object sender, WinsockReceiveEventArgs e);

        /// <summary>
        /// Occurs when the receive buffer has been filled but not all the data has been received yet.
        /// </summary>
        public event ReceiveProgressEventHandler ReceiveProgress;

        public delegate void ReceiveProgressEventHandler(object sender, WinsockReceiveEventArgs e);
        /// <summary>
        /// Occurs when receiving of data is completed.
        /// </summary>
        public event ReceiveCompleteEventHandler ReceiveComplete;

        public delegate void ReceiveCompleteEventHandler(object sender, WinsockReceiveEventArgs e);

        /// <summary>
        /// Triggers an event declared at module level within a class, form, or document in a thread-safe manner.
        /// </summary>
        /// <param name="ev">The event to be raised.</param>
        /// <param name="args">The arguements for the event.</param>
        private void RaiseEventSafe(Delegate ev, ref object[] args)
        {
            bool bFired;
            if (ev is not null)
            {
                foreach (Delegate singleCast in ev.GetInvocationList())
                {
                    bFired = false;
                    try
                    {
                        ISynchronizeInvoke syncInvoke = null;
                        if (singleCast.Target is ISynchronizeInvoke)
                        {
                            syncInvoke = (ISynchronizeInvoke)singleCast.Target;
                        }
                        if (syncInvoke is not null && syncInvoke.InvokeRequired)
                        {
                            bFired = true;
                            syncInvoke.BeginInvoke(singleCast, args);
                        }
                        else
                        {
                            bFired = true;
                            singleCast.DynamicInvoke(args);
                        }
                    }
                    catch (Exception ex)
                    {
                        if (!bFired)
                            singleCast.DynamicInvoke(args);
                    }
                }
            }
        }

        /// <summary>
        /// Raises the DataArrival event.
        /// </summary>
        protected internal void OnDataArrival(WinsockDataArrivalEventArgs e)
        {
            var argargs = new object[] { this, e };
            RaiseEventSafe(DataArrival, ref argargs);
        }

        /// <summary>
        /// Raises the SendComplete event.
        /// </summary>
        protected internal void OnSendComplete(WinsockSendEventArgs e)
        {
            var argargs = new object[] { this, e };
            RaiseEventSafe(SendComplete, ref argargs);
        }

        /// <summary>
        /// Raises the ReceiveStarting event.
        /// </summary>
        protected internal void OnReceiveStarting(WinsockReceiveEventArgs e)
        {
            var argargs = new object[] { this, e };
            RaiseEventSafe(ReceiveStarting, ref argargs);
        }
        /// <summary>
        /// Raises the ReceiveComplete event.
        /// </summary>
        protected internal void OnReceiveComplete(WinsockReceiveEventArgs e)
        {
            var argargs = new object[] { this, e };
            RaiseEventSafe(ReceiveComplete, ref argargs);
        }

        /// <summary>
        /// Raises the Disconnected Event.
        /// </summary>
        protected internal void OnDisconnected()
        {
            if (m_DisconnectSuppress)
                return;
            var argargs = new object[] { this, new EventArgs() };
            RaiseEventSafe(Disconnected, ref argargs);
        }

        /// <summary>
        /// Raises the Connected event.
        /// </summary>
        protected internal void OnConnected(WinsockConnectedEventArgs e)
        {
            // user isn't changing the properties - code is
            // if coming from the Connect method, it should stay the same
            // if coming from the Accept method, then it should change
            // m_remoteServer = e.SourceIP
            // m_remotePort = e.SourcePort
            // dxu's comments
            // the above code was added recently by author,
            // but haven't tested with my implementation with Proxy yet
            /* TODO ERROR: Skipped IfDirectiveTrivia
            #If 0 Then
            *//* TODO ERROR: Skipped DisabledTextTrivia
                    m_Proxy.RemoteHost = e.SourceIP
                    m_Proxy.RemotePort = e.SourcePort
            *//* TODO ERROR: Skipped EndIfDirectiveTrivia
            #End If
            */
            var argargs = new object[] { this, e };
            RaiseEventSafe(Connected, ref argargs);
        }

        /// <summary>
        /// Raises the ConnectionRequest event, and closes the socket if the ConnectionRequest was rejected.
        /// </summary>
        protected internal void OnConnectionRequest(WinsockConnectionRequestEventArgs e)
        {
            m_LocalPort = m_Monitor.socket_LocalPort;
            var argargs = new object[] { this, e };
            RaiseEventSafe(ConnectionRequest, ref argargs);
            if (e.Cancel)
            {
                e.Client.Disconnect(false);
                e.Client.Close();
            }
        }

        /// <summary>
        /// Raises the ErrorReceived event.
        /// </summary>
        protected internal void OnErrorReceived(WinsockErrorReceivedEventArgs e)
        {
            var argargs = new object[] { this, e };
            RaiseEventSafe(ErrorReceived, ref argargs);
        }

        /// <summary>
        /// Raises the StateChanged event.
        /// </summary>
        protected internal void OnStateChanged(WinsockStateChangedEventArgs e)
        {
            // for a listener the local port should now be established
            // (if specified port was 0) - so make sure the property reflects the port
            if (e.New_State == WinsockStates.Listening)
            {
                m_LocalPort = m_Monitor.socket_LocalPort;
            }
            if (e.New_State != e.Old_State)
            {
                m_State = e.New_State;
                if (!m_Tunnel.HandshakeRequired)
                {
                    var argargs = new object[] { this, e };
                    RaiseEventSafe(StateChanged, ref argargs);
                }
            }
        }

        /// <summary>
        /// Raises the SendProgress event.
        /// </summary>
        protected internal void OnSendProgress(WinsockSendEventArgs e)
        {
            var argargs = new object[] { this, e };
            RaiseEventSafe(SendProgress, ref argargs);
        }

        /// <summary>
        /// Raises the ReceiveProgress event.
        /// </summary>
        protected internal void OnReceiveProgress(WinsockReceiveEventArgs e)
        {
            var argargs = new object[] { this, e };
            RaiseEventSafe(ReceiveProgress, ref argargs);
        }

        /// <summary>
        /// Raises the ErrorReceived event (thread safe).
        /// </summary>
        /// <param name="msg">A String containing the error message.</param>
        /// <param name="func">A String containing the function in which the error originated.</param>
        /// <param name="errCode">The ErrorCode object returned by the socket.</param>
        protected internal void OnError(string msg, string func = null, System.Net.Sockets.SocketError errCode = System.Net.Sockets.SocketError.SocketError, string exDetails = "")
        {
            var x = new WinsockErrorReceivedEventArgs(msg, func, errCode, exDetails);
            OnErrorReceived(x);
        }

        #endregion

        #region  Properties 

        /// <summary>
        /// Gets or sets a value indicating the port the <see cref="Winsock" /> control should listen on.
        /// </summary>
        /// <remarks>Cannot change while listening.</remarks>
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public int LocalPort
        {
            get
            {
                return m_LocalPort;
            }
            set
            {
                if (State == WinsockStates.Listening)
                {
                    throw new Exception("Cannot change the local port while already listening on a port.");
                    return;
                }
                m_LocalPort = value;
            }
        }
        /// <summary>
        /// Gets or sets a value that control the length of the maximum length of the pending connections queue.
        /// </summary>
        /// <remarks>Cannot change while listening.</remarks>
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public int MaxPendingConnections
        {
            get
            {
                return m_maxListenPending;
            }
            set
            {
                if (State == WinsockStates.Listening)
                {
                    throw new Exception("Cannot change the pending connections value while already listening.");
                    return;
                }
                m_maxListenPending = value;
            }
        }
        /// <summary>
        /// Gets or sets a value that determines what server to connect to.
        /// </summary>
        /// <remarks>Can only change if closed or listening.</remarks>
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string RemoteHost
        {
            get
            {
                if (string.IsNullOrEmpty(m_Tunnel.Server))
                {
                    return m_Tunnel.RemoteHost;
                }
                else
                {
                    return m_Tunnel.Server;
                }
            }
            set
            {
                if (State != WinsockStates.Closed && State != WinsockStates.Listening)
                {
                    throw new Exception("Cannot change the remote address while already connected to a remote server.");
                    return;
                }
                m_Tunnel.RemoteHost = value;
            }
        }
        /// <summary>
        /// Gets or sets a value that determines which port on the server to connect to.
        /// </summary>
        /// <remarks>Can only change if closed or listening.</remarks>
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public int RemotePort
        {
            get
            {
                if (string.IsNullOrEmpty(m_Tunnel.Server))
                {
                    return m_Tunnel.RemotePort;
                }
                else
                {
                    return m_Tunnel.Port;
                }
            }
            set
            {
                if (State != WinsockStates.Closed && State != WinsockStates.Listening)
                {
                    throw new Exception("Cannot change the remote port while already connected to a remote server.");
                    return;
                }
                m_Tunnel.RemotePort = value;
            }
        }
        /// <summary>
        /// Gets or sets a value indicating if Legacy support should be used or not.
        /// </summary>
        /// <remarks>Legacy support is to support older winsock style connections.</remarks>
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool LegacySupport
        {
            get
            {
                return m_Legacy;
            }
            set
            {
                if (!value && Protocol == WinsockProtocols.Udp)
                {
                    throw new Exception("Cannot disable legacy support when using UDP.");
                    return;
                }
                m_Legacy = value;
            }
        }
        /// <summary>
        /// Gets a value indicating whether the buffer has data for retrieval.
        /// </summary>
        [Browsable(false)]
        public bool HasData
        {
            get
            {
                if (m_Monitor.CountBuffer() > 0)
                    return true;
                return false;
            }
        }
        /// <summary>
        /// Gets or sets a value indicating the interal size of the byte buffers.
        /// </summary>
        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public int BufferSize
        {
            get
            {
                return m_BufferSize;
            }
            set
            {
                if (value > AsyncSocket.Buffer_Size)
                {
                    value = AsyncSocket.Buffer_Size * (int)Math.Round(value / (double)AsyncSocket.Buffer_Size);
                }
                else
                {
                    value = AsyncSocket.Buffer_Size;
                }
                if (m_BufferSize != value)
                {
                    m_BufferSize = value;
                    m_Monitor.ChangeBuffer();
                }
            }
        }
        /// <summary>
        /// Gets or sets the winsock protocol to use when communicating with the remote computer.
        /// </summary>
        [RefreshProperties(RefreshProperties.All)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public WinsockProtocols Protocol
        {
            get
            {
                return m_Protocol;
            }
            set
            {
                if (State != WinsockStates.Closed)
                {
                    throw new Exception("Cannot change the protocol while listening or connected to a remote server.");
                    return;
                }
                m_Protocol = value;
                if (value == WinsockProtocols.Udp)
                    LegacySupport = true;
            }
        }
        /// <summary>
        /// Gets the state of the <see cref="Winsock" /> control.
        /// </summary>
        [Browsable(false)]
        public WinsockStates State
        {
            get
            {
                return m_State;
            }
        }

        /// <summary>
        /// How to compress packet data
        /// </summary>
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public WinsockCompression.Modes Compression
        {
            get
            {
                return m_Compression;
            }
            set
            {
                m_Compression = value;
            }
        }

        /// <summary>
        /// Proxy server's port (default = 1080)
        /// </summary>
        public Tunnel Tunnel
        {
            get
            {
                return m_Tunnel;
            }
        }


        #endregion

        #region  Methods 

        /// <summary>
        /// Places a <see cref="Winsock" /> in a listening state.
        /// </summary>
        /// <param name="ip">A string containing the IP address to listen on.</param>
        public void Listen(string ip = null)
        {
            if (ip is null)
            {
                m_Monitor.BeginListen(m_LocalPort, m_maxListenPending);
            }
            else
            {
                m_Monitor.BeginListen(m_LocalPort, m_maxListenPending, ip);
            }
        }
        /// <summary>
        /// Places a <see cref="Winsock" /> in a listening state.
        /// </summary>
        /// <param name="port">The port to begin listening on.</param>
        /// <param name="ip">A string containing the IP address to listen on.</param>
        public void Listen(int port, string ip = null)
        {
            LocalPort = port;
            Listen(ip);
        }
        /// <summary>
        /// Closes an open <see cref="Winsock" /> connection.
        /// </summary>
        public void Close()
        {
            m_Monitor.BeginClose();
        }
        /// <summary>
        /// Accepts a client connect as valid and begins to monitor it for incoming data.
        /// </summary>
        /// <param name="client">A <see cref="System.Net.Sockets.Socket" /> that represent the client being accepted.</param>
        public void Accept(System.Net.Sockets.Socket client)
        {
            m_Monitor.DoAccept(client);
            // make sure the local port property matches the
            // actual local port in use.
            m_LocalPort = m_Monitor.socket_LocalPort;
        }
        /// <summary>
        /// Establishes a connection to a remote host.
        /// </summary>
        public void Connect()
        {
            m_Monitor.DoConnect(RemoteHost, RemotePort);
        }
        /// <summary>
        /// Establishes a connection to a remote host.
        /// </summary>
        /// <param name="remoteHostOrIP">A <see cref="System.String" /> containing the Hostname or IP address of the remote host.</param>
        /// <param name="remote_Port">A value indicating the port on the remote host to connect to.</param>
        public void Connect(string remoteHostOrIP, int remote_Port)
        {
            RemoteHost = remoteHostOrIP;
            RemotePort = remote_Port;
            Connect();
        }
        /// <summary>
        /// Gets the local machine's IP address(es).
        /// </summary>
        public string[] LocalIP()
        {
            var h = System.Net.Dns.GetHostEntry(System.Net.Dns.GetHostName());
            var s = new string[h.AddressList.Length];
            for (int i = 0, loopTo = h.AddressList.Length - 1; i <= loopTo; i++)
                s[i] = ((System.Net.IPAddress)h.AddressList.GetValue(i)).ToString();
            return s;
        }

        /// <summary>
        /// Sends an object to a connected socket on a remote computer.
        /// </summary>
        /// <param name="data">The object to send.</param>
        /// <remarks>
        /// The object is first serialized using a BinaryFormatter - unless
        /// it is already a byte array, in which case it just sends the byte array.
        /// </remarks>
        public void Send(object data)
        {
            byte[] byt = ObjectPacker.GetBytes(data);
            if (!(m_Tunnel.HandshakeRequired | m_Legacy))
            {
                byt = WinsockCompression.Compress(byt, m_Compression, m_BufferSize);
            }
            m_Monitor.Send(byt);
        }

        /// <summary>
        /// Sends a file to a connected socket on a remote computer.
        /// </summary>
        /// <param name="filename">The full path to the file you want to send.</param>
        /// <remarks>
        /// Creates a special file object to send, so the receiving end knows what to do with it.
        /// </remarks>
        public void SendFile(string filename)
        {
            var wsf = new WinsockFileData();
            if (wsf.ReadFile(filename))
            {
                if (LegacySupport)
                {
                    Send(wsf.FileData);
                }
                else
                {
                    Send(wsf);
                }
            }
        }

        /// <summary>
        /// Gets the next object from the buffer, removing it from the buffer.
        /// </summary>
        /// <returns>
        /// A Deserialized object or if it can't be deserialized the byte array.
        /// </returns>
        public object Get()
        {
            byte[] byt = m_Monitor.GetData();

            object x;
            if (m_Tunnel.HandshakeRequired | m_Legacy)
            {
                // x = ObjectPacker.GetObject(byt)
                x = byt;
            }
            else
            {
                x = ObjectPacker.GetObject(WinsockCompression.Decompress(byt));
            }
            return x;
        }

        /// <summary>
        /// Gets the next object from the buffer, leaving it in the buffer.
        /// </summary>
        /// <returns>
        /// A Deserialized object or if it can't be deserialized the byte array.
        /// </returns>
        public object Peek()
        {
            byte[] byt = m_Monitor.PeekData();
            object x;
            if (m_Legacy)
            {
                x = byt;
            }
            else
            {
                x = ObjectPacker.GetObject(WinsockCompression.Decompress(byt));
            }
            return x;
        }

        #endregion

    }
}
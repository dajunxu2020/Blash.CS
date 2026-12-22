using System.Net;
using System.Net.Sockets;

namespace Winsock
{

    /// <summary>
    /// A "monitor" for the <see cref="Winsock" /> class.
    /// Holds all the functionality and calls back to the Winsock class to notify the user.
    /// </summary>
    /// <history>
    /// 07.09.2007 - Added the PeekData function.
    /// </history>
    public class WinsockMonitor
    {

        #region  Private Members 

        private Winsock m_Parent; // The parent object that holds the events
        private AsyncSocket m_Sock; // The socket that performs all the network actions

        #endregion

        #region  Constructor 

        /// <summary>
        /// Initializes a new instance of the WinsockMonitor class.
        /// </summary>
        /// <param name="wskWinsock">The Winsock parent that is to be "monitored."</param>
        public WinsockMonitor(Winsock wskWinsock)
        {
            m_Parent = wskWinsock;
            m_Sock = null;
        }

        #endregion

        #region  Properties 

        // All the properties here are just to provide a conduit so the
        // socket can see the property of the component itself.

        /// <summary>
        /// Gets the local port from the socket (for use when specified port is 0)
        /// </summary>
        internal int socket_LocalPort
        {
            get
            {
                return m_Sock.LocalPort;
            }
        }

        /// <summary>
        /// Gets the state of the control.
        /// </summary>
        internal WinsockStates State
        {
            get
            {
                return m_Parent.State;
            }
        }
        /// <summary>
        /// Gets a value indicating if Legacy support should be used or not.
        /// </summary>
        /// <remarks>Legacy support is to support older winsock style connections.</remarks>
        internal bool Legacy_Support
        {
            get
            {
                return m_Parent.LegacySupport;
            }
        }
        /// <summary>
        /// Gets the winsock protocol to use when communicating with the remote computer.
        /// </summary>
        internal WinsockProtocols Protocol
        {
            get
            {
                return m_Parent.Protocol;
            }
        }
        /// <summary>
        /// Gets a value that determines what server to connect to.
        /// </summary>
        internal string RemoteServer
        {
            get
            {
                return m_Parent.RemoteHost;
            }
        }
        /// <summary>
        /// Gets a value that determines which port on the server to connect to.
        /// </summary>
        internal int RemotePort
        {
            get
            {
                return m_Parent.RemotePort;
            }
        }

        #endregion

        #region  Public Methods 

        #region  Closing methods 

        /// <summary>
        /// Begins the closing procedure.
        /// </summary>
        /// <remarks>Called from the parent.</remarks>
        public void BeginClose()
        {
            if (m_Sock is not null)
            {
                m_Sock.Close();
            }
        }

        /// <summary>
        /// Notifies the parent that closing has begun.
        /// </summary>
        /// <remarks>Called from the socket.</remarks>
        public void ClosingBegun()
        {
            var scev = new WinsockStateChangedEventArgs(m_Parent.State, WinsockStates.Closing);
            m_Parent.OnStateChanged(scev);
        }

        /// <summary>
        /// Notifies the parent that closing has finished.
        /// </summary>
        /// <remarks>Called from the socket.</remarks>
        public void CloseDone()
        {
            var scev = new WinsockStateChangedEventArgs(m_Parent.State, WinsockStates.Closed);
            m_Parent.OnStateChanged(scev);
            m_Parent.OnDisconnected();
            m_Sock._closing = false;
        }

        #endregion

        #region  Listening methods 

        /// <summary>
        /// Begins the listening procedure.
        /// </summary>
        /// <param name="port">The port on which to begin listening.</param>
        /// <param name="max_pending">The maximum number of pending connections in the queue.</param>
        /// <remarks>Called from the parent.</remarks>
        public void BeginListen(int port, int max_pending)
        {
            if (m_Parent.State == WinsockStates.Listening)
                return;
            if (m_Parent.State != WinsockStates.Closed)
            {
                throw new Exception("Cannot begin listening when already connected to a remote source.");
                return;
            }
            m_Sock = new AsyncSocket(this, m_Parent.BufferSize);
            m_Sock.Listen(port, max_pending);
        }

        /// <summary>
        /// Begins the listening procedure.
        /// </summary>
        /// <param name="port">The port on which to begin listening.</param>
        /// <param name="max_pending">The maximum number of pending connections in the queue.</param>
        /// <param name="ip">A string containing the IP address to listen on.</param>
        /// <remarks>Called from the parent.</remarks>
        public void BeginListen(int port, int max_pending, string ip)
        {
            if (m_Parent.State == WinsockStates.Listening)
                return;
            if (m_Parent.State != WinsockStates.Closed)
            {
                throw new Exception("Cannot begin listening when already connected to a remote source.");
                return;
            }
            IPAddress ipAddr = null;
            try
            {
                ipAddr = IPAddress.Parse(ip);
            }
            catch (Exception ex)
            {
                ipAddr = null;
            }
            m_Sock = new AsyncSocket(this, m_Parent.BufferSize);
            if (ipAddr is null)
            {
                m_Sock.Listen(port, max_pending);
            }
            else
            {
                m_Sock.Listen(port, max_pending, ipAddr);
            }
        }

        /// <summary>
        /// Notifies the parent that listening has started.
        /// </summary>
        /// <remarks>Called from the socket.</remarks>
        public void ListeningStarted()
        {
            var scev = new WinsockStateChangedEventArgs(m_Parent.State, WinsockStates.Listening);
            m_Parent.OnStateChanged(scev);
        }

        /// <summary>
        /// Notifies the parent that a client has attempted to connect.
        /// </summary>
        /// <param name="client">The client attempting to connect.</param>
        /// <remarks>Called from the socket.</remarks>
        public void ClientReceived(Socket client)
        {
            var crev = new WinsockConnectionRequestEventArgs(client);
            m_Parent.OnConnectionRequest(crev);
        }

        /// <summary>
        /// Accepts a client, and starts listening for data.
        /// </summary>
        /// <param name="client">The client to accept.</param>
        /// <remarks>Called from the parent.</remarks>
        public void DoAccept(Socket client)
        {
            m_Sock = new AsyncSocket(this, client, m_Parent.BufferSize);
            if (m_Sock is not null)
            {
                var scev = new WinsockStateChangedEventArgs(m_Parent.State, WinsockStates.Connected);
                m_Parent.OnStateChanged(scev);
                var cev = new WinsockConnectedEventArgs(m_Sock.RemoteIP, m_Sock.RemotePort);
                m_Parent.OnConnected(cev);
            }
        }

        #endregion

        #region  Connect methods 

        /// <summary>
        /// Starts the connect process - first by starting to resolve the address given.
        /// </summary>
        /// <param name="host">The IP address or hostname of the remote computer.</param>
        /// <param name="port">The port number on which to connect.</param>
        public void DoConnect(string host, int port)
        {
            if (State == WinsockStates.Listening)
            {
                throw new Exception("Cannot connect to a server when listening for incoming connections.");
                return;
            }
            if (State != WinsockStates.Closed)
            {
                throw new Exception("Cannot connect to a server when already connected to a remote source.");
                return;
            }
            var scev = new WinsockStateChangedEventArgs(m_Parent.State, WinsockStates.ResolvingHost);
            m_Parent.OnStateChanged(scev);
            Dns.BeginGetHostEntry(host, new AsyncCallback(DoConnectCallback), port);
        }

        /// <summary>
        /// The callback method for resolving the address given - starts the socket on connecting.
        /// </summary>
        public void DoConnectCallback(IAsyncResult ar)
        {
            int port = (int)ar.AsyncState;
            IPHostEntry resolved = null;
            IPAddress destIP = null;
            try
            {
                destIP = IPAddress.Parse(m_Parent.RemoteHost);
            }
            catch (FormatException ex)
            {
                // wrong assumption its in domain name format "www.microsoft.com"
                destIP = null;
            }

            if (destIP is null)
            {
                try
                {
                    resolved = Dns.EndGetHostEntry(ar);
                    if (resolved.AddressList.Length > 0)
                    {
                        destIP = resolved.AddressList[0];
                    }
                }
                catch (SocketException ResolveEx)
                {
                    resolved = null;
                }
            }

            if (destIP is null)
            {
                var scev = new WinsockStateChangedEventArgs(m_Parent.State, WinsockStates.Closed);
                m_Parent.OnStateChanged(scev);
                string name = m_Parent.RemoteHost;
                if (resolved is not null)
                    name = "\"" + resolved.HostName + "\" ";
                m_Parent.OnError("Hostname " + name + "could not be resolved.", "WinsockMonitor.DoConnectCallback");
                return;
            }
            if (State != WinsockStates.ResolvingHost)
                return;
            var scev2 = new WinsockStateChangedEventArgs(m_Parent.State, WinsockStates.HostResolved);
            m_Parent.OnStateChanged(scev2);
            if (m_Sock is null)
                m_Sock = new AsyncSocket(this, m_Parent.BufferSize);
            if (State != WinsockStates.HostResolved)
                return;
            // IPv4/IPv6 determined during resolve.
            m_Sock.Connect(destIP, port);
        }

        /// <summary>
        /// Notifies the parent that a connection is trying to be established.
        /// </summary>
        /// <remarks>Called from the socket.</remarks>
        public void ConnectStarted()
        {
            var scev = new WinsockStateChangedEventArgs(m_Parent.State, WinsockStates.Connecting);
            m_Parent.OnStateChanged(scev);
        }

        /// <summary>
        /// Notifies the parent that a connection was established.
        /// </summary>
        /// <remarks>Called from the socket.</remarks>
        public void ConnectFinished()
        {
            var scev = new WinsockStateChangedEventArgs(m_Parent.State, WinsockStates.Connected);
            m_Parent.OnStateChanged(scev);
            if (m_Parent.Tunnel.HandshakeRequired)
            {
                m_Parent.Tunnel.StartHandshake();
                // connect event will be raised from SocksProxy.ProcessPacket()
                return;
            }
            var cev = new WinsockConnectedEventArgs(m_Sock.RemoteIP, m_Sock.RemotePort);
            m_Parent.OnConnected(cev);
        }

        #endregion

        #region  Send methods 

        /// <summary>
        /// Starts the sending routine of the specified data.
        /// </summary>
        /// <param name="byt">The data to send to the remote computer.</param>
        public void Send(byte[] byt)
        {
            if (!CheckSendState())
                return;
            m_Sock.Send(byt);
        }

        /// <summary>
        /// Notifies the parent that the sending has been completed.
        /// </summary>
        /// <param name="remoteIP">The IP address the data was sent to.</param>
        /// <param name="bytesSent">The total number of bytes actually sent.</param>
        /// <param name="bytesTotal">The number of bytes that should have been sent.</param>
        /// <remarks>Called by the socket.</remarks>
        public void SendCompleted(string remoteIP, int bytesSent, int bytesTotal)
        {
            var scev = new WinsockSendEventArgs(remoteIP, bytesSent, bytesTotal);
            m_Parent.OnSendComplete(scev);
        }

        /// <summary>
        /// Notifies the parent that a full buffer was sent.
        /// </summary>
        /// <param name="remoteIP">The IP address the data was sent to.</param>
        /// <param name="bytesSent">The number of bytes sent so far.</param>
        /// <param name="bytesTotal">The total number of bytes to be sent.</param>
        /// <remarks>Called by the socket.</remarks>
        public void SendProgress(string remoteIP, int bytesSent, int bytesTotal)
        {
            var scev = new WinsockSendEventArgs(remoteIP, bytesSent, bytesTotal);
            m_Parent.OnSendProgress(scev);
        }

        /// <summary>
        /// Notifies the parent that the receiving has been completed.
        /// </summary>
        /// <param name="remoteIP">The IP address the data was received from.</param>
        /// <param name="bytesTotal">The number of bytes that should have been received.</param>
        /// <remarks>Called by the socket.</remarks>
        public void ReceiveStarting(string remoteIP, int bytesTotal)
        {
            var scev = new WinsockReceiveEventArgs(remoteIP, 0, bytesTotal);
            m_Parent.OnReceiveStarting(scev);
        }

        /// <summary>
        /// Notifies the parent that the receiving has been completed.
        /// </summary>
        /// <param name="remoteIP">The IP address the data was received from.</param>
        /// <param name="bytesTotal">The number of bytes that should have been received.</param>
        /// <remarks>Called by the socket.</remarks>
        public void ReceiveCompleted(string remoteIP, int bytesTotal)
        {
            var scev = new WinsockReceiveEventArgs(remoteIP, bytesTotal, bytesTotal);
            m_Parent.OnReceiveComplete(scev);
        }

        /// <summary>
        /// Notifies the parent that a full buffer was received.
        /// </summary>
        /// <param name="remoteIP">The IP address the data was received from.</param>
        /// <param name="bytesReceived">The number of bytes received so far.</param>
        /// <param name="bytesTotal">The total number of bytes to be received.</param>
        /// <remarks>Called by the socket.</remarks>
        public void ReceiveProgress(string remoteIP, int bytesReceived, int bytesTotal)
        {
            var scev = new WinsockReceiveEventArgs(remoteIP, bytesReceived, bytesTotal);
            m_Parent.OnReceiveProgress(scev);
        }

        #endregion

        #region  Get methods 

        /// <summary>
        /// Retrieves the data received from the socket's buffer.
        /// </summary>
        /// <remarks>Called from the parent.</remarks>
        public byte[] GetData()
        {
            byte[] dt = m_Sock.GetData();
            return dt;
        }

        /// <summary>
        /// Retrieves the data received from the socket's buffer, without removing it.
        /// </summary>
        public byte[] PeekData()
        {
            byte[] dt = m_Sock.PeekData();
            return dt;
        }

        /// <summary>
        /// Gets a value showing the number of objects in the socket's buffer.
        /// </summary>
        /// <remarks>Called from the parent.</remarks>
        public int CountBuffer()
        {
            return m_Sock.BufferCount;
        }

        /// <summary>
        /// Notifies the parent that data was received.
        /// </summary>
        /// <param name="totalBytes">The number of bytes received.</param>
        /// <param name="source_ip">The IP the bytes originated from.</param>
        /// <param name="source_port">The port the bytes came on.</param>
        /// <remarks>Called from the socket.</remarks>
        public void DataReceived(int totalBytes, string source_ip, int source_port)
        {
            if (m_Parent.Tunnel.HandshakeRequired)
            {
                m_Parent.Tunnel.ProcessHandshake();
                // don't raise any DataArrival events until handshaking is done
                return;
            }
            ReceiveCompleted(source_ip, totalBytes - 1); // minus 1 byte for compression mode
            var daev = new WinsockDataArrivalEventArgs(totalBytes, source_ip, source_port);
            m_Parent.OnDataArrival(daev);
        }

        #endregion

        #region  Error methods 

        /// <summary>
        /// Notifies the parent that the socket had an error.
        /// </summary>
        /// <param name="msg">The error message.</param>
        /// <param name="function_name">The method the error originated in.</param>
        /// <param name="errCode">The error code of the socket.</param>
        /// <param name="exDetails">Extended details on the error message.</param>
        /// <remarks>Called from the socket.</remarks>
        public void ErrorNotify(string msg, string function_name, SocketError errCode = SocketError.SocketError, string exDetails = "")
        {
            m_Parent.OnError(msg, function_name, errCode, exDetails);
        }

        #endregion

        #endregion

        #region  Private Methods 

        /// <summary>
        /// Checks whether the socket is allowed to send data at the current moment.
        /// </summary>
        private bool CheckSendState()
        {
            if (m_Parent.Protocol == WinsockProtocols.Tcp && m_Parent.State == WinsockStates.Listening)
            {
                throw new Exception("Cannot send data while listening for connections.");
                return false;
            }
            if (m_Parent.Protocol == WinsockProtocols.Tcp)
            {
                if (m_Parent.State != WinsockStates.Connected)
                {
                    throw new Exception("Cannot send data while not connected.");
                    return false;
                }
            }
            else if (m_Sock is null)
                m_Sock = new AsyncSocket(this, m_Parent.BufferSize);
            return true;
        }

        #endregion

        internal void ChangeBuffer()
        {
            if (m_Sock is not null)
            {
                m_Sock.incBufferSize = m_Parent.BufferSize;
            }
        }

    }
}
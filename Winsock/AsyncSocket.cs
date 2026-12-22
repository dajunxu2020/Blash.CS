using System.Net;
using System.Net.Sockets;
using System.Text;

namespace Winsock
{

    /// <summary>
    /// A class that encapsulates the raw functions of the Socket.
    /// </summary>
    /// <history>
    /// 08.24.2007 - Added a missed ReleaseMutex to SendToCallback.
    /// 08.21.2007 - Added a Mutex in the send routines to prevent cross-thread simultaneous
    ///               access to the sending buffer (sBuffer).
    /// 08.01.2007 - Fixed UDP sending to not error out.
    /// 07.30.2007 - Fixed closing statement.  BeginDisconnect was causing problems,
    ///               so I removed that and used the standard Close() method.
    /// 07.24.2007 - Fixed Send to allow UDP to listen and send at the same time.
    /// 07.17.2007 - Added the LocalPort property (for when specified port is 0)
    /// 07.09.2007 - Added the PeekData function
    /// </history>
    public class AsyncSocket
    {

        public const int Buffer_Size = 1024; // 131072 '65536 '32768 '16384 '8192 '4096 '2048 '1024

        #region  Private Members 

        private WinsockMonitor m_Monitor; // Allows for events to be raised
        private Socket m_sock; // for IPv4 (listening only) IPv4 or IPv6 (connection)
        private Socket m_sock2; // for IPv6 (listening only)
        internal int incBufferSize = Buffer_Size; // The buffer size of the socket
        private Queue<byte[]> qBuffer; // The Buffer Queue - where objects wait to be picked up by the Get() method
        private LinkedList<byte[]> sBuffer; // The Send buffer Queue - where objects wait to be sent
                                            // Private byteBuffer(incBufferSize) As Byte '   Stores the incoming bytes waiting to be processed
        private byte[] byteBuffer; // Stores the incoming bytes waiting to be processed

        private int m_bytesReceived = 0; // number of bytes received

        private ByteBufferCol _buff; // Temporary byte buffer - used while an object is being assembled
        private int _sizeComing = -1; // The size of the incoming byte
        private byte _firstDelim = 0; // The delimiter used on the incoming object to separate the packet header from the object
        private bool bSending = false; // Boolean to determine if we are currently sending or not.
        private Mutex sBufferMutex = new Mutex();

        protected internal bool _closing = false; // Prevents the Close() method from being run while it already running

        #endregion

        #region  Constructors 

        /// <summary>
        /// Initializes a new instance of the AsyncSocket class.
        /// </summary>
        /// <param name="winsock_monitor">The Monitor to report to.</param>
        /// <param name="inc_size">A buffer size for the socket.</param>
        public AsyncSocket(WinsockMonitor winsock_monitor, int inc_size)
        {
            sBuffer = new LinkedList<byte[]>();
            qBuffer = new Queue<byte[]>();
            _buff = new ByteBufferCol();
            incBufferSize = inc_size;
            // ReDim byteBuffer(incBufferSize)
            m_Monitor = winsock_monitor;
            _closing = false;
        }

        /// <summary>
        /// Initializes a new instance of the AsyncSocket class.
        /// </summary>
        /// <param name="winsock_monitor">The Monitor to report to.</param>
        /// <param name="client">An open socket - used for accepting - to start listening for data on.</param>
        /// <param name="inc_size">A buffer size for the socket.</param>
        public AsyncSocket(WinsockMonitor winsock_monitor, Socket client, int inc_size)
        {
            sBuffer = new LinkedList<byte[]>();
            qBuffer = new Queue<byte[]>();
            _buff = new ByteBufferCol();
            incBufferSize = inc_size;
            // ReDim byteBuffer(incBufferSize)
            m_Monitor = winsock_monitor;
            m_sock = client;
            _closing = false;
            Receive();
        }

        #endregion

        #region  Public Properties 

        /// <summary>
        /// Gets a value containing the remote IP address.
        /// </summary>
        public string RemoteIP
        {
            get
            {
                IPEndPoint rEP = (IPEndPoint)m_sock.RemoteEndPoint;
                return rEP.Address.ToString();
            }
        }

        /// <summary>
        /// Gets a value containing the remote port number.
        /// </summary>
        public int RemotePort
        {
            get
            {
                IPEndPoint rEP = (IPEndPoint)m_sock.RemoteEndPoint;
                return rEP.Port;
            }
        }

        /// <summary>
        /// Gets a value containing the local port number.
        /// </summary>
        public int LocalPort
        {
            get
            {
                IPEndPoint lEP = (IPEndPoint)m_sock.LocalEndPoint;
                return lEP.Port;
            }
        }

        /// <summary>
        /// Gets a value that contains the number of items in the buffer.
        /// </summary>
        public int BufferCount
        {
            get
            {
                return qBuffer.Count;
            }
        }

        #endregion

        #region  Public Methods 

        /// <summary>
        /// Gets the first object in the buffer and removes it.
        /// </summary>
        public byte[] GetData()
        {
            if (qBuffer.Count == 0)
                return null;
            return qBuffer.Dequeue();
        }

        /// <summary>
        /// Gets the first object in the buffer but leaves it there.
        /// </summary>
        public byte[] PeekData()
        {
            if (qBuffer.Count == 0)
                return null;
            return qBuffer.Peek();
        }

        /// <summary>
        /// Closes the socket if its already open or listening.
        /// </summary>
        public void Close()
        {
            try
            {
                if (_closing)
                    return;
                _closing = true;
                if (m_Monitor.State == WinsockStates.Closed)
                    return;
                if (m_Monitor.State == WinsockStates.Listening)
                {
                    m_Monitor.ClosingBegun();
                    if (m_Monitor.Protocol == WinsockProtocols.Tcp)
                    {
                        if (m_sock is not null)
                        {
                            m_sock.Close();
                        }
                        if (m_sock2 is not null)
                        {
                            m_sock2.Close();
                        }
                    }
                    else
                    {
                        if (m_sock is not null)
                        {
                            m_sock.Close();
                        }
                        if (m_sock2 is not null)
                        {
                            m_sock2.Close();
                        }
                    }
                    m_Monitor.CloseDone();
                }
                else if (m_Monitor.State == WinsockStates.Connected)
                {
                    m_Monitor.ClosingBegun();
                    // m_sock.BeginDisconnect(False, New AsyncCallback(AddressOf CloseCallback), m_sock)
                    m_sock.Close();
                    m_Monitor.CloseDone();
                }
                else
                {
                    m_Monitor.CloseDone();
                }
            }
            catch (Exception ex)
            {
                if (ex.InnerException is not null)
                {
                    m_Monitor.ErrorNotify(ex.Message, "AsyncSocket.Close", exDetails: ex.InnerException.Message);
                }
                else
                {
                    m_Monitor.ErrorNotify(ex.Message, "AsyncSocket.Close");
                }
            }
        }

        /// <summary>
        /// Starts Listening for incoming connections.  For UDP sockets it starts listening for incoming data.
        /// </summary>
        /// <param name="port">The port to start listening on.</param>
        /// <param name="max_pending">The maximum length of the pending connections queue.</param>
        public void Listen(int port, int max_pending)
        {
            try
            {
                if (m_Monitor.Protocol == WinsockProtocols.Tcp)
                {
                    // Start listening on IPv4 - if available
                    if (Socket.SupportsIPv4)
                    {
                        m_sock = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
                        var ipLocal = new IPEndPoint(IPAddress.Any, port);
                        m_sock.Bind(ipLocal);
                        m_sock.Listen(max_pending);
                        m_sock.BeginAccept(new AsyncCallback(ListenCallback), m_sock);
                    }
                    // Start listening on IPv6 - if available
                    if (Socket.OSSupportsIPv6)
                    {
                        m_sock2 = new Socket(AddressFamily.InterNetworkV6, SocketType.Stream, ProtocolType.Tcp);
                        var ipLocal2 = new IPEndPoint(IPAddress.IPv6Any, port);
                        m_sock2.Bind(ipLocal2);
                        m_sock2.Listen(max_pending);
                        m_sock2.BeginAccept(new AsyncCallback(ListenCallback), m_sock2);
                    }
                    m_Monitor.ListeningStarted();
                }
                else if (m_Monitor.Protocol == WinsockProtocols.Udp)
                {
                    if (port <= 0)
                    {
                        throw new ArgumentException("While port 0 works for getting random port for UPD, there is no way for the server operator to know the port used until a completed send/receive method call is used which means the port is known already.", "port");
                    }
                    if (Socket.SupportsIPv4)
                    {
                        var xe = new UdpReceiveState();
                        m_sock = new Socket(AddressFamily.InterNetwork, SocketType.Dgram, ProtocolType.Udp);

                        var ipe = new IPEndPoint(IPAddress.Any, port);
                        m_sock.Bind(ipe);

                        var ipeSender = new IPEndPoint(IPAddress.Any, 0);
                        xe.SendingSocket = m_sock;
                        xe.ReceivingEndpoint = ipeSender;
                        m_sock.BeginReceiveFrom(byteBuffer, 0, incBufferSize, SocketFlags.None, ref xe.ReceivingEndpoint, new AsyncCallback(ReceiveCallbackUDP), xe);
                    }
                    if (Socket.OSSupportsIPv6)
                    {
                        var xe = new UdpReceiveState();
                        m_sock2 = new Socket(AddressFamily.InterNetworkV6, SocketType.Dgram, ProtocolType.Udp);

                        var ipe = new IPEndPoint(IPAddress.IPv6Any, port);
                        m_sock2.Bind(ipe);
                        var ipeSender = new IPEndPoint(IPAddress.IPv6Any, 0);
                        xe.SendingSocket = m_sock2;
                        xe.ReceivingEndpoint = ipeSender;
                        m_sock2.BeginReceiveFrom(byteBuffer, 0, incBufferSize, SocketFlags.None, ref xe.ReceivingEndpoint, new AsyncCallback(ReceiveCallbackUDP), xe);
                    }
                    m_Monitor.ListeningStarted();
                }
            }
            catch (Exception ex)
            {
                m_Monitor.ErrorNotify(ex.Message, "AsyncSocket.Listen");
            }
        }

        /// <summary>
        /// Starts Listening for incoming connections on the specified IP address.  For UDP sockets it starts listening for incoming data.
        /// </summary>
        /// <param name="port">The port to start listening on.</param>
        /// <param name="max_pending">The maximum length of the pending connections queue.</param>
        /// <param name="ip">The IP address on which to listen.</param>
        public void Listen(int port, int max_pending, IPAddress ip)
        {
            try
            {
                if (m_Monitor.Protocol == WinsockProtocols.Tcp)
                {
                    // Start listening
                    m_sock = new Socket(ip.AddressFamily, SocketType.Stream, ProtocolType.Tcp);
                    var ipLocal = new IPEndPoint(ip, port);
                    m_sock.Bind(ipLocal);
                    m_sock.Listen(max_pending);
                    m_sock.BeginAccept(new AsyncCallback(ListenCallback), m_sock);
                    m_Monitor.ListeningStarted();
                }
                else if (m_Monitor.Protocol == WinsockProtocols.Udp)
                {
                    if (port <= 0)
                    {
                        throw new ArgumentException("While port 0 works for getting random port for UPD, there is no way for the server operator to know the port used until a completed send/receive method call is used which means the port is known already.", "port");
                    }

                    var xe = new UdpReceiveState();
                    m_sock = new Socket(ip.AddressFamily, SocketType.Dgram, ProtocolType.Udp);

                    var ipe = new IPEndPoint(ip, port);
                    m_sock.Bind(ipe);

                    var ipeSender = new IPEndPoint(ip, 0);
                    xe.SendingSocket = m_sock;
                    xe.ReceivingEndpoint = ipeSender;
                    m_sock.BeginReceiveFrom(byteBuffer, 0, incBufferSize, SocketFlags.None, ref xe.ReceivingEndpoint, new AsyncCallback(ReceiveCallbackUDP), xe);
                    m_Monitor.ListeningStarted();
                }
            }
            catch (Exception ex)
            {
                m_Monitor.ErrorNotify(ex.Message, "AsyncSocket.Listen");
            }
        }

        /// <summary>
        /// Attempts to connect a remote computer.
        /// </summary>
        /// <param name="remIP">The IP address of the remote computer.</param>
        /// <param name="port">The port number on which to connect to the remote computer.</param>
        public void Connect(IPAddress remIP, int port)
        {
            try
            {
                var localIP = GetLocalIP(remIP.AddressFamily);
                var remEP = new IPEndPoint(remIP, port);
                m_sock = new Socket(remIP.AddressFamily, SocketType.Stream, ProtocolType.Tcp);
                if (m_Monitor.State != WinsockStates.HostResolved)
                    return;
                m_Monitor.ConnectStarted();
                m_sock.BeginConnect(remEP, new AsyncCallback(ConnectCallback), m_sock);
            }
            catch (Exception ex)
            {
                m_Monitor.ErrorNotify(ex.Message, "AsyncSocket.Connect", exDetails: ex.ToString());
            }
        }

        /// <summary>
        /// Sends data to the remote computer.
        /// </summary>
        /// <param name="byt">The byte array of data to send.</param>
        public void Send(byte[] byt)
        {
            try
            {
                if (!sBufferMutex.WaitOne(50, false))
                {
                    throw new Exception("An other transmission is active.");
                }
                if (m_Monitor.Legacy_Support)
                {
                    // don't add separators
                    sBuffer.AddLast(byt);
                    var x = new SendState();
                    // x.Bytes = byt
                    x.Length = byt.Length;
                    x.StartIndex = 0;
                    if (byt.Length - 1 > incBufferSize)
                    {
                        x.SendLength = incBufferSize + 1;
                    }
                    else
                    {
                        x.SendLength = byt.Length;
                    }
                    if (m_Monitor.Protocol == WinsockProtocols.Tcp)
                    {
                        x.SendingSocket = m_sock;
                        if (!bSending)
                        {
                            bSending = true;
                            byte[] b = GetSend();
                            if (b is not null)
                            {
                                m_sock.BeginSend(b, 0, b.Length, SocketFlags.None, out x.ErrCode, new AsyncCallback(SendCallback), x);
                            }
                        }
                    }
                    else if (m_Monitor.Protocol == WinsockProtocols.Udp)
                    {
                        var ihe = Dns.GetHostEntry(m_Monitor.RemoteServer);
                        var remEP = new IPEndPoint(ihe.AddressList[0], m_Monitor.RemotePort);
                        x.SendToAddress = remEP;
                        var tmpSock = new Socket(remEP.AddressFamily, SocketType.Dgram, ProtocolType.Udp);
                        x.SendingSocket = tmpSock;
                        if (!bSending)
                        {
                            bSending = true;
                            byte[] b = GetSend();
                            if (b is not null)
                            {
                                tmpSock.BeginSendTo(b, 0, b.Length, SocketFlags.None, remEP, new AsyncCallback(SendToCallback), x);
                            }
                        }
                    }
                }
                else // add separators
                {
                    byt = AppendSize(byt);
                    sBuffer.AddLast(byt);
                    var x = new SendState();
                    // x.Bytes = byt
                    x.Length = byt.Length;
                    x.StartIndex = 0;
                    if (byt.Length - 1 > incBufferSize)
                    {
                        x.SendLength = incBufferSize + 1;
                    }
                    else
                    {
                        x.SendLength = byt.Length;
                    }
                    x.SendingSocket = m_sock;
                    if (!bSending)
                    {
                        bSending = true;
                        byte[] b = GetSend();
                        if (b is not null)
                        {
                            m_sock.BeginSend(b, 0, b.Length, SocketFlags.None, out x.ErrCode, new AsyncCallback(SendCallback), x);
                        }
                    }
                }
                sBufferMutex.ReleaseMutex();
            }
            catch (Exception ex)
            {
                if (ex.Message != "An other transmission is active.")
                {
                    sBufferMutex.ReleaseMutex();
                }
                m_Monitor.ErrorNotify(ex.Message, "AsyncSocket.Send");
            }
        }

        #endregion

        #region  Private Methods 

        private IPAddress GetLocalIP(AddressFamily address_family)
        {
            if (address_family == AddressFamily.InterNetworkV6)
                return GetLocalIP(true);
            if (address_family == AddressFamily.InterNetwork)
                return GetLocalIP(false);
            return null;
        }

        private IPAddress GetLocalIP(bool ipv6)
        {
            var h = Dns.GetHostEntry(Dns.GetHostName());
            for (int i = 0, loopTo = h.AddressList.Length - 1; i <= loopTo; i++)
            {
                if (h.AddressList[i].AddressFamily == AddressFamily.InterNetworkV6 & ipv6)
                {
                    return h.AddressList[i];
                }
                else if (h.AddressList[i].AddressFamily == AddressFamily.InterNetwork & !ipv6)
                {
                    return h.AddressList[i];
                }
            }
            return null;
        }

        /// <summary>
        /// Retrieves a packet of bytes from the Send buffer equal to the size of the socket buffer size
        /// </summary>
        private byte[] GetSend()
        {
            if (sBuffer.Count < 1)
                return null;

            if (sBuffer.First!.Value.Length - 1 > incBufferSize - 1)
            {
                byte[] b = sBuffer.First.Value;
                sBuffer.RemoveFirst();
                var byt = new byte[incBufferSize];
                Array.Copy(b, 0, byt, 0, incBufferSize);
                var be = new byte[(b.Length - incBufferSize)];
                Array.Copy(b, incBufferSize, be, 0, be.Length);
                sBuffer.AddFirst(be);
                return byt;
            }
            else
            {
                byte[] byt = sBuffer.First!.Value;
                sBuffer.RemoveFirst();
                return byt;
            }
        }

        /// <summary>
        /// Starts listening for incoming packets on the socket.
        /// </summary>
        /// <remarks>The is private because, the user should never have to call this.</remarks>
        private void Receive()
        {
            try
            {
                var errorState = default(SocketError);
                byteBuffer = new byte[incBufferSize];
                m_sock.BeginReceive(byteBuffer, 0, incBufferSize, SocketFlags.None, out errorState, new AsyncCallback(ReceiveCallback), errorState);
            }
            catch (Exception ex)
            {
                m_Monitor.ErrorNotify(ex.Message, "AsyncSocket.Receive");
            }
        }

        /// <summary>
        /// Appends the Size packet header to the byte array.
        /// </summary>
        /// <param name="byt">The byte array to determine the size of and join to it's packet header.</param>
        private byte[] AppendSize(byte[] byt)
        {
            int arrSize = byt.Length - 1; // Gets the size of the data to be sent
            byte[] strSize = Encoding.ASCII.GetBytes(arrSize.ToString()); // Converts the size to a string (to handle sizes larger than 255) and converts that to a byte array
            byte fByte = FreeByte(strSize); // Determines a byte not used by the size (delimiter)
            strSize = EncloseByte(fByte, strSize); // Put the delimeter around the size header
            byt = AppendByte(strSize, byt); // Combine the header with the data
            return byt;
        }

        /// <summary>
        /// Processes raw data that was received from the socket and places it into the appropriate buffer.
        /// </summary>
        /// <param name="byt">The raw byte buffer containing the data received from the socket.</param>
        /// <param name="iSize">The size of the data received from the socket (reported from the EndReceive).</param>
        private void ProcessIncoming(byte[] byt, int iSize, string source_ip, int source_port)
        {
            // check if we're using legacy support
            if (m_Monitor.Legacy_Support)
            {
                // legacy support is active just output the data to the buffer
                // check if we actually received some data
                if (iSize > 0)
                {
                    // yes we received some data
                    if (iSize < byt.Length)
                    {
                        // byte array is larger than it needs to be shrink it
                        Array.Resize(ref byt, iSize);
                    }
                    // add the byte array to the buffer queue
                    // qBuffer.Enqueue(byt)
                    if (iSize < incBufferSize)
                    {
                        // raise the DataArrival event
                        // m_Monitor.DataReceived(iSize, source_ip, source_port)
                        // dxu - added 
                        _buff.Add(byt);
                        qBuffer.Enqueue(_buff.Combine()!);
                        _buff.Clear();
                        m_Monitor.DataReceived(qBuffer.Peek().Length, source_ip, source_port);
                    }
                    else
                    {
                        _buff.Add(byt);
                    }
                }
            }
            else
            {
                // legacy support is inactive
                // first reduce the size of the array to the reported size (fixes trailling zeros)
                if (iSize > 0)
                {
                    Array.Resize(ref byt, iSize);
                }
                else
                {
                    // no reported size - no data
                    return;
                }
                // first part of the packet contains the size - have we already determined the size?
                if (_sizeComing == -1)
                {
                    // we still need the size, the first byte is the delimiter
                    // do we have the delimiter?
                    if (_firstDelim == 0)
                    {
                        // we still need the delimiter, get it
                        _firstDelim = byt[0];
                        // now remove it from the array
                        var arT = new byte[byt.Length - 1];
                        Array.Copy(byt, 1, arT, 0, byt.Length - 1);
                        // restart without the delimiter (this part skipped on next run)
                        ProcessIncoming(arT, arT.Length, source_ip, source_port);
                        // exit
                        return;
                    }
                    // we have the delimiter, check if the temp buffer contains data
                    if (_buff.Count > 1)
                    {
                        // check buffer contains data, couldn't determine size
                        // maybe legacy support should be used.

                        // reset the delimiter
                        _firstDelim = 0;
                        // clear the buffer
                        _buff.Clear();
                        // throw the exception
                        throw new Exception("Unable to determine size of incoming packet.  It's possible you may need to use Legacy Support.");
                        // exit just in case
                        return;
                    }
                    // check for the next instance of the delimiter
                    int idx = Array.IndexOf(byt, _firstDelim);
                    // was the delimiter found
                    if (idx == -1)
                    {
                        // delimiter not found, add the bytes to the temp buffer
                        _buff.Add(byt);
                        // exit (wait for more data to complete the size)
                        return;
                    }
                    // delimiter was found, grab the size (part may be in the temp buffer) so combine them
                    var temp = new byte[idx];
                    Array.Copy(byt, 0, temp, 0, idx);
                    _buff.Add(temp);
                    // get the combined size
                    temp = _buff.Combine();
                    // clear the buffer
                    _buff.Clear();
                    // convert the bytes containing the size back to string
                    string strSize = Encoding.ASCII.GetString(temp);
                    // try converting the string back to an integer
                    if (!int.TryParse(strSize, out _sizeComing))
                    {
                        // data not an integer, maybe legacy support should be used
                        // reset the delimiter and the size
                        _firstDelim = 0;
                        _sizeComing = -1;
                        // clear the temp buffer
                        _buff.Clear();
                        // throw the exception
                        throw new Exception("Unable to determine size of incoming packet.  It's possible you may need to use Legacy Support.");
                        // exit just in case
                        return;
                    }
                    // remove the size (and delimiter) from the byte array
                    temp = new byte[byt.Length - (idx + 1)];
                    Array.Copy(byt, idx + 1, temp, 0, temp.Length);
                    // is there data to follow?
                    if (_sizeComing == 0)
                    {
                        // no data followed the size
                        // reset the size and the delimiter
                        _sizeComing = -1;
                        _firstDelim = 0;
                        // exit
                        return;
                    }
                    // restart with the data (we have size so this will be skipped)
                    ProcessIncoming(temp, temp.Length, source_ip, source_port);
                    // exit
                    return;
                }
                // check to see if the byte array contains the full data
                if (_buff.Count == 0 && byt.Length - 1 >= _sizeComing)
                {
                    // the byte array has everything
                    var tmp = new byte[_sizeComing + 1];
                    int tBytes;
                    // check if the byte array contains more that what were looking for
                    if (byt.Length - 1 > _sizeComing)
                    {
                        // more that we need - extract what we need
                        Array.Copy(byt, 0, tmp, 0, tmp.Length);
                        // get the length of our data
                        tBytes = tmp.Length;
                        // add the object to the buffer queue
                        qBuffer.Enqueue(tmp);
                        // remove the data from the byte array, so only the extra is left
                        tmp = new byte[byt.Length - 1 - (_sizeComing + 1) + 1];
                        Array.Copy(byt, _sizeComing + 1, tmp, 0, tmp.Length);
                        // reset the size and the delimiter
                        _sizeComing = -1;
                        _firstDelim = 0;
                        // raise the DataArrival event
                        m_Monitor.DataReceived(tBytes, source_ip, source_port);
                        // process the extra data for size/more data
                        ProcessIncoming(tmp, tmp.Length, source_ip, source_port);
                    }
                    else
                    {
                        // exactly what we need - get the length
                        tBytes = byt.Length;
                        // add the object to the buffer queue
                        qBuffer.Enqueue(byt);
                        // reset the size and the delimiter
                        _sizeComing = -1;
                        _firstDelim = 0;
                        // raise the DataArrival event
                        m_Monitor.DataReceived(tBytes, source_ip, source_port);
                    }
                }
                // part of the data is in the temp buffer, check if we have all we need now
                else if (_buff.Count > 0 && _buff.Combine()!.Length - 1 + byt.Length >= _sizeComing)
                {
                    // with the temp buffer, we have everything
                    // add all the current data to the temp buffer
                    _buff.Add(byt);
                    // retrieve the combination of everything
                    byte[] tmp = _buff.Combine();
                    // clear the temp buffer
                    _buff.Clear();
                    var tmpF = new byte[_sizeComing + 1];
                    int tBytes;
                    // do we have more that we need
                    if (tmp.Length - 1 > _sizeComing)
                    {
                        // more that we need
                        // extract our data
                        Array.Copy(tmp, 0, tmpF, 0, tmpF.Length);
                        // get the length of our data
                        tBytes = tmpF.Length;
                        // add our data to the buffer queue
                        qBuffer.Enqueue(tmpF);
                        // remove this data from the byte array to leave us with the extra
                        tmpF = new byte[tmp.Length - (_sizeComing + 1)];
                        Array.Copy(tmp, _sizeComing + 1, tmpF, 0, tmpF.Length);
                        // reset the size and the delimiter
                        _sizeComing = -1;
                        _firstDelim = 0;
                        // raise the DataArrival event
                        m_Monitor.DataReceived(tBytes, source_ip, source_port);
                        // process the extra for size/more data
                        ProcessIncoming(tmpF, tmpF.Length, source_ip, source_port);
                    }
                    else
                    {
                        // exactly what we need
                        // get the length of it
                        tBytes = tmp.Length;
                        // add it to the buffer queue
                        qBuffer.Enqueue(tmp);
                        // reset the size and the delimiter
                        _sizeComing = -1;
                        _firstDelim = 0;
                        // raise the DataArrival event
                        m_Monitor.DataReceived(tBytes, source_ip, source_port);
                    }
                }
                else
                {
                    // don't have the full thing yet
                    // add it to the temp buffer
                    _buff.Add(byt);
                }
            }
        }

        /// <summary>
        /// Determines which byte value was not used in the byte array.
        /// </summary>
        /// <param name="byt">The byte array to check.</param>
        private byte FreeByte(byte[] byt)
        {
            // look for a free byte between 1 and 255
            byte lowest = 0;
            for (int i = 1; i <= 255; i++)
            {
                if (Array.IndexOf(byt, (byte)i) == -1)
                {
                    lowest = (byte)i;
                    break;
                }
            }
            return lowest;
        }

        /// <summary>
        /// Encloses a byte array with another byte.
        /// </summary>
        /// <param name="byt">A byte to enclose around a byte array.</param>
        /// <param name="bytArr">The byte array that needs a byte enclosed around it.</param>
        private byte[] EncloseByte(byte byt, byte[] bytArr)
        {
            int orig = bytArr.Length - 1;
            int newa = orig + 2;
            var ar = new byte[newa + 1];
            ar[0] = byt;
            Array.Copy(bytArr, 0, ar, 1, bytArr.Length);
            ar[newa] = byt;
            return ar;
        }

        /// <summary>
        /// Combines two byte arrays.
        /// </summary>
        private byte[] AppendByte(byte[] first, byte[] sec)
        {
            int orig = first.Length - 1 + sec.Length;
            var ar = new byte[orig + 1];
            Array.Copy(first, 0, ar, 0, first.Length);
            Array.Copy(sec, 0, ar, first.Length, sec.Length);
            return ar;
        }

        #endregion

        #region  Callback Methods 

        /// <summary>
        /// The callback for several close routines - depending on the state and protocol used by the socket.
        /// </summary>
        private void CloseCallback(IAsyncResult ar)
        {
            do
            {
                try
                {
                    Socket sock = (Socket)ar.AsyncState;
                    sock.EndDisconnect(ar);
                    sock.Close();
                    m_Monitor.CloseDone();
                }
                catch (Exception ex)
                {
                    if (ex is SocketException)
                    {
                        SocketException se = (SocketException)ex;
                        bool exitTry = false;
                        switch (se.SocketErrorCode)
                        {
                            case var @case when @case != (int)SocketError.Success:
                                {
                                    m_Monitor.ErrorNotify(ex.Message, "AsyncSocket.CloseCallback", se.SocketErrorCode, ex.ToString());
                                    exitTry = true;
                                    break;
                                }
                        }

                        if (exitTry)
                        {
                            break;
                        }
                    }
                    if (ex is ObjectDisposedException)
                    {
                        break;
                    }
                    m_Monitor.ErrorNotify(ex.Message, "AsyncSocket.CloseCallback", exDetails: ex.ToString());
                }
            }
            while (false);
        }

        /// <summary>
        /// The callback for the listener - only used for a TCP listener.
        /// </summary>
        /// <remarks>This routine starts again when finished making it loop to continuously receive connections.</remarks>
        private void ListenCallback(IAsyncResult ar)
        {
            do
            {
                try
                {
                    Socket sock = (Socket)ar.AsyncState;

                    var client = sock.EndAccept(ar);

                    m_Monitor.ClientReceived(client);
                    if (m_Monitor.State != WinsockStates.Listening)
                    {
                        sock.Close();
                        return;
                    }
                    sock.BeginAccept(new AsyncCallback(ListenCallback), sock);
                }
                catch (Exception ex)
                {
                    if (ex is SocketException)
                    {
                        SocketException se = (SocketException)ex;
                        bool exitTry = false;
                        switch (se.SocketErrorCode)
                        {
                            case var @case when @case != (int)SocketError.Success:
                                {
                                    Close();
                                    m_Monitor.ErrorNotify(ex.Message, "AsyncSocket.ListenCallback", se.SocketErrorCode);
                                    exitTry = true;
                                    break;
                                }
                        }

                        if (exitTry)
                        {
                            break;
                        }
                    }
                    else if (ex is ObjectDisposedException)
                    {
                        break;
                    }
                    m_Monitor.ErrorNotify(ex.Message, "AsyncSocket.ListenCallback");
                }
            }
            while (false);
        }

        /// <summary>
        /// The callback for the Connect method - used on the client to start looking for data.
        /// </summary>
        private void ConnectCallback(IAsyncResult ar)
        {
            do
            {
                try
                {
                    if (m_Monitor.State != WinsockStates.Connecting)
                        return;
                    Socket sock = (Socket)ar.AsyncState;
                    sock.EndConnect(ar);
                    if (m_Monitor.State != WinsockStates.Connecting)
                        return;
                    // start receive listener
                    Receive();
                    // call the connected event
                    m_Monitor.ConnectFinished();
                }
                catch (Exception ex)
                {
                    if (ex is SocketException)
                    {
                        SocketException se = (SocketException)ex;
                        bool exitTry = false;
                        switch (se.SocketErrorCode)
                        {
                            case var @case when @case != (int)SocketError.Success:
                                {
                                    Close();
                                    m_Monitor.ErrorNotify(ex.Message, "AsyncSocket.ConnectCallback", se.SocketErrorCode);
                                    exitTry = true;
                                    break;
                                }
                        }

                        if (exitTry)
                        {
                            break;
                        }
                    }
                    m_Monitor.ErrorNotify(ex.Message, "AsyncSocket.ConnectCallback");
                }
            }
            while (false);
        }

        /// <summary>
        /// The callback method for the Receive method (TCP only) - used when there is incoming data.
        /// </summary>
        private void ReceiveCallback(IAsyncResult ar)
        {
            do
            {
                try
                {
                    SocketError errCode = (SocketError)(int)ar.AsyncState!;
                    int iSize = m_sock.EndReceive(ar);
                    IPEndPoint ipE = (IPEndPoint)m_sock.RemoteEndPoint;
                    if (iSize < 1)
                    {
                        if (_buff.Count > 0)
                        {
                            qBuffer.Enqueue(_buff.Combine());
                            _buff.Clear();
                        }
                        Close();
                        // dxu - added 
                        m_Monitor.DataReceived(qBuffer.Peek().Length, ipE.Address.ToString(), ipE.Port);
                        return;
                    }
                    // m_bytesReceived = 0
                    if (_sizeComing < 0)
                    {
                        m_bytesReceived = -10;   // minus overhead
                    }
                    ProcessIncoming(byteBuffer, iSize, ipE.Address.ToString(), ipE.Port);
                    if (_sizeComing > 0)
                    {
                        if (m_bytesReceived <= 0)
                        {
                            m_Monitor.ReceiveStarting(RemoteIP, _sizeComing);
                        }
                        m_bytesReceived += iSize;
                        if (m_bytesReceived < _sizeComing)
                        {
                            m_Monitor.ReceiveProgress(RemoteIP, m_bytesReceived, _sizeComing);
                        }
                    }
                    /* TODO ERROR: Skipped IfDirectiveTrivia
                    #If 0 Then
                    *//* TODO ERROR: Skipped DisabledTextTrivia
                                If _sizeComing > 100000 OrElse m_bytesReceived > 100000 Then
                                    Console.WriteLine("{0:hh:mm:ss} {1} : {2} bytes received", Date.Now, iSize, m_bytesReceived)
                                End If
                                If iSize > 0 AndAlso _sizeComing > 0 AndAlso m_bytesReceived >= _sizeComing - incBufferSize Then
                                    Console.WriteLine("size={0} received={1}", _sizeComing, m_bytesReceived)
                                End If
                    *//* TODO ERROR: Skipped EndIfDirectiveTrivia
                    #End If
                    */
                    byteBuffer = new byte[incBufferSize + 1];
                    m_sock.BeginReceive(byteBuffer, 0, incBufferSize, SocketFlags.None, out errCode, new AsyncCallback(ReceiveCallback), errCode);
                }
                catch (Exception ex)
                {
                    if (ex is SocketException)
                    {
                        SocketException se = (SocketException)ex;
                        bool exitTry = false;
                        switch (se.SocketErrorCode)
                        {
                            case var @case when @case != (int)SocketError.Success:
                                {
                                    Close();
                                    m_Monitor.ErrorNotify(ex.Message, "AsyncSocket.ReceiveCallback", se.SocketErrorCode);
                                    exitTry = true;
                                    break;
                                }
                        }

                        if (exitTry)
                        {
                            break;
                        }
                    }
                    else if (ex is ObjectDisposedException)
                    {
                        break;
                    }
                    m_Monitor.ErrorNotify(ex.Message, "AsyncSocket.ReceiveCallback");
                }
            }
            while (false);
        }

        /// <summary>
        /// The callback method for the Receive method (UDP only) - used when there is incoming data.
        /// </summary>
        private void ReceiveCallbackUDP(IAsyncResult ar)
        {
            do
            {
                try
                {
                    UdpReceiveState xe = (UdpReceiveState)ar.AsyncState;
                    Socket cb_UDP = (Socket)xe.SendingSocket;
                    IPEndPoint remEP = null;
                    int iSize = cb_UDP.EndReceiveFrom(ar, ref xe.ReceivingEndpoint);
                    remEP = (IPEndPoint)xe.ReceivingEndpoint;
                    if (iSize < 1)
                    {
                        if (_buff.Count > 0)
                            _buff.Clear();
                        Close();
                        return;
                    }
                    ProcessIncoming(byteBuffer, byteBuffer.Length, remEP.Address.ToString(), remEP.Port);
                    byteBuffer = new byte[incBufferSize + 1];
                    IPEndPoint ipeSender;
                    if (remEP.AddressFamily == AddressFamily.InterNetwork)
                    {
                        ipeSender = new IPEndPoint(IPAddress.Any, 0);
                    }
                    else
                    {
                        ipeSender = new IPEndPoint(IPAddress.IPv6Any, 0);
                    }
                    xe.ReceivingEndpoint = ipeSender;
                    cb_UDP.BeginReceiveFrom(byteBuffer, 0, incBufferSize, SocketFlags.None, ref xe.ReceivingEndpoint, new AsyncCallback(ReceiveCallbackUDP), xe);
                }
                catch (Exception ex)
                {
                    if (ex is SocketException)
                    {
                        SocketException se = (SocketException)ex;
                        bool exitTry = false;
                        switch (se.SocketErrorCode)
                        {
                            case var @case when @case != (int)SocketError.Success:
                                {
                                    m_Monitor.ErrorNotify(ex.Message, "AsyncSocket.ReceiveCallbackUDP", se.SocketErrorCode);
                                    exitTry = true;
                                    break;
                                }
                        }

                        if (exitTry)
                        {
                            break;
                        }
                    }
                    else if (ex is ObjectDisposedException)
                    {
                        break;
                    }
                    m_Monitor.ErrorNotify(ex.Message, "AsyncSocket.ReceiveCallbackUDP");
                }
            }
            while (false);
        }

        /// <summary>
        /// The callback method for the Send method (TCP only) - loops if not all the data was sent.
        /// </summary>
        private void SendCallback(IAsyncResult ar)
        {
            do
            {
                try
                {
                    if (!sBufferMutex.WaitOne(50, false))
                    {
                        throw new Exception("An other transmission is active.");
                    }
                    SendState st = (SendState)ar.AsyncState;
                    var errCode = st.ErrCode;
                    int bytesSend = m_sock.EndSend(ar);
                    st.TotalSent += bytesSend;
                    /* TODO ERROR: Skipped IfDirectiveTrivia
                    #If 0 Then
                    *//* TODO ERROR: Skipped DisabledTextTrivia
                                If st.Length > 100000 Then
                                    Console.WriteLine("{0:hh:mm:ss} {1} : {2} bytes sent", Date.Now, bytesSend, st.TotalSent)
                                End If
                    *//* TODO ERROR: Skipped EndIfDirectiveTrivia
                    #End If
                    */
                    if (st.TotalSent < st.Length)
                    {
                        m_Monitor.SendProgress(RemoteIP, st.TotalSent, st.Length);
                        byte[] byt = GetSend();
                        if (byt is not null)
                        {
                            m_sock.BeginSend(byt, 0, byt.Length, SocketFlags.None, out st.ErrCode, new AsyncCallback(SendCallback), st);
                        }
                    }
                    else
                    {
                        m_Monitor.SendCompleted(RemoteIP, st.TotalSent, st.Length);
                        sBuffer.RemoveFirst();
                        if (sBuffer.Count > 0)
                        {
                            st.TotalSent = 0;
                            st.Length = sBuffer.First!.Value.Length;
                            byte[] byt = GetSend();
                            if (byt is not null)
                            {
                                m_sock.BeginSend(byt, 0, byt.Length, SocketFlags.None, out st.ErrCode, new AsyncCallback(SendCallback), st);
                            }
                        }
                        else
                        {
                            bSending = false;
                        }
                    }
                    sBufferMutex.ReleaseMutex();
                }
                catch (Exception ex)
                {
                    if (ex.Message != "An other transmission is active.")
                    {
                        sBufferMutex.ReleaseMutex();
                    }
                    if (ex is SocketException)
                    {
                        SocketException se = (SocketException)ex;
                        bool exitTry = false;
                        switch (se.SocketErrorCode)
                        {
                            case var @case when @case != (int)SocketError.Success:
                                {
                                    Close();
                                    m_Monitor.ErrorNotify(ex.Message, "AsyncSocket.SendCallback", se.SocketErrorCode);
                                    exitTry = true;
                                    break;
                                }
                        }

                        if (exitTry)
                        {
                            break;
                        }
                    }
                    m_Monitor.ErrorNotify(ex.Message, "AsyncSocket.SendCallback");
                }
            }
            while (false);
        }

        /// <summary>
        /// The callback method for the Send method (UDP only) - loops if not all the data was sent.
        /// </summary>
        private void SendToCallback(IAsyncResult ar)
        {
            // this handles the udp...
            do
            {
                try
                {
                    if (!sBufferMutex.WaitOne(50, false))
                    {
                        throw new Exception("An other transmission is active.");
                    }
                    SendState st = (SendState)ar.AsyncState;
                    var errCode = st.ErrCode;
                    Socket udpSock = (Socket)st.SendingSocket;
                    var remEP = st.SendToAddress;
                    st.TotalSent += udpSock.EndSendTo(ar);
                    if (st.TotalSent < st.Length)
                    {
                        m_Monitor.SendProgress("", st.TotalSent, st.Length);
                        byte[] byt = GetSend();
                        if (byt is not null)
                        {
                            udpSock.BeginSendTo(byt, 0, byt.Length, SocketFlags.None, remEP, new AsyncCallback(SendToCallback), st);
                        }
                    }
                    else
                    {
                        m_Monitor.SendCompleted("", st.TotalSent, st.Length);
                        sBuffer.RemoveFirst();
                        if (sBuffer.Count > 0)
                        {
                            st.TotalSent = 0;
                            st.Length = sBuffer.First!.Value.Length;
                            byte[] byt = GetSend();
                            if (byt is not null)
                            {
                                udpSock.BeginSendTo(byt, 0, byt.Length, SocketFlags.None, remEP, new AsyncCallback(SendToCallback), st);
                            }
                        }
                        else
                        {
                            bSending = false;
                        }
                    }
                    sBufferMutex.ReleaseMutex();
                }
                catch (Exception ex)
                {
                    if (ex.Message != "An other transmission is active.")
                    {
                        sBufferMutex.ReleaseMutex();
                    }
                    if (ex is SocketException)
                    {
                        SocketException se = (SocketException)ex;
                        bool exitTry = false;
                        switch (se.SocketErrorCode)
                        {
                            case var @case when @case != (int)SocketError.Success:
                                {
                                    Close();
                                    m_Monitor.ErrorNotify(ex.Message, "AsyncSocket.SendToCallback", se.SocketErrorCode);
                                    exitTry = true;
                                    break;
                                }
                        }

                        if (exitTry)
                        {
                            break;
                        }
                    }
                    m_Monitor.ErrorNotify(ex.Message, "AsyncSocket.SendToCallback");
                }
            }
            while (false);
        }

        #endregion

        #region  Private Classes 

        /// <summary>
        /// A class that allows a state to be transfered from the calling method to the asyncrounous callback method.
        /// This class is used for receiving data via UDP.
        /// </summary>
        private class UdpReceiveState
        {

            /// <summary>
            /// The incoming socket information - allows UDP to determine the sender.
            /// </summary>
            public object SendingSocket;
            /// <summary>
            /// The EndPoint on which the data was received (server side).
            /// </summary>
            public EndPoint ReceivingEndpoint;

        }

        /// <summary>
        /// A class that allows a state to be transfered from the calling method to the asyncrounous callback method.
        /// This class is used when sending data.
        /// </summary>
        private class SendState
        {

            /// <summary>
            /// The total length of the original byte array to be sent. (Includes packet header)
            /// </summary>
            public int Length;
            /// <summary>
            /// The error code as reported by the socket - used during the callback method.
            /// </summary>
            public SocketError ErrCode;
            // '' <summary>
            // '' The bytes that are to be sent.
            // '' </summary>
            // Public Bytes() As Byte
            /// <summary>
            /// The index at which to start sending - usefull when sending packets larger than the buffer size.
            /// </summary>
            public int StartIndex;
            /// <summary>
            /// The number of bytes to send during this time - usefull when sending packets larger than the buffer size.
            /// </summary>
            public int SendLength;
            /// <summary>
            /// The total number of bytes actually transmitted.
            /// </summary>
            public int TotalSent;
            /// <summary>
            /// The socket that is doing the sending - used for UDP statistic information during the callback method.
            /// </summary>
            public object SendingSocket;
            /// <summary>
            /// The IP address of the computer you are sending to - used for UDP statistic information during the callback method.
            /// </summary>
            public IPEndPoint SendToAddress;

        }

        #endregion

    }

    /// <summary>
    /// A special collection class to act as a byte buffer.
    /// </summary>
    public class ByteBufferCol : List<byte>
    {

        /// <summary>
        /// Adds a byte array to the byte buffer.
        /// </summary>
        /// <param name="byt">The byte array to add to the buffer.</param>
        /// <remarks>Adds all the bytes in the array individually - not the array itself.</remarks>
        public void Add(byte[] byt)
        {
            AddRange(byt);
        }

        /// <summary>
        /// Combines all the bytes in the buffer into one byte array.
        /// </summary>
        public byte[]? Combine()
        {
            if (Count == 0)
                return null;
            return ToArray();
        }

    }
}
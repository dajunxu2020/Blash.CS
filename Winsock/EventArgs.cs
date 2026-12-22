namespace Winsock
{
    /// <summary>
    /// Provides data for the Winsock.DataArrival event.
    /// </summary>
    public class WinsockDataArrivalEventArgs : EventArgs
    {

        private int _bTotal;
        private string _IP;
        private int _Port;

        /// <summary>
        /// Initializes a new instance of the WinsockDataArrivalEventArgs class.
        /// </summary>
        /// <param name="bytes_total">The number of bytes that were received.</param>
        /// <param name="source_ip">The source address of the bytes.</param>
        /// <param name="source_port">The source port of the bytes.</param>
        public WinsockDataArrivalEventArgs(int bytes_total, string source_ip, int source_port)
        {
            _bTotal = bytes_total;
            _IP = source_ip;
            _Port = source_port;
        }

        /// <summary>
        /// Gets a value indicating the number of bytes received.
        /// </summary>
        public int TotalBytes
        {
            get
            {
                return _bTotal;
            }
        }

        /// <summary>
        /// Gets a value indicating the data's originating address.
        /// </summary>
        public string SourceIP
        {
            get
            {
                return _IP;
            }
        }

        /// <summary>
        /// Gets a value indicating the data's originating port.
        /// </summary>
        public int SourcePort
        {
            get
            {
                return _Port;
            }
        }
    }

    /// <summary>
    /// Provides data for the Winsock.SendComplete event.
    /// </summary>
    public class WinsockSendEventArgs : EventArgs
    {

        private int _bTotal;
        private int _bSent;
        private string _IP;

        /// <summary>
        /// Initializes a new instance of the WinsockSendEventArgs class.
        /// </summary>
        /// <param name="dest_ip">The destination of the bytes sent.</param>
        /// <param name="bytes_sent">The total number of bytes sent.</param>
        /// <param name="bytes_total">The total number of bytes that were supposed to be sent.</param>
        public WinsockSendEventArgs(string dest_ip, int bytes_sent, int bytes_total)
        {
            _IP = dest_ip;
            _bTotal = bytes_total;
            _bSent = bytes_sent;
        }

        /// <summary>
        /// Gets a value indicating the destination of the bytes sent.
        /// </summary>
        public string DestinationIP
        {
            get
            {
                return _IP;
            }
        }

        /// <summary>
        /// Gets a value indicating the number of bytes sent.
        /// </summary>
        public int BytesSent
        {
            get
            {
                return _bSent;
            }
        }

        /// <summary>
        /// Gets a value indicating the total number of bytes that should have been sent.
        /// </summary>
        public int BytesTotal
        {
            get
            {
                return _bTotal;
            }
        }

        /// <summary>
        /// Gets a value indicating the percentage (0-100) of bytes that where sent.
        /// </summary>
        public double SentPercent
        {
            get
            {
                return _bSent / (double)_bTotal * 100d;
            }
        }

    }

    /// <summary>
    /// Provides data for the Winsock.SendComplete event.
    /// </summary>
    public class WinsockReceiveEventArgs : EventArgs
    {

        private int _bTotal;
        private int _bReceived;
        private string _IP;

        /// <summary>
        /// Initializes a new instance of the WinsockSendEventArgs class.
        /// </summary>
        /// <param name="source_ip">The destination of the bytes sent.</param>
        /// <param name="bytes_received">The total number of bytes sent.</param>
        /// <param name="bytes_total">The total number of bytes that were supposed to be sent.</param>
        public WinsockReceiveEventArgs(string source_ip, int bytes_received, int bytes_total)
        {
            _IP = source_ip;
            _bTotal = bytes_total;
            _bReceived = bytes_received;
        }

        /// <summary>
        /// Gets a value indicating the destination of the bytes sent.
        /// </summary>
        public string SourceIP
        {
            get
            {
                return _IP;
            }
        }

        /// <summary>
        /// Gets a value indicating the number of bytes sent.
        /// </summary>
        public int BytesReceived
        {
            get
            {
                return _bReceived;
            }
        }

        /// <summary>
        /// Gets a value indicating the total number of bytes that should have been sent.
        /// </summary>
        public int BytesTotal
        {
            get
            {
                return _bTotal;
            }
        }

        /// <summary>
        /// Gets a value indicating the percentage (0-100) of bytes that where sent.
        /// </summary>
        public double ReceivedPercent
        {
            get
            {
                return _bReceived / (double)_bTotal * 100d;
            }
        }

    }

    /// <summary>
    /// Provides data for the Winsock.Connected event.
    /// </summary>
    public class WinsockConnectedEventArgs : EventArgs
    {

        private string _IP;
        private int _Port;

        /// <summary>
        /// Initializes a new instance of the WinsockConnectedEventArgs class.
        /// </summary>
        /// <param name="source_ip">The source address of the connection.</param>
        /// <param name="source_port">The source port of the connection.</param>
        public WinsockConnectedEventArgs(string source_ip, int source_port)
        {
            _IP = source_ip;
            _Port = source_port;
        }

        /// <summary>
        /// Gets a value indicating the remote address of the connection.
        /// </summary>
        public string SourceIP
        {
            get
            {
                return _IP;
            }
        }

        /// <summary>
        /// Gets a value indicating the remote port of the connection.
        /// </summary>
        public int SourcePort
        {
            get
            {
                return _Port;
            }
        }
    }

    /// <summary>
    /// Provides data for the Winsock.ConnectionRequest event.
    /// </summary>
    public class WinsockConnectionRequestEventArgs : EventArgs
    {

        private System.Net.Sockets.Socket _client;
        private bool _cancel = false;

        /// <summary>
        /// Initializes a new instance of the WinsockClientReceivedEventArgs class.
        /// </summary>
        /// <param name="new_client">A Socket object containing the new client that needs to be accepted.</param>
        public WinsockConnectionRequestEventArgs(System.Net.Sockets.Socket new_client)
        {
            _client = new_client;
        }

        /// <summary>
        /// Gets a value containing the client information.
        /// </summary>
        /// <remarks>Used in accepting the client.</remarks>
        public System.Net.Sockets.Socket Client
        {
            get
            {
                return _client;
            }
        }

        /// <summary>
        /// Gets a value containing the incoming clients IP address.
        /// </summary>
        public string ClientIP
        {
            get
            {
                System.Net.IPEndPoint rEP = (System.Net.IPEndPoint)_client.RemoteEndPoint;
                return rEP.Address.ToString();
            }
        }

        /// <summary>
        /// Gets or sets a value indicating whether the incoming client request should be cancelled.
        /// </summary>
        public bool Cancel
        {
            get
            {
                return _cancel;
            }
            set
            {
                _cancel = value;
            }
        }
    }

    /// <summary>
    /// Provides data for the Winsock.ErrorReceived event.
    /// </summary>
    public class WinsockErrorReceivedEventArgs : EventArgs
    {

        private string m_errorMsg;
        private string m_function;
        private System.Net.Sockets.SocketError m_errorCode;
        private string m_Details;

        /// <summary>
        /// Initializes a new instance of the WinsockErrorEventArgs class.
        /// </summary>
        /// <param name="error_message">A String containing the error message.</param>
        /// <param name="function_name">A String containing the name of the function that produced the error.</param>
        /// <param name="error_code">A value containing the socket's ErrorCode.</param>
        public WinsockErrorReceivedEventArgs(string error_message, string function_name = null, System.Net.Sockets.SocketError error_code = System.Net.Sockets.SocketError.SocketError, string extra_details = "")
        {
            m_errorMsg = error_message;
            m_function = function_name;
            m_errorCode = error_code;
            m_Details = extra_details;
        }

        /// <summary>
        /// Gets a value containing the error message.
        /// </summary>
        public string Message
        {
            get
            {
                return m_errorMsg;
            }
        }

        /// <summary>
        /// Gets a value containing the name of the function that produced the error.
        /// </summary>
        public string Function
        {
            get
            {
                return m_function;
            }
        }

        /// <summary>
        /// Gets a value indicating the error code returned by the socket.
        /// </summary>
        /// <remarks>If it wasn't returned by the socket, it defaults to success.</remarks>
        public System.Net.Sockets.SocketError ErrorCode
        {
            get
            {
                return m_errorCode;
            }
        }

        /// <summary>
        /// Gets a value containing more details than the typical error message.
        /// </summary>
        public string Details
        {
            get
            {
                return m_Details;
            }
        }
    }

    /// <summary>
    /// Provides data for the Winsock.StateChanged event.
    /// </summary>
    public class WinsockStateChangedEventArgs : EventArgs
    {

        private WinsockStates m_OldState;
        private WinsockStates m_NewState;

        /// <summary>
        /// Initializes a new instance of the WinsockStateChangingEventArgs class.
        /// </summary>
        /// <param name="oldState">The old state of the Winsock control.</param>
        /// <param name="newState">The state the Winsock control is changing to.</param>
        public WinsockStateChangedEventArgs(WinsockStates oldState, WinsockStates newState)
        {
            m_OldState = oldState;
            m_NewState = newState;
        }

        /// <summary>
        /// Gets a value indicating the previous state of the Winsock control.
        /// </summary>
        public WinsockStates Old_State
        {
            get
            {
                return m_OldState;
            }
        }

        /// <summary>
        /// Gets a value indicating the new state of the Winsock control.
        /// </summary>
        public WinsockStates New_State
        {
            get
            {
                return m_NewState;
            }
        }
    }

    /// <summary>
    /// Provides data for the WinsockCollection.CountChanged event.
    /// </summary>
    public class WinsockCollectionCountChangedEventArgs : EventArgs
    {

        private int _oldCount;
        private int _newCount;

        /// <summary>
        /// Initializes a new instance of the WinsockCollectionCountChangedEventArgs class.
        /// </summary>
        /// <param name="old_count">The old number of items in the collection.</param>
        /// <param name="new_count">The new number of items in the collection.</param>
        public WinsockCollectionCountChangedEventArgs(int old_count, int new_count)
        {
            _oldCount = old_count;
            _newCount = new_count;
        }

        /// <summary>
        /// Gets a value indicating the previous number of items in the collection.
        /// </summary>
        public int OldCount
        {
            get
            {
                return _oldCount;
            }
        }

        /// <summary>
        /// Gets a value indicating the current number of items in the collection.
        /// </summary>
        public int NewCount
        {
            get
            {
                return _newCount;
            }
        }
    }
}
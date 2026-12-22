using System;
using System.Runtime.CompilerServices;

namespace Winsock
{
    public enum Tunnels
    {
        Direct = 0,
        SOCKS = 1,
        HttpTunnel = 2
    }

    public class Tunnel
    {

        private Winsock _m_Sock;

        protected virtual Winsock m_Sock // Winsock object
        {
            [MethodImpl(MethodImplOptions.Synchronized)]
            get
            {
                return _m_Sock;
            }

            [MethodImpl(MethodImplOptions.Synchronized)]
            set
            {
                if (_m_Sock != null)
                {
                    _m_Sock.Disconnected -= m_Sock_Disconnected;
                }

                _m_Sock = value;
                if (_m_Sock != null)
                {
                    _m_Sock.Disconnected += m_Sock_Disconnected;
                }
            }
        }
        protected string m_ProxyServer; // SOCKS proxy server 
        protected int m_ProxyPort; // SOCKS proxy port
        protected string m_RemoteServer; // Remote Server
        protected int m_RemotePort; // Remote port
        protected string m_UserName; // User name to log on SOCKS server
        protected string m_Password; // Password to log on SOCKS server

        protected bool m_HandshakeDone; // handshaking successfully or not
        protected bool m_LegacySupported; // keep of copy of m_Sock.legacySupported flag

        protected Tunnels m_TunnelType;

        public Tunnels ProxyType
        {
            get
            {
                return m_TunnelType;
            }
        }

        public virtual void StartHandshake()
        {
            // save the state of LegacySupported
            m_LegacySupported = m_Sock.LegacySupport;
            m_Sock.LegacySupport = true;
        }

        public virtual void ProcessHandshake()
        {

        }

        protected void FinishHandshake()
        {
            // restore original value of LegacySupported
            m_Sock.LegacySupport = m_LegacySupported;
            m_HandshakeDone = true;
            var scev = new WinsockStateChangedEventArgs(WinsockStates.Connecting, WinsockStates.Connected);
            m_Sock.OnStateChanged(scev);
            var cev = new WinsockConnectedEventArgs(m_RemoteServer, m_RemotePort);
            m_Sock.OnConnected(cev);
        }

        /// <summary>
    /// Username to logon SOCKS server
    /// </summary>
        public string UserName
        {
            get
            {
                return m_UserName;
            }
            set
            {
                m_UserName = value;
            }
        }

        /// <summary>
    /// Password to logon SOCKS server
    /// </summary>
        public string Password
        {
            set
            {
                m_Password = value;
            }
        }

        /// <summary>
    /// Proxy server's address
    /// </summary>
        public string Server
        {
            get
            {
                return m_ProxyServer;
            }
            set
            {
                m_ProxyServer = value;
            }
        }

        /// <summary>
    /// Proxy server's port (default = 1080)
    /// </summary>
        public int Port
        {
            get
            {
                return m_ProxyPort;
            }
            set
            {
                m_ProxyPort = value;
            }
        }

        /// <summary>
    /// Proxy server's address
    /// </summary>
        public string RemoteHost
        {
            get
            {
                return m_RemoteServer;
            }
            set
            {
                m_RemoteServer = value;
            }
        }

        /// <summary>
    /// Proxy server's port (default = 1080)
    /// </summary>
        public int RemotePort
        {
            get
            {
                return m_RemotePort;
            }
            set
            {
                m_RemotePort = value;
            }
        }

        public Tunnel(Winsock Sock)
        {
            m_ProxyServer = "";
            m_Sock = Sock;
            m_HandshakeDone = false;
            m_TunnelType = Tunnels.Direct;
        }

        internal bool HandshakeRequired
        {
            get
            {
                if (m_TunnelType == Tunnels.Direct)
                {
                    return false;
                }
                else
                {
                    return !string.IsNullOrEmpty(m_ProxyServer) & !m_HandshakeDone;
                }
            }
        }

        private void m_Sock_Disconnected(object sender, EventArgs e)
        {
            m_HandshakeDone = false;
        }

    }
}
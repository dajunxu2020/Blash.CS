namespace Winsock
{

    internal class SocksProxy : Tunnel
    {

        public const int Version = 5; // SOCKS version 5 supported only
        private int m_PacketIndex; // tracking of the packet sent

        public SocksProxy(Winsock Sock) : base(Sock)
        {
            m_ProxyPort = 1080;
            m_TunnelType = Tunnels.SOCKS;
        }

        private void _sendPacket(int Index)
        {
            byte[] packet;
            packet = _createHandshakePacket(Index);
            m_Sock.Send(packet);
            m_PacketIndex = Index;
            // Debug.Print("packet {0} sent", Index)
        }

        public override void StartHandshake()
        {
            base.StartHandshake();
            m_PacketIndex = 0;
            _sendPacket(1);
        }

        public override void ProcessHandshake()
        {

            const string errFunc = "SocksProxy.ProcessPacket";

            byte[] response = (byte[])m_Sock.Get();

            if (response.Length < 2)
            {
                m_Sock.Close();
                m_Sock.OnError("invalid response from proxy server", errFunc, System.Net.Sockets.SocketError.ConnectionAborted);
                return;
            }

            if (response[0] != Version)
            {
                m_Sock.Close();
                m_Sock.OnError("invalid response from proxy server", errFunc, System.Net.Sockets.SocketError.ConnectionAborted);
            }

            // Debug.Print("packet {0} responsed", m_PacketIndex)

            switch (m_PacketIndex)
            {
                case 1:
                    {
                        switch (response[1])
                        {
                            case 0xFF:
                                {
                                    m_Sock.Close();
                                    m_Sock.OnError("no supported authentication methods", errFunc, System.Net.Sockets.SocketError.ConnectionAborted);
                                    break;
                                }
                            case 0x0:   // no authenticaion required
                                {
                                    _sendPacket(3);
                                    break;
                                }
                            case 0x2:   // require username/password
                                {
                                    _sendPacket(2);
                                    break;
                                }
                        }

                        break;
                    }
                case 2:
                    {
                        switch (response[1])
                        {
                            case 0x0:
                                {
                                    m_Sock.Close();
                                    m_Sock.OnError("Bad username/password", errFunc, System.Net.Sockets.SocketError.AccessDenied);
                                    break;
                                }

                            default:
                                {
                                    _sendPacket(3);
                                    break;
                                }
                        }

                        break;
                    }
                case 3:
                    {
                        if (response[1] == 0)
                        {
                            // successful
                            FinishHandshake();
                        }
                        else
                        {
                            // m_Sock.Close()
                            m_Sock.OnError("Remote network is not reachable", errFunc, System.Net.Sockets.SocketError.NetworkUnreachable);
                        }

                        break;
                    }
            }

            return;
        }

        // * Socks 5 RFC is available at http://www.faqs.org/rfcs/rfc1928.html.
        // 
        private byte[] _createHandshakePacket(int PacketIndex)
        {
            byte[] packet;
            var buffer = new byte[257];
            byte[] rawBytes;
            int numBytes = 0;

            // Version 5.
            buffer[numBytes] = Version;
            numBytes += 1;

            switch (PacketIndex)
            {
                case 1:
                    {
                        // 2 Authentication methods are in packet...
                        buffer[numBytes] = 2;
                        numBytes += 1;
                        // NO AUTHENTICATION REQUIRED
                        buffer[numBytes] = 0;
                        numBytes += 1;
                        // USERNAME/PASSWORD
                        buffer[numBytes] = 2;
                        numBytes += 1;
                        break;
                    }
                case 2:
                    {
                        // Dim username As String = Args(0)
                        // Dim password As String = Args(1)
                        // add user name
                        buffer[numBytes] = (byte)m_UserName.Length;
                        numBytes += 1;
                        rawBytes = System.Text.Encoding.Default.GetBytes(m_UserName);
                        rawBytes.CopyTo(buffer, 2);
                        numBytes += (ushort)rawBytes.Length;
                        // add password
                        buffer[numBytes] = (byte)m_UserName.Length;
                        numBytes += 1;
                        rawBytes = System.Text.Encoding.Default.GetBytes(m_Password);
                        rawBytes.CopyTo(buffer, numBytes);
                        numBytes += (ushort)rawBytes.Length;
                        break;
                    }
                case 3:
                    {
                        System.Net.IPAddress destIP;
                        // Parse destAddress (assume it in string dotted format "212.116.65.112" )
                        try
                        {
                            destIP = System.Net.IPAddress.Parse(m_RemoteServer);
                        }
                        catch (FormatException ex)
                        {
                            // wrong assumption its in domain name format "www.microsoft.com"
                            destIP = null;
                        }
                        // command = connect.
                        buffer[numBytes] = 1;
                        numBytes += 1;
                        // Reserve = must be 0x00
                        buffer[numBytes] = 0;
                        numBytes += 1;
                        if (destIP is not null)
                        {
                            // Destination adress in an IP.
                            switch (destIP.AddressFamily)
                            {
                                case System.Net.Sockets.AddressFamily.InterNetwork:
                                    {
                                        // Address is IPV4 format
                                        buffer[numBytes] = 1;
                                        numBytes += 1;
                                        rawBytes = destIP.GetAddressBytes();
                                        rawBytes.CopyTo(buffer, numBytes);
                                        numBytes += (ushort)rawBytes.Length;
                                        break;
                                    }
                                case System.Net.Sockets.AddressFamily.InterNetworkV6:
                                    {
                                        // Address is IPV6 format
                                        buffer[numBytes] = 4;
                                        numBytes += 1;
                                        rawBytes = destIP.GetAddressBytes();
                                        rawBytes.CopyTo(buffer, numBytes);
                                        numBytes += (ushort)rawBytes.Length;
                                        break;
                                    }
                            }
                        }
                        else
                        {
                            // Dest. address is domain name.
                            buffer[numBytes] = 3;
                            numBytes += 1;
                            // Address is full-qualified domain name.
                            buffer[numBytes] = Convert.ToByte(m_RemoteServer.Length);
                            numBytes += 1;
                            // length of address.
                            rawBytes = System.Text.Encoding.Default.GetBytes(m_RemoteServer);
                            rawBytes.CopyTo(buffer, numBytes);
                            numBytes += (ushort)rawBytes.Length;
                        }

                        // using big-edian byte order
                        ushort port = (ushort)m_RemotePort;
                        byte[] portBytes = BitConverter.GetBytes(port);
                        for (int i = portBytes.Length - 1; i >= 0; i -= 1)
                        {
                            buffer[numBytes] = portBytes[i];
                            numBytes += 1;
                        }

                        break;
                    }

                default:
                    {
                        throw new Exception("Invalid packet type");
                    }
            }

            if (numBytes > 0)
            {
                packet = new byte[numBytes];
                Array.Copy(buffer, packet, numBytes);
            }
            else
            {
                packet = null;
            }

            return packet;

        }

    }
}
using System.Text;

namespace Winsock
{

    public class HttpTunnel : Tunnel
    {

        private int m_RetCode = 0;

        public HttpTunnel(Winsock Sock) : base(Sock)
        {
            m_TunnelType = Tunnels.HttpTunnel;
        }

        private static string _base64Encode(string data)
        {
            try
            {
                byte[] encData_byte = new byte[data.Length];
                encData_byte = Encoding.UTF8.GetBytes(data);
                string encodedData = Convert.ToBase64String(encData_byte);
                return encodedData;
            }
            catch (Exception e)
            {
                throw new Exception("Error in base64Encode" + e.Message);
            }
        }

        private static string _base64Decode(string data)
        {
            try
            {
                var encoder = new UTF8Encoding();
                var utf8Decode = encoder.GetDecoder();

                byte[] todecode_byte = Convert.FromBase64String(data);
                int charCount = utf8Decode.GetCharCount(todecode_byte, 0, todecode_byte.Length);
                char[] decoded_char = new char[charCount];
                utf8Decode.GetChars(todecode_byte, 0, todecode_byte.Length, decoded_char, 0);
                string result = new string(decoded_char);
                return result;
            }
            catch (Exception e)
            {
                throw new Exception("Error in base64Decode" + e.Message);
            }
        }

        public override void StartHandshake()
        {
            base.StartHandshake();
            string msg;
            byte[] rawBytes;

            m_RetCode = 0;

            msg = string.Format("CONNECT {0}:{1} HTTP/1.0\n", m_RemoteServer, m_RemotePort);

            if (!string.IsNullOrEmpty(m_UserName) && m_UserName.Length > 0)
            {
                msg += "Proxy-Authorization:Basic " + _base64Encode(m_UserName + ":" + m_Password) + "\n";
            }

            rawBytes = Encoding.ASCII.GetBytes(msg);
            m_Sock.Send(rawBytes);

            msg = string.Format("HOST: {0}:{1}\n", m_RemoteServer, m_RemotePort);
            rawBytes = Encoding.ASCII.GetBytes(msg);
            m_Sock.Send(rawBytes);

            msg = "\n";
            rawBytes = Encoding.ASCII.GetBytes(msg);
            m_Sock.Send(rawBytes);
        }

        public override void ProcessHandshake()
        {
            const string funtionName = "HttpProxy.ProcessHandshake";
            byte[] response = (byte[])m_Sock.Get();
            string msg;
            msg = Encoding.ASCII.GetString(response);

            if (m_RetCode > 0 & m_RetCode != 200)
            {
                return;
            }

            if (msg.StartsWith("HTTP/"))
            {
                // expect "HTTP/1.0 200 Connection Established"
                int index = msg.IndexOf(" ");
                if (!int.TryParse(msg.Substring(index + 1, 3), out m_RetCode))
                {
                    index = msg.IndexOf("\n");
                    m_Sock.OnError(msg.Substring(0, index), funtionName, System.Net.Sockets.SocketError.SocketError);
                    m_Sock.Close();
                }
            }

            if (m_RetCode == 200)
            {
                if (msg.IndexOf("\n\n") >= 0)
                {
                    FinishHandshake();
                }
            }

        }
    }
}
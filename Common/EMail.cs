using System.Net;
using System.Net.Mail;

namespace Blash
{
    public class EMail
    {
        private const string NewLine       = "\n";
        private const int    SmtpTimeoutMs = 5000;

        private string       m_SMTPServer;
        private int          m_SMTPPort;
        private SmtpClient   m_SMTPClient;
        private string       m_FromEmail;
        private string       m_Recipients;
        private string       m_PrependedMsg = string.Empty;
        private string       m_AppendedMsg  = string.Empty;
        private string       m_Message      = string.Empty;

        public string Body
        {
            get => m_Message;
            set => m_Message = value;
        }

        public string FromEmail
        {
            get => m_FromEmail;
            set => m_FromEmail = value;
        }

        public string Recipients
        {
            get => m_Recipients;
            set => m_Recipients = value;
        }

        public void AddLine(string msg)     => m_Message      += $"{msg}{NewLine}";
        public void AppendLine(string msg)  => m_AppendedMsg  += $"{msg}{NewLine}";
        public void PrependLine(string msg) => m_PrependedMsg += $"{msg}{NewLine}";

        public void SetSMTP(string serverName, int serverPort, string userName = "", string password = "")
        {
            m_SMTPServer = serverName;
            m_SMTPPort   = serverPort;
            m_SMTPClient = new SmtpClient(serverName, serverPort)
            {
                DeliveryMethod        = SmtpDeliveryMethod.Network,
                Timeout               = SmtpTimeoutMs,
                UseDefaultCredentials = string.IsNullOrEmpty(userName)
            };

            if (!string.IsNullOrEmpty(userName))
                m_SMTPClient.Credentials = new NetworkCredential(userName, password);
        }

        public bool Send(string subject)
        {
            try
            {
                m_SMTPClient.Send(m_FromEmail, m_Recipients, subject,
                    m_PrependedMsg + m_Message + m_AppendedMsg);
                return true;
            }
            catch
            {
                return false;
            }
            finally
            {
                m_PrependedMsg = string.Empty;
                m_AppendedMsg  = string.Empty;
                m_Message      = string.Empty;
            }
        }
    }
}

using System.Runtime.InteropServices;

namespace Blash
{
    internal class SharedLog
    {
        private string m_DevName;
        private int    m_Log;
        private string m_MsgFmt;
        private string m_TimeServer;
        private string m_DateFmt;
        private string m_TimeFmt;
        private int    m_MsgWidth = 70;

        private readonly List<string> m_Msgs = new List<string>();

        [DllImport("dxhelper.dll")] private static extern int  OpenLog    (string devName);
        [DllImport("dxhelper.dll")] private static extern void CloseLog   (int hLog);
        [DllImport("dxhelper.dll")] private static extern int  WriteLog   (string devName, string msgFmt, string message, int dwType, int dwEvent, int dwCategory);
        [DllImport("dxhelper.dll")] private static extern int  WriteLogEx (int hLog, string message, int dwType, int dwEvent, int dwCategory);
        [DllImport("dxhelper.dll")] private static extern void SetTimeOpts(int hLog, string timeServer, string timeFmt, string dateFmt);
        [DllImport("dxhelper.dll")] private static extern void SetMsgOpts (int hLog, string msgFmt, int msgWidth);
        [DllImport("dxhelper.dll")] private static extern void SetSession  (string devName, int baseID);

        ~SharedLog() => CloseDev();

        public bool OpenDev(string devName, bool noHandle = false)
        {
            CloseDev();
            m_DevName = devName;
            if (noHandle) return true;
            m_Log = OpenLog(devName);
            return m_Log != 0;
        }

        public void CloseDev()
        {
            if (m_Log != 0) CloseLog(m_Log);
            m_Log     = 0;
            m_DevName = "";
        }

        public void SetTimeOptions(string timeServer, string timeFmt, string dateFmt)
        {
            timeServer   = timeServer?.Trim() ?? "";
            m_TimeServer = timeServer;
            m_TimeFmt    = timeFmt;
            m_DateFmt    = dateFmt;
            if (m_Log != 0)
                SetTimeOpts(m_Log, string.IsNullOrEmpty(timeServer) ? "0" : timeServer, timeFmt, dateFmt);
        }

        public void SetMsgFmt(string msgFmt, short msgWidth = 0)
        {
            m_MsgFmt = msgFmt;
            if (msgWidth > 0) m_MsgWidth = msgWidth;
            if (m_Log != 0) SetMsgOpts(m_Log, msgFmt, m_MsgWidth);
        }

        public void SetLineWidth(int lineWidth) => m_MsgWidth = lineWidth;

        public int WriteMsg(string msg, int dwType = 0, int eventID = 0, int category = 0)
        {
            if (m_Log != 0) return WriteLogEx(m_Log, msg, dwType, eventID, category);
            return _writeOnce(hLog => WriteLogEx(hLog, msg, dwType, eventID, category));
        }

        public int WriteError(string msg, int errCode, string errMsg)
        {
            msg = $"{msg} [{errCode}: {errMsg}]";
            if (m_Log != 0) return WriteLogEx(m_Log, msg, 0, 0, 0);
            return _writeOnce(hLog => WriteLogEx(hLog, msg, 0, 0, 0));
        }

        public void SetBuffer()        => m_Msgs.Clear();
        public void WriteBuffer(string msg) => m_Msgs.Add(msg);

        public int WriteBufferMsgs()
        {
            if (m_Msgs.Count == 0) return 0;

            int hLog = _openWithOpts();
            if (hLog == 0) return 0;

            int msgLen = 0;
            foreach (string m in m_Msgs)
                msgLen += WriteLogEx(hLog, m, 0, 0, 0);

            CloseLog(hLog);
            SetBuffer();
            return msgLen;
        }

        private int _writeOnce(Func<int, int> write)
        {
            int hLog = _openWithOpts();
            if (hLog == 0) return 0;
            int len = write(hLog);
            CloseLog(hLog);
            return len;
        }

        private int _openWithOpts()
        {
            int hLog = OpenLog(m_DevName);
            if (hLog == 0) return 0;
            if (!string.IsNullOrEmpty(m_TimeServer))
                SetTimeOpts(hLog, m_TimeServer, m_TimeFmt, m_DateFmt);
            if (!string.IsNullOrEmpty(m_MsgFmt))
                SetMsgOpts(hLog, m_MsgFmt, m_MsgWidth);
            return hLog;
        }
    }
}

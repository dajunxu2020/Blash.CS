using System;
using System.Diagnostics;
using System.IO;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Formatters.Binary;
using Winsock;
using Stock;

namespace Blash
{
    [Serializable]
    public class PacketData : ISerializable, IDisposable
    {
        private const string Signature = "BLASH";

        private int                    m_ID;
        private SessionCommand         m_Command;
        private QuoteSeries            m_Quotes;
        private WinsockFileData        m_FileData;
        private object[]               m_Data;
        private bool                   m_Valid;

        // ── Serialization helpers ────────────────────────────────────────────

#pragma warning disable SYSLIB0011
        public static byte[] SerializeObject(object obj)
        {
            using var ms = new MemoryStream();
            try   { new BinaryFormatter().Serialize(ms, obj); }
            catch (Exception ex) { Debug.Print(ex.ToString()); return null; }
            return ms.ToArray();
        }

        public static object DeserializeObject(byte[] buffer)
        {
            using var ms = new MemoryStream(buffer, false);
            return new BinaryFormatter().Deserialize(ms);
        }
#pragma warning restore SYSLIB0011

        // ── ISerializable ────────────────────────────────────────────────────

        public void GetObjectData(SerializationInfo info, StreamingContext context)
        {
            if (m_Data == null && m_Quotes == null && m_FileData == null)
                throw new Exception("no valid data");

            info.AddValue("sig",  Signature);
            info.AddValue("id",   m_ID);
            info.AddValue("type", m_Command, typeof(ushort));

            info.AddValue("count", m_Data?.Length ?? 0);
            if (m_Data?.Length > 0)
                info.AddValue("data", m_Data);

            bool hasQuotes = m_Quotes?.Count > 0;
            info.AddValue("hasQuotes", hasQuotes);
            if (hasQuotes)
                info.AddValue("quotes", SerializeObject(m_Quotes));

            info.AddValue("hasFile", m_FileData != null);
            if (m_FileData != null)
                info.AddValue("file", SerializeObject(m_FileData));
        }

        // Deserialization constructor
        public PacketData(SerializationInfo info, StreamingContext context)
        {
            m_Valid = false;
            if ((info.GetString("sig") ?? string.Empty) != Signature) return;

            m_ID      = info.GetInt32("id");
            m_Command = (SessionCommand)info.GetUInt16("type");

            if (info.GetInt32("count") > 0)
                m_Data = (object[])info.GetValue("data", typeof(object[]));

            if (info.GetBoolean("hasQuotes"))
                m_Quotes = (QuoteSeries)DeserializeObject(
                    (byte[])info.GetValue("quotes", typeof(byte[])));

            if (info.GetBoolean("hasFile"))
                m_FileData = (WinsockFileData)DeserializeObject(
                    (byte[])info.GetValue("file", typeof(byte[])));

            m_Valid = true;
        }

        // ── Construction ─────────────────────────────────────────────────────

        public PacketData() => m_Valid = true;

        // ── Properties ───────────────────────────────────────────────────────

        public int            ID      { get => m_ID;      set => m_ID = value; }
        public SessionCommand Command { get => m_Command; set => m_Command = value; }
        public bool           Valid   => m_Valid;
        public object[]       Data    => m_Data;
        public QuoteSeries    Quotes  => m_Quotes;
        public WinsockFileData FileData => m_FileData;

        // ── Mutation ─────────────────────────────────────────────────────────

        public void AddData(params object[] args)
        {
            if (args.Length == 0) return;
            m_Data = (object[])args.Clone();   // clone so caller mutations don't affect packet
        }

        public void AddQuotes(QuoteSeries quotes)   => m_Quotes   = quotes;
        public void AddFile(WinsockFileData fileData) => m_FileData = fileData;

        // ── IDisposable ───────────────────────────────────────────────────────

        public void Dispose() => GC.SuppressFinalize(this);
    }
}

using System.IO.Compression;

namespace Winsock
{

    /// <summary>
    /// Enumerations of various compression modes
    /// </summary>
    public class WinsockCompression
    {
        public enum Modes
        {
            /// <summary>
            /// No compression
            /// </summary>
            Never = 0,
            /// <summary>
            /// Auto compression
            /// </summary>
            Auto = 1,
            /// <summary>
            /// Always do compression
            /// </summary>
            Always = 2
        }

        private static int _ReadAllBytesFromStream(Stream stream, ref byte[] buffer, int offset = 0)
        {
            // Use this method is used to read all bytes from a stream.
            // Dim InitialOffset As Integer = offset
            const int allocSize = 8096;
            int bytesRead = 0;
            int totalCount = offset;
            int I = 0;
            bytesRead = stream.Read(buffer, offset, buffer.Length - offset);
            while (bytesRead > 0)
            {
                // offset += bytesRead
                totalCount += bytesRead;
                if (totalCount + allocSize >= buffer.Length)
                {
                    Array.Resize(ref buffer, buffer.Length + allocSize);
                }
                bytesRead = stream.Read(buffer, totalCount, allocSize);
                I += 1;
            }
            Array.Resize(ref buffer, totalCount);
            return totalCount;
        } // ReadAllBytesFromStream

        public static byte[] Compress(byte[] data, Modes mode, int buffersize)
        {
            byte[] buffer;

            // gzip compression rate is about 1:2, data() < 2*buffsize may take 2 buffers
            if (mode == Modes.Never | mode == Modes.Auto & data.Length < buffersize * 3)
            {
                buffer = new byte[data.Length + 1];
                Array.Copy(data, 0, buffer, 1, data.Length);
                buffer[0] = 0;
                return buffer;
            }

            var ms = new MemoryStream();
            // Use the newly created memory stream for the compressed data.
            var compressedStream = new GZipStream(ms, CompressionMode.Compress, true);
            compressedStream.Write(data, 0, data.Length);
            // Close the stream.
            compressedStream.Close();

            buffer = new byte[data.Length + 1];

            int numBytes;
            ms.Position = 0L;
            numBytes = _ReadAllBytesFromStream(ms, ref buffer, 1);
            // compressedStream.Close()
            if (numBytes > 0)
            {
                buffer[0] = 1;
                return buffer;
            }
            else
            {
                return null;
            }

        }

        public static byte[] Decompress(byte[] data)
        {
            byte[] buffer;
            if (data.Length < 2)
            {
                return data;
            }
            else
            {
                if (data[0] == 0)
                {
                    // the stream is not compressed
                    buffer = new byte[data.Length];
                    Array.Copy(data, 1, buffer, 0, data.Length - 1);
                }
                else if (data[0] == 1)
                {
                    var ms = new MemoryStream(data, 1, data.Length - 1, true);
                    // Use the newly created memory stream for the compressed data.
                    var zipStream = new GZipStream(ms, CompressionMode.Decompress, true);
                    buffer = new byte[data.Length * 2 + 1];
                    if (_ReadAllBytesFromStream(zipStream, ref buffer, 0) == 0)
                    {
                        return null;
                    }
                    zipStream.Close();
                }
                else
                {
                    return null;
                }
                return buffer;
            }
        }

    }
}
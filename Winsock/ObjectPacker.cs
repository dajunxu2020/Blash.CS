using System.Runtime.Serialization.Formatters.Binary;

namespace Winsock
{

    /// <summary>
    /// Contains function for serializing/deserializing an object to and from a byte array.
    /// </summary>
    public class ObjectPacker
    {

        /// <summary>
        /// Serializes an object to a byte array.
        /// </summary>
        /// <param name="obj">The object to be serialized.</param>
        public static byte[] GetBytes(object obj)
        {
            if (ReferenceEquals(obj.GetType(), typeof(byte).MakeArrayType()))
            {
                return (byte[])obj;
            }
            byte[] ret = null;
            bool blnRetAfterClose = false;
            var ms = new MemoryStream();
#pragma warning disable SYSLIB0011
            var bf = new BinaryFormatter();
            try
            {
                bf.Serialize(ms, obj);
            }
            catch (Exception)
            {
                blnRetAfterClose = true;
            }
#pragma warning restore SYSLIB0011
            finally
            {
                ms.Close();
            }
            if (blnRetAfterClose)
                return ret;
            ret = ms.ToArray();
            return ret;
        }

        /// <summary>
        /// Deserializes an object from a byte array.
        /// </summary>
        /// <param name="byt">The byte array from which to obtain the object.</param>
        public static object GetObject(byte[] byt)
        {
            var ms = new MemoryStream(byt, false);
#pragma warning disable SYSLIB0011
            var bf = new BinaryFormatter();
            object x;
            try
            {
                x = bf.Deserialize(ms);
            }
            catch (Exception)
            {
                x = byt;
            }
#pragma warning restore SYSLIB0011
            finally
            {
                ms.Close();
            }
            return x;
        }

    }
}
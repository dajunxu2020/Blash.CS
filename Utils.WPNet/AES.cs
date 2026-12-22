using System.Security.Cryptography;
using System.Text;

namespace WPSNET.Utils
{

    public class AES
    {
        public static string EncryptString(string key, string plainText)
        {
            byte[] iv = new byte[16];
            byte[] array;

            using (var aes = Aes.Create())
            {
                aes.Key = Encoding.UTF8.GetBytes(key);
                aes.IV = iv;
                var encryptor = aes.CreateEncryptor(aes.Key, aes.IV);

                using (var memoryStream = new MemoryStream())
                {

                    using (var cryptoStream = new CryptoStream(memoryStream, encryptor, CryptoStreamMode.Write))
                    {

                        using (var streamWriter = new StreamWriter(cryptoStream))
                        {
                            streamWriter.Write(plainText);
                        }

                        array = memoryStream.ToArray();
                    }
                }
            }

            return Convert.ToBase64String(array);
        }

        public static string DecryptString(string key, string cipherText)
        {
            byte[] iv = new byte[16];
            byte[] buffer = Convert.FromBase64String(cipherText);

            using (var aes = Aes.Create())
            {
                aes.Key = Encoding.UTF8.GetBytes(key);
                aes.IV = iv;
                var decryptor = aes.CreateDecryptor(aes.Key, aes.IV);

                using (var memoryStream = new MemoryStream(buffer))
                {

                    using (var cryptoStream = new CryptoStream(memoryStream, decryptor, CryptoStreamMode.Read))
                    {

                        using (var streamReader = new StreamReader(cryptoStream))
                        {
                            return streamReader.ReadToEnd();
                        }
                    }
                }
            }
        }

        public static string GenerateHexKey(string basePhrase, int length)
        {
            string key = basePhrase;
            if (key.Length < length)
            {
                string salt = $"{DateTime.Now:O}";
                if (basePhrase.Length + salt.Length < length)
                {
                    throw new ArgumentException($"Please make base phrase at least {length - (basePhrase.Length + salt.Length)} long!");
                }
                key += salt;
            }
            key = key.Substring(0, length);
            byte[] bytes = Encoding.Default.GetBytes(key);
            string result = BitConverter.ToString(bytes);
            result = result.Replace("-", "");
            result = result.ToLower();
            return result;
        }

    }
}
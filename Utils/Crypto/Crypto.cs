using Cryptography;
using System.Net.Security;
using System.Numerics;
using System.Security.Cryptography;
using System.Text;
namespace Crypto
{
    public class SymmetricKey
    {

        private Aes aes;
        private PaddingMode padding = PaddingMode.PKCS7;

        public SymmetricKey()
        {
            aes = Aes.Create();
            aes.GenerateKey();
        }
        public SymmetricKey(byte[] key)
        {
            aes = Aes.Create();
            aes.Key = key;
        }
        public SymmetricKey(Aes aes, byte[] key)
        {
            this.aes = aes;
            aes.Key = key;
        }
        public byte[] GetKey()
        {
            return aes.Key;
        }
        public void SetKey(byte[] key)
        {
            aes.Key = key;
        }
        public byte[] Encrypt(byte[] Msg)
        {
            return aes.EncryptEcb(Msg, padding);
        }
        public string EncryptWithBase64(byte[] Msg)
        {
            return Convert.ToBase64String(aes.EncryptEcb(Msg, padding));
        }

        public byte[] Decrypt(byte[] Msg)
        {
            return aes.DecryptEcb(Msg, padding);
        }
        public byte[] DecryptWithBase64(string Msg)
        {
            Console.WriteLine("\n"+Msg);
            return aes.DecryptEcb(Convert.FromBase64String(Msg), padding);
        }
    }
    public class Base62() {
        private const string BASE62 = "0123456789ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz";

        public static string Encode(byte[] input)
        {
            if (input.Length == 0)
            {
                return string.Empty;
            }

            BigInteger value = new BigInteger(input);
            StringBuilder result = new StringBuilder();

            while (value > 0)
            {
                value = BigInteger.DivRem(value, 62, out BigInteger remainder);
                result.Append(BASE62[(int)remainder]);
            }

            foreach (byte b in input)
            {
                if (b == 0)
                {
                    result.Append(BASE62[0]);
                }
                else
                {
                    break;
                }
            }

            char[] resultArray = result.ToString().ToCharArray();
            Array.Reverse(resultArray);
            return new string(resultArray);
        }

        public static byte[] Decode(string input)
        {
            if (input.Length == 0)
            {
                return new byte[0];
            }

            BigInteger value = BigInteger.Zero;
            foreach (char c in input)
            {
                value = value * 62 + BASE62.IndexOf(c);
            }

            byte[] bytes = value.ToByteArray();
            if (bytes[0] == 0)
            {
                bytes = bytes[1..];
            }

            int leadingZeroes = 0;
            foreach (char c in input)
            {
                if (c == BASE62[0])
                {
                    leadingZeroes++;
                }
                else
                {
                    break;
                }
            }

            byte[] result = new byte[leadingZeroes + bytes.Length];
            Array.Copy(bytes, 0, result, leadingZeroes, bytes.Length);
            return result;
        }
    }
}

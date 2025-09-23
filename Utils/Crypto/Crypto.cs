using Cryptography;
using System.Net.Security;
using System.Security.Cryptography;
using System.Text;
namespace Crypto
{
    public class SymmetricKey
    {

        private Aes aes;
        private PaddingMode padding = PaddingMode.PKCS7;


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
            return aes.DecryptEcb(Convert.FromBase64String(Msg), padding);
        }
    }
}

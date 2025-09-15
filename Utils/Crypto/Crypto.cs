using Cryptography;
using System.Net.Security;

namespace Crypto
{
    public class SymmetricKey
    {
        private string key;
        public SymmetricKey(string key)
        {
            this.key = key;
        }
        public string GetKey()
        {
            return key;
        }
        public void SetKey(string key)
        {
            this.key = key;
        }
        public string Encrypt(string Msg)
        {
            return Fernet.Encrypt(key, Msg, false);
        }
        public string Decrypt(string Msg)
        {
            return Fernet.Decrypt(key, Msg);
        }
    }
}

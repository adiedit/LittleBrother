using Crypto;
using System.Buffers.Text;
using System.Net.Sockets;
using System.Reflection;
using System.Runtime.InteropServices.Marshalling;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Network
{
    public class Net
    {
        private static Socket sock;
        private static MessageFormating MF = new MessageFormating();
        private static SymmetricKey Skey;

        public SymmetricKey GetSymmetricKey()
        {
            return Skey;
        }

        public void SetSymmetricKey(SymmetricKey key)
        {
            Skey = key;
        }

        public Net()
        {
            sock = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
        }

        public Net(Socket socket)
        {
            sock = socket;
        }

        public Net(Socket socket, byte[] key)
        {
            sock = socket;
            Skey = new SymmetricKey(key);
        }

        
        public byte[] ReceiveMessageToBytes(int size = 1024)
        {
            byte[] buffer = new byte[size];
            int received = sock.Receive(buffer, 0, buffer.Length, 0);
            Array.Resize(ref buffer, received);
            return buffer;
        }
        public string ReceiveMessageToString(int size = 1024)
        {
            byte[] buffer = new byte[size];
            int received = sock.Receive(buffer, 0, buffer.Length, 0);
            Array.Resize(ref buffer, received);
            return Encoding.UTF8.GetString(buffer);
        }
        public string ReceiveDecryptedMessageToString(int size = 1024)
        {
            string MSG = ReceiveMessageToString(size);
            if (MF.CheckIfMessageIsValid(MSG))
            {
                 return Encoding.UTF8.GetString(Skey.DecryptWithBase64(MF.ConvertToReadableMessage(MSG)));
            }
            else { 
                Console.WriteLine("Invalid Message Received!");
                return string.Empty;
            }
        }
        public byte[] ReceiveDecryptedMessageToBytes(int size = 1024)
        {
            string MSG = ReceiveMessageToString(size);
            if (MF.CheckIfMessageIsValid(MSG))
            {
                return Skey.DecryptWithBase64(MF.ConvertToReadableMessage(MSG));
            }
            else
            {
                Console.WriteLine("Invalid Message Received!");
                return null;
            }
        }


        public void SendStringToServer(string message)
        {
            sock.Send(Encoding.UTF8.GetBytes(MF.ConvertToServerReadableMessage(message)));
        }

        public void SendEncryptedStringToServer(string message)
        {
            Console.WriteLine(message);
            SendStringToServer(Skey.EncryptWithBase64(Encoding.UTF8.GetBytes(message)));
        }
        public void SendEncryptedBytesToServer(byte[] message)
        {
            SendStringToServer(Skey.EncryptWithBase64(message));
        }

        public void SendRawBytesToServer(byte[] message)
        {
            sock.Send(message);
        }
    }

    public class MessageFormating
    {
        public string ConvertToServerReadableMessage(string message)
        {
            return Protocol.PrefixSuffix.MessagePrefix + message + Protocol.PrefixSuffix.MessageSuffix;
        }
        public string ConvertToReadableMessage(string message)
        {
            message = message[..^10];
            return message.Remove(0, 9);
        }
        public bool CheckIfMessageIsValid(string message)
        {
            if (message.StartsWith(Protocol.PrefixSuffix.MessagePrefix) && message.EndsWith(Protocol.PrefixSuffix.MessageSuffix))
                return true;
            return false;
        }

    }

    public class ClientRSA
    {

        static RSACryptoServiceProvider rsa;

        public ClientRSA(RSACryptoServiceProvider rsaa)
        {
            rsa = rsaa;
        }

        public ClientRSA()
        {
            rsa = new RSACryptoServiceProvider(2048);
        }

        public static string GetPublicKey()
        {
            return rsa.ExportSubjectPublicKeyInfoPem();
        }

        public static string GetPrivateKey()
        {
            return rsa.ExportPkcs8PrivateKeyPem();
        }

        public static void SetPublicKey(string publickey)
        {
            rsa.ImportFromPem(publickey);
        }
        public static void SetPrivateKey(string privatekey)
        {
            rsa.ImportFromPem(privatekey);
        }
        public static byte[] EncryptData(byte[] data)
        {
            return rsa.Encrypt(data, RSAEncryptionPadding.Pkcs1);
        }
        public static byte[] DecryptData(byte[] data)
        {
            return rsa.Decrypt(data, RSAEncryptionPadding.Pkcs1);
        }

        // Server side key exchange
        public static byte[] ManageAndGetSymmetricKeyExchange(Socket sock)
        {
            byte[] res = null;
            Net net = new Net(sock);
            MessageFormating MF = new MessageFormating();
            rsa = new RSACryptoServiceProvider(Protocol.Settings.CryptoSettings.RsaKeySizeBits);
            string MSG = net.ReceiveMessageToString();
            if (MF.CheckIfMessageIsValid(MSG))
            {
                Console.WriteLine("Client Sent Public Key");
                MSG = net.ReceiveMessageToString(2048);
                if (MF.CheckIfMessageIsValid(MSG))
                {
                    MSG = MF.ConvertToReadableMessage(MSG);
                    SetPublicKey(MSG);
                    SymmetricKey Skey = new SymmetricKey();
                    res = Skey.GetKey();
                    net.SetSymmetricKey(Skey);
                    Console.WriteLine("Generated Symmetric Key");
                    byte[] EncryptedSymmetricKey = ClientRSA.EncryptData(Skey.GetKey());
                    net.SendStringToServer(Convert.ToBase64String(EncryptedSymmetricKey));
                    Console.WriteLine("Sent the Symmetric Key to Client");
                    MSG = net.ReceiveMessageToString();
                    if (MF.CheckIfMessageIsValid(MSG))
                    {
                        MSG = MF.ConvertToReadableMessage(MSG);
                        MSG = Encoding.UTF8.GetString(Skey.DecryptWithBase64(MSG));
                        if (MSG == Protocol.FunctionalMessages.KeyExchange.GotSymmetricKey)
                        {
                            Console.WriteLine("Client confirmed receiving the Symmetric Key");
                            net.SendEncryptedStringToServer(Protocol.FunctionalMessages.KeyExchange.VerifedSymmetricKey);
                            Console.WriteLine("Symmetric Key exchange was successful!");
                        }
                        else
                        {
                            Console.WriteLine("ERR: the client's message is not correct");
                        }
                    }
                    else
                    {
                        Console.WriteLine("ERR: didn't get the confirmation message from Client");
                    }
                }
                else
                {
                    Console.WriteLine("ERR: didn't get the Public Key from Client");
                }
            }
            else
            {
                sock.Close();
                Console.WriteLine("ERR: the agent didn't follow the little brother protocol");
            }
            return res;
        }

        // client side key exchange
        public static byte[] GetSymmetricKeyFromServer(Socket sock)
        {
            Net net = new Net(sock);
            MessageFormating MF = new MessageFormating();
            rsa = new RSACryptoServiceProvider(Protocol.Settings.CryptoSettings.RsaKeySizeBits);
            string publicKey = rsa.ExportSubjectPublicKeyInfoPem();
            string privateKey = rsa.ExportPkcs8PrivateKeyPem();

            net.SendStringToServer(Protocol.FunctionalMessages.KeyExchange.PublicKeySent);
            net.SendStringToServer(publicKey);


            string SymmetricKeyText = net.ReceiveMessageToString();
            if (MF.CheckIfMessageIsValid(SymmetricKeyText))
            {
                SymmetricKeyText = MF.ConvertToReadableMessage(SymmetricKeyText);
                byte[] SymmetricKeyBytes = DecryptData(Convert.FromBase64String(SymmetricKeyText));
                SymmetricKey Skey = new SymmetricKey(SymmetricKeyBytes);

                Console.WriteLine("Got the Symmetric Key!!!");

                net.SendStringToServer(Skey.EncryptWithBase64(Encoding.UTF8.GetBytes(Protocol.FunctionalMessages.KeyExchange.GotSymmetricKey)));

                Console.WriteLine("Sent the confirmation message!!!");

                string MSG = net.ReceiveMessageToString();
                Console.WriteLine(MSG);
                if (MF.CheckIfMessageIsValid(MSG))
                {
                    MSG = MF.ConvertToReadableMessage(MSG);
                    MSG = Encoding.UTF8.GetString(Skey.DecryptWithBase64(MSG));
                    if (MSG == Protocol.FunctionalMessages.KeyExchange.VerifedSymmetricKey)
                    {
                        Console.WriteLine("Symmetric Key exchange was successful!");
                        return Skey.GetKey();
                    }
                    else
                    {
                        Console.WriteLine("ERR: the server's message is not correct");
                    }
                }
                else
                {
                    Console.WriteLine("ERR: didn't get the verification message from Server");
                }
            }
            else
            {
                Console.WriteLine("ERR: didn't get the Symmetric key");
            }
            return null;
        }
    }
    public class NetworkFunctions
    {
        public static Socket ConnectToServer(string ip, int port)
        {
            Socket sock = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
            sock.Connect(ip, port);
            return sock;
        }
        //public async Task DownloadAsync(NetworkStream stream, string saveDirectory, string fileName)
        //{
        //    Directory.CreateDirectory(saveDirectory);
        //    var savePath = Path.Combine(saveDirectory, fileName);

        //    using (FileStream fs = new FileStream(savePath, FileMode.Create, FileAccess.Write))
        //    {
        //        byte[] lenBuffer = new byte[5000];

        //        while (true)
        //        {
        //            // Read 4 bytes for length
        //            int received = ReceiveAll(lenBuffer, 5000);

        //            byte[] lenBytes = Skey.DecryptWithBase64(MF.ConvertToReadableMessage(Encoding.UTF8.GetString(lenBuffer)));

        //            if (received < 4) break;

        //            int length = BitConverter.ToInt32(lenBytes.Reverse().ToArray(), 0); // big-endian
        //            Console.WriteLine(length);
        //            if (length == 0) break; // EOF marker

        //            byte[] encrypted = new byte[length];
        //            ReceiveAll(encrypted, length);

        //            string str = Encoding.UTF8.GetString(encrypted);
        //            str = MF.ConvertToReadableMessage(str);

        //            byte[] decrypted = Skey.DecryptWithBase64(str);
        //            fs.Write(decrypted, 0, decrypted.Length);
        //        }
        //    }

        //    Console.WriteLine("File received successfully.");

        //}

        //private static int ReceiveAll(byte[] buffer, int size)
        //{
        //    int total = 0;
        //    while (total < size)
        //    {
        //        int n = sock.Receive(buffer, total, size - total, SocketFlags.None);
        //        if (n == 0)
        //            throw new Exception("Connection closed unexpectedly.");
        //        total += n;
        //    }
        //    return total;
        //}
        public static void DownloadUpdate(Net net, string saveDirectory, string fileName) {
            Directory.CreateDirectory(saveDirectory);
            var savePath = Path.Combine(saveDirectory, fileName);
            using (FileStream fs = new FileStream(savePath, FileMode.Create, FileAccess.Write)) { 
                while (true)
                {
                    byte[] lenBuffer = net.ReceiveDecryptedMessageToBytes();
                    if (lenBuffer == null || lenBuffer.Length < 4) break;
                    int length = BitConverter.ToInt32(lenBuffer.Reverse().ToArray(), 0); // big-endian
                    Console.WriteLine(length);
                    if (length == 0) break; // EOF marker
                    byte[] decrypted = net.ReceiveDecryptedMessageToBytes(length);
                    fs.Write(decrypted, 0, decrypted.Length);
                }
            }
        }

    }
}

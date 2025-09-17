using System.Net.Sockets;
using System.Reflection;
using System.Runtime.InteropServices.Marshalling;
using System.Security.Cryptography;
using System.Text;
using Crypto;

namespace Network
{
    public class Net
    {
        private static Socket sock;
        private static MessageFormating MF = new MessageFormating();
        private SymmetricKey Skey;

        public Net()
        {
            sock = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
        }

        public Net(Socket socket) 
        { 
            sock = socket;
        }

        public Net(Socket socket, string Stringkey)
        {
            sock = socket;
            Skey = new SymmetricKey(Stringkey);
        }

        public static async Task DownloadAsync(NetworkStream stream, string saveDirectory, string fileName, int fileSize)
        {
            Directory.CreateDirectory(saveDirectory);
            var savePath = Path.Combine(saveDirectory, fileName);

            using var file = File.Create(savePath);

            var buffer = new byte[81920];
            int bytesRead;
            int totalRead = 0;

            while (totalRead < fileSize &&
                  (bytesRead = await stream.ReadAsync(buffer, 0, buffer.Length)) > 0)
            {
                await file.WriteAsync(buffer, 0, bytesRead);
                totalRead += bytesRead;
                Console.WriteLine($"Progress: {totalRead}/{fileSize}");
            }

            Console.WriteLine($"File saved: {savePath}");
        }
        public byte[] ReceiveMessageToBytes(Socket sock, int size = 1024)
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

        public void SendStringToServer(string message)
        {
            sock.Send(Encoding.UTF8.GetBytes(MF.ConvertToServerReadableMessage(message)));
        }

        public void SendEncryptedStringToServer(string message)
        {
            sock.Send(Encoding.UTF8.GetBytes(MF.ConvertToServerReadableMessage(Skey.Encrypt(message))));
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
            return "|Little->" + message + "<-Brother|";
        }
        public string ConvertToReadableMessage(string message)
        {
            message = message[..^10];
            return message.Remove(0, 9);
        }
        public bool CheckIfMessageIsValid(string message)
        {
            if (message.StartsWith("|Little->") && message.EndsWith("<-Brother|"))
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

        public static string GetSymmetricKeyFromServer(Socket sock)
        {
            Net net = new Net(sock);
            MessageFormating MF = new MessageFormating();
            rsa = new RSACryptoServiceProvider(2048);
            string publicKey = rsa.ExportSubjectPublicKeyInfoPem();
            string privateKey = rsa.ExportPkcs8PrivateKeyPem();

            net.SendStringToServer("Public:");
            net.SendStringToServer(publicKey);


            string SymmetricKeyText = net.ReceiveMessageToString();
            if (MF.CheckIfMessageIsValid(SymmetricKeyText))
            {
                SymmetricKeyText = MF.ConvertToReadableMessage(SymmetricKeyText);
                byte[] SymmetricKeyBytes = DecryptData(Convert.FromBase64String(SymmetricKeyText));
                SymmetricKey Skey = new SymmetricKey(Encoding.ASCII.GetString(SymmetricKeyBytes));

                Console.WriteLine("Got the Symmetric Key!!!");

                net.SendStringToServer(Skey.Encrypt("GOT_SYMMETRIC_KEY"));

                Console.WriteLine("Sent the confirmation message!!!");

                string MSG = net.ReceiveMessageToString();
                if (MF.CheckIfMessageIsValid(MSG))
                {
                    MSG = MF.ConvertToReadableMessage(MSG);
                    MSG = Skey.Decrypt(MSG);
                    if (MSG == "VERIFIED_CLIENT_SERVER_SYMMETRIC_KEY")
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
}

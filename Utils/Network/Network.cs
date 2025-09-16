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
        public byte[] ReceiveMessage(Socket sock, int size = 1024)
        {
            byte[] buffer = new byte[size];
            int received = sock.Receive(buffer, 0, buffer.Length, 0);
            Array.Resize(ref buffer, received);
            return buffer;
        }
        public string ReceiveMessageToString(Socket sock, int size = 1024)
        {
            byte[] buffer = new byte[size];
            int received = sock.Receive(buffer, 0, buffer.Length, 0);
            Array.Resize(ref buffer, received);
            return Encoding.UTF8.GetString(buffer);
        }
        public void SendMessage(Socket sock, string message)
        {
            MessageFormating MF = new MessageFormating();
            sock.Send(Encoding.UTF8.GetBytes(MF.ConvertToServerReadableMessage(message)));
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

        public ClientRSA(string publickey, string privatekey, RSACryptoServiceProvider rsaa)
        {
            rsa = rsaa;
        }

        public ClientRSA()
        {
            rsa = new RSACryptoServiceProvider(2048);
        }

        public string GetPublicKey()
        {
            return rsa.ExportSubjectPublicKeyInfoPem();
        }
      
        public string GetPrivateKey()
        {
            return rsa.ExportPkcs8PrivateKeyPem();
        }

        public void SetPublicKey(string publickey)
        {
            rsa.ImportFromPem(publickey);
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
        public string GetSymmetricKeyFromServer(Socket sock)
        {
            Net net = new Net();
            MessageFormating MF = new MessageFormating();
            string publicKey = GetPublicKey();
            string privateKey = GetPrivateKey();
          
        public static string GetSymmetricKeyFromServer(Socket sock)
        {
            Net net = new Net();
            MessageFormating MF = new MessageFormating();
            rsa = new RSACryptoServiceProvider(2048);
            string publicKey = rsa.ExportSubjectPublicKeyInfoPem();
            string privateKey = rsa.ExportPkcs8PrivateKeyPem();

            sock.Send(Encoding.UTF8.GetBytes(MF.ConvertToServerReadableMessage("Public:")));
            sock.Send(Encoding.UTF8.GetBytes(MF.ConvertToServerReadableMessage(publicKey)));

            
            string SymmetricKeyText = net.ReceiveMessageToString(sock);
            if (MF.CheckIfMessageIsValid(SymmetricKeyText))
            {
                SymmetricKeyText = MF.ConvertToReadableMessage(SymmetricKeyText);
                byte[] SymmetricKeyBytes = DecryptData(Convert.FromBase64String(SymmetricKeyText));
                SymmetricKey Skey = new SymmetricKey(Encoding.ASCII.GetString(SymmetricKeyBytes));

                Console.WriteLine("Got the Symmetric Key!!!");

                sock.Send(Encoding.ASCII.GetBytes(MF.ConvertToServerReadableMessage(Skey.Encrypt("OK!"))));

                Console.WriteLine("Sent the confirmation message!!!");

                string MSG = net.ReceiveMessageToString(sock);
                if (MF.CheckIfMessageIsValid(MSG))
                {
                    MSG = MF.ConvertToReadableMessage(MSG);
                    MSG = Skey.Decrypt(MSG);
                    if (MSG == "GOT THAT!")
                    {
                        Console.WriteLine("Symmetric Key exchange was successful!");
                        return SymmetricKeyText;
                    }
                    else
                    {
                        Console.WriteLine("Invalid Message! 3");
                    }
                }
                else
                {
                    Console.WriteLine("Invalid Message! 2");
                }
            }
            else
            {
                Console.WriteLine("Invalid Message! 1");
            }
            return null;
        }
    }
}

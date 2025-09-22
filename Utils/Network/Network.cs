using Crypto;
using System.Buffers.Text;
using System.Net.Sockets;
using System.Reflection;
using System.Runtime.InteropServices.Marshalling;
using System.Security.Cryptography;
using System.Text;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Network
{
    public class Net
    {
        private static Socket sock;
        private static MessageFormating MF = new MessageFormating();
        private static SymmetricKey Skey;

        public SymmetricKey GetSymmetricKey() {
            return Skey;
        }

        public Net()
        {
            sock = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
        }

        public Net(Socket socket) 
        { 
            sock = socket;
        }

        public Net(Socket socket, byte[] Stringkey)
        {
            sock = socket;
            Skey = new SymmetricKey(Stringkey);
        }

        public async Task DownloadAsync(NetworkStream stream, string saveDirectory, string fileName)
        {
            Directory.CreateDirectory(saveDirectory);
            var savePath = Path.Combine(saveDirectory, fileName);

            //using var file = File.Create(savePath);

            //var buffer = new byte[1024];
            //int bytesRead;
            //int totalRead = 0;

            //while (totalRead < fileSize &&
            //      (bytesRead = await stream.ReadAsync(buffer, 0, buffer.Length)) > 0)
            //{
            //    Console.WriteLine(BitConverter.ToString(buffer));
            //    await file.WriteAsync(Convert.FromBase64String(/*(Skey.Decrypt(MF.ConvertToReadableMessage(*/Encoding.ASCII.GetString(buffer)/*))*/), 0, bytesRead);
            //    totalRead += bytesRead;
            //    Console.WriteLine($"Progress: {totalRead}/{fileSize}");
            //}

            //Console.WriteLine($"File saved: {savePath}");

            using (FileStream fs = new FileStream(savePath, FileMode.Create, FileAccess.Write))
            {
                byte[] lenBuffer = new byte[4];

                while (true)
                {
                    // Read 4 bytes for length
                    int received = ReceiveAll(lenBuffer, 4);

                    if (received < 4) break;

                    int length = BitConverter.ToInt32(lenBuffer.Reverse().ToArray(), 0); // big-endian

                    if (length == 0) break; // EOF marker

                    byte[] encrypted = new byte[length];
                    ReceiveAll(encrypted, length);

                    string str = Encoding.UTF8.GetString(encrypted);
                    str = MF.ConvertToReadableMessage(str);

                    byte[] decrypted = Skey.DecryptWithBase64(str);
                    fs.Write(decrypted, 0, decrypted.Length);
                }
            }

            Console.WriteLine("File received successfully.");
        }

        private static int ReceiveAll(byte[] buffer, int size)
        {
            int total = 0;
            while (total < size)
            {
                int n = sock.Receive(buffer, total, size - total, SocketFlags.None);
                if (n == 0)
                    throw new Exception("Connection closed unexpectedly.");
                total += n;
            }
            return total;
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
            byte[] buffer = new byte[size];
            int received = sock.Receive(buffer, 0, buffer.Length, 0);
            Array.Resize(ref buffer, received);
            string str = Encoding.UTF8.GetString(buffer);
            str = MF.ConvertToReadableMessage(str);
            return Encoding.UTF8.GetString(Skey.DecryptWithBase64(str));
        }

        public void SendStringToServer(string message)
        {
            //Console.WriteLine(message);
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

        public static byte[] GetSymmetricKeyFromServer(Socket sock)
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
                SymmetricKey Skey = new SymmetricKey(SymmetricKeyBytes);

                Console.WriteLine("Got the Symmetric Key!!!");

                //byte[] bytes = Skey.Encrypt(Encoding.UTF8.GetBytes("GOT_SYMMETRIC_KEY"));
                net.SendStringToServer(Skey.EncryptWithBase64(Encoding.UTF8.GetBytes("GOT_SYMMETRIC_KEY")));

                Console.WriteLine("Sent the confirmation message!!!");

                string MSG = net.ReceiveMessageToString();
                if (MF.CheckIfMessageIsValid(MSG))
                {
                    MSG = MF.ConvertToReadableMessage(MSG);
                    MSG = Encoding.UTF8.GetString(Skey.DecryptWithBase64(MSG));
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

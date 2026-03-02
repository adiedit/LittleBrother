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
        private Socket sock;
        private MessageFormating MF = new MessageFormating();
        private SymmetricKey Skey;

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

        public Net(Socket socket, SymmetricKey skey)
        {
            sock = socket;
            Skey = skey;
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
            try
            {
                byte[] buffer = new byte[size];
                int received = sock.Receive(buffer, 0, buffer.Length, 0);
                Array.Resize(ref buffer, received);
                return Encoding.UTF8.GetString(buffer);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error receiving message: {ex.Message}");
                return string.Empty;
            }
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
            SendStringToServer(Skey.EncryptWithBase64(Encoding.UTF8.GetBytes(message)));
        }
        public void SendEncryptedBytesToServer(byte[] message)
        {
            SendStringToServer(Skey.EncryptWithBase64(message));
        }

        public void SendEncryptedLenAndBytesToServer(byte[] message)
        {
            string str = Skey.EncryptWithBase64(message);
            SendEncryptedStringToServer($"{str.Length + 19}");
            Thread.Sleep(2);
            SendStringToServer(str);
        }

        public void SendRawBytesToServer(byte[] message)
        {
            sock.Send(message);
        }
        public bool IsOnline() {
            return sock.Connected;
        }
        public void CloseConnection()
        {
            sock.Close();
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

        private RSACryptoServiceProvider rsa;

        public ClientRSA(RSACryptoServiceProvider rsaa)
        {
            rsa = rsaa;
        }

        public ClientRSA()
        {
            rsa = new RSACryptoServiceProvider(2048);
        }
        public void MakeFolderForKeys(string directory)
        {
            Directory.CreateDirectory(directory);
            File.WriteAllText(Path.Combine(directory, "server_public_key.pem"), GetPublicKey());
            File.WriteAllText(Path.Combine(directory, "server_private_key.pem"), GetPrivateKey());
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
        public void SetPublicKeyFromFile(string filepath)
        {
            string publickey = File.ReadAllText(filepath);
            rsa.ImportFromPem(publickey);
        }

        public void SetPrivateKeyFromFile(string filepath)
        {
            string privatekey = File.ReadAllText(filepath);
            rsa.ImportFromPem(privatekey);
        }

        public void SetPrivateKey(string privatekey)
        {
            rsa.ImportFromPem(privatekey);
        }
        public byte[] EncryptData(byte[] data)
        {
            return rsa.Encrypt(data, RSAEncryptionPadding.Pkcs1);
        }
        public byte[] DecryptData(byte[] data)
        {
            return rsa.Decrypt(data, RSAEncryptionPadding.Pkcs1);
        }

        // Server side key exchange
        public static byte[] ManageAndGetSymmetricKeyExchange(Socket sock)
        {
            byte[] res = null;
            ClientRSA clientRSA = new ClientRSA();
            Net net = new Net(sock);
            MessageFormating MF = new MessageFormating();
            string MSG = net.ReceiveMessageToString();
            if (MF.CheckIfMessageIsValid(MSG))
            {
                Console.WriteLine("Client Sent Public Key");
                MSG = net.ReceiveMessageToString(2048);
                if (MF.CheckIfMessageIsValid(MSG))
                {
                    MSG = MF.ConvertToReadableMessage(MSG);
                    clientRSA.SetPublicKey(MSG);
                    SymmetricKey Skey = new SymmetricKey();
                    res = Skey.GetKey();
                    net.SetSymmetricKey(Skey);
                    Console.WriteLine("Generated Symmetric Key");
                    byte[] EncryptedSymmetricKey = clientRSA.EncryptData(Skey.GetKey());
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
            ClientRSA clientRSA = new ClientRSA();

            net.SendStringToServer(Protocol.FunctionalMessages.KeyExchange.PublicKeySent);
            net.SendStringToServer(clientRSA.GetPublicKey());


            string SymmetricKeyText = net.ReceiveMessageToString();
            if (MF.CheckIfMessageIsValid(SymmetricKeyText))
            {
                SymmetricKeyText = MF.ConvertToReadableMessage(SymmetricKeyText);
                byte[] SymmetricKeyBytes = clientRSA.DecryptData(Convert.FromBase64String(SymmetricKeyText));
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
        public static void DownloadUpdate(Net net, string saveDirectory, string fileName)
        {
            Directory.CreateDirectory(saveDirectory);
            var savePath = Path.Combine(saveDirectory, fileName);

            Console.WriteLine($"Downloading update to: {savePath}");

            try
            {
                using (FileStream fs = new FileStream(savePath, FileMode.Create, FileAccess.Write))
                {
                    int ChunkSize = 4096 * 100;
                    long totalBytes = 0;
                    int chunkCount = 0;

                    while (true)
                    {
                        // Receive chunk length
                        string lengthStr = net.ReceiveDecryptedMessageToString();

                        if (!int.TryParse(lengthStr, out int len))
                        {
                            Console.WriteLine($"Invalid length received: {lengthStr}");
                            throw new Exception("Invalid chunk length");
                        }

                        Console.WriteLine($"Chunk {++chunkCount}: {len} bytes");

                        // Check for EOF marker
                        if (len == 0)
                        {
                            Console.WriteLine("Transfer complete - EOF marker received");
                            break;
                        }

                        // Validate chunk size
                        if (len < 0 || len > ChunkSize * 2)  // Allow some buffer room
                        {
                            Console.WriteLine($"Invalid chunk size: {len}");
                            throw new Exception($"Invalid chunk size: {len}");
                        }

                        // Receive chunk data
                        byte[] decrypted = net.ReceiveDecryptedMessageToBytes(Protocol.Settings.NetworkSettings.MaxChunkSize);

                        if (decrypted == null)
                        {
                            Console.WriteLine("Failed to receive chunk data");
                            throw new Exception("Failed to receive chunk");
                        }

                        if (decrypted.Length != len)
                        {
                            Console.WriteLine($"Size mismatch: expected {len}, got {decrypted.Length}");
                        }

                        // Write to file
                        fs.Write(decrypted, 0, decrypted.Length);
                        totalBytes += decrypted.Length;

                        // Progress update every 100KB
                        if (totalBytes % 102400 < ChunkSize)
                        {
                            Console.WriteLine($"Progress: {totalBytes / 1024}KB downloaded...");
                        }
                    }

                    Console.WriteLine($"Download complete: {totalBytes / 1024}KB total");
                }

                Console.WriteLine($"File saved: {savePath}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Download error: {ex.Message}");

                // Clean up partial file
                if (File.Exists(savePath))
                {
                    try
                    {
                        File.Delete(savePath);
                        Console.WriteLine("Deleted incomplete file");
                    }
                    catch
                    {
                        Console.WriteLine("Could not delete incomplete file");
                    }
                }

                throw;
            }
        }

    }
}

using Network;
using System.Buffers.Text;
using System.Diagnostics;
using System.Net.Sockets;
using System.Runtime.CompilerServices;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Windows.Forms;

//public static class FileDownloader
//{
//    public static async Task DownloadAsync(NetworkStream stream, string saveDirectory, string fileName, int fileSize)
//    {
//        Directory.CreateDirectory(saveDirectory);
//        var savePath = Path.Combine(saveDirectory, fileName);

//        using var file = File.Create(savePath);

//        var buffer = new byte[81920];
//        int bytesRead;
//        int totalRead = 0;

//        while (totalRead < fileSize &&
//              (bytesRead = await stream.ReadAsync(buffer, 0, buffer.Length)) > 0)
//        {
//            await file.WriteAsync(buffer, 0, bytesRead);
//            totalRead += bytesRead;
//            Console.WriteLine($"Progress: {totalRead}/{fileSize}");
//        }

//        Console.WriteLine($"File saved: {savePath}");
//    }
//}

internal class Program
{

    private static UnicodeEncoding encoder = new UnicodeEncoding();

    private static string ConvertToServerReadableMessage(string message)
    {
        return "|Little->" + message + "<-Brother|";
    }
    private static string ConvertToReadableMessage(string message)
    {
        message = message[..^10];
        return message.Remove(0, 9);
    }
    private static bool CheckIfMessageIsValid(string message)
    {
        if (message.StartsWith("|Little->") && message.EndsWith("<-Brother|"))
            return true;
        return false;
    }
    public static byte[] Encrypt(string plainText, RSACryptoServiceProvider rsa)
    {
        byte[] plainBytes = System.Text.Encoding.UTF8.GetBytes(plainText);
        return rsa.Encrypt(plainBytes, false);
    }
    public static string Decrypt(byte[] encryptedData, RSA rsa)
    {
        byte[] decryptedBytes = rsa.Decrypt(encryptedData, RSAEncryptionPadding.Pkcs1);
        return System.Text.Encoding.UTF8.GetString(decryptedBytes);
    }

    private static void GetSymmetricKeyFromServer(Socket sock)
    {
        using (var rsa = new RSACryptoServiceProvider(2048))
        {

            string privateKey = rsa.ExportPkcs8PrivateKeyPem();
            
            // Export the public key
            
            string publicKey = rsa.ExportSubjectPublicKeyInfoPem();
           
            //publicKey.Replace("-----END RSA PUBLIC KEY-----", "-----END PUBLIC KEY-----");
            
            sock.Send(Encoding.UTF8.GetBytes(ConvertToServerReadableMessage("Public:")));
            sock.Send(Encoding.UTF8.GetBytes(ConvertToServerReadableMessage(publicKey)));

            byte[] buffer = new byte[1028];
            int received = sock.Receive(buffer, 0, buffer.Length, 0);
            Array.Resize(ref buffer, received);
            string SymmetricKey = Encoding.UTF8.GetString(buffer);
            if (CheckIfMessageIsValid(SymmetricKey))
            {
                SymmetricKey = ConvertToReadableMessage(SymmetricKey);
                byte[] SymmetricKeyBytes = rsa.Decrypt(Convert.FromBase64String(SymmetricKey), RSAEncryptionPadding.Pkcs1);
                SymmetricKey = Encoding.ASCII.GetString(SymmetricKeyBytes);
                Console.WriteLine("Got the Symmetric Key!!!");

                
                sock.Send(Encoding.ASCII.GetBytes(ConvertToServerReadableMessage(Cryptography.Fernet.Encrypt(SymmetricKey, "OK!", false))));

                Console.WriteLine("Sent the confirmation message!!!");

                buffer = new byte[1028];
                received = sock.Receive(buffer, 0, buffer.Length, 0);
                Array.Resize(ref buffer, received);
                string MSG = Encoding.UTF8.GetString(buffer);
                if (CheckIfMessageIsValid(MSG)) {
                    MSG = ConvertToReadableMessage(MSG);
                    MSG = Cryptography.Fernet.Decrypt(SymmetricKey, MSG);
                    if (MSG == "GOT THAT!")
                    {
                        Console.WriteLine("Symmetric Key exchange was successful!");
                    }
                    else
                    {
                        Console.WriteLine("Invalid Message! 3");
                    }
                }
                else { 
                    Console.WriteLine("Invalid Message! 2");
                }
            }
            else
            {
                Console.WriteLine("Invalid Message! 1");
            }
        }

        // ToDo
    }

    private static void Main(string[] args)
    {
        string version = "V1.0";
        string destinationPath = @"C:\Users\Edw2\source\repos\LittleBrother\Agent\AutoUpdate\Can";


        Socket sock;
        sock = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);

        try
        {
            sock.Connect("localhost", 8999);
        }
        catch (SocketException ex)
        {
            Console.WriteLine("Could not connect to the server. Please make sure the server is running and try again.\n\nError details: " + ex.Message);
        }
        //GetSymmetricKeyFromServer(sock);
        string SymmetricKey = ClientRSA.GetSymmetricKeyFromServer(sock);

        sock.Send(Encoding.UTF8.GetBytes(ConvertToServerReadableMessage($"Hello Server!\nMy Version is {version}")));

        byte[] buffer = new byte[1024];
        int received = sock.Receive(buffer, 0, buffer.Length, 0);
        Array.Resize(ref buffer, received);

        string answer = Encoding.Default.GetString(buffer);
        if (CheckIfMessageIsValid(answer))
        {
            answer = ConvertToReadableMessage(answer);
            if (answer == "update")
            {
                Console.WriteLine("update");
            }
        }else
        {
            Console.WriteLine("Invalid Message!");
        }

        //    buffer = new byte[1024];
        //    received = sock.Receive(buffer, 0, buffer.Length, 0);
        //    Array.Resize(ref buffer, received);
        //    string[] Msg = Encoding.Default.GetString(buffer).Split("<|>");
        //    int FileSize = int.Parse(Msg[0]);
        //    string NameOfFile = Msg[1];

        //    using var ns = new NetworkStream(sock);

        //    Network.NetworkLibrary.DownloadAsync(ns, destinationPath, NameOfFile, FileSize).GetAwaiter().GetResult();


        //    //buffer = new byte[FileSize];
        //    //NetworkStream ns = new NetworkStream(sock);
        //    //ns.ReadTimeout = 2000;
        //    //ns.Read(buffer, 0, FileSize);
        //    //Directory.CreateDirectory(destinationPath);
        //    //Console.WriteLine($"File Name: {NameOfFile}");
        //    //Console.WriteLine($"File Size: {FileSize}");
        //    //Console.WriteLine($"{Encoding.Default.GetString(b)}");

        //    //System.IO.File.WriteAllBytes(System.IO.Path.Combine(destinationPath, NameOfFile), buffer);
        //    Console.WriteLine("File received and saved to " + System.IO.Path.Combine(destinationPath, NameOfFile));
        //    Process.Start(System.IO.Path.Combine(destinationPath, NameOfFile));
        //}
        //else
        //{
        //    Console.WriteLine("none");
        //}
    }
}
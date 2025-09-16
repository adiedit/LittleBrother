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
        Console.WriteLine("Symmetric Key: " + SymmetricKey);
        MessageFormating MF = new MessageFormating();
        sock.Send(Encoding.UTF8.GetBytes(MF.ConvertToServerReadableMessage($"Hello Server!\nMy Version is {version}")));

        byte[] buffer = new byte[1024];
        int received = sock.Receive(buffer, 0, buffer.Length, 0);
        Array.Resize(ref buffer, received);

        string answer = Encoding.Default.GetString(buffer);
        if (MF.CheckIfMessageIsValid(answer))
        {
            answer = MF.ConvertToReadableMessage(answer);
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
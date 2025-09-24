using Crypto;
using Network;
using System.Buffers.Text;
using System.Diagnostics;
using System.Net.Sockets;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using SystemLibrary;
using InterruptAgent;
internal class Program
{
    private static void Main(string[] args)
    {
        string destinationPath = Directory.GetCurrentDirectory();
        string version = "V1.1"; 
        MessageFormating MF = new MessageFormating();
        Socket sock = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
        FileInfo info = new FileInfo(Path.Combine(destinationPath, Assembly.GetExecutingAssembly().FullName));
        try
        {
            sock.Connect("localhost", 8999);
        }
        catch (SocketException ex)
        {
            Console.WriteLine("Could not connect to the server. Please make sure the server is running and try again.\n\nError details: " + ex.Message);
        }

        byte[] symmetricKey = ClientRSA.GetSymmetricKeyFromServer(sock);
        SymmetricKey Skey = new SymmetricKey(symmetricKey);
        Net net = new Net(sock, symmetricKey);

        InterruptHandle IH = new InterruptHandle(net, Skey);

        if (IH.StartUpCheckForInterrupts())
        {
            Console.WriteLine("Everything Works!");
            return;
        }
        else
        {
            Console.WriteLine("Cannot Handle Interrupts form server");
        }
    }
}
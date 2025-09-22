using Crypto;
using InterruptAgent;
using Network;
using System.Buffers.Text;
using System.Diagnostics;
using System.Net.Sockets;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Windows.Forms;
using SystemLibrary;
internal class Program
{

    private static void Main(string[] args)
    {
        
        string destinationPath = Directory.GetCurrentDirectory();
        string version = "V1.1"; // Assembly.GetExecutingAssembly().GetName().Version;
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
        //GetSymmetricKeyFromServer(sock);
        
        byte[] symmetricKey = ClientRSA.GetSymmetricKeyFromServer(sock);
        SymmetricKey Skey = new SymmetricKey(symmetricKey);
        Net net = new Net(sock, symmetricKey);
        InterruptHandle interruptHandle = new InterruptHandle(net ,Skey);
        //sock.Send(Encoding.UTF8.GetBytes(MF.ConvertToServerReadableMessage($"Hello Server!\nMy Version is {version}")));
        net.SendEncryptedStringToServer($"Hello Server!\nMy Version is {version}");

        string answer = net.ReceiveMessageToString();
        if (MF.CheckIfMessageIsValid(answer))
        {
            answer = MF.ConvertToReadableMessage(answer);
            answer = Encoding.UTF8.GetString(Skey.DecryptWithBase64(answer));
            if (answer == "update") // old agent
            {
                Console.WriteLine("update");
                string[] InitialProgramData = net.ReceiveDecryptedMessageToString().Split("<|>");
                int FileSize = int.Parse(InitialProgramData[0]);
                string NameOfFile = InitialProgramData[1];
                var ns = new NetworkStream(sock);
                net.DownloadAsync(ns, destinationPath, NameOfFile).GetAwaiter().GetResult();
                SystemFunctions.SetBasicPersistance(Path.Combine(destinationPath, "Agent.exe"), "Agent.exe");
                sock.Close();
                Console.WriteLine();
                SystemFunctions.RunAnyApplication(NameOfFile, $"REPLACE_OLD {Convert.ToBase64String(Skey.GetKey())}");

                Thread.Sleep(2000);
                try { File.Move(NameOfFile, "Agent.exe"); } catch { Console.WriteLine("Cannot finish the replacing process"); }
                SystemFunctions.RunAnyApplication("Agent.exe");
            }
            if (answer == "none") // new agent
            {
                Console.WriteLine("none");
                bool CanHandleInterrupts = interruptHandle.StartUpCheckForInterrupts();
                if (args.Length > 0) {
                    if (args[0] == "REPLACE_OLD") {
                        Console.WriteLine("Got arg REPLACE_OLD");
                        if (CanHandleInterrupts)
                        {
                            string GivenKey = args[1];
                            net.SendEncryptedBytesToServer(Convert.FromBase64String(GivenKey));
                            answer = Encoding.UTF8.GetString(Skey.DecryptWithBase64(MF.ConvertToReadableMessage(net.ReceiveMessageToString())));
                            if (answer == "SERVER_OLD_KEY_CONFIRM")
                            {
                                Console.WriteLine("SERVER_OLD_KEY_CONFIRM");
                                File.Move("Agent.exe", "Agent_Old.exe");
                                Thread.Sleep(3000);
                                File.Delete("Agent_Old.exe");
                            }
                            else {
                                Console.WriteLine("SERVER_OLD_KEY_DENIED");
                            }
                        }
                        else {
                            Console.WriteLine("Not going to delete the old version because the new version cannot handle Server's Interrupts");
                        }
                    }
                }
                if (CanHandleInterrupts) {
                    net.SendEncryptedStringToServer("INTERRUPT_READY_FOR_COMMAND");
                    Thread CheckForInterruptsThread = new Thread(interruptHandle.CheckForInterrupts);
                    Thread TestThread = new Thread(interruptHandle.TestFunc);
                    TestThread.Start();
                    interruptHandle.CheckForInterrupts();
                    
                }
            }
        }
        else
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
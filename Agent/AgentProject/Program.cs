using Base62;
using Crypto;
using DataLocker;
using InterruptAgent;
using Network;
using NodeManager;
using System.Buffers.Text;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data;
using System.Diagnostics;
using System.Net.Sockets;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using System.Text;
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
        List<string> CommandOutputs = new List<string>();
        List<byte[]> ProtobufMessages = new List<byte[]>();
        InterruptHandle interruptHandle = new InterruptHandle(net, Skey, CommandOutputs);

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
                if (args.Length > 0)
                {
                    if (args[0] == "REPLACE_OLD")
                    {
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
                            else
                            {
                                Console.WriteLine("SERVER_OLD_KEY_DENIED");
                            }
                        }
                        else
                        {
                            Console.WriteLine("Not going to delete the old version because the new version cannot handle Server's Interrupts");
                        }
                    }
                }
                if (CanHandleInterrupts)
                {
                    net.SendEncryptedStringToServer("INTERRUPT_READY_FOR_COMMAND");
                    net.SendEncryptedStringToServer("rules?");
                    answer = net.ReceiveDecryptedMessageToString();
                    if (answer == "yes")
                    {
                        string rule = ReadingRules.betweenStrings(net.ReceiveDecryptedMessageToString(), "<rule>", "</rule>");
                        Console.WriteLine("Received Rules: " + rule);
                        string ifs = ReadingRules.betweenStrings(rule, "<if>", "</if>");
                        Console.WriteLine("if: " + ifs);
                        bool conditionMet = true;
                        ReadingRules.IfChecking(ifs, conditionMet);
                        string every = ReadingRules.betweenStrings(rule, "<every>", "</every>");
                        ReadingRules.EveryChecking(every);



                        DataLocker.DataLocker dataLocker = new DataLocker.DataLocker(net, CommandOutputs, ProtobufMessages);

                        Thread DataLockerThread = new Thread(dataLocker.LockAndControlData);
                        //Thread TestThread = new Thread(interruptHandle.TestFunc);
                        DataLockerThread.Start();
                        //Thread.Sleep(200);
                        interruptHandle.CheckForInterrupts();

                    }
                }
            }
            else
            {
                Console.WriteLine("Invalid Message!");
            }
        }
    }
}
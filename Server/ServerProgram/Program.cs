using Crypto;
using Google.Protobuf;
using HandleCommandProtoBufMSG;
using Network;
using Npgsql;
using Npgsql.PostgresTypes;
using Npgsql.Replication.PgOutput.Messages;
using PostgresUsageClass;
using System.Buffers.Text;
using System.Collections.Generic;
using System.ComponentModel.Design;
using System.Data;
using System.Diagnostics.CodeAnalysis;
using System.Diagnostics.Metrics;
using System.Globalization;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Reflection.Metadata;
using System.Reflection.PortableExecutable;
using System.Runtime.Serialization.Json;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using UsingProtobuf;
using static System.Runtime.InteropServices.JavaScript.JSType;

internal class Program
{
    private static void Main(string[] args)
    {
        Socket socket = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
        socket.SetSocketOption(SocketOptionLevel.Socket, SocketOptionName.ReuseAddress, true);
        socket.Bind(new IPEndPoint(0, Protocol.Settings.NetworkSettings.DefaultServerPort));
        socket.Listen(0);
        Socket sock = socket.Accept();

        ServerFunction(sock);

        Console.ReadLine();

        //PostgresUsage postgres = ManagementDatabaseUsage.SetupConnection();
        //if (postgres != null)
        //{
        //    UsingProtobuf.SimpleStringOutputt testing = new SimpleStringOutputt("condition", "action", "this is a test");
        //    Console.WriteLine("The Output -> " + testing.GetOutput());
        //    Console.WriteLine("converting to byte array");
        //    byte[] byteArray = testing.ToByteArray();
        //    Console.WriteLine("Byte array length: " + byteArray.Length);

        //    SimpleStringOutputt simpleString = new SimpleStringOutputt(byteArray);

        //    Console.WriteLine("The Output from byte array -> " + simpleString.GetOutput());

        //    //Console.WriteLine("Username: ");
        //    //string username = Console.ReadLine();
        //    //Console.WriteLine("Password: ");
        //    //string password = Console.ReadLine();
        //    //ManagementDatabaseUsage.CreateNewUser(postgres, username, password);
        //    //string computerID = Console.ReadLine().ToLower();
        //    //ManagementDatabaseUsage.ConnectClientwithComputer(postgres, username, computerID);

        //    //postgres = AgentDatabaseUsage.SetupConnection(computerID);
        //    //Console.WriteLine("What Message you want to add:");
        //    //string msg = Console.ReadLine();
        //    //AgentDatabaseUsage.InsertMessage(postgres, msg);
        //    //AgentDatabaseUsage.PrintAllMessages(postgres);
        //    //Console.WriteLine("Deleting the message you just added...");
        //    //AgentDatabaseUsage.DeleteMessage(postgres, msg);
        //    //AgentDatabaseUsage.PrintAllMessages(postgres);
        //}
    }

    public static void ServerFunction(Socket sock, byte[] oldKey = null)
    {
        string NewstVersion = "V1.1";


        Console.WriteLine("Starting Server..."); // receive any connection

        byte[] key = ClientRSA.ManageAndGetSymmetricKeyExchange(sock);
        if (key != null)
        {
            Net net = new Net(sock, key);

            string MSG = net.ReceiveDecryptedMessageToString();
            Console.WriteLine("Received Message: " + MSG);
            string AgentVersion = MSG.Split("is ")[1];
            Console.WriteLine("Agent Version is: " + AgentVersion);

            if (AgentVersion == NewstVersion)
            {
                net.SendEncryptedStringToServer(Protocol.FunctionalMessages.UpdateProcess.None);
                Console.WriteLine("Agent is up to date.");
                MSG = net.ReceiveDecryptedMessageToString();
                if (MSG == Protocol.FunctionalMessages.HandleInterrupt.StartUpCheck.Test)
                {
                    net.SendEncryptedStringToServer("whoami");
                    MSG = net.ReceiveDecryptedMessageToString();
                    if (MSG == Protocol.FunctionalMessages.HandleInterrupt.StartUpCheck.Fail)
                    {
                        Console.WriteLine("Agent failed whoami command.");
                        return;
                    }
                    Console.WriteLine("Received whoami output: " + MSG);
                    MSG = net.ReceiveDecryptedMessageToString();
                    if (MSG == Protocol.FunctionalMessages.HandleInterrupt.StartUpCheck.WaitToConfirm)
                    {
                        net.SendEncryptedStringToServer(Protocol.FunctionalMessages.HandleInterrupt.StartUpCheck.ServerConfirm);
                        byte[] MsgOrKey = net.ReceiveDecryptedMessageToBytes();
                        try { 
                            MSG = Encoding.UTF8.GetString(MsgOrKey);
                            Console.WriteLine(MSG);
                        }catch {
                            Console.WriteLine("Received old key from Agent for confirmation.");
                        }
                        if (MSG == Protocol.FunctionalMessages.HandleInterrupt.StartUpCheck.ReadyForCommand)
                        {
                            Console.WriteLine("Agent is ready for commands.");
                            MSG = net.ReceiveDecryptedMessageToString();
                            if (MSG == Protocol.FunctionalMessages.RuleProcess.AskRules)
                            {
                                Console.WriteLine("Agent is asking for rules.");

                                net.SendEncryptedStringToServer(Protocol.FunctionalMessages.RuleProcess.YesAnswer);
                                PostgresUsage postgres = AgentDatabaseUsage.SetupConnection("wdad1");
                                net.SendEncryptedStringToServer(AgentDatabaseUsage.GetLastRule(postgres));
                                AgentDatabaseUsage.ClearCommandOutputLog(postgres);
                                Functionality.CommandAndReceiveMessagesFromAgent(postgres, net);
                            }
                        }
                        else
                        {
                            if (MsgOrKey == oldKey) { 
                                Console.WriteLine("Agent confirmed old key successfully.");
                                net.SendEncryptedStringToServer(Protocol.FunctionalMessages.UpdateProcess.OldKeyConfirm);
                                ServerFunction(sock);
                            }
                            else
                                Console.WriteLine("Agent don't have the old key or the message was wrong");
                            return;
                        }
                    }
                    else
                    {
                        Console.WriteLine("OTHER MESSAGE: " + MSG);
                    }
                }

            }
            else
            {
                Console.WriteLine("Client is outdated. Sending update...");

                if (!Directory.Exists("Versions"))
                {
                    Console.WriteLine("Critical Error: Versions directory not found");
                    net.SendEncryptedStringToServer(Protocol.FunctionalMessages.UpdateProcess.None);
                    return;
                }

                string path = Path.Combine("Versions", NewstVersion, "AutoUpdate.exe");

                if (!File.Exists(path))
                {
                    Console.WriteLine($"Critical Error: Version {NewstVersion} not found at {path}");
                    net.SendEncryptedStringToServer(Protocol.FunctionalMessages.UpdateProcess.None);
                    return;
                }

                try
                {
                    // Send update notification
                    net.SendEncryptedStringToServer(Protocol.FunctionalMessages.UpdateProcess.Update);

                    // Send file info
                    FileInfo fileInfo = new FileInfo(path);
                    string msg = $"{fileInfo.Length}{Protocol.Delimiters.Program}AutoUpdate.exe";
                    net.SendEncryptedStringToServer(msg);

                    Console.WriteLine($"Sending update: {fileInfo.Length / 1024}KB");

                    Thread.Sleep(100);

                    long totalSent = 0;
                    int chunkCount = 0;

                    using (FileStream fs = new FileStream(path, FileMode.Open, FileAccess.Read))
                    {
                        int ChunkSize = 4096 * 100;
                        byte[] buffer = new byte[ChunkSize];
                        int bytesRead;

                        while ((bytesRead = fs.Read(buffer, 0, buffer.Length)) > 0)
                        {
                            chunkCount++;
                            byte[] chunk = new byte[bytesRead];
                            Array.Copy(buffer, chunk, bytesRead);
                            net.SendEncryptedLenAndBytesToServer(chunk);

                            totalSent += bytesRead;

                            if (totalSent % 102400 < ChunkSize)
                            {
                                Console.WriteLine($"Progress: {totalSent / 1024}KB / {fileInfo.Length / 1024}KB sent...");
                            }

                            Thread.Sleep(2);
                        }
                    }

                    Console.WriteLine("Sending EOF marker...");
                    net.SendEncryptedStringToServer("0");

                    Console.WriteLine($"Update sent successfully: {chunkCount} chunks, {totalSent / 1024}KB total");

                    ServerFunction(sock, key);
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error sending update: {ex.Message}");
                    Console.WriteLine($"Stack trace: {ex.StackTrace}");
                }
            }
        }
        else
        {
            Console.WriteLine("Key Exchange Failed.");
        }
    }
}
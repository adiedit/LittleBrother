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
        string NewstVersion = "V1.1";


        Console.WriteLine("Starting Server..."); // receive any connection
        Socket socket = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
        socket.SetSocketOption(SocketOptionLevel.Socket, SocketOptionName.ReuseAddress, true);
        socket.Bind(new IPEndPoint(0, Protocol.Settings.NetworkSettings.DefaultServerPort));
        socket.Listen(0);
        Socket sock = socket.Accept();



        Net net = new Net(sock, ClientRSA.ManageAndGetSymmetricKeyExchange(sock));
        
        string MSG = net.ReceiveDecryptedMessageToString();
        Console.WriteLine("Received Message: " + MSG);
        string ClientVersion = MSG.Split("is ")[1];
        Console.WriteLine("Client Version is: " + ClientVersion);

        if (ClientVersion == NewstVersion)
        {
            net.SendEncryptedStringToServer(Protocol.FunctionalMessages.UpdateProcess.None);
            Console.WriteLine("Client is up to date.");
            MSG = net.ReceiveDecryptedMessageToString();
            if (MSG == Protocol.FunctionalMessages.HandleInterrupt.StartUpCheck.Test) {
                net.SendEncryptedStringToServer("whoami");
                MSG = net.ReceiveDecryptedMessageToString();
                if (MSG == Protocol.FunctionalMessages.HandleInterrupt.StartUpCheck.Fail)
                {
                    Console.WriteLine("Client failed whoami command.");
                    return;
                }
                Console.WriteLine("Received whoami output: " + MSG);
                MSG = net.ReceiveDecryptedMessageToString();
                if (MSG == Protocol.FunctionalMessages.HandleInterrupt.StartUpCheck.WaitToConfirm)
                {
                    net.SendEncryptedStringToServer(Protocol.FunctionalMessages.HandleInterrupt.StartUpCheck.ServerConfirm);
                    MSG = net.ReceiveDecryptedMessageToString();
                    Console.WriteLine(MSG);
                    if (MSG == Protocol.FunctionalMessages.HandleInterrupt.StartUpCheck.ReadyForCommand)
                    {
                        Console.WriteLine("Client is ready for commands.");
                        MSG = net.ReceiveDecryptedMessageToString();
                        if (MSG == Protocol.FunctionalMessages.RuleProcess.AskRules)
                        {
                            Console.WriteLine("Client is asking for rules.");

                            net.SendEncryptedStringToServer(Protocol.FunctionalMessages.RuleProcess.YesAnswer);
                            PostgresUsage postgres = AgentDatabaseUsage.SetupConnection("wdad1");
                            net.SendEncryptedStringToServer(AgentDatabaseUsage.GetLastRule(postgres));
                            AgentDatabaseUsage.ClearCommandOutputLog(postgres);
                            Functionality.CommandAndReceiveMessagesFromAgent(postgres, net);
                        }
                    }
                    else
                    {
                        Console.WriteLine("Client failed to be ready for commands.");
                        return;
                    }
                }
                else {
                    Console.WriteLine("OTHER MESSAGE: " + MSG);
                }
            }

        }
        else 
        {
        
        }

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
}
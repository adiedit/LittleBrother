using Crypto;
using DataLocker;
using InterruptAgent;
using Network;
using NodeManager;
using System.Diagnostics;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Windows.Controls;
using SystemLibrary;
using UsingProtobuf;

namespace Functions
{
    public class Update
    {
        public static void UpdateAndLunchNewVersion(Net net, Socket sock, string destinationPath, SymmetricKey Skey)
        {
            Console.WriteLine(Protocol.FunctionalMessages.UpdateProcess.Update);
            string[] InitialProgramData = net.ReceiveDecryptedMessageToString().Split(Protocol.Delimiters.Program);
            int FileSize = int.Parse(InitialProgramData[0]);
            string NameOfFile = InitialProgramData[1];
            var ns = new NetworkStream(sock);
            net.DownloadAsync(ns, destinationPath, NameOfFile).GetAwaiter().GetResult();
            SystemFunctions.SetBasicPersistance(Path.Combine(destinationPath, Protocol.Settings.AppName), Protocol.Settings.AppName);
            sock.Close();
            Console.WriteLine();
            SystemFunctions.RunAnyApplication(NameOfFile, $"{Protocol.FunctionalMessages.UpdateProcess.ReplaceOldArgument} {Convert.ToBase64String(Skey.GetKey())}");

            Thread.Sleep(2000);
            try { File.Move(NameOfFile, Protocol.Settings.AppName); } catch { Console.WriteLine("Cannot finish the replacing process"); }
            SystemFunctions.RunAnyApplication(Protocol.Settings.AppName);
        }

        public static void ReplaceOldVersion(string[] args, Net net, SymmetricKey Skey, bool CanHandleInterrupts)
        {
            MessageFormating MF = new MessageFormating();
            if (args.Length > 0)
            {
                if (args[0] == Protocol.FunctionalMessages.UpdateProcess.ReplaceOldArgument)
                {
                    Console.WriteLine($"Got arg {Protocol.FunctionalMessages.UpdateProcess.ReplaceOldArgument}");
                    if (CanHandleInterrupts)
                    {
                        string GivenKey = args[1];
                        net.SendEncryptedBytesToServer(Convert.FromBase64String(GivenKey));
                        string answer = Encoding.UTF8.GetString(Skey.DecryptWithBase64(MF.ConvertToReadableMessage(net.ReceiveMessageToString())));
                        if (answer == Protocol.FunctionalMessages.UpdateProcess.OldKeyConfirm)
                        {
                            Console.WriteLine(Protocol.FunctionalMessages.UpdateProcess.OldKeyConfirm);
                            File.Move(Protocol.Settings.AppName, Protocol.Settings.ReplacementAppName);
                            Thread.Sleep(3000);
                            File.Delete(Protocol.Settings.ReplacementAppName);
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
        }
    }
    public class Main
    {
        static List<string> CommandOutputs = new List<string>();
        static List<ProtobufMessage> ProtobufMessages = new List<ProtobufMessage>();

        public static void ConnectToStart(Socket sock) {
            try
            {
                sock.Connect("localhost", Protocol.Settings.NetworkSettings.DefaultServerPort);
            }
            catch (SocketException ex)
            {
                Console.WriteLine("Could not connect to the server. Please make sure the server is running and try again.\n\nError details: " + ex.Message);
            }
        }

        public static void ReplaceOldAndStartMainFunction(Net net, SymmetricKey Skey, string[] args) {
            InterruptHandle interruptHandle = new InterruptHandle(net, Skey, CommandOutputs);
            bool CanHandleInterrupts = interruptHandle.StartUpCheckForInterrupts();
            Functions.Update.ReplaceOldVersion(args, net, Skey, CanHandleInterrupts);
            if (CanHandleInterrupts)
            {
                LunchAllThread(net, Skey, interruptHandle);
            }
        }
        public static void LunchAllThread(Net net, SymmetricKey Skey, InterruptHandle interruptHandle)
        {
            net.SendEncryptedStringToServer(Protocol.FunctionalMessages.HandleInterrupt.StartUpCheck.ReadyForCommand);
            net.SendEncryptedStringToServer(Protocol.FunctionalMessages.RuleProcess.AskRules);
            string answer = net.ReceiveDecryptedMessageToString();
            if (answer == Protocol.FunctionalMessages.RuleProcess.YesAnswer)
            {
                string output = net.ReceiveDecryptedMessageToString();
                ReadingRules.readAndExecuteRules(output, ProtobufMessages/*, passwords*/);

                DataLocker.DataLocker dataLocker = new DataLocker.DataLocker(Skey, net, CommandOutputs, ProtobufMessages);

                Thread DataLockerThread = new Thread(dataLocker.LockAndControlData);
                //Thread TestThread = new Thread(interruptHandle.TestFunc);
                DataLockerThread.Start();
                //Thread.Sleep(200);
                interruptHandle.CheckForInterrupts();

            }
        }
    }
}


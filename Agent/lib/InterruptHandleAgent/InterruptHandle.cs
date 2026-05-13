using Browser;
using Crypto;
using Functions;
using Google.Protobuf;
using Network;
using PuppeteerSharp;
using System;
using System.Diagnostics;
using System.IO;
using System.Reflection;
using System.Text;
using SystemLibrary;
using UsingProtobuf;
using static System.Net.Mime.MediaTypeNames;

namespace InterruptAgent
{
    public class InterruptHandle
    {
        private Net net;
        private SymmetricKey Skey;
        private List<string> CommandOutputs;
        private List<ProtobufMessage> protobufMessages;
        public InterruptHandle(Net net, SymmetricKey skey, List<string> commandOutputs, List<ProtobufMessage> messages)
        {
            this.net = net;
            Skey = skey;
            CommandOutputs = commandOutputs;
            protobufMessages = messages;
        }

        public bool StartUpCheckForInterrupts()
        {

            MessageFormating MF = new MessageFormating();
            net.SendEncryptedStringToServer(Protocol.FunctionalMessages.HandleInterrupt.StartUpCheck.Test);
            try
            {
                string output = SystemFunctions.RunCommandOnCMD(Encoding.UTF8.GetString(net.GetSymmetricKey().DecryptWithBase64(MF.ConvertToReadableMessage(net.ReceiveMessageToString()))));

                Console.WriteLine(output);

                net.SendEncryptedStringToServer(output);
                net.SendEncryptedStringToServer(Protocol.FunctionalMessages.HandleInterrupt.StartUpCheck.WaitToConfirm);
                if (net.ReceiveDecryptedMessageToString() == Protocol.FunctionalMessages.HandleInterrupt.StartUpCheck.ServerConfirm)
                {
                    Console.WriteLine(Protocol.FunctionalMessages.HandleInterrupt.StartUpCheck.ServerConfirm);
                    return true;
                }
                else
                    return false;
            }
            catch
            {
                net.SendEncryptedStringToServer(Protocol.FunctionalMessages.HandleInterrupt.StartUpCheck.Fail);
                Console.WriteLine(Protocol.FunctionalMessages.HandleInterrupt.StartUpCheck.Fail);
                return false;
            }
        }

        public void CheckForInterrupts()
        {
            Dictionary<int, string> InterruptsHistory = new Dictionary<int, string>();
            BrowserManager browser = new BrowserManager(protobufMessages);
            MessageFormating MF = new MessageFormating();
            Console.WriteLine("Check For Interrupts");
            while (true)
            {
                string msg = net.ReceiveDecryptedMessageToString();
                Console.WriteLine(msg);
                string[] InterruptAndArgs = msg.Split(Protocol.Delimiters.Interrupt);

                switch (InterruptAndArgs[0])
                {
                    case Protocol.FunctionalMessages.HandleInterrupt.Interrupts.ObeyToServer:
                        string command = InterruptAndArgs[2];
                        int id = int.Parse(InterruptAndArgs[1]);
                        Console.WriteLine(command);
                        string output = SystemFunctions.RunCommandOnCMD(command);
                        InterruptsHistory.Add(id, output);
                        CommandOutputs.Add(id + "|<:>|" + output);
                        break;
                    case Protocol.FunctionalMessages.HandleInterrupt.Interrupts.Power:
                        string ChangeStatus = InterruptAndArgs[1];
                        if (ChangeStatus == Protocol.FunctionalMessages.HandleInterrupt.Interrupts.PowerCommands.Shutdown)
                        {
                            Process.Start("shutdown", "/s /t 0");
                        }
                        else if (ChangeStatus == Protocol.FunctionalMessages.HandleInterrupt.Interrupts.PowerCommands.Restart)
                        {
                            Process.Start("shutdown", "/r /t 0");
                        }
                        break;
                    case Protocol.FunctionalMessages.HandleInterrupt.Interrupts.Agent:
                        string AgentAction = InterruptAndArgs[1].ToUpper();
                        switch (AgentAction)
                        {
                            case Protocol.FunctionalMessages.HandleInterrupt.Interrupts.PowerCommands.Restart:
                                net.SendEncryptedStringToServer("CLOSE_CONNECTION");
                                // Assembly.GetEntryAssembly().Location points to the temp
                                // extraction directory when published as a single-file exe,
                                // NOT to the actual exe on disk.  Environment.ProcessPath
                                // always returns the real running exe path regardless of
                                // how the app was published.
                                string exePath = Environment.ProcessPath
                                    ?? Process.GetCurrentProcess().MainModule!.FileName;
                                Console.WriteLine("Restarting: " + exePath);
                                Process.Start(exePath, "");
                                Environment.Exit(0);
                                break;
                            case "SCREENSHOTACTIVEWINDOW":
                                protobufMessages.Add(SystemControl.ProgramWindow.ScreenShotActiveWindow("Admin Request"));
                                break;
                            case "SCREENSHOTDESKTOP":
                                protobufMessages.Add(SystemControl.ProgramWindow.ScreenShotDesktop("Admin Request"));
                                break;
                            case "KILLPROCESS":
                                protobufMessages.Add(SystemControl.ProcessManagemet.KillProcess(InterruptAndArgs[2]));
                                break;
                            case "SHOWMESSAGE":
                                protobufMessages.Add(SystemControl.ProgramWindow.ShowMessageBox(InterruptAndArgs[2]));
                                break;
                            case "GETCURRENTWORKINGPROCESSES":
                                protobufMessages.Add(SystemControl.ProcessManagemet.GetRunningProcessesStatus("Admin Request"));
                                break;
                            case "GETBROWSERHISTORY":
                                protobufMessages.Add(browser.BrowserHistoryDump("Admin Request"));
                                break;
                        }
                        if (AgentAction == "GetBrowserHistory".ToUpper())
                        {
                            Console.WriteLine("Here");
                            protobufMessages.Add(browser.BrowserHistoryDump("Admin Request"));
                        }
                        break;
                    case Protocol.FunctionalMessages.HandleInterrupt.Interrupts.MessageValid:
                        Console.WriteLine("VALID INTERRUPT");
                        id = int.Parse(InterruptAndArgs[1]);
                        if (InterruptsHistory.ContainsKey(id))
                            InterruptsHistory.Remove(int.Parse(InterruptAndArgs[1]));
                        else
                            net.SendEncryptedStringToServer(Protocol.FunctionalMessages.HandleInterrupt.Interrupts.CommandIdNotExist);
                        break;

                    case Protocol.FunctionalMessages.HandleInterrupt.Interrupts.MessageInvalid:
                        Console.WriteLine("INVALID INTERRUPT");
                        id = int.Parse(InterruptAndArgs[1]);
                        if (InterruptsHistory.ContainsKey(id))
                            CommandOutputs.Add(id + "|<:>|" + (InterruptsHistory[id]));
                        else
                            net.SendEncryptedStringToServer(Protocol.FunctionalMessages.HandleInterrupt.Interrupts.CommandIdNotExist);
                        break;

                    default:
                        Console.WriteLine(InterruptAndArgs[0]);
                        Console.WriteLine("Unknown Interrupt");
                        net.SendEncryptedStringToServer(Protocol.FunctionalMessages.HandleInterrupt.Interrupts.InterruptDoesNotExist);
                        break;
                }
            }
        }
    }
}
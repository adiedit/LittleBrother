using Crypto;
using Network;
using System.Diagnostics;
using System.Reflection;
using System.Text;
using SystemLibrary;

namespace InterruptAgent
{
    public class InterruptHandle
    {
        private Net net;
        private SymmetricKey Skey;
        private List<string> CommandOutputs;

        public InterruptHandle(Net net, SymmetricKey skey, List<string> commandOutputs)
        {
            this.net = net;
            Skey = skey;
            CommandOutputs = commandOutputs;
        }

        public bool StartUpCheckForInterrupts()
        {

            MessageFormating MF = new MessageFormating();
            net.SendEncryptedStringToServer("INTERRUPT_TEST");
            try
            {
                string output = SystemFunctions.RunCommandOnCMD(Encoding.UTF8.GetString(net.GetSymmetricKey().DecryptWithBase64(MF.ConvertToReadableMessage(net.ReceiveMessageToString()))));

                Console.WriteLine(output);

                net.SendEncryptedStringToServer(output);
                net.SendEncryptedStringToServer("INTERRUPT_TEST_WAIT_FOR_CONFIRM");
                if (net.ReceiveDecryptedMessageToString() == "INTERRUPT_TEST_SERVER_CONFIRM")
                {
                    Console.WriteLine("INTERRUPT_TEST_SERVER_CONFIRM");
                    return true;
                }
                else
                    return false;
            }
            catch
            {
                net.SendEncryptedStringToServer("INTERRUPT_TEST_FAIL");
                Console.WriteLine("INTERRUPT_TEST_FAIL");
                return false;
            }
        }

        public void CheckForInterrupts()
        {
            Dictionary<int, string> InterruptsHistory = new Dictionary<int, string>();

            MessageFormating MF = new MessageFormating();
            Console.WriteLine("Check For Interrupts");
            while (true)
            {
                string msg = net.ReceiveDecryptedMessageToString();
                Console.WriteLine(msg);
                string[] InterruptAndArgs = msg.Split("<|:|>");

                switch (InterruptAndArgs[0])
                {
                    case "INTERRUPT_OBEY_TO_SERVER":
                        string command = InterruptAndArgs[2]; //net.ReceiveDecryptedMessageToString(10240);
                        int id = int.Parse(InterruptAndArgs[1]);
                        Console.WriteLine(command);
                        string output = SystemFunctions.RunCommandOnCMD(command);
                        InterruptsHistory.Add(id, output);
                        CommandOutputs.Add(id + "|<:>|" + output);
                        break;
                    case "INTERRUPT_POWER":
                        string ChangeStatus = InterruptAndArgs[1];
                        if (ChangeStatus == "SHUTDOWN")
                        {
                            Process.Start("shutdown", "/s /t 0");
                        }
                        else if (ChangeStatus == "RESTART")
                        {
                            Process.Start("shutdown", "/r /t 0");
                        }
                        break;
                    case "INTERRUPT_AGENT":
                        string AgentAction = InterruptAndArgs[1];
                        if (AgentAction == "RESTART")
                        {
                            Console.WriteLine(System.Diagnostics.Process.GetCurrentProcess().MainModule.FileName);
                            Process.Start(System.Diagnostics.Process.GetCurrentProcess().MainModule.FileName);
                            Environment.Exit(0);
                        }
                        break;
                    case "INTERRUPT_MESSAGE_VALID":
                        Console.WriteLine("VALID INTERRUPT");
                        id = int.Parse(InterruptAndArgs[1]);
                        if (InterruptsHistory.ContainsKey(id))
                            InterruptsHistory.Remove(int.Parse(InterruptAndArgs[1]));
                        else
                            net.SendEncryptedStringToServer("COMMAND_ID_DONT_EXIST");
                        break;
                    
                    case "INTERRUPT_MESSAGE_INVALID":
                        Console.WriteLine("INVALID INTERRUPT");
                        id = int.Parse(InterruptAndArgs[1]);
                        if (InterruptsHistory.ContainsKey(id))
                            CommandOutputs.Add(id + "|<:>|" + (InterruptsHistory[id]));
                        else
                            net.SendEncryptedStringToServer("COMMAND_ID_DOESNT_EXIST");
                        break;

                    default:
                        Console.WriteLine("Unknown Interrupt");
                        net.SendEncryptedStringToServer("INTERRUPT_DOESNT_EXIST");
                        break;
                }
            }
        }
    }
}

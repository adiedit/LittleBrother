using System.Diagnostics;
using System.Text;
using Crypto;
using Network;
using SystemLibrary;
namespace InterruptAgent
{
    public class InterruptHandle
    {
        private Net net;
        private SymmetricKey Skey;
        public InterruptHandle(Net net, SymmetricKey skey)
        {
            this.net = net;
            Skey = skey;
        }

        public bool StartUpCheckForInterrupts() {

            MessageFormating MF = new MessageFormating();
            net.SendEncryptedStringToServer("INTERRUPT_TEST");
            try
            {
                string output = SystemFunctions.RunCommandOnCMD(Encoding.UTF8.GetString(net.GetSymmetricKey().DecryptWithBase64(MF.ConvertToReadableMessage(net.ReceiveMessageToString()))));

                Console.WriteLine(output);

                net.SendEncryptedStringToServer(output);
                net.SendEncryptedStringToServer("INTERRUPT_TEST_WAIT_FOR_CONFIRM");
                if (net.ReceiveDecryptedMessageToString() == "INTERRUPT_SERVER_CONFIRM")
                {
                    Console.WriteLine("INTERRUPT_SERVER_CONFIRM");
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
            MessageFormating MF = new MessageFormating();
            Console.WriteLine("Check For Interrupts");
            while (true)
            {
                string msg = Encoding.UTF8.GetString(Skey.DecryptWithBase64(MF.ConvertToReadableMessage(net.ReceiveMessageToString())));
                switch (msg)
                {

                    case "INTERRUPT_OBEY_TO_SERVER":
                        string command = Encoding.UTF8.GetString(Skey.DecryptWithBase64(MF.ConvertToReadableMessage(net.ReceiveMessageToString(10240))));
                        Console.WriteLine(command);
                        string output = SystemFunctions.RunCommandOnCMD(command);
                        net.SendEncryptedStringToServer(output);
                        break;

                    default:
                        net.SendEncryptedStringToServer("INTERRUPT_DONT_EXIST");
                        break;
                }
            }
        }
        public void TestFunc()
        {
            for (int i = 1; i <= 100; i++) {
                Thread.Sleep(1000);
                Console.WriteLine(i);
            }
        }
    }
}

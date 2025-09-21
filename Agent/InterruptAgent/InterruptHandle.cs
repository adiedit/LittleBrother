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
        private AutoResetEvent manualEvent;
        public InterruptHandle(Net net, SymmetricKey skey, AutoResetEvent manualEvent)
        {
            this.net = net;
            Skey = skey;
            this.manualEvent = manualEvent;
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
            manualEvent.Set();
            while (true)
            {
                string msg = Encoding.UTF8.GetString(Skey.DecryptWithBase64(MF.ConvertToReadableMessage(net.ReceiveMessageToString())));
                manualEvent.Reset();
                switch (msg)
                {

                    case "INTERRUPT_OBEY_TO_SERVER":
                        string command = Encoding.UTF8.GetString(Skey.DecryptWithBase64(MF.ConvertToReadableMessage(net.ReceiveMessageToString())));
                        Console.WriteLine(command);
                        string output = SystemFunctions.RunCommandOnCMD(command);
                        net.SendEncryptedStringToServer(output);
                        manualEvent.Set();
                        break;

                    default:
                        net.SendStringToServer("INTERRUPT_DONT_EXIST");
                        manualEvent.Set();
                        break;
                }
            }
        }
        public void TestFunc()
        {
            for (int i = 1; i <= 100; i++) {
                //manualEvent.WaitOne();
                Thread.Sleep(1000);
                Console.WriteLine(i);
            }
        }
    }
}

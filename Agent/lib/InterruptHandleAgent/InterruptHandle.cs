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
        public InterruptHandle(Net net, SymmetricKey skey)
        {
            this.net = net;
            Skey = skey;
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
        private bool HasNewProtoBufMessages = false;
        public void CheckForInterrupts()
        {
            MessageFormating MF = new MessageFormating();
            Console.WriteLine("Check For Interrupts");
            while (true)
            {
                if (HasNewProtoBufMessages)
                {
                    net.SendEncryptedStringToServer("PROTOBUF_MESSAGES_INCOMING");
                    //net.SendEncryptedBytesToServer(program.ToByteArray());
                    net.SendEncryptedStringToServer("PROTOBUF_MESSAGES_INCOMING_DONE");
                    HasNewProtoBufMessages = !HasNewProtoBufMessages;
                }
                else
                {
                    Thread.Sleep(200);
                    net.SendEncryptedStringToServer("PROTOBUF_NO_MESSAGES");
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
        }
    }
}

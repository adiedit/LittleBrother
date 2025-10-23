using Network;
using System.Runtime.CompilerServices;
using System.Text;

namespace DataLocker
{
    public class DataLocker
    {
        private List<string> CommandOutputs;
        private List<byte[]> ProtobufMessages;
        private Net net;
        public DataLocker(Net net)
        {
            this.net = net;
            CommandOutputs = new List<string>();
            ProtobufMessages = new List<byte[]>();
        }
        public DataLocker(Net net,List<string> CommandOutputs, List<byte[]> ProtobufMessages)
        {
            this.net = net;
            this.CommandOutputs = CommandOutputs;
            this.ProtobufMessages = ProtobufMessages;
        }

        public List<string> GetCommandOutputs() { return CommandOutputs; }

        public List<byte[]> GetProtobufMesssages() { return ProtobufMessages; }

        public void SetCommandOutput(List<string> CommandOutputs) { this.CommandOutputs = CommandOutputs; }

        public void SetProtobufMessages(List<byte[]> ProtobufMessages) { this.ProtobufMessages = ProtobufMessages; }

        public void TestFunc()
        {
            int i = 1;
            while (true)
            {
                UsingProtobuf.ProgramInfoClass pro = new UsingProtobuf.ProgramInfoClass("Test", "This is a Test", i);
                i++;
                byte[] b = pro.ToByteArray();
                Console.WriteLine($"Adding Protobuf Message {pro.GetName()} {pro.GetFullPath()} {unchecked((int)pro.GetLunchTime())}");
                Thread.Sleep(200);
                if (b != null)
                    ProtobufMessages.Add(pro.ToByteArray());
                else
                {
                    pro = new UsingProtobuf.ProgramInfoClass("Test", "This is a Test", i);
                    Console.WriteLine("Byte array is null");
                    b = pro.ToByteArray();
                    if (b == null)
                        Console.WriteLine("Report");
                    ProtobufMessages.Add(b);
                }
            }
        }

        public void LockAndControlData()
        {
            ParseAndSend.ParseAndSend ps = new ParseAndSend.ParseAndSend(net, 4096);
            while (true)
            {
                if (CommandOutputs.Count == 0)
                {
                    if (ProtobufMessages.Count != 0) {
                        Console.WriteLine($"Sending Protobuf Message {ProtobufMessages.Count}");
                        Thread.Sleep(50);
                        ps.ParseAndSendProtoBufMessage(ProtobufMessages[0]);
                        ProtobufMessages.RemoveAt(0);
                    }
                }
                else {
                    while (CommandOutputs.Count != 0) {
                        Console.WriteLine($"Sending Command Output {CommandOutputs.Count}");
                        
                        string[] Output = CommandOutputs[0].Split("|<:>|");

                        //net.SendEncryptedStringToServer(CommandOutputs[0]);
                        ps.ParseAndSendCommandOutput(Output[1], int.Parse(Output[0]));
                        CommandOutputs.RemoveAt(0);
                    }
                }
            }
        }
    }
}

using Network;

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

        public void LockAndControlData()
        {
            ParseAndSend.ParseAndSend ps = new ParseAndSend.ParseAndSend(net, 4096);
            while (true)
            {
                if (CommandOutputs.Count == 0)
                {
                    if (ProtobufMessages.Count != 0) {
                        net.SendEncryptedBytesToServer(ProtobufMessages[0]);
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

using Network;
using UsingProtobuf;
using System.Runtime.CompilerServices;
using System.Text;
using Crypto;

namespace DataLocker
{
    public class DataLocker
    {
        private List<string> CommandOutputs;
        private List<ProtobufMessage> ProtobufMessages;
        private Net net;
        private SymmetricKey Skey;
        public DataLocker(Net net)
        {
            this.net = net;
            CommandOutputs = new List<string>();
            ProtobufMessages = new List<ProtobufMessage>();
        }
        public DataLocker(SymmetricKey Skey ,Net net,List<string> CommandOutputs, List<ProtobufMessage> ProtobufMessages)
        {
            this.net = net;
            this.CommandOutputs = CommandOutputs;
            this.ProtobufMessages = ProtobufMessages;
            this.Skey = Skey;
        }

        public List<string> GetCommandOutputs() { return CommandOutputs; }

        public List<ProtobufMessage> GetProtobufMesssages() { return ProtobufMessages; }

        public void SetCommandOutput(List<string> CommandOutputs) { this.CommandOutputs = CommandOutputs; }

        public void SetProtobufMessages(List<ProtobufMessage> ProtobufMessages) { this.ProtobufMessages = ProtobufMessages; }

        public void LockAndControlData() // This function is a CPU eater
        {
            ParseAndSend.ParseAndSend ps = new ParseAndSend.ParseAndSend(net, Protocol.Settings.NetworkSettings.MaxChunkSize);
            while (true)
            {
                Thread.Sleep(Protocol.Settings.NetworkSettings.PollingIntervalMs);
                if (CommandOutputs.Count == 0)
                {
                    if (ProtobufMessages.Count != 0) {
                        Console.WriteLine($"Sending Protobuf Message {ProtobufMessages.Count}");
                        ps.ParseAndSendProtoBufMessage(ProtobufMessages[0]);
                        ProtobufMessages.RemoveAt(0);
                        Thread.Sleep(Protocol.Settings.NetworkSettings.PollingIntervalMs);
                    }
                }
                else {
                    while (CommandOutputs.Count != 0) {
                        Console.WriteLine($"Sending Command Output {CommandOutputs.Count}");
                        
                        string[] Output = CommandOutputs[0].Split(Protocol.Delimiters.Output);

                        //net.SendEncryptedStringToServer(CommandOutputs[0]);
                        ps.ParseAndSendCommandOutput(Output[1], int.Parse(Output[0]));
                        CommandOutputs.RemoveAt(0);
                    }
                }
            }
        }
    }
}

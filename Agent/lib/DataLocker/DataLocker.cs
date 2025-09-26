using Network;

namespace DataLocker
{
    public class DataLocker
    {
        private List<string> CommandOutputs = new List<string>();
        private Net net;
        public DataLocker(Net net)
        {
            this.net = net;
            CommandOutputs = new List<string>();
        }
        public DataLocker(Net net,List<string> CommandOutputs)
        {
            this.net = net;
            this.CommandOutputs = CommandOutputs;
        }

        public List<string> GetCommandOutputs()
        {
            return CommandOutputs;
        }

        public void SetCommandOutput(List<string> CommandOutputs)
        {
            this.CommandOutputs = CommandOutputs;
        }

        public void LockAndControlData()
        {
            while (true)
            {
                if (CommandOutputs.Count == 0)
                {
                    
                }
                else {
                    while (CommandOutputs.Count != 0) {
                        net.SendEncryptedStringToServer(CommandOutputs[0]);
                        CommandOutputs.RemoveAt(0);
                    }
                }
            }
        }
    }
}

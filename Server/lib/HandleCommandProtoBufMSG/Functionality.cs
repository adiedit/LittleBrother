using Network;
using PostgresUsageClass;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HandleCommandProtoBufMSG
{
    public class Functionality
    {
        public static void CommandAndReceiveMessagesFromAgent(PostgresUsage postgres, Net net) {
            HandleMessages.StartReceiverThread(postgres, net);
            //Sender.GetInputCommandsAndSend(postgres, net);
        }
    }
}

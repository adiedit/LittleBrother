using Network;
using UsingProtobuf;
using System.Collections.Generic;
using System.Reflection.Metadata;
using System.Text;

namespace ParseAndSend
{
    public class ParseAndSend
    {
        private Net net;
        private int limit;
        public ParseAndSend(Net net, int limit)
        {
            this.net = net;
            this.limit = limit;
        }

        public void ParseAndSendCommandOutput(string Command, int id = -1)
        {
            net.SendEncryptedStringToServer(Protocol.MessageTypes.Command + ":" + Encoding.UTF8.GetByteCount(Command) + ":" + id);
            SendAllStringLists(ParseStringByByteLimit(Command, limit));
        }


        private List<string> ParseStringByByteLimit(string input, int maxLength)
        {
            List<string> res = new List<string>();
            if (Encoding.UTF8.GetByteCount(input) < maxLength)
            {
                res.Add(input);
            }
            else
            {
                for (int i = input.Length - 1; i >= 0; i--)
                {
                    if (Encoding.UTF8.GetByteCount(input.Substring(0, i + 1)) <= maxLength)
                    {
                        int pivot = 0;

                        while (true)
                        {
                            Console.WriteLine("i " + i);
                            Console.WriteLine("pivot " + pivot);
                            res.Add(input.Substring(pivot, i + 1));  // Fixed: length is i+1, not pivot + i + 1
                            pivot += i + 1;
                            if (pivot + i + 1 > input.Length)
                            {
                                if (pivot < input.Length)
                                    res.Add(input.Substring(pivot, input.Length - pivot));
                                break;
                            }
                        }
                        break;  // Exit the for loop once we've successfully parsed the string
                    }
                }
            }
            return res;
        }
        private static byte[][] ParseBytesByFixedSize(byte[] data, int chunkSize)
        {
            int chunkCount = (data.Length + chunkSize - 1) / chunkSize; // ceiling division
            var result = new byte[chunkCount][];

            int offset = 0;
            for (int i = 0; i < chunkCount; i++)
            {
                int size = Math.Min(chunkSize, data.Length - offset);
                var chunk = new byte[size];
                Buffer.BlockCopy(data, offset, chunk, 0, size);
                result[i] = chunk;
                offset += size;
            }

            return result;
        }
        private void SendAllByteLists(byte[][] list)
        {
            foreach (byte[] bytes in list)
            {
                net.SendEncryptedBytesToServer(bytes);
                Thread.Sleep(1);
            }
        }

        private void SendAllStringLists(List<string> list)
        {
            foreach (string str in list)
            {
                net.SendEncryptedStringToServer(str);
            }
        }

        public void ParseAndSendProtoBufMessage(ProtobufMessage message)
        {
            if (message.ProtobufData != null)
            {
                net.SendEncryptedStringToServer(Protocol.MessageTypes.Protobuf +":" + message.ProtobufData.Length + ":" + message.ProtobufType);
                SendAllByteLists(ParseBytesByFixedSize(data: message.ProtobufData, chunkSize: limit));
            }
        }
    }
}
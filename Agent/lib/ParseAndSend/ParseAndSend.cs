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


        private List<string> ParseStringByByteLimit(ReadOnlySpan<char> input, int maxLength)
        {
            var result = new List<string>();
            var encoder = Encoding.UTF8.GetEncoder();

            int start = 0;
            while (start < input.Length)
            {
                int byteCount = 0;
                int charCount = 0;

                // Single forward pass
                while (start + charCount < input.Length && byteCount < maxLength)
                {
                    charCount++;
                    byteCount = Encoding.UTF8.GetByteCount(input.Slice(start, charCount));
                    if (byteCount > maxLength)
                    {
                        charCount--;
                        break;
                    }
                }

                result.Add(input.Slice(start, charCount).ToString());
                start += charCount;
            }

            return result;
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
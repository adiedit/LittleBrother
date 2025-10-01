using Network;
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
            net.SendEncryptedStringToServer("Command:"+ id + ":" + Encoding.UTF8.GetByteCount(Command));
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
                            res.Add(input.Substring(pivot, pivot + i + 1));
                            pivot += i + 1;
                            if (pivot + i + 1 > input.Length)
                            {
                                if (pivot < input.Length)
                                    res.Add(input.Substring(pivot, input.Length - pivot));
                                break;
                            }
                        }
                    }
                }
            }
            return res;
        }
        private void SendAllStringLists(List<string> list)
        {
            foreach (string str in list)
            {
                net.SendEncryptedStringToServer(str);
            }
        }

        public static void ParseAndSendBytes(byte[] bytes)
        {

        }
    }
}

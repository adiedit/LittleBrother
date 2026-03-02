using Crypto;
using Functions;
using Network;
using Protocol;
using System.Net.Sockets;
using System.Text;
public class Program
{
    public static void Main(string[] args)
    {
        Thread.Sleep(5000); // Wait for 5 seconds before starting the agent
        Console.WriteLine("Starting Agent...");
        AgentFunctions.RunAgent(args);
    }
}
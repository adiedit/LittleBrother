using Base62;
using Crypto;
using DataLocker;
using Google.Protobuf.WellKnownTypes;
using InterruptAgent;
using Microsoft.AspNetCore.Http;
using Network;
using NodeManager;
using System.Buffers.Text;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data;
using System.Diagnostics;
using System.Net.Http;
using System.Net.Sockets;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Web;
using System.Xml.Linq;
using SystemControl;
using SystemLibrary;
using UsingProtobuf;
internal class Program
{
    private static void Main(string[] args)
    {
        //string passwords = PasswordDumper.ChromeInvisible.Main();

        string destinationPath = Directory.GetCurrentDirectory();
        MessageFormating MF = new MessageFormating();
        Socket sock = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
        Functions.Main.ConnectToStart(sock);
        byte[] symmetricKey = ClientRSA.GetSymmetricKeyFromServer(sock);
        SymmetricKey Skey = new SymmetricKey(symmetricKey);
        Net net = new Net(sock, symmetricKey);

        net.SendEncryptedStringToServer(Protocol.FunctionalMessages.UpdateProcess.FirstMessage);

        string answer = net.ReceiveMessageToString();
        if (MF.CheckIfMessageIsValid(answer))
        {
            answer = MF.ConvertToReadableMessage(answer);
            answer = Encoding.UTF8.GetString(Skey.DecryptWithBase64(answer));
            if (answer == Protocol.FunctionalMessages.UpdateProcess.Update) // old agent
            {
                Functions.Update.UpdateAndLunchNewVersion(net, sock, destinationPath, Skey);
            }
            if (answer == Protocol.FunctionalMessages.UpdateProcess.None) // new agent
            {
                Console.WriteLine(Protocol.FunctionalMessages.UpdateProcess.None);
                Functions.Main.ReplaceOldAndStartMainFunction(net, Skey, args);
            }
            else
            {
                Console.WriteLine("Invalid Message!");
            }
        }
    }
}
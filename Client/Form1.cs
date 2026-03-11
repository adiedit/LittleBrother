using Network;
using System.Net.Sockets;

namespace Client
{
    public partial class Form1 : Form
    {
        private Net net;
        public Form1()
        {
            Socket socket = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
            try
            {
                Thread.Sleep(5000);
                socket.Connect("localhost", 7778);
                net = new Net(socket, ClientRSA.GetSymmetricKeyFromServer(socket));
                InitializeComponent();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to connect to server: {ex.Message}");
                Environment.Exit(1);
            }
        }

        private void Login_Button_Connect_Click(object sender, EventArgs e)
        {
            Login_Label_Error.Text = "";
            Login_Label_Status.Text = "Connecting...";
            Login_Button_Connect.Enabled = false;

            string username = Login_TextBox_Username.Text.Trim();
            string password = Login_TextBox_Password.Text;

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                Login_Label_Error.Text = "Username and password are required.";
                Login_Label_Status.Text = "";
                Login_Button_Connect.Enabled = true;
                return;
            }
            SendLoginRequest(username, password);
            Thread.Sleep(2000);
            // TODO: add your authentication logic here
            // e.g. net.SendEncryptedStringToServer("LOGIN" + delimiter + username + delimiter + password);

            Login_Button_Connect.Enabled = true;
            Login_Label_Status.Text = "";
        }
        private void SendLoginRequest(string username, string password)
        {
            net.SendEncryptedStringToServer("LOGIN_REQUEST" + Protocol.Delimiters.Program + username + Protocol.Delimiters.Program + password);
            if (net.ReceiveDecryptedMessageToString() == "LOGIN_SUCCESS")
            {
                //byte[] bytes = net.ReceiveHeavyDecryptedMessageToBytes();
                Login_Label_Error.Text = "Username and password are correct.";
            }
            else
            {
                Login_Label_Error.Text = "Username or password is incorrect.";
            }
        }
    }
}

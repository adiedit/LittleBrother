using Network;
using System;
using System.Windows.Forms;

namespace Client
{
    public partial class Form1 : Form
    {
        public Net net;
        public string username;

        public Form1(Net net)
        {
            this.net = net;
            InitializeComponent();
        }

        private void Login_Button_Connect_Click(object sender, EventArgs e)
        {
            Login_Label_Error.Text = "";
            Login_Label_Status.Text = "Connecting...";
            Login_Button_Connect.Enabled = false;

            username = Login_TextBox_Username.Text.Trim();
            string password = Login_TextBox_Password.Text;

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                Login_Label_Error.Text = "Username and password are required.";
                Login_Label_Status.Text = "";
                Login_Button_Connect.Enabled = true;
                return;
            }

            SendLoginRequest(username, password);
            Login_Button_Connect.Enabled = true;
            Login_Label_Status.Text = "";
        }

        private void SendLoginRequest(string username, string password)
        {
            net.SendEncryptedStringToServer(
                "LOGIN_REQUEST" + Protocol.Delimiters.Program +
                username + Protocol.Delimiters.Program +
                password);

            string status = net.ReceiveDecryptedMessageToString();
            if (status == "LOGIN_SUCCESS")
            {
                Mainform main = new Mainform(net, username);
                main.FormClosed += (s, e) => Application.Exit();
                Hide();
                main.Show();
            }
            else
            {
                Login_Label_Error.Text = "Username or password is incorrect.";
                Login_Button_Connect.Enabled = true;
                Login_Label_Status.Text = "";
            }
        }

        private void Login_Button_Register_Click(object sender, EventArgs e)
        {
            OpenRegister();
        }

        private void OpenRegister()
        {
            RegisterForm reg = new RegisterForm(net);
            reg.Owner = this;
            Hide();
            reg.Show();
        }
    }
}
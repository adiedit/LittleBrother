using Crypto;
using Network;
using Serialize_Protobuf_Management;
using System.Net.Sockets;
using System.Text;

namespace ServerGUIManagement
{
    public partial class Form1 : Form
    {
        private static string betweenStrings(string text, string start, string end)
        {
            int p1 = text.IndexOf(start) + start.Length;
            int p2 = text.IndexOf(end, p1);

            if (end == "") return (text.Substring(p1));
            else return text.Substring(p1, p2 - p1);
        }

        Socket socket = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
        ClientRSA clientRSA = new ClientRSA();
        MessageFormating MF = new MessageFormating();
        private Net net;
        public Form1()
        {
            Thread.Sleep(5000);
            socket.Connect("localhost", Protocol.Settings.NetworkSettings.AdministrationPort);
            clientRSA.SetPublicKeyFromFile("ObtainedKey\\server_public_key.pem");
            InitializeComponent();
        }

        private void Button_SessonID_Click(object sender, EventArgs e)
        {
            try
            {
                string SessionID = TextBox_SessionID.Text;
                TextBox_SessionID.Enabled = false;
                Button_SessonID.Enabled = false;
                socket.Send(clientRSA.EncryptData(Encoding.UTF8.GetBytes(MF.ConvertToServerReadableMessage(SessionID))));
                socket.ReceiveTimeout = 5000;
                byte[] response = new byte[1024];
                int size = socket.Receive(response);
                if (size > 0)
                {
                    SymmetricKey skey = new SymmetricKey(Encoding.UTF8.GetBytes(SessionID));
                    net = new Net(socket, skey);
                    string decryptedResponse = Encoding.UTF8.GetString(skey.Decrypt(response.Take(size).ToArray()));
                    if (decryptedResponse == "Session ID accepted")
                    {
                        SessionID_errorText.Text = "Session ID accepted. You can now manage the server.";
                        GetIntoLoginScreen();
                    }
                    else
                    {
                        SessionID_errorText.Text = "Session ID rejected. Please try again.";
                        TextBox_SessionID.Enabled = true;
                        Button_SessonID.Enabled = true;
                    }
                }
                else
                {
                    TextBox_SessionID.Enabled = true;
                    Button_SessonID.Enabled = true;
                }
            }
            catch
            {
                SessionID_GroupBox.Enabled = false;
                SessionID_errorText.Text = "Failed to send Session ID. Please try again.";
            }
        }

        public void GetIntoLoginScreen()
        {
            SessionID_GroupBox.Visible = false;
            GroupBox_ManagerLogin.Visible = true;
        }
        public void GetIntoAdminPanel()
        {
            GroupBox_ManagerLogin.Visible = false;
            AdminMainPage_GroupBox.Visible = true;
        }

        public void SetUpAdminPanel()
        {
            net.SendEncryptedStringToServer($"GIVE_STARTUP_INFO");
            string startupInfo = net.ReceiveDecryptedMessageToString(Protocol.Settings.NetworkSettings.MaxChunkSize);
            string[] spliter = startupInfo.Split("\n");
            foreach (string line in spliter)
            {
                if (!string.IsNullOrEmpty(line))
                {
                    AdminMainPage_AllUsers_ListBox.Items.Add(line);
                }
            }
            AdminMainPage_AllUsers_ListBox.DoubleClick += (sender, e) =>
            {
                ListBox list = (ListBox)sender;
                if (list.SelectedItem != null)
                {
                    string ID = betweenStrings(list.SelectedItem.ToString(), "ID: ", ",");
                    net.SendEncryptedStringToServer($"GIVE_BASIC_USER_INFO{Protocol.Delimiters.Program}{ID}");
                    string basicInfoLen = net.ReceiveDecryptedMessageToString();
                    byte[] received = net.ReceiveDecryptedMessageToBytes(int.Parse(basicInfoLen));
                    SetUpBasicUserInfoPanel(new BasicInfoo(received));
                }
            };
        }
        private void SetUpBasicUserInfoPanel(BasicInfoo info)
        {
            BasicUserInfo_Label_Username.Text = info.GetUsername();
            BasicUserInfo_Label_FirstName.Text = info.GetFirstName();
            BasicUserInfo_Label_LastName.Text = info.GetLastName();
            BasicUserInfo_Label_CreatedTime.Text = info.GetTimestamp().ToLocalTime().ToLongTimeString();
            BasicUserInfo_RichText.Text = info.GetDescription();
            BasicUserInfo_ListBox.Items.Clear();
            foreach (string ComputerID in info.GetConnectedComputers())
            {
                if (!string.IsNullOrEmpty(ComputerID))
                {
                    BasicUserInfo_ListBox.Items.Add(ComputerID);
                }
            }
            BasicUserInfo_GroupBox.Visible = true;
        }
        private void LoginManager_Button_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(ManagerLogin_Username_TextBox.Text) && !string.IsNullOrEmpty(LoginManager_Password_TextBox.Text))
            {
                if (LoginManager_Password_TextBox.Text.Length >= 6)
                {
                    LoginManager_Button.Enabled = false;
                    string username = ManagerLogin_Username_TextBox.Text;
                    string password = LoginManager_Password_TextBox.Text;
                    ManagerLogin_Username_TextBox.Text = "";
                    LoginManager_Password_TextBox.Text = "";

                    net.SendEncryptedStringToServer($"LOGIN" + Protocol.Delimiters.Program + username + Protocol.Delimiters.Program + password);
                    string response = net.ReceiveDecryptedMessageToString();
                    if (response == "LOGIN_SUCCESS")
                    {
                        LoginManager_Error_Label.Text = "Login successful. You can now manage the server.";
                        // Proceed to the next step in your application
                        SetUpAdminPanel();

                        GetIntoAdminPanel();
                    }
                    else
                    {
                        LoginManager_Error_Label.Text = "Login failed. Please check your username and password, try again.";
                        LoginManager_Button.Enabled = true;
                    }
                }
                else
                {
                    LoginManager_Error_Label.Text = "The Password is too short";
                }
            }
            else
            {
                LoginManager_Error_Label.Text = "One of the feilds is empty";
            }
        }
        private void ClearBasicUserInfoPanel() {
            BasicUserInfo_Label_Username.Text = "";
            BasicUserInfo_Label_FirstName.Text = "";
            BasicUserInfo_Label_LastName.Text = "";
            BasicUserInfo_Label_CreatedTime.Text = "";
            BasicUserInfo_RichText.Text = "";
            BasicUserInfo_ListBox.Items.Clear();
            BasicUserInfo_GroupBox.Visible = false;
        }
        private void BasicUserInfo_Button_BackToMainPage_Click(object sender, EventArgs e)
        {
            ClearBasicUserInfoPanel();
            SetUpAdminPanel();
            GetIntoAdminPanel();
        }
    }
}

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Installer
{
    public partial class Form1 : Form
    {
        Socket sock;

        public Form1()
        {
            InitializeComponent();
        }

        private void YesOrNo_Button_yes_Click(object sender, EventArgs e)
        {
            YesOrNo_GroupBox.Visible = false;
            AuthToken_GroupBox.Visible = true;
            sock = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);

            try
            {
                sock.Connect("localhost", 5999);
            }
            catch (SocketException ex)
            {
                MessageBox.Show("Could not connect to the server. Please make sure the server is running and try again.\n\nError details: " + ex.Message, "Connection Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.Close();
            }
        }

        private void YesOrNo_Button_No_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void AuthToken_Button_Auth_Click(object sender, EventArgs e)
        {
            sock.Send(Encoding.UTF8.GetBytes(AuthToken_TextBox_input.Text));
            
            byte[] buffer = new byte[1024];
            int received = sock.Receive(buffer,0,buffer.Length,0);
            Array.Resize(ref buffer, received);

            string answer = Encoding.Default.GetString(buffer);
            AuthToken_Label_ErrText.Text = answer;

            if (answer == "Correct!")
            {
                buffer = new byte[1024];
                received = sock.Receive(buffer, 0, buffer.Length, 0);
                Array.Resize(ref buffer, received);
                string NameOfFile = Encoding.Default.GetString(buffer);

                buffer = new byte[1024];
                received = sock.Receive(buffer, 0, buffer.Length, 0);
                Array.Resize(ref buffer, received);
                string url = Encoding.Default.GetString(buffer);
                string destinationPath = @"C:\Program Files\LittleBrotherCorp";
                using (var client = new WebClient())
                {
                    Directory.CreateDirectory(destinationPath);
                    client.DownloadFile(url, destinationPath+"\\"+NameOfFile);
                }
                AuthToken_Label_ErrText.Text = "Download complete!";
                AuthToken_Button_Auth.Enabled = false;
                sock.Close();
            }
            else { 
                AuthToken_Label_ErrText.Text = "Invalid token, please try again.";
            }
            // sending the token to the server for verification
        }
    }
}

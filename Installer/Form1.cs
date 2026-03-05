using Network;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Management;
using System.Net.Sockets;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
namespace Installer
{
    public partial class Form1 : Form
    {
        private Net net;
        public Form1()
        {

            Socket socket = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
            try
            {
                Thread.Sleep(2000);
                socket.Connect("localhost", 8989);
                net = new Net(socket, ClientRSA.GetSymmetricKeyFromServer(socket));
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to connect to server: {ex.Message}");
                Environment.Exit(1);
            }
            InitializeComponent();
        }

        private void InstallerConnectionCode_Button_Confirm_Click(object sender, EventArgs e)
        {
            net.SendEncryptedStringToServer("CONFIRM_CONNECTION_FOR_INSTALLER" + Protocol.Delimiters.Program + InstallerConnectionCode_TextBox_ConnectionCode.Text);
            string response = net.ReceiveDecryptedMessageToString();
            Thread.Sleep(2000);
            if (response == "CONFIRM_CONNECTION")
            {
                SwitchToUserConfirmation();
            }
            else
            {
                MessageBox.Show("Invalid connection code. Please try again.");
            }
        }
        private void SwitchToUserConfirmation()
        {
            UserConfirmation_GroupBox.Visible = true;
        }

        private void UserConfirmation_Button_Back_Click(object sender, EventArgs e)
        {
            net.SendEncryptedStringToServer("DECLINE_CONNECTION_FOR_INSTALLER");
            UserConfirmation_GroupBox.Visible = false;
        }

        private void UserConfirmation_Button_Connect_Click(object sender, EventArgs e)
        {
            net.SendEncryptedStringToServer("CONFIRM_SPECIAL_ID_FOR_INSTALLER" + Protocol.Delimiters.Program + UserConfirmation_TextBox_UserConfirmation.Text);
            string response = net.ReceiveDecryptedMessageToString();
            if (response == "CONFIRM_SPECIAL_ID")
            {
                net.SendEncryptedStringToServer("CONNECT_COMPUTER_ID_TO_SPECIAL" + Protocol.Delimiters.Program + getCpuID());
                if (net.ReceiveDecryptedMessageToString() == "CONFIRM_CONNECTION")
                {
                    net.ReceiveDecryptedMessageToString();
                    NetworkFunctions.DownloadUpdate(net, Path.Combine(Directory.GetCurrentDirectory()));
                    System.IO.File.Move("AutoUpdate.exe", "Agent.exe");
                    Process.Start("Agent.exe", "");
                    Environment.Exit(0);
                }
                else { 
                    MessageBox.Show("Failed to connect computer ID to special ID. Please try again.");
                    Environment.Exit(1);
                }
            }
            else
            {
                MessageBox.Show("Failed to connect computer ID to special ID. Please try again.");
                Environment.Exit(1);
            }
        }
        private static string getCpuID()
        {
            ManagementClass management = new ManagementClass("win32_processor");
            ManagementObjectCollection managementObjectCollection = management.GetInstances();

            foreach (var managementObject in managementObjectCollection)
            {
                var cpuid = managementObject.Properties["processorID"].Value.ToString();
                return cpuid;
            }

            return "";
        }
    }
}

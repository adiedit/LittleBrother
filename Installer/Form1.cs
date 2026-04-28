using Network;
using System;
using System.Diagnostics;
using System.IO;
using System.Net.Sockets;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Installer
{
    public partial class Form1 : Form
    {
        private Net? _net;

        public Form1()
        {
            InitializeComponent();
            InitStatusBar();

            // Disable inputs until connected
            InstallerConnectionCode_TextBox_ConnectionCode.Enabled = false;
            InstallerConnectionCode_Button_Confirm.Enabled = false;

            SetStatus("Connecting to server", StatusKind.Connecting);

            // Connect entirely off the UI thread so the form paints immediately
            Task.Run(() =>
            {
                try
                {
                    Thread.Sleep(2000);
                    var socket = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
                    socket.Connect("192.168.50.45", 8989);
                    var key = ClientRSA.GetSymmetricKeyFromServer(socket);

                    UI(() =>
                    {
                        _net = new Net(socket, key);
                        InstallerConnectionCode_TextBox_ConnectionCode.Enabled = true;
                        InstallerConnectionCode_Button_Confirm.Enabled = true;
                        SetStatus("Connected — enter your connection code to continue.", StatusKind.Success);
                    });
                }
                catch (Exception ex)
                {
                    UI(() =>
                    {
                        SetStatus($"Failed to connect: {ex.Message}", StatusKind.Error);
                        Thread.Sleep(1800);
                        MessageBox.Show($"Failed to connect to server: {ex.Message}");
                        Environment.Exit(1);
                    });
                }
            });
        }

        // ══════════════════════════════════════════════════════════════════════
        // STEP 1 — Connection code
        // ══════════════════════════════════════════════════════════════════════
        private void InstallerConnectionCode_Button_Confirm_Click(object sender, EventArgs e)
        {
            string code = InstallerConnectionCode_TextBox_ConnectionCode.Text.Trim();
            if (string.IsNullOrWhiteSpace(code)) return;

            InstallerConnectionCode_Button_Confirm.Enabled = false;
            InstallerConnectionCode_TextBox_ConnectionCode.Enabled = false;
            SetStatus("Verifying connection code", StatusKind.Connecting);

            Task.Run(() =>
            {
                try
                {
                    _net!.SendEncryptedStringToServer(
                        "CONFIRM_CONNECTION_FOR_INSTALLER" +
                        Protocol.Delimiters.Program + code);

                    string response = _net.ReceiveDecryptedMessageToString();
                    Thread.Sleep(2000);

                    if (response == "CONFIRM_CONNECTION")
                    {
                        UI(() =>
                        {
                            SetStatus("Code accepted — enter your Special User ID.", StatusKind.Success);
                            SwitchToUserConfirmation();
                        });
                    }
                    else
                    {
                        UI(() =>
                        {
                            SetStatus("Invalid connection code — please try again.", StatusKind.Error);
                            InstallerConnectionCode_Button_Confirm.Enabled = true;
                            InstallerConnectionCode_TextBox_ConnectionCode.Enabled = true;
                        });
                    }
                }
                catch (Exception ex)
                {
                    UI(() =>
                    {
                        SetStatus($"Error: {ex.Message}", StatusKind.Error);
                        InstallerConnectionCode_Button_Confirm.Enabled = true;
                        InstallerConnectionCode_TextBox_ConnectionCode.Enabled = true;
                    });
                }
            });
        }

        private void SwitchToUserConfirmation()
        {
            UserConfirmation_GroupBox.Visible = true;
        }

        // ══════════════════════════════════════════════════════════════════════
        // STEP 2 — User confirmation
        // ══════════════════════════════════════════════════════════════════════
        private void UserConfirmation_Button_Back_Click(object sender, EventArgs e)
        {
            Task.Run(() => _net!.SendEncryptedStringToServer("DECLINE_CONNECTION_FOR_INSTALLER"));
            UserConfirmation_GroupBox.Visible = false;
            SetStatus("Cancelled — enter your connection code to continue.");
        }

        private void UserConfirmation_Button_Connect_Click(object sender, EventArgs e)
        {
            string userId = UserConfirmation_TextBox_UserConfirmation.Text.Trim();
            if (string.IsNullOrWhiteSpace(userId)) return;

            UserConfirmation_Button_Connect.Enabled = false;
            UserConfirmation_Button_Back.Enabled = false;
            SetStatus("Authenticating user", StatusKind.Connecting);

            Task.Run(() =>
            {
                try
                {
                    // ── Verify special ID ─────────────────────────────────────
                    _net!.SendEncryptedStringToServer(
                        "CONFIRM_SPECIAL_ID_FOR_INSTALLER" +
                        Protocol.Delimiters.Program + userId);

                    if (_net.ReceiveDecryptedMessageToString() != "CONFIRM_SPECIAL_ID")
                    {
                        UI(() =>
                        {
                            SetStatus("User ID not recognised — please try again.", StatusKind.Error);
                            UserConfirmation_Button_Connect.Enabled = true;
                            UserConfirmation_Button_Back.Enabled = true;
                            MessageBox.Show("Failed to connect computer ID to special ID. Please try again.");
                        });
                        return;
                    }

                    // ── Link CPU ID ───────────────────────────────────────────
                    UI(() => SetStatus("Linking computer ID", StatusKind.Connecting));

                    _net.SendEncryptedStringToServer(
                        "CONNECT_COMPUTER_ID_TO_SPECIAL" +
                        Protocol.Delimiters.Program +
                        SystemLibrary.SystemFunctions.getCpuID());

                    if (_net.ReceiveDecryptedMessageToString() != "CONFIRM_CONNECTION")
                    {
                        UI(() =>
                        {
                            SetStatus("Failed to link computer ID — aborting.", StatusKind.Error);
                            Thread.Sleep(1200);
                            MessageBox.Show("Failed to connect computer ID to special ID. Please try again.");
                            Environment.Exit(1);
                        });
                        return;
                    }

                    _net.ReceiveDecryptedMessageToString(); // consume ready signal

                    // ── Download ──────────────────────────────────────────────
                    UI(() => SetStatus("Downloading agent", StatusKind.Connecting));

                    string dest = @"C:\Program Files\LittleBrotherCorp";
                    Directory.CreateDirectory(dest);
                    NetworkFunctions.DownloadUpdate(_net, dest);

                    // ── Install ───────────────────────────────────────────────
                    UI(() => SetStatus("Installing agent", StatusKind.Connecting));

                    File.Move(dest + "\\AutoUpdate.exe", dest + "\\Agent.exe");
                    SystemLibrary.SystemFunctions.SetBasicPersistance(dest, "Agent.exe");

                    // ── Launch ────────────────────────────────────────────────
                    UI(() => SetStatus("Installation complete — launching agent.", StatusKind.Success));
                    Thread.Sleep(900);

                    Process.Start(dest + "\\Agent.exe", "");
                    Environment.Exit(0);
                }
                catch (Exception ex)
                {
                    UI(() =>
                    {
                        SetStatus($"Error during installation: {ex.Message}", StatusKind.Error);
                        UserConfirmation_Button_Connect.Enabled = true;
                        UserConfirmation_Button_Back.Enabled = true;
                    });
                }
            });
        }

        // ══════════════════════════════════════════════════════════════════════
        // HELPERS
        // ══════════════════════════════════════════════════════════════════════

        // Marshal any action back to the UI thread safely
        private void UI(Action a)
        {
            if (InvokeRequired) Invoke(a);
            else a();
        }
    }
}
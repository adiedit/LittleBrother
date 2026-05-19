using ServerConfig;
using Network;
using System;
using System.IO;
using System.Net.Sockets;
using System.Threading;
using System.Windows.Forms;

namespace Client
{
    internal static class Program
    {
        [STAThread]
        static void Main(string[] args)
        {
            ApplicationConfiguration.Initialize();

            if (args.Length >= 2 &&
                args[0] == Protocol.FunctionalMessages.ClientUpdate.ReplaceOldArgument)
            {
                DeleteOldExeInBackground(args[1]);
            }

            Net net = ConnectToServer();
            if (net == null) return;

            try
            {
                net.SendEncryptedStringToServer(
                    Protocol.FunctionalMessages.ClientVersionHello.Message);

                string versionStatus = net.ReceiveDecryptedMessageToString();

                if (versionStatus == Protocol.FunctionalMessages.VersionCheck.Outdated)
                {
                    Application.Run(new Outdatedform(net));
                }
                else
                {
                    Application.Run(new Form1(net));
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to start client:\n{ex.Message}",
                    "Startup Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private static void DeleteOldExeInBackground(string oldExeName)
        {
            string oldExePath = Path.Combine(AppContext.BaseDirectory, oldExeName);

            Thread t = new Thread(() =>
            {
                Thread.Sleep(3000);
                try
                {
                    if (File.Exists(oldExePath))
                        File.Delete(oldExePath);
                }
                catch { }
            });
            t.IsBackground = true;
            t.Start();
        }

        public static Net ConnectToServer()
        {
            for (int attempt = 1; attempt <= 3; attempt++)
            {
                try
                {
                    var socket = new Socket(AddressFamily.InterNetwork,
                                            SocketType.Stream, ProtocolType.Tcp);
                    socket.Connect(AppConfig.ServerHost, Protocol.Settings.NetworkSettings.ClientPort);
                    byte[] key = ClientRSA.GetSymmetricKeyFromServer(socket);
                    if (key == null)
                    {
                        socket.Close();
                        if (attempt < 3) { Thread.Sleep(1000); continue; }
                        MessageBox.Show("RSA handshake failed. Is the server running?",
                            "Connection Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return null;
                    }
                    return new Net(socket, key);
                }
                catch (Exception ex)
                {
                    if (attempt < 3) { Thread.Sleep(1000); continue; }
                    MessageBox.Show($"Failed to connect to server:\n{ex.Message}",
                        "Connection Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return null;
                }
            }
            return null;
        }
    }
}
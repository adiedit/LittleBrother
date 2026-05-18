using Network;
using System;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Client
{
    public partial class Outdatedform : Form
    {
        private static readonly Color BgDeep = Color.FromArgb(12, 12, 22);
        private static readonly Color BgCard = Color.FromArgb(22, 22, 38);
        private static readonly Color BgCardHov = Color.FromArgb(28, 28, 48);
        private static readonly Color Indigo = Color.FromArgb(99, 102, 241);
        private static readonly Color IndigoHov = Color.FromArgb(79, 82, 221);
        private static readonly Color Danger = Color.FromArgb(239, 68, 68);
        private static readonly Color TextPrim = Color.FromArgb(226, 232, 240);
        private static readonly Color TextMuted = Color.FromArgb(100, 116, 139);
        private static readonly Color Amber = Color.FromArgb(251, 191, 36);

        private readonly Net _net;

        private Button _btnUpdate;
        private Button _btnQuit;
        private Label _lblStatus;
        private Panel _progressBar;
        private Panel _progressTrack;

        public Outdatedform(Net net)
        {
            _net = net;
            BuildUI();
        }

        private void BuildUI()
        {
            Text = "LittleBrother — Update Required";
            Size = new Size(480, 400);
            MinimumSize = new Size(480, 400);
            MaximumSize = new Size(480, 400);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = BgDeep;

            var card = new Panel { Size = new Size(400, 310), BackColor = BgCard };
            card.Location = new Point(
                (ClientSize.Width - card.Width) / 2,
                (ClientSize.Height - card.Height) / 2 - 10);
            Controls.Add(card);

            card.Controls.Add(new Panel
            {
                BackColor = Indigo,
                Location = new Point(0, 0),
                Size = new Size(card.Width, 4),
            });

            card.Controls.Add(new Label
            {
                Text = "⚠",
                Font = new Font("Segoe UI", 26F),
                ForeColor = Amber,
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleCenter,
                Location = new Point(0, 22),
                Size = new Size(card.Width, 50),
                BackColor = Color.Transparent,
            });

            card.Controls.Add(new Label
            {
                Text = "Update Required",
                Font = new Font("Segoe UI", 14F, FontStyle.Bold),
                ForeColor = TextPrim,
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleCenter,
                Location = new Point(0, 78),
                Size = new Size(card.Width, 28),
                BackColor = Color.Transparent,
            });

            card.Controls.Add(new Label
            {
                Text = "Your client version is outdated.\n" +
                            "Update to the latest version to continue.",
                Font = new Font("Segoe UI", 9.5F),
                ForeColor = TextMuted,
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleCenter,
                Location = new Point(20, 116),
                Size = new Size(card.Width - 40, 46),
                BackColor = Color.Transparent,
            });

            card.Controls.Add(new Panel
            {
                BackColor = Color.FromArgb(38, 38, 60),
                Location = new Point(24, 170),
                Size = new Size(card.Width - 48, 1),
            });

            _lblStatus = new Label
            {
                Text = "",
                Font = new Font("Segoe UI", 8.5F, FontStyle.Italic),
                ForeColor = TextMuted,
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleCenter,
                Location = new Point(20, 180),
                Size = new Size(card.Width - 40, 20),
                BackColor = Color.Transparent,
            };
            card.Controls.Add(_lblStatus);

            _progressTrack = new Panel
            {
                BackColor = Color.FromArgb(38, 38, 60),
                Location = new Point(24, 206),
                Size = new Size(card.Width - 48, 6),
                Visible = false,
            };
            card.Controls.Add(_progressTrack);

            _progressBar = new Panel
            {
                BackColor = Indigo,
                Location = new Point(0, 0),
                Size = new Size(0, 6),
            };
            _progressTrack.Controls.Add(_progressBar);

            int btnY = card.Height - 60;
            int btnW = (card.Width - 24 * 2 - 12) / 2;

            _btnUpdate = MakeButton("Update Now", Indigo, Color.White, new Point(24, btnY), btnW);
            _btnQuit = MakeButton("Quit", BgCard, Danger, new Point(24 + btnW + 12, btnY), btnW);

            _btnUpdate.FlatAppearance.BorderColor = Indigo;
            _btnQuit.FlatAppearance.BorderColor = Danger;

            _btnUpdate.Click += OnUpdateClick;
            _btnQuit.Click += OnQuitClick;

            card.Controls.Add(_btnUpdate);
            card.Controls.Add(_btnQuit);
        }

        private static Button MakeButton(string text, Color bg, Color fg, Point loc, int width)
            => new Button
            {
                Text = text,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                BackColor = bg,
                ForeColor = fg,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand,
                Location = loc,
                Size = new Size(width, 38),
                UseVisualStyleBackColor = false,
            };

        private void OnQuitClick(object sender, EventArgs e)
        {
            try { _net.SendEncryptedStringToServer("DISCONNECT"); } catch { }
            Application.Exit();
        }

        private void OnUpdateClick(object sender, EventArgs e)
        {
            _btnUpdate.Enabled = false;
            _btnQuit.Enabled = false;
            _btnUpdate.Text = "Downloading…";
            SetStatus("Requesting update from server…");
            Task.Run(DownloadAndApplyUpdate);
        }

        private void DownloadAndApplyUpdate()
        {
            try
            {
                _net.SendEncryptedStringToServer(
                    Protocol.FunctionalMessages.ClientUpdate.CheckForUpdate);

                string response = _net.ReceiveDecryptedMessageToString();
                string[] parts = response.Split(Protocol.Delimiters.Program);

                if (parts[0] == Protocol.FunctionalMessages.ClientUpdate.NoUpdate)
                {
                    UI(() => { SetStatus("No update file found on server."); ResetButtons(); });
                    return;
                }

                if (parts[0] != Protocol.FunctionalMessages.ClientUpdate.UpdateAvailable)
                {
                    UI(() => { SetStatus($"Unexpected server response: {parts[0]}"); ResetButtons(); });
                    return;
                }

                string newExeName = parts[1]; // e.g. "ClientV1.1.exe"

                UI(() => { _progressTrack.Visible = true; SetStatus("Downloading update…"); });

                byte[] binary = _net.ReceiveHeavyDecryptedMessageToBytes();

                if (binary == null || binary.Length == 0)
                {
                    UI(() => { SetStatus("Download failed: server sent an empty file."); ResetButtons(); });
                    return;
                }

                UI(() => _progressBar.Width = _progressTrack.Width);
                Thread.Sleep(300);

                string exeDir = AppContext.BaseDirectory;
                string newPath = Path.Combine(exeDir, newExeName);

                File.WriteAllBytes(newPath, binary);

                UI(() => SetStatus("Applying update — restarting…"));
                Thread.Sleep(600);

                string myExeName = Path.GetFileName(
                    Environment.ProcessPath
                    ?? Process.GetCurrentProcess().MainModule!.FileName);

                try { _net.SendEncryptedStringToServer("DISCONNECT"); } catch { }

                Process.Start(new ProcessStartInfo
                {
                    FileName = newPath,
                    Arguments = $"{Protocol.FunctionalMessages.ClientUpdate.ReplaceOldArgument} {myExeName}",
                    UseShellExecute = true,
                });

                UI(() => Application.Exit());
            }
            catch (Exception ex)
            {
                UI(() => { SetStatus($"Update failed: {ex.Message}"); ResetButtons(); });
            }
        }

        private void SetStatus(string text) => _lblStatus.Text = text;

        private void ResetButtons()
        {
            _btnUpdate.Text = "Update Now";
            _btnUpdate.Enabled = true;
            _btnQuit.Enabled = true;
        }

        private void UI(Action action)
        {
            if (InvokeRequired) Invoke(action);
            else action();
        }
    }
}
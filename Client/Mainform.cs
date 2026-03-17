using Network;
using Serialize_Protobuf_Management;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace Client
{
    public partial class Mainform : Form
    {
        public Net net;
        private string username = "";

        // ── Card layout constants ─────────────────────────────────────────────
        private const int CardW = 300;
        private const int CardH = 240; // increased from 200 to avoid button overlap
        private const int CardGapX = 16;
        private const int CardGapY = 16;
        private const int CardsPerRow = 3;

        // ── Cached list for filter/re-render ─────────────────────────────────
        private List<AgentSingleListInfoo> _allAgents = new();

        public Mainform(Net net, string username)
        {
            InitializeComponent();
            this.net = net;
            this.username = username;

            bool gotList = false;
            for (int i = 0; i < 3; i++)
            {
                try
                {
                    AgentListInfoo listInfo = new AgentListInfoo(net.ReceiveHeavyDecryptedMessageToBytes());
                    net.SendEncryptedStringToServer("GOT_AGENT_LIST");
                    gotList = true;
                    Main_Label_Username_Value.Text = username;
                    string clientId = net.ReceiveDecryptedMessageToString();
                    Main_Label_Status_Value.Text = clientId;
                    SetUpAgentList(listInfo);
                    break;
                }
                catch
                {
                    net.SendEncryptedStringToServer("ERR_GET_AGENT_LIST");
                }
            }

            if (!gotList)
            {
                MessageBox.Show("Failed to receive agent list from server.");
                Environment.Exit(1);
            }
        }

        // ─────────────────────────────────────────────────────────────────────
        // SetUpAgentList
        // ─────────────────────────────────────────────────────────────────────
        private void SetUpAgentList(AgentListInfoo list)
        {
            _allAgents = new List<AgentSingleListInfoo>(list.GetList());
            ApplyFilter();
        }

        // ─────────────────────────────────────────────────────────────────────
        // ApplyFilter
        // ─────────────────────────────────────────────────────────────────────
        private void ApplyFilter()
        {
            string query = Main_TextBox_Search.Text.Trim().ToLowerInvariant();
            bool onlineOnly = Main_CheckBox_OnlineOnly.Checked;

            var filtered = new List<AgentSingleListInfoo>();
            foreach (AgentSingleListInfoo agent in _allAgents)
            {
                if (onlineOnly && !agent.IsOnline()) continue;

                if (!string.IsNullOrEmpty(query))
                {
                    bool match =
                        agent.GetComputerID().ToLowerInvariant().Contains(query) ||
                        agent.GetClientID().ToLowerInvariant().Contains(query) ||
                        agent.GetVersion().ToLowerInvariant().Contains(query) ||
                        agent.GetName().ToLowerInvariant().Contains(query);
                    if (!match) continue;
                }
                filtered.Add(agent);
            }

            RenderCards(filtered);

            int online = 0;
            foreach (var a in _allAgents) if (a.IsOnline()) online++;
            Main_Label_Content_Subtitle.Text =
                $"Showing {filtered.Count} of {_allAgents.Count} agents — {online} online";
        }

        // ─────────────────────────────────────────────────────────────────────
        // RenderCards
        // ─────────────────────────────────────────────────────────────────────
        private void RenderCards(List<AgentSingleListInfoo> agents)
        {
            Main_Panel_CardScroll.SuspendLayout();
            Main_Panel_CardScroll.Controls.Clear();

            for (int i = 0; i < agents.Count; i++)
            {
                int col = i % CardsPerRow;
                int row = i / CardsPerRow;
                int x = col * (CardW + CardGapX);
                int y = row * (CardH + CardGapY);

                Panel card = BuildCard(agents[i]);
                card.Location = new Point(x, y);
                Main_Panel_CardScroll.Controls.Add(card);
            }

            int totalRows = (agents.Count + CardsPerRow - 1) / CardsPerRow;
            Main_Panel_CardScroll.AutoScrollMinSize =
                new Size(0, totalRows * (CardH + CardGapY) + CardGapY);

            Main_Panel_CardScroll.ResumeLayout();
        }

        // ─────────────────────────────────────────────────────────────────────
        // BuildCard
        // Layout (CardH = 240):
        //   y=8   title
        //   y=28  computer ID sub-label (if hasName)
        //   y=44  status / support badge
        //   y=64  divider
        //   y=74  Version row
        //   y=96  problem description (needSupport only, height 36, ends y=132)
        //   y=152 row 1 buttons  (CardH - 88)
        //   y=182 Disconnect Agent (CardH - 58) — 14px gap between rows
        // ─────────────────────────────────────────────────────────────────────
        private Panel BuildCard(AgentSingleListInfoo agent)
        {
            bool online = agent.IsOnline();
            bool needSupport = agent.IsRequireSupport();
            bool hasName = !string.IsNullOrWhiteSpace(agent.GetName());
            Color statusColor = online
                ? Color.FromArgb(34, 197, 94)
                : Color.FromArgb(239, 68, 68);
            Color borderColor = needSupport
                ? Color.FromArgb(251, 113, 133)
                : online
                    ? Color.FromArgb(99, 102, 241)
                    : Color.FromArgb(55, 55, 85);

            // Outer border shell
            Panel border = new Panel();
            border.Size = new Size(CardW + 2, CardH + 2);
            border.BackColor = borderColor;

            // Inner card surface
            Panel card = new Panel();
            card.Size = new Size(CardW, CardH);
            card.Location = new Point(1, 1);
            card.BackColor = Color.FromArgb(28, 28, 45);
            border.Controls.Add(card);

            // Status dot
            Panel dot = new Panel();
            dot.Size = new Size(10, 10);
            dot.Location = new Point(14, 17);
            dot.BackColor = statusColor;
            card.Controls.Add(dot);

            // Title: name if set, otherwise computer ID
            Label lblTitle = new Label();
            lblTitle.AutoSize = false;
            lblTitle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(226, 232, 240);
            lblTitle.Location = new Point(30, 8);
            lblTitle.Size = new Size(CardW - 44, 22);
            lblTitle.Text = hasName ? agent.GetName() : agent.GetComputerID();
            card.Controls.Add(lblTitle);

            // Computer ID sub-label (only when name is the title)
            if (hasName)
            {
                Label lblComputerId = new Label();
                lblComputerId.AutoSize = false;
                lblComputerId.Font = new Font("Segoe UI", 7.5F);
                lblComputerId.ForeColor = Color.FromArgb(100, 116, 139);
                lblComputerId.Location = new Point(30, 28);
                lblComputerId.Size = new Size(CardW - 44, 14);
                lblComputerId.Text = agent.GetComputerID();
                card.Controls.Add(lblComputerId);
            }

            // Status label
            Label lblStatus = new Label();
            lblStatus.AutoSize = true;
            lblStatus.Font = new Font("Segoe UI", 8F);
            lblStatus.ForeColor = statusColor;
            lblStatus.Location = new Point(30, 44);
            lblStatus.Text = online ? "Online" : "Offline";
            card.Controls.Add(lblStatus);

            // Support badge
            if (needSupport)
            {
                Label badge = new Label();
                badge.AutoSize = false;
                badge.Font = new Font("Segoe UI", 7.5F, FontStyle.Bold);
                badge.ForeColor = Color.FromArgb(251, 113, 133);
                badge.Location = new Point(CardW - 106, 44);
                badge.Size = new Size(92, 16);
                badge.Text = "⚠ Needs Support";
                badge.TextAlign = ContentAlignment.MiddleRight;
                card.Controls.Add(badge);
            }

            // Divider
            Panel divider = new Panel();
            divider.BackColor = Color.FromArgb(38, 38, 60);
            divider.Location = new Point(14, 64);
            divider.Size = new Size(CardW - 28, 1);
            card.Controls.Add(divider);

            // Version row
            AddCardInfoRow(card, "Version", agent.GetVersion(), 74);

            // Problem description preview (needSupport only)
            if (needSupport)
            {
                string preview = agent.GetProblemDescription();
                if (string.IsNullOrWhiteSpace(preview)) preview = "No description provided.";
                if (preview.Length > 42) preview = preview[..42] + "…";

                Label lblProblem = new Label();
                lblProblem.AutoSize = false;
                lblProblem.Font = new Font("Segoe UI", 8F, FontStyle.Italic);
                lblProblem.ForeColor = Color.FromArgb(251, 113, 133);
                lblProblem.Location = new Point(14, 96);
                lblProblem.Size = new Size(CardW - 28, 36);
                lblProblem.Text = preview;
                card.Controls.Add(lblProblem);
            }

            AgentSingleListInfoo captured = agent;

            // ── Row 1: Details + Clear Support (if needed) ────────────────────
            if (needSupport)
            {
                Button btnDetails2 = new Button();
                btnDetails2.Text = "Details";
                btnDetails2.Font = new Font("Segoe UI", 8.5F);
                btnDetails2.ForeColor = Color.FromArgb(226, 232, 240);
                btnDetails2.BackColor = Color.FromArgb(38, 38, 60);
                btnDetails2.FlatStyle = FlatStyle.Flat;
                btnDetails2.FlatAppearance.BorderColor = Color.FromArgb(55, 55, 85);
                btnDetails2.Cursor = Cursors.Hand;
                btnDetails2.Location = new Point(14, CardH - 88);
                btnDetails2.Size = new Size(128, 26);
                btnDetails2.UseVisualStyleBackColor = false;
                btnDetails2.Click += (s, e) => OpenAgentDetail(captured);
                card.Controls.Add(btnDetails2);

                Button btnClear = new Button();
                btnClear.Text = "Clear Support";
                btnClear.Font = new Font("Segoe UI", 8F);
                btnClear.ForeColor = Color.FromArgb(251, 113, 133);
                btnClear.BackColor = Color.FromArgb(38, 38, 60);
                btnClear.FlatStyle = FlatStyle.Flat;
                btnClear.FlatAppearance.BorderColor = Color.FromArgb(251, 113, 133);
                btnClear.Cursor = Cursors.Hand;
                btnClear.Location = new Point(150, CardH - 88);
                btnClear.Size = new Size(136, 26);
                btnClear.UseVisualStyleBackColor = false;
                btnClear.Click += (s, e) => ClearAgentSupport(captured);
                card.Controls.Add(btnClear);
            }
            else
            {
                Button btnDetails = new Button();
                btnDetails.Text = "Details";
                btnDetails.Font = new Font("Segoe UI", 8.5F);
                btnDetails.ForeColor = Color.FromArgb(226, 232, 240);
                btnDetails.BackColor = Color.FromArgb(38, 38, 60);
                btnDetails.FlatStyle = FlatStyle.Flat;
                btnDetails.FlatAppearance.BorderColor = Color.FromArgb(55, 55, 85);
                btnDetails.Cursor = Cursors.Hand;
                btnDetails.Location = new Point(14, CardH - 88);
                btnDetails.Size = new Size(CardW - 28, 26);
                btnDetails.UseVisualStyleBackColor = false;
                btnDetails.Click += (s, e) => OpenAgentDetail(captured);
                card.Controls.Add(btnDetails);
            }

            // ── Row 2: Disconnect Agent (always shown, full width, red) ───────
            Button btnDisconnect = new Button();
            btnDisconnect.Text = "Disconnect Agent";
            btnDisconnect.Font = new Font("Segoe UI", 8F);
            btnDisconnect.ForeColor = Color.FromArgb(239, 68, 68);
            btnDisconnect.BackColor = Color.FromArgb(38, 38, 60);
            btnDisconnect.FlatStyle = FlatStyle.Flat;
            btnDisconnect.FlatAppearance.BorderColor = Color.FromArgb(239, 68, 68);
            btnDisconnect.Cursor = Cursors.Hand;
            btnDisconnect.Location = new Point(14, CardH - 56);
            btnDisconnect.Size = new Size(CardW - 28, 26);
            btnDisconnect.UseVisualStyleBackColor = false;
            btnDisconnect.Click += (s, e) => DisconnectAgent(captured);
            card.Controls.Add(btnDisconnect);

            return border;
        }

        private static void AddCardInfoRow(Panel card, string key, string value, int y)
        {
            Label lKey = new Label();
            lKey.AutoSize = true;
            lKey.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
            lKey.ForeColor = Color.FromArgb(100, 116, 139);
            lKey.Location = new Point(14, y);
            lKey.Text = key;
            card.Controls.Add(lKey);

            Label lVal = new Label();
            lVal.AutoSize = false;
            lVal.Font = new Font("Segoe UI", 8.5F);
            lVal.ForeColor = Color.FromArgb(226, 232, 240);
            lVal.Location = new Point(74, y);
            lVal.Size = new Size(CardW - 88, 16);
            lVal.Text = value;
            card.Controls.Add(lVal);
        }

        // ─────────────────────────────────────────────────────────────────────
        // Disconnect agent from user
        // ─────────────────────────────────────────────────────────────────────
        private void DisconnectAgent(AgentSingleListInfoo agent)
        {
            string displayName = string.IsNullOrWhiteSpace(agent.GetName())
                ? agent.GetComputerID()
                : agent.GetName();

            DialogResult confirm = MessageBox.Show(
                $"Disconnect \"{displayName}\" from your account?\n\nThis will remove the agent from your list.",
                "Disconnect Agent",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (confirm != DialogResult.Yes) return;

            try
            {
                net.SendEncryptedStringToServer(
                    "DISCONNECT_AGENT" + Protocol.Delimiters.Program + agent.GetComputerID());

                string response = net.ReceiveDecryptedMessageToString();

                if (response == "DISCONNECT_AGENT_OK")
                    Main_Button_Refresh_Click(this, EventArgs.Empty);
                else
                    MessageBox.Show($"Failed to disconnect agent: {response}", "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Connection error: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ─────────────────────────────────────────────────────────────────────
        // Clear support
        // ─────────────────────────────────────────────────────────────────────
        private void ClearAgentSupport(AgentSingleListInfoo agent)
        {
            string displayName = string.IsNullOrWhiteSpace(agent.GetName())
                ? agent.GetComputerID()
                : agent.GetName();

            DialogResult confirm = MessageBox.Show(
                $"Clear the support request for \"{displayName}\"?",
                "Clear Support",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirm != DialogResult.Yes) return;

            try
            {
                net.SendEncryptedStringToServer(
                    "CLEAR_SUPPORT" + Protocol.Delimiters.Program + agent.GetComputerID());

                string response = net.ReceiveDecryptedMessageToString();

                if (response == "SUPPORT_OK")
                {
                    MessageBox.Show("Support request cleared.", "Done",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    Main_Button_Refresh_Click(this, EventArgs.Empty);
                }
                else
                {
                    string error = response.StartsWith("SUPPORT_ERROR_")
                        ? response["SUPPORT_ERROR_".Length..]
                        : response;
                    MessageBox.Show($"Failed to clear support: {error}", "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Connection error: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ─────────────────────────────────────────────────────────────────────
        // Navigation
        // ─────────────────────────────────────────────────────────────────────
        private void OpenAgentDetail(AgentSingleListInfoo agent)
        {
            string displayName = string.IsNullOrWhiteSpace(agent.GetName())
                ? agent.GetComputerID()
                : agent.GetName();
            string info =
                $"Computer:  {agent.GetComputerID()}\n" +
                $"Name:      {agent.GetName()}\n" +
                $"Version:   {agent.GetVersion()}\n" +
                $"Status:    {(agent.IsOnline() ? "Online" : "Offline")}";
            MessageBox.Show(info, $"Agent — {displayName}",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void OpenInstallDialog(AgentSingleListInfoo agent)
        {
            //InstallForm dlg = new InstallForm(net, "", agent.GetComputerID(), agent.GetComputerID());
            //dlg.ShowDialog(this);
        }

        // ─────────────────────────────────────────────────────────────────────
        // Event handlers
        // ─────────────────────────────────────────────────────────────────────
        private void Main_Button_Refresh_Click(object sender, EventArgs e)
        {
            try
            {
                net.SendEncryptedStringToServer("GET_AGENT_LIST");
                AgentListInfoo listInfo = new AgentListInfoo(net.ReceiveHeavyDecryptedMessageToBytes());
                net.SendEncryptedStringToServer("GOT_AGENT_LIST");
                SetUpAgentList(listInfo);
            }
            catch (Exception ex)
            {
                Main_Label_Content_Subtitle.Text = $"Refresh failed: {ex.Message}";
            }
        }

        private void Main_Button_Search_Click(object sender, EventArgs e) => ApplyFilter();

        private void Main_CheckBox_OnlineOnly_CheckedChanged(object sender, EventArgs e) => ApplyFilter();

        private void Main_Button_AddAgent_Click(object sender, EventArgs e)
        {
            InstallForm dlg = new InstallForm(net, "", null, null);
            dlg.ShowDialog(this);
        }

        private void Main_Button_RequestSupport_Click(object sender, EventArgs e)
        {
            SupportForm dlg = new SupportForm(net, username, _allAgents,
                onSuccess: () => Main_Button_Refresh_Click(this, EventArgs.Empty));
            dlg.ShowDialog(this);
        }

        private void Main_Button_CopyClientId_Click(object sender, EventArgs e)
        {
            string id = Main_Label_Status_Value.Text;
            if (!string.IsNullOrEmpty(id) && id != "—")
            {
                Clipboard.SetText(id);
                Main_Button_CopyClientId.Text = "Copied!";
                System.Windows.Forms.Timer t = new System.Windows.Forms.Timer();
                t.Interval = 2000;
                t.Tick += (s, ev) => { Main_Button_CopyClientId.Text = "Copy Client ID"; t.Stop(); t.Dispose(); };
                t.Start();
            }
        }

        private void Main_Button_Disconnect_Click(object sender, EventArgs e)
        {
            net.SendEncryptedStringToServer("DISCONNECT");
            Application.Exit();
        }
    }
}
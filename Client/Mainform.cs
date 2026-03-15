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

        // ── Card layout constants ─────────────────────────────────────────────
        private const int CardW = 300;
        private const int CardH = 200;
        private const int CardGapX = 16;
        private const int CardGapY = 16;
        private const int CardsPerRow = 3;

        // ── Cached list for filter/re-render ─────────────────────────────────
        private List<AgentSingleListInfoo> _allAgents = new();

        public Mainform(Net net, string username)
        {
            InitializeComponent();
            this.net = net;

            bool gotList = false;
            for (int i = 0; i < 3; i++)
            {
                try
                {
                    AgentListInfoo listInfo = new AgentListInfoo(net.ReceiveHeavyDecryptedMessageToBytes());
                    net.SendEncryptedStringToServer("GOT_AGENT_LIST");
                    gotList = true;
                    Main_Label_Username_Value.Text = username;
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
        // SetUpAgentList — entry point called from constructor
        // ─────────────────────────────────────────────────────────────────────
        private void SetUpAgentList(AgentListInfoo list)
        {
            _allAgents = new List<AgentSingleListInfoo>(list.GetList());
            ApplyFilter();
        }

        // ─────────────────────────────────────────────────────────────────────
        // ApplyFilter — reads search box + online-only checkbox, then renders
        // ─────────────────────────────────────────────────────────────────────
        private void ApplyFilter()
        {
            string query = Main_TextBox_Search.Text.Trim().ToLowerInvariant();
            bool onlineOnly = Main_CheckBox_OnlineOnly.Checked;

            var filtered = new List<AgentSingleListInfoo>();
            foreach (AgentSingleListInfoo agent in _allAgents)
            {
                if (onlineOnly && !agent.IsOnline())
                    continue;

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
        // RenderCards — clears the scroll panel and lays cards out in a grid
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
        // BuildCard — creates one agent card panel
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
                ? Color.FromArgb(251, 113, 133)   // pink  = needs support
                : online
                    ? Color.FromArgb(99, 102, 241) // indigo = online
                    : Color.FromArgb(55, 55, 85);  // muted  = offline

            // ── Outer border shell ────────────────────────────────────────────
            Panel border = new Panel();
            border.Size = new Size(CardW + 2, CardH + 2);
            border.BackColor = borderColor;

            // ── Inner card surface ────────────────────────────────────────────
            Panel card = new Panel();
            card.Size = new Size(CardW, CardH);
            card.Location = new Point(1, 1);
            card.BackColor = Color.FromArgb(28, 28, 45);
            border.Controls.Add(card);

            // ── Status dot ────────────────────────────────────────────────────
            Panel dot = new Panel();
            dot.Size = new Size(10, 10);
            dot.Location = new Point(14, 17);
            dot.BackColor = statusColor;
            card.Controls.Add(dot);

            // ── Title: name if set, otherwise computer ID ─────────────────────
            Label lblTitle = new Label();
            lblTitle.AutoSize = false;
            lblTitle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(226, 232, 240);
            lblTitle.Location = new Point(30, 8);
            lblTitle.Size = new Size(CardW - 44, 22);
            lblTitle.Text = hasName ? agent.GetName() : agent.GetComputerID();
            card.Controls.Add(lblTitle);

            // ── Computer ID sub-label (only when name is the title) ───────────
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

            // ── Status label ──────────────────────────────────────────────────
            Label lblStatus = new Label();
            lblStatus.AutoSize = true;
            lblStatus.Font = new Font("Segoe UI", 8F);
            lblStatus.ForeColor = statusColor;
            lblStatus.Location = new Point(30, 44);
            lblStatus.Text = online ? "Online" : "Offline";
            card.Controls.Add(lblStatus);

            // ── Support badge (if needed) ─────────────────────────────────────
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

            // ── Divider ───────────────────────────────────────────────────────
            Panel divider = new Panel();
            divider.BackColor = Color.FromArgb(38, 38, 60);
            divider.Location = new Point(14, 64);
            divider.Size = new Size(CardW - 28, 1);
            card.Controls.Add(divider);

            // ── Info rows ─────────────────────────────────────────────────────
            AddCardInfoRow(card, "Version", agent.GetVersion(), 96);

            // Problem description preview
            if (needSupport)
            {
                string preview = "Testing" /*agent.GetProblemDescription()*/;
                if (preview.Length > 42) preview = preview[..42] + "…";

                Label lblProblem = new Label();
                lblProblem.AutoSize = false;
                lblProblem.Font = new Font("Segoe UI", 8F, FontStyle.Italic);
                lblProblem.ForeColor = Color.FromArgb(251, 113, 133);
                lblProblem.Location = new Point(14, 118);
                lblProblem.Size = new Size(CardW - 28, 28);
                lblProblem.Text = preview;
                card.Controls.Add(lblProblem);
            }

            // ── Action buttons ────────────────────────────────────────────────
            Button btnDetails = new Button();
            btnDetails.Text = "Details";
            btnDetails.Font = new Font("Segoe UI", 8.5F);
            btnDetails.ForeColor = Color.FromArgb(226, 232, 240);
            btnDetails.BackColor = Color.FromArgb(38, 38, 60);
            btnDetails.FlatStyle = FlatStyle.Flat;
            btnDetails.FlatAppearance.BorderColor = Color.FromArgb(55, 55, 85);
            btnDetails.Cursor = Cursors.Hand;
            btnDetails.Location = new Point(14, CardH - 44);
            btnDetails.Size = new Size(CardW - 28, 28);
            btnDetails.UseVisualStyleBackColor = false;
            card.Controls.Add(btnDetails);

            AgentSingleListInfoo captured = agent;
            btnDetails.Click += (s, e) => OpenAgentDetail(captured);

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
        // Navigation
        // ─────────────────────────────────────────────────────────────────────

        private void OpenAgentDetail(AgentSingleListInfoo agent)
        {
            string info =
                $"Computer:  {agent.GetComputerID()}\n" +
                $"Name:      {agent.GetName()}\n" +
                $"Client:    {agent.GetClientID()}\n" +
                $"Version:   {agent.GetVersion()}\n" +
                $"Status:    {(agent.IsOnline() ? "Online" : "Offline")}";
            MessageBox.Show(info, $"Agent — {(string.IsNullOrWhiteSpace(agent.GetName()) ? agent.GetComputerID() : agent.GetName())}",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void OpenInstallDialog(AgentSingleListInfoo agent)
        {
            //InstallForm dlg = new InstallForm(net, "", agent.GetComputerID(), agent.GetComputerID());
            //dlg.ShowDialog(this);
        }

        // ─────────────────────────────────────────────────────────────────────
        // Button / event handlers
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
            //InstallForm dlg = new InstallForm(net, "", null, null);
            //dlg.ShowDialog(this);
        }

        private void Main_Button_RequestSupport_Click(object sender, EventArgs e)
        {
            //SupportForm dlg = new SupportForm(net, "");
            //dlg.ShowDialog(this);
        }

        private void Main_Button_Disconnect_Click(object sender, EventArgs e)
        {
            net.SendEncryptedStringToServer("DISCONNECT");
            Application.Exit();
        }
    }
}
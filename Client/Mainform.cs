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

        private const int CardW = 300;
        private const int CardH = 200;
        private const int CardGapX = 16;
        private const int CardGapY = 16;
        private const int CardsPerRow = 3;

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

        // ══════════════════════════════════════════════════════════════════════
        // DATA
        // ══════════════════════════════════════════════════════════════════════
        private void SetUpAgentList(AgentListInfoo list)
        {
            _allAgents = new List<AgentSingleListInfoo>(list.GetList());
            ApplyFilter();
        }

        private void ApplyFilter()
        {
            string query = Main_TextBox_Search.Text.Trim().ToLowerInvariant();
            bool onlineOnly = Main_CheckBox_OnlineOnly.Checked;

            var filtered = new List<AgentSingleListInfoo>();
            foreach (var agent in _allAgents)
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

        // ══════════════════════════════════════════════════════════════════════
        // CARD RENDERING
        // ══════════════════════════════════════════════════════════════════════
        private void RenderCards(List<AgentSingleListInfoo> agents)
        {
            Main_Panel_CardScroll.SuspendLayout();
            Main_Panel_CardScroll.Controls.Clear();

            for (int i = 0; i < agents.Count; i++)
            {
                int col = i % CardsPerRow;
                int row = i / CardsPerRow;
                Panel card = BuildCard(agents[i]);
                card.Location = new Point(col * (CardW + CardGapX), row * (CardH + CardGapY));
                Main_Panel_CardScroll.Controls.Add(card);
            }

            int totalRows = (agents.Count + CardsPerRow - 1) / CardsPerRow;
            Main_Panel_CardScroll.AutoScrollMinSize =
                new Size(0, totalRows * (CardH + CardGapY) + CardGapY);

            Main_Panel_CardScroll.ResumeLayout();
        }

        // ─────────────────────────────────────────────────────────────────────
        // BuildCard
        //
        // Layout (CardH = 200):
        //   y=8    status dot + title
        //   y=28   computer ID sub-label (if hasName)
        //   y=44   status text + support badge
        //   y=64   divider
        //   y=74   Version row
        //   y=96   problem preview  (needSupport only)
        //   bottom-48  action buttons row  (Disconnect  |  Clear Support)
        //
        // The WHOLE card surface is clickable — cursor hand, hover highlight,
        // click opens AgentDetailForm.  Action buttons stop propagation.
        // ─────────────────────────────────────────────────────────────────────
        private Panel BuildCard(AgentSingleListInfoo agent)
        {
            bool online = agent.IsOnline();
            bool needSupport = agent.IsRequireSupport();
            bool hasName = !string.IsNullOrWhiteSpace(agent.GetName());

            Color statusColor = online
                ? Color.FromArgb(34, 197, 94)
                : Color.FromArgb(239, 68, 68);
            Color accentColor = needSupport
                ? Color.FromArgb(251, 113, 133)
                : online
                    ? Color.FromArgb(99, 102, 241)
                    : Color.FromArgb(55, 55, 85);
            Color cardBg = Color.FromArgb(28, 28, 45);
            Color cardHoverBg = Color.FromArgb(34, 34, 56);

            AgentSingleListInfoo captured = agent;

            // ── Outer border shell ────────────────────────────────────────────
            Panel border = new Panel
            {
                Size = new Size(CardW + 2, CardH + 2),
                BackColor = accentColor,
            };

            // ── Inner card — THIS is the clickable surface ────────────────────
            Panel card = new Panel
            {
                Size = new Size(CardW, CardH),
                Location = new Point(1, 1),
                BackColor = cardBg,
                Cursor = Cursors.Hand,
            };
            border.Controls.Add(card);

            // Hover highlight
            card.MouseEnter += (s, e) => card.BackColor = cardHoverBg;
            card.MouseLeave += (s, e) => card.BackColor = cardBg;

            // Entire card click → open detail
            card.Click += (s, e) => OpenAgentDetail(captured);

            // ── Left accent bar ───────────────────────────────────────────────
            Panel accentBar = new Panel
            {
                Location = new Point(0, 0),
                Size = new Size(4, CardH),
                BackColor = accentColor,
            };
            accentBar.Click += (s, e) => OpenAgentDetail(captured);
            accentBar.MouseEnter += (s, e) => card.BackColor = cardHoverBg;
            accentBar.MouseLeave += (s, e) => card.BackColor = cardBg;
            card.Controls.Add(accentBar);

            // ── Status dot ────────────────────────────────────────────────────
            Panel dot = new Panel
            {
                Size = new Size(9, 9),
                Location = new Point(14, 18),
                BackColor = statusColor,
            };
            MakePassthrough(dot, card, captured, cardBg, cardHoverBg);
            card.Controls.Add(dot);

            // ── Title ─────────────────────────────────────────────────────────
            Label lblTitle = MakeLabel(
                hasName ? agent.GetName() : agent.GetComputerID(),
                new Font("Segoe UI", 10F, FontStyle.Bold),
                Color.FromArgb(226, 232, 240),
                new Point(30, 8), new Size(CardW - 50, 22));
            MakePassthrough(lblTitle, card, captured, cardBg, cardHoverBg);
            card.Controls.Add(lblTitle);

            // ── "→" arrow indicator (top-right) ──────────────────────────────
            Label lblArrow = MakeLabel(
                "›",
                new Font("Segoe UI", 14F, FontStyle.Bold),
                Color.FromArgb(60, 99, 102, 241),
                new Point(CardW - 24, 5), new Size(20, 22));
            lblArrow.TextAlign = ContentAlignment.MiddleCenter;
            MakePassthrough(lblArrow, card, captured, cardBg, cardHoverBg);
            card.Controls.Add(lblArrow);

            // Animate arrow on hover
            card.MouseEnter += (s, e) => lblArrow.ForeColor = accentColor;
            card.MouseLeave += (s, e) => lblArrow.ForeColor = Color.FromArgb(60, accentColor.R, accentColor.G, accentColor.B);

            // ── Computer ID sub-label ─────────────────────────────────────────
            if (hasName)
            {
                Label lblSub = MakeLabel(
                    agent.GetComputerID(),
                    new Font("Segoe UI", 7.5F),
                    Color.FromArgb(100, 116, 139),
                    new Point(30, 28), new Size(CardW - 44, 14));
                MakePassthrough(lblSub, card, captured, cardBg, cardHoverBg);
                card.Controls.Add(lblSub);
            }

            // ── Status text ───────────────────────────────────────────────────
            Label lblStatus = MakeLabel(
                online ? "● Online" : "● Offline",
                new Font("Segoe UI", 8F),
                statusColor,
                new Point(14, 44), new Size(80, 16));
            MakePassthrough(lblStatus, card, captured, cardBg, cardHoverBg);
            card.Controls.Add(lblStatus);

            // ── Support badge ─────────────────────────────────────────────────
            if (needSupport)
            {
                Label badge = MakeLabel(
                    "⚠ Needs Support",
                    new Font("Segoe UI", 7.5F, FontStyle.Bold),
                    Color.FromArgb(251, 113, 133),
                    new Point(CardW - 110, 44), new Size(96, 16));
                badge.TextAlign = ContentAlignment.MiddleRight;
                MakePassthrough(badge, card, captured, cardBg, cardHoverBg);
                card.Controls.Add(badge);
            }

            // ── Divider ───────────────────────────────────────────────────────
            Panel divider = new Panel
            {
                BackColor = Color.FromArgb(38, 38, 60),
                Location = new Point(14, 64),
                Size = new Size(CardW - 28, 1),
            };
            MakePassthrough(divider, card, captured, cardBg, cardHoverBg);
            card.Controls.Add(divider);

            // ── Version row ───────────────────────────────────────────────────
            AddInfoRow(card, captured, "Version", agent.GetVersion(), 74, cardBg, cardHoverBg);

            // ── Problem preview ───────────────────────────────────────────────
            if (needSupport)
            {
                string preview = agent.GetProblemDescription();
                if (string.IsNullOrWhiteSpace(preview)) preview = "No description provided.";
                if (preview.Length > 42) preview = preview[..42] + "…";

                Label lblProblem = MakeLabel(
                    preview,
                    new Font("Segoe UI", 8F, FontStyle.Italic),
                    Color.FromArgb(251, 113, 133),
                    new Point(14, 96), new Size(CardW - 28, 36));
                MakePassthrough(lblProblem, card, captured, cardBg, cardHoverBg);
                card.Controls.Add(lblProblem);
            }

            // ── Action buttons (bottom strip — do NOT propagate click to card) ─
            int btnY = CardH - 42;

            if (needSupport)
            {
                // [ Disconnect ]  [ Clear Support ] — original styles
                Button btnDisc = new Button();
                btnDisc.Text = "Disconnect";
                btnDisc.Font = new Font("Segoe UI", 8F);
                btnDisc.ForeColor = Color.FromArgb(160, 80, 80);
                btnDisc.BackColor = Color.FromArgb(38, 38, 60);
                btnDisc.FlatStyle = FlatStyle.Flat;
                btnDisc.FlatAppearance.BorderColor = Color.FromArgb(70, 70, 90);
                btnDisc.Cursor = Cursors.Hand;
                btnDisc.Location = new Point(14, btnY);
                btnDisc.Size = new Size(128, 26);
                btnDisc.UseVisualStyleBackColor = false;
                btnDisc.Click += (s, e) => DisconnectAgent(captured);
                card.Controls.Add(btnDisc);

                Button btnClear = new Button();
                btnClear.Text = "Clear Support";
                btnClear.Font = new Font("Segoe UI", 8F);
                btnClear.ForeColor = Color.FromArgb(251, 113, 133);
                btnClear.BackColor = Color.FromArgb(38, 38, 60);
                btnClear.FlatStyle = FlatStyle.Flat;
                btnClear.FlatAppearance.BorderColor = Color.FromArgb(251, 113, 133);
                btnClear.Cursor = Cursors.Hand;
                btnClear.Location = new Point(150, btnY);
                btnClear.Size = new Size(136, 26);
                btnClear.UseVisualStyleBackColor = false;
                btnClear.Click += (s, e) => ClearAgentSupport(captured);
                card.Controls.Add(btnClear);
            }
            else
            {
                // [ Disconnect Agent ] — original style (dark bg, red border/text)
                Button btnDisconnect = new Button();
                btnDisconnect.Text = "Disconnect Agent";
                btnDisconnect.Font = new Font("Segoe UI", 8F);
                btnDisconnect.ForeColor = Color.FromArgb(160, 80, 80);
                btnDisconnect.BackColor = Color.FromArgb(38, 38, 60);
                btnDisconnect.FlatStyle = FlatStyle.Flat;
                btnDisconnect.FlatAppearance.BorderColor = Color.FromArgb(70, 70, 90);
                btnDisconnect.Cursor = Cursors.Hand;
                btnDisconnect.Location = new Point(14, btnY);
                btnDisconnect.Size = new Size(CardW - 28, 26);
                btnDisconnect.UseVisualStyleBackColor = false;
                btnDisconnect.Click += (s, e) => DisconnectAgent(captured);
                card.Controls.Add(btnDisconnect);
            }

            return border;
        }

        // ── Helper: make any child control pass clicks/hover through to card ──
        private void MakePassthrough(Control c, Panel card,
            AgentSingleListInfoo agent, Color bg, Color hover)
        {
            c.Cursor = Cursors.Hand;
            c.MouseEnter += (s, e) => card.BackColor = hover;
            c.MouseLeave += (s, e) => card.BackColor = bg;
            c.Click += (s, e) => OpenAgentDetail(agent);
        }

        // ── Helper: add info key/value row with passthrough ───────────────────
        private void AddInfoRow(Panel card, AgentSingleListInfoo agent,
            string key, string value, int y, Color bg, Color hover)
        {
            Label lk = MakeLabel(key, new Font("Segoe UI", 8F, FontStyle.Bold),
                Color.FromArgb(100, 116, 139), new Point(14, y), new Size(68, 16));
            MakePassthrough(lk, card, agent, bg, hover);
            card.Controls.Add(lk);

            Label lv = MakeLabel(value, new Font("Segoe UI", 8.5F),
                Color.FromArgb(226, 232, 240), new Point(86, y), new Size(CardW - 100, 16));
            MakePassthrough(lv, card, agent, bg, hover);
            card.Controls.Add(lv);
        }


        // ── Helper: quick label factory ───────────────────────────────────────
        private static Label MakeLabel(string text, Font font, Color fg, Point loc, Size size)
        {
            return new Label
            {
                AutoSize = false,
                Font = font,
                ForeColor = fg,
                Location = loc,
                Size = size,
                Text = text,
            };
        }

        // ══════════════════════════════════════════════════════════════════════
        // ACTIONS
        // ══════════════════════════════════════════════════════════════════════
        private void OpenAgentDetail(AgentSingleListInfoo agent)
        {
            var detail = new AgentDetailForm(
                net, username,
                agent.GetComputerID(),
                string.IsNullOrWhiteSpace(agent.GetName()) ? agent.GetComputerID() : agent.GetName(),
                agent.GetVersion(),
                agentStatus: agent.IsOnline() ? "Online" : "Offline");
            detail.Show();
        }

        private void DisconnectAgent(AgentSingleListInfoo agent)
        {
            string name = string.IsNullOrWhiteSpace(agent.GetName())
                ? agent.GetComputerID() : agent.GetName();

            if (MessageBox.Show(
                    $"Disconnect \"{name}\" from your account?\n\nThis will remove the agent from your list.",
                    "Disconnect Agent", MessageBoxButtons.YesNo, MessageBoxIcon.Warning)
                != DialogResult.Yes) return;

            try
            {
                net.SendEncryptedStringToServer(
                    "DISCONNECT_AGENT" + Protocol.Delimiters.Program + agent.GetComputerID());
                if (net.ReceiveDecryptedMessageToString() == "DISCONNECT_AGENT_OK")
                    Main_Button_Refresh_Click(this, EventArgs.Empty);
                else
                    MessageBox.Show("Failed to disconnect agent.", "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Connection error: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ClearAgentSupport(AgentSingleListInfoo agent)
        {
            string name = string.IsNullOrWhiteSpace(agent.GetName())
                ? agent.GetComputerID() : agent.GetName();

            if (MessageBox.Show(
                    $"Clear the support request for \"{name}\"?",
                    "Clear Support", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
                != DialogResult.Yes) return;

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
                        ? response["SUPPORT_ERROR_".Length..] : response;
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

        // ══════════════════════════════════════════════════════════════════════
        // EVENT HANDLERS
        // ══════════════════════════════════════════════════════════════════════
        private void Main_Button_Refresh_Click(object sender, EventArgs e)
        {
            try
            {
                net.SendEncryptedStringToServer("GET_AGENT_LIST");
                var list = new AgentListInfoo(net.ReceiveHeavyDecryptedMessageToBytes());
                net.SendEncryptedStringToServer("GOT_AGENT_LIST");
                SetUpAgentList(list);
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
            var dlg = new InstallForm(net, "", null, null);
            dlg.ShowDialog(this);
        }

        private void Main_Button_RequestSupport_Click(object sender, EventArgs e)
        {
            var dlg = new SupportForm(net, username, _allAgents,
                onSuccess: () => Main_Button_Refresh_Click(this, EventArgs.Empty));
            dlg.ShowDialog(this);
        }

        private void Main_Button_CopyClientId_Click(object sender, EventArgs e)
        {
            string id = Main_Label_Status_Value.Text;
            if (string.IsNullOrEmpty(id) || id == "—") return;
            Clipboard.SetText(id);
            Main_Button_CopyClientId.Text = "Copied!";
            var t = new System.Windows.Forms.Timer { Interval = 2000 };
            t.Tick += (s, ev) => { Main_Button_CopyClientId.Text = "Copy Client ID"; t.Stop(); t.Dispose(); };
            t.Start();
        }

        private void Main_Button_Disconnect_Click(object sender, EventArgs e)
        {
            net.SendEncryptedStringToServer("DISCONNECT");
            Application.Exit();
        }
    }
}
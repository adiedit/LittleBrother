using Network;
using Serialize_Protobuf_Management;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace Client
{
    public partial class SupportForm : Form
    {
        private readonly Net _net;
        private readonly string _username;
        private readonly List<AgentSingleListInfoo> _agents;
        private readonly List<CheckBox> _checkboxes = new();

        // Pass the already-loaded agent list in so we don't need an extra round-trip
        private readonly Action _onSuccess;

        public SupportForm(Net net, string username, List<AgentSingleListInfoo> agents, Action onSuccess = null)
        {
            _net = net;
            _username = username;
            _agents = agents ?? new List<AgentSingleListInfoo>();
            _onSuccess = onSuccess;
            InitializeComponent();
            PopulateAgentList();
        }

        // ── Agent checklist ───────────────────────────────────────────────────

        private void PopulateAgentList()
        {
            Support_Panel_AgentList.Controls.Clear();
            _checkboxes.Clear();

            if (_agents.Count == 0)
            {
                Support_Label_Agents_Sub.Text = "No agents available.";
                return;
            }

            int y = 8;
            foreach (AgentSingleListInfoo agent in _agents)
            {
                bool online = agent.IsOnline();
                string displayName = !string.IsNullOrWhiteSpace(agent.GetName())
                    ? agent.GetName()
                    : agent.GetComputerID();

                // Status dot
                Panel dot = new Panel();
                dot.BackColor = online
                    ? Color.FromArgb(34, 197, 94)
                    : Color.FromArgb(239, 68, 68);
                dot.Location = new Point(10, y + 5);
                dot.Size = new Size(8, 8);
                Support_Panel_AgentList.Controls.Add(dot);

                CheckBox cb = new CheckBox();
                cb.AutoSize = false;
                cb.BackColor = Color.Transparent;
                cb.Cursor = Cursors.Hand;
                cb.Font = new Font("Segoe UI", 9F);
                cb.ForeColor = online
                    ? Color.FromArgb(226, 232, 240)
                    : Color.FromArgb(148, 163, 184);
                cb.Location = new Point(26, y);
                cb.Size = new Size(310, 22);
                cb.Tag = agent.GetComputerID();
                cb.Text = displayName;
                cb.UseVisualStyleBackColor = false;
                Support_Panel_AgentList.Controls.Add(cb);
                _checkboxes.Add(cb);

                y += 28;
            }

            Support_Label_Agents_Sub.Text = $"{_agents.Count} agents — tag affected ones (optional)";
        }

        private void Support_Button_SelectAll_Click(object sender, EventArgs e)
        {
            foreach (CheckBox cb in _checkboxes) cb.Checked = true;
        }

        private void Support_Button_ClearAll_Click(object sender, EventArgs e)
        {
            foreach (CheckBox cb in _checkboxes) cb.Checked = false;
        }

        // ── Submit ────────────────────────────────────────────────────────────

        private void Support_Button_Submit_Click(object sender, EventArgs e)
        {
            string message = Support_RichText_Message.Text.Trim();
            if (string.IsNullOrEmpty(message))
            {
                SetStatus("Please describe your problem first.", error: true);
                return;
            }

            // Collect tagged agent IDs (optional — empty list is fine)
            var tagged = new List<string>();
            foreach (CheckBox cb in _checkboxes)
                if (cb.Checked)
                    tagged.Add((string)cb.Tag!);

            string agentList = string.Join(",", tagged);

            try
            {
                Support_Button_Submit.Enabled = false;
                SetStatus("Sending...", error: false);

                // Protocol:
                // SUPPORT_REQUEST <delim> username <delim> message <delim> agentId1,agentId2,...
                // agentList may be empty string if no agents tagged
                _net.SendEncryptedStringToServer(
                    "SUPPORT_REQUEST" + Protocol.Delimiters.Program +
                    _username + Protocol.Delimiters.Program +
                    message + Protocol.Delimiters.Program +
                    agentList);

                string response = _net.ReceiveDecryptedMessageToString();

                if (response == "SUPPORT_OK")
                {
                    SetStatus("Request submitted successfully.", error: false);
                    Support_Label_Status.ForeColor = Color.FromArgb(34, 197, 94);
                    Support_RichText_Message.Text = "";
                    foreach (CheckBox cb in _checkboxes) cb.Checked = false;
                    _onSuccess?.Invoke();
                }
                else
                {
                    SetStatus("Server rejected the request. Try again.", error: true);
                }
            }
            catch (Exception ex)
            {
                SetStatus($"Error: {ex.Message}", error: true);
            }
            finally
            {
                Support_Button_Submit.Enabled = true;
            }
        }

        private void Support_Button_Cancel_Click(object sender, EventArgs e) => Close();

        private void SetStatus(string text, bool error)
        {
            Support_Label_Status.ForeColor = error
                ? Color.FromArgb(251, 113, 133)
                : Color.FromArgb(100, 116, 139);
            Support_Label_Status.Text = text;
        }
    }
}
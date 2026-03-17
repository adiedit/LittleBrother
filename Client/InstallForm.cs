using System;
using System.Windows.Forms;
using Network;

namespace Client
{
    public partial class InstallForm : Form
    {
        private readonly Net _net;
        private readonly string _username;
        private readonly string? _agentId;       // null when opened from "+ Add Agent"
        private readonly string? _computerName;

        // ── Edit this string to set your install instructions ─────────────────
        private const string InstallInstructions =
            "1. Download the LittleBrother installer (LittleBrother_Setup.exe) from the " +
            "shared location provided by your administrator.\n\n" +
            "2. Run the installer as Administrator on the target machine.\n\n" +
            "3. When prompted, enter the Connection Code generated on this screen.\n\n" +
            "4. The installer will register the machine with the server automatically.\n\n" +
            "5. Once registration is complete, the agent will appear in the Agents list " +
            "within a few seconds.\n\n" +
            "Note: The connection code is single-use and expires after 10 minutes. " +
            "Generate a new code if the previous one has expired.";
        // ─────────────────────────────────────────────────────────────────────

        public InstallForm(Net net, string username, string? agentId, string? computerName)
        {
            _net = net;
            _username = username;
            _agentId = agentId;
            _computerName = computerName;
            InitializeComponent();

            Install_RichText_Instructions.Text = InstallInstructions;

            if (!string.IsNullOrEmpty(_computerName))
            {
                Install_Label_Title.Text = $"Install Agent — {_computerName}";
                Install_Label_Subtitle.Text = $"Reinstall or re-register the agent on {_computerName}";
            }
        }

        private void Install_Button_GenerateCode_Click(object sender, EventArgs e)
        {
            try
            {
                Install_Button_GenerateCode.Enabled = false;
                Install_Label_CodeStatus.Text = "Requesting code from server...";
                Install_Label_CodeStatus.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
                Install_TextBox_Code.Visible = false;
                Install_Button_CopyCode.Visible = false;

                string agentName = Install_TextBox_AgentName.Text.Trim();

                if (string.IsNullOrEmpty(agentName))
                {
                    Install_Label_CodeStatus.Text = "Please enter a name for this agent.";
                    Install_Label_CodeStatus.ForeColor = System.Drawing.Color.FromArgb(251, 113, 133);
                    Install_Button_GenerateCode.Enabled = true;
                    return;
                }

                _net.SendEncryptedStringToServer(
                    "GENERATE_CONNECTION_CODE" +
                    Protocol.Delimiters.Program + agentName);

                string response = _net.ReceiveDecryptedMessageToString();

                if (string.IsNullOrEmpty(response) || response.StartsWith("ERROR"))
                {
                    Install_Label_CodeStatus.Text = "Server failed to generate a code. Try again.";
                    Install_Label_CodeStatus.ForeColor = System.Drawing.Color.FromArgb(251, 113, 133);
                    Install_Button_GenerateCode.Enabled = true;
                    return;
                }

                Install_TextBox_Code.Text = response;
                Install_TextBox_Code.Visible = true;
                Install_Button_CopyCode.Visible = true;
                Install_Label_CodeStatus.Text = "Code generated — valid for 10 minutes. Enter it in the installer.";
                Install_Label_CodeStatus.ForeColor = System.Drawing.Color.FromArgb(34, 197, 94);

                // Allow generating a new code (e.g. if it expires)
                Install_Button_GenerateCode.Enabled = true;
                Install_Button_GenerateCode.Text = "Regenerate Code";
            }
            catch (Exception ex)
            {
                Install_Label_CodeStatus.Text = $"Error: {ex.Message}";
                Install_Label_CodeStatus.ForeColor = System.Drawing.Color.FromArgb(251, 113, 133);
                Install_Button_GenerateCode.Enabled = true;
            }
        }

        private void Install_Button_CopyCode_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(Install_TextBox_Code.Text))
            {
                Clipboard.SetText(Install_TextBox_Code.Text);
                Install_Button_CopyCode.Text = "Copied!";
                // Reset button text after 2 seconds via a one-shot timer
                System.Windows.Forms.Timer t = new System.Windows.Forms.Timer();
                t.Interval = 2000;
                t.Tick += (s, ev) => { Install_Button_CopyCode.Text = "Copy"; t.Stop(); t.Dispose(); };
                t.Start();
            }
        }

        private void Install_Button_Close_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
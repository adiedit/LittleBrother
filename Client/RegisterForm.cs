using Network;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace Client
{
    public partial class RegisterForm : Form
    {
        private readonly Net _net;

        public RegisterForm(Net net)
        {

            _net = net;
            InitializeComponent();
        }

        // ── Password strength bar ─────────────────────────────────────────────

        private void Register_TextBox_Password_TextChanged(object sender, EventArgs e)
        {
            string pw = Register_TextBox_Password.Text;
            int score = ScorePassword(pw);

            Register_Panel_StrengthFill.Width = (int)(score / 4.0 * 296);
            Register_Panel_StrengthFill.Height = 8;

            (string label, Color color) = score switch
            {
                0 => ("", Color.FromArgb(38, 38, 60)),
                1 => ("Weak", Color.FromArgb(239, 68, 68)),
                2 => ("Fair", Color.FromArgb(251, 146, 60)),
                3 => ("Good", Color.FromArgb(250, 204, 21)),
                _ => ("Strong", Color.FromArgb(34, 197, 94))
            };

            Register_Panel_StrengthFill.BackColor = color;
            Register_Label_PasswordStrength.Text =
                pw.Length == 0 ? "Password strength" : $"Strength: {label}";
            Register_Label_PasswordStrength.ForeColor = pw.Length == 0
                ? Color.FromArgb(148, 163, 184)
                : color;
            Register_Label_PasswordStrength.BackColor = Color.FromArgb(28, 28, 45);
            Register_Label_PasswordStrength.Refresh();
            Register_Panel_StrengthBar.Refresh();
        }

        private static int ScorePassword(string pw)
        {
            if (string.IsNullOrEmpty(pw)) return 0;
            int score = 0;
            if (pw.Length >= 8) score++;
            if (pw.Length >= 12) score++;
            bool hasUpper = false, hasDigit = false, hasSymbol = false;
            foreach (char c in pw)
            {
                if (char.IsUpper(c)) hasUpper = true;
                if (char.IsDigit(c)) hasDigit = true;
                if (!char.IsLetterOrDigit(c)) hasSymbol = true;
            }
            if (hasUpper && hasDigit) score++;
            if (hasSymbol) score++;
            return Math.Min(score, 4);
        }

        // ── Register button ───────────────────────────────────────────────────

        private void Register_Button_Register_Click(object sender, EventArgs e)
        {
            Register_Label_Error.Text = "";
            Register_Label_Status.Text = "";

            string username = Register_TextBox_Username.Text.Trim();
            string password = Register_TextBox_Password.Text;
            string confirm = Register_TextBox_ConfirmPassword.Text;

            // Account tab validation
            if (string.IsNullOrEmpty(username))
            { SetError("Username is required."); return; }
            if (username.Length < 3)
            { SetError("Username must be at least 3 characters."); return; }
            if (string.IsNullOrEmpty(password))
            { SetError("Password is required."); return; }
            if (password.Length < 6)
            { SetError("Password must be at least 6 characters."); return; }
            if (password != confirm)
            {
                Register_TextBox_ConfirmPassword.BackColor = Color.FromArgb(60, 28, 35);
                SetError("Passwords do not match.");
                return;
            }
            Register_TextBox_ConfirmPassword.BackColor = Color.FromArgb(38, 38, 60);

            // Optional profile fields from the Profile tab
            string firstName = Register_TextBox_FirstName.Text.Trim();
            string lastName = Register_TextBox_LastName.Text.Trim();
            string description = Register_RichText_Description.Text.Trim();

            Register_Button_Register.Enabled = false;
            Register_Label_Status.Text = "Creating account...";

            try
            {
                // Protocol:
                //   basic:   REGISTER_REQUEST <delim> username <delim> password
                //   + profile: REGISTER_REQUEST <delim> username <delim> password
                //              <delim> firstname <delim> lastname <delim> description
                bool hasProfile = !string.IsNullOrEmpty(firstName) ||
                                  !string.IsNullOrEmpty(lastName) ||
                                  !string.IsNullOrEmpty(description);

                string msg = "REGISTER_REQUEST" + Protocol.Delimiters.Program +
                             username + Protocol.Delimiters.Program +
                             password;

                if (hasProfile)
                    msg += Protocol.Delimiters.Program + firstName +
                           Protocol.Delimiters.Program + lastName +
                           Protocol.Delimiters.Program + description;

                _net.SendEncryptedStringToServer(msg);
                string response = _net.ReceiveDecryptedMessageToString();

                switch (response)
                {
                    case "REGISTER_SUCCESS":
                        Register_Label_Error.ForeColor = Color.FromArgb(34, 197, 94);
                        Register_Label_Error.Text = "Account created! Returning to login...";
                        Register_Label_Status.Text = "";
                        System.Threading.Thread.Sleep(1200);
                        GoBackToLogin();
                        break;

                    case "USERNAME_TAKEN":
                        SetError("That username is already taken.");
                        // Switch to Account tab so user can see the field
                        Register_TabControl.SelectedTab = Register_Tab_Account;
                        break;

                    case "INVALID_USERNAME":
                        SetError("Username contains invalid characters.");
                        Register_TabControl.SelectedTab = Register_Tab_Account;
                        break;

                    default:
                        SetError($"Registration failed: {response}");
                        break;
                }
            }
            catch (Exception ex)
            {
                SetError($"Connection error: {ex.Message}");
            }
            finally
            {
                Register_Button_Register.Enabled = true;
                Register_Label_Status.Text = "";
            }
        }

        // ── Back to login ─────────────────────────────────────────────────────

        private void Register_Button_BackToLogin_Click(object sender, EventArgs e)
            => GoBackToLogin();

        private void GoBackToLogin()
        {
            Form1 login = new Form1(_net);
            login.Show();
            Close();
        }

        // ── Helper ────────────────────────────────────────────────────────────

        private void SetError(string msg)
        {
            Register_Label_Error.ForeColor = Color.FromArgb(251, 113, 133);
            Register_Label_Error.Text = msg;
            Register_Label_Status.Text = "";
        }
    }
}
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace Client
{
    partial class RegisterForm
    {
        private IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            Register_GroupBox = new Panel();
            Register_Label_AppTitle = new Label();
            Register_Label_Subtitle = new Label();
            Register_Panel_Divider = new Panel();
            Register_TabControl = new DarkTabControl();
            Register_Tab_Account = new DarkTabPage();
            Register_Tab_Profile = new DarkTabPage();
            Register_Label_Username = new Label();
            Register_TextBox_Username = new TextBox();
            Register_Label_Password = new Label();
            Register_TextBox_Password = new TextBox();
            Register_Label_PasswordStrength = new Label();
            Register_Panel_StrengthBar = new Panel();
            Register_Panel_StrengthFill = new Panel();
            Register_Label_ConfirmPassword = new Label();
            Register_TextBox_ConfirmPassword = new TextBox();
            Register_Label_Profile_Note = new Label();
            Register_Label_FirstName = new Label();
            Register_TextBox_FirstName = new TextBox();
            Register_Label_LastName = new Label();
            Register_TextBox_LastName = new TextBox();
            Register_Label_Description = new Label();
            Register_RichText_Description = new DarkRichTextBox();
            Register_Button_Register = new Button();
            Register_Button_BackToLogin = new Button();
            Register_Label_Error = new Label();
            Register_Label_Status = new Label();

            Register_GroupBox.SuspendLayout();
            Register_TabControl.SuspendLayout();
            Register_Tab_Account.SuspendLayout();
            Register_Tab_Profile.SuspendLayout();
            SuspendLayout();

            // GroupBox
            Register_GroupBox.BackColor = Color.FromArgb(28, 28, 45);
            Register_GroupBox.Controls.Add(Register_Label_AppTitle);
            Register_GroupBox.Controls.Add(Register_Label_Subtitle);
            Register_GroupBox.Controls.Add(Register_Panel_Divider);
            Register_GroupBox.Controls.Add(Register_TabControl);
            Register_GroupBox.Controls.Add(Register_Button_Register);
            Register_GroupBox.Controls.Add(Register_Button_BackToLogin);
            Register_GroupBox.Controls.Add(Register_Label_Error);
            Register_GroupBox.Controls.Add(Register_Label_Status);
            Register_GroupBox.Font = new Font("Segoe UI", 9F);
            Register_GroupBox.Location = new Point(180, 10);
            Register_GroupBox.Name = "Register_GroupBox";
            Register_GroupBox.BorderStyle = BorderStyle.None;
            Register_GroupBox.Size = new Size(340, 556);
            Register_GroupBox.TabIndex = 0;

            // AppTitle
            Register_Label_AppTitle.AutoSize = false;
            Register_Label_AppTitle.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            Register_Label_AppTitle.ForeColor = Color.FromArgb(99, 102, 241);
            Register_Label_AppTitle.Location = new Point(10, 22);
            Register_Label_AppTitle.Name = "Register_Label_AppTitle";
            Register_Label_AppTitle.Size = new Size(320, 38);
            Register_Label_AppTitle.TabIndex = 0;
            Register_Label_AppTitle.Text = "LittleBrother";
            Register_Label_AppTitle.TextAlign = ContentAlignment.MiddleCenter;

            // Subtitle
            Register_Label_Subtitle.AutoSize = false;
            Register_Label_Subtitle.Font = new Font("Segoe UI", 8.5F);
            Register_Label_Subtitle.ForeColor = Color.FromArgb(100, 116, 139);
            Register_Label_Subtitle.Location = new Point(10, 62);
            Register_Label_Subtitle.Name = "Register_Label_Subtitle";
            Register_Label_Subtitle.Size = new Size(320, 18);
            Register_Label_Subtitle.TabIndex = 1;
            Register_Label_Subtitle.Text = "Create a new account to get started";
            Register_Label_Subtitle.TextAlign = ContentAlignment.MiddleCenter;

            // Divider
            Register_Panel_Divider.BackColor = Color.FromArgb(38, 38, 60);
            Register_Panel_Divider.Location = new Point(10, 90);
            Register_Panel_Divider.Name = "Register_Panel_Divider";
            Register_Panel_Divider.Size = new Size(320, 1);
            Register_Panel_Divider.TabIndex = 2;

            // TabControl
            Register_TabControl.Controls.Add(Register_Tab_Account);
            Register_TabControl.Controls.Add(Register_Tab_Profile);
            Register_TabControl.Location = new Point(10, 100);
            Register_TabControl.Name = "Register_TabControl";
            Register_TabControl.SelectedIndex = 0;
            Register_TabControl.Size = new Size(320, 330);
            Register_TabControl.TabIndex = 3;

            // Tab Account
            Register_Tab_Account.BackColor = Color.FromArgb(28, 28, 45);
            Register_Tab_Account.Controls.Add(Register_Label_Username);
            Register_Tab_Account.Controls.Add(Register_TextBox_Username);
            Register_Tab_Account.Controls.Add(Register_Label_Password);
            Register_Tab_Account.Controls.Add(Register_TextBox_Password);
            Register_Tab_Account.Controls.Add(Register_Label_PasswordStrength);
            Register_Tab_Account.Controls.Add(Register_Panel_StrengthBar);
            Register_Tab_Account.Controls.Add(Register_Label_ConfirmPassword);
            Register_Tab_Account.Controls.Add(Register_TextBox_ConfirmPassword);
            Register_Tab_Account.Location = new Point(4, 24);
            Register_Tab_Account.Name = "Register_Tab_Account";
            Register_Tab_Account.Padding = new Padding(8);
            Register_Tab_Account.Size = new Size(312, 302);
            Register_Tab_Account.TabIndex = 0;
            Register_Tab_Account.Text = "Account";

            Register_Label_Username.AutoSize = true;
            Register_Label_Username.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            Register_Label_Username.ForeColor = Color.FromArgb(148, 163, 184);
            Register_Label_Username.Location = new Point(8, 10);
            Register_Label_Username.Name = "Register_Label_Username";
            Register_Label_Username.TabIndex = 0;
            Register_Label_Username.Text = "Username";

            Register_TextBox_Username.BackColor = Color.FromArgb(38, 38, 60);
            Register_TextBox_Username.BorderStyle = BorderStyle.FixedSingle;
            Register_TextBox_Username.Font = new Font("Segoe UI", 9.5F);
            Register_TextBox_Username.ForeColor = Color.FromArgb(226, 232, 240);
            Register_TextBox_Username.Location = new Point(8, 28);
            Register_TextBox_Username.MaxLength = 20;
            Register_TextBox_Username.Name = "Register_TextBox_Username";
            Register_TextBox_Username.PlaceholderText = "Choose a username...";
            Register_TextBox_Username.Size = new Size(296, 24);
            Register_TextBox_Username.TabIndex = 0;

            Register_Label_Password.AutoSize = true;
            Register_Label_Password.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            Register_Label_Password.ForeColor = Color.FromArgb(148, 163, 184);
            Register_Label_Password.Location = new Point(8, 64);
            Register_Label_Password.Name = "Register_Label_Password";
            Register_Label_Password.TabIndex = 1;
            Register_Label_Password.Text = "Password";

            Register_TextBox_Password.BackColor = Color.FromArgb(38, 38, 60);
            Register_TextBox_Password.BorderStyle = BorderStyle.FixedSingle;
            Register_TextBox_Password.Font = new Font("Segoe UI", 9.5F);
            Register_TextBox_Password.ForeColor = Color.FromArgb(226, 232, 240);
            Register_TextBox_Password.Location = new Point(8, 82);
            Register_TextBox_Password.MaxLength = 32;
            Register_TextBox_Password.Name = "Register_TextBox_Password";
            Register_TextBox_Password.PasswordChar = '*';
            Register_TextBox_Password.PlaceholderText = "Choose a password...";
            Register_TextBox_Password.Size = new Size(296, 24);
            Register_TextBox_Password.TabIndex = 1;
            Register_TextBox_Password.TextChanged += Register_TextBox_Password_TextChanged;

            Register_Label_PasswordStrength.AutoSize = false;
            Register_Label_PasswordStrength.Font = new Font("Segoe UI", 7.5F);
            Register_Label_PasswordStrength.ForeColor = Color.FromArgb(148, 163, 184);
            Register_Label_PasswordStrength.BackColor = Color.FromArgb(28, 28, 45);
            Register_Label_PasswordStrength.Location = new Point(8, 112);
            Register_Label_PasswordStrength.Name = "Register_Label_PasswordStrength";
            Register_Label_PasswordStrength.Size = new Size(296, 16);
            Register_Label_PasswordStrength.TabIndex = 2;
            Register_Label_PasswordStrength.Text = "Password strength";

            Register_Panel_StrengthBar.BackColor = Color.FromArgb(38, 38, 60);
            Register_Panel_StrengthBar.Location = new Point(8, 132);
            Register_Panel_StrengthBar.Name = "Register_Panel_StrengthBar";
            Register_Panel_StrengthBar.Size = new Size(296, 8);
            Register_Panel_StrengthBar.TabIndex = 3;

            Register_Panel_StrengthFill.BackColor = Color.FromArgb(239, 68, 68);
            Register_Panel_StrengthFill.Location = new Point(0, 0);
            Register_Panel_StrengthFill.Name = "Register_Panel_StrengthFill";
            Register_Panel_StrengthFill.Size = new Size(0, 8);
            Register_Panel_StrengthFill.TabIndex = 0;
            Register_Panel_StrengthBar.Controls.Add(Register_Panel_StrengthFill);

            Register_Label_ConfirmPassword.AutoSize = true;
            Register_Label_ConfirmPassword.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            Register_Label_ConfirmPassword.ForeColor = Color.FromArgb(148, 163, 184);
            Register_Label_ConfirmPassword.Location = new Point(8, 154);
            Register_Label_ConfirmPassword.Name = "Register_Label_ConfirmPassword";
            Register_Label_ConfirmPassword.TabIndex = 4;
            Register_Label_ConfirmPassword.Text = "Confirm Password";

            Register_TextBox_ConfirmPassword.BackColor = Color.FromArgb(38, 38, 60);
            Register_TextBox_ConfirmPassword.BorderStyle = BorderStyle.FixedSingle;
            Register_TextBox_ConfirmPassword.Font = new Font("Segoe UI", 9.5F);
            Register_TextBox_ConfirmPassword.ForeColor = Color.FromArgb(226, 232, 240);
            Register_TextBox_ConfirmPassword.Location = new Point(8, 172);
            Register_TextBox_ConfirmPassword.MaxLength = 32;
            Register_TextBox_ConfirmPassword.Name = "Register_TextBox_ConfirmPassword";
            Register_TextBox_ConfirmPassword.PasswordChar = '*';
            Register_TextBox_ConfirmPassword.PlaceholderText = "Repeat your password...";
            Register_TextBox_ConfirmPassword.Size = new Size(296, 24);
            Register_TextBox_ConfirmPassword.TabIndex = 2;

            // Tab Profile
            Register_Tab_Profile.BackColor = Color.FromArgb(28, 28, 45);
            Register_Tab_Profile.Controls.Add(Register_Label_Profile_Note);
            Register_Tab_Profile.Controls.Add(Register_Label_FirstName);
            Register_Tab_Profile.Controls.Add(Register_TextBox_FirstName);
            Register_Tab_Profile.Controls.Add(Register_Label_LastName);
            Register_Tab_Profile.Controls.Add(Register_TextBox_LastName);
            Register_Tab_Profile.Controls.Add(Register_Label_Description);
            Register_Tab_Profile.Controls.Add(Register_RichText_Description);
            Register_Tab_Profile.Location = new Point(4, 24);
            Register_Tab_Profile.Name = "Register_Tab_Profile";
            Register_Tab_Profile.Padding = new Padding(8);
            Register_Tab_Profile.Size = new Size(312, 302);
            Register_Tab_Profile.TabIndex = 1;
            Register_Tab_Profile.Text = "Profile  (optional)";

            Register_Label_Profile_Note.AutoSize = false;
            Register_Label_Profile_Note.Font = new Font("Segoe UI", 8F, FontStyle.Italic);
            Register_Label_Profile_Note.ForeColor = Color.FromArgb(100, 116, 139);
            Register_Label_Profile_Note.Location = new Point(8, 10);
            Register_Label_Profile_Note.Name = "Register_Label_Profile_Note";
            Register_Label_Profile_Note.Size = new Size(296, 16);
            Register_Label_Profile_Note.TabIndex = 0;
            Register_Label_Profile_Note.Text = "All fields on this tab are optional.";

            Register_Label_FirstName.AutoSize = true;
            Register_Label_FirstName.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            Register_Label_FirstName.ForeColor = Color.FromArgb(148, 163, 184);
            Register_Label_FirstName.Location = new Point(8, 34);
            Register_Label_FirstName.Name = "Register_Label_FirstName";
            Register_Label_FirstName.TabIndex = 1;
            Register_Label_FirstName.Text = "First Name";

            Register_TextBox_FirstName.BackColor = Color.FromArgb(38, 38, 60);
            Register_TextBox_FirstName.BorderStyle = BorderStyle.FixedSingle;
            Register_TextBox_FirstName.Font = new Font("Segoe UI", 9.5F);
            Register_TextBox_FirstName.ForeColor = Color.FromArgb(226, 232, 240);
            Register_TextBox_FirstName.Location = new Point(8, 52);
            Register_TextBox_FirstName.MaxLength = 20;
            Register_TextBox_FirstName.Name = "Register_TextBox_FirstName";
            Register_TextBox_FirstName.PlaceholderText = "First name...";
            Register_TextBox_FirstName.Size = new Size(140, 24);
            Register_TextBox_FirstName.TabIndex = 3;

            Register_Label_LastName.AutoSize = true;
            Register_Label_LastName.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            Register_Label_LastName.ForeColor = Color.FromArgb(148, 163, 184);
            Register_Label_LastName.Location = new Point(160, 34);
            Register_Label_LastName.Name = "Register_Label_LastName";
            Register_Label_LastName.TabIndex = 2;
            Register_Label_LastName.Text = "Last Name";

            Register_TextBox_LastName.BackColor = Color.FromArgb(38, 38, 60);
            Register_TextBox_LastName.BorderStyle = BorderStyle.FixedSingle;
            Register_TextBox_LastName.Font = new Font("Segoe UI", 9.5F);
            Register_TextBox_LastName.ForeColor = Color.FromArgb(226, 232, 240);
            Register_TextBox_LastName.Location = new Point(160, 52);
            Register_TextBox_LastName.MaxLength = 20;
            Register_TextBox_LastName.Name = "Register_TextBox_LastName";
            Register_TextBox_LastName.PlaceholderText = "Last name...";
            Register_TextBox_LastName.Size = new Size(144, 24);
            Register_TextBox_LastName.TabIndex = 4;

            Register_Label_Description.AutoSize = true;
            Register_Label_Description.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            Register_Label_Description.ForeColor = Color.FromArgb(148, 163, 184);
            Register_Label_Description.Location = new Point(8, 90);
            Register_Label_Description.Name = "Register_Label_Description";
            Register_Label_Description.TabIndex = 5;
            Register_Label_Description.Text = "Description";

            // DarkRichTextBox — styled to match the TextBox controls
            Register_RichText_Description.Location = new Point(8, 108);
            Register_RichText_Description.MaxLength = 500;
            Register_RichText_Description.Name = "Register_RichText_Description";
            Register_RichText_Description.Size = new Size(296, 160);
            Register_RichText_Description.TabIndex = 5;
            Register_RichText_Description.PlaceholderText = "Tell us a bit about yourself...";

            // Buttons
            Register_Button_Register.BackColor = Color.FromArgb(99, 102, 241);
            Register_Button_Register.Cursor = Cursors.Hand;
            Register_Button_Register.FlatAppearance.BorderColor = Color.FromArgb(99, 102, 241);
            Register_Button_Register.FlatStyle = FlatStyle.Flat;
            Register_Button_Register.Font = new Font("Segoe UI", 9.5F);
            Register_Button_Register.ForeColor = Color.White;
            Register_Button_Register.Location = new Point(10, 440);
            Register_Button_Register.Name = "Register_Button_Register";
            Register_Button_Register.Size = new Size(320, 34);
            Register_Button_Register.TabIndex = 6;
            Register_Button_Register.Text = "Create Account";
            Register_Button_Register.UseVisualStyleBackColor = false;
            Register_Button_Register.Click += Register_Button_Register_Click;

            Register_Button_BackToLogin.BackColor = Color.FromArgb(38, 38, 60);
            Register_Button_BackToLogin.Cursor = Cursors.Hand;
            Register_Button_BackToLogin.FlatAppearance.BorderColor = Color.FromArgb(55, 55, 85);
            Register_Button_BackToLogin.FlatStyle = FlatStyle.Flat;
            Register_Button_BackToLogin.Font = new Font("Segoe UI", 9F);
            Register_Button_BackToLogin.ForeColor = Color.FromArgb(148, 163, 184);
            Register_Button_BackToLogin.Location = new Point(10, 482);
            Register_Button_BackToLogin.Name = "Register_Button_BackToLogin";
            Register_Button_BackToLogin.Size = new Size(320, 28);
            Register_Button_BackToLogin.TabIndex = 7;
            Register_Button_BackToLogin.Text = "Back to Sign In";
            Register_Button_BackToLogin.UseVisualStyleBackColor = false;
            Register_Button_BackToLogin.Click += Register_Button_BackToLogin_Click;

            Register_Label_Error.Font = new Font("Segoe UI", 9F);
            Register_Label_Error.ForeColor = Color.FromArgb(251, 113, 133);
            Register_Label_Error.Location = new Point(10, 518);
            Register_Label_Error.Name = "Register_Label_Error";
            Register_Label_Error.Size = new Size(320, 22);
            Register_Label_Error.TabIndex = 8;
            Register_Label_Error.TextAlign = ContentAlignment.TopCenter;

            Register_Label_Status.Font = new Font("Segoe UI", 8.5F);
            Register_Label_Status.ForeColor = Color.FromArgb(100, 116, 139);
            Register_Label_Status.Location = new Point(10, 540);
            Register_Label_Status.Name = "Register_Label_Status";
            Register_Label_Status.Size = new Size(320, 10);
            Register_Label_Status.TabIndex = 9;
            Register_Label_Status.TextAlign = ContentAlignment.MiddleCenter;

            // Form
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(18, 18, 30);
            ClientSize = new Size(700, 580);
            Controls.Add(Register_GroupBox);
            Font = new Font("Segoe UI", 9.5F);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "RegisterForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "LittleBrother Register";
            Register_Tab_Account.ResumeLayout(false);
            Register_Tab_Account.PerformLayout();
            Register_Tab_Profile.ResumeLayout(false);
            Register_Tab_Profile.PerformLayout();
            Register_TabControl.ResumeLayout(false);
            Register_GroupBox.ResumeLayout(false);
            Register_GroupBox.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel Register_GroupBox;
        private Label Register_Label_AppTitle;
        private Label Register_Label_Subtitle;
        private Panel Register_Panel_Divider;
        private DarkTabControl Register_TabControl;
        private DarkTabPage Register_Tab_Account;
        private DarkTabPage Register_Tab_Profile;
        private Label Register_Label_Username;
        private TextBox Register_TextBox_Username;
        private Label Register_Label_Password;
        private TextBox Register_TextBox_Password;
        private Label Register_Label_PasswordStrength;
        private Panel Register_Panel_StrengthBar;
        private Panel Register_Panel_StrengthFill;
        private Label Register_Label_ConfirmPassword;
        private TextBox Register_TextBox_ConfirmPassword;
        private Label Register_Label_Profile_Note;
        private Label Register_Label_FirstName;
        private TextBox Register_TextBox_FirstName;
        private Label Register_Label_LastName;
        private TextBox Register_TextBox_LastName;
        private Label Register_Label_Description;
        private DarkRichTextBox Register_RichText_Description;
        private Button Register_Button_Register;
        private Button Register_Button_BackToLogin;
        private Label Register_Label_Error;
        private Label Register_Label_Status;
    }
}
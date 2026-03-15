using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace Client
{
    partial class Form1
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
            Login_GroupBox = new GroupBox();
            Login_Label_AppTitle = new Label();
            Login_Label_Subtitle = new Label();
            Login_Panel_Divider = new Panel();
            Login_Label_Username = new Label();
            Login_TextBox_Username = new TextBox();
            Login_Label_Password = new Label();
            Login_TextBox_Password = new TextBox();
            Login_Button_Connect = new Button();
            Login_Label_Error = new Label();
            Login_Label_Status = new Label();
            Login_Button_Register = new Button();
            Login_GroupBox.SuspendLayout();
            SuspendLayout();
            // 
            // Login_GroupBox
            // 
            Login_GroupBox.BackColor = Color.FromArgb(28, 28, 45);
            Login_GroupBox.Controls.Add(Login_Label_AppTitle);
            Login_GroupBox.Controls.Add(Login_Label_Subtitle);
            Login_GroupBox.Controls.Add(Login_Panel_Divider);
            Login_GroupBox.Controls.Add(Login_Label_Username);
            Login_GroupBox.Controls.Add(Login_TextBox_Username);
            Login_GroupBox.Controls.Add(Login_Label_Password);
            Login_GroupBox.Controls.Add(Login_TextBox_Password);
            Login_GroupBox.Controls.Add(Login_Button_Connect);
            Login_GroupBox.Controls.Add(Login_Label_Error);
            Login_GroupBox.Controls.Add(Login_Button_Register);
            Login_GroupBox.Controls.Add(Login_Label_Status);
            Login_GroupBox.FlatStyle = FlatStyle.Flat;
            Login_GroupBox.Font = new Font("Segoe UI", 9F);
            Login_GroupBox.ForeColor = Color.FromArgb(148, 163, 184);
            Login_GroupBox.Location = new Point(180, 40);
            Login_GroupBox.Name = "Login_GroupBox";
            Login_GroupBox.Padding = new Padding(10);
            Login_GroupBox.Size = new Size(340, 424);
            Login_GroupBox.TabIndex = 0;
            Login_GroupBox.TabStop = false;
            Login_GroupBox.Text = "Sign In";
            // 
            // Login_Label_AppTitle
            // 
            Login_Label_AppTitle.AutoSize = false;
            Login_Label_AppTitle.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            Login_Label_AppTitle.ForeColor = Color.FromArgb(99, 102, 241);
            Login_Label_AppTitle.Location = new Point(10, 22);
            Login_Label_AppTitle.Name = "Login_Label_AppTitle";
            Login_Label_AppTitle.Size = new Size(320, 38);
            Login_Label_AppTitle.TabIndex = 0;
            Login_Label_AppTitle.Text = "LittleBrother";
            Login_Label_AppTitle.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // Login_Label_Subtitle
            // 
            Login_Label_Subtitle.AutoSize = false;
            Login_Label_Subtitle.Font = new Font("Segoe UI", 8.5F);
            Login_Label_Subtitle.ForeColor = Color.FromArgb(100, 116, 139);
            Login_Label_Subtitle.Location = new Point(10, 62);
            Login_Label_Subtitle.Name = "Login_Label_Subtitle";
            Login_Label_Subtitle.Size = new Size(320, 18);
            Login_Label_Subtitle.TabIndex = 1;
            Login_Label_Subtitle.Text = "Enter your credentials to continue";
            Login_Label_Subtitle.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // Login_Panel_Divider
            // 
            Login_Panel_Divider.BackColor = Color.FromArgb(38, 38, 60);
            Login_Panel_Divider.Location = new Point(10, 90);
            Login_Panel_Divider.Name = "Login_Panel_Divider";
            Login_Panel_Divider.Size = new Size(320, 1);
            Login_Panel_Divider.TabIndex = 2;
            // 
            // Login_Label_Username
            // 
            Login_Label_Username.AutoSize = true;
            Login_Label_Username.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            Login_Label_Username.ForeColor = Color.FromArgb(148, 163, 184);
            Login_Label_Username.Location = new Point(10, 106);
            Login_Label_Username.Name = "Login_Label_Username";
            Login_Label_Username.Size = new Size(60, 15);
            Login_Label_Username.TabIndex = 3;
            Login_Label_Username.Text = "Username";
            // 
            // Login_TextBox_Username
            // 
            Login_TextBox_Username.BackColor = Color.FromArgb(38, 38, 60);
            Login_TextBox_Username.BorderStyle = BorderStyle.FixedSingle;
            Login_TextBox_Username.Font = new Font("Segoe UI", 9.5F);
            Login_TextBox_Username.ForeColor = Color.FromArgb(226, 232, 240);
            Login_TextBox_Username.Location = new Point(10, 126);
            Login_TextBox_Username.MaxLength = 32;
            Login_TextBox_Username.Name = "Login_TextBox_Username";
            Login_TextBox_Username.PlaceholderText = "Username...";
            Login_TextBox_Username.Size = new Size(320, 24);
            Login_TextBox_Username.TabIndex = 0;
            // 
            // Login_Label_Password
            // 
            Login_Label_Password.AutoSize = true;
            Login_Label_Password.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            Login_Label_Password.ForeColor = Color.FromArgb(148, 163, 184);
            Login_Label_Password.Location = new Point(10, 168);
            Login_Label_Password.Name = "Login_Label_Password";
            Login_Label_Password.Size = new Size(57, 15);
            Login_Label_Password.TabIndex = 4;
            Login_Label_Password.Text = "Password";
            // 
            // Login_TextBox_Password
            // 
            Login_TextBox_Password.BackColor = Color.FromArgb(38, 38, 60);
            Login_TextBox_Password.BorderStyle = BorderStyle.FixedSingle;
            Login_TextBox_Password.Font = new Font("Segoe UI", 9.5F);
            Login_TextBox_Password.ForeColor = Color.FromArgb(226, 232, 240);
            Login_TextBox_Password.Location = new Point(10, 188);
            Login_TextBox_Password.MaxLength = 32;
            Login_TextBox_Password.Name = "Login_TextBox_Password";
            Login_TextBox_Password.PasswordChar = '*';
            Login_TextBox_Password.PlaceholderText = "Password...";
            Login_TextBox_Password.Size = new Size(320, 24);
            Login_TextBox_Password.TabIndex = 1;
            // 
            // Login_Button_Connect
            // 
            Login_Button_Connect.BackColor = Color.FromArgb(99, 102, 241);
            Login_Button_Connect.Cursor = Cursors.Hand;
            Login_Button_Connect.FlatAppearance.BorderColor = Color.FromArgb(99, 102, 241);
            Login_Button_Connect.FlatStyle = FlatStyle.Flat;
            Login_Button_Connect.Font = new Font("Segoe UI", 9.5F);
            Login_Button_Connect.ForeColor = Color.White;
            Login_Button_Connect.Location = new Point(90, 234);
            Login_Button_Connect.Name = "Login_Button_Connect";
            Login_Button_Connect.Size = new Size(160, 34);
            Login_Button_Connect.TabIndex = 2;
            Login_Button_Connect.Text = "Sign In";
            Login_Button_Connect.UseVisualStyleBackColor = false;
            Login_Button_Connect.Click += Login_Button_Connect_Click;
            // 
            // Login_Button_Register
            // 
            Login_Button_Register.BackColor = Color.FromArgb(38, 38, 60);
            Login_Button_Register.Cursor = Cursors.Hand;
            Login_Button_Register.FlatAppearance.BorderColor = Color.FromArgb(55, 55, 85);
            Login_Button_Register.FlatStyle = FlatStyle.Flat;
            Login_Button_Register.Font = new Font("Segoe UI", 9F);
            Login_Button_Register.ForeColor = Color.FromArgb(148, 163, 184);
            Login_Button_Register.Location = new Point(90, 278);
            Login_Button_Register.Name = "Login_Button_Register";
            Login_Button_Register.Size = new Size(160, 28);
            Login_Button_Register.TabIndex = 3;
            Login_Button_Register.Text = "Create Account";
            Login_Button_Register.UseVisualStyleBackColor = false;
            Login_Button_Register.Click += Login_Button_Register_Click;
            // 
            // Login_Label_Error
            // 
            Login_Label_Error.Font = new Font("Segoe UI", 9F);
            Login_Label_Error.ForeColor = Color.FromArgb(251, 113, 133);
            Login_Label_Error.Location = new Point(10, 330);
            Login_Label_Error.Name = "Login_Label_Error";
            Login_Label_Error.Size = new Size(320, 44);
            Login_Label_Error.TabIndex = 5;
            Login_Label_Error.TextAlign = ContentAlignment.TopCenter;
            // 
            // Login_Label_Status
            // 
            Login_Label_Status.Font = new Font("Segoe UI", 8.5F);
            Login_Label_Status.ForeColor = Color.FromArgb(100, 116, 139);
            Login_Label_Status.Location = new Point(10, 382);
            Login_Label_Status.Name = "Login_Label_Status";
            Login_Label_Status.Size = new Size(320, 20);
            Login_Label_Status.TabIndex = 6;
            Login_Label_Status.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(18, 18, 30);
            ClientSize = new Size(700, 500);
            Controls.Add(Login_GroupBox);
            Font = new Font("Segoe UI", 9.5F);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "LittleBrother — Login";
            Login_GroupBox.ResumeLayout(false);
            Login_GroupBox.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox Login_GroupBox;
        private Label Login_Label_AppTitle;
        private Label Login_Label_Subtitle;
        private Panel Login_Panel_Divider;
        private Label Login_Label_Username;
        private TextBox Login_TextBox_Username;
        private Label Login_Label_Password;
        private TextBox Login_TextBox_Password;
        private Button Login_Button_Connect;
        private Label Login_Label_Error;
        private Button Login_Button_Register;
        private Label Login_Label_Status;
    }
}
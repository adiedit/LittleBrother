namespace Installer
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            InstallerConnectionCode_Button_Confirm = new Button();
            InstallerConnectionCode_TextBox_ConnectionCode = new TextBox();
            InstallerConnectionCode_Label_1 = new Label();
            UserConfirmation_GroupBox = new GroupBox();
            UserConfirmation_Button_Back = new Button();
            UserConfirmation_Label_1 = new Label();
            UserConfirmation_TextBox_UserConfirmation = new TextBox();
            UserConfirmation_Button_Connect = new Button();
            UserConfirmation_RichBox_1 = new RichTextBox();
            UserConfirmation_GroupBox.SuspendLayout();
            SuspendLayout();
            // 
            // InstallerConnectionCode_Button_Confirm
            // 
            InstallerConnectionCode_Button_Confirm.BackColor = Color.FromArgb(99, 102, 241);
            InstallerConnectionCode_Button_Confirm.Cursor = Cursors.Hand;
            InstallerConnectionCode_Button_Confirm.FlatAppearance.BorderColor = Color.FromArgb(99, 102, 241);
            InstallerConnectionCode_Button_Confirm.FlatStyle = FlatStyle.Flat;
            InstallerConnectionCode_Button_Confirm.Font = new Font("Segoe UI", 9.5F);
            InstallerConnectionCode_Button_Confirm.ForeColor = Color.White;
            InstallerConnectionCode_Button_Confirm.Location = new Point(263, 240);
            InstallerConnectionCode_Button_Confirm.Name = "InstallerConnectionCode_Button_Confirm";
            InstallerConnectionCode_Button_Confirm.Size = new Size(140, 34);
            InstallerConnectionCode_Button_Confirm.TabIndex = 0;
            InstallerConnectionCode_Button_Confirm.Text = "Confirm";
            InstallerConnectionCode_Button_Confirm.UseVisualStyleBackColor = false;
            InstallerConnectionCode_Button_Confirm.Click += InstallerConnectionCode_Button_Confirm_Click;
            // 
            // InstallerConnectionCode_Label_1
            // 
            InstallerConnectionCode_Label_1.AutoSize = true;
            InstallerConnectionCode_Label_1.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            InstallerConnectionCode_Label_1.ForeColor = Color.FromArgb(148, 163, 184);
            InstallerConnectionCode_Label_1.Location = new Point(176, 168);
            InstallerConnectionCode_Label_1.Name = "InstallerConnectionCode_Label_1";
            InstallerConnectionCode_Label_1.Size = new Size(207, 15);
            InstallerConnectionCode_Label_1.TabIndex = 2;
            InstallerConnectionCode_Label_1.Text = "Enter the connection code to continue";
            // 
            // InstallerConnectionCode_TextBox_ConnectionCode
            // 
            InstallerConnectionCode_TextBox_ConnectionCode.BackColor = Color.FromArgb(38, 38, 60);
            InstallerConnectionCode_TextBox_ConnectionCode.BorderStyle = BorderStyle.FixedSingle;
            InstallerConnectionCode_TextBox_ConnectionCode.Font = new Font("Segoe UI", 9.5F);
            InstallerConnectionCode_TextBox_ConnectionCode.ForeColor = Color.FromArgb(226, 232, 240);
            InstallerConnectionCode_TextBox_ConnectionCode.Location = new Point(163, 196);
            InstallerConnectionCode_TextBox_ConnectionCode.Name = "InstallerConnectionCode_TextBox_ConnectionCode";
            InstallerConnectionCode_TextBox_ConnectionCode.PlaceholderText = "Connection code...";
            InstallerConnectionCode_TextBox_ConnectionCode.Size = new Size(340, 24);
            InstallerConnectionCode_TextBox_ConnectionCode.TabIndex = 1;
            // 
            // UserConfirmation_GroupBox
            // 
            UserConfirmation_GroupBox.BackColor = Color.FromArgb(18, 18, 30);
            UserConfirmation_GroupBox.Controls.Add(UserConfirmation_Button_Back);
            UserConfirmation_GroupBox.Controls.Add(UserConfirmation_Label_1);
            UserConfirmation_GroupBox.Controls.Add(UserConfirmation_TextBox_UserConfirmation);
            UserConfirmation_GroupBox.Controls.Add(UserConfirmation_Button_Connect);
            UserConfirmation_GroupBox.FlatStyle = FlatStyle.Flat;
            UserConfirmation_GroupBox.Font = new Font("Segoe UI", 9F);
            UserConfirmation_GroupBox.ForeColor = Color.FromArgb(148, 163, 184);
            UserConfirmation_GroupBox.Location = new Point(0, 0);
            UserConfirmation_GroupBox.Name = "UserConfirmation_GroupBox";
            UserConfirmation_GroupBox.Padding = new Padding(10);
            UserConfirmation_GroupBox.Size = new Size(666, 450);
            UserConfirmation_GroupBox.TabIndex = 3;
            UserConfirmation_GroupBox.TabStop = false;
            UserConfirmation_GroupBox.Text = "User Confirmation";
            UserConfirmation_GroupBox.Visible = false;
            // 
            // UserConfirmation_Button_Back
            // 
            UserConfirmation_Button_Back.BackColor = Color.FromArgb(38, 38, 60);
            UserConfirmation_Button_Back.Cursor = Cursors.Hand;
            UserConfirmation_Button_Back.FlatAppearance.BorderColor = Color.FromArgb(55, 55, 85);
            UserConfirmation_Button_Back.FlatStyle = FlatStyle.Flat;
            UserConfirmation_Button_Back.Font = new Font("Segoe UI", 9.5F);
            UserConfirmation_Button_Back.ForeColor = Color.FromArgb(226, 232, 240);
            UserConfirmation_Button_Back.Location = new Point(566, 18);
            UserConfirmation_Button_Back.Name = "UserConfirmation_Button_Back";
            UserConfirmation_Button_Back.Size = new Size(80, 30);
            UserConfirmation_Button_Back.TabIndex = 4;
            UserConfirmation_Button_Back.Text = "Back";
            UserConfirmation_Button_Back.UseVisualStyleBackColor = false;
            UserConfirmation_Button_Back.Click += UserConfirmation_Button_Back_Click;
            // 
            // UserConfirmation_Label_1
            // 
            UserConfirmation_Label_1.AutoSize = true;
            UserConfirmation_Label_1.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            UserConfirmation_Label_1.ForeColor = Color.FromArgb(148, 163, 184);
            UserConfirmation_Label_1.Location = new Point(163, 184);
            UserConfirmation_Label_1.Name = "UserConfirmation_Label_1";
            UserConfirmation_Label_1.Size = new Size(194, 15);
            UserConfirmation_Label_1.TabIndex = 2;
            UserConfirmation_Label_1.Text = "Enter the Special ID of the user";
            // 
            // UserConfirmation_TextBox_UserConfirmation
            // 
            UserConfirmation_TextBox_UserConfirmation.BackColor = Color.FromArgb(38, 38, 60);
            UserConfirmation_TextBox_UserConfirmation.BorderStyle = BorderStyle.FixedSingle;
            UserConfirmation_TextBox_UserConfirmation.Font = new Font("Segoe UI", 9.5F);
            UserConfirmation_TextBox_UserConfirmation.ForeColor = Color.FromArgb(226, 232, 240);
            UserConfirmation_TextBox_UserConfirmation.Location = new Point(163, 212);
            UserConfirmation_TextBox_UserConfirmation.Name = "UserConfirmation_TextBox_UserConfirmation";
            UserConfirmation_TextBox_UserConfirmation.PlaceholderText = "Special User ID...";
            UserConfirmation_TextBox_UserConfirmation.Size = new Size(340, 24);
            UserConfirmation_TextBox_UserConfirmation.TabIndex = 1;
            // 
            // UserConfirmation_Button_Connect
            // 
            UserConfirmation_Button_Connect.BackColor = Color.FromArgb(99, 102, 241);
            UserConfirmation_Button_Connect.Cursor = Cursors.Hand;
            UserConfirmation_Button_Connect.FlatAppearance.BorderColor = Color.FromArgb(99, 102, 241);
            UserConfirmation_Button_Connect.FlatStyle = FlatStyle.Flat;
            UserConfirmation_Button_Connect.Font = new Font("Segoe UI", 9.5F);
            UserConfirmation_Button_Connect.ForeColor = Color.White;
            UserConfirmation_Button_Connect.Location = new Point(263, 256);
            UserConfirmation_Button_Connect.Name = "UserConfirmation_Button_Connect";
            UserConfirmation_Button_Connect.Size = new Size(140, 34);
            UserConfirmation_Button_Connect.TabIndex = 0;
            UserConfirmation_Button_Connect.Text = "Connect";
            UserConfirmation_Button_Connect.UseVisualStyleBackColor = false;
            UserConfirmation_Button_Connect.Click += UserConfirmation_Button_Connect_Click;
            // 
            // UserConfirmation_RichBox_1
            // 
            UserConfirmation_RichBox_1.BackColor = Color.FromArgb(38, 38, 60);
            UserConfirmation_RichBox_1.BorderStyle = BorderStyle.FixedSingle;
            UserConfirmation_RichBox_1.Font = new Font("Consolas", 9F);
            UserConfirmation_RichBox_1.ForeColor = Color.FromArgb(226, 232, 240);
            UserConfirmation_RichBox_1.Location = new Point(676, 28);
            UserConfirmation_RichBox_1.Name = "UserConfirmation_RichBox_1";
            UserConfirmation_RichBox_1.ReadOnly = true;
            UserConfirmation_RichBox_1.Size = new Size(260, 394);
            UserConfirmation_RichBox_1.TabIndex = 3;
            UserConfirmation_RichBox_1.Text = resources.GetString("UserConfirmation_RichBox_1.Text");
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(18, 18, 30);
            ClientSize = new Size(950, 450);
            Controls.Add(UserConfirmation_GroupBox);
            Controls.Add(UserConfirmation_RichBox_1);
            Controls.Add(InstallerConnectionCode_Label_1);
            Controls.Add(InstallerConnectionCode_TextBox_ConnectionCode);
            Controls.Add(InstallerConnectionCode_Button_Confirm);
            Font = new Font("Segoe UI", 9.5F);
            MinimumSize = new Size(966, 489);
            Name = "Form1";
            Text = "Installer";
            UserConfirmation_GroupBox.ResumeLayout(false);
            UserConfirmation_GroupBox.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button InstallerConnectionCode_Button_Confirm;
        private TextBox InstallerConnectionCode_TextBox_ConnectionCode;
        private Label InstallerConnectionCode_Label_1;
        private GroupBox UserConfirmation_GroupBox;
        private RichTextBox UserConfirmation_RichBox_1;
        private Label UserConfirmation_Label_1;
        private TextBox UserConfirmation_TextBox_UserConfirmation;
        private Button UserConfirmation_Button_Connect;
        private Button UserConfirmation_Button_Back;
    }
}
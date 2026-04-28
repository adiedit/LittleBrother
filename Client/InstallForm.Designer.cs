using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace Client
{
    partial class InstallForm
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
            Install_Label_Title = new Label();
            Install_Label_Subtitle = new Label();
            Install_Panel_Divider1 = new Panel();
            Install_Label_Instructions_Header = new Label();
            Install_RichText_Instructions = new RichTextBox();
            Install_Panel_Divider2 = new Panel();
            Install_Label_Code_Header = new Label();
            Install_Label_Code_Subtitle = new Label();
            Install_Button_GenerateCode = new Button();
            Install_TextBox_Code = new TextBox();
            Install_Button_CopyCode = new Button();
            Install_Label_CodeStatus = new Label();
            Install_Label_AgentName = new Label();
            Install_TextBox_AgentName = new TextBox();
            Install_Button_Close = new Button();
            SuspendLayout();
            // 
            // Install_Label_Title
            // 
            Install_Label_Title.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            Install_Label_Title.ForeColor = Color.FromArgb(226, 232, 240);
            Install_Label_Title.Location = new Point(24, 24);
            Install_Label_Title.Name = "Install_Label_Title";
            Install_Label_Title.Size = new Size(552, 24);
            Install_Label_Title.TabIndex = 0;
            Install_Label_Title.Text = "Install Agent";
            // 
            // Install_Label_Subtitle
            // 
            Install_Label_Subtitle.Font = new Font("Segoe UI", 8.5F);
            Install_Label_Subtitle.ForeColor = Color.FromArgb(100, 116, 139);
            Install_Label_Subtitle.Location = new Point(24, 50);
            Install_Label_Subtitle.Name = "Install_Label_Subtitle";
            Install_Label_Subtitle.Size = new Size(552, 16);
            Install_Label_Subtitle.TabIndex = 1;
            Install_Label_Subtitle.Text = "Follow the steps below, then generate a connection code for authentication";
            // 
            // Install_Panel_Divider1
            // 
            Install_Panel_Divider1.BackColor = Color.FromArgb(38, 38, 60);
            Install_Panel_Divider1.Location = new Point(24, 76);
            Install_Panel_Divider1.Name = "Install_Panel_Divider1";
            Install_Panel_Divider1.Size = new Size(552, 1);
            Install_Panel_Divider1.TabIndex = 2;
            // 
            // Install_Label_Instructions_Header
            // 
            Install_Label_Instructions_Header.AutoSize = true;
            Install_Label_Instructions_Header.Font = new Font("Segoe UI", 7.5F, FontStyle.Bold);
            Install_Label_Instructions_Header.ForeColor = Color.FromArgb(99, 102, 241);
            Install_Label_Instructions_Header.Location = new Point(24, 90);
            Install_Label_Instructions_Header.Name = "Install_Label_Instructions_Header";
            Install_Label_Instructions_Header.Size = new Size(152, 12);
            Install_Label_Instructions_Header.TabIndex = 3;
            Install_Label_Instructions_Header.Text = "INSTALLATION INSTRUCTIONS";
            // 
            // Install_RichText_Instructions
            // 
            Install_RichText_Instructions.BackColor = Color.FromArgb(38, 38, 60);
            Install_RichText_Instructions.BorderStyle = BorderStyle.FixedSingle;
            Install_RichText_Instructions.Font = new Font("Segoe UI", 9.5F);
            Install_RichText_Instructions.ForeColor = Color.FromArgb(226, 232, 240);
            Install_RichText_Instructions.Location = new Point(24, 112);
            Install_RichText_Instructions.Name = "Install_RichText_Instructions";
            Install_RichText_Instructions.ReadOnly = true;
            Install_RichText_Instructions.ScrollBars = RichTextBoxScrollBars.Vertical;
            Install_RichText_Instructions.Size = new Size(552, 260);
            Install_RichText_Instructions.TabIndex = 4;
            Install_RichText_Instructions.Text = "";
            // 
            // Install_Panel_Divider2
            // 
            Install_Panel_Divider2.BackColor = Color.FromArgb(38, 38, 60);
            Install_Panel_Divider2.Location = new Point(24, 456);
            Install_Panel_Divider2.Name = "Install_Panel_Divider2";
            Install_Panel_Divider2.Size = new Size(552, 1);
            Install_Panel_Divider2.TabIndex = 5;
            // 
            // Install_Label_Code_Header
            // 
            Install_Label_Code_Header.AutoSize = true;
            Install_Label_Code_Header.Font = new Font("Segoe UI", 7.5F, FontStyle.Bold);
            Install_Label_Code_Header.ForeColor = Color.FromArgb(99, 102, 241);
            Install_Label_Code_Header.Location = new Point(24, 470);
            Install_Label_Code_Header.Name = "Install_Label_Code_Header";
            Install_Label_Code_Header.Size = new Size(100, 12);
            Install_Label_Code_Header.TabIndex = 8;
            Install_Label_Code_Header.Text = "CONNECTION CODE";
            // 
            // Install_Label_Code_Subtitle
            // 
            Install_Label_Code_Subtitle.Font = new Font("Segoe UI", 8.5F);
            Install_Label_Code_Subtitle.ForeColor = Color.FromArgb(100, 116, 139);
            Install_Label_Code_Subtitle.Location = new Point(24, 490);
            Install_Label_Code_Subtitle.Name = "Install_Label_Code_Subtitle";
            Install_Label_Code_Subtitle.Size = new Size(552, 16);
            Install_Label_Code_Subtitle.TabIndex = 9;
            Install_Label_Code_Subtitle.Text = "Generate a one-time code and enter it into the installer on the target machine";
            // 
            // Install_Button_GenerateCode
            // 
            Install_Button_GenerateCode.BackColor = Color.FromArgb(99, 102, 241);
            Install_Button_GenerateCode.Cursor = Cursors.Hand;
            Install_Button_GenerateCode.FlatAppearance.BorderColor = Color.FromArgb(99, 102, 241);
            Install_Button_GenerateCode.FlatStyle = FlatStyle.Flat;
            Install_Button_GenerateCode.Font = new Font("Segoe UI", 9.5F);
            Install_Button_GenerateCode.ForeColor = Color.White;
            Install_Button_GenerateCode.Location = new Point(24, 516);
            Install_Button_GenerateCode.Name = "Install_Button_GenerateCode";
            Install_Button_GenerateCode.Size = new Size(170, 34);
            Install_Button_GenerateCode.TabIndex = 10;
            Install_Button_GenerateCode.Text = "Generate Code";
            Install_Button_GenerateCode.UseVisualStyleBackColor = false;
            Install_Button_GenerateCode.Click += Install_Button_GenerateCode_Click;
            // 
            // Install_TextBox_Code
            // 
            Install_TextBox_Code.BackColor = Color.FromArgb(38, 38, 60);
            Install_TextBox_Code.BorderStyle = BorderStyle.FixedSingle;
            Install_TextBox_Code.Font = new Font("Consolas", 12F, FontStyle.Bold);
            Install_TextBox_Code.ForeColor = Color.FromArgb(99, 102, 241);
            Install_TextBox_Code.Location = new Point(24, 562);
            Install_TextBox_Code.Name = "Install_TextBox_Code";
            Install_TextBox_Code.ReadOnly = true;
            Install_TextBox_Code.Size = new Size(448, 26);
            Install_TextBox_Code.TabIndex = 11;
            Install_TextBox_Code.TextAlign = HorizontalAlignment.Center;
            Install_TextBox_Code.Visible = false;
            // 
            // Install_Button_CopyCode
            // 
            Install_Button_CopyCode.BackColor = Color.FromArgb(38, 38, 60);
            Install_Button_CopyCode.Cursor = Cursors.Hand;
            Install_Button_CopyCode.FlatAppearance.BorderColor = Color.FromArgb(55, 55, 85);
            Install_Button_CopyCode.FlatStyle = FlatStyle.Flat;
            Install_Button_CopyCode.Font = new Font("Segoe UI", 9F);
            Install_Button_CopyCode.ForeColor = Color.FromArgb(226, 232, 240);
            Install_Button_CopyCode.Location = new Point(480, 562);
            Install_Button_CopyCode.Name = "Install_Button_CopyCode";
            Install_Button_CopyCode.Size = new Size(96, 26);
            Install_Button_CopyCode.TabIndex = 12;
            Install_Button_CopyCode.Text = "Copy";
            Install_Button_CopyCode.UseVisualStyleBackColor = false;
            Install_Button_CopyCode.Visible = false;
            Install_Button_CopyCode.Click += Install_Button_CopyCode_Click;
            // 
            // Install_Label_CodeStatus
            // 
            Install_Label_CodeStatus.Font = new Font("Segoe UI", 8.5F);
            Install_Label_CodeStatus.ForeColor = Color.FromArgb(100, 116, 139);
            Install_Label_CodeStatus.Location = new Point(24, 598);
            Install_Label_CodeStatus.Name = "Install_Label_CodeStatus";
            Install_Label_CodeStatus.Size = new Size(552, 18);
            Install_Label_CodeStatus.TabIndex = 13;
            Install_Label_CodeStatus.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // Install_Label_AgentName
            // 
            Install_Label_AgentName.AutoSize = true;
            Install_Label_AgentName.Font = new Font("Segoe UI", 7.5F, FontStyle.Bold);
            Install_Label_AgentName.ForeColor = Color.FromArgb(99, 102, 241);
            Install_Label_AgentName.Location = new Point(24, 400);
            Install_Label_AgentName.Name = "Install_Label_AgentName";
            Install_Label_AgentName.Size = new Size(71, 12);
            Install_Label_AgentName.TabIndex = 6;
            Install_Label_AgentName.Text = "AGENT NAME";
            // 
            // Install_TextBox_AgentName
            // 
            Install_TextBox_AgentName.BackColor = Color.FromArgb(38, 38, 60);
            Install_TextBox_AgentName.BorderStyle = BorderStyle.FixedSingle;
            Install_TextBox_AgentName.Font = new Font("Segoe UI", 9.5F);
            Install_TextBox_AgentName.ForeColor = Color.FromArgb(226, 232, 240);
            Install_TextBox_AgentName.Location = new Point(24, 420);
            Install_TextBox_AgentName.MaxLength = 30;
            Install_TextBox_AgentName.Name = "Install_TextBox_AgentName";
            Install_TextBox_AgentName.PlaceholderText = "Enter a name for this agent...";
            Install_TextBox_AgentName.Size = new Size(552, 24);
            Install_TextBox_AgentName.TabIndex = 7;
            // 
            // Install_Button_Close
            // 
            Install_Button_Close.BackColor = Color.FromArgb(38, 38, 60);
            Install_Button_Close.Cursor = Cursors.Hand;
            Install_Button_Close.FlatAppearance.BorderColor = Color.FromArgb(55, 55, 85);
            Install_Button_Close.FlatStyle = FlatStyle.Flat;
            Install_Button_Close.Font = new Font("Segoe UI", 9.5F);
            Install_Button_Close.ForeColor = Color.FromArgb(226, 232, 240);
            Install_Button_Close.Location = new Point(452, 636);
            Install_Button_Close.Name = "Install_Button_Close";
            Install_Button_Close.Size = new Size(124, 34);
            Install_Button_Close.TabIndex = 14;
            Install_Button_Close.Text = "Close";
            Install_Button_Close.UseVisualStyleBackColor = false;
            Install_Button_Close.Click += Install_Button_Close_Click;
            // 
            // InstallForm
            // 
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(18, 18, 30);
            ClientSize = new Size(600, 690);
            Controls.Add(Install_Label_Title);
            Controls.Add(Install_Label_Subtitle);
            Controls.Add(Install_Panel_Divider1);
            Controls.Add(Install_Label_Instructions_Header);
            Controls.Add(Install_RichText_Instructions);
            Controls.Add(Install_Panel_Divider2);
            Controls.Add(Install_Label_Code_Header);
            Controls.Add(Install_Label_Code_Subtitle);
            Controls.Add(Install_Label_AgentName);
            Controls.Add(Install_TextBox_AgentName);
            Controls.Add(Install_Button_GenerateCode);
            Controls.Add(Install_TextBox_Code);
            Controls.Add(Install_Button_CopyCode);
            Controls.Add(Install_Label_CodeStatus);
            Controls.Add(Install_Button_Close);
            Font = new Font("Segoe UI", 9.5F);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "InstallForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Install Agent";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label Install_Label_Title;
        private Label Install_Label_Subtitle;
        private Panel Install_Panel_Divider1;
        private Label Install_Label_Instructions_Header;
        private RichTextBox Install_RichText_Instructions;
        private Panel Install_Panel_Divider2;
        private Label Install_Label_Code_Header;
        private Label Install_Label_Code_Subtitle;
        private Button Install_Button_GenerateCode;
        private TextBox Install_TextBox_Code;
        private Button Install_Button_CopyCode;
        private Label Install_Label_AgentName;
        private TextBox Install_TextBox_AgentName;
        private Label Install_Label_CodeStatus;
        private Button Install_Button_Close;
    }
}
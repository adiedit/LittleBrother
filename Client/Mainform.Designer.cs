using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace Client
{
    partial class Mainform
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
            Main_Panel_Sidebar = new Panel();
            Main_Label_AppTitle = new Label();
            Main_Label_WelcomeUser = new Label();
            Main_Panel_SidebarDivider1 = new Panel();
            Main_Label_Section_Account = new Label();
            Main_Label_Username_Key = new Label();
            Main_Label_Username_Value = new Label();
            Main_Label_Status_Key = new Label();
            Main_Label_Status_Value = new Label();
            Main_Panel_SidebarDivider2 = new Panel();
            Main_Label_Section_Actions = new Label();
            Main_Button_Refresh = new Button();
            Main_Button_AddAgent = new Button();
            Main_Button_RequestSupport = new Button();
            Main_Button_Disconnect = new Button();
            Main_Button_CopyClientId = new Button();
            Main_Panel_Content = new Panel();
            Main_Label_Content_Header = new Label();
            Main_Label_Content_Subtitle = new Label();
            Main_Panel_FilterRow = new Panel();
            Main_TextBox_Search = new TextBox();
            Main_Button_Search = new Button();
            Main_CheckBox_OnlineOnly = new CheckBox();
            Main_Panel_CardScroll = new Panel();
            Main_Panel_Sidebar.SuspendLayout();
            Main_Panel_Content.SuspendLayout();
            Main_Panel_FilterRow.SuspendLayout();
            SuspendLayout();
            // Main_Panel_Sidebar
            Main_Panel_Sidebar.BackColor = Color.FromArgb(28, 28, 45);
            Main_Panel_Sidebar.Controls.Add(Main_Label_AppTitle);
            Main_Panel_Sidebar.Controls.Add(Main_Label_WelcomeUser);
            Main_Panel_Sidebar.Controls.Add(Main_Panel_SidebarDivider1);
            Main_Panel_Sidebar.Controls.Add(Main_Label_Section_Account);
            Main_Panel_Sidebar.Controls.Add(Main_Label_Username_Key);
            Main_Panel_Sidebar.Controls.Add(Main_Label_Username_Value);
            Main_Panel_Sidebar.Controls.Add(Main_Label_Status_Key);
            Main_Panel_Sidebar.Controls.Add(Main_Label_Status_Value);
            Main_Panel_Sidebar.Controls.Add(Main_Panel_SidebarDivider2);
            Main_Panel_Sidebar.Controls.Add(Main_Label_Section_Actions);
            Main_Panel_Sidebar.Controls.Add(Main_Button_Refresh);
            Main_Panel_Sidebar.Controls.Add(Main_Button_AddAgent);
            Main_Panel_Sidebar.Controls.Add(Main_Button_RequestSupport);
            Main_Panel_Sidebar.Controls.Add(Main_Button_Disconnect);
            Main_Panel_Sidebar.Controls.Add(Main_Button_CopyClientId);
            Main_Panel_Sidebar.Location = new Point(0, 0);
            Main_Panel_Sidebar.Name = "Main_Panel_Sidebar";
            Main_Panel_Sidebar.Size = new Size(220, 800);
            Main_Panel_Sidebar.TabIndex = 0;
            // Main_Label_AppTitle
            Main_Label_AppTitle.Font = new System.Drawing.Font("Segoe UI", 13F, FontStyle.Bold);
            Main_Label_AppTitle.ForeColor = Color.FromArgb(99, 102, 241);
            Main_Label_AppTitle.Location = new Point(16, 24);
            Main_Label_AppTitle.Name = "Main_Label_AppTitle";
            Main_Label_AppTitle.Size = new Size(188, 26);
            Main_Label_AppTitle.TabIndex = 0;
            Main_Label_AppTitle.Text = "LittleBrother";
            // Main_Label_WelcomeUser
            Main_Label_WelcomeUser.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            Main_Label_WelcomeUser.ForeColor = Color.FromArgb(100, 116, 139);
            Main_Label_WelcomeUser.Location = new Point(16, 52);
            Main_Label_WelcomeUser.Name = "Main_Label_WelcomeUser";
            Main_Label_WelcomeUser.Size = new Size(188, 16);
            Main_Label_WelcomeUser.TabIndex = 1;
            Main_Label_WelcomeUser.Text = "Welcome back";
            // Main_Panel_SidebarDivider1
            Main_Panel_SidebarDivider1.BackColor = Color.FromArgb(38, 38, 60);
            Main_Panel_SidebarDivider1.Location = new Point(16, 78);
            Main_Panel_SidebarDivider1.Name = "Main_Panel_SidebarDivider1";
            Main_Panel_SidebarDivider1.Size = new Size(188, 1);
            Main_Panel_SidebarDivider1.TabIndex = 2;
            // Main_Label_Section_Account
            Main_Label_Section_Account.AutoSize = true;
            Main_Label_Section_Account.Font = new System.Drawing.Font("Segoe UI", 7.5F, FontStyle.Bold);
            Main_Label_Section_Account.ForeColor = Color.FromArgb(99, 102, 241);
            Main_Label_Section_Account.Location = new Point(16, 92);
            Main_Label_Section_Account.Name = "Main_Label_Section_Account";
            Main_Label_Section_Account.TabIndex = 3;
            Main_Label_Section_Account.Text = "ACCOUNT";
            // Main_Label_Username_Key
            Main_Label_Username_Key.AutoSize = true;
            Main_Label_Username_Key.Font = new System.Drawing.Font("Segoe UI", 8F, FontStyle.Bold);
            Main_Label_Username_Key.ForeColor = Color.FromArgb(100, 116, 139);
            Main_Label_Username_Key.Location = new Point(16, 114);
            Main_Label_Username_Key.Name = "Main_Label_Username_Key";
            Main_Label_Username_Key.TabIndex = 4;
            Main_Label_Username_Key.Text = "User";
            // Main_Label_Username_Value
            Main_Label_Username_Value.Font = new System.Drawing.Font("Segoe UI", 9F);
            Main_Label_Username_Value.ForeColor = Color.FromArgb(226, 232, 240);
            Main_Label_Username_Value.Location = new Point(80, 114);
            Main_Label_Username_Value.Name = "Main_Label_Username_Value";
            Main_Label_Username_Value.Size = new Size(124, 16);
            Main_Label_Username_Value.TabIndex = 5;
            // Main_Label_Status_Key
            Main_Label_Status_Key.AutoSize = true;
            Main_Label_Status_Key.Font = new System.Drawing.Font("Segoe UI", 8F, FontStyle.Bold);
            Main_Label_Status_Key.ForeColor = Color.FromArgb(100, 116, 139);
            Main_Label_Status_Key.Location = new Point(16, 138);
            Main_Label_Status_Key.Name = "Main_Label_Status_Key";
            Main_Label_Status_Key.TabIndex = 6;
            Main_Label_Status_Key.Text = "Client ID";
            // Main_Label_Status_Value
            Main_Label_Status_Value.Font = new System.Drawing.Font("Segoe UI", 7.5F);
            Main_Label_Status_Value.ForeColor = Color.FromArgb(226, 232, 240);
            Main_Label_Status_Value.Location = new Point(16, 152);
            Main_Label_Status_Value.Name = "Main_Label_Status_Value";
            Main_Label_Status_Value.Size = new Size(188, 16);
            Main_Label_Status_Value.TabIndex = 7;
            Main_Label_Status_Value.Text = "Connected";
            // Main_Button_CopyClientId
            Main_Button_CopyClientId.BackColor = Color.FromArgb(38, 38, 60);
            Main_Button_CopyClientId.Cursor = Cursors.Hand;
            Main_Button_CopyClientId.FlatAppearance.BorderColor = Color.FromArgb(55, 55, 85);
            Main_Button_CopyClientId.FlatStyle = FlatStyle.Flat;
            Main_Button_CopyClientId.Font = new System.Drawing.Font("Segoe UI", 7F);
            Main_Button_CopyClientId.ForeColor = Color.FromArgb(148, 163, 184);
            Main_Button_CopyClientId.Location = new Point(16, 170);
            Main_Button_CopyClientId.Name = "Main_Button_CopyClientId";
            Main_Button_CopyClientId.Size = new Size(188, 20);
            Main_Button_CopyClientId.TabIndex = 14;
            Main_Button_CopyClientId.Text = "Copy Client ID";
            Main_Button_CopyClientId.UseVisualStyleBackColor = false;
            Main_Button_CopyClientId.Click += Main_Button_CopyClientId_Click;
            // Main_Panel_SidebarDivider2
            Main_Panel_SidebarDivider2.BackColor = Color.FromArgb(38, 38, 60);
            Main_Panel_SidebarDivider2.Location = new Point(16, 196);
            Main_Panel_SidebarDivider2.Name = "Main_Panel_SidebarDivider2";
            Main_Panel_SidebarDivider2.Size = new Size(188, 1);
            Main_Panel_SidebarDivider2.TabIndex = 8;
            // Main_Label_Section_Actions
            Main_Label_Section_Actions.AutoSize = true;
            Main_Label_Section_Actions.Font = new System.Drawing.Font("Segoe UI", 7.5F, FontStyle.Bold);
            Main_Label_Section_Actions.ForeColor = Color.FromArgb(99, 102, 241);
            Main_Label_Section_Actions.Location = new Point(16, 210);
            Main_Label_Section_Actions.Name = "Main_Label_Section_Actions";
            Main_Label_Section_Actions.TabIndex = 9;
            Main_Label_Section_Actions.Text = "ACTIONS";
            // Main_Button_Refresh
            Main_Button_Refresh.BackColor = Color.FromArgb(38, 38, 60);
            Main_Button_Refresh.Cursor = Cursors.Hand;
            Main_Button_Refresh.FlatAppearance.BorderColor = Color.FromArgb(55, 55, 85);
            Main_Button_Refresh.FlatStyle = FlatStyle.Flat;
            Main_Button_Refresh.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            Main_Button_Refresh.ForeColor = Color.FromArgb(226, 232, 240);
            Main_Button_Refresh.Location = new Point(16, 234);
            Main_Button_Refresh.Name = "Main_Button_Refresh";
            Main_Button_Refresh.Size = new Size(188, 34);
            Main_Button_Refresh.TabIndex = 10;
            Main_Button_Refresh.Text = "Refresh Agents";
            Main_Button_Refresh.UseVisualStyleBackColor = false;
            Main_Button_Refresh.Click += Main_Button_Refresh_Click;
            // Main_Button_AddAgent
            Main_Button_AddAgent.BackColor = Color.FromArgb(99, 102, 241);
            Main_Button_AddAgent.Cursor = Cursors.Hand;
            Main_Button_AddAgent.FlatAppearance.BorderColor = Color.FromArgb(99, 102, 241);
            Main_Button_AddAgent.FlatStyle = FlatStyle.Flat;
            Main_Button_AddAgent.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            Main_Button_AddAgent.ForeColor = Color.White;
            Main_Button_AddAgent.Location = new Point(16, 278);
            Main_Button_AddAgent.Name = "Main_Button_AddAgent";
            Main_Button_AddAgent.Size = new Size(188, 34);
            Main_Button_AddAgent.TabIndex = 11;
            Main_Button_AddAgent.Text = "+ Add Agent";
            Main_Button_AddAgent.UseVisualStyleBackColor = false;
            Main_Button_AddAgent.Click += Main_Button_AddAgent_Click;
            // Main_Button_RequestSupport
            Main_Button_RequestSupport.BackColor = Color.FromArgb(38, 38, 60);
            Main_Button_RequestSupport.Cursor = Cursors.Hand;
            Main_Button_RequestSupport.FlatAppearance.BorderColor = Color.FromArgb(55, 55, 85);
            Main_Button_RequestSupport.FlatStyle = FlatStyle.Flat;
            Main_Button_RequestSupport.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            Main_Button_RequestSupport.ForeColor = Color.FromArgb(226, 232, 240);
            Main_Button_RequestSupport.Location = new Point(16, 322);
            Main_Button_RequestSupport.Name = "Main_Button_RequestSupport";
            Main_Button_RequestSupport.Size = new Size(188, 34);
            Main_Button_RequestSupport.TabIndex = 12;
            Main_Button_RequestSupport.Text = "Request Support";
            Main_Button_RequestSupport.UseVisualStyleBackColor = false;
            Main_Button_RequestSupport.Click += Main_Button_RequestSupport_Click;
            // Main_Button_Disconnect
            Main_Button_Disconnect.BackColor = Color.FromArgb(239, 68, 68);
            Main_Button_Disconnect.Cursor = Cursors.Hand;
            Main_Button_Disconnect.FlatAppearance.BorderColor = Color.FromArgb(239, 68, 68);
            Main_Button_Disconnect.FlatStyle = FlatStyle.Flat;
            Main_Button_Disconnect.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            Main_Button_Disconnect.ForeColor = Color.White;
            Main_Button_Disconnect.Location = new Point(16, 750);
            Main_Button_Disconnect.Name = "Main_Button_Disconnect";
            Main_Button_Disconnect.Size = new Size(188, 34);
            Main_Button_Disconnect.TabIndex = 13;
            Main_Button_Disconnect.Text = "Disconnect";
            Main_Button_Disconnect.UseVisualStyleBackColor = false;
            Main_Button_Disconnect.Click += Main_Button_Disconnect_Click;
            // Main_Panel_Content
            Main_Panel_Content.BackColor = Color.FromArgb(18, 18, 30);
            Main_Panel_Content.Controls.Add(Main_Label_Content_Header);
            Main_Panel_Content.Controls.Add(Main_Label_Content_Subtitle);
            Main_Panel_Content.Controls.Add(Main_Panel_FilterRow);
            Main_Panel_Content.Controls.Add(Main_Panel_CardScroll);
            Main_Panel_Content.Location = new Point(221, 0);
            Main_Panel_Content.Name = "Main_Panel_Content";
            Main_Panel_Content.Size = new Size(1059, 800);
            Main_Panel_Content.TabIndex = 1;
            // Main_Label_Content_Header
            Main_Label_Content_Header.Font = new System.Drawing.Font("Segoe UI", 13F, FontStyle.Bold);
            Main_Label_Content_Header.ForeColor = Color.FromArgb(226, 232, 240);
            Main_Label_Content_Header.Location = new Point(24, 24);
            Main_Label_Content_Header.Name = "Main_Label_Content_Header";
            Main_Label_Content_Header.Size = new Size(600, 26);
            Main_Label_Content_Header.TabIndex = 0;
            Main_Label_Content_Header.Text = "Agents";
            // Main_Label_Content_Subtitle
            Main_Label_Content_Subtitle.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            Main_Label_Content_Subtitle.ForeColor = Color.FromArgb(100, 116, 139);
            Main_Label_Content_Subtitle.Location = new Point(24, 52);
            Main_Label_Content_Subtitle.Name = "Main_Label_Content_Subtitle";
            Main_Label_Content_Subtitle.Size = new Size(700, 16);
            Main_Label_Content_Subtitle.TabIndex = 1;
            Main_Label_Content_Subtitle.Text = "All registered agents on your account";
            // Main_Panel_FilterRow
            Main_Panel_FilterRow.BackColor = Color.FromArgb(18, 18, 30);
            Main_Panel_FilterRow.Controls.Add(Main_TextBox_Search);
            Main_Panel_FilterRow.Controls.Add(Main_Button_Search);
            Main_Panel_FilterRow.Controls.Add(Main_CheckBox_OnlineOnly);
            Main_Panel_FilterRow.Location = new Point(24, 78);
            Main_Panel_FilterRow.Name = "Main_Panel_FilterRow";
            Main_Panel_FilterRow.Size = new Size(1011, 34);
            Main_Panel_FilterRow.TabIndex = 2;
            // Main_TextBox_Search
            Main_TextBox_Search.BackColor = Color.FromArgb(38, 38, 60);
            Main_TextBox_Search.BorderStyle = BorderStyle.FixedSingle;
            Main_TextBox_Search.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            Main_TextBox_Search.ForeColor = Color.FromArgb(226, 232, 240);
            Main_TextBox_Search.Location = new Point(0, 5);
            Main_TextBox_Search.Name = "Main_TextBox_Search";
            Main_TextBox_Search.PlaceholderText = "Search agents...";
            Main_TextBox_Search.Size = new Size(280, 24);
            Main_TextBox_Search.TabIndex = 0;
            // Main_Button_Search
            Main_Button_Search.BackColor = Color.FromArgb(99, 102, 241);
            Main_Button_Search.Cursor = Cursors.Hand;
            Main_Button_Search.FlatAppearance.BorderColor = Color.FromArgb(99, 102, 241);
            Main_Button_Search.FlatStyle = FlatStyle.Flat;
            Main_Button_Search.Font = new System.Drawing.Font("Segoe UI", 9F);
            Main_Button_Search.ForeColor = Color.White;
            Main_Button_Search.Location = new Point(288, 4);
            Main_Button_Search.Name = "Main_Button_Search";
            Main_Button_Search.Size = new Size(72, 26);
            Main_Button_Search.TabIndex = 1;
            Main_Button_Search.Text = "Search";
            Main_Button_Search.UseVisualStyleBackColor = false;
            Main_Button_Search.Click += Main_Button_Search_Click;
            // Main_CheckBox_OnlineOnly
            Main_CheckBox_OnlineOnly.AutoSize = true;
            Main_CheckBox_OnlineOnly.BackColor = Color.Transparent;
            Main_CheckBox_OnlineOnly.Font = new System.Drawing.Font("Segoe UI", 9F);
            Main_CheckBox_OnlineOnly.ForeColor = Color.FromArgb(148, 163, 184);
            Main_CheckBox_OnlineOnly.Location = new Point(374, 8);
            Main_CheckBox_OnlineOnly.Name = "Main_CheckBox_OnlineOnly";
            Main_CheckBox_OnlineOnly.Size = new Size(87, 19);
            Main_CheckBox_OnlineOnly.TabIndex = 2;
            Main_CheckBox_OnlineOnly.Text = "Online only";
            Main_CheckBox_OnlineOnly.UseVisualStyleBackColor = false;
            Main_CheckBox_OnlineOnly.CheckedChanged += Main_CheckBox_OnlineOnly_CheckedChanged;
            // Main_Panel_CardScroll
            Main_Panel_CardScroll.AutoScroll = true;
            Main_Panel_CardScroll.BackColor = Color.FromArgb(18, 18, 30);
            Main_Panel_CardScroll.Location = new Point(24, 122);
            Main_Panel_CardScroll.Name = "Main_Panel_CardScroll";
            Main_Panel_CardScroll.Size = new Size(1011, 662);
            Main_Panel_CardScroll.TabIndex = 3;
            // Mainform
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(18, 18, 30);
            ClientSize = new Size(1280, 800);
            Controls.Add(Main_Panel_Sidebar);
            Controls.Add(Main_Panel_Content);
            Font = new System.Drawing.Font("Segoe UI", 9.5F);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "Mainform";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "LittleBrother — Agents";
            Main_Panel_Sidebar.ResumeLayout(false);
            Main_Panel_Sidebar.PerformLayout();
            Main_Panel_Content.ResumeLayout(false);
            Main_Panel_FilterRow.ResumeLayout(false);
            Main_Panel_FilterRow.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel Main_Panel_Sidebar;
        private Label Main_Label_AppTitle;
        private Label Main_Label_WelcomeUser;
        private Panel Main_Panel_SidebarDivider1;
        private Label Main_Label_Section_Account;
        private Label Main_Label_Username_Key;
        private Label Main_Label_Username_Value;
        private Label Main_Label_Status_Key;
        private Label Main_Label_Status_Value;
        private Panel Main_Panel_SidebarDivider2;
        private Label Main_Label_Section_Actions;
        private Button Main_Button_Refresh;
        private Button Main_Button_AddAgent;
        private Button Main_Button_RequestSupport;
        private Button Main_Button_Disconnect;
        private Button Main_Button_CopyClientId;
        private Panel Main_Panel_Content;
        private Label Main_Label_Content_Header;
        private Label Main_Label_Content_Subtitle;
        private Panel Main_Panel_FilterRow;
        private TextBox Main_TextBox_Search;
        private Button Main_Button_Search;
        private CheckBox Main_CheckBox_OnlineOnly;
        private Panel Main_Panel_CardScroll;
    }
}
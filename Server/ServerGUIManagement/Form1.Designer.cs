namespace ServerGUIManagement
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
            SessionID_GroupBox = new GroupBox();
            SessionID_errorText = new Label();
            Label_SessionID = new Label();
            Button_SessonID = new Button();
            TextBox_SessionID = new TextBox();
            GroupBox_ManagerLogin = new GroupBox();
            LoginManager_Password_TextBox = new TextBox();
            ManagerLogin_Username_TextBox = new TextBox();
            LoginManager_Button = new Button();
            LoginManager_Error_Label = new Label();
            ManagerLogin_Password_Label = new Label();
            LoginManager_UsernameLabel = new Label();
            AdminMainPage_GroupBox = new GroupBox();
            BasicUserInfo_GroupBox = new GroupBox();
            AgentList_GroupBox = new GroupBox();
            AgentInfo_GroupBox = new GroupBox();
            AgentMessageSpliter_GroupBox = new GroupBox();
            AgentRule_GroupBox = new GroupBox();
            AgentCommand_GroupBox = new GroupBox();
            AgentCommand_Label_ID = new Label();
            label4 = new Label();
            Command = new Label();
            AgentCommand_RichBox_LastOutput = new RichTextBox();
            AgentCommand_RichText_LastCommand = new RichTextBox();
            label2 = new Label();
            AgentCommand_ListBox_CommandList = new ListBox();
            AgentCommand_RichText_Guide = new RichTextBox();
            AgentCommand_Button_Back = new Button();
            label6 = new Label();
            AgentCommand_RichText_Command = new RichTextBox();
            AgentCommand_Button_Send = new Button();
            AgentRule_Label_CreatedTime = new Label();
            AgentRule_Label_3 = new Label();
            AgentRule_Label_ID = new Label();
            AgentRule_Label_2 = new Label();
            AgentRule_RichText_Functions = new RichTextBox();
            AgentRule_Button_Back = new Button();
            AgentRule_Label_1 = new Label();
            AgentRule_RichText_CurrentRule = new RichTextBox();
            AgentRule_Button_Edit = new Button();
            AgentMessageSpliter_Button_Refresh = new Button();
            AgentMessageSpliter_Button_Back = new Button();
            AgentMessageSpliter_Label_1 = new Label();
            AgentMessageSpliter_Label_ID = new Label();
            AgentMessageSpliter_Label_2 = new Label();
            AgentMessageSpliter_Label_Condition = new Label();
            AgentMessageSpliter_Label_3 = new Label();
            AgentMessageSpliter_Label_ReceivedTime = new Label();
            AgentMessageSpliter_Label_MessageType = new Label();
            AgentMessageSpliter_RichTextBox_Message = new RichTextBox();
            AgentMessageSpliter_ListBox = new ListBox();
            AgentMessageSpliter_Button_Delete = new Button();
            AgentInfo_TextBox_ChangeClient = new TextBox();
            AgentInfo_Button_Change = new Button();
            AgentInfo_Label_CurrentVersion = new Label();
            AgentInfo_Label_ConnectionState = new Label();
            AgentInfo_Label_ConnectedClient = new Label();
            AgentInfo_Label_Name = new Label();
            AgentInfo_Button_Back = new Button();
            AgentInfo_Button_Processes = new Button();
            AgentInfo_Button_Passwords = new Button();
            AgentInfo_Button_Keylogs = new Button();
            AgentInfo_Button_Rules = new Button();
            AgentInfo_Button_Screenshots = new Button();
            AgentInfo_Button_BrowserHistory = new Button();
            AgentInfo_Button_Messages = new Button();
            AgentInfo_RichText_ProblemDescription = new RichTextBox();
            AgentInfo_RichText_Description = new RichTextBox();
            AgentInfo_Label_4 = new Label();
            AgentInfo_Label_5 = new Label();
            AgentInfo_Label_6 = new Label();
            AgentInfo_Label_3 = new Label();
            AgentInfo_Label_2 = new Label();
            AgentInfo_Label_1 = new Label();
            AgentInfo_Button_Commands = new Button();
            AgentList_Button_ResetFilter = new Button();
            AgentList_CheckBox_ByClientID = new CheckBox();
            AgentList_Button_Search = new Button();
            AgentList_TextBox_Search = new TextBox();
            AgentList_CheckBox_FilterIsOutdated = new CheckBox();
            AgentList_Label_3 = new Label();
            AgentList_CheckBox_FilterIsOnline = new CheckBox();
            AgentList_CheckBox_FilterRequireSupport = new CheckBox();
            AgentList_Button_Back = new Button();
            AgentList_Button_Refresh = new Button();
            AgentList_ListBox = new ListBox();
            BasicUserInfo_TextBox_ChangeLastName = new TextBox();
            BasicUserInfo_TextBox_ChangeFirstName = new TextBox();
            BasicUserInfo_TextBox_ChangeUsername = new TextBox();
            BasicUserInfo_TextBox_AddComputer = new TextBox();
            BasicUserInfo_Button_Remove = new Button();
            BasicUserInfo_Button_AddComputer = new Button();
            BasicUserInfo_Button_Change = new Button();
            BasicUserInfo_Label_6 = new Label();
            BasicUserInfo_Label_CreatedTime = new Label();
            BasicUserInfo_Label_5 = new Label();
            BasicUserInfo_Label_4 = new Label();
            BasicUserInfo_RichText = new RichTextBox();
            BasicUserInfo_Label_LastName = new Label();
            BasicUserInfo_Label_FirstName = new Label();
            BasicUserInfo_Label_Username = new Label();
            BasicUserInfo_Label_3 = new Label();
            BasicUserInfo_Label_2 = new Label();
            BasicUserInfo_Label_1 = new Label();
            BasicUserInfo_Button_BackToMainPage = new Button();
            BasicUserInfo_ListBox = new ListBox();
            AdminMainPage_AllUsers_ListBox = new ListBox();
            label1 = new Label();
            AdminMainPage_Label_1 = new Label();
            AdminMainPage_Label_2 = new Label();
            AdminMainPage_Label_3 = new Label();
            AdminMainPage_Label_OverallAgents = new Label();
            AdminMainPage_Label_OverallUsers = new Label();
            AdminMainPage_Label_NewestVersion = new Label();
            AdminMainPage_Button_Refresh = new Button();
            AdminMainPage_Button_AgentList = new Button();
            SessionID_GroupBox.SuspendLayout();
            GroupBox_ManagerLogin.SuspendLayout();
            AdminMainPage_GroupBox.SuspendLayout();
            BasicUserInfo_GroupBox.SuspendLayout();
            AgentList_GroupBox.SuspendLayout();
            AgentInfo_GroupBox.SuspendLayout();
            AgentMessageSpliter_GroupBox.SuspendLayout();
            AgentRule_GroupBox.SuspendLayout();
            AgentCommand_GroupBox.SuspendLayout();
            SuspendLayout();
            // 
            // SessionID_GroupBox
            // 
            SessionID_GroupBox.BackColor = Color.FromArgb(28, 28, 45);
            SessionID_GroupBox.Controls.Add(SessionID_errorText);
            SessionID_GroupBox.Controls.Add(Label_SessionID);
            SessionID_GroupBox.Controls.Add(Button_SessonID);
            SessionID_GroupBox.Controls.Add(TextBox_SessionID);
            SessionID_GroupBox.FlatStyle = FlatStyle.Flat;
            SessionID_GroupBox.Font = new Font("Segoe UI", 9F);
            SessionID_GroupBox.ForeColor = Color.FromArgb(148, 163, 184);
            SessionID_GroupBox.Location = new Point(400, 260);
            SessionID_GroupBox.Name = "SessionID_GroupBox";
            SessionID_GroupBox.Padding = new Padding(10);
            SessionID_GroupBox.Size = new Size(480, 260);
            SessionID_GroupBox.TabIndex = 0;
            SessionID_GroupBox.TabStop = false;
            SessionID_GroupBox.Text = "Authentication";
            // 
            // SessionID_errorText
            // 
            SessionID_errorText.Font = new Font("Segoe UI", 9F);
            SessionID_errorText.ForeColor = Color.FromArgb(251, 113, 133);
            SessionID_errorText.Location = new Point(20, 168);
            SessionID_errorText.Name = "SessionID_errorText";
            SessionID_errorText.Size = new Size(440, 40);
            SessionID_errorText.TabIndex = 3;
            SessionID_errorText.TextAlign = ContentAlignment.TopCenter;
            // 
            // Label_SessionID
            // 
            Label_SessionID.AutoSize = true;
            Label_SessionID.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            Label_SessionID.ForeColor = Color.FromArgb(148, 163, 184);
            Label_SessionID.Location = new Point(20, 36);
            Label_SessionID.Name = "Label_SessionID";
            Label_SessionID.Size = new Size(192, 15);
            Label_SessionID.TabIndex = 2;
            Label_SessionID.Text = "Enter your Session ID to continue";
            // 
            // Button_SessonID
            // 
            Button_SessonID.BackColor = Color.FromArgb(99, 102, 241);
            Button_SessonID.Cursor = Cursors.Hand;
            Button_SessonID.FlatAppearance.BorderColor = Color.FromArgb(99, 102, 241);
            Button_SessonID.FlatStyle = FlatStyle.Flat;
            Button_SessonID.Font = new Font("Segoe UI", 9.5F);
            Button_SessonID.ForeColor = Color.White;
            Button_SessonID.Location = new Point(170, 118);
            Button_SessonID.Name = "Button_SessonID";
            Button_SessonID.Size = new Size(140, 34);
            Button_SessonID.TabIndex = 1;
            Button_SessonID.Text = "Authenticate";
            Button_SessonID.UseVisualStyleBackColor = false;
            Button_SessonID.Click += Button_SessonID_Click;
            // 
            // TextBox_SessionID
            // 
            TextBox_SessionID.BackColor = Color.FromArgb(38, 38, 60);
            TextBox_SessionID.BorderStyle = BorderStyle.FixedSingle;
            TextBox_SessionID.Font = new Font("Segoe UI", 9.5F);
            TextBox_SessionID.ForeColor = Color.FromArgb(226, 232, 240);
            TextBox_SessionID.Location = new Point(20, 68);
            TextBox_SessionID.Name = "TextBox_SessionID";
            TextBox_SessionID.PlaceholderText = "Session ID...";
            TextBox_SessionID.Size = new Size(440, 24);
            TextBox_SessionID.TabIndex = 0;
            // 
            // GroupBox_ManagerLogin
            // 
            GroupBox_ManagerLogin.BackColor = Color.FromArgb(28, 28, 45);
            GroupBox_ManagerLogin.Controls.Add(LoginManager_Password_TextBox);
            GroupBox_ManagerLogin.Controls.Add(ManagerLogin_Username_TextBox);
            GroupBox_ManagerLogin.Controls.Add(LoginManager_Button);
            GroupBox_ManagerLogin.Controls.Add(LoginManager_Error_Label);
            GroupBox_ManagerLogin.Controls.Add(ManagerLogin_Password_Label);
            GroupBox_ManagerLogin.Controls.Add(LoginManager_UsernameLabel);
            GroupBox_ManagerLogin.FlatStyle = FlatStyle.Flat;
            GroupBox_ManagerLogin.Font = new Font("Segoe UI", 9F);
            GroupBox_ManagerLogin.ForeColor = Color.FromArgb(148, 163, 184);
            GroupBox_ManagerLogin.Location = new Point(430, 250);
            GroupBox_ManagerLogin.Name = "GroupBox_ManagerLogin";
            GroupBox_ManagerLogin.Padding = new Padding(10);
            GroupBox_ManagerLogin.Size = new Size(420, 300);
            GroupBox_ManagerLogin.TabIndex = 1;
            GroupBox_ManagerLogin.TabStop = false;
            GroupBox_ManagerLogin.Text = "Manager Login";
            GroupBox_ManagerLogin.Visible = false;
            // 
            // LoginManager_Password_TextBox
            // 
            LoginManager_Password_TextBox.BackColor = Color.FromArgb(38, 38, 60);
            LoginManager_Password_TextBox.BorderStyle = BorderStyle.FixedSingle;
            LoginManager_Password_TextBox.Font = new Font("Segoe UI", 9.5F);
            LoginManager_Password_TextBox.ForeColor = Color.FromArgb(226, 232, 240);
            LoginManager_Password_TextBox.Location = new Point(20, 124);
            LoginManager_Password_TextBox.MaxLength = 20;
            LoginManager_Password_TextBox.Name = "LoginManager_Password_TextBox";
            LoginManager_Password_TextBox.PasswordChar = '*';
            LoginManager_Password_TextBox.PlaceholderText = "Password...";
            LoginManager_Password_TextBox.Size = new Size(380, 24);
            LoginManager_Password_TextBox.TabIndex = 5;
            // 
            // ManagerLogin_Username_TextBox
            // 
            ManagerLogin_Username_TextBox.BackColor = Color.FromArgb(38, 38, 60);
            ManagerLogin_Username_TextBox.BorderStyle = BorderStyle.FixedSingle;
            ManagerLogin_Username_TextBox.Font = new Font("Segoe UI", 9.5F);
            ManagerLogin_Username_TextBox.ForeColor = Color.FromArgb(226, 232, 240);
            ManagerLogin_Username_TextBox.Location = new Point(20, 58);
            ManagerLogin_Username_TextBox.MaxLength = 20;
            ManagerLogin_Username_TextBox.Name = "ManagerLogin_Username_TextBox";
            ManagerLogin_Username_TextBox.PlaceholderText = "Username...";
            ManagerLogin_Username_TextBox.Size = new Size(380, 24);
            ManagerLogin_Username_TextBox.TabIndex = 4;
            // 
            // LoginManager_Button
            // 
            LoginManager_Button.BackColor = Color.FromArgb(99, 102, 241);
            LoginManager_Button.Cursor = Cursors.Hand;
            LoginManager_Button.FlatAppearance.BorderColor = Color.FromArgb(99, 102, 241);
            LoginManager_Button.FlatStyle = FlatStyle.Flat;
            LoginManager_Button.Font = new Font("Segoe UI", 9.5F);
            LoginManager_Button.ForeColor = Color.White;
            LoginManager_Button.Location = new Point(140, 176);
            LoginManager_Button.Name = "LoginManager_Button";
            LoginManager_Button.Size = new Size(140, 34);
            LoginManager_Button.TabIndex = 3;
            LoginManager_Button.Text = "Login";
            LoginManager_Button.UseVisualStyleBackColor = false;
            LoginManager_Button.Click += LoginManager_Button_Click;
            // 
            // LoginManager_Error_Label
            // 
            LoginManager_Error_Label.Font = new Font("Segoe UI", 9F);
            LoginManager_Error_Label.ForeColor = Color.FromArgb(251, 113, 133);
            LoginManager_Error_Label.Location = new Point(20, 222);
            LoginManager_Error_Label.Name = "LoginManager_Error_Label";
            LoginManager_Error_Label.Size = new Size(380, 40);
            LoginManager_Error_Label.TabIndex = 2;
            LoginManager_Error_Label.TextAlign = ContentAlignment.TopCenter;
            // 
            // ManagerLogin_Password_Label
            // 
            ManagerLogin_Password_Label.AutoSize = true;
            ManagerLogin_Password_Label.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            ManagerLogin_Password_Label.ForeColor = Color.FromArgb(148, 163, 184);
            ManagerLogin_Password_Label.Location = new Point(20, 102);
            ManagerLogin_Password_Label.Name = "ManagerLogin_Password_Label";
            ManagerLogin_Password_Label.Size = new Size(59, 15);
            ManagerLogin_Password_Label.TabIndex = 1;
            ManagerLogin_Password_Label.Text = "Password";
            // 
            // LoginManager_UsernameLabel
            // 
            LoginManager_UsernameLabel.AutoSize = true;
            LoginManager_UsernameLabel.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            LoginManager_UsernameLabel.ForeColor = Color.FromArgb(148, 163, 184);
            LoginManager_UsernameLabel.Location = new Point(20, 36);
            LoginManager_UsernameLabel.Name = "LoginManager_UsernameLabel";
            LoginManager_UsernameLabel.Size = new Size(64, 15);
            LoginManager_UsernameLabel.TabIndex = 0;
            LoginManager_UsernameLabel.Text = "Username";
            // 
            // AdminMainPage_GroupBox
            // 
            AdminMainPage_GroupBox.BackColor = Color.FromArgb(18, 18, 30);
            AdminMainPage_GroupBox.Controls.Add(BasicUserInfo_GroupBox);
            AdminMainPage_GroupBox.Controls.Add(AdminMainPage_AllUsers_ListBox);
            AdminMainPage_GroupBox.Controls.Add(label1);
            AdminMainPage_GroupBox.Controls.Add(AdminMainPage_Label_1);
            AdminMainPage_GroupBox.Controls.Add(AdminMainPage_Label_2);
            AdminMainPage_GroupBox.Controls.Add(AdminMainPage_Label_3);
            AdminMainPage_GroupBox.Controls.Add(AdminMainPage_Label_OverallAgents);
            AdminMainPage_GroupBox.Controls.Add(AdminMainPage_Label_OverallUsers);
            AdminMainPage_GroupBox.Controls.Add(AdminMainPage_Label_NewestVersion);
            AdminMainPage_GroupBox.Controls.Add(AdminMainPage_Button_Refresh);
            AdminMainPage_GroupBox.Controls.Add(AdminMainPage_Button_AgentList);
            AdminMainPage_GroupBox.FlatStyle = FlatStyle.Flat;
            AdminMainPage_GroupBox.Font = new Font("Segoe UI", 9F);
            AdminMainPage_GroupBox.ForeColor = Color.FromArgb(148, 163, 184);
            AdminMainPage_GroupBox.Location = new Point(0, 0);
            AdminMainPage_GroupBox.Name = "AdminMainPage_GroupBox";
            AdminMainPage_GroupBox.Padding = new Padding(10);
            AdminMainPage_GroupBox.Size = new Size(1280, 800);
            AdminMainPage_GroupBox.TabIndex = 6;
            AdminMainPage_GroupBox.TabStop = false;
            AdminMainPage_GroupBox.Text = "Admin Dashboard";
            AdminMainPage_GroupBox.Visible = false;
            // 
            // BasicUserInfo_GroupBox
            // 
            BasicUserInfo_GroupBox.BackColor = Color.FromArgb(18, 18, 30);
            BasicUserInfo_GroupBox.Controls.Add(AgentList_GroupBox);
            BasicUserInfo_GroupBox.Controls.Add(BasicUserInfo_TextBox_ChangeLastName);
            BasicUserInfo_GroupBox.Controls.Add(BasicUserInfo_TextBox_ChangeFirstName);
            BasicUserInfo_GroupBox.Controls.Add(BasicUserInfo_TextBox_ChangeUsername);
            BasicUserInfo_GroupBox.Controls.Add(BasicUserInfo_TextBox_AddComputer);
            BasicUserInfo_GroupBox.Controls.Add(BasicUserInfo_Button_Remove);
            BasicUserInfo_GroupBox.Controls.Add(BasicUserInfo_Button_AddComputer);
            BasicUserInfo_GroupBox.Controls.Add(BasicUserInfo_Button_Change);
            BasicUserInfo_GroupBox.Controls.Add(BasicUserInfo_Label_6);
            BasicUserInfo_GroupBox.Controls.Add(BasicUserInfo_Label_CreatedTime);
            BasicUserInfo_GroupBox.Controls.Add(BasicUserInfo_Label_5);
            BasicUserInfo_GroupBox.Controls.Add(BasicUserInfo_Label_4);
            BasicUserInfo_GroupBox.Controls.Add(BasicUserInfo_RichText);
            BasicUserInfo_GroupBox.Controls.Add(BasicUserInfo_Label_LastName);
            BasicUserInfo_GroupBox.Controls.Add(BasicUserInfo_Label_FirstName);
            BasicUserInfo_GroupBox.Controls.Add(BasicUserInfo_Label_Username);
            BasicUserInfo_GroupBox.Controls.Add(BasicUserInfo_Label_3);
            BasicUserInfo_GroupBox.Controls.Add(BasicUserInfo_Label_2);
            BasicUserInfo_GroupBox.Controls.Add(BasicUserInfo_Label_1);
            BasicUserInfo_GroupBox.Controls.Add(BasicUserInfo_Button_BackToMainPage);
            BasicUserInfo_GroupBox.Controls.Add(BasicUserInfo_ListBox);
            BasicUserInfo_GroupBox.FlatStyle = FlatStyle.Flat;
            BasicUserInfo_GroupBox.Font = new Font("Segoe UI", 9F);
            BasicUserInfo_GroupBox.ForeColor = Color.FromArgb(148, 163, 184);
            BasicUserInfo_GroupBox.Location = new Point(0, 0);
            BasicUserInfo_GroupBox.Name = "BasicUserInfo_GroupBox";
            BasicUserInfo_GroupBox.Padding = new Padding(10);
            BasicUserInfo_GroupBox.Size = new Size(1280, 800);
            BasicUserInfo_GroupBox.TabIndex = 4;
            BasicUserInfo_GroupBox.TabStop = false;
            BasicUserInfo_GroupBox.Text = "User Info";
            BasicUserInfo_GroupBox.Visible = false;
            // 
            // AgentList_GroupBox
            // 
            AgentList_GroupBox.BackColor = Color.FromArgb(18, 18, 30);
            AgentList_GroupBox.Controls.Add(AgentInfo_GroupBox);
            AgentList_GroupBox.Controls.Add(AgentList_Button_ResetFilter);
            AgentList_GroupBox.Controls.Add(AgentList_CheckBox_ByClientID);
            AgentList_GroupBox.Controls.Add(AgentList_Button_Search);
            AgentList_GroupBox.Controls.Add(AgentList_TextBox_Search);
            AgentList_GroupBox.Controls.Add(AgentList_CheckBox_FilterIsOutdated);
            AgentList_GroupBox.Controls.Add(AgentList_Label_3);
            AgentList_GroupBox.Controls.Add(AgentList_CheckBox_FilterIsOnline);
            AgentList_GroupBox.Controls.Add(AgentList_CheckBox_FilterRequireSupport);
            AgentList_GroupBox.Controls.Add(AgentList_Button_Back);
            AgentList_GroupBox.Controls.Add(AgentList_Button_Refresh);
            AgentList_GroupBox.Controls.Add(AgentList_ListBox);
            AgentList_GroupBox.FlatStyle = FlatStyle.Flat;
            AgentList_GroupBox.Font = new Font("Segoe UI", 9F);
            AgentList_GroupBox.ForeColor = Color.FromArgb(148, 163, 184);
            AgentList_GroupBox.Location = new Point(0, 0);
            AgentList_GroupBox.Margin = new Padding(3, 2, 3, 2);
            AgentList_GroupBox.Name = "AgentList_GroupBox";
            AgentList_GroupBox.Padding = new Padding(3, 2, 3, 2);
            AgentList_GroupBox.Size = new Size(1280, 800);
            AgentList_GroupBox.TabIndex = 11;
            AgentList_GroupBox.TabStop = false;
            AgentList_GroupBox.Text = "Agent List";
            AgentList_GroupBox.Visible = false;
            // 
            // AgentInfo_GroupBox
            // 
            AgentInfo_GroupBox.BackColor = Color.FromArgb(18, 18, 30);
            AgentInfo_GroupBox.Controls.Add(AgentMessageSpliter_GroupBox);
            AgentInfo_GroupBox.Controls.Add(AgentInfo_TextBox_ChangeClient);
            AgentInfo_GroupBox.Controls.Add(AgentInfo_Button_Change);
            AgentInfo_GroupBox.Controls.Add(AgentInfo_Label_CurrentVersion);
            AgentInfo_GroupBox.Controls.Add(AgentInfo_Label_ConnectionState);
            AgentInfo_GroupBox.Controls.Add(AgentInfo_Label_ConnectedClient);
            AgentInfo_GroupBox.Controls.Add(AgentInfo_Label_Name);
            AgentInfo_GroupBox.Controls.Add(AgentInfo_Button_Back);
            AgentInfo_GroupBox.Controls.Add(AgentInfo_Button_Processes);
            AgentInfo_GroupBox.Controls.Add(AgentInfo_Button_Passwords);
            AgentInfo_GroupBox.Controls.Add(AgentInfo_Button_Keylogs);
            AgentInfo_GroupBox.Controls.Add(AgentInfo_Button_Rules);
            AgentInfo_GroupBox.Controls.Add(AgentInfo_Button_Screenshots);
            AgentInfo_GroupBox.Controls.Add(AgentInfo_Button_BrowserHistory);
            AgentInfo_GroupBox.Controls.Add(AgentInfo_Button_Messages);
            AgentInfo_GroupBox.Controls.Add(AgentInfo_RichText_ProblemDescription);
            AgentInfo_GroupBox.Controls.Add(AgentInfo_RichText_Description);
            AgentInfo_GroupBox.Controls.Add(AgentInfo_Label_4);
            AgentInfo_GroupBox.Controls.Add(AgentInfo_Label_5);
            AgentInfo_GroupBox.Controls.Add(AgentInfo_Label_6);
            AgentInfo_GroupBox.Controls.Add(AgentInfo_Label_3);
            AgentInfo_GroupBox.Controls.Add(AgentInfo_Label_2);
            AgentInfo_GroupBox.Controls.Add(AgentInfo_Label_1);
            AgentInfo_GroupBox.Controls.Add(AgentInfo_Button_Commands);
            AgentInfo_GroupBox.FlatStyle = FlatStyle.Flat;
            AgentInfo_GroupBox.Font = new Font("Segoe UI", 9F);
            AgentInfo_GroupBox.ForeColor = Color.FromArgb(148, 163, 184);
            AgentInfo_GroupBox.Location = new Point(0, 0);
            AgentInfo_GroupBox.Name = "AgentInfo_GroupBox";
            AgentInfo_GroupBox.Size = new Size(1280, 800);
            AgentInfo_GroupBox.TabIndex = 21;
            AgentInfo_GroupBox.TabStop = false;
            AgentInfo_GroupBox.Text = "Agent Details";
            AgentInfo_GroupBox.Visible = false;
            // 
            // AgentMessageSpliter_GroupBox
            // 
            AgentMessageSpliter_GroupBox.BackColor = Color.FromArgb(18, 18, 30);
            AgentMessageSpliter_GroupBox.Controls.Add(AgentRule_GroupBox);
            AgentMessageSpliter_GroupBox.Controls.Add(AgentMessageSpliter_Button_Refresh);
            AgentMessageSpliter_GroupBox.Controls.Add(AgentMessageSpliter_Button_Back);
            AgentMessageSpliter_GroupBox.Controls.Add(AgentMessageSpliter_Label_1);
            AgentMessageSpliter_GroupBox.Controls.Add(AgentMessageSpliter_Label_ID);
            AgentMessageSpliter_GroupBox.Controls.Add(AgentMessageSpliter_Label_2);
            AgentMessageSpliter_GroupBox.Controls.Add(AgentMessageSpliter_Label_Condition);
            AgentMessageSpliter_GroupBox.Controls.Add(AgentMessageSpliter_Label_3);
            AgentMessageSpliter_GroupBox.Controls.Add(AgentMessageSpliter_Label_ReceivedTime);
            AgentMessageSpliter_GroupBox.Controls.Add(AgentMessageSpliter_Label_MessageType);
            AgentMessageSpliter_GroupBox.Controls.Add(AgentMessageSpliter_RichTextBox_Message);
            AgentMessageSpliter_GroupBox.Controls.Add(AgentMessageSpliter_ListBox);
            AgentMessageSpliter_GroupBox.Controls.Add(AgentMessageSpliter_Button_Delete);
            AgentMessageSpliter_GroupBox.FlatStyle = FlatStyle.Flat;
            AgentMessageSpliter_GroupBox.Font = new Font("Segoe UI", 9F);
            AgentMessageSpliter_GroupBox.ForeColor = Color.FromArgb(148, 163, 184);
            AgentMessageSpliter_GroupBox.Location = new Point(0, 0);
            AgentMessageSpliter_GroupBox.Margin = new Padding(3, 2, 3, 2);
            AgentMessageSpliter_GroupBox.Name = "AgentMessageSpliter_GroupBox";
            AgentMessageSpliter_GroupBox.Padding = new Padding(3, 2, 3, 2);
            AgentMessageSpliter_GroupBox.Size = new Size(1280, 800);
            AgentMessageSpliter_GroupBox.TabIndex = 22;
            AgentMessageSpliter_GroupBox.TabStop = false;
            AgentMessageSpliter_GroupBox.Text = "Message Viewer";
            AgentMessageSpliter_GroupBox.Visible = false;
            // 
            // AgentRule_GroupBox
            // 
            AgentRule_GroupBox.BackColor = Color.FromArgb(18, 18, 30);
            AgentRule_GroupBox.Controls.Add(AgentCommand_GroupBox);
            AgentRule_GroupBox.Controls.Add(AgentRule_Label_CreatedTime);
            AgentRule_GroupBox.Controls.Add(AgentRule_Label_3);
            AgentRule_GroupBox.Controls.Add(AgentRule_Label_ID);
            AgentRule_GroupBox.Controls.Add(AgentRule_Label_2);
            AgentRule_GroupBox.Controls.Add(AgentRule_RichText_Functions);
            AgentRule_GroupBox.Controls.Add(AgentRule_Button_Back);
            AgentRule_GroupBox.Controls.Add(AgentRule_Label_1);
            AgentRule_GroupBox.Controls.Add(AgentRule_RichText_CurrentRule);
            AgentRule_GroupBox.Controls.Add(AgentRule_Button_Edit);
            AgentRule_GroupBox.FlatStyle = FlatStyle.Flat;
            AgentRule_GroupBox.Font = new Font("Segoe UI", 9F);
            AgentRule_GroupBox.ForeColor = Color.FromArgb(148, 163, 184);
            AgentRule_GroupBox.Location = new Point(0, 0);
            AgentRule_GroupBox.Name = "AgentRule_GroupBox";
            AgentRule_GroupBox.Size = new Size(1280, 800);
            AgentRule_GroupBox.TabIndex = 13;
            AgentRule_GroupBox.TabStop = false;
            AgentRule_GroupBox.Text = "Agent Rule";
            AgentRule_GroupBox.Visible = false;
            // 
            // AgentCommand_GroupBox
            // 
            AgentCommand_GroupBox.BackColor = Color.FromArgb(18, 18, 30);
            AgentCommand_GroupBox.Controls.Add(AgentCommand_Label_ID);
            AgentCommand_GroupBox.Controls.Add(label4);
            AgentCommand_GroupBox.Controls.Add(Command);
            AgentCommand_GroupBox.Controls.Add(AgentCommand_RichBox_LastOutput);
            AgentCommand_GroupBox.Controls.Add(AgentCommand_RichText_LastCommand);
            AgentCommand_GroupBox.Controls.Add(label2);
            AgentCommand_GroupBox.Controls.Add(AgentCommand_ListBox_CommandList);
            AgentCommand_GroupBox.Controls.Add(AgentCommand_RichText_Guide);
            AgentCommand_GroupBox.Controls.Add(AgentCommand_Button_Back);
            AgentCommand_GroupBox.Controls.Add(label6);
            AgentCommand_GroupBox.Controls.Add(AgentCommand_RichText_Command);
            AgentCommand_GroupBox.Controls.Add(AgentCommand_Button_Send);
            AgentCommand_GroupBox.FlatStyle = FlatStyle.Flat;
            AgentCommand_GroupBox.Font = new Font("Segoe UI", 9F);
            AgentCommand_GroupBox.ForeColor = Color.FromArgb(148, 163, 184);
            AgentCommand_GroupBox.Location = new Point(0, 0);
            AgentCommand_GroupBox.Name = "AgentCommand_GroupBox";
            AgentCommand_GroupBox.Size = new Size(1280, 800);
            AgentCommand_GroupBox.TabIndex = 14;
            AgentCommand_GroupBox.TabStop = false;
            AgentCommand_GroupBox.Text = "Agent Command Control";
            AgentCommand_GroupBox.Visible = false;
            // 
            // AgentCommand_Label_ID
            // 
            AgentCommand_Label_ID.AutoSize = true;
            AgentCommand_Label_ID.Font = new Font("Segoe UI", 9.5F);
            AgentCommand_Label_ID.ForeColor = Color.FromArgb(226, 232, 240);
            AgentCommand_Label_ID.Location = new Point(668, 380);
            AgentCommand_Label_ID.Name = "AgentCommand_Label_ID";
            AgentCommand_Label_ID.Size = new Size(0, 17);
            AgentCommand_Label_ID.TabIndex = 15;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            label4.ForeColor = Color.FromArgb(148, 163, 184);
            label4.Location = new Point(942, 410);
            label4.Name = "label4";
            label4.Size = new Size(47, 15);
            label4.TabIndex = 14;
            label4.Text = "Output";
            // 
            // Command
            // 
            Command.AutoSize = true;
            Command.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            Command.ForeColor = Color.FromArgb(148, 163, 184);
            Command.Location = new Point(632, 410);
            Command.Name = "Command";
            Command.Size = new Size(88, 15);
            Command.TabIndex = 13;
            Command.Text = "Last Command";
            // 
            // AgentCommand_RichBox_LastOutput
            // 
            AgentCommand_RichBox_LastOutput.BackColor = Color.FromArgb(38, 38, 60);
            AgentCommand_RichBox_LastOutput.BorderStyle = BorderStyle.FixedSingle;
            AgentCommand_RichBox_LastOutput.Font = new Font("Consolas", 9.5F);
            AgentCommand_RichBox_LastOutput.ForeColor = Color.FromArgb(226, 232, 240);
            AgentCommand_RichBox_LastOutput.Location = new Point(942, 430);
            AgentCommand_RichBox_LastOutput.Name = "AgentCommand_RichBox_LastOutput";
            AgentCommand_RichBox_LastOutput.ReadOnly = true;
            AgentCommand_RichBox_LastOutput.Size = new Size(330, 180);
            AgentCommand_RichBox_LastOutput.TabIndex = 12;
            AgentCommand_RichBox_LastOutput.Text = "";
            // 
            // AgentCommand_RichText_LastCommand
            // 
            AgentCommand_RichText_LastCommand.BackColor = Color.FromArgb(38, 38, 60);
            AgentCommand_RichText_LastCommand.BorderStyle = BorderStyle.FixedSingle;
            AgentCommand_RichText_LastCommand.Font = new Font("Consolas", 9.5F);
            AgentCommand_RichText_LastCommand.ForeColor = Color.FromArgb(226, 232, 240);
            AgentCommand_RichText_LastCommand.Location = new Point(632, 430);
            AgentCommand_RichText_LastCommand.Name = "AgentCommand_RichText_LastCommand";
            AgentCommand_RichText_LastCommand.ReadOnly = true;
            AgentCommand_RichText_LastCommand.Size = new Size(300, 180);
            AgentCommand_RichText_LastCommand.TabIndex = 11;
            AgentCommand_RichText_LastCommand.Text = "";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            label2.ForeColor = Color.FromArgb(148, 163, 184);
            label2.Location = new Point(632, 380);
            label2.Name = "label2";
            label2.Size = new Size(26, 15);
            label2.TabIndex = 10;
            label2.Text = "ID :";
            // 
            // AgentCommand_ListBox_CommandList
            // 
            AgentCommand_ListBox_CommandList.BackColor = Color.FromArgb(38, 38, 60);
            AgentCommand_ListBox_CommandList.BorderStyle = BorderStyle.FixedSingle;
            AgentCommand_ListBox_CommandList.Font = new Font("Segoe UI", 9.5F);
            AgentCommand_ListBox_CommandList.ForeColor = Color.FromArgb(226, 232, 240);
            AgentCommand_ListBox_CommandList.FormattingEnabled = true;
            AgentCommand_ListBox_CommandList.Location = new Point(12, 370);
            AgentCommand_ListBox_CommandList.Name = "AgentCommand_ListBox_CommandList";
            AgentCommand_ListBox_CommandList.Size = new Size(610, 393);
            AgentCommand_ListBox_CommandList.TabIndex = 9;
            // 
            // AgentCommand_RichText_Guide
            // 
            AgentCommand_RichText_Guide.BackColor = Color.FromArgb(38, 38, 60);
            AgentCommand_RichText_Guide.BorderStyle = BorderStyle.FixedSingle;
            AgentCommand_RichText_Guide.Font = new Font("Consolas", 9.5F);
            AgentCommand_RichText_Guide.ForeColor = Color.FromArgb(226, 232, 240);
            AgentCommand_RichText_Guide.Location = new Point(12, 68);
            AgentCommand_RichText_Guide.Name = "AgentCommand_RichText_Guide";
            AgentCommand_RichText_Guide.ReadOnly = true;
            AgentCommand_RichText_Guide.Size = new Size(610, 290);
            AgentCommand_RichText_Guide.TabIndex = 8;
            AgentCommand_RichText_Guide.Text = "Commands:\n\ncmd:(Command) sends the command to the Agent and the output is received\n\nPower:SHUTDOWN - shuts down the computer of the agent\n\nAgent:Restart - restart the agent program";
            // 
            // AgentCommand_Button_Back
            // 
            AgentCommand_Button_Back.BackColor = Color.FromArgb(38, 38, 60);
            AgentCommand_Button_Back.Cursor = Cursors.Hand;
            AgentCommand_Button_Back.FlatAppearance.BorderColor = Color.FromArgb(55, 55, 85);
            AgentCommand_Button_Back.FlatStyle = FlatStyle.Flat;
            AgentCommand_Button_Back.Font = new Font("Segoe UI", 9.5F);
            AgentCommand_Button_Back.ForeColor = Color.FromArgb(226, 232, 240);
            AgentCommand_Button_Back.Location = new Point(1170, 18);
            AgentCommand_Button_Back.Name = "AgentCommand_Button_Back";
            AgentCommand_Button_Back.Size = new Size(90, 30);
            AgentCommand_Button_Back.TabIndex = 7;
            AgentCommand_Button_Back.Text = "Back";
            AgentCommand_Button_Back.UseVisualStyleBackColor = false;
            AgentCommand_Button_Back.Click += AgentCommand_Button_Back_Click;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            label6.ForeColor = Color.FromArgb(148, 163, 184);
            label6.Location = new Point(632, 45);
            label6.Name = "label6";
            label6.Size = new Size(110, 15);
            label6.TabIndex = 2;
            label6.Text = "Command To Send";
            // 
            // AgentCommand_RichText_Command
            // 
            AgentCommand_RichText_Command.BackColor = Color.FromArgb(38, 38, 60);
            AgentCommand_RichText_Command.BorderStyle = BorderStyle.FixedSingle;
            AgentCommand_RichText_Command.Font = new Font("Consolas", 9.5F);
            AgentCommand_RichText_Command.ForeColor = Color.FromArgb(226, 232, 240);
            AgentCommand_RichText_Command.Location = new Point(632, 68);
            AgentCommand_RichText_Command.Name = "AgentCommand_RichText_Command";
            AgentCommand_RichText_Command.Size = new Size(640, 290);
            AgentCommand_RichText_Command.TabIndex = 1;
            AgentCommand_RichText_Command.Text = "";
            // 
            // AgentCommand_Button_Send
            // 
            AgentCommand_Button_Send.BackColor = Color.FromArgb(99, 102, 241);
            AgentCommand_Button_Send.Cursor = Cursors.Hand;
            AgentCommand_Button_Send.FlatAppearance.BorderColor = Color.FromArgb(99, 102, 241);
            AgentCommand_Button_Send.FlatStyle = FlatStyle.Flat;
            AgentCommand_Button_Send.Font = new Font("Segoe UI", 9.5F);
            AgentCommand_Button_Send.ForeColor = Color.White;
            AgentCommand_Button_Send.Location = new Point(1152, 370);
            AgentCommand_Button_Send.Name = "AgentCommand_Button_Send";
            AgentCommand_Button_Send.Size = new Size(120, 30);
            AgentCommand_Button_Send.TabIndex = 0;
            AgentCommand_Button_Send.Text = "Send Command";
            AgentCommand_Button_Send.UseVisualStyleBackColor = false;
            AgentCommand_Button_Send.Click += AgentCommand_Button_Send_Click;
            // 
            // AgentRule_Label_CreatedTime
            // 
            AgentRule_Label_CreatedTime.AutoSize = true;
            AgentRule_Label_CreatedTime.Font = new Font("Segoe UI", 9.5F);
            AgentRule_Label_CreatedTime.ForeColor = Color.FromArgb(226, 232, 240);
            AgentRule_Label_CreatedTime.Location = new Point(464, 60);
            AgentRule_Label_CreatedTime.Name = "AgentRule_Label_CreatedTime";
            AgentRule_Label_CreatedTime.Size = new Size(0, 17);
            AgentRule_Label_CreatedTime.TabIndex = 12;
            // 
            // AgentRule_Label_3
            // 
            AgentRule_Label_3.AutoSize = true;
            AgentRule_Label_3.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            AgentRule_Label_3.ForeColor = Color.FromArgb(148, 163, 184);
            AgentRule_Label_3.Location = new Point(400, 60);
            AgentRule_Label_3.Name = "AgentRule_Label_3";
            AgentRule_Label_3.Size = new Size(51, 15);
            AgentRule_Label_3.TabIndex = 11;
            AgentRule_Label_3.Text = "Created";
            // 
            // AgentRule_Label_ID
            // 
            AgentRule_Label_ID.AutoSize = true;
            AgentRule_Label_ID.Font = new Font("Segoe UI", 9.5F);
            AgentRule_Label_ID.ForeColor = Color.FromArgb(226, 232, 240);
            AgentRule_Label_ID.Location = new Point(80, 60);
            AgentRule_Label_ID.Name = "AgentRule_Label_ID";
            AgentRule_Label_ID.Size = new Size(0, 17);
            AgentRule_Label_ID.TabIndex = 10;
            // 
            // AgentRule_Label_2
            // 
            AgentRule_Label_2.AutoSize = true;
            AgentRule_Label_2.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            AgentRule_Label_2.ForeColor = Color.FromArgb(148, 163, 184);
            AgentRule_Label_2.Location = new Point(20, 60);
            AgentRule_Label_2.Name = "AgentRule_Label_2";
            AgentRule_Label_2.Size = new Size(20, 15);
            AgentRule_Label_2.TabIndex = 9;
            AgentRule_Label_2.Text = "ID";
            // 
            // AgentRule_RichText_Functions
            // 
            AgentRule_RichText_Functions.BackColor = Color.FromArgb(38, 38, 60);
            AgentRule_RichText_Functions.BorderStyle = BorderStyle.FixedSingle;
            AgentRule_RichText_Functions.Font = new Font("Consolas", 9.5F);
            AgentRule_RichText_Functions.ForeColor = Color.FromArgb(226, 232, 240);
            AgentRule_RichText_Functions.Location = new Point(10, 88);
            AgentRule_RichText_Functions.Name = "AgentRule_RichText_Functions";
            AgentRule_RichText_Functions.Size = new Size(610, 692);
            AgentRule_RichText_Functions.TabIndex = 8;
            AgentRule_RichText_Functions.Text = resources.GetString("AgentRule_RichText_Functions.Text");
            // 
            // AgentRule_Button_Back
            // 
            AgentRule_Button_Back.BackColor = Color.FromArgb(38, 38, 60);
            AgentRule_Button_Back.Cursor = Cursors.Hand;
            AgentRule_Button_Back.FlatAppearance.BorderColor = Color.FromArgb(55, 55, 85);
            AgentRule_Button_Back.FlatStyle = FlatStyle.Flat;
            AgentRule_Button_Back.Font = new Font("Segoe UI", 9.5F);
            AgentRule_Button_Back.ForeColor = Color.FromArgb(226, 232, 240);
            AgentRule_Button_Back.Location = new Point(1170, 18);
            AgentRule_Button_Back.Name = "AgentRule_Button_Back";
            AgentRule_Button_Back.Size = new Size(90, 30);
            AgentRule_Button_Back.TabIndex = 7;
            AgentRule_Button_Back.Text = "Back";
            AgentRule_Button_Back.UseVisualStyleBackColor = false;
            AgentRule_Button_Back.Click += AgentRule_Button_Back_Click;
            // 
            // AgentRule_Label_1
            // 
            AgentRule_Label_1.AutoSize = true;
            AgentRule_Label_1.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            AgentRule_Label_1.ForeColor = Color.FromArgb(148, 163, 184);
            AgentRule_Label_1.Location = new Point(640, 60);
            AgentRule_Label_1.Name = "AgentRule_Label_1";
            AgentRule_Label_1.Size = new Size(78, 15);
            AgentRule_Label_1.TabIndex = 2;
            AgentRule_Label_1.Text = "Current Rule";
            // 
            // AgentRule_RichText_CurrentRule
            // 
            AgentRule_RichText_CurrentRule.BackColor = Color.FromArgb(38, 38, 60);
            AgentRule_RichText_CurrentRule.BorderStyle = BorderStyle.FixedSingle;
            AgentRule_RichText_CurrentRule.Font = new Font("Consolas", 9.5F);
            AgentRule_RichText_CurrentRule.ForeColor = Color.FromArgb(226, 232, 240);
            AgentRule_RichText_CurrentRule.Location = new Point(630, 88);
            AgentRule_RichText_CurrentRule.Name = "AgentRule_RichText_CurrentRule";
            AgentRule_RichText_CurrentRule.ReadOnly = true;
            AgentRule_RichText_CurrentRule.Size = new Size(640, 692);
            AgentRule_RichText_CurrentRule.TabIndex = 1;
            AgentRule_RichText_CurrentRule.Text = "";
            // 
            // AgentRule_Button_Edit
            // 
            AgentRule_Button_Edit.BackColor = Color.FromArgb(38, 38, 60);
            AgentRule_Button_Edit.Cursor = Cursors.Hand;
            AgentRule_Button_Edit.FlatAppearance.BorderColor = Color.FromArgb(55, 55, 85);
            AgentRule_Button_Edit.FlatStyle = FlatStyle.Flat;
            AgentRule_Button_Edit.Font = new Font("Segoe UI", 9.5F);
            AgentRule_Button_Edit.ForeColor = Color.FromArgb(226, 232, 240);
            AgentRule_Button_Edit.Location = new Point(1060, 18);
            AgentRule_Button_Edit.Name = "AgentRule_Button_Edit";
            AgentRule_Button_Edit.Size = new Size(100, 30);
            AgentRule_Button_Edit.TabIndex = 0;
            AgentRule_Button_Edit.Text = "Edit";
            AgentRule_Button_Edit.UseVisualStyleBackColor = false;
            AgentRule_Button_Edit.Click += AgentRule_Button_Edit_Click;
            // 
            // AgentMessageSpliter_Button_Refresh
            // 
            AgentMessageSpliter_Button_Refresh.BackColor = Color.FromArgb(38, 38, 60);
            AgentMessageSpliter_Button_Refresh.Cursor = Cursors.Hand;
            AgentMessageSpliter_Button_Refresh.FlatAppearance.BorderColor = Color.FromArgb(55, 55, 85);
            AgentMessageSpliter_Button_Refresh.FlatStyle = FlatStyle.Flat;
            AgentMessageSpliter_Button_Refresh.Font = new Font("Segoe UI", 9.5F);
            AgentMessageSpliter_Button_Refresh.ForeColor = Color.FromArgb(226, 232, 240);
            AgentMessageSpliter_Button_Refresh.Location = new Point(1060, 18);
            AgentMessageSpliter_Button_Refresh.Margin = new Padding(3, 2, 3, 2);
            AgentMessageSpliter_Button_Refresh.Name = "AgentMessageSpliter_Button_Refresh";
            AgentMessageSpliter_Button_Refresh.Size = new Size(100, 30);
            AgentMessageSpliter_Button_Refresh.TabIndex = 12;
            AgentMessageSpliter_Button_Refresh.Text = "Refresh";
            AgentMessageSpliter_Button_Refresh.UseVisualStyleBackColor = false;
            AgentMessageSpliter_Button_Refresh.Click += AgentMessageSpliter_Button_Refresh_Click;
            // 
            // AgentMessageSpliter_Button_Back
            // 
            AgentMessageSpliter_Button_Back.BackColor = Color.FromArgb(38, 38, 60);
            AgentMessageSpliter_Button_Back.Cursor = Cursors.Hand;
            AgentMessageSpliter_Button_Back.FlatAppearance.BorderColor = Color.FromArgb(55, 55, 85);
            AgentMessageSpliter_Button_Back.FlatStyle = FlatStyle.Flat;
            AgentMessageSpliter_Button_Back.Font = new Font("Segoe UI", 9.5F);
            AgentMessageSpliter_Button_Back.ForeColor = Color.FromArgb(226, 232, 240);
            AgentMessageSpliter_Button_Back.Location = new Point(1170, 18);
            AgentMessageSpliter_Button_Back.Margin = new Padding(3, 2, 3, 2);
            AgentMessageSpliter_Button_Back.Name = "AgentMessageSpliter_Button_Back";
            AgentMessageSpliter_Button_Back.Size = new Size(90, 30);
            AgentMessageSpliter_Button_Back.TabIndex = 11;
            AgentMessageSpliter_Button_Back.Text = "Back";
            AgentMessageSpliter_Button_Back.UseVisualStyleBackColor = false;
            AgentMessageSpliter_Button_Back.Click += AgentMessageSpliter_Button_Back_Click;
            // 
            // AgentMessageSpliter_Label_1
            // 
            AgentMessageSpliter_Label_1.AutoSize = true;
            AgentMessageSpliter_Label_1.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            AgentMessageSpliter_Label_1.ForeColor = Color.FromArgb(148, 163, 184);
            AgentMessageSpliter_Label_1.Location = new Point(526, 62);
            AgentMessageSpliter_Label_1.Name = "AgentMessageSpliter_Label_1";
            AgentMessageSpliter_Label_1.Size = new Size(20, 15);
            AgentMessageSpliter_Label_1.TabIndex = 3;
            AgentMessageSpliter_Label_1.Text = "ID";
            // 
            // AgentMessageSpliter_Label_ID
            // 
            AgentMessageSpliter_Label_ID.AutoSize = true;
            AgentMessageSpliter_Label_ID.Font = new Font("Segoe UI", 9.5F);
            AgentMessageSpliter_Label_ID.ForeColor = Color.FromArgb(226, 232, 240);
            AgentMessageSpliter_Label_ID.Location = new Point(660, 62);
            AgentMessageSpliter_Label_ID.Name = "AgentMessageSpliter_Label_ID";
            AgentMessageSpliter_Label_ID.Size = new Size(0, 17);
            AgentMessageSpliter_Label_ID.TabIndex = 8;
            // 
            // AgentMessageSpliter_Label_2
            // 
            AgentMessageSpliter_Label_2.AutoSize = true;
            AgentMessageSpliter_Label_2.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            AgentMessageSpliter_Label_2.ForeColor = Color.FromArgb(148, 163, 184);
            AgentMessageSpliter_Label_2.Location = new Point(526, 96);
            AgentMessageSpliter_Label_2.Name = "AgentMessageSpliter_Label_2";
            AgentMessageSpliter_Label_2.Size = new Size(60, 15);
            AgentMessageSpliter_Label_2.TabIndex = 4;
            AgentMessageSpliter_Label_2.Text = "Condition";
            // 
            // AgentMessageSpliter_Label_Condition
            // 
            AgentMessageSpliter_Label_Condition.AutoSize = true;
            AgentMessageSpliter_Label_Condition.Font = new Font("Segoe UI", 9.5F);
            AgentMessageSpliter_Label_Condition.ForeColor = Color.FromArgb(226, 232, 240);
            AgentMessageSpliter_Label_Condition.Location = new Point(660, 96);
            AgentMessageSpliter_Label_Condition.Name = "AgentMessageSpliter_Label_Condition";
            AgentMessageSpliter_Label_Condition.Size = new Size(0, 17);
            AgentMessageSpliter_Label_Condition.TabIndex = 9;
            // 
            // AgentMessageSpliter_Label_3
            // 
            AgentMessageSpliter_Label_3.AutoSize = true;
            AgentMessageSpliter_Label_3.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            AgentMessageSpliter_Label_3.ForeColor = Color.FromArgb(148, 163, 184);
            AgentMessageSpliter_Label_3.Location = new Point(526, 130);
            AgentMessageSpliter_Label_3.Name = "AgentMessageSpliter_Label_3";
            AgentMessageSpliter_Label_3.Size = new Size(90, 15);
            AgentMessageSpliter_Label_3.TabIndex = 5;
            AgentMessageSpliter_Label_3.Text = "Received Time";
            // 
            // AgentMessageSpliter_Label_ReceivedTime
            // 
            AgentMessageSpliter_Label_ReceivedTime.AutoSize = true;
            AgentMessageSpliter_Label_ReceivedTime.Font = new Font("Segoe UI", 9.5F);
            AgentMessageSpliter_Label_ReceivedTime.ForeColor = Color.FromArgb(226, 232, 240);
            AgentMessageSpliter_Label_ReceivedTime.Location = new Point(660, 130);
            AgentMessageSpliter_Label_ReceivedTime.Name = "AgentMessageSpliter_Label_ReceivedTime";
            AgentMessageSpliter_Label_ReceivedTime.Size = new Size(0, 17);
            AgentMessageSpliter_Label_ReceivedTime.TabIndex = 10;
            // 
            // AgentMessageSpliter_Label_MessageType
            // 
            AgentMessageSpliter_Label_MessageType.AutoSize = true;
            AgentMessageSpliter_Label_MessageType.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            AgentMessageSpliter_Label_MessageType.ForeColor = Color.FromArgb(99, 102, 241);
            AgentMessageSpliter_Label_MessageType.Location = new Point(526, 30);
            AgentMessageSpliter_Label_MessageType.Name = "AgentMessageSpliter_Label_MessageType";
            AgentMessageSpliter_Label_MessageType.Size = new Size(70, 20);
            AgentMessageSpliter_Label_MessageType.TabIndex = 6;
            AgentMessageSpliter_Label_MessageType.Text = "Message";
            // 
            // AgentMessageSpliter_RichTextBox_Message
            // 
            AgentMessageSpliter_RichTextBox_Message.BackColor = Color.FromArgb(38, 38, 60);
            AgentMessageSpliter_RichTextBox_Message.BorderStyle = BorderStyle.FixedSingle;
            AgentMessageSpliter_RichTextBox_Message.Font = new Font("Segoe UI", 9.5F);
            AgentMessageSpliter_RichTextBox_Message.ForeColor = Color.FromArgb(226, 232, 240);
            AgentMessageSpliter_RichTextBox_Message.Location = new Point(526, 170);
            AgentMessageSpliter_RichTextBox_Message.Margin = new Padding(3, 2, 3, 2);
            AgentMessageSpliter_RichTextBox_Message.Name = "AgentMessageSpliter_RichTextBox_Message";
            AgentMessageSpliter_RichTextBox_Message.ReadOnly = true;
            AgentMessageSpliter_RichTextBox_Message.Size = new Size(740, 580);
            AgentMessageSpliter_RichTextBox_Message.TabIndex = 7;
            AgentMessageSpliter_RichTextBox_Message.Text = "";
            // 
            // AgentMessageSpliter_ListBox
            // 
            AgentMessageSpliter_ListBox.BackColor = Color.FromArgb(38, 38, 60);
            AgentMessageSpliter_ListBox.BorderStyle = BorderStyle.FixedSingle;
            AgentMessageSpliter_ListBox.Font = new Font("Segoe UI", 9.5F);
            AgentMessageSpliter_ListBox.ForeColor = Color.FromArgb(226, 232, 240);
            AgentMessageSpliter_ListBox.FormattingEnabled = true;
            AgentMessageSpliter_ListBox.Location = new Point(10, 60);
            AgentMessageSpliter_ListBox.Margin = new Padding(3, 2, 3, 2);
            AgentMessageSpliter_ListBox.Name = "AgentMessageSpliter_ListBox";
            AgentMessageSpliter_ListBox.Size = new Size(500, 716);
            AgentMessageSpliter_ListBox.TabIndex = 0;
            // 
            // AgentMessageSpliter_Button_Delete
            // 
            AgentMessageSpliter_Button_Delete.BackColor = Color.FromArgb(239, 68, 68);
            AgentMessageSpliter_Button_Delete.Cursor = Cursors.Hand;
            AgentMessageSpliter_Button_Delete.FlatAppearance.BorderColor = Color.FromArgb(239, 68, 68);
            AgentMessageSpliter_Button_Delete.FlatStyle = FlatStyle.Flat;
            AgentMessageSpliter_Button_Delete.Font = new Font("Segoe UI", 9.5F);
            AgentMessageSpliter_Button_Delete.ForeColor = Color.White;
            AgentMessageSpliter_Button_Delete.Location = new Point(940, 18);
            AgentMessageSpliter_Button_Delete.Margin = new Padding(3, 2, 3, 2);
            AgentMessageSpliter_Button_Delete.Name = "AgentMessageSpliter_Button_Delete";
            AgentMessageSpliter_Button_Delete.Size = new Size(110, 30);
            AgentMessageSpliter_Button_Delete.TabIndex = 1;
            AgentMessageSpliter_Button_Delete.Text = "Delete";
            AgentMessageSpliter_Button_Delete.UseVisualStyleBackColor = false;
            AgentMessageSpliter_Button_Delete.Click += AgentMessageSpliter_Button_Delete_Click;
            // 
            // AgentInfo_TextBox_ChangeClient
            // 
            AgentInfo_TextBox_ChangeClient.BackColor = Color.FromArgb(38, 38, 60);
            AgentInfo_TextBox_ChangeClient.BorderStyle = BorderStyle.FixedSingle;
            AgentInfo_TextBox_ChangeClient.Font = new Font("Segoe UI", 9.5F);
            AgentInfo_TextBox_ChangeClient.ForeColor = Color.FromArgb(226, 232, 240);
            AgentInfo_TextBox_ChangeClient.Location = new Point(170, 87);
            AgentInfo_TextBox_ChangeClient.Name = "AgentInfo_TextBox_ChangeClient";
            AgentInfo_TextBox_ChangeClient.Size = new Size(200, 24);
            AgentInfo_TextBox_ChangeClient.TabIndex = 21;
            AgentInfo_TextBox_ChangeClient.Visible = false;
            // 
            // AgentInfo_Button_Change
            // 
            AgentInfo_Button_Change.BackColor = Color.FromArgb(99, 102, 241);
            AgentInfo_Button_Change.Cursor = Cursors.Hand;
            AgentInfo_Button_Change.FlatAppearance.BorderColor = Color.FromArgb(99, 102, 241);
            AgentInfo_Button_Change.FlatStyle = FlatStyle.Flat;
            AgentInfo_Button_Change.Font = new Font("Segoe UI", 9.5F);
            AgentInfo_Button_Change.ForeColor = Color.White;
            AgentInfo_Button_Change.Location = new Point(382, 87);
            AgentInfo_Button_Change.Name = "AgentInfo_Button_Change";
            AgentInfo_Button_Change.Size = new Size(130, 30);
            AgentInfo_Button_Change.TabIndex = 20;
            AgentInfo_Button_Change.Text = "Change Client";
            AgentInfo_Button_Change.UseVisualStyleBackColor = false;
            AgentInfo_Button_Change.Click += AgentInfo_Button_Change_Click;
            // 
            // AgentInfo_Label_CurrentVersion
            // 
            AgentInfo_Label_CurrentVersion.AutoSize = true;
            AgentInfo_Label_CurrentVersion.Font = new Font("Segoe UI", 9.5F);
            AgentInfo_Label_CurrentVersion.ForeColor = Color.FromArgb(226, 232, 240);
            AgentInfo_Label_CurrentVersion.Location = new Point(170, 168);
            AgentInfo_Label_CurrentVersion.Name = "AgentInfo_Label_CurrentVersion";
            AgentInfo_Label_CurrentVersion.Size = new Size(0, 17);
            AgentInfo_Label_CurrentVersion.TabIndex = 19;
            // 
            // AgentInfo_Label_ConnectionState
            // 
            AgentInfo_Label_ConnectionState.AutoSize = true;
            AgentInfo_Label_ConnectionState.Font = new Font("Segoe UI", 9.5F);
            AgentInfo_Label_ConnectionState.ForeColor = Color.FromArgb(226, 232, 240);
            AgentInfo_Label_ConnectionState.Location = new Point(170, 130);
            AgentInfo_Label_ConnectionState.Name = "AgentInfo_Label_ConnectionState";
            AgentInfo_Label_ConnectionState.Size = new Size(0, 17);
            AgentInfo_Label_ConnectionState.TabIndex = 18;
            // 
            // AgentInfo_Label_ConnectedClient
            // 
            AgentInfo_Label_ConnectedClient.AutoSize = true;
            AgentInfo_Label_ConnectedClient.Font = new Font("Segoe UI", 9.5F);
            AgentInfo_Label_ConnectedClient.ForeColor = Color.FromArgb(226, 232, 240);
            AgentInfo_Label_ConnectedClient.Location = new Point(170, 90);
            AgentInfo_Label_ConnectedClient.Name = "AgentInfo_Label_ConnectedClient";
            AgentInfo_Label_ConnectedClient.Size = new Size(0, 17);
            AgentInfo_Label_ConnectedClient.TabIndex = 17;
            // 
            // AgentInfo_Label_Name
            // 
            AgentInfo_Label_Name.AutoSize = true;
            AgentInfo_Label_Name.Font = new Font("Segoe UI", 9.5F);
            AgentInfo_Label_Name.ForeColor = Color.FromArgb(226, 232, 240);
            AgentInfo_Label_Name.Location = new Point(170, 50);
            AgentInfo_Label_Name.Name = "AgentInfo_Label_Name";
            AgentInfo_Label_Name.Size = new Size(0, 17);
            AgentInfo_Label_Name.TabIndex = 16;
            // 
            // AgentInfo_Button_Back
            // 
            AgentInfo_Button_Back.BackColor = Color.FromArgb(38, 38, 60);
            AgentInfo_Button_Back.Cursor = Cursors.Hand;
            AgentInfo_Button_Back.FlatAppearance.BorderColor = Color.FromArgb(55, 55, 85);
            AgentInfo_Button_Back.FlatStyle = FlatStyle.Flat;
            AgentInfo_Button_Back.Font = new Font("Segoe UI", 9.5F);
            AgentInfo_Button_Back.ForeColor = Color.FromArgb(226, 232, 240);
            AgentInfo_Button_Back.Location = new Point(1170, 18);
            AgentInfo_Button_Back.Name = "AgentInfo_Button_Back";
            AgentInfo_Button_Back.Size = new Size(90, 30);
            AgentInfo_Button_Back.TabIndex = 15;
            AgentInfo_Button_Back.Text = "Back";
            AgentInfo_Button_Back.UseVisualStyleBackColor = false;
            AgentInfo_Button_Back.Click += AgentInfo_Button_Back_Click;
            // 
            // AgentInfo_Button_Processes
            // 
            AgentInfo_Button_Processes.BackColor = Color.FromArgb(99, 102, 241);
            AgentInfo_Button_Processes.Cursor = Cursors.Hand;
            AgentInfo_Button_Processes.FlatAppearance.BorderColor = Color.FromArgb(99, 102, 241);
            AgentInfo_Button_Processes.FlatStyle = FlatStyle.Flat;
            AgentInfo_Button_Processes.Font = new Font("Segoe UI", 9.5F);
            AgentInfo_Button_Processes.ForeColor = Color.White;
            AgentInfo_Button_Processes.Location = new Point(1086, 312);
            AgentInfo_Button_Processes.Name = "AgentInfo_Button_Processes";
            AgentInfo_Button_Processes.Size = new Size(170, 34);
            AgentInfo_Button_Processes.TabIndex = 14;
            AgentInfo_Button_Processes.Text = "Processes";
            AgentInfo_Button_Processes.UseVisualStyleBackColor = false;
            AgentInfo_Button_Processes.Click += AgentInfo_Button_Processes_Click;
            // 
            // AgentInfo_Button_Passwords
            // 
            AgentInfo_Button_Passwords.BackColor = Color.FromArgb(99, 102, 241);
            AgentInfo_Button_Passwords.Cursor = Cursors.Hand;
            AgentInfo_Button_Passwords.FlatAppearance.BorderColor = Color.FromArgb(99, 102, 241);
            AgentInfo_Button_Passwords.FlatStyle = FlatStyle.Flat;
            AgentInfo_Button_Passwords.Font = new Font("Segoe UI", 9.5F);
            AgentInfo_Button_Passwords.ForeColor = Color.White;
            AgentInfo_Button_Passwords.Location = new Point(1086, 268);
            AgentInfo_Button_Passwords.Name = "AgentInfo_Button_Passwords";
            AgentInfo_Button_Passwords.Size = new Size(170, 34);
            AgentInfo_Button_Passwords.TabIndex = 13;
            AgentInfo_Button_Passwords.Text = "Passwords";
            AgentInfo_Button_Passwords.UseVisualStyleBackColor = false;
            AgentInfo_Button_Passwords.Click += AgentInfo_Button_Passwords_Click;
            // 
            // AgentInfo_Button_Keylogs
            // 
            AgentInfo_Button_Keylogs.BackColor = Color.FromArgb(99, 102, 241);
            AgentInfo_Button_Keylogs.Cursor = Cursors.Hand;
            AgentInfo_Button_Keylogs.FlatAppearance.BorderColor = Color.FromArgb(99, 102, 241);
            AgentInfo_Button_Keylogs.FlatStyle = FlatStyle.Flat;
            AgentInfo_Button_Keylogs.Font = new Font("Segoe UI", 9.5F);
            AgentInfo_Button_Keylogs.ForeColor = Color.White;
            AgentInfo_Button_Keylogs.Location = new Point(1086, 136);
            AgentInfo_Button_Keylogs.Name = "AgentInfo_Button_Keylogs";
            AgentInfo_Button_Keylogs.Size = new Size(170, 34);
            AgentInfo_Button_Keylogs.TabIndex = 12;
            AgentInfo_Button_Keylogs.Text = "Keylogs";
            AgentInfo_Button_Keylogs.UseVisualStyleBackColor = false;
            AgentInfo_Button_Keylogs.Click += AgentInfo_Button_Keylogs_Click;
            // 
            // AgentInfo_Button_Rules
            // 
            AgentInfo_Button_Rules.BackColor = Color.FromArgb(99, 102, 241);
            AgentInfo_Button_Rules.Cursor = Cursors.Hand;
            AgentInfo_Button_Rules.FlatAppearance.BorderColor = Color.FromArgb(99, 102, 241);
            AgentInfo_Button_Rules.FlatStyle = FlatStyle.Flat;
            AgentInfo_Button_Rules.Font = new Font("Segoe UI", 9.5F);
            AgentInfo_Button_Rules.ForeColor = Color.White;
            AgentInfo_Button_Rules.Location = new Point(1086, 92);
            AgentInfo_Button_Rules.Name = "AgentInfo_Button_Rules";
            AgentInfo_Button_Rules.Size = new Size(170, 34);
            AgentInfo_Button_Rules.TabIndex = 11;
            AgentInfo_Button_Rules.Text = "Rules";
            AgentInfo_Button_Rules.UseVisualStyleBackColor = false;
            AgentInfo_Button_Rules.Click += AgentInfo_Button_Rules_Click;
            // 
            // AgentInfo_Button_Screenshots
            // 
            AgentInfo_Button_Screenshots.BackColor = Color.FromArgb(99, 102, 241);
            AgentInfo_Button_Screenshots.Cursor = Cursors.Hand;
            AgentInfo_Button_Screenshots.FlatAppearance.BorderColor = Color.FromArgb(99, 102, 241);
            AgentInfo_Button_Screenshots.FlatStyle = FlatStyle.Flat;
            AgentInfo_Button_Screenshots.Font = new Font("Segoe UI", 9.5F);
            AgentInfo_Button_Screenshots.ForeColor = Color.White;
            AgentInfo_Button_Screenshots.Location = new Point(1086, 224);
            AgentInfo_Button_Screenshots.Name = "AgentInfo_Button_Screenshots";
            AgentInfo_Button_Screenshots.Size = new Size(170, 34);
            AgentInfo_Button_Screenshots.TabIndex = 10;
            AgentInfo_Button_Screenshots.Text = "Screenshots";
            AgentInfo_Button_Screenshots.UseVisualStyleBackColor = false;
            AgentInfo_Button_Screenshots.Click += AgentInfo_Button_Screenshots_Click;
            // 
            // AgentInfo_Button_BrowserHistory
            // 
            AgentInfo_Button_BrowserHistory.BackColor = Color.FromArgb(99, 102, 241);
            AgentInfo_Button_BrowserHistory.Cursor = Cursors.Hand;
            AgentInfo_Button_BrowserHistory.FlatAppearance.BorderColor = Color.FromArgb(99, 102, 241);
            AgentInfo_Button_BrowserHistory.FlatStyle = FlatStyle.Flat;
            AgentInfo_Button_BrowserHistory.Font = new Font("Segoe UI", 9.5F);
            AgentInfo_Button_BrowserHistory.ForeColor = Color.White;
            AgentInfo_Button_BrowserHistory.Location = new Point(1086, 180);
            AgentInfo_Button_BrowserHistory.Name = "AgentInfo_Button_BrowserHistory";
            AgentInfo_Button_BrowserHistory.Size = new Size(170, 34);
            AgentInfo_Button_BrowserHistory.TabIndex = 9;
            AgentInfo_Button_BrowserHistory.Text = "Browser History";
            AgentInfo_Button_BrowserHistory.UseVisualStyleBackColor = false;
            AgentInfo_Button_BrowserHistory.Click += AgentInfo_Button_BrowserHistory_Click;
            // 
            // AgentInfo_Button_Messages
            // 
            AgentInfo_Button_Messages.BackColor = Color.FromArgb(99, 102, 241);
            AgentInfo_Button_Messages.Cursor = Cursors.Hand;
            AgentInfo_Button_Messages.FlatAppearance.BorderColor = Color.FromArgb(99, 102, 241);
            AgentInfo_Button_Messages.FlatStyle = FlatStyle.Flat;
            AgentInfo_Button_Messages.Font = new Font("Segoe UI", 9.5F);
            AgentInfo_Button_Messages.ForeColor = Color.White;
            AgentInfo_Button_Messages.Location = new Point(1086, 48);
            AgentInfo_Button_Messages.Name = "AgentInfo_Button_Messages";
            AgentInfo_Button_Messages.Size = new Size(170, 34);
            AgentInfo_Button_Messages.TabIndex = 8;
            AgentInfo_Button_Messages.Text = "Messages";
            AgentInfo_Button_Messages.UseVisualStyleBackColor = false;
            AgentInfo_Button_Messages.Click += AgentInfo_Button_Messages_Click;
            // 
            // AgentInfo_RichText_ProblemDescription
            // 
            AgentInfo_RichText_ProblemDescription.BackColor = Color.FromArgb(38, 38, 60);
            AgentInfo_RichText_ProblemDescription.BorderStyle = BorderStyle.FixedSingle;
            AgentInfo_RichText_ProblemDescription.Font = new Font("Segoe UI", 9.5F);
            AgentInfo_RichText_ProblemDescription.ForeColor = Color.FromArgb(226, 232, 240);
            AgentInfo_RichText_ProblemDescription.Location = new Point(540, 236);
            AgentInfo_RichText_ProblemDescription.Name = "AgentInfo_RichText_ProblemDescription";
            AgentInfo_RichText_ProblemDescription.Size = new Size(480, 200);
            AgentInfo_RichText_ProblemDescription.TabIndex = 7;
            AgentInfo_RichText_ProblemDescription.Text = "";
            AgentInfo_RichText_ProblemDescription.Visible = false;
            // 
            // AgentInfo_RichText_Description
            // 
            AgentInfo_RichText_Description.BackColor = Color.FromArgb(38, 38, 60);
            AgentInfo_RichText_Description.BorderStyle = BorderStyle.FixedSingle;
            AgentInfo_RichText_Description.Font = new Font("Segoe UI", 9.5F);
            AgentInfo_RichText_Description.ForeColor = Color.FromArgb(226, 232, 240);
            AgentInfo_RichText_Description.Location = new Point(20, 236);
            AgentInfo_RichText_Description.Name = "AgentInfo_RichText_Description";
            AgentInfo_RichText_Description.Size = new Size(500, 200);
            AgentInfo_RichText_Description.TabIndex = 6;
            AgentInfo_RichText_Description.Text = "";
            // 
            // AgentInfo_Label_4
            // 
            AgentInfo_Label_4.AutoSize = true;
            AgentInfo_Label_4.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            AgentInfo_Label_4.ForeColor = Color.FromArgb(148, 163, 184);
            AgentInfo_Label_4.Location = new Point(20, 168);
            AgentInfo_Label_4.Name = "AgentInfo_Label_4";
            AgentInfo_Label_4.Size = new Size(48, 15);
            AgentInfo_Label_4.TabIndex = 5;
            AgentInfo_Label_4.Text = "Version";
            // 
            // AgentInfo_Label_5
            // 
            AgentInfo_Label_5.AutoSize = true;
            AgentInfo_Label_5.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            AgentInfo_Label_5.ForeColor = Color.FromArgb(148, 163, 184);
            AgentInfo_Label_5.Location = new Point(20, 214);
            AgentInfo_Label_5.Name = "AgentInfo_Label_5";
            AgentInfo_Label_5.Size = new Size(71, 15);
            AgentInfo_Label_5.TabIndex = 4;
            AgentInfo_Label_5.Text = "Description";
            // 
            // AgentInfo_Label_6
            // 
            AgentInfo_Label_6.AutoSize = true;
            AgentInfo_Label_6.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            AgentInfo_Label_6.ForeColor = Color.FromArgb(251, 113, 133);
            AgentInfo_Label_6.Location = new Point(540, 214);
            AgentInfo_Label_6.Name = "AgentInfo_Label_6";
            AgentInfo_Label_6.Size = new Size(121, 15);
            AgentInfo_Label_6.TabIndex = 3;
            AgentInfo_Label_6.Text = "Problem Description";
            AgentInfo_Label_6.Visible = false;
            // 
            // AgentInfo_Label_3
            // 
            AgentInfo_Label_3.AutoSize = true;
            AgentInfo_Label_3.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            AgentInfo_Label_3.ForeColor = Color.FromArgb(148, 163, 184);
            AgentInfo_Label_3.Location = new Point(20, 130);
            AgentInfo_Label_3.Name = "AgentInfo_Label_3";
            AgentInfo_Label_3.Size = new Size(103, 15);
            AgentInfo_Label_3.TabIndex = 2;
            AgentInfo_Label_3.Text = "Connection State";
            // 
            // AgentInfo_Label_2
            // 
            AgentInfo_Label_2.AutoSize = true;
            AgentInfo_Label_2.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            AgentInfo_Label_2.ForeColor = Color.FromArgb(148, 163, 184);
            AgentInfo_Label_2.Location = new Point(20, 90);
            AgentInfo_Label_2.Name = "AgentInfo_Label_2";
            AgentInfo_Label_2.Size = new Size(102, 15);
            AgentInfo_Label_2.TabIndex = 1;
            AgentInfo_Label_2.Text = "Connected Client";
            // 
            // AgentInfo_Label_1
            // 
            AgentInfo_Label_1.AutoSize = true;
            AgentInfo_Label_1.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            AgentInfo_Label_1.ForeColor = Color.FromArgb(148, 163, 184);
            AgentInfo_Label_1.Location = new Point(20, 50);
            AgentInfo_Label_1.Name = "AgentInfo_Label_1";
            AgentInfo_Label_1.Size = new Size(79, 15);
            AgentInfo_Label_1.TabIndex = 0;
            AgentInfo_Label_1.Text = "Computer ID";
            // 
            // AgentInfo_Button_Commands
            // 
            AgentInfo_Button_Commands.BackColor = Color.FromArgb(99, 102, 241);
            AgentInfo_Button_Commands.Cursor = Cursors.Hand;
            AgentInfo_Button_Commands.FlatAppearance.BorderColor = Color.FromArgb(99, 102, 241);
            AgentInfo_Button_Commands.FlatStyle = FlatStyle.Flat;
            AgentInfo_Button_Commands.Font = new Font("Segoe UI", 9.5F);
            AgentInfo_Button_Commands.ForeColor = Color.White;
            AgentInfo_Button_Commands.Location = new Point(1086, 356);
            AgentInfo_Button_Commands.Name = "AgentInfo_Button_Commands";
            AgentInfo_Button_Commands.Size = new Size(170, 34);
            AgentInfo_Button_Commands.TabIndex = 23;
            AgentInfo_Button_Commands.Text = "Commands";
            AgentInfo_Button_Commands.UseVisualStyleBackColor = false;
            AgentInfo_Button_Commands.Visible = false;
            AgentInfo_Button_Commands.Click += AgentInfo_Button_Commands_Click;
            // 
            // AgentList_Button_ResetFilter
            // 
            AgentList_Button_ResetFilter.BackColor = Color.FromArgb(38, 38, 60);
            AgentList_Button_ResetFilter.Cursor = Cursors.Hand;
            AgentList_Button_ResetFilter.FlatAppearance.BorderColor = Color.FromArgb(55, 55, 85);
            AgentList_Button_ResetFilter.FlatStyle = FlatStyle.Flat;
            AgentList_Button_ResetFilter.Font = new Font("Segoe UI", 9.5F);
            AgentList_Button_ResetFilter.ForeColor = Color.FromArgb(226, 232, 240);
            AgentList_Button_ResetFilter.Location = new Point(20, 178);
            AgentList_Button_ResetFilter.Name = "AgentList_Button_ResetFilter";
            AgentList_Button_ResetFilter.Size = new Size(140, 30);
            AgentList_Button_ResetFilter.TabIndex = 20;
            AgentList_Button_ResetFilter.Text = "Reset Filters";
            AgentList_Button_ResetFilter.UseVisualStyleBackColor = false;
            AgentList_Button_ResetFilter.Click += AgentList_Button_ResetFilter_Click;
            // 
            // AgentList_CheckBox_ByClientID
            // 
            AgentList_CheckBox_ByClientID.AutoSize = true;
            AgentList_CheckBox_ByClientID.BackColor = Color.Transparent;
            AgentList_CheckBox_ByClientID.Font = new Font("Segoe UI", 9.5F);
            AgentList_CheckBox_ByClientID.ForeColor = Color.FromArgb(226, 232, 240);
            AgentList_CheckBox_ByClientID.Location = new Point(786, 726);
            AgentList_CheckBox_ByClientID.Margin = new Padding(3, 2, 3, 2);
            AgentList_CheckBox_ByClientID.Name = "AgentList_CheckBox_ByClientID";
            AgentList_CheckBox_ByClientID.Size = new Size(92, 21);
            AgentList_CheckBox_ByClientID.TabIndex = 14;
            AgentList_CheckBox_ByClientID.Text = "By Client ID";
            AgentList_CheckBox_ByClientID.UseVisualStyleBackColor = false;
            // 
            // AgentList_Button_Search
            // 
            AgentList_Button_Search.BackColor = Color.FromArgb(99, 102, 241);
            AgentList_Button_Search.Cursor = Cursors.Hand;
            AgentList_Button_Search.FlatAppearance.BorderColor = Color.FromArgb(99, 102, 241);
            AgentList_Button_Search.FlatStyle = FlatStyle.Flat;
            AgentList_Button_Search.Font = new Font("Segoe UI", 9.5F);
            AgentList_Button_Search.ForeColor = Color.White;
            AgentList_Button_Search.Location = new Point(898, 722);
            AgentList_Button_Search.Margin = new Padding(3, 2, 3, 2);
            AgentList_Button_Search.Name = "AgentList_Button_Search";
            AgentList_Button_Search.Size = new Size(100, 30);
            AgentList_Button_Search.TabIndex = 13;
            AgentList_Button_Search.Text = "Search";
            AgentList_Button_Search.UseVisualStyleBackColor = false;
            AgentList_Button_Search.Click += AgentList_Button_Search_Click;
            // 
            // AgentList_TextBox_Search
            // 
            AgentList_TextBox_Search.BackColor = Color.FromArgb(38, 38, 60);
            AgentList_TextBox_Search.BorderStyle = BorderStyle.FixedSingle;
            AgentList_TextBox_Search.Font = new Font("Segoe UI", 9.5F);
            AgentList_TextBox_Search.ForeColor = Color.FromArgb(226, 232, 240);
            AgentList_TextBox_Search.Location = new Point(195, 724);
            AgentList_TextBox_Search.Margin = new Padding(3, 2, 3, 2);
            AgentList_TextBox_Search.Name = "AgentList_TextBox_Search";
            AgentList_TextBox_Search.PlaceholderText = "Search...";
            AgentList_TextBox_Search.Size = new Size(580, 24);
            AgentList_TextBox_Search.TabIndex = 12;
            // 
            // AgentList_CheckBox_FilterIsOutdated
            // 
            AgentList_CheckBox_FilterIsOutdated.AutoSize = true;
            AgentList_CheckBox_FilterIsOutdated.BackColor = Color.Transparent;
            AgentList_CheckBox_FilterIsOutdated.Font = new Font("Segoe UI", 9.5F);
            AgentList_CheckBox_FilterIsOutdated.ForeColor = Color.FromArgb(226, 232, 240);
            AgentList_CheckBox_FilterIsOutdated.Location = new Point(20, 140);
            AgentList_CheckBox_FilterIsOutdated.Margin = new Padding(3, 2, 3, 2);
            AgentList_CheckBox_FilterIsOutdated.Name = "AgentList_CheckBox_FilterIsOutdated";
            AgentList_CheckBox_FilterIsOutdated.Size = new Size(95, 21);
            AgentList_CheckBox_FilterIsOutdated.TabIndex = 11;
            AgentList_CheckBox_FilterIsOutdated.Text = "Is Outdated";
            AgentList_CheckBox_FilterIsOutdated.UseVisualStyleBackColor = false;
            AgentList_CheckBox_FilterIsOutdated.CheckedChanged += AgentList_CheckBox_FilterIsOutdated_CheckedChanged;
            // 
            // AgentList_Label_3
            // 
            AgentList_Label_3.AutoSize = true;
            AgentList_Label_3.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            AgentList_Label_3.ForeColor = Color.FromArgb(99, 102, 241);
            AgentList_Label_3.Location = new Point(20, 50);
            AgentList_Label_3.Name = "AgentList_Label_3";
            AgentList_Label_3.Size = new Size(50, 15);
            AgentList_Label_3.TabIndex = 10;
            AgentList_Label_3.Text = "FILTERS";
            // 
            // AgentList_CheckBox_FilterIsOnline
            // 
            AgentList_CheckBox_FilterIsOnline.AutoSize = true;
            AgentList_CheckBox_FilterIsOnline.BackColor = Color.Transparent;
            AgentList_CheckBox_FilterIsOnline.Font = new Font("Segoe UI", 9.5F);
            AgentList_CheckBox_FilterIsOnline.ForeColor = Color.FromArgb(226, 232, 240);
            AgentList_CheckBox_FilterIsOnline.Location = new Point(20, 108);
            AgentList_CheckBox_FilterIsOnline.Margin = new Padding(3, 2, 3, 2);
            AgentList_CheckBox_FilterIsOnline.Name = "AgentList_CheckBox_FilterIsOnline";
            AgentList_CheckBox_FilterIsOnline.Size = new Size(77, 21);
            AgentList_CheckBox_FilterIsOnline.TabIndex = 9;
            AgentList_CheckBox_FilterIsOnline.Text = "Is Online";
            AgentList_CheckBox_FilterIsOnline.UseVisualStyleBackColor = false;
            AgentList_CheckBox_FilterIsOnline.CheckedChanged += AgentList_CheckBox_FilterIsOffline_CheckedChanged;
            // 
            // AgentList_CheckBox_FilterRequireSupport
            // 
            AgentList_CheckBox_FilterRequireSupport.AutoSize = true;
            AgentList_CheckBox_FilterRequireSupport.BackColor = Color.Transparent;
            AgentList_CheckBox_FilterRequireSupport.Font = new Font("Segoe UI", 9.5F);
            AgentList_CheckBox_FilterRequireSupport.ForeColor = Color.FromArgb(226, 232, 240);
            AgentList_CheckBox_FilterRequireSupport.Location = new Point(20, 76);
            AgentList_CheckBox_FilterRequireSupport.Margin = new Padding(3, 2, 3, 2);
            AgentList_CheckBox_FilterRequireSupport.Name = "AgentList_CheckBox_FilterRequireSupport";
            AgentList_CheckBox_FilterRequireSupport.Size = new Size(129, 21);
            AgentList_CheckBox_FilterRequireSupport.TabIndex = 8;
            AgentList_CheckBox_FilterRequireSupport.Text = "Requires Support";
            AgentList_CheckBox_FilterRequireSupport.UseVisualStyleBackColor = false;
            AgentList_CheckBox_FilterRequireSupport.CheckedChanged += AgentList_CheckBox_FilterRequireSupport_CheckedChanged;
            // 
            // AgentList_Button_Back
            // 
            AgentList_Button_Back.BackColor = Color.FromArgb(38, 38, 60);
            AgentList_Button_Back.Cursor = Cursors.Hand;
            AgentList_Button_Back.FlatAppearance.BorderColor = Color.FromArgb(55, 55, 85);
            AgentList_Button_Back.FlatStyle = FlatStyle.Flat;
            AgentList_Button_Back.Font = new Font("Segoe UI", 9.5F);
            AgentList_Button_Back.ForeColor = Color.FromArgb(226, 232, 240);
            AgentList_Button_Back.Location = new Point(1170, 18);
            AgentList_Button_Back.Margin = new Padding(3, 2, 3, 2);
            AgentList_Button_Back.Name = "AgentList_Button_Back";
            AgentList_Button_Back.Size = new Size(90, 30);
            AgentList_Button_Back.TabIndex = 4;
            AgentList_Button_Back.Text = "Back";
            AgentList_Button_Back.UseVisualStyleBackColor = false;
            AgentList_Button_Back.Click += AgentList_Button_Back_Click;
            // 
            // AgentList_Button_Refresh
            // 
            AgentList_Button_Refresh.BackColor = Color.FromArgb(38, 38, 60);
            AgentList_Button_Refresh.Cursor = Cursors.Hand;
            AgentList_Button_Refresh.FlatAppearance.BorderColor = Color.FromArgb(55, 55, 85);
            AgentList_Button_Refresh.FlatStyle = FlatStyle.Flat;
            AgentList_Button_Refresh.Font = new Font("Segoe UI", 9.5F);
            AgentList_Button_Refresh.ForeColor = Color.FromArgb(226, 232, 240);
            AgentList_Button_Refresh.Location = new Point(20, 218);
            AgentList_Button_Refresh.Margin = new Padding(3, 2, 3, 2);
            AgentList_Button_Refresh.Name = "AgentList_Button_Refresh";
            AgentList_Button_Refresh.Size = new Size(140, 30);
            AgentList_Button_Refresh.TabIndex = 3;
            AgentList_Button_Refresh.Text = "Refresh";
            AgentList_Button_Refresh.UseVisualStyleBackColor = false;
            AgentList_Button_Refresh.Click += AgentList_Button_Refresh_Click;
            // 
            // AgentList_ListBox
            // 
            AgentList_ListBox.BackColor = Color.FromArgb(38, 38, 60);
            AgentList_ListBox.BorderStyle = BorderStyle.FixedSingle;
            AgentList_ListBox.Font = new Font("Segoe UI", 9.5F);
            AgentList_ListBox.ForeColor = Color.FromArgb(226, 232, 240);
            AgentList_ListBox.FormattingEnabled = true;
            AgentList_ListBox.Location = new Point(195, 48);
            AgentList_ListBox.Margin = new Padding(3, 2, 3, 2);
            AgentList_ListBox.Name = "AgentList_ListBox";
            AgentList_ListBox.Size = new Size(900, 648);
            AgentList_ListBox.TabIndex = 0;
            // 
            // BasicUserInfo_TextBox_ChangeLastName
            // 
            BasicUserInfo_TextBox_ChangeLastName.BackColor = Color.FromArgb(38, 38, 60);
            BasicUserInfo_TextBox_ChangeLastName.BorderStyle = BorderStyle.FixedSingle;
            BasicUserInfo_TextBox_ChangeLastName.Font = new Font("Segoe UI", 9.5F);
            BasicUserInfo_TextBox_ChangeLastName.ForeColor = Color.FromArgb(226, 232, 240);
            BasicUserInfo_TextBox_ChangeLastName.Location = new Point(160, 127);
            BasicUserInfo_TextBox_ChangeLastName.MaxLength = 20;
            BasicUserInfo_TextBox_ChangeLastName.Name = "BasicUserInfo_TextBox_ChangeLastName";
            BasicUserInfo_TextBox_ChangeLastName.Size = new Size(200, 24);
            BasicUserInfo_TextBox_ChangeLastName.TabIndex = 20;
            BasicUserInfo_TextBox_ChangeLastName.Visible = false;
            // 
            // BasicUserInfo_TextBox_ChangeFirstName
            // 
            BasicUserInfo_TextBox_ChangeFirstName.BackColor = Color.FromArgb(38, 38, 60);
            BasicUserInfo_TextBox_ChangeFirstName.BorderStyle = BorderStyle.FixedSingle;
            BasicUserInfo_TextBox_ChangeFirstName.Font = new Font("Segoe UI", 9.5F);
            BasicUserInfo_TextBox_ChangeFirstName.ForeColor = Color.FromArgb(226, 232, 240);
            BasicUserInfo_TextBox_ChangeFirstName.Location = new Point(160, 87);
            BasicUserInfo_TextBox_ChangeFirstName.MaxLength = 20;
            BasicUserInfo_TextBox_ChangeFirstName.Name = "BasicUserInfo_TextBox_ChangeFirstName";
            BasicUserInfo_TextBox_ChangeFirstName.Size = new Size(200, 24);
            BasicUserInfo_TextBox_ChangeFirstName.TabIndex = 19;
            BasicUserInfo_TextBox_ChangeFirstName.Visible = false;
            // 
            // BasicUserInfo_TextBox_ChangeUsername
            // 
            BasicUserInfo_TextBox_ChangeUsername.BackColor = Color.FromArgb(38, 38, 60);
            BasicUserInfo_TextBox_ChangeUsername.BorderStyle = BorderStyle.FixedSingle;
            BasicUserInfo_TextBox_ChangeUsername.Font = new Font("Segoe UI", 9.5F);
            BasicUserInfo_TextBox_ChangeUsername.ForeColor = Color.FromArgb(226, 232, 240);
            BasicUserInfo_TextBox_ChangeUsername.Location = new Point(160, 47);
            BasicUserInfo_TextBox_ChangeUsername.MaxLength = 20;
            BasicUserInfo_TextBox_ChangeUsername.Name = "BasicUserInfo_TextBox_ChangeUsername";
            BasicUserInfo_TextBox_ChangeUsername.Size = new Size(200, 24);
            BasicUserInfo_TextBox_ChangeUsername.TabIndex = 18;
            BasicUserInfo_TextBox_ChangeUsername.Visible = false;
            // 
            // BasicUserInfo_TextBox_AddComputer
            // 
            BasicUserInfo_TextBox_AddComputer.BackColor = Color.FromArgb(38, 38, 60);
            BasicUserInfo_TextBox_AddComputer.BorderStyle = BorderStyle.FixedSingle;
            BasicUserInfo_TextBox_AddComputer.Font = new Font("Segoe UI", 9.5F);
            BasicUserInfo_TextBox_AddComputer.ForeColor = Color.FromArgb(226, 232, 240);
            BasicUserInfo_TextBox_AddComputer.Location = new Point(530, 570);
            BasicUserInfo_TextBox_AddComputer.Name = "BasicUserInfo_TextBox_AddComputer";
            BasicUserInfo_TextBox_AddComputer.PlaceholderText = "Computer ID to add...";
            BasicUserInfo_TextBox_AddComputer.Size = new Size(560, 24);
            BasicUserInfo_TextBox_AddComputer.TabIndex = 16;
            // 
            // BasicUserInfo_Button_Remove
            // 
            BasicUserInfo_Button_Remove.BackColor = Color.FromArgb(239, 68, 68);
            BasicUserInfo_Button_Remove.Cursor = Cursors.Hand;
            BasicUserInfo_Button_Remove.FlatAppearance.BorderColor = Color.FromArgb(239, 68, 68);
            BasicUserInfo_Button_Remove.FlatStyle = FlatStyle.Flat;
            BasicUserInfo_Button_Remove.Font = new Font("Segoe UI", 9.5F);
            BasicUserInfo_Button_Remove.ForeColor = Color.White;
            BasicUserInfo_Button_Remove.Location = new Point(1160, 46);
            BasicUserInfo_Button_Remove.Name = "BasicUserInfo_Button_Remove";
            BasicUserInfo_Button_Remove.Size = new Size(100, 30);
            BasicUserInfo_Button_Remove.TabIndex = 15;
            BasicUserInfo_Button_Remove.Text = "Remove";
            BasicUserInfo_Button_Remove.UseVisualStyleBackColor = false;
            BasicUserInfo_Button_Remove.Click += BasicUserInfo_Button_Remove_Click;
            // 
            // BasicUserInfo_Button_AddComputer
            // 
            BasicUserInfo_Button_AddComputer.BackColor = Color.FromArgb(99, 102, 241);
            BasicUserInfo_Button_AddComputer.Cursor = Cursors.Hand;
            BasicUserInfo_Button_AddComputer.FlatAppearance.BorderColor = Color.FromArgb(99, 102, 241);
            BasicUserInfo_Button_AddComputer.FlatStyle = FlatStyle.Flat;
            BasicUserInfo_Button_AddComputer.Font = new Font("Segoe UI", 9.5F);
            BasicUserInfo_Button_AddComputer.ForeColor = Color.White;
            BasicUserInfo_Button_AddComputer.Location = new Point(1100, 568);
            BasicUserInfo_Button_AddComputer.Name = "BasicUserInfo_Button_AddComputer";
            BasicUserInfo_Button_AddComputer.Size = new Size(100, 30);
            BasicUserInfo_Button_AddComputer.TabIndex = 14;
            BasicUserInfo_Button_AddComputer.Text = "Add";
            BasicUserInfo_Button_AddComputer.UseVisualStyleBackColor = false;
            BasicUserInfo_Button_AddComputer.Click += BasicUserInfo_Button_AddComputer_Click;
            // 
            // BasicUserInfo_Button_Change
            // 
            BasicUserInfo_Button_Change.BackColor = Color.FromArgb(99, 102, 241);
            BasicUserInfo_Button_Change.Cursor = Cursors.Hand;
            BasicUserInfo_Button_Change.FlatAppearance.BorderColor = Color.FromArgb(99, 102, 241);
            BasicUserInfo_Button_Change.FlatStyle = FlatStyle.Flat;
            BasicUserInfo_Button_Change.Font = new Font("Segoe UI", 9.5F);
            BasicUserInfo_Button_Change.ForeColor = Color.White;
            BasicUserInfo_Button_Change.Location = new Point(20, 208);
            BasicUserInfo_Button_Change.Name = "BasicUserInfo_Button_Change";
            BasicUserInfo_Button_Change.Size = new Size(120, 30);
            BasicUserInfo_Button_Change.TabIndex = 13;
            BasicUserInfo_Button_Change.Text = "Edit User";
            BasicUserInfo_Button_Change.UseVisualStyleBackColor = false;
            BasicUserInfo_Button_Change.Click += BasicUserInfo_Button_Change_Click;
            // 
            // BasicUserInfo_Label_6
            // 
            BasicUserInfo_Label_6.AutoSize = true;
            BasicUserInfo_Label_6.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            BasicUserInfo_Label_6.ForeColor = Color.FromArgb(148, 163, 184);
            BasicUserInfo_Label_6.Location = new Point(530, 50);
            BasicUserInfo_Label_6.Name = "BasicUserInfo_Label_6";
            BasicUserInfo_Label_6.Size = new Size(131, 15);
            BasicUserInfo_Label_6.TabIndex = 12;
            BasicUserInfo_Label_6.Text = "Connected Computers";
            // 
            // BasicUserInfo_Label_CreatedTime
            // 
            BasicUserInfo_Label_CreatedTime.AutoSize = true;
            BasicUserInfo_Label_CreatedTime.Font = new Font("Segoe UI", 9.5F);
            BasicUserInfo_Label_CreatedTime.ForeColor = Color.FromArgb(226, 232, 240);
            BasicUserInfo_Label_CreatedTime.Location = new Point(160, 170);
            BasicUserInfo_Label_CreatedTime.Name = "BasicUserInfo_Label_CreatedTime";
            BasicUserInfo_Label_CreatedTime.Size = new Size(0, 17);
            BasicUserInfo_Label_CreatedTime.TabIndex = 11;
            // 
            // BasicUserInfo_Label_5
            // 
            BasicUserInfo_Label_5.AutoSize = true;
            BasicUserInfo_Label_5.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            BasicUserInfo_Label_5.ForeColor = Color.FromArgb(148, 163, 184);
            BasicUserInfo_Label_5.Location = new Point(20, 170);
            BasicUserInfo_Label_5.Name = "BasicUserInfo_Label_5";
            BasicUserInfo_Label_5.Size = new Size(51, 15);
            BasicUserInfo_Label_5.TabIndex = 10;
            BasicUserInfo_Label_5.Text = "Created";
            // 
            // BasicUserInfo_Label_4
            // 
            BasicUserInfo_Label_4.AutoSize = true;
            BasicUserInfo_Label_4.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            BasicUserInfo_Label_4.ForeColor = Color.FromArgb(148, 163, 184);
            BasicUserInfo_Label_4.Location = new Point(20, 258);
            BasicUserInfo_Label_4.Name = "BasicUserInfo_Label_4";
            BasicUserInfo_Label_4.Size = new Size(71, 15);
            BasicUserInfo_Label_4.TabIndex = 9;
            BasicUserInfo_Label_4.Text = "Description";
            // 
            // BasicUserInfo_RichText
            // 
            BasicUserInfo_RichText.BackColor = Color.FromArgb(38, 38, 60);
            BasicUserInfo_RichText.BorderStyle = BorderStyle.FixedSingle;
            BasicUserInfo_RichText.Font = new Font("Segoe UI", 9.5F);
            BasicUserInfo_RichText.ForeColor = Color.FromArgb(226, 232, 240);
            BasicUserInfo_RichText.Location = new Point(20, 280);
            BasicUserInfo_RichText.Name = "BasicUserInfo_RichText";
            BasicUserInfo_RichText.ReadOnly = true;
            BasicUserInfo_RichText.Size = new Size(460, 200);
            BasicUserInfo_RichText.TabIndex = 8;
            BasicUserInfo_RichText.Text = "";
            // 
            // BasicUserInfo_Label_LastName
            // 
            BasicUserInfo_Label_LastName.AutoSize = true;
            BasicUserInfo_Label_LastName.Font = new Font("Segoe UI", 9.5F);
            BasicUserInfo_Label_LastName.ForeColor = Color.FromArgb(226, 232, 240);
            BasicUserInfo_Label_LastName.Location = new Point(160, 130);
            BasicUserInfo_Label_LastName.Name = "BasicUserInfo_Label_LastName";
            BasicUserInfo_Label_LastName.Size = new Size(0, 17);
            BasicUserInfo_Label_LastName.TabIndex = 7;
            // 
            // BasicUserInfo_Label_FirstName
            // 
            BasicUserInfo_Label_FirstName.AutoSize = true;
            BasicUserInfo_Label_FirstName.Font = new Font("Segoe UI", 9.5F);
            BasicUserInfo_Label_FirstName.ForeColor = Color.FromArgb(226, 232, 240);
            BasicUserInfo_Label_FirstName.Location = new Point(160, 90);
            BasicUserInfo_Label_FirstName.Name = "BasicUserInfo_Label_FirstName";
            BasicUserInfo_Label_FirstName.Size = new Size(0, 17);
            BasicUserInfo_Label_FirstName.TabIndex = 6;
            // 
            // BasicUserInfo_Label_Username
            // 
            BasicUserInfo_Label_Username.AutoSize = true;
            BasicUserInfo_Label_Username.Font = new Font("Segoe UI", 9.5F);
            BasicUserInfo_Label_Username.ForeColor = Color.FromArgb(226, 232, 240);
            BasicUserInfo_Label_Username.Location = new Point(160, 50);
            BasicUserInfo_Label_Username.Name = "BasicUserInfo_Label_Username";
            BasicUserInfo_Label_Username.Size = new Size(0, 17);
            BasicUserInfo_Label_Username.TabIndex = 5;
            // 
            // BasicUserInfo_Label_3
            // 
            BasicUserInfo_Label_3.AutoSize = true;
            BasicUserInfo_Label_3.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            BasicUserInfo_Label_3.ForeColor = Color.FromArgb(148, 163, 184);
            BasicUserInfo_Label_3.Location = new Point(20, 130);
            BasicUserInfo_Label_3.Name = "BasicUserInfo_Label_3";
            BasicUserInfo_Label_3.Size = new Size(65, 15);
            BasicUserInfo_Label_3.TabIndex = 4;
            BasicUserInfo_Label_3.Text = "Last Name";
            // 
            // BasicUserInfo_Label_2
            // 
            BasicUserInfo_Label_2.AutoSize = true;
            BasicUserInfo_Label_2.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            BasicUserInfo_Label_2.ForeColor = Color.FromArgb(148, 163, 184);
            BasicUserInfo_Label_2.Location = new Point(20, 90);
            BasicUserInfo_Label_2.Name = "BasicUserInfo_Label_2";
            BasicUserInfo_Label_2.Size = new Size(67, 15);
            BasicUserInfo_Label_2.TabIndex = 3;
            BasicUserInfo_Label_2.Text = "First Name";
            // 
            // BasicUserInfo_Label_1
            // 
            BasicUserInfo_Label_1.AutoSize = true;
            BasicUserInfo_Label_1.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            BasicUserInfo_Label_1.ForeColor = Color.FromArgb(148, 163, 184);
            BasicUserInfo_Label_1.Location = new Point(20, 50);
            BasicUserInfo_Label_1.Name = "BasicUserInfo_Label_1";
            BasicUserInfo_Label_1.Size = new Size(64, 15);
            BasicUserInfo_Label_1.TabIndex = 2;
            BasicUserInfo_Label_1.Text = "Username";
            // 
            // BasicUserInfo_Button_BackToMainPage
            // 
            BasicUserInfo_Button_BackToMainPage.BackColor = Color.FromArgb(38, 38, 60);
            BasicUserInfo_Button_BackToMainPage.Cursor = Cursors.Hand;
            BasicUserInfo_Button_BackToMainPage.FlatAppearance.BorderColor = Color.FromArgb(55, 55, 85);
            BasicUserInfo_Button_BackToMainPage.FlatStyle = FlatStyle.Flat;
            BasicUserInfo_Button_BackToMainPage.Font = new Font("Segoe UI", 9.5F);
            BasicUserInfo_Button_BackToMainPage.ForeColor = Color.FromArgb(226, 232, 240);
            BasicUserInfo_Button_BackToMainPage.Location = new Point(1170, 18);
            BasicUserInfo_Button_BackToMainPage.Name = "BasicUserInfo_Button_BackToMainPage";
            BasicUserInfo_Button_BackToMainPage.Size = new Size(90, 30);
            BasicUserInfo_Button_BackToMainPage.TabIndex = 1;
            BasicUserInfo_Button_BackToMainPage.Text = "Back";
            BasicUserInfo_Button_BackToMainPage.UseVisualStyleBackColor = false;
            BasicUserInfo_Button_BackToMainPage.Click += BasicUserInfo_Button_BackToMainPage_Click;
            // 
            // BasicUserInfo_ListBox
            // 
            BasicUserInfo_ListBox.BackColor = Color.FromArgb(38, 38, 60);
            BasicUserInfo_ListBox.BorderStyle = BorderStyle.FixedSingle;
            BasicUserInfo_ListBox.Font = new Font("Segoe UI", 9.5F);
            BasicUserInfo_ListBox.ForeColor = Color.FromArgb(226, 232, 240);
            BasicUserInfo_ListBox.FormattingEnabled = true;
            BasicUserInfo_ListBox.Location = new Point(530, 78);
            BasicUserInfo_ListBox.Name = "BasicUserInfo_ListBox";
            BasicUserInfo_ListBox.Size = new Size(740, 478);
            BasicUserInfo_ListBox.TabIndex = 0;
            // 
            // AdminMainPage_AllUsers_ListBox
            // 
            AdminMainPage_AllUsers_ListBox.BackColor = Color.FromArgb(38, 38, 60);
            AdminMainPage_AllUsers_ListBox.BorderStyle = BorderStyle.FixedSingle;
            AdminMainPage_AllUsers_ListBox.Font = new Font("Segoe UI", 9.5F);
            AdminMainPage_AllUsers_ListBox.ForeColor = Color.FromArgb(226, 232, 240);
            AdminMainPage_AllUsers_ListBox.FormattingEnabled = true;
            AdminMainPage_AllUsers_ListBox.Location = new Point(310, 48);
            AdminMainPage_AllUsers_ListBox.Name = "AdminMainPage_AllUsers_ListBox";
            AdminMainPage_AllUsers_ListBox.Size = new Size(950, 716);
            AdminMainPage_AllUsers_ListBox.TabIndex = 1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            label1.ForeColor = Color.FromArgb(148, 163, 184);
            label1.Location = new Point(310, 26);
            label1.Name = "label1";
            label1.Size = new Size(55, 15);
            label1.TabIndex = 0;
            label1.Text = "All Users";
            // 
            // AdminMainPage_Label_1
            // 
            AdminMainPage_Label_1.AutoSize = true;
            AdminMainPage_Label_1.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            AdminMainPage_Label_1.ForeColor = Color.FromArgb(148, 163, 184);
            AdminMainPage_Label_1.Location = new Point(20, 50);
            AdminMainPage_Label_1.Name = "AdminMainPage_Label_1";
            AdminMainPage_Label_1.Size = new Size(94, 15);
            AdminMainPage_Label_1.TabIndex = 4;
            AdminMainPage_Label_1.Text = "Newest Version";
            // 
            // AdminMainPage_Label_2
            // 
            AdminMainPage_Label_2.AutoSize = true;
            AdminMainPage_Label_2.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            AdminMainPage_Label_2.ForeColor = Color.FromArgb(148, 163, 184);
            AdminMainPage_Label_2.Location = new Point(20, 80);
            AdminMainPage_Label_2.Name = "AdminMainPage_Label_2";
            AdminMainPage_Label_2.Size = new Size(68, 15);
            AdminMainPage_Label_2.TabIndex = 4;
            AdminMainPage_Label_2.Text = "Total Users";
            // 
            // AdminMainPage_Label_3
            // 
            AdminMainPage_Label_3.AutoSize = true;
            AdminMainPage_Label_3.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            AdminMainPage_Label_3.ForeColor = Color.FromArgb(148, 163, 184);
            AdminMainPage_Label_3.Location = new Point(20, 110);
            AdminMainPage_Label_3.Name = "AdminMainPage_Label_3";
            AdminMainPage_Label_3.Size = new Size(76, 15);
            AdminMainPage_Label_3.TabIndex = 4;
            AdminMainPage_Label_3.Text = "Total Agents";
            // 
            // AdminMainPage_Label_OverallAgents
            // 
            AdminMainPage_Label_OverallAgents.AutoSize = true;
            AdminMainPage_Label_OverallAgents.Font = new Font("Segoe UI", 9.5F);
            AdminMainPage_Label_OverallAgents.ForeColor = Color.FromArgb(226, 232, 240);
            AdminMainPage_Label_OverallAgents.Location = new Point(168, 110);
            AdminMainPage_Label_OverallAgents.Name = "AdminMainPage_Label_OverallAgents";
            AdminMainPage_Label_OverallAgents.Size = new Size(0, 17);
            AdminMainPage_Label_OverallAgents.TabIndex = 10;
            // 
            // AdminMainPage_Label_OverallUsers
            // 
            AdminMainPage_Label_OverallUsers.AutoSize = true;
            AdminMainPage_Label_OverallUsers.Font = new Font("Segoe UI", 9.5F);
            AdminMainPage_Label_OverallUsers.ForeColor = Color.FromArgb(226, 232, 240);
            AdminMainPage_Label_OverallUsers.Location = new Point(168, 80);
            AdminMainPage_Label_OverallUsers.Name = "AdminMainPage_Label_OverallUsers";
            AdminMainPage_Label_OverallUsers.Size = new Size(0, 17);
            AdminMainPage_Label_OverallUsers.TabIndex = 9;
            // 
            // AdminMainPage_Label_NewestVersion
            // 
            AdminMainPage_Label_NewestVersion.AutoSize = true;
            AdminMainPage_Label_NewestVersion.Font = new Font("Segoe UI", 9.5F);
            AdminMainPage_Label_NewestVersion.ForeColor = Color.FromArgb(226, 232, 240);
            AdminMainPage_Label_NewestVersion.Location = new Point(168, 50);
            AdminMainPage_Label_NewestVersion.Name = "AdminMainPage_Label_NewestVersion";
            AdminMainPage_Label_NewestVersion.Size = new Size(0, 17);
            AdminMainPage_Label_NewestVersion.TabIndex = 8;
            // 
            // AdminMainPage_Button_Refresh
            // 
            AdminMainPage_Button_Refresh.BackColor = Color.FromArgb(38, 38, 60);
            AdminMainPage_Button_Refresh.Cursor = Cursors.Hand;
            AdminMainPage_Button_Refresh.FlatAppearance.BorderColor = Color.FromArgb(55, 55, 85);
            AdminMainPage_Button_Refresh.FlatStyle = FlatStyle.Flat;
            AdminMainPage_Button_Refresh.Font = new Font("Segoe UI", 9.5F);
            AdminMainPage_Button_Refresh.ForeColor = Color.FromArgb(226, 232, 240);
            AdminMainPage_Button_Refresh.Location = new Point(20, 148);
            AdminMainPage_Button_Refresh.Name = "AdminMainPage_Button_Refresh";
            AdminMainPage_Button_Refresh.Size = new Size(120, 30);
            AdminMainPage_Button_Refresh.TabIndex = 20;
            AdminMainPage_Button_Refresh.Text = "Refresh";
            AdminMainPage_Button_Refresh.UseVisualStyleBackColor = false;
            AdminMainPage_Button_Refresh.Click += AdminMainPage_Button_Refresh_Click;
            // 
            // AdminMainPage_Button_AgentList
            // 
            AdminMainPage_Button_AgentList.BackColor = Color.FromArgb(99, 102, 241);
            AdminMainPage_Button_AgentList.Cursor = Cursors.Hand;
            AdminMainPage_Button_AgentList.FlatAppearance.BorderColor = Color.FromArgb(99, 102, 241);
            AdminMainPage_Button_AgentList.FlatStyle = FlatStyle.Flat;
            AdminMainPage_Button_AgentList.Font = new Font("Segoe UI", 9.5F);
            AdminMainPage_Button_AgentList.ForeColor = Color.White;
            AdminMainPage_Button_AgentList.Location = new Point(150, 148);
            AdminMainPage_Button_AgentList.Name = "AdminMainPage_Button_AgentList";
            AdminMainPage_Button_AgentList.Size = new Size(120, 30);
            AdminMainPage_Button_AgentList.TabIndex = 21;
            AdminMainPage_Button_AgentList.Text = "Agent List";
            AdminMainPage_Button_AgentList.UseVisualStyleBackColor = false;
            AdminMainPage_Button_AgentList.Click += AdminMainPage_Button_AgentList_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(18, 18, 30);
            ClientSize = new Size(1280, 801);
            Controls.Add(AdminMainPage_GroupBox);
            Controls.Add(GroupBox_ManagerLogin);
            Controls.Add(SessionID_GroupBox);
            Font = new Font("Segoe UI", 9.5F);
            MinimumSize = new Size(1280, 840);
            Name = "Form1";
            Text = "Admin Console";
            SessionID_GroupBox.ResumeLayout(false);
            SessionID_GroupBox.PerformLayout();
            GroupBox_ManagerLogin.ResumeLayout(false);
            GroupBox_ManagerLogin.PerformLayout();
            AdminMainPage_GroupBox.ResumeLayout(false);
            AdminMainPage_GroupBox.PerformLayout();
            BasicUserInfo_GroupBox.ResumeLayout(false);
            BasicUserInfo_GroupBox.PerformLayout();
            AgentList_GroupBox.ResumeLayout(false);
            AgentList_GroupBox.PerformLayout();
            AgentInfo_GroupBox.ResumeLayout(false);
            AgentInfo_GroupBox.PerformLayout();
            AgentMessageSpliter_GroupBox.ResumeLayout(false);
            AgentMessageSpliter_GroupBox.PerformLayout();
            AgentRule_GroupBox.ResumeLayout(false);
            AgentRule_GroupBox.PerformLayout();
            AgentCommand_GroupBox.ResumeLayout(false);
            AgentCommand_GroupBox.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox SessionID_GroupBox;
        private Button Button_SessonID;
        private TextBox TextBox_SessionID;
        private Label Label_SessionID;
        private Label SessionID_errorText;
        private GroupBox GroupBox_ManagerLogin;
        private TextBox LoginManager_Password_TextBox;
        private TextBox ManagerLogin_Username_TextBox;
        private Button LoginManager_Button;
        private Label LoginManager_Error_Label;
        private Label ManagerLogin_Password_Label;
        private Label LoginManager_UsernameLabel;
        private GroupBox AdminMainPage_GroupBox;
        private ListBox AdminMainPage_AllUsers_ListBox;
        private Label label1;
        private GroupBox BasicUserInfo_GroupBox;
        private Button BasicUserInfo_Button_BackToMainPage;
        private ListBox AgentMessageSpliter_ListBox;
        private Label BasicUserInfo_Label_1;
        private Label BasicUserInfo_Label_2;
        private Label BasicUserInfo_Label_3;
        private Label BasicUserInfo_Label_4;
        private RichTextBox AgentMessageSpliter_RichTextBox_Message;
        private Label BasicUserInfo_Label_Username;
        private Label BasicUserInfo_Label_FirstName;
        private Label BasicUserInfo_Label_LastName;
        private RichTextBox BasicUserInfo_RichText;
        private ListBox BasicUserInfo_ListBox;
        private Label BasicUserInfo_Label_5;
        private Label BasicUserInfo_Label_6;
        private Label BasicUserInfo_Label_CreatedTime;
        private Button BasicUserInfo_Button_Remove;
        private Button BasicUserInfo_Button_AddComputer;
        private Button BasicUserInfo_Button_Change;
        private TextBox BasicUserInfo_TextBox_ChangeUsername;
        private TextBox BasicUserInfo_TextBox_AddComputer;
        private TextBox BasicUserInfo_TextBox_ChangeLastName;
        private TextBox BasicUserInfo_TextBox_ChangeFirstName;
        private Label AgentMessageSpliter_Label_ID;
        private Label AdminMainPage_Label_OverallAgents;
        private Label AdminMainPage_Label_OverallUsers;
        private Label AdminMainPage_Label_3;
        private Label AdminMainPage_Label_2;
        private Label AdminMainPage_Label_1;
        private Label AdminMainPage_Label_NewestVersion;
        private GroupBox AgentList_GroupBox;
        private ListBox AgentList_ListBox;
        private CheckBox AgentList_CheckBox_FilterIsOnline;
        private CheckBox AgentList_CheckBox_FilterRequireSupport;
        private Button AgentList_Button_Back;
        private Button AgentList_Button_Refresh;
        private Label AgentList_Label_3;
        private CheckBox AgentList_CheckBox_FilterIsOutdated;
        private CheckBox AgentList_CheckBox_ByClientID;
        private Button AgentList_Button_Search;
        private TextBox AgentList_TextBox_Search;
        private Button AdminMainPage_Button_AgentList;
        private Button AdminMainPage_Button_Refresh;
        private Button AgentList_Button_ResetFilter;
        private GroupBox AgentInfo_GroupBox;
        private Label AgentInfo_Label_6;
        private Label AgentInfo_Label_5;
        private Label AgentInfo_Label_4;
        private Label AgentInfo_Label_3;
        private Label AgentInfo_Label_2;
        private Label AgentInfo_Label_1;
        private RichTextBox AgentInfo_RichText_Description;
        private RichTextBox AgentInfo_RichText_ProblemDescription;
        private Button AgentInfo_Button_Keylogs;
        private Button AgentInfo_Button_Rules;
        private Button AgentInfo_Button_Screenshots;
        private Button AgentInfo_Button_BrowserHistory;
        private Button AgentInfo_Button_Messages;
        private Button AgentInfo_Button_Passwords;
        private Button AgentInfo_Button_Back;
        private Button AgentInfo_Button_Processes;
        private Label AgentInfo_Label_CurrentVersion;
        private Label AgentInfo_Label_ConnectionState;
        private Label AgentInfo_Label_ConnectedClient;
        private Label AgentInfo_Label_Name;
        private Button AgentInfo_Button_Change;
        private TextBox AgentInfo_TextBox_ChangeClient;
        private Button AgentInfo_Button_Commands;
        private GroupBox AgentMessageSpliter_GroupBox;
        private Button AgentMessageSpliter_Button_Delete;
        private Label AgentMessageSpliter_Label_3;
        private Label AgentMessageSpliter_Label_2;
        private Label AgentMessageSpliter_Label_1;
        private Label AgentMessageSpliter_Label_MessageType;
        private Label AgentMessageSpliter_Label_ReceivedTime;
        private Label AgentMessageSpliter_Label_Condition;
        private Button AgentMessageSpliter_Button_Back;
        private Button AgentMessageSpliter_Button_Refresh;
        private GroupBox AgentRule_GroupBox;
        private Label AgentRule_Label_1;
        private RichTextBox AgentRule_RichText_CurrentRule;
        private Button AgentRule_Button_Edit;
        private Button AgentRule_Button_Back;
        private RichTextBox AgentRule_RichText_Functions;
        private Label AgentRule_Label_CreatedTime;
        private Label AgentRule_Label_3;
        private Label AgentRule_Label_ID;
        private Label AgentRule_Label_2;
        private GroupBox AgentCommand_GroupBox;
        private RichTextBox AgentCommand_RichText_Guide;
        private Button AgentCommand_Button_Back;
        private Label label6;
        private RichTextBox AgentCommand_RichText_Command;
        private Button AgentCommand_Button_Send;
        private ListBox AgentCommand_ListBox_CommandList;
        private Label label2;
        private Label AgentCommand_Label_ID;
        private Label label4;
        private Label Command;
        private RichTextBox AgentCommand_RichBox_LastOutput;
        private RichTextBox AgentCommand_RichText_LastCommand;
    }
}
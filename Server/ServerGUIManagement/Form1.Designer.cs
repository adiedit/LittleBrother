namespace ServerGUIManagement
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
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
            SuspendLayout();
            // 
            // SessionID_GroupBox
            // 
            SessionID_GroupBox.Controls.Add(SessionID_errorText);
            SessionID_GroupBox.Controls.Add(Label_SessionID);
            SessionID_GroupBox.Controls.Add(Button_SessonID);
            SessionID_GroupBox.Controls.Add(TextBox_SessionID);
            SessionID_GroupBox.Location = new Point(107, 82);
            SessionID_GroupBox.Name = "SessionID_GroupBox";
            SessionID_GroupBox.Size = new Size(577, 303);
            SessionID_GroupBox.TabIndex = 0;
            SessionID_GroupBox.TabStop = false;
            SessionID_GroupBox.Text = "SessionID";
            // 
            // SessionID_errorText
            // 
            SessionID_errorText.AutoSize = true;
            SessionID_errorText.Location = new Point(275, 253);
            SessionID_errorText.Name = "SessionID_errorText";
            SessionID_errorText.Size = new Size(0, 15);
            SessionID_errorText.TabIndex = 3;
            // 
            // Label_SessionID
            // 
            Label_SessionID.AutoSize = true;
            Label_SessionID.Location = new Point(227, 93);
            Label_SessionID.Name = "Label_SessionID";
            Label_SessionID.Size = new Size(111, 15);
            Label_SessionID.TabIndex = 2;
            Label_SessionID.Text = "Write the Session ID";
            // 
            // Button_SessonID
            // 
            Button_SessonID.Location = new Point(227, 180);
            Button_SessonID.Name = "Button_SessonID";
            Button_SessonID.Size = new Size(109, 37);
            Button_SessonID.TabIndex = 1;
            Button_SessonID.Text = "Enter";
            Button_SessonID.UseVisualStyleBackColor = true;
            Button_SessonID.Click += Button_SessonID_Click;
            // 
            // TextBox_SessionID
            // 
            TextBox_SessionID.Location = new Point(114, 135);
            TextBox_SessionID.Name = "TextBox_SessionID";
            TextBox_SessionID.Size = new Size(351, 23);
            TextBox_SessionID.TabIndex = 0;
            // 
            // GroupBox_ManagerLogin
            // 
            GroupBox_ManagerLogin.Controls.Add(LoginManager_Password_TextBox);
            GroupBox_ManagerLogin.Controls.Add(ManagerLogin_Username_TextBox);
            GroupBox_ManagerLogin.Controls.Add(LoginManager_Button);
            GroupBox_ManagerLogin.Controls.Add(LoginManager_Error_Label);
            GroupBox_ManagerLogin.Controls.Add(ManagerLogin_Password_Label);
            GroupBox_ManagerLogin.Controls.Add(LoginManager_UsernameLabel);
            GroupBox_ManagerLogin.Location = new Point(183, 100);
            GroupBox_ManagerLogin.Name = "GroupBox_ManagerLogin";
            GroupBox_ManagerLogin.Size = new Size(407, 285);
            GroupBox_ManagerLogin.TabIndex = 1;
            GroupBox_ManagerLogin.TabStop = false;
            GroupBox_ManagerLogin.Text = "Manager Login";
            GroupBox_ManagerLogin.Visible = false;
            // 
            // LoginManager_Password_TextBox
            // 
            LoginManager_Password_TextBox.Location = new Point(31, 152);
            LoginManager_Password_TextBox.MaxLength = 20;
            LoginManager_Password_TextBox.Name = "LoginManager_Password_TextBox";
            LoginManager_Password_TextBox.PasswordChar = '*';
            LoginManager_Password_TextBox.Size = new Size(333, 23);
            LoginManager_Password_TextBox.TabIndex = 5;
            // 
            // ManagerLogin_Username_TextBox
            // 
            ManagerLogin_Username_TextBox.Location = new Point(31, 69);
            ManagerLogin_Username_TextBox.MaxLength = 20;
            ManagerLogin_Username_TextBox.Name = "ManagerLogin_Username_TextBox";
            ManagerLogin_Username_TextBox.Size = new Size(333, 23);
            ManagerLogin_Username_TextBox.TabIndex = 4;
            // 
            // LoginManager_Button
            // 
            LoginManager_Button.Location = new Point(172, 204);
            LoginManager_Button.Name = "LoginManager_Button";
            LoginManager_Button.Size = new Size(56, 23);
            LoginManager_Button.TabIndex = 3;
            LoginManager_Button.Text = "Login";
            LoginManager_Button.UseVisualStyleBackColor = true;
            LoginManager_Button.Click += LoginManager_Button_Click;
            // 
            // LoginManager_Error_Label
            // 
            LoginManager_Error_Label.AutoSize = true;
            LoginManager_Error_Label.Location = new Point(172, 235);
            LoginManager_Error_Label.Name = "LoginManager_Error_Label";
            LoginManager_Error_Label.Size = new Size(0, 15);
            LoginManager_Error_Label.TabIndex = 2;
            // 
            // ManagerLogin_Password_Label
            // 
            ManagerLogin_Password_Label.AutoSize = true;
            ManagerLogin_Password_Label.Location = new Point(175, 122);
            ManagerLogin_Password_Label.Name = "ManagerLogin_Password_Label";
            ManagerLogin_Password_Label.Size = new Size(57, 15);
            ManagerLogin_Password_Label.TabIndex = 1;
            ManagerLogin_Password_Label.Text = "Password";
            // 
            // LoginManager_UsernameLabel
            // 
            LoginManager_UsernameLabel.AutoSize = true;
            LoginManager_UsernameLabel.Location = new Point(172, 41);
            LoginManager_UsernameLabel.Name = "LoginManager_UsernameLabel";
            LoginManager_UsernameLabel.Size = new Size(60, 15);
            LoginManager_UsernameLabel.TabIndex = 0;
            LoginManager_UsernameLabel.Text = "Username";
            // 
            // AdminMainPage_GroupBox
            // 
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
            AdminMainPage_GroupBox.Location = new Point(0, 1);
            AdminMainPage_GroupBox.Name = "AdminMainPage_GroupBox";
            AdminMainPage_GroupBox.Size = new Size(801, 458);
            AdminMainPage_GroupBox.TabIndex = 6;
            AdminMainPage_GroupBox.TabStop = false;
            AdminMainPage_GroupBox.Text = "Admin Main Page";
            AdminMainPage_GroupBox.Visible = false;
            // 
            // BasicUserInfo_GroupBox
            // 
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
            BasicUserInfo_GroupBox.Location = new Point(0, 0);
            BasicUserInfo_GroupBox.Name = "BasicUserInfo_GroupBox";
            BasicUserInfo_GroupBox.Size = new Size(801, 458);
            BasicUserInfo_GroupBox.TabIndex = 4;
            BasicUserInfo_GroupBox.TabStop = false;
            BasicUserInfo_GroupBox.Text = "BasicUserInfo";
            BasicUserInfo_GroupBox.Visible = false;
            // 
            // AgentList_GroupBox
            // 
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
            AgentList_GroupBox.Location = new Point(0, 0);
            AgentList_GroupBox.Margin = new Padding(3, 2, 3, 2);
            AgentList_GroupBox.Name = "AgentList_GroupBox";
            AgentList_GroupBox.Padding = new Padding(3, 2, 3, 2);
            AgentList_GroupBox.Size = new Size(801, 452);
            AgentList_GroupBox.TabIndex = 11;
            AgentList_GroupBox.TabStop = false;
            AgentList_GroupBox.Text = "AgentList";
            AgentList_GroupBox.Visible = false;
            // 
            // AgentList_Button_ResetFilter
            // 
            AgentList_Button_ResetFilter.Location = new Point(33, 139);
            AgentList_Button_ResetFilter.Name = "AgentList_Button_ResetFilter";
            AgentList_Button_ResetFilter.Size = new Size(75, 23);
            AgentList_Button_ResetFilter.TabIndex = 20;
            AgentList_Button_ResetFilter.Text = "Reset Filter";
            AgentList_Button_ResetFilter.UseVisualStyleBackColor = true;
            AgentList_Button_ResetFilter.Click += AgentList_Button_ResetFilter_Click;
            // 
            // AgentList_CheckBox_ByClientID
            // 
            AgentList_CheckBox_ByClientID.AutoSize = true;
            AgentList_CheckBox_ByClientID.Location = new Point(387, 400);
            AgentList_CheckBox_ByClientID.Margin = new Padding(3, 2, 3, 2);
            AgentList_CheckBox_ByClientID.Name = "AgentList_CheckBox_ByClientID";
            AgentList_CheckBox_ByClientID.Size = new Size(86, 19);
            AgentList_CheckBox_ByClientID.TabIndex = 14;
            AgentList_CheckBox_ByClientID.Text = "By client_id";
            AgentList_CheckBox_ByClientID.UseVisualStyleBackColor = true;
            // 
            // AgentList_Button_Search
            // 
            AgentList_Button_Search.Location = new Point(312, 371);
            AgentList_Button_Search.Margin = new Padding(3, 2, 3, 2);
            AgentList_Button_Search.Name = "AgentList_Button_Search";
            AgentList_Button_Search.Size = new Size(70, 22);
            AgentList_Button_Search.TabIndex = 13;
            AgentList_Button_Search.Text = "Search";
            AgentList_Button_Search.UseVisualStyleBackColor = true;
            AgentList_Button_Search.Click += AgentList_Button_Search_Click;
            // 
            // AgentList_TextBox_Search
            // 
            AgentList_TextBox_Search.Location = new Point(387, 372);
            AgentList_TextBox_Search.Margin = new Padding(3, 2, 3, 2);
            AgentList_TextBox_Search.Name = "AgentList_TextBox_Search";
            AgentList_TextBox_Search.Size = new Size(190, 23);
            AgentList_TextBox_Search.TabIndex = 12;
            // 
            // AgentList_CheckBox_FilterIsOutdated
            // 
            AgentList_CheckBox_FilterIsOutdated.AutoSize = true;
            AgentList_CheckBox_FilterIsOutdated.Location = new Point(35, 107);
            AgentList_CheckBox_FilterIsOutdated.Margin = new Padding(3, 2, 3, 2);
            AgentList_CheckBox_FilterIsOutdated.Name = "AgentList_CheckBox_FilterIsOutdated";
            AgentList_CheckBox_FilterIsOutdated.Size = new Size(87, 19);
            AgentList_CheckBox_FilterIsOutdated.TabIndex = 11;
            AgentList_CheckBox_FilterIsOutdated.Text = "Is Outdated";
            AgentList_CheckBox_FilterIsOutdated.UseVisualStyleBackColor = true;
            AgentList_CheckBox_FilterIsOutdated.CheckedChanged += AgentList_CheckBox_FilterIsOutdated_CheckedChanged;
            // 
            // AgentList_Label_3
            // 
            AgentList_Label_3.AutoSize = true;
            AgentList_Label_3.Location = new Point(45, 28);
            AgentList_Label_3.Name = "AgentList_Label_3";
            AgentList_Label_3.Size = new Size(33, 15);
            AgentList_Label_3.TabIndex = 10;
            AgentList_Label_3.Text = "Filter";
            // 
            // AgentList_CheckBox_FilterIsOnline
            // 
            AgentList_CheckBox_FilterIsOnline.AutoSize = true;
            AgentList_CheckBox_FilterIsOnline.Location = new Point(35, 79);
            AgentList_CheckBox_FilterIsOnline.Margin = new Padding(3, 2, 3, 2);
            AgentList_CheckBox_FilterIsOnline.Name = "AgentList_CheckBox_FilterIsOnline";
            AgentList_CheckBox_FilterIsOnline.Size = new Size(72, 19);
            AgentList_CheckBox_FilterIsOnline.TabIndex = 9;
            AgentList_CheckBox_FilterIsOnline.Text = "Is Online";
            AgentList_CheckBox_FilterIsOnline.UseVisualStyleBackColor = true;
            AgentList_CheckBox_FilterIsOnline.CheckedChanged += AgentList_CheckBox_FilterIsOffline_CheckedChanged;
            // 
            // AgentList_CheckBox_FilterRequireSupport
            // 
            AgentList_CheckBox_FilterRequireSupport.AutoSize = true;
            AgentList_CheckBox_FilterRequireSupport.Location = new Point(35, 53);
            AgentList_CheckBox_FilterRequireSupport.Margin = new Padding(3, 2, 3, 2);
            AgentList_CheckBox_FilterRequireSupport.Name = "AgentList_CheckBox_FilterRequireSupport";
            AgentList_CheckBox_FilterRequireSupport.Size = new Size(111, 19);
            AgentList_CheckBox_FilterRequireSupport.TabIndex = 8;
            AgentList_CheckBox_FilterRequireSupport.Text = "Reqiure Support";
            AgentList_CheckBox_FilterRequireSupport.UseVisualStyleBackColor = true;
            AgentList_CheckBox_FilterRequireSupport.CheckedChanged += AgentList_CheckBox_FilterRequireSupport_CheckedChanged;
            // 
            // AgentList_Button_Back
            // 
            AgentList_Button_Back.Location = new Point(689, 18);
            AgentList_Button_Back.Margin = new Padding(3, 2, 3, 2);
            AgentList_Button_Back.Name = "AgentList_Button_Back";
            AgentList_Button_Back.Size = new Size(82, 22);
            AgentList_Button_Back.TabIndex = 4;
            AgentList_Button_Back.Text = "Back";
            AgentList_Button_Back.UseVisualStyleBackColor = true;
            AgentList_Button_Back.Click += AgentList_Button_Back_Click;
            // 
            // AgentList_Button_Refresh
            // 
            AgentList_Button_Refresh.Location = new Point(33, 189);
            AgentList_Button_Refresh.Margin = new Padding(3, 2, 3, 2);
            AgentList_Button_Refresh.Name = "AgentList_Button_Refresh";
            AgentList_Button_Refresh.Size = new Size(82, 22);
            AgentList_Button_Refresh.TabIndex = 3;
            AgentList_Button_Refresh.Text = "Refresh";
            AgentList_Button_Refresh.UseVisualStyleBackColor = true;
            AgentList_Button_Refresh.Click += AgentList_Button_Refresh_Click;
            // 
            // AgentList_ListBox
            // 
            AgentList_ListBox.FormattingEnabled = true;
            AgentList_ListBox.Location = new Point(276, 18);
            AgentList_ListBox.Margin = new Padding(3, 2, 3, 2);
            AgentList_ListBox.Name = "AgentList_ListBox";
            AgentList_ListBox.Size = new Size(335, 349);
            AgentList_ListBox.TabIndex = 0;
            // 
            // BasicUserInfo_TextBox_ChangeLastName
            // 
            BasicUserInfo_TextBox_ChangeLastName.Location = new Point(140, 142);
            BasicUserInfo_TextBox_ChangeLastName.MaxLength = 20;
            BasicUserInfo_TextBox_ChangeLastName.Name = "BasicUserInfo_TextBox_ChangeLastName";
            BasicUserInfo_TextBox_ChangeLastName.Size = new Size(100, 23);
            BasicUserInfo_TextBox_ChangeLastName.TabIndex = 20;
            BasicUserInfo_TextBox_ChangeLastName.Visible = false;
            // 
            // BasicUserInfo_TextBox_ChangeFirstName
            // 
            BasicUserInfo_TextBox_ChangeFirstName.Location = new Point(140, 97);
            BasicUserInfo_TextBox_ChangeFirstName.MaxLength = 20;
            BasicUserInfo_TextBox_ChangeFirstName.Name = "BasicUserInfo_TextBox_ChangeFirstName";
            BasicUserInfo_TextBox_ChangeFirstName.Size = new Size(100, 23);
            BasicUserInfo_TextBox_ChangeFirstName.TabIndex = 19;
            BasicUserInfo_TextBox_ChangeFirstName.Visible = false;
            // 
            // BasicUserInfo_TextBox_ChangeUsername
            // 
            BasicUserInfo_TextBox_ChangeUsername.Location = new Point(140, 56);
            BasicUserInfo_TextBox_ChangeUsername.MaxLength = 20;
            BasicUserInfo_TextBox_ChangeUsername.Name = "BasicUserInfo_TextBox_ChangeUsername";
            BasicUserInfo_TextBox_ChangeUsername.Size = new Size(100, 23);
            BasicUserInfo_TextBox_ChangeUsername.TabIndex = 18;
            BasicUserInfo_TextBox_ChangeUsername.Visible = false;
            // 
            // BasicUserInfo_TextBox_AddComputer
            // 
            BasicUserInfo_TextBox_AddComputer.Location = new Point(554, 369);
            BasicUserInfo_TextBox_AddComputer.Name = "BasicUserInfo_TextBox_AddComputer";
            BasicUserInfo_TextBox_AddComputer.Size = new Size(235, 23);
            BasicUserInfo_TextBox_AddComputer.TabIndex = 16;
            // 
            // BasicUserInfo_Button_Remove
            // 
            BasicUserInfo_Button_Remove.Location = new Point(473, 74);
            BasicUserInfo_Button_Remove.Name = "BasicUserInfo_Button_Remove";
            BasicUserInfo_Button_Remove.Size = new Size(75, 23);
            BasicUserInfo_Button_Remove.TabIndex = 15;
            BasicUserInfo_Button_Remove.Text = "Remove";
            BasicUserInfo_Button_Remove.UseVisualStyleBackColor = true;
            BasicUserInfo_Button_Remove.Click += BasicUserInfo_Button_Remove_Click;
            // 
            // BasicUserInfo_Button_AddComputer
            // 
            BasicUserInfo_Button_AddComputer.Location = new Point(473, 369);
            BasicUserInfo_Button_AddComputer.Name = "BasicUserInfo_Button_AddComputer";
            BasicUserInfo_Button_AddComputer.Size = new Size(75, 23);
            BasicUserInfo_Button_AddComputer.TabIndex = 14;
            BasicUserInfo_Button_AddComputer.Text = "Add Computer";
            BasicUserInfo_Button_AddComputer.UseVisualStyleBackColor = true;
            BasicUserInfo_Button_AddComputer.Click += BasicUserInfo_Button_AddComputer_Click;
            // 
            // BasicUserInfo_Button_Change
            // 
            BasicUserInfo_Button_Change.Location = new Point(262, 97);
            BasicUserInfo_Button_Change.Name = "BasicUserInfo_Button_Change";
            BasicUserInfo_Button_Change.Size = new Size(75, 23);
            BasicUserInfo_Button_Change.TabIndex = 13;
            BasicUserInfo_Button_Change.Text = "Change";
            BasicUserInfo_Button_Change.UseVisualStyleBackColor = true;
            BasicUserInfo_Button_Change.Click += BasicUserInfo_Button_Change_Click;
            // 
            // BasicUserInfo_Label_6
            // 
            BasicUserInfo_Label_6.AutoSize = true;
            BasicUserInfo_Label_6.Location = new Point(608, 56);
            BasicUserInfo_Label_6.Name = "BasicUserInfo_Label_6";
            BasicUserInfo_Label_6.Size = new Size(129, 15);
            BasicUserInfo_Label_6.TabIndex = 12;
            BasicUserInfo_Label_6.Text = "Connected_Computers";
            // 
            // BasicUserInfo_Label_CreatedTime
            // 
            BasicUserInfo_Label_CreatedTime.AutoSize = true;
            BasicUserInfo_Label_CreatedTime.Location = new Point(140, 189);
            BasicUserInfo_Label_CreatedTime.Name = "BasicUserInfo_Label_CreatedTime";
            BasicUserInfo_Label_CreatedTime.Size = new Size(0, 15);
            BasicUserInfo_Label_CreatedTime.TabIndex = 11;
            // 
            // BasicUserInfo_Label_5
            // 
            BasicUserInfo_Label_5.AutoSize = true;
            BasicUserInfo_Label_5.Location = new Point(50, 189);
            BasicUserInfo_Label_5.Name = "BasicUserInfo_Label_5";
            BasicUserInfo_Label_5.Size = new Size(83, 15);
            BasicUserInfo_Label_5.TabIndex = 10;
            BasicUserInfo_Label_5.Text = "CreatedTime : ";
            // 
            // BasicUserInfo_Label_4
            // 
            BasicUserInfo_Label_4.AutoSize = true;
            BasicUserInfo_Label_4.Location = new Point(53, 228);
            BasicUserInfo_Label_4.Name = "BasicUserInfo_Label_4";
            BasicUserInfo_Label_4.Size = new Size(67, 15);
            BasicUserInfo_Label_4.TabIndex = 9;
            BasicUserInfo_Label_4.Text = "Description";
            // 
            // BasicUserInfo_RichText
            // 
            BasicUserInfo_RichText.Location = new Point(6, 255);
            BasicUserInfo_RichText.Name = "BasicUserInfo_RichText";
            BasicUserInfo_RichText.ReadOnly = true;
            BasicUserInfo_RichText.Size = new Size(436, 175);
            BasicUserInfo_RichText.TabIndex = 8;
            BasicUserInfo_RichText.Text = "";
            // 
            // BasicUserInfo_Label_LastName
            // 
            BasicUserInfo_Label_LastName.AutoSize = true;
            BasicUserInfo_Label_LastName.Location = new Point(140, 144);
            BasicUserInfo_Label_LastName.Name = "BasicUserInfo_Label_LastName";
            BasicUserInfo_Label_LastName.Size = new Size(0, 15);
            BasicUserInfo_Label_LastName.TabIndex = 7;
            // 
            // BasicUserInfo_Label_FirstName
            // 
            BasicUserInfo_Label_FirstName.AutoSize = true;
            BasicUserInfo_Label_FirstName.Location = new Point(140, 104);
            BasicUserInfo_Label_FirstName.Name = "BasicUserInfo_Label_FirstName";
            BasicUserInfo_Label_FirstName.Size = new Size(0, 15);
            BasicUserInfo_Label_FirstName.TabIndex = 6;
            // 
            // BasicUserInfo_Label_Username
            // 
            BasicUserInfo_Label_Username.AutoSize = true;
            BasicUserInfo_Label_Username.Location = new Point(140, 56);
            BasicUserInfo_Label_Username.Name = "BasicUserInfo_Label_Username";
            BasicUserInfo_Label_Username.Size = new Size(0, 15);
            BasicUserInfo_Label_Username.TabIndex = 5;
            // 
            // BasicUserInfo_Label_3
            // 
            BasicUserInfo_Label_3.AutoSize = true;
            BasicUserInfo_Label_3.Location = new Point(50, 144);
            BasicUserInfo_Label_3.Name = "BasicUserInfo_Label_3";
            BasicUserInfo_Label_3.Size = new Size(69, 15);
            BasicUserInfo_Label_3.TabIndex = 4;
            BasicUserInfo_Label_3.Text = "LastName : ";
            // 
            // BasicUserInfo_Label_2
            // 
            BasicUserInfo_Label_2.AutoSize = true;
            BasicUserInfo_Label_2.Location = new Point(50, 100);
            BasicUserInfo_Label_2.Name = "BasicUserInfo_Label_2";
            BasicUserInfo_Label_2.Size = new Size(70, 15);
            BasicUserInfo_Label_2.TabIndex = 3;
            BasicUserInfo_Label_2.Text = "FirstName : ";
            // 
            // BasicUserInfo_Label_1
            // 
            BasicUserInfo_Label_1.AutoSize = true;
            BasicUserInfo_Label_1.Location = new Point(50, 56);
            BasicUserInfo_Label_1.Name = "BasicUserInfo_Label_1";
            BasicUserInfo_Label_1.Size = new Size(69, 15);
            BasicUserInfo_Label_1.TabIndex = 2;
            BasicUserInfo_Label_1.Text = "Username : ";
            // 
            // BasicUserInfo_Button_BackToMainPage
            // 
            BasicUserInfo_Button_BackToMainPage.Location = new Point(714, 15);
            BasicUserInfo_Button_BackToMainPage.Name = "BasicUserInfo_Button_BackToMainPage";
            BasicUserInfo_Button_BackToMainPage.Size = new Size(75, 23);
            BasicUserInfo_Button_BackToMainPage.TabIndex = 1;
            BasicUserInfo_Button_BackToMainPage.Text = "Back";
            BasicUserInfo_Button_BackToMainPage.UseVisualStyleBackColor = true;
            BasicUserInfo_Button_BackToMainPage.Click += BasicUserInfo_Button_BackToMainPage_Click;
            // 
            // BasicUserInfo_ListBox
            // 
            BasicUserInfo_ListBox.FormattingEnabled = true;
            BasicUserInfo_ListBox.Location = new Point(554, 74);
            BasicUserInfo_ListBox.Name = "BasicUserInfo_ListBox";
            BasicUserInfo_ListBox.Size = new Size(235, 289);
            BasicUserInfo_ListBox.TabIndex = 0;
            // 
            // AdminMainPage_AllUsers_ListBox
            // 
            AdminMainPage_AllUsers_ListBox.FormattingEnabled = true;
            AdminMainPage_AllUsers_ListBox.Location = new Point(317, 0);
            AdminMainPage_AllUsers_ListBox.Name = "AdminMainPage_AllUsers_ListBox";
            AdminMainPage_AllUsers_ListBox.Size = new Size(484, 454);
            AdminMainPage_AllUsers_ListBox.TabIndex = 1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(463, 95);
            label1.Name = "label1";
            label1.Size = new Size(0, 15);
            label1.TabIndex = 0;
            // 
            // AdminMainPage_Label_1
            // 
            AdminMainPage_Label_1.AutoSize = true;
            AdminMainPage_Label_1.Location = new Point(17, 43);
            AdminMainPage_Label_1.Name = "AdminMainPage_Label_1";
            AdminMainPage_Label_1.Size = new Size(118, 15);
            AdminMainPage_Label_1.TabIndex = 4;
            AdminMainPage_Label_1.Text = "The Newest Version : ";
            // 
            // AdminMainPage_Label_2
            // 
            AdminMainPage_Label_2.AutoSize = true;
            AdminMainPage_Label_2.Location = new Point(51, 67);
            AdminMainPage_Label_2.Name = "AdminMainPage_Label_2";
            AdminMainPage_Label_2.Size = new Size(84, 15);
            AdminMainPage_Label_2.TabIndex = 4;
            AdminMainPage_Label_2.Text = "Overall Users : ";
            // 
            // AdminMainPage_Label_3
            // 
            AdminMainPage_Label_3.AutoSize = true;
            AdminMainPage_Label_3.Location = new Point(45, 95);
            AdminMainPage_Label_3.Name = "AdminMainPage_Label_3";
            AdminMainPage_Label_3.Size = new Size(90, 15);
            AdminMainPage_Label_3.TabIndex = 4;
            AdminMainPage_Label_3.Text = "Overall Agents :";
            // 
            // AdminMainPage_Label_OverallAgents
            // 
            AdminMainPage_Label_OverallAgents.AutoSize = true;
            AdminMainPage_Label_OverallAgents.Location = new Point(152, 95);
            AdminMainPage_Label_OverallAgents.Name = "AdminMainPage_Label_OverallAgents";
            AdminMainPage_Label_OverallAgents.Size = new Size(0, 15);
            AdminMainPage_Label_OverallAgents.TabIndex = 10;
            // 
            // AdminMainPage_Label_OverallUsers
            // 
            AdminMainPage_Label_OverallUsers.AutoSize = true;
            AdminMainPage_Label_OverallUsers.Location = new Point(152, 67);
            AdminMainPage_Label_OverallUsers.Name = "AdminMainPage_Label_OverallUsers";
            AdminMainPage_Label_OverallUsers.Size = new Size(0, 15);
            AdminMainPage_Label_OverallUsers.TabIndex = 9;
            // 
            // AdminMainPage_Label_NewestVersion
            // 
            AdminMainPage_Label_NewestVersion.AutoSize = true;
            AdminMainPage_Label_NewestVersion.Location = new Point(152, 43);
            AdminMainPage_Label_NewestVersion.Name = "AdminMainPage_Label_NewestVersion";
            AdminMainPage_Label_NewestVersion.Size = new Size(0, 15);
            AdminMainPage_Label_NewestVersion.TabIndex = 8;
            // 
            // AdminMainPage_Button_Refresh
            // 
            AdminMainPage_Button_Refresh.Location = new Point(214, 357);
            AdminMainPage_Button_Refresh.Margin = new Padding(3, 2, 3, 2);
            AdminMainPage_Button_Refresh.Name = "AdminMainPage_Button_Refresh";
            AdminMainPage_Button_Refresh.Size = new Size(82, 22);
            AdminMainPage_Button_Refresh.TabIndex = 20;
            AdminMainPage_Button_Refresh.Text = "Refresh";
            AdminMainPage_Button_Refresh.UseVisualStyleBackColor = true;
            AdminMainPage_Button_Refresh.Click += AdminMainPage_Button_Refresh_Click;
            // 
            // AdminMainPage_Button_AgentList
            // 
            AdminMainPage_Button_AgentList.Location = new Point(51, 128);
            AdminMainPage_Button_AgentList.Margin = new Padding(3, 2, 3, 2);
            AdminMainPage_Button_AgentList.Name = "AdminMainPage_Button_AgentList";
            AdminMainPage_Button_AgentList.Size = new Size(82, 22);
            AdminMainPage_Button_AgentList.TabIndex = 21;
            AdminMainPage_Button_AgentList.Text = "Agent List";
            AdminMainPage_Button_AgentList.UseVisualStyleBackColor = true;
            AdminMainPage_Button_AgentList.Click += AdminMainPage_Button_AgentList_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(AdminMainPage_GroupBox);
            Controls.Add(GroupBox_ManagerLogin);
            Controls.Add(SessionID_GroupBox);
            Name = "Form1";
            Text = "Form1";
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
        private ListBox listBox1;
        private Label BasicUserInfo_Label_1;
        private Label BasicUserInfo_Label_2;
        private Label BasicUserInfo_Label_3;
        private Label BasicUserInfo_Label_4;
        private RichTextBox richTextBox1;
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
        private Label label6;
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
    }
}

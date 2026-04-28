using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace Client
{
    partial class AgentDetailForm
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
            Detail_Panel_Sidebar = new Panel();
            Detail_Label_AgentTitle = new Label();
            Detail_Label_AgentSub = new Label();
            Detail_Panel_Div1 = new Panel();
            Detail_Label_Nav_Header = new Label();
            Detail_Button_Nav_Overview = new Button();
            Detail_Button_Nav_History = new Button();
            Detail_Button_Nav_Keylogs = new Button();
            Detail_Button_Nav_Screenshots = new Button();
            Detail_Button_Nav_Processes = new Button();
            Detail_Button_Nav_Rules = new Button();
            Detail_Button_Nav_Messages = new Button();
            Detail_Panel_Div2 = new Panel();
            Detail_Button_Refresh = new Button();
            Detail_Button_Back = new Button();
            Detail_Panel_Content = new Panel();
            Detail_GB_Overview = new GroupBox();
            Detail_Ov_Label_Header = new Label();
            Detail_Ov_Label_Subtitle = new Label();
            Detail_Ov_Panel_Div = new Panel();
            Detail_Ov_Label_ComputerName_Key = new Label();
            Detail_Ov_Label_ComputerName_Val = new Label();
            Detail_Ov_Label_Version_Key = new Label();
            Detail_Ov_Label_Version_Val = new Label();
            Detail_Ov_Label_AgentID_Key = new Label();
            Detail_Ov_Label_AgentID_Val = new Label();
            Detail_Ov_Label_Status_Key = new Label();
            Detail_Ov_Label_Status_Val = new Label();
            Detail_GB_History = new GroupBox();
            Detail_Hi_Label_Header = new Label();
            Detail_Hi_Label_Subtitle = new Label();
            Detail_Hi_Panel_FilterRow = new Panel();
            Detail_Hi_TextBox_Search = new TextBox();
            Detail_Hi_Button_Search = new Button();
            Detail_Hi_ListView = new ListView();
            Detail_Hi_Col_Title = new ColumnHeader();
            Detail_Hi_Col_URL = new ColumnHeader();
            Detail_Hi_Col_Time = new ColumnHeader();
            Detail_Hi_Col_Browser = new ColumnHeader();
            Detail_Hi_Label_Chart_Header = new Label();
            Detail_Hi_Panel_ChartScroll = new Panel();
            Detail_Hi_Chart = new Chart();
            Detail_GB_Keylogs = new GroupBox();
            Detail_Kl_Label_Header = new Label();
            Detail_Kl_Label_Subtitle = new Label();
            Detail_Kl_ListView = new ListView();
            Detail_Kl_Col_Window = new ColumnHeader();
            Detail_Kl_Col_Time = new ColumnHeader();
            Detail_Kl_Col_Preview = new ColumnHeader();
            Detail_Kl_RichText = new RichTextBox();
            Detail_GB_Screenshots = new GroupBox();
            Detail_Sc_Label_Header = new Label();
            Detail_Sc_Label_Subtitle = new Label();
            Detail_Sc_ListView = new ListView();
            Detail_Sc_Col_Time = new ColumnHeader();
            Detail_Sc_Col_Size = new ColumnHeader();
            Detail_Sc_PictureBox = new PictureBox();
            Detail_Sc_Label_Hint = new Label();
            Detail_Sc_Button_Save = new Button();
            Detail_GB_Processes = new GroupBox();
            Detail_Pr_Label_Header = new Label();
            Detail_Pr_Label_Subtitle = new Label();
            Detail_Pr_ListView = new ListView();
            Detail_Pr_Col_Name = new ColumnHeader();
            Detail_Pr_Col_PID = new ColumnHeader();
            Detail_Pr_Col_CPU = new ColumnHeader();
            Detail_Pr_Col_Mem = new ColumnHeader();
            Detail_Pr_Col_Time = new ColumnHeader();
            Detail_Pr_Label_Chart_Header = new Label();
            Detail_Panel_ChartScroll = new Panel();
            Detail_Pr_Chart = new Chart();
            Detail_GB_Rules = new GroupBox();
            Detail_Ru_Label_Header = new Label();
            Detail_Ru_Label_Subtitle = new Label();
            Detail_Ru_Button_Build = new Button();
            Detail_Ru_ListView = new ListView();
            Detail_Ru_Col_Name = new ColumnHeader();
            Detail_Ru_Col_Status = new ColumnHeader();
            Detail_Ru_Col_Added = new ColumnHeader();
            Detail_Ru_RichText = new RichTextBox();
            Detail_GB_Messages = new GroupBox();
            Detail_Ms_Label_Header = new Label();
            Detail_Ms_Label_Subtitle = new Label();
            Detail_Ms_ListView = new ListView();
            Detail_Ms_Col_ID = new ColumnHeader();
            Detail_Ms_Col_Condition = new ColumnHeader();
            Detail_Ms_Col_Time = new ColumnHeader();
            Detail_Ms_RichText = new RichTextBox();
            Detail_Ms_Button_Delete = new Button();
            Detail_Panel_Sidebar.SuspendLayout();
            Detail_Panel_Content.SuspendLayout();
            Detail_GB_Overview.SuspendLayout();
            Detail_GB_History.SuspendLayout();
            Detail_Hi_Panel_FilterRow.SuspendLayout();
            Detail_Hi_Panel_ChartScroll.SuspendLayout();
            ((ISupportInitialize)Detail_Hi_Chart).BeginInit();
            Detail_GB_Keylogs.SuspendLayout();
            Detail_GB_Screenshots.SuspendLayout();
            ((ISupportInitialize)Detail_Sc_PictureBox).BeginInit();
            Detail_GB_Processes.SuspendLayout();
            Detail_Panel_ChartScroll.SuspendLayout();
            ((ISupportInitialize)Detail_Pr_Chart).BeginInit();
            Detail_GB_Rules.SuspendLayout();
            Detail_GB_Messages.SuspendLayout();
            SuspendLayout();
            // 
            // Detail_Panel_Sidebar
            // 
            Detail_Panel_Sidebar.BackColor = Color.FromArgb(28, 28, 45);
            Detail_Panel_Sidebar.Controls.Add(Detail_Label_AgentTitle);
            Detail_Panel_Sidebar.Controls.Add(Detail_Label_AgentSub);
            Detail_Panel_Sidebar.Controls.Add(Detail_Panel_Div1);
            Detail_Panel_Sidebar.Controls.Add(Detail_Label_Nav_Header);
            Detail_Panel_Sidebar.Controls.Add(Detail_Button_Nav_Overview);
            Detail_Panel_Sidebar.Controls.Add(Detail_Button_Nav_History);
            Detail_Panel_Sidebar.Controls.Add(Detail_Button_Nav_Keylogs);
            Detail_Panel_Sidebar.Controls.Add(Detail_Button_Nav_Screenshots);
            Detail_Panel_Sidebar.Controls.Add(Detail_Button_Nav_Processes);
            Detail_Panel_Sidebar.Controls.Add(Detail_Button_Nav_Rules);
            Detail_Panel_Sidebar.Controls.Add(Detail_Button_Nav_Messages);
            Detail_Panel_Sidebar.Controls.Add(Detail_Panel_Div2);
            Detail_Panel_Sidebar.Controls.Add(Detail_Button_Refresh);
            Detail_Panel_Sidebar.Controls.Add(Detail_Button_Back);
            Detail_Panel_Sidebar.Dock = DockStyle.Left;
            Detail_Panel_Sidebar.Location = new Point(0, 0);
            Detail_Panel_Sidebar.Name = "Detail_Panel_Sidebar";
            Detail_Panel_Sidebar.Size = new Size(220, 800);
            Detail_Panel_Sidebar.TabIndex = 0;
            // 
            // Detail_Label_AgentTitle
            // 
            Detail_Label_AgentTitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            Detail_Label_AgentTitle.ForeColor = Color.FromArgb(226, 232, 240);
            Detail_Label_AgentTitle.Location = new Point(16, 24);
            Detail_Label_AgentTitle.Name = "Detail_Label_AgentTitle";
            Detail_Label_AgentTitle.Size = new Size(188, 22);
            Detail_Label_AgentTitle.TabIndex = 0;
            Detail_Label_AgentTitle.Text = "Agent";
            // 
            // Detail_Label_AgentSub
            // 
            Detail_Label_AgentSub.Font = new Font("Segoe UI", 8F);
            Detail_Label_AgentSub.ForeColor = Color.FromArgb(100, 116, 139);
            Detail_Label_AgentSub.Location = new Point(16, 48);
            Detail_Label_AgentSub.Name = "Detail_Label_AgentSub";
            Detail_Label_AgentSub.Size = new Size(188, 16);
            Detail_Label_AgentSub.TabIndex = 1;
            // 
            // Detail_Panel_Div1
            // 
            Detail_Panel_Div1.BackColor = Color.FromArgb(38, 38, 60);
            Detail_Panel_Div1.Location = new Point(16, 74);
            Detail_Panel_Div1.Name = "Detail_Panel_Div1";
            Detail_Panel_Div1.Size = new Size(188, 1);
            Detail_Panel_Div1.TabIndex = 2;
            // 
            // Detail_Label_Nav_Header
            // 
            Detail_Label_Nav_Header.AutoSize = true;
            Detail_Label_Nav_Header.Font = new Font("Segoe UI", 7.5F, FontStyle.Bold);
            Detail_Label_Nav_Header.ForeColor = Color.FromArgb(99, 102, 241);
            Detail_Label_Nav_Header.Location = new Point(16, 88);
            Detail_Label_Nav_Header.Name = "Detail_Label_Nav_Header";
            Detail_Label_Nav_Header.Size = new Size(53, 12);
            Detail_Label_Nav_Header.TabIndex = 3;
            Detail_Label_Nav_Header.Text = "SECTIONS";
            // 
            // Detail_Button_Nav_Overview
            // 
            Detail_Button_Nav_Overview.BackColor = Color.FromArgb(38, 38, 60);
            Detail_Button_Nav_Overview.Cursor = Cursors.Hand;
            Detail_Button_Nav_Overview.FlatAppearance.BorderColor = Color.FromArgb(55, 55, 85);
            Detail_Button_Nav_Overview.FlatStyle = FlatStyle.Flat;
            Detail_Button_Nav_Overview.Font = new Font("Segoe UI", 9F);
            Detail_Button_Nav_Overview.ForeColor = Color.FromArgb(226, 232, 240);
            Detail_Button_Nav_Overview.Location = new Point(16, 108);
            Detail_Button_Nav_Overview.Name = "Detail_Button_Nav_Overview";
            Detail_Button_Nav_Overview.Padding = new Padding(8, 0, 0, 0);
            Detail_Button_Nav_Overview.Size = new Size(188, 34);
            Detail_Button_Nav_Overview.TabIndex = 4;
            Detail_Button_Nav_Overview.Text = "Overview";
            Detail_Button_Nav_Overview.TextAlign = ContentAlignment.MiddleLeft;
            Detail_Button_Nav_Overview.UseVisualStyleBackColor = false;
            Detail_Button_Nav_Overview.Click += Detail_Button_Nav_Overview_Click;
            // 
            // Detail_Button_Nav_History
            // 
            Detail_Button_Nav_History.BackColor = Color.FromArgb(38, 38, 60);
            Detail_Button_Nav_History.Cursor = Cursors.Hand;
            Detail_Button_Nav_History.FlatAppearance.BorderColor = Color.FromArgb(55, 55, 85);
            Detail_Button_Nav_History.FlatStyle = FlatStyle.Flat;
            Detail_Button_Nav_History.Font = new Font("Segoe UI", 9F);
            Detail_Button_Nav_History.ForeColor = Color.FromArgb(226, 232, 240);
            Detail_Button_Nav_History.Location = new Point(16, 147);
            Detail_Button_Nav_History.Name = "Detail_Button_Nav_History";
            Detail_Button_Nav_History.Padding = new Padding(8, 0, 0, 0);
            Detail_Button_Nav_History.Size = new Size(188, 34);
            Detail_Button_Nav_History.TabIndex = 5;
            Detail_Button_Nav_History.Text = "Browser History";
            Detail_Button_Nav_History.TextAlign = ContentAlignment.MiddleLeft;
            Detail_Button_Nav_History.UseVisualStyleBackColor = false;
            Detail_Button_Nav_History.Click += Detail_Button_Nav_History_Click;
            // 
            // Detail_Button_Nav_Keylogs
            // 
            Detail_Button_Nav_Keylogs.BackColor = Color.FromArgb(38, 38, 60);
            Detail_Button_Nav_Keylogs.Cursor = Cursors.Hand;
            Detail_Button_Nav_Keylogs.FlatAppearance.BorderColor = Color.FromArgb(55, 55, 85);
            Detail_Button_Nav_Keylogs.FlatStyle = FlatStyle.Flat;
            Detail_Button_Nav_Keylogs.Font = new Font("Segoe UI", 9F);
            Detail_Button_Nav_Keylogs.ForeColor = Color.FromArgb(226, 232, 240);
            Detail_Button_Nav_Keylogs.Location = new Point(16, 186);
            Detail_Button_Nav_Keylogs.Name = "Detail_Button_Nav_Keylogs";
            Detail_Button_Nav_Keylogs.Padding = new Padding(8, 0, 0, 0);
            Detail_Button_Nav_Keylogs.Size = new Size(188, 34);
            Detail_Button_Nav_Keylogs.TabIndex = 6;
            Detail_Button_Nav_Keylogs.Text = "Keylogs";
            Detail_Button_Nav_Keylogs.TextAlign = ContentAlignment.MiddleLeft;
            Detail_Button_Nav_Keylogs.UseVisualStyleBackColor = false;
            Detail_Button_Nav_Keylogs.Click += Detail_Button_Nav_Keylogs_Click;
            // 
            // Detail_Button_Nav_Screenshots
            // 
            Detail_Button_Nav_Screenshots.BackColor = Color.FromArgb(38, 38, 60);
            Detail_Button_Nav_Screenshots.Cursor = Cursors.Hand;
            Detail_Button_Nav_Screenshots.FlatAppearance.BorderColor = Color.FromArgb(55, 55, 85);
            Detail_Button_Nav_Screenshots.FlatStyle = FlatStyle.Flat;
            Detail_Button_Nav_Screenshots.Font = new Font("Segoe UI", 9F);
            Detail_Button_Nav_Screenshots.ForeColor = Color.FromArgb(226, 232, 240);
            Detail_Button_Nav_Screenshots.Location = new Point(16, 225);
            Detail_Button_Nav_Screenshots.Name = "Detail_Button_Nav_Screenshots";
            Detail_Button_Nav_Screenshots.Padding = new Padding(8, 0, 0, 0);
            Detail_Button_Nav_Screenshots.Size = new Size(188, 34);
            Detail_Button_Nav_Screenshots.TabIndex = 7;
            Detail_Button_Nav_Screenshots.Text = "Screenshots";
            Detail_Button_Nav_Screenshots.TextAlign = ContentAlignment.MiddleLeft;
            Detail_Button_Nav_Screenshots.UseVisualStyleBackColor = false;
            Detail_Button_Nav_Screenshots.Click += Detail_Button_Nav_Screenshots_Click;
            // 
            // Detail_Button_Nav_Processes
            // 
            Detail_Button_Nav_Processes.BackColor = Color.FromArgb(38, 38, 60);
            Detail_Button_Nav_Processes.Cursor = Cursors.Hand;
            Detail_Button_Nav_Processes.FlatAppearance.BorderColor = Color.FromArgb(55, 55, 85);
            Detail_Button_Nav_Processes.FlatStyle = FlatStyle.Flat;
            Detail_Button_Nav_Processes.Font = new Font("Segoe UI", 9F);
            Detail_Button_Nav_Processes.ForeColor = Color.FromArgb(226, 232, 240);
            Detail_Button_Nav_Processes.Location = new Point(16, 264);
            Detail_Button_Nav_Processes.Name = "Detail_Button_Nav_Processes";
            Detail_Button_Nav_Processes.Padding = new Padding(8, 0, 0, 0);
            Detail_Button_Nav_Processes.Size = new Size(188, 34);
            Detail_Button_Nav_Processes.TabIndex = 8;
            Detail_Button_Nav_Processes.Text = "Processes";
            Detail_Button_Nav_Processes.TextAlign = ContentAlignment.MiddleLeft;
            Detail_Button_Nav_Processes.UseVisualStyleBackColor = false;
            Detail_Button_Nav_Processes.Click += Detail_Button_Nav_Processes_Click;
            // 
            // Detail_Button_Nav_Rules
            // 
            Detail_Button_Nav_Rules.BackColor = Color.FromArgb(38, 38, 60);
            Detail_Button_Nav_Rules.Cursor = Cursors.Hand;
            Detail_Button_Nav_Rules.FlatAppearance.BorderColor = Color.FromArgb(55, 55, 85);
            Detail_Button_Nav_Rules.FlatStyle = FlatStyle.Flat;
            Detail_Button_Nav_Rules.Font = new Font("Segoe UI", 9F);
            Detail_Button_Nav_Rules.ForeColor = Color.FromArgb(226, 232, 240);
            Detail_Button_Nav_Rules.Location = new Point(16, 303);
            Detail_Button_Nav_Rules.Name = "Detail_Button_Nav_Rules";
            Detail_Button_Nav_Rules.Padding = new Padding(8, 0, 0, 0);
            Detail_Button_Nav_Rules.Size = new Size(188, 34);
            Detail_Button_Nav_Rules.TabIndex = 9;
            Detail_Button_Nav_Rules.Text = "Rules";
            Detail_Button_Nav_Rules.TextAlign = ContentAlignment.MiddleLeft;
            Detail_Button_Nav_Rules.UseVisualStyleBackColor = false;
            Detail_Button_Nav_Rules.Click += Detail_Button_Nav_Rules_Click;
            // 
            // Detail_Button_Nav_Messages
            // 
            Detail_Button_Nav_Messages.BackColor = Color.FromArgb(38, 38, 60);
            Detail_Button_Nav_Messages.Cursor = Cursors.Hand;
            Detail_Button_Nav_Messages.FlatAppearance.BorderColor = Color.FromArgb(55, 55, 85);
            Detail_Button_Nav_Messages.FlatStyle = FlatStyle.Flat;
            Detail_Button_Nav_Messages.Font = new Font("Segoe UI", 9F);
            Detail_Button_Nav_Messages.ForeColor = Color.FromArgb(226, 232, 240);
            Detail_Button_Nav_Messages.Location = new Point(16, 342);
            Detail_Button_Nav_Messages.Name = "Detail_Button_Nav_Messages";
            Detail_Button_Nav_Messages.Padding = new Padding(8, 0, 0, 0);
            Detail_Button_Nav_Messages.Size = new Size(188, 34);
            Detail_Button_Nav_Messages.TabIndex = 10;
            Detail_Button_Nav_Messages.Text = "Messages";
            Detail_Button_Nav_Messages.TextAlign = ContentAlignment.MiddleLeft;
            Detail_Button_Nav_Messages.UseVisualStyleBackColor = false;
            Detail_Button_Nav_Messages.Click += Detail_Button_Nav_Messages_Click;
            // 
            // Detail_Panel_Div2
            // 
            Detail_Panel_Div2.BackColor = Color.FromArgb(38, 38, 60);
            Detail_Panel_Div2.Location = new Point(16, 385);
            Detail_Panel_Div2.Name = "Detail_Panel_Div2";
            Detail_Panel_Div2.Size = new Size(188, 1);
            Detail_Panel_Div2.TabIndex = 11;
            // 
            // Detail_Button_Refresh
            // 
            Detail_Button_Refresh.BackColor = Color.FromArgb(38, 38, 60);
            Detail_Button_Refresh.Cursor = Cursors.Hand;
            Detail_Button_Refresh.FlatAppearance.BorderColor = Color.FromArgb(55, 55, 85);
            Detail_Button_Refresh.FlatStyle = FlatStyle.Flat;
            Detail_Button_Refresh.Font = new Font("Segoe UI", 9.5F);
            Detail_Button_Refresh.ForeColor = Color.FromArgb(226, 232, 240);
            Detail_Button_Refresh.Location = new Point(16, 397);
            Detail_Button_Refresh.Name = "Detail_Button_Refresh";
            Detail_Button_Refresh.Size = new Size(188, 34);
            Detail_Button_Refresh.TabIndex = 12;
            Detail_Button_Refresh.Text = "Refresh";
            Detail_Button_Refresh.UseVisualStyleBackColor = false;
            Detail_Button_Refresh.Click += Detail_Button_Refresh_Click;
            // 
            // Detail_Button_Back
            // 
            Detail_Button_Back.BackColor = Color.FromArgb(239, 68, 68);
            Detail_Button_Back.Cursor = Cursors.Hand;
            Detail_Button_Back.Dock = DockStyle.Bottom;
            Detail_Button_Back.FlatAppearance.BorderColor = Color.FromArgb(239, 68, 68);
            Detail_Button_Back.FlatStyle = FlatStyle.Flat;
            Detail_Button_Back.Font = new Font("Segoe UI", 9.5F);
            Detail_Button_Back.ForeColor = Color.White;
            Detail_Button_Back.Location = new Point(0, 760);
            Detail_Button_Back.Name = "Detail_Button_Back";
            Detail_Button_Back.Size = new Size(220, 40);
            Detail_Button_Back.TabIndex = 13;
            Detail_Button_Back.Text = "← Back";
            Detail_Button_Back.UseVisualStyleBackColor = false;
            Detail_Button_Back.Click += Detail_Button_Back_Click;
            // 
            // Detail_Panel_Content
            // 
            Detail_Panel_Content.BackColor = Color.FromArgb(18, 18, 30);
            Detail_Panel_Content.Controls.Add(Detail_GB_Overview);
            Detail_Panel_Content.Controls.Add(Detail_GB_History);
            Detail_Panel_Content.Controls.Add(Detail_GB_Keylogs);
            Detail_Panel_Content.Controls.Add(Detail_GB_Screenshots);
            Detail_Panel_Content.Controls.Add(Detail_GB_Processes);
            Detail_Panel_Content.Controls.Add(Detail_GB_Rules);
            Detail_Panel_Content.Controls.Add(Detail_GB_Messages);
            Detail_Panel_Content.Dock = DockStyle.Fill;
            Detail_Panel_Content.Location = new Point(220, 0);
            Detail_Panel_Content.Name = "Detail_Panel_Content";
            Detail_Panel_Content.Size = new Size(1060, 800);
            Detail_Panel_Content.TabIndex = 1;
            // 
            // Detail_GB_Overview
            // 
            Detail_GB_Overview.BackColor = Color.FromArgb(18, 18, 30);
            Detail_GB_Overview.Controls.Add(Detail_Ov_Label_Header);
            Detail_GB_Overview.Controls.Add(Detail_Ov_Label_Subtitle);
            Detail_GB_Overview.Controls.Add(Detail_Ov_Panel_Div);
            Detail_GB_Overview.Controls.Add(Detail_Ov_Label_ComputerName_Key);
            Detail_GB_Overview.Controls.Add(Detail_Ov_Label_ComputerName_Val);
            Detail_GB_Overview.Controls.Add(Detail_Ov_Label_Version_Key);
            Detail_GB_Overview.Controls.Add(Detail_Ov_Label_Version_Val);
            Detail_GB_Overview.Controls.Add(Detail_Ov_Label_AgentID_Key);
            Detail_GB_Overview.Controls.Add(Detail_Ov_Label_AgentID_Val);
            Detail_GB_Overview.Controls.Add(Detail_Ov_Label_Status_Key);
            Detail_GB_Overview.Controls.Add(Detail_Ov_Label_Status_Val);
            Detail_GB_Overview.Dock = DockStyle.Fill;
            Detail_GB_Overview.ForeColor = Color.FromArgb(148, 163, 184);
            Detail_GB_Overview.Location = new Point(0, 0);
            Detail_GB_Overview.Name = "Detail_GB_Overview";
            Detail_GB_Overview.Size = new Size(1060, 800);
            Detail_GB_Overview.TabIndex = 0;
            Detail_GB_Overview.TabStop = false;
            // 
            // Detail_Ov_Label_Header
            // 
            Detail_Ov_Label_Header.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            Detail_Ov_Label_Header.ForeColor = Color.FromArgb(226, 232, 240);
            Detail_Ov_Label_Header.Location = new Point(24, 20);
            Detail_Ov_Label_Header.Name = "Detail_Ov_Label_Header";
            Detail_Ov_Label_Header.Size = new Size(900, 26);
            Detail_Ov_Label_Header.TabIndex = 0;
            Detail_Ov_Label_Header.Text = "Overview";
            // 
            // Detail_Ov_Label_Subtitle
            // 
            Detail_Ov_Label_Subtitle.Font = new Font("Segoe UI", 8.5F);
            Detail_Ov_Label_Subtitle.ForeColor = Color.FromArgb(100, 116, 139);
            Detail_Ov_Label_Subtitle.Location = new Point(24, 48);
            Detail_Ov_Label_Subtitle.Name = "Detail_Ov_Label_Subtitle";
            Detail_Ov_Label_Subtitle.Size = new Size(900, 16);
            Detail_Ov_Label_Subtitle.TabIndex = 1;
            Detail_Ov_Label_Subtitle.Text = "Agent identity and current status";
            // 
            // Detail_Ov_Panel_Div
            // 
            Detail_Ov_Panel_Div.BackColor = Color.FromArgb(38, 38, 60);
            Detail_Ov_Panel_Div.Location = new Point(24, 74);
            Detail_Ov_Panel_Div.Name = "Detail_Ov_Panel_Div";
            Detail_Ov_Panel_Div.Size = new Size(700, 1);
            Detail_Ov_Panel_Div.TabIndex = 2;
            // 
            // Detail_Ov_Label_ComputerName_Key
            // 
            Detail_Ov_Label_ComputerName_Key.AutoSize = true;
            Detail_Ov_Label_ComputerName_Key.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            Detail_Ov_Label_ComputerName_Key.ForeColor = Color.FromArgb(100, 116, 139);
            Detail_Ov_Label_ComputerName_Key.Location = new Point(24, 90);
            Detail_Ov_Label_ComputerName_Key.Name = "Detail_Ov_Label_ComputerName_Key";
            Detail_Ov_Label_ComputerName_Key.Size = new Size(99, 15);
            Detail_Ov_Label_ComputerName_Key.TabIndex = 3;
            Detail_Ov_Label_ComputerName_Key.Text = "Computer Name";
            // 
            // Detail_Ov_Label_ComputerName_Val
            // 
            Detail_Ov_Label_ComputerName_Val.Font = new Font("Segoe UI", 9.5F);
            Detail_Ov_Label_ComputerName_Val.ForeColor = Color.FromArgb(226, 232, 240);
            Detail_Ov_Label_ComputerName_Val.Location = new Point(200, 90);
            Detail_Ov_Label_ComputerName_Val.Name = "Detail_Ov_Label_ComputerName_Val";
            Detail_Ov_Label_ComputerName_Val.Size = new Size(500, 20);
            Detail_Ov_Label_ComputerName_Val.TabIndex = 4;
            // 
            // Detail_Ov_Label_Version_Key
            // 
            Detail_Ov_Label_Version_Key.AutoSize = true;
            Detail_Ov_Label_Version_Key.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            Detail_Ov_Label_Version_Key.ForeColor = Color.FromArgb(100, 116, 139);
            Detail_Ov_Label_Version_Key.Location = new Point(24, 116);
            Detail_Ov_Label_Version_Key.Name = "Detail_Ov_Label_Version_Key";
            Detail_Ov_Label_Version_Key.Size = new Size(85, 15);
            Detail_Ov_Label_Version_Key.TabIndex = 11;
            Detail_Ov_Label_Version_Key.Text = "Agent Version";
            // 
            // Detail_Ov_Label_Version_Val
            // 
            Detail_Ov_Label_Version_Val.Font = new Font("Segoe UI", 9.5F);
            Detail_Ov_Label_Version_Val.ForeColor = Color.FromArgb(226, 232, 240);
            Detail_Ov_Label_Version_Val.Location = new Point(200, 116);
            Detail_Ov_Label_Version_Val.Name = "Detail_Ov_Label_Version_Val";
            Detail_Ov_Label_Version_Val.Size = new Size(500, 20);
            Detail_Ov_Label_Version_Val.TabIndex = 12;
            // 
            // Detail_Ov_Label_AgentID_Key
            // 
            Detail_Ov_Label_AgentID_Key.AutoSize = true;
            Detail_Ov_Label_AgentID_Key.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            Detail_Ov_Label_AgentID_Key.ForeColor = Color.FromArgb(100, 116, 139);
            Detail_Ov_Label_AgentID_Key.Location = new Point(24, 146);
            Detail_Ov_Label_AgentID_Key.Name = "Detail_Ov_Label_AgentID_Key";
            Detail_Ov_Label_AgentID_Key.Size = new Size(57, 15);
            Detail_Ov_Label_AgentID_Key.TabIndex = 13;
            Detail_Ov_Label_AgentID_Key.Text = "Agent ID";
            // 
            // Detail_Ov_Label_AgentID_Val
            // 
            Detail_Ov_Label_AgentID_Val.Font = new Font("Segoe UI", 9.5F);
            Detail_Ov_Label_AgentID_Val.ForeColor = Color.FromArgb(226, 232, 240);
            Detail_Ov_Label_AgentID_Val.Location = new Point(200, 146);
            Detail_Ov_Label_AgentID_Val.Name = "Detail_Ov_Label_AgentID_Val";
            Detail_Ov_Label_AgentID_Val.Size = new Size(500, 20);
            Detail_Ov_Label_AgentID_Val.TabIndex = 14;
            // 
            // Detail_Ov_Label_Status_Key
            // 
            Detail_Ov_Label_Status_Key.AutoSize = true;
            Detail_Ov_Label_Status_Key.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            Detail_Ov_Label_Status_Key.ForeColor = Color.FromArgb(100, 116, 139);
            Detail_Ov_Label_Status_Key.Location = new Point(24, 176);
            Detail_Ov_Label_Status_Key.Name = "Detail_Ov_Label_Status_Key";
            Detail_Ov_Label_Status_Key.Size = new Size(42, 15);
            Detail_Ov_Label_Status_Key.TabIndex = 15;
            Detail_Ov_Label_Status_Key.Text = "Status";
            // 
            // Detail_Ov_Label_Status_Val
            // 
            Detail_Ov_Label_Status_Val.Font = new Font("Segoe UI", 9.5F);
            Detail_Ov_Label_Status_Val.ForeColor = Color.FromArgb(226, 232, 240);
            Detail_Ov_Label_Status_Val.Location = new Point(200, 176);
            Detail_Ov_Label_Status_Val.Name = "Detail_Ov_Label_Status_Val";
            Detail_Ov_Label_Status_Val.Size = new Size(500, 20);
            Detail_Ov_Label_Status_Val.TabIndex = 16;
            // 
            // Detail_GB_History
            // 
            Detail_GB_History.BackColor = Color.FromArgb(18, 18, 30);
            Detail_GB_History.Controls.Add(Detail_Hi_Label_Header);
            Detail_GB_History.Controls.Add(Detail_Hi_Label_Subtitle);
            Detail_GB_History.Controls.Add(Detail_Hi_Panel_FilterRow);
            Detail_GB_History.Controls.Add(Detail_Hi_ListView);
            Detail_GB_History.Controls.Add(Detail_Hi_Label_Chart_Header);
            Detail_GB_History.Controls.Add(Detail_Hi_Panel_ChartScroll);
            Detail_GB_History.Dock = DockStyle.Fill;
            Detail_GB_History.ForeColor = Color.FromArgb(148, 163, 184);
            Detail_GB_History.Location = new Point(0, 0);
            Detail_GB_History.Name = "Detail_GB_History";
            Detail_GB_History.Size = new Size(1060, 800);
            Detail_GB_History.TabIndex = 1;
            Detail_GB_History.TabStop = false;
            Detail_GB_History.Visible = false;
            // 
            // Detail_Hi_Label_Header
            // 
            Detail_Hi_Label_Header.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            Detail_Hi_Label_Header.ForeColor = Color.FromArgb(226, 232, 240);
            Detail_Hi_Label_Header.Location = new Point(24, 20);
            Detail_Hi_Label_Header.Name = "Detail_Hi_Label_Header";
            Detail_Hi_Label_Header.Size = new Size(900, 26);
            Detail_Hi_Label_Header.TabIndex = 0;
            Detail_Hi_Label_Header.Text = "Browser History";
            // 
            // Detail_Hi_Label_Subtitle
            // 
            Detail_Hi_Label_Subtitle.Font = new Font("Segoe UI", 8.5F);
            Detail_Hi_Label_Subtitle.ForeColor = Color.FromArgb(100, 116, 139);
            Detail_Hi_Label_Subtitle.Location = new Point(24, 48);
            Detail_Hi_Label_Subtitle.Name = "Detail_Hi_Label_Subtitle";
            Detail_Hi_Label_Subtitle.Size = new Size(900, 16);
            Detail_Hi_Label_Subtitle.TabIndex = 1;
            Detail_Hi_Label_Subtitle.Text = "All recorded browser visits";
            // 
            // Detail_Hi_Panel_FilterRow
            // 
            Detail_Hi_Panel_FilterRow.BackColor = Color.FromArgb(18, 18, 30);
            Detail_Hi_Panel_FilterRow.Controls.Add(Detail_Hi_TextBox_Search);
            Detail_Hi_Panel_FilterRow.Controls.Add(Detail_Hi_Button_Search);
            Detail_Hi_Panel_FilterRow.Location = new Point(24, 74);
            Detail_Hi_Panel_FilterRow.Name = "Detail_Hi_Panel_FilterRow";
            Detail_Hi_Panel_FilterRow.Size = new Size(600, 34);
            Detail_Hi_Panel_FilterRow.TabIndex = 2;
            // 
            // Detail_Hi_TextBox_Search
            // 
            Detail_Hi_TextBox_Search.BackColor = Color.FromArgb(38, 38, 60);
            Detail_Hi_TextBox_Search.BorderStyle = BorderStyle.FixedSingle;
            Detail_Hi_TextBox_Search.Font = new Font("Segoe UI", 9.5F);
            Detail_Hi_TextBox_Search.ForeColor = Color.FromArgb(226, 232, 240);
            Detail_Hi_TextBox_Search.Location = new Point(0, 5);
            Detail_Hi_TextBox_Search.Name = "Detail_Hi_TextBox_Search";
            Detail_Hi_TextBox_Search.PlaceholderText = "Filter by title or URL...";
            Detail_Hi_TextBox_Search.Size = new Size(280, 24);
            Detail_Hi_TextBox_Search.TabIndex = 0;
            // 
            // Detail_Hi_Button_Search
            // 
            Detail_Hi_Button_Search.BackColor = Color.FromArgb(99, 102, 241);
            Detail_Hi_Button_Search.Cursor = Cursors.Hand;
            Detail_Hi_Button_Search.FlatAppearance.BorderColor = Color.FromArgb(99, 102, 241);
            Detail_Hi_Button_Search.FlatStyle = FlatStyle.Flat;
            Detail_Hi_Button_Search.Font = new Font("Segoe UI", 9F);
            Detail_Hi_Button_Search.ForeColor = Color.White;
            Detail_Hi_Button_Search.Location = new Point(288, 4);
            Detail_Hi_Button_Search.Name = "Detail_Hi_Button_Search";
            Detail_Hi_Button_Search.Size = new Size(72, 26);
            Detail_Hi_Button_Search.TabIndex = 1;
            Detail_Hi_Button_Search.Text = "Search";
            Detail_Hi_Button_Search.UseVisualStyleBackColor = false;
            Detail_Hi_Button_Search.Click += Detail_Hi_Button_Search_Click;
            // 
            // Detail_Hi_ListView
            // 
            Detail_Hi_ListView.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            Detail_Hi_ListView.BackColor = Color.FromArgb(22, 22, 36);
            Detail_Hi_ListView.BorderStyle = BorderStyle.None;
            Detail_Hi_ListView.Columns.AddRange(new ColumnHeader[] { Detail_Hi_Col_Title, Detail_Hi_Col_URL, Detail_Hi_Col_Time, Detail_Hi_Col_Browser });
            Detail_Hi_ListView.Font = new Font("Segoe UI", 9.5F);
            Detail_Hi_ListView.ForeColor = Color.FromArgb(226, 232, 240);
            Detail_Hi_ListView.FullRowSelect = true;
            Detail_Hi_ListView.HeaderStyle = ColumnHeaderStyle.Nonclickable;
            Detail_Hi_ListView.Location = new Point(24, 116);
            Detail_Hi_ListView.Name = "Detail_Hi_ListView";
            Detail_Hi_ListView.Size = new Size(2460, 400);
            Detail_Hi_ListView.TabIndex = 3;
            Detail_Hi_ListView.UseCompatibleStateImageBehavior = false;
            Detail_Hi_ListView.View = View.Details;
            // 
            // Detail_Hi_Col_Title
            // 
            Detail_Hi_Col_Title.Text = "Title";
            Detail_Hi_Col_Title.Width = 320;
            // 
            // Detail_Hi_Col_URL
            // 
            Detail_Hi_Col_URL.Text = "URL";
            Detail_Hi_Col_URL.Width = 640;
            // 
            // Detail_Hi_Col_Time
            // 
            Detail_Hi_Col_Time.Text = "Time";
            Detail_Hi_Col_Time.Width = 200;
            // 
            // Detail_Hi_Col_Browser
            // 
            Detail_Hi_Col_Browser.Text = "Browser";
            Detail_Hi_Col_Browser.Width = 140;
            // 
            // Detail_Hi_Label_Chart_Header
            // 
            Detail_Hi_Label_Chart_Header.AutoSize = true;
            Detail_Hi_Label_Chart_Header.Font = new Font("Segoe UI", 7.5F, FontStyle.Bold);
            Detail_Hi_Label_Chart_Header.ForeColor = Color.FromArgb(99, 102, 241);
            Detail_Hi_Label_Chart_Header.Location = new Point(24, 528);
            Detail_Hi_Label_Chart_Header.Name = "Detail_Hi_Label_Chart_Header";
            Detail_Hi_Label_Chart_Header.Size = new Size(127, 12);
            Detail_Hi_Label_Chart_Header.TabIndex = 4;
            Detail_Hi_Label_Chart_Header.Text = "MOST VISITED DOMAINS";
            // 
            // Detail_Hi_Panel_ChartScroll
            // 
            Detail_Hi_Panel_ChartScroll.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            Detail_Hi_Panel_ChartScroll.AutoScroll = true;
            Detail_Hi_Panel_ChartScroll.BackColor = Color.FromArgb(22, 22, 36);
            Detail_Hi_Panel_ChartScroll.Controls.Add(Detail_Hi_Chart);
            Detail_Hi_Panel_ChartScroll.Location = new Point(24, 548);
            Detail_Hi_Panel_ChartScroll.Name = "Detail_Hi_Panel_ChartScroll";
            Detail_Hi_Panel_ChartScroll.Size = new Size(2460, 420);
            Detail_Hi_Panel_ChartScroll.TabIndex = 5;
            // 
            // Detail_Hi_Chart
            // 
            Detail_Hi_Chart.BackColor = Color.FromArgb(22, 22, 36);
            Detail_Hi_Chart.BorderlineColor = Color.Transparent;
            Detail_Hi_Chart.Location = new Point(0, 0);
            Detail_Hi_Chart.Name = "Detail_Hi_Chart";
            Detail_Hi_Chart.Size = new Size(1600, 400);
            Detail_Hi_Chart.TabIndex = 0;
            Detail_Hi_Chart.TabStop = false;
            // 
            // Detail_GB_Keylogs
            // 
            Detail_GB_Keylogs.BackColor = Color.FromArgb(18, 18, 30);
            Detail_GB_Keylogs.Controls.Add(Detail_Kl_Label_Header);
            Detail_GB_Keylogs.Controls.Add(Detail_Kl_Label_Subtitle);
            Detail_GB_Keylogs.Controls.Add(Detail_Kl_ListView);
            Detail_GB_Keylogs.Controls.Add(Detail_Kl_RichText);
            Detail_GB_Keylogs.Dock = DockStyle.Fill;
            Detail_GB_Keylogs.ForeColor = Color.FromArgb(148, 163, 184);
            Detail_GB_Keylogs.Location = new Point(0, 0);
            Detail_GB_Keylogs.Name = "Detail_GB_Keylogs";
            Detail_GB_Keylogs.Size = new Size(1060, 800);
            Detail_GB_Keylogs.TabIndex = 2;
            Detail_GB_Keylogs.TabStop = false;
            Detail_GB_Keylogs.Visible = false;
            // 
            // Detail_Kl_Label_Header
            // 
            Detail_Kl_Label_Header.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            Detail_Kl_Label_Header.ForeColor = Color.FromArgb(226, 232, 240);
            Detail_Kl_Label_Header.Location = new Point(24, 20);
            Detail_Kl_Label_Header.Name = "Detail_Kl_Label_Header";
            Detail_Kl_Label_Header.Size = new Size(900, 26);
            Detail_Kl_Label_Header.TabIndex = 0;
            Detail_Kl_Label_Header.Text = "Keylogs";
            // 
            // Detail_Kl_Label_Subtitle
            // 
            Detail_Kl_Label_Subtitle.Font = new Font("Segoe UI", 8.5F);
            Detail_Kl_Label_Subtitle.ForeColor = Color.FromArgb(100, 116, 139);
            Detail_Kl_Label_Subtitle.Location = new Point(24, 48);
            Detail_Kl_Label_Subtitle.Name = "Detail_Kl_Label_Subtitle";
            Detail_Kl_Label_Subtitle.Size = new Size(900, 16);
            Detail_Kl_Label_Subtitle.TabIndex = 1;
            Detail_Kl_Label_Subtitle.Text = "Recorded keystrokes by window — click a session to expand";
            // 
            // Detail_Kl_ListView
            // 
            Detail_Kl_ListView.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            Detail_Kl_ListView.BackColor = Color.FromArgb(22, 22, 36);
            Detail_Kl_ListView.BorderStyle = BorderStyle.None;
            Detail_Kl_ListView.Columns.AddRange(new ColumnHeader[] { Detail_Kl_Col_Window, Detail_Kl_Col_Time, Detail_Kl_Col_Preview });
            Detail_Kl_ListView.Font = new Font("Segoe UI", 9.5F);
            Detail_Kl_ListView.ForeColor = Color.FromArgb(226, 232, 240);
            Detail_Kl_ListView.FullRowSelect = true;
            Detail_Kl_ListView.HeaderStyle = ColumnHeaderStyle.Nonclickable;
            Detail_Kl_ListView.Location = new Point(24, 74);
            Detail_Kl_ListView.Name = "Detail_Kl_ListView";
            Detail_Kl_ListView.Size = new Size(2460, 340);
            Detail_Kl_ListView.TabIndex = 2;
            Detail_Kl_ListView.UseCompatibleStateImageBehavior = false;
            Detail_Kl_ListView.View = View.Details;
            Detail_Kl_ListView.SelectedIndexChanged += Detail_Kl_ListView_SelectedIndexChanged;
            // 
            // Detail_Kl_Col_Window
            // 
            Detail_Kl_Col_Window.Text = "Window / Application";
            Detail_Kl_Col_Window.Width = 460;
            // 
            // Detail_Kl_Col_Time
            // 
            Detail_Kl_Col_Time.Text = "Recorded At";
            Detail_Kl_Col_Time.Width = 240;
            // 
            // Detail_Kl_Col_Preview
            // 
            Detail_Kl_Col_Preview.Text = "Keystrokes (preview)";
            Detail_Kl_Col_Preview.Width = 700;
            // 
            // Detail_Kl_RichText
            // 
            Detail_Kl_RichText.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            Detail_Kl_RichText.BackColor = Color.FromArgb(38, 38, 60);
            Detail_Kl_RichText.BorderStyle = BorderStyle.FixedSingle;
            Detail_Kl_RichText.Font = new Font("Consolas", 9.5F);
            Detail_Kl_RichText.ForeColor = Color.FromArgb(226, 232, 240);
            Detail_Kl_RichText.Location = new Point(24, 424);
            Detail_Kl_RichText.Name = "Detail_Kl_RichText";
            Detail_Kl_RichText.ReadOnly = true;
            Detail_Kl_RichText.ScrollBars = RichTextBoxScrollBars.Vertical;
            Detail_Kl_RichText.Size = new Size(2460, 1100);
            Detail_Kl_RichText.TabIndex = 3;
            Detail_Kl_RichText.Text = "Select a session above to view full keystrokes...";
            // 
            // Detail_GB_Screenshots
            // 
            Detail_GB_Screenshots.BackColor = Color.FromArgb(18, 18, 30);
            Detail_GB_Screenshots.Controls.Add(Detail_Sc_Label_Header);
            Detail_GB_Screenshots.Controls.Add(Detail_Sc_Label_Subtitle);
            Detail_GB_Screenshots.Controls.Add(Detail_Sc_ListView);
            Detail_GB_Screenshots.Controls.Add(Detail_Sc_PictureBox);
            Detail_GB_Screenshots.Controls.Add(Detail_Sc_Label_Hint);
            Detail_GB_Screenshots.Controls.Add(Detail_Sc_Button_Save);
            Detail_GB_Screenshots.Dock = DockStyle.Fill;
            Detail_GB_Screenshots.ForeColor = Color.FromArgb(148, 163, 184);
            Detail_GB_Screenshots.Location = new Point(0, 0);
            Detail_GB_Screenshots.Name = "Detail_GB_Screenshots";
            Detail_GB_Screenshots.Size = new Size(1060, 800);
            Detail_GB_Screenshots.TabIndex = 3;
            Detail_GB_Screenshots.TabStop = false;
            Detail_GB_Screenshots.Visible = false;
            // 
            // Detail_Sc_Label_Header
            // 
            Detail_Sc_Label_Header.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            Detail_Sc_Label_Header.ForeColor = Color.FromArgb(226, 232, 240);
            Detail_Sc_Label_Header.Location = new Point(24, 20);
            Detail_Sc_Label_Header.Name = "Detail_Sc_Label_Header";
            Detail_Sc_Label_Header.Size = new Size(900, 26);
            Detail_Sc_Label_Header.TabIndex = 0;
            Detail_Sc_Label_Header.Text = "Screenshots";
            // 
            // Detail_Sc_Label_Subtitle
            // 
            Detail_Sc_Label_Subtitle.Font = new Font("Segoe UI", 8.5F);
            Detail_Sc_Label_Subtitle.ForeColor = Color.FromArgb(100, 116, 139);
            Detail_Sc_Label_Subtitle.Location = new Point(24, 48);
            Detail_Sc_Label_Subtitle.Name = "Detail_Sc_Label_Subtitle";
            Detail_Sc_Label_Subtitle.Size = new Size(900, 16);
            Detail_Sc_Label_Subtitle.TabIndex = 1;
            Detail_Sc_Label_Subtitle.Text = "Captured screenshots — click to preview";
            // 
            // Detail_Sc_ListView
            // 
            Detail_Sc_ListView.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            Detail_Sc_ListView.BackColor = Color.FromArgb(22, 22, 36);
            Detail_Sc_ListView.BorderStyle = BorderStyle.None;
            Detail_Sc_ListView.Columns.AddRange(new ColumnHeader[] { Detail_Sc_Col_Time, Detail_Sc_Col_Size });
            Detail_Sc_ListView.Font = new Font("Segoe UI", 9.5F);
            Detail_Sc_ListView.ForeColor = Color.FromArgb(226, 232, 240);
            Detail_Sc_ListView.FullRowSelect = true;
            Detail_Sc_ListView.HeaderStyle = ColumnHeaderStyle.Nonclickable;
            Detail_Sc_ListView.Location = new Point(24, 74);
            Detail_Sc_ListView.Name = "Detail_Sc_ListView";
            Detail_Sc_ListView.Size = new Size(420, 1520);
            Detail_Sc_ListView.TabIndex = 2;
            Detail_Sc_ListView.UseCompatibleStateImageBehavior = false;
            Detail_Sc_ListView.View = View.Details;
            Detail_Sc_ListView.SelectedIndexChanged += Detail_Sc_ListView_SelectedIndexChanged;
            // 
            // Detail_Sc_Col_Time
            // 
            Detail_Sc_Col_Time.Text = "Captured At";
            Detail_Sc_Col_Time.Width = 260;
            // 
            // Detail_Sc_Col_Size
            // 
            Detail_Sc_Col_Size.Text = "Size";
            Detail_Sc_Col_Size.Width = 120;
            // 
            // Detail_Sc_PictureBox
            // 
            Detail_Sc_PictureBox.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            Detail_Sc_PictureBox.BackColor = Color.FromArgb(28, 28, 45);
            Detail_Sc_PictureBox.BorderStyle = BorderStyle.FixedSingle;
            Detail_Sc_PictureBox.Location = new Point(456, 74);
            Detail_Sc_PictureBox.Name = "Detail_Sc_PictureBox";
            Detail_Sc_PictureBox.Size = new Size(2028, 1470);
            Detail_Sc_PictureBox.SizeMode = PictureBoxSizeMode.Zoom;
            Detail_Sc_PictureBox.TabIndex = 3;
            Detail_Sc_PictureBox.TabStop = false;
            // 
            // Detail_Sc_Label_Hint
            // 
            Detail_Sc_Label_Hint.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            Detail_Sc_Label_Hint.Font = new Font("Segoe UI", 9F);
            Detail_Sc_Label_Hint.ForeColor = Color.FromArgb(100, 116, 139);
            Detail_Sc_Label_Hint.Location = new Point(456, 1552);
            Detail_Sc_Label_Hint.Name = "Detail_Sc_Label_Hint";
            Detail_Sc_Label_Hint.Size = new Size(700, 18);
            Detail_Sc_Label_Hint.TabIndex = 4;
            Detail_Sc_Label_Hint.Text = "Select a screenshot from the list to preview";
            // 
            // Detail_Sc_Button_Save
            // 
            Detail_Sc_Button_Save.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            Detail_Sc_Button_Save.BackColor = Color.FromArgb(38, 38, 60);
            Detail_Sc_Button_Save.Cursor = Cursors.Hand;
            Detail_Sc_Button_Save.Enabled = false;
            Detail_Sc_Button_Save.FlatAppearance.BorderColor = Color.FromArgb(55, 55, 85);
            Detail_Sc_Button_Save.FlatStyle = FlatStyle.Flat;
            Detail_Sc_Button_Save.Font = new Font("Segoe UI", 9.5F);
            Detail_Sc_Button_Save.ForeColor = Color.FromArgb(226, 232, 240);
            Detail_Sc_Button_Save.Location = new Point(2348, 1548);
            Detail_Sc_Button_Save.Name = "Detail_Sc_Button_Save";
            Detail_Sc_Button_Save.Size = new Size(136, 32);
            Detail_Sc_Button_Save.TabIndex = 5;
            Detail_Sc_Button_Save.Text = "Save Image";
            Detail_Sc_Button_Save.UseVisualStyleBackColor = false;
            Detail_Sc_Button_Save.Click += Detail_Sc_Button_Save_Click;
            // 
            // Detail_GB_Processes
            // 
            Detail_GB_Processes.BackColor = Color.FromArgb(18, 18, 30);
            Detail_GB_Processes.Controls.Add(Detail_Pr_Label_Header);
            Detail_GB_Processes.Controls.Add(Detail_Pr_Label_Subtitle);
            Detail_GB_Processes.Controls.Add(Detail_Pr_ListView);
            Detail_GB_Processes.Controls.Add(Detail_Pr_Label_Chart_Header);
            Detail_GB_Processes.Controls.Add(Detail_Panel_ChartScroll);
            Detail_GB_Processes.Dock = DockStyle.Fill;
            Detail_GB_Processes.ForeColor = Color.FromArgb(148, 163, 184);
            Detail_GB_Processes.Location = new Point(0, 0);
            Detail_GB_Processes.Name = "Detail_GB_Processes";
            Detail_GB_Processes.Size = new Size(1060, 800);
            Detail_GB_Processes.TabIndex = 4;
            Detail_GB_Processes.TabStop = false;
            Detail_GB_Processes.Visible = false;
            // 
            // Detail_Pr_Label_Header
            // 
            Detail_Pr_Label_Header.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            Detail_Pr_Label_Header.ForeColor = Color.FromArgb(226, 232, 240);
            Detail_Pr_Label_Header.Location = new Point(24, 20);
            Detail_Pr_Label_Header.Name = "Detail_Pr_Label_Header";
            Detail_Pr_Label_Header.Size = new Size(900, 26);
            Detail_Pr_Label_Header.TabIndex = 0;
            Detail_Pr_Label_Header.Text = "Processes";
            // 
            // Detail_Pr_Label_Subtitle
            // 
            Detail_Pr_Label_Subtitle.Font = new Font("Segoe UI", 8.5F);
            Detail_Pr_Label_Subtitle.ForeColor = Color.FromArgb(100, 116, 139);
            Detail_Pr_Label_Subtitle.Location = new Point(24, 48);
            Detail_Pr_Label_Subtitle.Name = "Detail_Pr_Label_Subtitle";
            Detail_Pr_Label_Subtitle.Size = new Size(900, 16);
            Detail_Pr_Label_Subtitle.TabIndex = 1;
            Detail_Pr_Label_Subtitle.Text = "Running processes with CPU time — chart shows top non-system processes";
            // 
            // Detail_Pr_ListView
            // 
            Detail_Pr_ListView.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            Detail_Pr_ListView.BackColor = Color.FromArgb(22, 22, 36);
            Detail_Pr_ListView.BorderStyle = BorderStyle.None;
            Detail_Pr_ListView.Columns.AddRange(new ColumnHeader[] { Detail_Pr_Col_Name, Detail_Pr_Col_PID, Detail_Pr_Col_CPU, Detail_Pr_Col_Mem, Detail_Pr_Col_Time });
            Detail_Pr_ListView.Font = new Font("Segoe UI", 9.5F);
            Detail_Pr_ListView.ForeColor = Color.FromArgb(226, 232, 240);
            Detail_Pr_ListView.FullRowSelect = true;
            Detail_Pr_ListView.HeaderStyle = ColumnHeaderStyle.Nonclickable;
            Detail_Pr_ListView.Location = new Point(24, 74);
            Detail_Pr_ListView.Name = "Detail_Pr_ListView";
            Detail_Pr_ListView.Size = new Size(2460, 300);
            Detail_Pr_ListView.TabIndex = 2;
            Detail_Pr_ListView.UseCompatibleStateImageBehavior = false;
            Detail_Pr_ListView.View = View.Details;
            // 
            // Detail_Pr_Col_Name
            // 
            Detail_Pr_Col_Name.Text = "Process Name";
            Detail_Pr_Col_Name.Width = 300;
            // 
            // Detail_Pr_Col_PID
            // 
            Detail_Pr_Col_PID.Text = "PID";
            Detail_Pr_Col_PID.Width = 90;
            // 
            // Detail_Pr_Col_CPU
            // 
            Detail_Pr_Col_CPU.Text = "CPU %";
            Detail_Pr_Col_CPU.Width = 110;
            // 
            // Detail_Pr_Col_Mem
            // 
            Detail_Pr_Col_Mem.Text = "Memory (MB)";
            Detail_Pr_Col_Mem.Width = 140;
            // 
            // Detail_Pr_Col_Time
            // 
            Detail_Pr_Col_Time.Text = "CPU Time";
            Detail_Pr_Col_Time.Width = 180;
            // 
            // Detail_Pr_Label_Chart_Header
            // 
            Detail_Pr_Label_Chart_Header.AutoSize = true;
            Detail_Pr_Label_Chart_Header.Font = new Font("Segoe UI", 7.5F, FontStyle.Bold);
            Detail_Pr_Label_Chart_Header.ForeColor = Color.FromArgb(99, 102, 241);
            Detail_Pr_Label_Chart_Header.Location = new Point(24, 386);
            Detail_Pr_Label_Chart_Header.Name = "Detail_Pr_Label_Chart_Header";
            Detail_Pr_Label_Chart_Header.Size = new Size(217, 12);
            Detail_Pr_Label_Chart_Header.TabIndex = 3;
            Detail_Pr_Label_Chart_Header.Text = "TOP NON-SYSTEM PROCESSES BY CPU TIME";
            // 
            // Detail_Panel_ChartScroll
            // 
            Detail_Panel_ChartScroll.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            Detail_Panel_ChartScroll.AutoScroll = true;
            Detail_Panel_ChartScroll.BackColor = Color.FromArgb(22, 22, 36);
            Detail_Panel_ChartScroll.Controls.Add(Detail_Pr_Chart);
            Detail_Panel_ChartScroll.Location = new Point(24, 406);
            Detail_Panel_ChartScroll.Name = "Detail_Panel_ChartScroll";
            Detail_Panel_ChartScroll.Size = new Size(2460, 420);
            Detail_Panel_ChartScroll.TabIndex = 3;
            // 
            // Detail_Pr_Chart
            // 
            Detail_Pr_Chart.BackColor = Color.FromArgb(22, 22, 36);
            Detail_Pr_Chart.BorderlineColor = Color.FromArgb(38, 38, 60);
            Detail_Pr_Chart.Location = new Point(0, 0);
            Detail_Pr_Chart.Name = "Detail_Pr_Chart";
            Detail_Pr_Chart.Size = new Size(1600, 400);
            Detail_Pr_Chart.TabIndex = 4;
            Detail_Pr_Chart.TabStop = false;
            // 
            // Detail_GB_Rules
            // 
            Detail_GB_Rules.BackColor = Color.FromArgb(18, 18, 30);
            Detail_GB_Rules.Controls.Add(Detail_Ru_Label_Header);
            Detail_GB_Rules.Controls.Add(Detail_Ru_Label_Subtitle);
            Detail_GB_Rules.Controls.Add(Detail_Ru_Button_Build);
            Detail_GB_Rules.Controls.Add(Detail_Ru_ListView);
            Detail_GB_Rules.Controls.Add(Detail_Ru_RichText);
            Detail_GB_Rules.Dock = DockStyle.Fill;
            Detail_GB_Rules.ForeColor = Color.FromArgb(148, 163, 184);
            Detail_GB_Rules.Location = new Point(0, 0);
            Detail_GB_Rules.Name = "Detail_GB_Rules";
            Detail_GB_Rules.Size = new Size(1060, 800);
            Detail_GB_Rules.TabIndex = 5;
            Detail_GB_Rules.TabStop = false;
            Detail_GB_Rules.Visible = false;
            // 
            // Detail_Ru_Label_Header
            // 
            Detail_Ru_Label_Header.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            Detail_Ru_Label_Header.ForeColor = Color.FromArgb(226, 232, 240);
            Detail_Ru_Label_Header.Location = new Point(24, 20);
            Detail_Ru_Label_Header.Name = "Detail_Ru_Label_Header";
            Detail_Ru_Label_Header.Size = new Size(900, 26);
            Detail_Ru_Label_Header.TabIndex = 0;
            Detail_Ru_Label_Header.Text = "Rules";
            // 
            // Detail_Ru_Label_Subtitle
            // 
            Detail_Ru_Label_Subtitle.Font = new Font("Segoe UI", 8.5F);
            Detail_Ru_Label_Subtitle.ForeColor = Color.FromArgb(100, 116, 139);
            Detail_Ru_Label_Subtitle.Location = new Point(370, 56);
            Detail_Ru_Label_Subtitle.Name = "Detail_Ru_Label_Subtitle";
            Detail_Ru_Label_Subtitle.Size = new Size(700, 16);
            Detail_Ru_Label_Subtitle.TabIndex = 1;
            Detail_Ru_Label_Subtitle.Text = "Rules assigned to this agent — click a rule to view its content";
            // 
            // Detail_Ru_Button_Build
            // 
            Detail_Ru_Button_Build.BackColor = Color.FromArgb(99, 102, 241);
            Detail_Ru_Button_Build.Cursor = Cursors.Hand;
            Detail_Ru_Button_Build.FlatAppearance.BorderColor = Color.FromArgb(99, 102, 241);
            Detail_Ru_Button_Build.FlatStyle = FlatStyle.Flat;
            Detail_Ru_Button_Build.Font = new Font("Segoe UI", 9.5F);
            Detail_Ru_Button_Build.ForeColor = Color.White;
            Detail_Ru_Button_Build.Location = new Point(24, 48);
            Detail_Ru_Button_Build.Name = "Detail_Ru_Button_Build";
            Detail_Ru_Button_Build.Size = new Size(160, 32);
            Detail_Ru_Button_Build.TabIndex = 1;
            Detail_Ru_Button_Build.Text = "⚙ Build Rule";
            Detail_Ru_Button_Build.UseVisualStyleBackColor = false;
            Detail_Ru_Button_Build.Click += Detail_Ru_Button_Build_Click;
            // 
            // Detail_Ru_ListView
            // 
            Detail_Ru_ListView.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            Detail_Ru_ListView.BackColor = Color.FromArgb(22, 22, 36);
            Detail_Ru_ListView.BorderStyle = BorderStyle.None;
            Detail_Ru_ListView.Columns.AddRange(new ColumnHeader[] { Detail_Ru_Col_Name, Detail_Ru_Col_Status, Detail_Ru_Col_Added });
            Detail_Ru_ListView.Font = new Font("Segoe UI", 9.5F);
            Detail_Ru_ListView.ForeColor = Color.FromArgb(226, 232, 240);
            Detail_Ru_ListView.FullRowSelect = true;
            Detail_Ru_ListView.HeaderStyle = ColumnHeaderStyle.Nonclickable;
            Detail_Ru_ListView.Location = new Point(24, 90);
            Detail_Ru_ListView.Name = "Detail_Ru_ListView";
            Detail_Ru_ListView.Size = new Size(2460, 280);
            Detail_Ru_ListView.TabIndex = 2;
            Detail_Ru_ListView.UseCompatibleStateImageBehavior = false;
            Detail_Ru_ListView.View = View.Details;
            Detail_Ru_ListView.SelectedIndexChanged += Detail_Ru_ListView_SelectedIndexChanged;
            // 
            // Detail_Ru_Col_Name
            // 
            Detail_Ru_Col_Name.Text = "Rule Name";
            Detail_Ru_Col_Name.Width = 400;
            // 
            // Detail_Ru_Col_Status
            // 
            Detail_Ru_Col_Status.Text = "Status";
            Detail_Ru_Col_Status.Width = 160;
            // 
            // Detail_Ru_Col_Added
            // 
            Detail_Ru_Col_Added.Text = "Added";
            Detail_Ru_Col_Added.Width = 220;
            // 
            // Detail_Ru_RichText
            // 
            Detail_Ru_RichText.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            Detail_Ru_RichText.BackColor = Color.FromArgb(38, 38, 60);
            Detail_Ru_RichText.BorderStyle = BorderStyle.FixedSingle;
            Detail_Ru_RichText.Font = new Font("Consolas", 9.5F);
            Detail_Ru_RichText.ForeColor = Color.FromArgb(226, 232, 240);
            Detail_Ru_RichText.Location = new Point(24, 380);
            Detail_Ru_RichText.Name = "Detail_Ru_RichText";
            Detail_Ru_RichText.ReadOnly = true;
            Detail_Ru_RichText.ScrollBars = RichTextBoxScrollBars.Vertical;
            Detail_Ru_RichText.Size = new Size(2460, 1220);
            Detail_Ru_RichText.TabIndex = 3;
            Detail_Ru_RichText.Text = "Select a rule above to view its content...";
            // 
            // Detail_GB_Messages
            // 
            Detail_GB_Messages.BackColor = Color.FromArgb(18, 18, 30);
            Detail_GB_Messages.Controls.Add(Detail_Ms_Label_Header);
            Detail_GB_Messages.Controls.Add(Detail_Ms_Label_Subtitle);
            Detail_GB_Messages.Controls.Add(Detail_Ms_ListView);
            Detail_GB_Messages.Controls.Add(Detail_Ms_RichText);
            Detail_GB_Messages.Controls.Add(Detail_Ms_Button_Delete);
            Detail_GB_Messages.Dock = DockStyle.Fill;
            Detail_GB_Messages.ForeColor = Color.FromArgb(148, 163, 184);
            Detail_GB_Messages.Location = new Point(0, 0);
            Detail_GB_Messages.Name = "Detail_GB_Messages";
            Detail_GB_Messages.Size = new Size(1060, 800);
            Detail_GB_Messages.TabIndex = 6;
            Detail_GB_Messages.TabStop = false;
            Detail_GB_Messages.Visible = false;
            // 
            // Detail_Ms_Label_Header
            // 
            Detail_Ms_Label_Header.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            Detail_Ms_Label_Header.ForeColor = Color.FromArgb(226, 232, 240);
            Detail_Ms_Label_Header.Location = new Point(24, 20);
            Detail_Ms_Label_Header.Name = "Detail_Ms_Label_Header";
            Detail_Ms_Label_Header.Size = new Size(900, 26);
            Detail_Ms_Label_Header.TabIndex = 0;
            Detail_Ms_Label_Header.Text = "Messages";
            // 
            // Detail_Ms_Label_Subtitle
            // 
            Detail_Ms_Label_Subtitle.Font = new Font("Segoe UI", 8.5F);
            Detail_Ms_Label_Subtitle.ForeColor = Color.FromArgb(100, 116, 139);
            Detail_Ms_Label_Subtitle.Location = new Point(24, 48);
            Detail_Ms_Label_Subtitle.Name = "Detail_Ms_Label_Subtitle";
            Detail_Ms_Label_Subtitle.Size = new Size(900, 16);
            Detail_Ms_Label_Subtitle.TabIndex = 1;
            Detail_Ms_Label_Subtitle.Text = "Messages sent from this agent to the server — click to view full content";
            // 
            // Detail_Ms_ListView
            // 
            Detail_Ms_ListView.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            Detail_Ms_ListView.BackColor = Color.FromArgb(22, 22, 36);
            Detail_Ms_ListView.BorderStyle = BorderStyle.None;
            Detail_Ms_ListView.Columns.AddRange(new ColumnHeader[] { Detail_Ms_Col_ID, Detail_Ms_Col_Condition, Detail_Ms_Col_Time });
            Detail_Ms_ListView.Font = new Font("Segoe UI", 9.5F);
            Detail_Ms_ListView.ForeColor = Color.FromArgb(226, 232, 240);
            Detail_Ms_ListView.FullRowSelect = true;
            Detail_Ms_ListView.HeaderStyle = ColumnHeaderStyle.Nonclickable;
            Detail_Ms_ListView.Location = new Point(24, 74);
            Detail_Ms_ListView.Name = "Detail_Ms_ListView";
            Detail_Ms_ListView.Size = new Size(2460, 320);
            Detail_Ms_ListView.TabIndex = 2;
            Detail_Ms_ListView.UseCompatibleStateImageBehavior = false;
            Detail_Ms_ListView.View = View.Details;
            Detail_Ms_ListView.SelectedIndexChanged += Detail_Ms_ListView_SelectedIndexChanged;
            // 
            // Detail_Ms_Col_ID
            // 
            Detail_Ms_Col_ID.Text = "ID";
            Detail_Ms_Col_ID.Width = 100;
            // 
            // Detail_Ms_Col_Condition
            // 
            Detail_Ms_Col_Condition.Text = "Condition";
            Detail_Ms_Col_Condition.Width = 260;
            // 
            // Detail_Ms_Col_Time
            // 
            Detail_Ms_Col_Time.Text = "Received";
            Detail_Ms_Col_Time.Width = 220;
            // 
            // Detail_Ms_RichText
            // 
            Detail_Ms_RichText.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            Detail_Ms_RichText.BackColor = Color.FromArgb(38, 38, 60);
            Detail_Ms_RichText.BorderStyle = BorderStyle.FixedSingle;
            Detail_Ms_RichText.Font = new Font("Consolas", 9.5F);
            Detail_Ms_RichText.ForeColor = Color.FromArgb(226, 232, 240);
            Detail_Ms_RichText.Location = new Point(24, 404);
            Detail_Ms_RichText.Name = "Detail_Ms_RichText";
            Detail_Ms_RichText.ReadOnly = true;
            Detail_Ms_RichText.ScrollBars = RichTextBoxScrollBars.Vertical;
            Detail_Ms_RichText.Size = new Size(2460, 1120);
            Detail_Ms_RichText.TabIndex = 3;
            Detail_Ms_RichText.Text = "Select a message above to view its content...";
            // 
            // Detail_Ms_Button_Delete
            // 
            Detail_Ms_Button_Delete.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            Detail_Ms_Button_Delete.BackColor = Color.FromArgb(239, 68, 68);
            Detail_Ms_Button_Delete.Cursor = Cursors.Hand;
            Detail_Ms_Button_Delete.Enabled = false;
            Detail_Ms_Button_Delete.FlatAppearance.BorderColor = Color.FromArgb(239, 68, 68);
            Detail_Ms_Button_Delete.FlatStyle = FlatStyle.Flat;
            Detail_Ms_Button_Delete.Font = new Font("Segoe UI", 9.5F);
            Detail_Ms_Button_Delete.ForeColor = Color.White;
            Detail_Ms_Button_Delete.Location = new Point(2348, 1536);
            Detail_Ms_Button_Delete.Name = "Detail_Ms_Button_Delete";
            Detail_Ms_Button_Delete.Size = new Size(136, 32);
            Detail_Ms_Button_Delete.TabIndex = 4;
            Detail_Ms_Button_Delete.Text = "Delete";
            Detail_Ms_Button_Delete.UseVisualStyleBackColor = false;
            Detail_Ms_Button_Delete.Click += Detail_Ms_Button_Delete_Click;
            // 
            // AgentDetailForm
            // 
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(18, 18, 30);
            ClientSize = new Size(1280, 800);
            Controls.Add(Detail_Panel_Content);
            Controls.Add(Detail_Panel_Sidebar);
            Font = new Font("Segoe UI", 9.5F);
            MinimumSize = new Size(1000, 600);
            Name = "AgentDetailForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "LittleBrother — Agent Detail";
            WindowState = FormWindowState.Maximized;
            Detail_Panel_Sidebar.ResumeLayout(false);
            Detail_Panel_Sidebar.PerformLayout();
            Detail_Panel_Content.ResumeLayout(false);
            Detail_GB_Overview.ResumeLayout(false);
            Detail_GB_Overview.PerformLayout();
            Detail_GB_History.ResumeLayout(false);
            Detail_GB_History.PerformLayout();
            Detail_Hi_Panel_FilterRow.ResumeLayout(false);
            Detail_Hi_Panel_FilterRow.PerformLayout();
            Detail_Hi_Panel_ChartScroll.ResumeLayout(false);
            ((ISupportInitialize)Detail_Hi_Chart).EndInit();
            Detail_GB_Keylogs.ResumeLayout(false);
            Detail_GB_Screenshots.ResumeLayout(false);
            ((ISupportInitialize)Detail_Sc_PictureBox).EndInit();
            Detail_GB_Processes.ResumeLayout(false);
            Detail_GB_Processes.PerformLayout();
            Detail_Panel_ChartScroll.ResumeLayout(false);
            ((ISupportInitialize)Detail_Pr_Chart).EndInit();
            Detail_GB_Rules.ResumeLayout(false);
            Detail_GB_Messages.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        // Sidebar
        private Panel Detail_Panel_Sidebar;
        private Label Detail_Label_AgentTitle, Detail_Label_AgentSub;
        private Panel Detail_Panel_Div1, Detail_Panel_Div2;
        private Label Detail_Label_Nav_Header;
        private Button Detail_Button_Nav_Overview, Detail_Button_Nav_History;
        private Button Detail_Button_Nav_Keylogs, Detail_Button_Nav_Screenshots;
        private Button Detail_Button_Nav_Processes, Detail_Button_Nav_Rules;
        private Button Detail_Button_Nav_Messages;
        private Button Detail_Button_Refresh, Detail_Button_Back;
        // Content host
        private Panel Detail_Panel_Content;
        // Overview
        private GroupBox Detail_GB_Overview;
        private Label Detail_Ov_Label_Header, Detail_Ov_Label_Subtitle;
        private Panel Detail_Ov_Panel_Div;
        private Label Detail_Ov_Label_ComputerName_Key, Detail_Ov_Label_ComputerName_Val;
        private Label Detail_Ov_Label_Version_Key, Detail_Ov_Label_Version_Val;
        private Label Detail_Ov_Label_AgentID_Key, Detail_Ov_Label_AgentID_Val;
        private Label Detail_Ov_Label_Status_Key, Detail_Ov_Label_Status_Val;
        // History
        private GroupBox Detail_GB_History;
        private Label Detail_Hi_Label_Header, Detail_Hi_Label_Subtitle;
        private Panel Detail_Hi_Panel_FilterRow;
        private TextBox Detail_Hi_TextBox_Search;
        private Button Detail_Hi_Button_Search;
        private ListView Detail_Hi_ListView;
        private Panel Detail_Hi_Panel_ChartScroll;
        private Chart Detail_Hi_Chart;
        private Label Detail_Hi_Label_Chart_Header;
        private ColumnHeader Detail_Hi_Col_Title, Detail_Hi_Col_URL, Detail_Hi_Col_Time, Detail_Hi_Col_Browser;
        // Keylogs
        private GroupBox Detail_GB_Keylogs;
        private Label Detail_Kl_Label_Header, Detail_Kl_Label_Subtitle;
        private ListView Detail_Kl_ListView;
        private ColumnHeader Detail_Kl_Col_Window, Detail_Kl_Col_Time, Detail_Kl_Col_Preview;
        private RichTextBox Detail_Kl_RichText;
        // Screenshots
        private GroupBox Detail_GB_Screenshots;
        private Label Detail_Sc_Label_Header, Detail_Sc_Label_Subtitle;
        private ListView Detail_Sc_ListView;
        private ColumnHeader Detail_Sc_Col_Time, Detail_Sc_Col_Size;
        private PictureBox Detail_Sc_PictureBox;
        private Label Detail_Sc_Label_Hint;
        private Button Detail_Sc_Button_Save;
        // Processes
        private GroupBox Detail_GB_Processes;
        private Label Detail_Pr_Label_Header, Detail_Pr_Label_Subtitle;
        private ListView Detail_Pr_ListView;
        private ColumnHeader Detail_Pr_Col_Name, Detail_Pr_Col_PID, Detail_Pr_Col_CPU, Detail_Pr_Col_Mem, Detail_Pr_Col_Time;
        private Label Detail_Pr_Label_Chart_Header;
        private Panel Detail_Panel_ChartScroll;
        private Chart Detail_Pr_Chart;
        // Rules
        private GroupBox Detail_GB_Rules;
        private Label Detail_Ru_Label_Header, Detail_Ru_Label_Subtitle;
        private ListView Detail_Ru_ListView;
        private ColumnHeader Detail_Ru_Col_Name, Detail_Ru_Col_Status, Detail_Ru_Col_Added;
        private Button Detail_Ru_Button_Build;
        private RichTextBox Detail_Ru_RichText;
        // Messages
        private GroupBox Detail_GB_Messages;
        private Label Detail_Ms_Label_Header, Detail_Ms_Label_Subtitle;
        private ListView Detail_Ms_ListView;
        private ColumnHeader Detail_Ms_Col_ID, Detail_Ms_Col_Condition, Detail_Ms_Col_Time;
        private RichTextBox Detail_Ms_RichText;
        private Button Detail_Ms_Button_Delete;
    }
}
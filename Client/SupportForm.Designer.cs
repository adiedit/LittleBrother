using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace Client
{
    partial class SupportForm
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
            Support_Label_Title = new Label();
            Support_Label_Subtitle = new Label();
            Support_Panel_Divider = new Panel();
            Support_Label_Description_Header = new Label();
            Support_RichText_Message = new RichTextBox();
            Support_Label_Agents_Header = new Label();
            Support_Label_Agents_Sub = new Label();
            Support_Panel_AgentList = new Panel();
            Support_Button_SelectAll = new Button();
            Support_Button_ClearAll = new Button();
            Support_Button_Submit = new Button();
            Support_Button_Cancel = new Button();
            Support_Label_Status = new Label();
            SuspendLayout();
            // 
            // Support_Label_Title
            // 
            Support_Label_Title.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            Support_Label_Title.ForeColor = Color.FromArgb(226, 232, 240);
            Support_Label_Title.Location = new Point(24, 20);
            Support_Label_Title.Name = "Support_Label_Title";
            Support_Label_Title.Size = new Size(852, 24);
            Support_Label_Title.TabIndex = 0;
            Support_Label_Title.Text = "Request Support";
            // 
            // Support_Label_Subtitle
            // 
            Support_Label_Subtitle.Font = new Font("Segoe UI", 8.5F);
            Support_Label_Subtitle.ForeColor = Color.FromArgb(100, 116, 139);
            Support_Label_Subtitle.Location = new Point(24, 46);
            Support_Label_Subtitle.Name = "Support_Label_Subtitle";
            Support_Label_Subtitle.Size = new Size(852, 16);
            Support_Label_Subtitle.TabIndex = 1;
            Support_Label_Subtitle.Text = "Describe your problem and tag the affected agents";
            // 
            // Support_Panel_Divider
            // 
            Support_Panel_Divider.BackColor = Color.FromArgb(38, 38, 60);
            Support_Panel_Divider.Location = new Point(24, 72);
            Support_Panel_Divider.Name = "Support_Panel_Divider";
            Support_Panel_Divider.Size = new Size(852, 1);
            Support_Panel_Divider.TabIndex = 2;
            // 
            // Support_Label_Description_Header
            // 
            Support_Label_Description_Header.AutoSize = true;
            Support_Label_Description_Header.Font = new Font("Segoe UI", 7.5F, FontStyle.Bold);
            Support_Label_Description_Header.ForeColor = Color.FromArgb(99, 102, 241);
            Support_Label_Description_Header.Location = new Point(24, 86);
            Support_Label_Description_Header.Name = "Support_Label_Description_Header";
            Support_Label_Description_Header.Size = new Size(120, 12);
            Support_Label_Description_Header.TabIndex = 3;
            Support_Label_Description_Header.Text = "PROBLEM DESCRIPTION";
            // 
            // Support_RichText_Message
            // 
            Support_RichText_Message.BackColor = Color.FromArgb(38, 38, 60);
            Support_RichText_Message.BorderStyle = BorderStyle.FixedSingle;
            Support_RichText_Message.Font = new Font("Segoe UI", 9.5F);
            Support_RichText_Message.ForeColor = Color.FromArgb(226, 232, 240);
            Support_RichText_Message.Location = new Point(24, 106);
            Support_RichText_Message.Name = "Support_RichText_Message";
            Support_RichText_Message.ScrollBars = RichTextBoxScrollBars.Vertical;
            Support_RichText_Message.Size = new Size(480, 260);
            Support_RichText_Message.TabIndex = 0;
            Support_RichText_Message.Text = "";
            // 
            // Support_Label_Agents_Header
            // 
            Support_Label_Agents_Header.AutoSize = true;
            Support_Label_Agents_Header.Font = new Font("Segoe UI", 7.5F, FontStyle.Bold);
            Support_Label_Agents_Header.ForeColor = Color.FromArgb(99, 102, 241);
            Support_Label_Agents_Header.Location = new Point(524, 86);
            Support_Label_Agents_Header.Name = "Support_Label_Agents_Header";
            Support_Label_Agents_Header.Size = new Size(66, 12);
            Support_Label_Agents_Header.TabIndex = 4;
            Support_Label_Agents_Header.Text = "TAG AGENTS";
            // 
            // Support_Label_Agents_Sub
            // 
            Support_Label_Agents_Sub.AutoSize = true;
            Support_Label_Agents_Sub.Font = new Font("Segoe UI", 8F);
            Support_Label_Agents_Sub.ForeColor = Color.FromArgb(100, 116, 139);
            Support_Label_Agents_Sub.Location = new Point(524, 104);
            Support_Label_Agents_Sub.Name = "Support_Label_Agents_Sub";
            Support_Label_Agents_Sub.Size = new Size(96, 13);
            Support_Label_Agents_Sub.TabIndex = 5;
            Support_Label_Agents_Sub.Text = "Loading agents...";
            // 
            // Support_Panel_AgentList
            // 
            Support_Panel_AgentList.AutoScroll = true;
            Support_Panel_AgentList.BackColor = Color.FromArgb(22, 22, 36);
            Support_Panel_AgentList.BorderStyle = BorderStyle.FixedSingle;
            Support_Panel_AgentList.Location = new Point(524, 122);
            Support_Panel_AgentList.Name = "Support_Panel_AgentList";
            Support_Panel_AgentList.Size = new Size(352, 228);
            Support_Panel_AgentList.TabIndex = 6;
            // 
            // Support_Button_SelectAll
            // 
            Support_Button_SelectAll.BackColor = Color.FromArgb(38, 38, 60);
            Support_Button_SelectAll.Cursor = Cursors.Hand;
            Support_Button_SelectAll.FlatAppearance.BorderColor = Color.FromArgb(55, 55, 85);
            Support_Button_SelectAll.FlatStyle = FlatStyle.Flat;
            Support_Button_SelectAll.Font = new Font("Segoe UI", 8.5F);
            Support_Button_SelectAll.ForeColor = Color.FromArgb(226, 232, 240);
            Support_Button_SelectAll.Location = new Point(524, 358);
            Support_Button_SelectAll.Name = "Support_Button_SelectAll";
            Support_Button_SelectAll.Size = new Size(90, 26);
            Support_Button_SelectAll.TabIndex = 7;
            Support_Button_SelectAll.Text = "Select All";
            Support_Button_SelectAll.UseVisualStyleBackColor = false;
            Support_Button_SelectAll.Click += Support_Button_SelectAll_Click;
            // 
            // Support_Button_ClearAll
            // 
            Support_Button_ClearAll.BackColor = Color.FromArgb(38, 38, 60);
            Support_Button_ClearAll.Cursor = Cursors.Hand;
            Support_Button_ClearAll.FlatAppearance.BorderColor = Color.FromArgb(55, 55, 85);
            Support_Button_ClearAll.FlatStyle = FlatStyle.Flat;
            Support_Button_ClearAll.Font = new Font("Segoe UI", 8.5F);
            Support_Button_ClearAll.ForeColor = Color.FromArgb(226, 232, 240);
            Support_Button_ClearAll.Location = new Point(622, 358);
            Support_Button_ClearAll.Name = "Support_Button_ClearAll";
            Support_Button_ClearAll.Size = new Size(80, 26);
            Support_Button_ClearAll.TabIndex = 8;
            Support_Button_ClearAll.Text = "Clear All";
            Support_Button_ClearAll.UseVisualStyleBackColor = false;
            Support_Button_ClearAll.Click += Support_Button_ClearAll_Click;
            // 
            // Support_Button_Submit
            // 
            Support_Button_Submit.BackColor = Color.FromArgb(99, 102, 241);
            Support_Button_Submit.Cursor = Cursors.Hand;
            Support_Button_Submit.FlatAppearance.BorderColor = Color.FromArgb(99, 102, 241);
            Support_Button_Submit.FlatStyle = FlatStyle.Flat;
            Support_Button_Submit.Font = new Font("Segoe UI", 9.5F);
            Support_Button_Submit.ForeColor = Color.White;
            Support_Button_Submit.Location = new Point(668, 394);
            Support_Button_Submit.Name = "Support_Button_Submit";
            Support_Button_Submit.Size = new Size(110, 34);
            Support_Button_Submit.TabIndex = 10;
            Support_Button_Submit.Text = "Submit";
            Support_Button_Submit.UseVisualStyleBackColor = false;
            Support_Button_Submit.Click += Support_Button_Submit_Click;
            // 
            // Support_Button_Cancel
            // 
            Support_Button_Cancel.BackColor = Color.FromArgb(38, 38, 60);
            Support_Button_Cancel.Cursor = Cursors.Hand;
            Support_Button_Cancel.FlatAppearance.BorderColor = Color.FromArgb(55, 55, 85);
            Support_Button_Cancel.FlatStyle = FlatStyle.Flat;
            Support_Button_Cancel.Font = new Font("Segoe UI", 9.5F);
            Support_Button_Cancel.ForeColor = Color.FromArgb(226, 232, 240);
            Support_Button_Cancel.Location = new Point(786, 394);
            Support_Button_Cancel.Name = "Support_Button_Cancel";
            Support_Button_Cancel.Size = new Size(90, 34);
            Support_Button_Cancel.TabIndex = 11;
            Support_Button_Cancel.Text = "Cancel";
            Support_Button_Cancel.UseVisualStyleBackColor = false;
            Support_Button_Cancel.Click += Support_Button_Cancel_Click;
            // 
            // Support_Label_Status
            // 
            Support_Label_Status.Font = new Font("Segoe UI", 8.5F);
            Support_Label_Status.ForeColor = Color.FromArgb(251, 113, 133);
            Support_Label_Status.Location = new Point(24, 404);
            Support_Label_Status.Name = "Support_Label_Status";
            Support_Label_Status.Size = new Size(480, 18);
            Support_Label_Status.TabIndex = 9;
            // 
            // SupportForm
            // 
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(18, 18, 30);
            ClientSize = new Size(900, 448);
            Controls.Add(Support_Label_Title);
            Controls.Add(Support_Label_Subtitle);
            Controls.Add(Support_Panel_Divider);
            Controls.Add(Support_Label_Description_Header);
            Controls.Add(Support_RichText_Message);
            Controls.Add(Support_Label_Agents_Header);
            Controls.Add(Support_Label_Agents_Sub);
            Controls.Add(Support_Panel_AgentList);
            Controls.Add(Support_Button_SelectAll);
            Controls.Add(Support_Button_ClearAll);
            Controls.Add(Support_Label_Status);
            Controls.Add(Support_Button_Submit);
            Controls.Add(Support_Button_Cancel);
            Font = new Font("Segoe UI", 9.5F);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "SupportForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Request Support";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label Support_Label_Title;
        private Label Support_Label_Subtitle;
        private Panel Support_Panel_Divider;
        private Label Support_Label_Description_Header;
        private RichTextBox Support_RichText_Message;
        private Label Support_Label_Agents_Header;
        private Label Support_Label_Agents_Sub;
        private Panel Support_Panel_AgentList;
        private Button Support_Button_SelectAll;
        private Button Support_Button_ClearAll;
        private Button Support_Button_Submit;
        private Button Support_Button_Cancel;
        private Label Support_Label_Status;
    }
}
namespace Installer
{
    partial class Form1
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.YesOrNo_GroupBox = new System.Windows.Forms.GroupBox();
            this.AuthToken_GroupBox = new System.Windows.Forms.GroupBox();
            this.AuthToken_TextBox_input = new System.Windows.Forms.TextBox();
            this.AuthToken_Label_Text = new System.Windows.Forms.Label();
            this.AuthToken_Label_ErrText = new System.Windows.Forms.Label();
            this.AuthToken_Button_Auth = new System.Windows.Forms.Button();
            this.YesOrNo_Button_No = new System.Windows.Forms.Button();
            this.YesOrNo_Button_yes = new System.Windows.Forms.Button();
            this.YesOrNo_Label_Text = new System.Windows.Forms.Label();
            this.YesOrNo_GroupBox.SuspendLayout();
            this.AuthToken_GroupBox.SuspendLayout();
            this.SuspendLayout();
            // 
            // YesOrNo_GroupBox
            // 
            this.YesOrNo_GroupBox.Controls.Add(this.YesOrNo_Button_No);
            this.YesOrNo_GroupBox.Controls.Add(this.YesOrNo_Button_yes);
            this.YesOrNo_GroupBox.Controls.Add(this.YesOrNo_Label_Text);
            this.YesOrNo_GroupBox.Location = new System.Drawing.Point(167, 71);
            this.YesOrNo_GroupBox.Name = "YesOrNo_GroupBox";
            this.YesOrNo_GroupBox.Size = new System.Drawing.Size(405, 285);
            this.YesOrNo_GroupBox.TabIndex = 0;
            this.YesOrNo_GroupBox.TabStop = false;
            this.YesOrNo_GroupBox.Text = "YesOrNo";
            // 
            // AuthToken_GroupBox
            // 
            this.AuthToken_GroupBox.Controls.Add(this.AuthToken_TextBox_input);
            this.AuthToken_GroupBox.Controls.Add(this.AuthToken_Label_Text);
            this.AuthToken_GroupBox.Controls.Add(this.AuthToken_Label_ErrText);
            this.AuthToken_GroupBox.Controls.Add(this.AuthToken_Button_Auth);
            this.AuthToken_GroupBox.Location = new System.Drawing.Point(152, 67);
            this.AuthToken_GroupBox.Name = "AuthToken_GroupBox";
            this.AuthToken_GroupBox.Size = new System.Drawing.Size(448, 300);
            this.AuthToken_GroupBox.TabIndex = 3;
            this.AuthToken_GroupBox.TabStop = false;
            this.AuthToken_GroupBox.Text = "AuthToken";
            this.AuthToken_GroupBox.Visible = false;
            // 
            // AuthToken_TextBox_input
            // 
            this.AuthToken_TextBox_input.Location = new System.Drawing.Point(155, 125);
            this.AuthToken_TextBox_input.Name = "AuthToken_TextBox_input";
            this.AuthToken_TextBox_input.Size = new System.Drawing.Size(100, 20);
            this.AuthToken_TextBox_input.TabIndex = 3;
            // 
            // AuthToken_Label_Text
            // 
            this.AuthToken_Label_Text.AutoSize = true;
            this.AuthToken_Label_Text.Location = new System.Drawing.Point(54, 72);
            this.AuthToken_Label_Text.Name = "AuthToken_Label_Text";
            this.AuthToken_Label_Text.Size = new System.Drawing.Size(332, 13);
            this.AuthToken_Label_Text.TabIndex = 2;
            this.AuthToken_Label_Text.Text = "The server had send you a token, please put it here and authiticate it";
            // 
            // AuthToken_Label_ErrText
            // 
            this.AuthToken_Label_ErrText.AutoSize = true;
            this.AuthToken_Label_ErrText.Location = new System.Drawing.Point(161, 169);
            this.AuthToken_Label_ErrText.Name = "AuthToken_Label_ErrText";
            this.AuthToken_Label_ErrText.Size = new System.Drawing.Size(0, 13);
            this.AuthToken_Label_ErrText.TabIndex = 1;
            // 
            // AuthToken_Button_Auth
            // 
            this.AuthToken_Button_Auth.Location = new System.Drawing.Point(164, 210);
            this.AuthToken_Button_Auth.Name = "AuthToken_Button_Auth";
            this.AuthToken_Button_Auth.Size = new System.Drawing.Size(75, 23);
            this.AuthToken_Button_Auth.TabIndex = 0;
            this.AuthToken_Button_Auth.Text = "Auth";
            this.AuthToken_Button_Auth.UseVisualStyleBackColor = true;
            this.AuthToken_Button_Auth.Click += new System.EventHandler(this.AuthToken_Button_Auth_Click);
            // 
            // YesOrNo_Button_No
            // 
            this.YesOrNo_Button_No.Location = new System.Drawing.Point(92, 181);
            this.YesOrNo_Button_No.Name = "YesOrNo_Button_No";
            this.YesOrNo_Button_No.Size = new System.Drawing.Size(75, 23);
            this.YesOrNo_Button_No.TabIndex = 2;
            this.YesOrNo_Button_No.Text = "No";
            this.YesOrNo_Button_No.UseVisualStyleBackColor = true;
            this.YesOrNo_Button_No.Click += new System.EventHandler(this.YesOrNo_Button_No_Click);
            // 
            // YesOrNo_Button_yes
            // 
            this.YesOrNo_Button_yes.Location = new System.Drawing.Point(244, 181);
            this.YesOrNo_Button_yes.Name = "YesOrNo_Button_yes";
            this.YesOrNo_Button_yes.Size = new System.Drawing.Size(75, 23);
            this.YesOrNo_Button_yes.TabIndex = 1;
            this.YesOrNo_Button_yes.Text = "Yes";
            this.YesOrNo_Button_yes.UseVisualStyleBackColor = true;
            this.YesOrNo_Button_yes.Click += new System.EventHandler(this.YesOrNo_Button_yes_Click);
            // 
            // YesOrNo_Label_Text
            // 
            this.YesOrNo_Label_Text.AutoSize = true;
            this.YesOrNo_Label_Text.Location = new System.Drawing.Point(29, 43);
            this.YesOrNo_Label_Text.Name = "YesOrNo_Label_Text";
            this.YesOrNo_Label_Text.Size = new System.Drawing.Size(348, 13);
            this.YesOrNo_Label_Text.TabIndex = 0;
            this.YesOrNo_Label_Text.Text = "Are you sure you want to install the Little Brother Agent to this computer?";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.AuthToken_GroupBox);
            this.Controls.Add(this.YesOrNo_GroupBox);
            this.Name = "Form1";
            this.Text = "Form1";
            this.YesOrNo_GroupBox.ResumeLayout(false);
            this.YesOrNo_GroupBox.PerformLayout();
            this.AuthToken_GroupBox.ResumeLayout(false);
            this.AuthToken_GroupBox.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox YesOrNo_GroupBox;
        private System.Windows.Forms.Button YesOrNo_Button_No;
        private System.Windows.Forms.Button YesOrNo_Button_yes;
        private System.Windows.Forms.Label YesOrNo_Label_Text;
        private System.Windows.Forms.GroupBox AuthToken_GroupBox;
        private System.Windows.Forms.TextBox AuthToken_TextBox_input;
        private System.Windows.Forms.Label AuthToken_Label_Text;
        private System.Windows.Forms.Label AuthToken_Label_ErrText;
        private System.Windows.Forms.Button AuthToken_Button_Auth;
    }
}


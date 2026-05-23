namespace Activity10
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
            this.loginBtn = new System.Windows.Forms.Button();
            this.username = new System.Windows.Forms.TextBox();
            this.password = new System.Windows.Forms.TextBox();
            this.newPasswordBtn = new System.Windows.Forms.Button();
            this.newPassword = new System.Windows.Forms.TextBox();
            this.newName = new System.Windows.Forms.TextBox();
            this.newNameBtn = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // loginBtn
            // 
            this.loginBtn.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.loginBtn.Location = new System.Drawing.Point(136, 128);
            this.loginBtn.Name = "loginBtn";
            this.loginBtn.Size = new System.Drawing.Size(75, 23);
            this.loginBtn.TabIndex = 0;
            this.loginBtn.Text = "Login";
            this.loginBtn.UseVisualStyleBackColor = true;
            this.loginBtn.Click += new System.EventHandler(this.loginBtn_Click);
            // 
            // username
            // 
            this.username.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.username.Location = new System.Drawing.Point(122, 36);
            this.username.Name = "username";
            this.username.Size = new System.Drawing.Size(100, 20);
            this.username.TabIndex = 1;
            // 
            // password
            // 
            this.password.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.password.Location = new System.Drawing.Point(122, 83);
            this.password.Name = "password";
            this.password.Size = new System.Drawing.Size(100, 20);
            this.password.TabIndex = 2;
            // 
            // newPasswordBtn
            // 
            this.newPasswordBtn.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.newPasswordBtn.Location = new System.Drawing.Point(102, 219);
            this.newPasswordBtn.Name = "newPasswordBtn";
            this.newPasswordBtn.Size = new System.Drawing.Size(139, 23);
            this.newPasswordBtn.TabIndex = 3;
            this.newPasswordBtn.Text = "Update password";
            this.newPasswordBtn.UseVisualStyleBackColor = true;
            this.newPasswordBtn.Click += new System.EventHandler(this.newPasswordBtn_Click);
            // 
            // newPassword
            // 
            this.newPassword.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.newPassword.Location = new System.Drawing.Point(122, 177);
            this.newPassword.Name = "newPassword";
            this.newPassword.Size = new System.Drawing.Size(100, 20);
            this.newPassword.TabIndex = 4;
            this.newPassword.TextChanged += new System.EventHandler(this.newPassword_TextChanged);
            // 
            // newName
            // 
            this.newName.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.newName.Location = new System.Drawing.Point(122, 261);
            this.newName.Name = "newName";
            this.newName.Size = new System.Drawing.Size(100, 20);
            this.newName.TabIndex = 6;
            // 
            // newNameBtn
            // 
            this.newNameBtn.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.newNameBtn.Location = new System.Drawing.Point(102, 301);
            this.newNameBtn.Name = "newNameBtn";
            this.newNameBtn.Size = new System.Drawing.Size(139, 23);
            this.newNameBtn.TabIndex = 5;
            this.newNameBtn.Text = "Update password";
            this.newNameBtn.UseVisualStyleBackColor = true;
            this.newNameBtn.Click += new System.EventHandler(this.newNameBtn_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.ClientSize = new System.Drawing.Size(354, 367);
            this.Controls.Add(this.newName);
            this.Controls.Add(this.newNameBtn);
            this.Controls.Add(this.newPassword);
            this.Controls.Add(this.newPasswordBtn);
            this.Controls.Add(this.password);
            this.Controls.Add(this.username);
            this.Controls.Add(this.loginBtn);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button loginBtn;
        private System.Windows.Forms.TextBox username;
        private System.Windows.Forms.TextBox password;
        private System.Windows.Forms.Button newPasswordBtn;
        private System.Windows.Forms.TextBox newPassword;
        private System.Windows.Forms.TextBox newName;
        private System.Windows.Forms.Button newNameBtn;
    }
}


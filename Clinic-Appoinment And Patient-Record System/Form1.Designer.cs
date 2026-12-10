namespace Clinic_Appoinment_And_Patient_Record_System
{
    partial class Form1
    {
        private System.Windows.Forms.Label titleBar;
        private System.Windows.Forms.Panel loginPanel;
        private System.Windows.Forms.Label headingLabel;
        private System.Windows.Forms.Label usernameLabel;
        private System.Windows.Forms.Label passwordLabel;
        private System.Windows.Forms.TextBox usernameTextBox;
        private System.Windows.Forms.TextBox passwordTextBox;
        private System.Windows.Forms.CheckBox showPasswordCheckBox;
        private System.Windows.Forms.Button loginButton;
        private System.Windows.Forms.Button registerButton;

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
            titleBar = new Label();
            loginPanel = new Panel();
            registerButton = new Button();
            loginButton = new Button();
            showPasswordCheckBox = new CheckBox();
            passwordTextBox = new TextBox();
            usernameTextBox = new TextBox();
            passwordLabel = new Label();
            usernameLabel = new Label();
            headingLabel = new Label();
            loginPanel.SuspendLayout();
            SuspendLayout();
            // 
            // titleBar
            // 
            titleBar.BackColor = Color.FromArgb(35, 83, 125);
            titleBar.Dock = DockStyle.Top;
            titleBar.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            titleBar.ForeColor = Color.White;
            titleBar.Location = new Point(0, 0);
            titleBar.Name = "titleBar";
            titleBar.Padding = new Padding(14, 0, 0, 0);
            titleBar.Size = new Size(1097, 47);
            titleBar.TabIndex = 0;
            titleBar.Text = "Clinic System - Login";
            titleBar.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // loginPanel
            // 
            loginPanel.BackColor = Color.White;
            loginPanel.BorderStyle = BorderStyle.FixedSingle;
            loginPanel.Controls.Add(registerButton);
            loginPanel.Controls.Add(loginButton);
            loginPanel.Controls.Add(showPasswordCheckBox);
            loginPanel.Controls.Add(passwordTextBox);
            loginPanel.Controls.Add(usernameTextBox);
            loginPanel.Controls.Add(passwordLabel);
            loginPanel.Controls.Add(usernameLabel);
            loginPanel.Controls.Add(headingLabel);
            loginPanel.Location = new Point(342, 304);
            loginPanel.Margin = new Padding(3, 4, 3, 4);
            loginPanel.Name = "loginPanel";
            loginPanel.Size = new Size(413, 201);
            loginPanel.TabIndex = 1;
            // 
            // registerButton
            // 
            registerButton.FlatStyle = FlatStyle.Flat;
            registerButton.ForeColor = Color.FromArgb(0, 55, 105);
            registerButton.Location = new Point(87, 150);
            registerButton.Margin = new Padding(3, 4, 3, 4);
            registerButton.Name = "registerButton";
            registerButton.Size = new Size(182, 37);
            registerButton.TabIndex = 7;
            registerButton.Text = "Register as new patient";
            registerButton.UseVisualStyleBackColor = true;
            registerButton.Click += registerButton_Click_1;
            // 
            // loginButton
            // 
            loginButton.BackColor = Color.FromArgb(21, 78, 121);
            loginButton.FlatStyle = FlatStyle.Flat;
            loginButton.ForeColor = Color.White;
            loginButton.Location = new Point(11, 150);
            loginButton.Margin = new Padding(3, 4, 3, 4);
            loginButton.Name = "loginButton";
            loginButton.Size = new Size(66, 37);
            loginButton.TabIndex = 6;
            loginButton.Text = "Login";
            loginButton.UseVisualStyleBackColor = false;
            loginButton.Click += loginButton_Click_1;
            // 
            // showPasswordCheckBox
            // 
            showPasswordCheckBox.AutoSize = true;
            showPasswordCheckBox.Location = new Point(113, 120);
            showPasswordCheckBox.Name = "showPasswordCheckBox";
            showPasswordCheckBox.Size = new Size(134, 24);
            showPasswordCheckBox.TabIndex = 5;
            showPasswordCheckBox.Text = "Show password";
            showPasswordCheckBox.UseVisualStyleBackColor = true;
            // 
            // passwordTextBox
            // 
            passwordTextBox.Location = new Point(113, 88);
            passwordTextBox.Margin = new Padding(3, 4, 3, 4);
            passwordTextBox.Name = "passwordTextBox";
            passwordTextBox.Size = new Size(285, 27);
            passwordTextBox.TabIndex = 4;
            passwordTextBox.UseSystemPasswordChar = true;
            // 
            // usernameTextBox
            // 
            usernameTextBox.Location = new Point(113, 45);
            usernameTextBox.Margin = new Padding(3, 4, 3, 4);
            usernameTextBox.Name = "usernameTextBox";
            usernameTextBox.Size = new Size(285, 27);
            usernameTextBox.TabIndex = 3;
            // 
            // passwordLabel
            // 
            passwordLabel.AutoSize = true;
            passwordLabel.ForeColor = Color.FromArgb(0, 55, 105);
            passwordLabel.Location = new Point(11, 100);
            passwordLabel.Name = "passwordLabel";
            passwordLabel.Size = new Size(70, 20);
            passwordLabel.TabIndex = 2;
            passwordLabel.Text = "Password";
            // 
            // usernameLabel
            // 
            usernameLabel.AutoSize = true;
            usernameLabel.ForeColor = Color.FromArgb(0, 55, 105);
            usernameLabel.Location = new Point(35, 52);
            usernameLabel.Name = "usernameLabel";
            usernameLabel.Size = new Size(46, 20);
            usernameLabel.TabIndex = 1;
            usernameLabel.Text = "Email";
            usernameLabel.Click += usernameLabel_Click;
            // 
            // headingLabel
            // 
            headingLabel.AutoSize = true;
            headingLabel.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            headingLabel.ForeColor = Color.FromArgb(0, 55, 105);
            headingLabel.Location = new Point(11, 16);
            headingLabel.Name = "headingLabel";
            headingLabel.Size = new Size(56, 20);
            headingLabel.TabIndex = 0;
            headingLabel.Text = "Sign in";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(241, 243, 246);
            ClientSize = new Size(1097, 805);
            Controls.Add(loginPanel);
            Controls.Add(titleBar);
            Font = new Font("Segoe UI", 9F);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Margin = new Padding(3, 4, 3, 4);
            MaximizeBox = false;
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Clinic System - Login";
            loginPanel.ResumeLayout(false);
            loginPanel.PerformLayout();
            ResumeLayout(false);
        }

        #endregion
    }
}

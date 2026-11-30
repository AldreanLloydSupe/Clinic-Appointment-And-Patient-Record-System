namespace Clinic_Appoinment_And_Patient_Record_System
{
    partial class Signup
    {
        private System.Windows.Forms.Label titleBar;
        private System.Windows.Forms.Panel registrationPanel;
        private System.Windows.Forms.Label headingLabel;
        private System.Windows.Forms.Label fullNameLabel;
        private System.Windows.Forms.Label contactNumberLabel;
        private System.Windows.Forms.Label usernameLabel;
        private System.Windows.Forms.Label passwordLabel;
        private System.Windows.Forms.Label confirmPasswordLabel;
        private System.Windows.Forms.Label profileNoteLabel;
        private System.Windows.Forms.TextBox fullNameTextBox;
        private System.Windows.Forms.TextBox contactNumberTextBox;
        private System.Windows.Forms.TextBox usernameTextBox;
        private System.Windows.Forms.TextBox passwordTextBox;
        private System.Windows.Forms.TextBox confirmPasswordTextBox;
        private System.Windows.Forms.Button registerButton;
        private System.Windows.Forms.Button backToLoginButton;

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
            titleBar = new Label();
            registrationPanel = new Panel();
            backToLoginButton = new Button();
            registerButton = new Button();
            profileNoteLabel = new Label();
            confirmPasswordTextBox = new TextBox();
            passwordTextBox = new TextBox();
            usernameTextBox = new TextBox();
            contactNumberTextBox = new TextBox();
            fullNameTextBox = new TextBox();
            confirmPasswordLabel = new Label();
            passwordLabel = new Label();
            usernameLabel = new Label();
            contactNumberLabel = new Label();
            fullNameLabel = new Label();
            headingLabel = new Label();
            registrationPanel.SuspendLayout();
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
            titleBar.Size = new Size(1093, 47);
            titleBar.TabIndex = 0;
            titleBar.Text = "Clinic System - Create Patient Account";
            titleBar.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // registrationPanel
            // 
            registrationPanel.BackColor = Color.White;
            registrationPanel.BorderStyle = BorderStyle.FixedSingle;
            registrationPanel.Controls.Add(backToLoginButton);
            registrationPanel.Controls.Add(registerButton);
            registrationPanel.Controls.Add(profileNoteLabel);
            registrationPanel.Controls.Add(confirmPasswordTextBox);
            registrationPanel.Controls.Add(passwordTextBox);
            registrationPanel.Controls.Add(usernameTextBox);
            registrationPanel.Controls.Add(contactNumberTextBox);
            registrationPanel.Controls.Add(fullNameTextBox);
            registrationPanel.Controls.Add(confirmPasswordLabel);
            registrationPanel.Controls.Add(passwordLabel);
            registrationPanel.Controls.Add(usernameLabel);
            registrationPanel.Controls.Add(contactNumberLabel);
            registrationPanel.Controls.Add(fullNameLabel);
            registrationPanel.Controls.Add(headingLabel);
            registrationPanel.Location = new Point(311, 203);
            registrationPanel.Margin = new Padding(3, 4, 3, 4);
            registrationPanel.Name = "registrationPanel";
            registrationPanel.Size = new Size(473, 397);
            registrationPanel.TabIndex = 1;
            // 
            // backToLoginButton
            // 
            backToLoginButton.FlatStyle = FlatStyle.Flat;
            backToLoginButton.ForeColor = Color.FromArgb(0, 55, 105);
            backToLoginButton.Location = new Point(119, 329);
            backToLoginButton.Margin = new Padding(3, 4, 3, 4);
            backToLoginButton.Name = "backToLoginButton";
            backToLoginButton.Size = new Size(125, 40);
            backToLoginButton.TabIndex = 10;
            backToLoginButton.Text = "Back to login";
            backToLoginButton.UseVisualStyleBackColor = true;
            // 
            // registerButton
            // 
            registerButton.BackColor = Color.FromArgb(21, 78, 121);
            registerButton.FlatStyle = FlatStyle.Flat;
            registerButton.ForeColor = Color.White;
            registerButton.Location = new Point(18, 329);
            registerButton.Margin = new Padding(3, 4, 3, 4);
            registerButton.Name = "registerButton";
            registerButton.Size = new Size(91, 40);
            registerButton.TabIndex = 9;
            registerButton.Text = "Register";
            registerButton.UseVisualStyleBackColor = false;
            registerButton.Click += registerButton_Click;
            // 
            // profileNoteLabel
            // 
            profileNoteLabel.AutoSize = true;
            profileNoteLabel.ForeColor = Color.FromArgb(0, 55, 105);
            profileNoteLabel.Location = new Point(18, 299);
            profileNoteLabel.Name = "profileNoteLabel";
            profileNoteLabel.Size = new Size(334, 20);
            profileNoteLabel.TabIndex = 8;
            profileNoteLabel.Text = "You can add your other details later in My Profile.";
            // 
            // confirmPasswordTextBox
            // 
            confirmPasswordTextBox.Location = new Point(167, 244);
            confirmPasswordTextBox.Margin = new Padding(3, 4, 3, 4);
            confirmPasswordTextBox.Name = "confirmPasswordTextBox";
            confirmPasswordTextBox.Size = new Size(285, 27);
            confirmPasswordTextBox.TabIndex = 11;
            confirmPasswordTextBox.UseSystemPasswordChar = true;
            // 
            // passwordTextBox
            // 
            passwordTextBox.Location = new Point(167, 199);
            passwordTextBox.Margin = new Padding(3, 4, 3, 4);
            passwordTextBox.Name = "passwordTextBox";
            passwordTextBox.Size = new Size(285, 27);
            passwordTextBox.TabIndex = 12;
            passwordTextBox.UseSystemPasswordChar = true;
            // 
            // usernameTextBox
            // 
            usernameTextBox.Location = new Point(167, 153);
            usernameTextBox.Margin = new Padding(3, 4, 3, 4);
            usernameTextBox.Name = "usernameTextBox";
            usernameTextBox.Size = new Size(285, 27);
            usernameTextBox.TabIndex = 13;
            // 
            // contactNumberTextBox
            // 
            contactNumberTextBox.Location = new Point(167, 108);
            contactNumberTextBox.Margin = new Padding(3, 4, 3, 4);
            contactNumberTextBox.Name = "contactNumberTextBox";
            contactNumberTextBox.Size = new Size(285, 27);
            contactNumberTextBox.TabIndex = 14;
            // 
            // fullNameTextBox
            // 
            fullNameTextBox.Location = new Point(167, 63);
            fullNameTextBox.Margin = new Padding(3, 4, 3, 4);
            fullNameTextBox.Name = "fullNameTextBox";
            fullNameTextBox.Size = new Size(285, 27);
            fullNameTextBox.TabIndex = 15;
            // 
            // confirmPasswordLabel
            // 
            confirmPasswordLabel.AutoSize = true;
            confirmPasswordLabel.Location = new Point(18, 253);
            confirmPasswordLabel.Name = "confirmPasswordLabel";
            confirmPasswordLabel.Size = new Size(129, 20);
            confirmPasswordLabel.TabIndex = 16;
            confirmPasswordLabel.Text = "Confirm password";
            // 
            // passwordLabel
            // 
            passwordLabel.AutoSize = true;
            passwordLabel.Location = new Point(18, 208);
            passwordLabel.Name = "passwordLabel";
            passwordLabel.Size = new Size(70, 20);
            passwordLabel.TabIndex = 17;
            passwordLabel.Text = "Password";
            // 
            // usernameLabel
            // 
            usernameLabel.AutoSize = true;
            usernameLabel.Location = new Point(18, 163);
            usernameLabel.Name = "usernameLabel";
            usernameLabel.Size = new Size(75, 20);
            usernameLabel.TabIndex = 18;
            usernameLabel.Text = "Username";
            // 
            // contactNumberLabel
            // 
            contactNumberLabel.AutoSize = true;
            contactNumberLabel.Location = new Point(18, 117);
            contactNumberLabel.Name = "contactNumberLabel";
            contactNumberLabel.Size = new Size(115, 20);
            contactNumberLabel.TabIndex = 19;
            contactNumberLabel.Text = "Contact number";
            // 
            // fullNameLabel
            // 
            fullNameLabel.AutoSize = true;
            fullNameLabel.Location = new Point(18, 72);
            fullNameLabel.Name = "fullNameLabel";
            fullNameLabel.Size = new Size(73, 20);
            fullNameLabel.TabIndex = 20;
            fullNameLabel.Text = "Full name";
            // 
            // headingLabel
            // 
            headingLabel.AutoSize = true;
            headingLabel.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            headingLabel.ForeColor = Color.FromArgb(0, 55, 105);
            headingLabel.Location = new Point(18, 24);
            headingLabel.Name = "headingLabel";
            headingLabel.Size = new Size(173, 20);
            headingLabel.TabIndex = 0;
            headingLabel.Text = "Register as new patient";
            // 
            // Signup
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(241, 243, 246);
            ClientSize = new Size(1093, 800);
            Controls.Add(registrationPanel);
            Controls.Add(titleBar);
            Font = new Font("Segoe UI", 9F);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Margin = new Padding(3, 4, 3, 4);
            MaximizeBox = false;
            Name = "Signup";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Clinic System - Create Patient Account";
            registrationPanel.ResumeLayout(false);
            registrationPanel.PerformLayout();
            ResumeLayout(false);
        }

        #endregion
    }
}
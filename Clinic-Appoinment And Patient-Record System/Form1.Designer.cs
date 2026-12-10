namespace Clinic_Appoinment_And_Patient_Record_System
{
    partial class Form1
    {
        private System.Windows.Forms.Label titleBar;
        private System.Windows.Forms.Panel bodyPanel;
        private System.Windows.Forms.Panel loginPanel;
        private System.Windows.Forms.Label headingLabel;
        private System.Windows.Forms.Label subheadingLabel;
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
            bodyPanel = new Panel();
            loginPanel = new Panel();
            headingLabel = new Label();
            subheadingLabel = new Label();
            usernameLabel = new Label();
            usernameTextBox = new TextBox();
            passwordLabel = new Label();
            passwordTextBox = new TextBox();
            showPasswordCheckBox = new CheckBox();
            loginButton = new Button();
            registerButton = new Button();
            bodyPanel.SuspendLayout();
            loginPanel.SuspendLayout();
            SuspendLayout();
            //
            // titleBar
            //
            titleBar.BackColor = Color.FromArgb(35, 83, 125);
            titleBar.Dock = DockStyle.Top;
            titleBar.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            titleBar.ForeColor = Color.White;
            titleBar.Location = new Point(0, 0);
            titleBar.Name = "titleBar";
            titleBar.Padding = new Padding(20, 0, 0, 0);
            titleBar.Size = new Size(900, 56);
            titleBar.TabIndex = 1;
            titleBar.Text = "Family Care Clinic";
            titleBar.TextAlign = ContentAlignment.MiddleLeft;
            //
            // bodyPanel
            //
            bodyPanel.AutoScroll = true;
            bodyPanel.BackColor = Color.FromArgb(241, 243, 246);
            bodyPanel.Controls.Add(loginPanel);
            bodyPanel.Dock = DockStyle.Fill;
            bodyPanel.Location = new Point(0, 56);
            bodyPanel.Name = "bodyPanel";
            bodyPanel.Size = new Size(900, 504);
            bodyPanel.TabIndex = 0;
            //
            // loginPanel
            //
            loginPanel.Anchor = AnchorStyles.Top;
            loginPanel.BackColor = Color.White;
            loginPanel.BorderStyle = BorderStyle.FixedSingle;
            loginPanel.Controls.Add(headingLabel);
            loginPanel.Controls.Add(subheadingLabel);
            loginPanel.Controls.Add(usernameLabel);
            loginPanel.Controls.Add(usernameTextBox);
            loginPanel.Controls.Add(passwordLabel);
            loginPanel.Controls.Add(passwordTextBox);
            loginPanel.Controls.Add(showPasswordCheckBox);
            loginPanel.Controls.Add(loginButton);
            loginPanel.Controls.Add(registerButton);
            loginPanel.Location = new Point(230, 50);
            loginPanel.Margin = new Padding(3, 4, 3, 4);
            loginPanel.Name = "loginPanel";
            loginPanel.Size = new Size(440, 380);
            loginPanel.TabIndex = 1;
            //
            // headingLabel
            //
            headingLabel.AutoSize = true;
            headingLabel.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            headingLabel.ForeColor = Color.FromArgb(0, 55, 105);
            headingLabel.Location = new Point(24, 20);
            headingLabel.Name = "headingLabel";
            headingLabel.Size = new Size(104, 37);
            headingLabel.TabIndex = 0;
            headingLabel.Text = "Sign in";
            //
            // subheadingLabel
            //
            subheadingLabel.AutoSize = true;
            subheadingLabel.ForeColor = Color.FromArgb(111, 124, 139);
            subheadingLabel.Location = new Point(26, 60);
            subheadingLabel.Name = "subheadingLabel";
            subheadingLabel.Size = new Size(328, 20);
            subheadingLabel.TabIndex = 1;
            subheadingLabel.Text = "Patients, staff and administrators sign in here.";
            //
            // usernameLabel
            //
            usernameLabel.AutoSize = true;
            usernameLabel.ForeColor = Color.FromArgb(0, 55, 105);
            usernameLabel.Location = new Point(24, 98);
            usernameLabel.Name = "usernameLabel";
            usernameLabel.Size = new Size(132, 20);
            usernameLabel.TabIndex = 2;
            usernameLabel.Text = "Username or email";
            //
            // usernameTextBox
            //
            usernameTextBox.Location = new Point(24, 122);
            usernameTextBox.Margin = new Padding(3, 4, 3, 4);
            usernameTextBox.MaxLength = 100;
            usernameTextBox.Name = "usernameTextBox";
            usernameTextBox.Size = new Size(390, 27);
            usernameTextBox.TabIndex = 3;
            //
            // passwordLabel
            //
            passwordLabel.AutoSize = true;
            passwordLabel.ForeColor = Color.FromArgb(0, 55, 105);
            passwordLabel.Location = new Point(24, 164);
            passwordLabel.Name = "passwordLabel";
            passwordLabel.Size = new Size(70, 20);
            passwordLabel.TabIndex = 4;
            passwordLabel.Text = "Password";
            //
            // passwordTextBox
            //
            passwordTextBox.Location = new Point(24, 188);
            passwordTextBox.Margin = new Padding(3, 4, 3, 4);
            passwordTextBox.MaxLength = 128;
            passwordTextBox.Name = "passwordTextBox";
            passwordTextBox.Size = new Size(390, 27);
            passwordTextBox.TabIndex = 5;
            passwordTextBox.UseSystemPasswordChar = true;
            //
            // showPasswordCheckBox
            //
            showPasswordCheckBox.AutoSize = true;
            showPasswordCheckBox.ForeColor = Color.FromArgb(53, 65, 77);
            showPasswordCheckBox.Location = new Point(24, 224);
            showPasswordCheckBox.Name = "showPasswordCheckBox";
            showPasswordCheckBox.Size = new Size(134, 24);
            showPasswordCheckBox.TabIndex = 6;
            showPasswordCheckBox.Text = "Show password";
            showPasswordCheckBox.UseVisualStyleBackColor = true;
            //
            // loginButton
            //
            loginButton.BackColor = Color.FromArgb(21, 78, 121);
            loginButton.FlatAppearance.BorderSize = 0;
            loginButton.FlatStyle = FlatStyle.Flat;
            loginButton.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            loginButton.ForeColor = Color.White;
            loginButton.Location = new Point(24, 264);
            loginButton.Margin = new Padding(3, 4, 3, 4);
            loginButton.Name = "loginButton";
            loginButton.Size = new Size(390, 44);
            loginButton.TabIndex = 7;
            loginButton.Text = "Log in";
            loginButton.UseVisualStyleBackColor = false;
            //
            // registerButton
            //
            registerButton.BackColor = Color.White;
            registerButton.FlatAppearance.BorderColor = Color.FromArgb(218, 225, 232);
            registerButton.FlatStyle = FlatStyle.Flat;
            registerButton.ForeColor = Color.FromArgb(0, 55, 105);
            registerButton.Location = new Point(24, 318);
            registerButton.Margin = new Padding(3, 4, 3, 4);
            registerButton.Name = "registerButton";
            registerButton.Size = new Size(390, 40);
            registerButton.TabIndex = 8;
            registerButton.Text = "New patient? Create an account";
            registerButton.UseVisualStyleBackColor = false;
            //
            // Form1
            //
            AcceptButton = loginButton;
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(241, 243, 246);
            ClientSize = new Size(900, 560);
            Controls.Add(bodyPanel);
            Controls.Add(titleBar);
            Font = new Font("Segoe UI", 9F);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Margin = new Padding(3, 4, 3, 4);
            MaximizeBox = false;
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Family Care Clinic - Login";
            bodyPanel.ResumeLayout(false);
            loginPanel.ResumeLayout(false);
            loginPanel.PerformLayout();
            ResumeLayout(false);
        }

        #endregion
    }
}

namespace Clinic_Appoinment_And_Patient_Record_System
{
    partial class Signup
    {
        private System.Windows.Forms.Label titleBar;
        private System.Windows.Forms.Panel registrationPanel;
        private System.Windows.Forms.Label headingLabel;
        private System.Windows.Forms.Label firstNameLabel;
        private System.Windows.Forms.Label lastNameLabel;
        private System.Windows.Forms.Label dateOfBirthLabel;
        private System.Windows.Forms.Label contactNumberLabel;
        private System.Windows.Forms.Label emergencyContactNameLabel;
        private System.Windows.Forms.Label emergencyContactPhoneLabel;
        private System.Windows.Forms.Label usernameLabel;
        private System.Windows.Forms.Label passwordLabel;
        private System.Windows.Forms.Label confirmPasswordLabel;
        private System.Windows.Forms.Label profileNoteLabel;
        private System.Windows.Forms.TextBox firstNameTextBox;
        private System.Windows.Forms.TextBox lastNameTextBox;
        private System.Windows.Forms.DateTimePicker dateOfBirthPicker;
        private System.Windows.Forms.TextBox contactNumberTextBox;
        private System.Windows.Forms.TextBox emergencyContactNameTextBox;
        private System.Windows.Forms.TextBox emergencyContactPhoneTextBox;
        private System.Windows.Forms.TextBox usernameTextBox;
        private System.Windows.Forms.TextBox passwordTextBox;
        private System.Windows.Forms.TextBox confirmPasswordTextBox;
        private System.Windows.Forms.CheckBox showPasswordCheckBox;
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
            emergencyContactPhoneTextBox = new TextBox();
            emergencyContactNameTextBox = new TextBox();
            dateOfBirthPicker = new DateTimePicker();
            confirmPasswordTextBox = new TextBox();
            showPasswordCheckBox = new CheckBox();
            passwordTextBox = new TextBox();
            usernameTextBox = new TextBox();
            contactNumberTextBox = new TextBox();
            firstNameTextBox = new TextBox();
            lastNameTextBox = new TextBox();
            confirmPasswordLabel = new Label();
            emergencyContactPhoneLabel = new Label();
            emergencyContactNameLabel = new Label();
            dateOfBirthLabel = new Label();
            passwordLabel = new Label();
            usernameLabel = new Label();
            contactNumberLabel = new Label();
            firstNameLabel = new Label();
            lastNameLabel = new Label();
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
            registrationPanel.Controls.Add(showPasswordCheckBox);
            registrationPanel.Controls.Add(passwordTextBox);
            registrationPanel.Controls.Add(usernameTextBox);
            registrationPanel.Controls.Add(contactNumberTextBox);
            registrationPanel.Controls.Add(emergencyContactPhoneTextBox);
            registrationPanel.Controls.Add(emergencyContactNameTextBox);
            registrationPanel.Controls.Add(dateOfBirthPicker);
            registrationPanel.Controls.Add(lastNameTextBox);
            registrationPanel.Controls.Add(firstNameTextBox);
            registrationPanel.Controls.Add(confirmPasswordLabel);
            registrationPanel.Controls.Add(passwordLabel);
            registrationPanel.Controls.Add(usernameLabel);
            registrationPanel.Controls.Add(contactNumberLabel);
            registrationPanel.Controls.Add(emergencyContactPhoneLabel);
            registrationPanel.Controls.Add(emergencyContactNameLabel);
            registrationPanel.Controls.Add(dateOfBirthLabel);
            registrationPanel.Controls.Add(lastNameLabel);
            registrationPanel.Controls.Add(firstNameLabel);
            registrationPanel.Controls.Add(headingLabel);
            registrationPanel.Location = new Point(311, 120);
            registrationPanel.Margin = new Padding(3, 4, 3, 4);
            registrationPanel.Name = "registrationPanel";
            registrationPanel.Size = new Size(473, 560);
            registrationPanel.TabIndex = 1;
            // 
            // backToLoginButton
            // 
            backToLoginButton.FlatStyle = FlatStyle.Flat;
            backToLoginButton.ForeColor = Color.FromArgb(0, 55, 105);
            backToLoginButton.Location = new Point(119, 510);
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
            registerButton.Location = new Point(18, 510);
            registerButton.Margin = new Padding(3, 4, 3, 4);
            registerButton.Name = "registerButton";
            registerButton.Size = new Size(91, 40);
            registerButton.TabIndex = 10;
            registerButton.Text = "Register";
            registerButton.UseVisualStyleBackColor = false;
            registerButton.Click += registerButton_Click;
            // 
            // profileNoteLabel
            // 
            profileNoteLabel.AutoSize = true;
            profileNoteLabel.ForeColor = Color.FromArgb(0, 55, 105);
            profileNoteLabel.Location = new Point(18, 480);
            profileNoteLabel.Name = "profileNoteLabel";
            profileNoteLabel.Size = new Size(334, 20);
            profileNoteLabel.TabIndex = 8;
            profileNoteLabel.Text = "Required details are used for patient records and appointments.";
            // 
            // emergencyContactPhoneTextBox
            // 
            emergencyContactPhoneTextBox.Location = new Point(167, 288);
            emergencyContactPhoneTextBox.Name = "emergencyContactPhoneTextBox";
            emergencyContactPhoneTextBox.Size = new Size(285, 27);
            emergencyContactPhoneTextBox.TabIndex = 7;
            // 
            // emergencyContactNameTextBox
            // 
            emergencyContactNameTextBox.Location = new Point(167, 243);
            emergencyContactNameTextBox.Name = "emergencyContactNameTextBox";
            emergencyContactNameTextBox.Size = new Size(285, 27);
            emergencyContactNameTextBox.TabIndex = 6;
            // 
            // dateOfBirthPicker
            // 
            dateOfBirthPicker.Format = DateTimePickerFormat.Short;
            dateOfBirthPicker.Location = new Point(167, 153);
            dateOfBirthPicker.MaxDate = DateTime.Today;
            dateOfBirthPicker.Name = "dateOfBirthPicker";
            dateOfBirthPicker.Size = new Size(285, 27);
            dateOfBirthPicker.TabIndex = 4;
            // 
            // confirmPasswordTextBox
            // 
            confirmPasswordTextBox.Location = new Point(167, 423);
            confirmPasswordTextBox.Margin = new Padding(3, 4, 3, 4);
            confirmPasswordTextBox.Name = "confirmPasswordTextBox";
            confirmPasswordTextBox.Size = new Size(285, 27);
            confirmPasswordTextBox.TabIndex = 10;
            confirmPasswordTextBox.UseSystemPasswordChar = true;
            // 
            // showPasswordCheckBox
            // 
            showPasswordCheckBox.AutoSize = true;
            showPasswordCheckBox.Location = new Point(167, 453);
            showPasswordCheckBox.Name = "showPasswordCheckBox";
            showPasswordCheckBox.Size = new Size(116, 24);
            showPasswordCheckBox.TabIndex = 11;
            showPasswordCheckBox.Text = "Show passwords";
            showPasswordCheckBox.UseVisualStyleBackColor = true;
            // 
            // passwordTextBox
            // 
            passwordTextBox.Location = new Point(167, 378);
            passwordTextBox.Margin = new Padding(3, 4, 3, 4);
            passwordTextBox.Name = "passwordTextBox";
            passwordTextBox.Size = new Size(285, 27);
            passwordTextBox.TabIndex = 9;
            passwordTextBox.UseSystemPasswordChar = true;
            // 
            // usernameTextBox
            // 
            usernameTextBox.Location = new Point(167, 333);
            usernameTextBox.Margin = new Padding(3, 4, 3, 4);
            usernameTextBox.Name = "usernameTextBox";
            usernameTextBox.Size = new Size(285, 27);
            usernameTextBox.TabIndex = 8;
            // 
            // contactNumberTextBox
            // 
            contactNumberTextBox.Location = new Point(167, 198);
            contactNumberTextBox.Margin = new Padding(3, 4, 3, 4);
            contactNumberTextBox.Name = "contactNumberTextBox";
            contactNumberTextBox.Size = new Size(285, 27);
            contactNumberTextBox.TabIndex = 5;
            // 
            // fullNameTextBox
            // 
            firstNameTextBox.Location = new Point(167, 63);
            firstNameTextBox.Margin = new Padding(3, 4, 3, 4);
            firstNameTextBox.Name = "firstNameTextBox";
            firstNameTextBox.Size = new Size(285, 27);
            firstNameTextBox.TabIndex = 3;
            lastNameTextBox.Location = new Point(167, 108);
            lastNameTextBox.Margin = new Padding(3, 4, 3, 4);
            lastNameTextBox.Name = "lastNameTextBox";
            lastNameTextBox.Size = new Size(285, 27);
            lastNameTextBox.TabIndex = 4;
            // 
            // confirmPasswordLabel
            // 
            confirmPasswordLabel.AutoSize = true;
            confirmPasswordLabel.Location = new Point(18, 432);
            confirmPasswordLabel.Name = "confirmPasswordLabel";
            confirmPasswordLabel.Size = new Size(129, 20);
            confirmPasswordLabel.TabIndex = 16;
            confirmPasswordLabel.Text = "Confirm password";
            // 
            // passwordLabel
            // 
            passwordLabel.AutoSize = true;
            passwordLabel.Location = new Point(18, 387);
            passwordLabel.Name = "passwordLabel";
            passwordLabel.Size = new Size(70, 20);
            passwordLabel.TabIndex = 17;
            passwordLabel.Text = "Password";
            // 
            // usernameLabel
            // 
            usernameLabel.AutoSize = true;
            usernameLabel.Location = new Point(18, 343);
            usernameLabel.Name = "usernameLabel";
            usernameLabel.Size = new Size(75, 20);
            usernameLabel.TabIndex = 18;
            usernameLabel.Text = "Email";
            // 
            // contactNumberLabel
            // 
            contactNumberLabel.AutoSize = true;
            contactNumberLabel.Location = new Point(18, 208);
            contactNumberLabel.Name = "contactNumberLabel";
            contactNumberLabel.Size = new Size(115, 20);
            contactNumberLabel.TabIndex = 19;
            contactNumberLabel.Text = "Contact number";
            // 
            // emergencyContactPhoneLabel
            // 
            emergencyContactPhoneLabel.AutoSize = true;
            emergencyContactPhoneLabel.Location = new Point(18, 298);
            emergencyContactPhoneLabel.Name = "emergencyContactPhoneLabel";
            emergencyContactPhoneLabel.Size = new Size(143, 20);
            emergencyContactPhoneLabel.TabIndex = 20;
            emergencyContactPhoneLabel.Text = "Emergency phone";
            // 
            // emergencyContactNameLabel
            // 
            emergencyContactNameLabel.AutoSize = true;
            emergencyContactNameLabel.Location = new Point(18, 253);
            emergencyContactNameLabel.Name = "emergencyContactNameLabel";
            emergencyContactNameLabel.Size = new Size(143, 20);
            emergencyContactNameLabel.TabIndex = 21;
            emergencyContactNameLabel.Text = "Emergency contact";
            // 
            // dateOfBirthLabel
            // 
            dateOfBirthLabel.AutoSize = true;
            dateOfBirthLabel.Location = new Point(18, 163);
            dateOfBirthLabel.Name = "dateOfBirthLabel";
            dateOfBirthLabel.Size = new Size(86, 20);
            dateOfBirthLabel.TabIndex = 22;
            dateOfBirthLabel.Text = "Date of birth";
            // 
            // fullNameLabel
            // 
            firstNameLabel.AutoSize = true;
            firstNameLabel.Location = new Point(18, 72);
            firstNameLabel.Name = "firstNameLabel";
            firstNameLabel.Size = new Size(75, 20);
            firstNameLabel.TabIndex = 20;
            firstNameLabel.Text = "First name";
            lastNameLabel.AutoSize = true;
            lastNameLabel.Location = new Point(18, 117);
            lastNameLabel.Name = "lastNameLabel";
            lastNameLabel.Size = new Size(74, 20);
            lastNameLabel.TabIndex = 21;
            lastNameLabel.Text = "Last name";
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
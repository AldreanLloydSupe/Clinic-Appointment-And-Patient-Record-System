namespace Clinic_Appoinment_And_Patient_Record_System
{
    partial class Signup
    {
        private System.Windows.Forms.Label titleBar;
        private System.Windows.Forms.Panel bodyPanel;
        private System.Windows.Forms.Panel registrationPanel;
        private System.Windows.Forms.Label headingLabel;
        private System.Windows.Forms.Label personalSectionLabel;
        private System.Windows.Forms.Label accountSectionLabel;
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
            bodyPanel = new Panel();
            registrationPanel = new Panel();
            headingLabel = new Label();
            personalSectionLabel = new Label();
            firstNameLabel = new Label();
            firstNameTextBox = new TextBox();
            lastNameLabel = new Label();
            lastNameTextBox = new TextBox();
            dateOfBirthLabel = new Label();
            dateOfBirthPicker = new DateTimePicker();
            contactNumberLabel = new Label();
            contactNumberTextBox = new TextBox();
            emergencyContactNameLabel = new Label();
            emergencyContactNameTextBox = new TextBox();
            emergencyContactPhoneLabel = new Label();
            emergencyContactPhoneTextBox = new TextBox();
            accountSectionLabel = new Label();
            usernameLabel = new Label();
            usernameTextBox = new TextBox();
            passwordLabel = new Label();
            passwordTextBox = new TextBox();
            confirmPasswordLabel = new Label();
            confirmPasswordTextBox = new TextBox();
            showPasswordCheckBox = new CheckBox();
            profileNoteLabel = new Label();
            registerButton = new Button();
            backToLoginButton = new Button();
            bodyPanel.SuspendLayout();
            registrationPanel.SuspendLayout();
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
            bodyPanel.Controls.Add(registrationPanel);
            bodyPanel.Dock = DockStyle.Fill;
            bodyPanel.Location = new Point(0, 56);
            bodyPanel.Name = "bodyPanel";
            bodyPanel.Size = new Size(900, 544);
            bodyPanel.TabIndex = 0;
            //
            // registrationPanel
            //
            registrationPanel.Anchor = AnchorStyles.Top;
            registrationPanel.BackColor = Color.White;
            registrationPanel.BorderStyle = BorderStyle.FixedSingle;
            registrationPanel.Controls.Add(headingLabel);
            registrationPanel.Controls.Add(personalSectionLabel);
            registrationPanel.Controls.Add(firstNameLabel);
            registrationPanel.Controls.Add(firstNameTextBox);
            registrationPanel.Controls.Add(lastNameLabel);
            registrationPanel.Controls.Add(lastNameTextBox);
            registrationPanel.Controls.Add(dateOfBirthLabel);
            registrationPanel.Controls.Add(dateOfBirthPicker);
            registrationPanel.Controls.Add(contactNumberLabel);
            registrationPanel.Controls.Add(contactNumberTextBox);
            registrationPanel.Controls.Add(emergencyContactNameLabel);
            registrationPanel.Controls.Add(emergencyContactNameTextBox);
            registrationPanel.Controls.Add(emergencyContactPhoneLabel);
            registrationPanel.Controls.Add(emergencyContactPhoneTextBox);
            registrationPanel.Controls.Add(accountSectionLabel);
            registrationPanel.Controls.Add(usernameLabel);
            registrationPanel.Controls.Add(usernameTextBox);
            registrationPanel.Controls.Add(passwordLabel);
            registrationPanel.Controls.Add(passwordTextBox);
            registrationPanel.Controls.Add(confirmPasswordLabel);
            registrationPanel.Controls.Add(confirmPasswordTextBox);
            registrationPanel.Controls.Add(showPasswordCheckBox);
            registrationPanel.Controls.Add(profileNoteLabel);
            registrationPanel.Controls.Add(registerButton);
            registrationPanel.Controls.Add(backToLoginButton);
            registrationPanel.Location = new Point(40, 14);
            registrationPanel.Name = "registrationPanel";
            registrationPanel.Size = new Size(820, 516);
            registrationPanel.TabIndex = 0;
            //
            // headingLabel
            //
            headingLabel.AutoSize = true;
            headingLabel.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            headingLabel.ForeColor = Color.FromArgb(0, 55, 105);
            headingLabel.Location = new Point(22, 12);
            headingLabel.Name = "headingLabel";
            headingLabel.Size = new Size(313, 37);
            headingLabel.TabIndex = 0;
            headingLabel.Text = "Create a patient account";
            //
            // personalSectionLabel
            //
            personalSectionLabel.AutoSize = true;
            personalSectionLabel.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            personalSectionLabel.ForeColor = Color.FromArgb(96, 108, 122);
            personalSectionLabel.Location = new Point(24, 62);
            personalSectionLabel.Name = "personalSectionLabel";
            personalSectionLabel.Size = new Size(152, 20);
            personalSectionLabel.TabIndex = 1;
            personalSectionLabel.Text = "PERSONAL DETAILS";
            //
            // firstNameLabel
            //
            firstNameLabel.AutoSize = true;
            firstNameLabel.ForeColor = Color.FromArgb(0, 55, 105);
            firstNameLabel.Location = new Point(24, 92);
            firstNameLabel.Name = "firstNameLabel";
            firstNameLabel.Size = new Size(87, 20);
            firstNameLabel.TabIndex = 2;
            firstNameLabel.Text = "First name *";
            //
            // firstNameTextBox
            //
            firstNameTextBox.Location = new Point(24, 114);
            firstNameTextBox.MaxLength = 60;
            firstNameTextBox.Name = "firstNameTextBox";
            firstNameTextBox.Size = new Size(364, 27);
            firstNameTextBox.TabIndex = 3;
            //
            // lastNameLabel
            //
            lastNameLabel.AutoSize = true;
            lastNameLabel.ForeColor = Color.FromArgb(0, 55, 105);
            lastNameLabel.Location = new Point(24, 150);
            lastNameLabel.Name = "lastNameLabel";
            lastNameLabel.Size = new Size(86, 20);
            lastNameLabel.TabIndex = 4;
            lastNameLabel.Text = "Last name *";
            //
            // lastNameTextBox
            //
            lastNameTextBox.Location = new Point(24, 172);
            lastNameTextBox.MaxLength = 60;
            lastNameTextBox.Name = "lastNameTextBox";
            lastNameTextBox.Size = new Size(364, 27);
            lastNameTextBox.TabIndex = 5;
            //
            // dateOfBirthLabel
            //
            dateOfBirthLabel.AutoSize = true;
            dateOfBirthLabel.ForeColor = Color.FromArgb(0, 55, 105);
            dateOfBirthLabel.Location = new Point(24, 208);
            dateOfBirthLabel.Name = "dateOfBirthLabel";
            dateOfBirthLabel.Size = new Size(102, 20);
            dateOfBirthLabel.TabIndex = 6;
            dateOfBirthLabel.Text = "Date of birth *";
            //
            // dateOfBirthPicker
            //
            dateOfBirthPicker.CustomFormat = "MMMM d, yyyy";
            dateOfBirthPicker.Format = DateTimePickerFormat.Custom;
            dateOfBirthPicker.Location = new Point(24, 230);
            dateOfBirthPicker.Name = "dateOfBirthPicker";
            dateOfBirthPicker.Size = new Size(364, 27);
            dateOfBirthPicker.TabIndex = 7;
            //
            // contactNumberLabel
            //
            contactNumberLabel.AutoSize = true;
            contactNumberLabel.ForeColor = Color.FromArgb(0, 55, 105);
            contactNumberLabel.Location = new Point(24, 266);
            contactNumberLabel.Name = "contactNumberLabel";
            contactNumberLabel.Size = new Size(126, 20);
            contactNumberLabel.TabIndex = 8;
            contactNumberLabel.Text = "Contact number *";
            //
            // contactNumberTextBox
            //
            contactNumberTextBox.Location = new Point(24, 288);
            contactNumberTextBox.MaxLength = 20;
            contactNumberTextBox.Name = "contactNumberTextBox";
            contactNumberTextBox.PlaceholderText = "e.g. 0917 123 4567";
            contactNumberTextBox.Size = new Size(364, 27);
            contactNumberTextBox.TabIndex = 9;
            //
            // emergencyContactNameLabel
            //
            emergencyContactNameLabel.AutoSize = true;
            emergencyContactNameLabel.ForeColor = Color.FromArgb(0, 55, 105);
            emergencyContactNameLabel.Location = new Point(24, 324);
            emergencyContactNameLabel.Name = "emergencyContactNameLabel";
            emergencyContactNameLabel.Size = new Size(145, 20);
            emergencyContactNameLabel.TabIndex = 10;
            emergencyContactNameLabel.Text = "Emergency contact *";
            //
            // emergencyContactNameTextBox
            //
            emergencyContactNameTextBox.Location = new Point(24, 346);
            emergencyContactNameTextBox.MaxLength = 100;
            emergencyContactNameTextBox.Name = "emergencyContactNameTextBox";
            emergencyContactNameTextBox.PlaceholderText = "Full name";
            emergencyContactNameTextBox.Size = new Size(364, 27);
            emergencyContactNameTextBox.TabIndex = 11;
            //
            // emergencyContactPhoneLabel
            //
            emergencyContactPhoneLabel.AutoSize = true;
            emergencyContactPhoneLabel.ForeColor = Color.FromArgb(0, 55, 105);
            emergencyContactPhoneLabel.Location = new Point(24, 382);
            emergencyContactPhoneLabel.Name = "emergencyContactPhoneLabel";
            emergencyContactPhoneLabel.Size = new Size(138, 20);
            emergencyContactPhoneLabel.TabIndex = 12;
            emergencyContactPhoneLabel.Text = "Emergency phone *";
            //
            // emergencyContactPhoneTextBox
            //
            emergencyContactPhoneTextBox.Location = new Point(24, 404);
            emergencyContactPhoneTextBox.MaxLength = 20;
            emergencyContactPhoneTextBox.Name = "emergencyContactPhoneTextBox";
            emergencyContactPhoneTextBox.Size = new Size(364, 27);
            emergencyContactPhoneTextBox.TabIndex = 13;
            //
            // accountSectionLabel
            //
            accountSectionLabel.AutoSize = true;
            accountSectionLabel.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            accountSectionLabel.ForeColor = Color.FromArgb(96, 108, 122);
            accountSectionLabel.Location = new Point(428, 62);
            accountSectionLabel.Name = "accountSectionLabel";
            accountSectionLabel.Size = new Size(81, 20);
            accountSectionLabel.TabIndex = 14;
            accountSectionLabel.Text = "ACCOUNT";
            //
            // usernameLabel
            //
            usernameLabel.AutoSize = true;
            usernameLabel.ForeColor = Color.FromArgb(0, 55, 105);
            usernameLabel.Location = new Point(428, 92);
            usernameLabel.Name = "usernameLabel";
            usernameLabel.Size = new Size(56, 20);
            usernameLabel.TabIndex = 15;
            usernameLabel.Text = "Email *";
            //
            // usernameTextBox
            //
            usernameTextBox.Location = new Point(428, 114);
            usernameTextBox.MaxLength = 100;
            usernameTextBox.Name = "usernameTextBox";
            usernameTextBox.PlaceholderText = "name@example.com";
            usernameTextBox.Size = new Size(364, 27);
            usernameTextBox.TabIndex = 16;
            //
            // passwordLabel
            //
            passwordLabel.AutoSize = true;
            passwordLabel.ForeColor = Color.FromArgb(0, 55, 105);
            passwordLabel.Location = new Point(428, 150);
            passwordLabel.Name = "passwordLabel";
            passwordLabel.Size = new Size(81, 20);
            passwordLabel.TabIndex = 17;
            passwordLabel.Text = "Password *";
            //
            // passwordTextBox
            //
            passwordTextBox.Location = new Point(428, 172);
            passwordTextBox.MaxLength = 128;
            passwordTextBox.Name = "passwordTextBox";
            passwordTextBox.Size = new Size(364, 27);
            passwordTextBox.TabIndex = 18;
            passwordTextBox.UseSystemPasswordChar = true;
            //
            // confirmPasswordLabel
            //
            confirmPasswordLabel.AutoSize = true;
            confirmPasswordLabel.ForeColor = Color.FromArgb(0, 55, 105);
            confirmPasswordLabel.Location = new Point(428, 208);
            confirmPasswordLabel.Name = "confirmPasswordLabel";
            confirmPasswordLabel.Size = new Size(140, 20);
            confirmPasswordLabel.TabIndex = 19;
            confirmPasswordLabel.Text = "Confirm password *";
            //
            // confirmPasswordTextBox
            //
            confirmPasswordTextBox.Location = new Point(428, 230);
            confirmPasswordTextBox.MaxLength = 128;
            confirmPasswordTextBox.Name = "confirmPasswordTextBox";
            confirmPasswordTextBox.Size = new Size(364, 27);
            confirmPasswordTextBox.TabIndex = 20;
            confirmPasswordTextBox.UseSystemPasswordChar = true;
            //
            // showPasswordCheckBox
            //
            showPasswordCheckBox.AutoSize = true;
            showPasswordCheckBox.ForeColor = Color.FromArgb(53, 65, 77);
            showPasswordCheckBox.Location = new Point(428, 266);
            showPasswordCheckBox.Name = "showPasswordCheckBox";
            showPasswordCheckBox.Size = new Size(141, 24);
            showPasswordCheckBox.TabIndex = 21;
            showPasswordCheckBox.Text = "Show passwords";
            showPasswordCheckBox.UseVisualStyleBackColor = true;
            //
            // profileNoteLabel
            //
            profileNoteLabel.ForeColor = Color.FromArgb(96, 108, 122);
            profileNoteLabel.Location = new Point(428, 306);
            profileNoteLabel.Name = "profileNoteLabel";
            profileNoteLabel.Size = new Size(364, 66);
            profileNoteLabel.TabIndex = 22;
            profileNoteLabel.Text = "Fields marked * are required. You sign in with your email address and the password you choose here.";
            //
            // registerButton
            //
            registerButton.BackColor = Color.FromArgb(21, 78, 121);
            registerButton.FlatAppearance.BorderSize = 0;
            registerButton.FlatStyle = FlatStyle.Flat;
            registerButton.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            registerButton.ForeColor = Color.White;
            registerButton.Location = new Point(428, 452);
            registerButton.Name = "registerButton";
            registerButton.Size = new Size(200, 44);
            registerButton.TabIndex = 23;
            registerButton.Text = "Create account";
            registerButton.UseVisualStyleBackColor = false;
            registerButton.Click += registerButton_Click;
            //
            // backToLoginButton
            //
            backToLoginButton.BackColor = Color.White;
            backToLoginButton.FlatAppearance.BorderColor = Color.FromArgb(218, 225, 232);
            backToLoginButton.FlatStyle = FlatStyle.Flat;
            backToLoginButton.ForeColor = Color.FromArgb(0, 55, 105);
            backToLoginButton.Location = new Point(636, 452);
            backToLoginButton.Name = "backToLoginButton";
            backToLoginButton.Size = new Size(156, 44);
            backToLoginButton.TabIndex = 24;
            backToLoginButton.Text = "Back to login";
            backToLoginButton.UseVisualStyleBackColor = false;
            //
            // Signup
            //
            AcceptButton = registerButton;
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(241, 243, 246);
            CancelButton = backToLoginButton;
            ClientSize = new Size(900, 600);
            Controls.Add(bodyPanel);
            Controls.Add(titleBar);
            Font = new Font("Segoe UI", 9F);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Margin = new Padding(3, 4, 3, 4);
            MaximizeBox = false;
            Name = "Signup";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Family Care Clinic - Create Patient Account";
            bodyPanel.ResumeLayout(false);
            registrationPanel.ResumeLayout(false);
            registrationPanel.PerformLayout();
            ResumeLayout(false);
        }

        #endregion
    }
}

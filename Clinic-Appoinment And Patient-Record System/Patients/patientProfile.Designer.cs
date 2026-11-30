namespace Clinic_Appoinment_And_Patient_Record_System.Patients
{
    partial class patientProfile
    {
        private Panel headerPanel;
        private Label titleLabel;
        private Label welcomeLabel;
        private Panel sidebarPanel;
        private Button dashboardButton;
        private Button bookAppointmentButton;
        private Button myAppointmentsButton;
        private Button myProfileButton;
        private Button logoutButton;
        private Panel contentPanel;
        private Panel profilePanel;
        private Label profileTitleLabel;
        private Label patientNumberLabel;
        private Label fullNameLabel;
        private Label dateOfBirthLabel;
        private Label contactNumberLabel;
        private Label emergencyContactLabel;
        private Label allergiesLabel;
        private Label consentLabel;
        private TextBox patientNumberTextBox;
        private TextBox fullNameTextBox;
        private DateTimePicker dateOfBirthPicker;
        private TextBox contactNumberTextBox;
        private TextBox emergencyContactTextBox;
        private TextBox allergiesTextBox;
        private CheckBox consentCheckBox;
        private Button saveChangesButton;
        private Button changePasswordButton;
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
            headerPanel = new Panel();
            welcomeLabel = new Label();
            titleLabel = new Label();
            sidebarPanel = new Panel();
            logoutButton = new Button();
            myProfileButton = new Button();
            myAppointmentsButton = new Button();
            bookAppointmentButton = new Button();
            dashboardButton = new Button();
            contentPanel = new Panel();
            profilePanel = new Panel();
            changePasswordButton = new Button();
            saveChangesButton = new Button();
            consentCheckBox = new CheckBox();
            consentLabel = new Label();
            allergiesTextBox = new TextBox();
            allergiesLabel = new Label();
            emergencyContactTextBox = new TextBox();
            emergencyContactLabel = new Label();
            contactNumberTextBox = new TextBox();
            contactNumberLabel = new Label();
            dateOfBirthPicker = new DateTimePicker();
            dateOfBirthLabel = new Label();
            fullNameTextBox = new TextBox();
            fullNameLabel = new Label();
            patientNumberTextBox = new TextBox();
            patientNumberLabel = new Label();
            profileTitleLabel = new Label();
            headerPanel.SuspendLayout();
            sidebarPanel.SuspendLayout();
            contentPanel.SuspendLayout();
            profilePanel.SuspendLayout();
            SuspendLayout();
            // headerPanel
            headerPanel.BackColor = Color.FromArgb(35, 83, 125);
            headerPanel.Controls.Add(welcomeLabel);
            headerPanel.Controls.Add(titleLabel);
            headerPanel.Dock = DockStyle.Top;
            headerPanel.Location = new Point(0, 0);
            headerPanel.Name = "headerPanel";
            headerPanel.Size = new Size(1000, 45);
            headerPanel.TabIndex = 0;
            // welcomeLabel
            welcomeLabel.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            welcomeLabel.AutoSize = true;
            welcomeLabel.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            welcomeLabel.ForeColor = Color.White;
            welcomeLabel.Location = new Point(784, 12);
            welcomeLabel.Name = "welcomeLabel";
            welcomeLabel.Size = new Size(188, 15);
            welcomeLabel.TabIndex = 1;
            welcomeLabel.Text = "Welcome, Sample Patient A";
            // titleLabel
            titleLabel.AutoSize = true;
            titleLabel.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            titleLabel.ForeColor = Color.White;
            titleLabel.Location = new Point(13, 12);
            titleLabel.Name = "titleLabel";
            titleLabel.Size = new Size(126, 15);
            titleLabel.TabIndex = 0;
            titleLabel.Text = "Patient - My Profile";
            // sidebarPanel
            sidebarPanel.BackColor = Color.FromArgb(25, 63, 96);
            sidebarPanel.Controls.Add(logoutButton);
            sidebarPanel.Controls.Add(myProfileButton);
            sidebarPanel.Controls.Add(myAppointmentsButton);
            sidebarPanel.Controls.Add(bookAppointmentButton);
            sidebarPanel.Controls.Add(dashboardButton);
            sidebarPanel.Dock = DockStyle.Left;
            sidebarPanel.Location = new Point(0, 45);
            sidebarPanel.Name = "sidebarPanel";
            sidebarPanel.Size = new Size(175, 589);
            sidebarPanel.TabIndex = 1;
            // dashboardButton
            dashboardButton.FlatAppearance.BorderSize = 0;
            dashboardButton.FlatStyle = FlatStyle.Flat;
            dashboardButton.ForeColor = Color.White;
            dashboardButton.Location = new Point(0, 0);
            dashboardButton.Name = "dashboardButton";
            dashboardButton.Size = new Size(175, 57);
            dashboardButton.TabIndex = 0;
            dashboardButton.Text = "Dashboard";
            dashboardButton.TextAlign = ContentAlignment.MiddleLeft;
            dashboardButton.UseVisualStyleBackColor = true;
            // bookAppointmentButton
            bookAppointmentButton.FlatAppearance.BorderSize = 0;
            bookAppointmentButton.FlatStyle = FlatStyle.Flat;
            bookAppointmentButton.ForeColor = Color.White;
            bookAppointmentButton.Location = new Point(0, 57);
            bookAppointmentButton.Name = "bookAppointmentButton";
            bookAppointmentButton.Size = new Size(175, 57);
            bookAppointmentButton.TabIndex = 1;
            bookAppointmentButton.Text = "Book Appointment";
            bookAppointmentButton.TextAlign = ContentAlignment.MiddleLeft;
            bookAppointmentButton.UseVisualStyleBackColor = true;
            // myAppointmentsButton
            myAppointmentsButton.FlatAppearance.BorderSize = 0;
            myAppointmentsButton.FlatStyle = FlatStyle.Flat;
            myAppointmentsButton.ForeColor = Color.White;
            myAppointmentsButton.Location = new Point(0, 115);
            myAppointmentsButton.Name = "myAppointmentsButton";
            myAppointmentsButton.Size = new Size(175, 57);
            myAppointmentsButton.TabIndex = 2;
            myAppointmentsButton.Text = "My Appointments";
            myAppointmentsButton.TextAlign = ContentAlignment.MiddleLeft;
            myAppointmentsButton.UseVisualStyleBackColor = true;
            // myProfileButton
            myProfileButton.BackColor = Color.FromArgb(35, 83, 125);
            myProfileButton.FlatAppearance.BorderSize = 0;
            myProfileButton.FlatStyle = FlatStyle.Flat;
            myProfileButton.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            myProfileButton.ForeColor = Color.White;
            myProfileButton.Location = new Point(0, 172);
            myProfileButton.Name = "myProfileButton";
            myProfileButton.Size = new Size(175, 57);
            myProfileButton.TabIndex = 3;
            myProfileButton.Text = "My Profile";
            myProfileButton.TextAlign = ContentAlignment.MiddleLeft;
            myProfileButton.UseVisualStyleBackColor = false;
            // logoutButton
            logoutButton.FlatAppearance.BorderSize = 0;
            logoutButton.FlatStyle = FlatStyle.Flat;
            logoutButton.ForeColor = Color.White;
            logoutButton.Location = new Point(0, 229);
            logoutButton.Name = "logoutButton";
            logoutButton.Size = new Size(175, 57);
            logoutButton.TabIndex = 4;
            logoutButton.Text = "Logout";
            logoutButton.TextAlign = ContentAlignment.MiddleLeft;
            logoutButton.UseVisualStyleBackColor = true;
            // contentPanel
            contentPanel.BackColor = Color.FromArgb(241, 243, 246);
            contentPanel.Controls.Add(profilePanel);
            contentPanel.Dock = DockStyle.Fill;
            contentPanel.Location = new Point(175, 45);
            contentPanel.Name = "contentPanel";
            contentPanel.Padding = new Padding(12);
            contentPanel.Size = new Size(825, 589);
            contentPanel.TabIndex = 2;
            // profilePanel
            profilePanel.BackColor = Color.White;
            profilePanel.BorderStyle = BorderStyle.FixedSingle;
            profilePanel.Controls.Add(changePasswordButton);
            profilePanel.Controls.Add(saveChangesButton);
            profilePanel.Controls.Add(consentCheckBox);
            profilePanel.Controls.Add(consentLabel);
            profilePanel.Controls.Add(allergiesTextBox);
            profilePanel.Controls.Add(allergiesLabel);
            profilePanel.Controls.Add(emergencyContactTextBox);
            profilePanel.Controls.Add(emergencyContactLabel);
            profilePanel.Controls.Add(contactNumberTextBox);
            profilePanel.Controls.Add(contactNumberLabel);
            profilePanel.Controls.Add(dateOfBirthPicker);
            profilePanel.Controls.Add(dateOfBirthLabel);
            profilePanel.Controls.Add(fullNameTextBox);
            profilePanel.Controls.Add(fullNameLabel);
            profilePanel.Controls.Add(patientNumberTextBox);
            profilePanel.Controls.Add(patientNumberLabel);
            profilePanel.Controls.Add(profileTitleLabel);
            profilePanel.Dock = DockStyle.Fill;
            profilePanel.Location = new Point(12, 12);
            profilePanel.Name = "profilePanel";
            profilePanel.Padding = new Padding(10);
            profilePanel.Size = new Size(801, 565);
            profilePanel.TabIndex = 0;
            // profileTitleLabel
            profileTitleLabel.AutoSize = true;
            profileTitleLabel.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            profileTitleLabel.ForeColor = Color.FromArgb(0, 55, 105);
            profileTitleLabel.Location = new Point(10, 12);
            profileTitleLabel.Name = "profileTitleLabel";
            profileTitleLabel.Size = new Size(63, 15);
            profileTitleLabel.TabIndex = 0;
            profileTitleLabel.Text = "My details";
            // patientNumberLabel
            patientNumberLabel.AutoSize = true;
            patientNumberLabel.ForeColor = Color.FromArgb(0, 55, 105);
            patientNumberLabel.Location = new Point(10, 46);
            patientNumberLabel.Name = "patientNumberLabel";
            patientNumberLabel.Size = new Size(66, 15);
            patientNumberLabel.TabIndex = 1;
            patientNumberLabel.Text = "Patient No.";
            // patientNumberTextBox
            patientNumberTextBox.Location = new Point(130, 42);
            patientNumberTextBox.Name = "patientNumberTextBox";
            patientNumberTextBox.Size = new Size(690, 23);
            patientNumberTextBox.TabIndex = 2;
            patientNumberTextBox.Text = "P-0001";
            // fullNameLabel
            fullNameLabel.AutoSize = true;
            fullNameLabel.ForeColor = Color.FromArgb(0, 55, 105);
            fullNameLabel.Location = new Point(10, 80);
            fullNameLabel.Name = "fullNameLabel";
            fullNameLabel.Size = new Size(58, 15);
            fullNameLabel.TabIndex = 3;
            fullNameLabel.Text = "Full name";
            // fullNameTextBox
            fullNameTextBox.Location = new Point(130, 76);
            fullNameTextBox.Name = "fullNameTextBox";
            fullNameTextBox.Size = new Size(690, 23);
            fullNameTextBox.TabIndex = 4;
            // dateOfBirthLabel
            dateOfBirthLabel.AutoSize = true;
            dateOfBirthLabel.ForeColor = Color.FromArgb(0, 55, 105);
            dateOfBirthLabel.Location = new Point(10, 114);
            dateOfBirthLabel.Name = "dateOfBirthLabel";
            dateOfBirthLabel.Size = new Size(72, 15);
            dateOfBirthLabel.TabIndex = 5;
            dateOfBirthLabel.Text = "Date of birth";
            // dateOfBirthPicker
            dateOfBirthPicker.Format = DateTimePickerFormat.Custom;
            dateOfBirthPicker.CustomFormat = "MM/dd/yyyy";
            dateOfBirthPicker.Location = new Point(130, 110);
            dateOfBirthPicker.Name = "dateOfBirthPicker";
            dateOfBirthPicker.Size = new Size(690, 23);
            dateOfBirthPicker.TabIndex = 6;
            // contactNumberLabel
            contactNumberLabel.AutoSize = true;
            contactNumberLabel.ForeColor = Color.FromArgb(0, 55, 105);
            contactNumberLabel.Location = new Point(10, 148);
            contactNumberLabel.Name = "contactNumberLabel";
            contactNumberLabel.Size = new Size(89, 15);
            contactNumberLabel.TabIndex = 7;
            contactNumberLabel.Text = "Contact number";
            // contactNumberTextBox
            contactNumberTextBox.Location = new Point(130, 144);
            contactNumberTextBox.Name = "contactNumberTextBox";
            contactNumberTextBox.Size = new Size(690, 23);
            contactNumberTextBox.TabIndex = 8;
            // emergencyContactLabel
            emergencyContactLabel.AutoSize = true;
            emergencyContactLabel.ForeColor = Color.FromArgb(0, 55, 105);
            emergencyContactLabel.Location = new Point(10, 182);
            emergencyContactLabel.Name = "emergencyContactLabel";
            emergencyContactLabel.Size = new Size(102, 15);
            emergencyContactLabel.TabIndex = 9;
            emergencyContactLabel.Text = "Emergency contact";
            // emergencyContactTextBox
            emergencyContactTextBox.Location = new Point(130, 178);
            emergencyContactTextBox.Name = "emergencyContactTextBox";
            emergencyContactTextBox.Size = new Size(690, 23);
            emergencyContactTextBox.TabIndex = 10;
            // allergiesLabel
            allergiesLabel.AutoSize = true;
            allergiesLabel.ForeColor = Color.FromArgb(0, 55, 105);
            allergiesLabel.Location = new Point(10, 216);
            allergiesLabel.Name = "allergiesLabel";
            allergiesLabel.Size = new Size(51, 15);
            allergiesLabel.TabIndex = 11;
            allergiesLabel.Text = "Allergies";
            // allergiesTextBox
            allergiesTextBox.Location = new Point(130, 212);
            allergiesTextBox.Multiline = true;
            allergiesTextBox.Name = "allergiesTextBox";
            allergiesTextBox.ScrollBars = ScrollBars.Vertical;
            allergiesTextBox.Size = new Size(690, 60);
            allergiesTextBox.TabIndex = 12;
            // consentLabel
            consentLabel.AutoSize = true;
            consentLabel.ForeColor = Color.FromArgb(0, 55, 105);
            consentLabel.Location = new Point(10, 292);
            consentLabel.Name = "consentLabel";
            consentLabel.Size = new Size(77, 15);
            consentLabel.TabIndex = 13;
            consentLabel.Text = "Consent given";
            // consentCheckBox
            consentCheckBox.AutoSize = true;
            consentCheckBox.Checked = true;
            consentCheckBox.CheckState = CheckState.Checked;
            consentCheckBox.Location = new Point(130, 289);
            consentCheckBox.Name = "consentCheckBox";
            consentCheckBox.Size = new Size(15, 14);
            consentCheckBox.TabIndex = 14;
            consentCheckBox.UseVisualStyleBackColor = true;
            // saveChangesButton
            saveChangesButton.BackColor = Color.FromArgb(35, 83, 125);
            saveChangesButton.FlatAppearance.BorderSize = 0;
            saveChangesButton.FlatStyle = FlatStyle.Flat;
            saveChangesButton.ForeColor = Color.White;
            saveChangesButton.Location = new Point(10, 324);
            saveChangesButton.Name = "saveChangesButton";
            saveChangesButton.Size = new Size(107, 30);
            saveChangesButton.TabIndex = 15;
            saveChangesButton.Text = "Save changes";
            saveChangesButton.UseVisualStyleBackColor = false;
            saveChangesButton.Click += saveChangesButton_Click;
            // changePasswordButton
            changePasswordButton.FlatStyle = FlatStyle.Flat;
            changePasswordButton.ForeColor = Color.FromArgb(0, 55, 105);
            changePasswordButton.Location = new Point(125, 324);
            changePasswordButton.Name = "changePasswordButton";
            changePasswordButton.Size = new Size(132, 30);
            changePasswordButton.TabIndex = 16;
            changePasswordButton.Text = "Change password";
            changePasswordButton.UseVisualStyleBackColor = true;
            changePasswordButton.Click += changePasswordButton_Click;
            // form
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1000, 634);
            Controls.Add(contentPanel);
            Controls.Add(sidebarPanel);
            Controls.Add(headerPanel);
            MinimumSize = new Size(850, 550);
            Name = "patientProfile";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Patient - My Profile";
            headerPanel.ResumeLayout(false);
            headerPanel.PerformLayout();
            sidebarPanel.ResumeLayout(false);
            contentPanel.ResumeLayout(false);
            profilePanel.ResumeLayout(false);
            profilePanel.PerformLayout();
            ResumeLayout(false);
        }

        #endregion
    }
}
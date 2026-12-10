namespace Clinic_Appoinment_And_Patient_Record_System.Patients
{
    partial class patientProfile
    {
        private System.ComponentModel.IContainer components = null;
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
        private TextBox patientNumberTextBox;
        private Label firstNameLabel;
        private TextBox firstNameTextBox;
        private Label lastNameLabel;
        private TextBox lastNameTextBox;
        private Label dateOfBirthLabel;
        private DateTimePicker dateOfBirthPicker;
        private Label phoneLabel;
        private TextBox phoneTextBox;
        private Label emailLabel;
        private TextBox emailTextBox;
        private Label emergencyContactLabel;
        private TextBox emergencyContactTextBox;
        private Label emergencyPhoneLabel;
        private TextBox emergencyPhoneTextBox;
        private CheckBox consentCheckBox;
        private Label medicalTitleLabel;
        private Label allergiesLabel;
        private TextBox allergiesTextBox;
        private Label medicalHistoryLabel;
        private TextBox medicalHistoryTextBox;
        private Label medicalNoteLabel;
        private Button saveChangesButton;
        private Button resetButton;
        private Button changePasswordButton;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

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
            profileTitleLabel = new Label();
            patientNumberLabel = new Label();
            patientNumberTextBox = new TextBox();
            firstNameLabel = new Label();
            firstNameTextBox = new TextBox();
            lastNameLabel = new Label();
            lastNameTextBox = new TextBox();
            dateOfBirthLabel = new Label();
            dateOfBirthPicker = new DateTimePicker();
            phoneLabel = new Label();
            phoneTextBox = new TextBox();
            emailLabel = new Label();
            emailTextBox = new TextBox();
            emergencyContactLabel = new Label();
            emergencyContactTextBox = new TextBox();
            emergencyPhoneLabel = new Label();
            emergencyPhoneTextBox = new TextBox();
            consentCheckBox = new CheckBox();
            medicalTitleLabel = new Label();
            allergiesLabel = new Label();
            allergiesTextBox = new TextBox();
            medicalHistoryLabel = new Label();
            medicalHistoryTextBox = new TextBox();
            medicalNoteLabel = new Label();
            saveChangesButton = new Button();
            resetButton = new Button();
            changePasswordButton = new Button();
            headerPanel.SuspendLayout();
            sidebarPanel.SuspendLayout();
            contentPanel.SuspendLayout();
            profilePanel.SuspendLayout();
            SuspendLayout();
            //
            // headerPanel
            //
            headerPanel.BackColor = Color.FromArgb(35, 83, 125);
            headerPanel.Controls.Add(welcomeLabel);
            headerPanel.Controls.Add(titleLabel);
            headerPanel.Dock = DockStyle.Top;
            headerPanel.Location = new Point(0, 0);
            headerPanel.Name = "headerPanel";
            headerPanel.Padding = new Padding(20, 0, 20, 0);
            headerPanel.Size = new Size(1100, 64);
            headerPanel.TabIndex = 2;
            //
            // welcomeLabel
            //
            welcomeLabel.Dock = DockStyle.Right;
            welcomeLabel.Font = new Font("Segoe UI", 10F);
            welcomeLabel.ForeColor = Color.White;
            welcomeLabel.Location = new Point(660, 0);
            welcomeLabel.Name = "welcomeLabel";
            welcomeLabel.Size = new Size(420, 64);
            welcomeLabel.TabIndex = 1;
            welcomeLabel.Text = "Welcome";
            welcomeLabel.TextAlign = ContentAlignment.MiddleRight;
            //
            // titleLabel
            //
            titleLabel.Dock = DockStyle.Left;
            titleLabel.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            titleLabel.ForeColor = Color.White;
            titleLabel.Location = new Point(20, 0);
            titleLabel.Name = "titleLabel";
            titleLabel.Size = new Size(400, 64);
            titleLabel.TabIndex = 0;
            titleLabel.Text = "My Profile";
            titleLabel.TextAlign = ContentAlignment.MiddleLeft;
            //
            // sidebarPanel
            //
            sidebarPanel.BackColor = Color.FromArgb(25, 63, 96);
            sidebarPanel.Controls.Add(logoutButton);
            sidebarPanel.Controls.Add(myProfileButton);
            sidebarPanel.Controls.Add(myAppointmentsButton);
            sidebarPanel.Controls.Add(bookAppointmentButton);
            sidebarPanel.Controls.Add(dashboardButton);
            sidebarPanel.Dock = DockStyle.Left;
            sidebarPanel.Location = new Point(0, 64);
            sidebarPanel.Name = "sidebarPanel";
            sidebarPanel.Padding = new Padding(0, 12, 0, 12);
            sidebarPanel.Size = new Size(220, 596);
            sidebarPanel.TabIndex = 1;
            //
            // logoutButton
            //
            logoutButton.BackColor = Color.FromArgb(19, 50, 77);
            logoutButton.Dock = DockStyle.Bottom;
            logoutButton.FlatAppearance.BorderSize = 0;
            logoutButton.FlatStyle = FlatStyle.Flat;
            logoutButton.Font = new Font("Segoe UI", 10F);
            logoutButton.ForeColor = Color.White;
            logoutButton.Location = new Point(0, 536);
            logoutButton.Name = "logoutButton";
            logoutButton.Size = new Size(220, 48);
            logoutButton.TabIndex = 4;
            logoutButton.Text = "Log out";
            logoutButton.UseVisualStyleBackColor = false;
            //
            // myProfileButton
            //
            myProfileButton.BackColor = Color.FromArgb(35, 83, 125);
            myProfileButton.Dock = DockStyle.Top;
            myProfileButton.FlatAppearance.BorderSize = 0;
            myProfileButton.FlatStyle = FlatStyle.Flat;
            myProfileButton.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            myProfileButton.ForeColor = Color.White;
            myProfileButton.Location = new Point(0, 168);
            myProfileButton.Name = "myProfileButton";
            myProfileButton.Padding = new Padding(16, 0, 0, 0);
            myProfileButton.Size = new Size(220, 52);
            myProfileButton.TabIndex = 3;
            myProfileButton.Text = "My Profile";
            myProfileButton.TextAlign = ContentAlignment.MiddleLeft;
            myProfileButton.UseVisualStyleBackColor = false;
            //
            // myAppointmentsButton
            //
            myAppointmentsButton.BackColor = Color.FromArgb(25, 63, 96);
            myAppointmentsButton.Dock = DockStyle.Top;
            myAppointmentsButton.FlatAppearance.BorderSize = 0;
            myAppointmentsButton.FlatStyle = FlatStyle.Flat;
            myAppointmentsButton.Font = new Font("Segoe UI", 10F);
            myAppointmentsButton.ForeColor = Color.White;
            myAppointmentsButton.Location = new Point(0, 116);
            myAppointmentsButton.Name = "myAppointmentsButton";
            myAppointmentsButton.Padding = new Padding(16, 0, 0, 0);
            myAppointmentsButton.Size = new Size(220, 52);
            myAppointmentsButton.TabIndex = 2;
            myAppointmentsButton.Text = "My Appointments";
            myAppointmentsButton.TextAlign = ContentAlignment.MiddleLeft;
            myAppointmentsButton.UseVisualStyleBackColor = false;
            //
            // bookAppointmentButton
            //
            bookAppointmentButton.BackColor = Color.FromArgb(25, 63, 96);
            bookAppointmentButton.Dock = DockStyle.Top;
            bookAppointmentButton.FlatAppearance.BorderSize = 0;
            bookAppointmentButton.FlatStyle = FlatStyle.Flat;
            bookAppointmentButton.Font = new Font("Segoe UI", 10F);
            bookAppointmentButton.ForeColor = Color.White;
            bookAppointmentButton.Location = new Point(0, 64);
            bookAppointmentButton.Name = "bookAppointmentButton";
            bookAppointmentButton.Padding = new Padding(16, 0, 0, 0);
            bookAppointmentButton.Size = new Size(220, 52);
            bookAppointmentButton.TabIndex = 1;
            bookAppointmentButton.Text = "Book Appointment";
            bookAppointmentButton.TextAlign = ContentAlignment.MiddleLeft;
            bookAppointmentButton.UseVisualStyleBackColor = false;
            //
            // dashboardButton
            //
            dashboardButton.BackColor = Color.FromArgb(25, 63, 96);
            dashboardButton.Dock = DockStyle.Top;
            dashboardButton.FlatAppearance.BorderSize = 0;
            dashboardButton.FlatStyle = FlatStyle.Flat;
            dashboardButton.Font = new Font("Segoe UI", 10F);
            dashboardButton.ForeColor = Color.White;
            dashboardButton.Location = new Point(0, 12);
            dashboardButton.Name = "dashboardButton";
            dashboardButton.Padding = new Padding(16, 0, 0, 0);
            dashboardButton.Size = new Size(220, 52);
            dashboardButton.TabIndex = 0;
            dashboardButton.Text = "Dashboard";
            dashboardButton.TextAlign = ContentAlignment.MiddleLeft;
            dashboardButton.UseVisualStyleBackColor = false;
            //
            // contentPanel
            //
            contentPanel.BackColor = Color.FromArgb(241, 243, 246);
            contentPanel.Controls.Add(profilePanel);
            contentPanel.Dock = DockStyle.Fill;
            contentPanel.Location = new Point(220, 64);
            contentPanel.Name = "contentPanel";
            contentPanel.Padding = new Padding(16);
            contentPanel.Size = new Size(880, 596);
            contentPanel.TabIndex = 0;
            //
            // profilePanel
            //
            profilePanel.AutoScroll = true;
            profilePanel.BackColor = Color.White;
            profilePanel.BorderStyle = BorderStyle.FixedSingle;
            profilePanel.Controls.Add(profileTitleLabel);
            profilePanel.Controls.Add(patientNumberLabel);
            profilePanel.Controls.Add(patientNumberTextBox);
            profilePanel.Controls.Add(firstNameLabel);
            profilePanel.Controls.Add(firstNameTextBox);
            profilePanel.Controls.Add(lastNameLabel);
            profilePanel.Controls.Add(lastNameTextBox);
            profilePanel.Controls.Add(dateOfBirthLabel);
            profilePanel.Controls.Add(dateOfBirthPicker);
            profilePanel.Controls.Add(phoneLabel);
            profilePanel.Controls.Add(phoneTextBox);
            profilePanel.Controls.Add(emailLabel);
            profilePanel.Controls.Add(emailTextBox);
            profilePanel.Controls.Add(emergencyContactLabel);
            profilePanel.Controls.Add(emergencyContactTextBox);
            profilePanel.Controls.Add(emergencyPhoneLabel);
            profilePanel.Controls.Add(emergencyPhoneTextBox);
            profilePanel.Controls.Add(consentCheckBox);
            profilePanel.Controls.Add(medicalTitleLabel);
            profilePanel.Controls.Add(allergiesLabel);
            profilePanel.Controls.Add(allergiesTextBox);
            profilePanel.Controls.Add(medicalHistoryLabel);
            profilePanel.Controls.Add(medicalHistoryTextBox);
            profilePanel.Controls.Add(medicalNoteLabel);
            profilePanel.Controls.Add(saveChangesButton);
            profilePanel.Controls.Add(resetButton);
            profilePanel.Controls.Add(changePasswordButton);
            profilePanel.Dock = DockStyle.Fill;
            profilePanel.Location = new Point(16, 16);
            profilePanel.Name = "profilePanel";
            profilePanel.Size = new Size(848, 564);
            profilePanel.TabIndex = 0;
            //
            // profileTitleLabel
            //
            profileTitleLabel.AutoSize = true;
            profileTitleLabel.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            profileTitleLabel.ForeColor = Color.FromArgb(0, 55, 105);
            profileTitleLabel.Location = new Point(20, 14);
            profileTitleLabel.Name = "profileTitleLabel";
            profileTitleLabel.Size = new Size(176, 25);
            profileTitleLabel.TabIndex = 0;
            profileTitleLabel.Text = "Personal information";
            //
            // patientNumberLabel
            //
            patientNumberLabel.ForeColor = Color.FromArgb(0, 55, 105);
            patientNumberLabel.Location = new Point(20, 52);
            patientNumberLabel.Name = "patientNumberLabel";
            patientNumberLabel.Size = new Size(160, 27);
            patientNumberLabel.TabIndex = 1;
            patientNumberLabel.Text = "Patient No.";
            patientNumberLabel.TextAlign = ContentAlignment.MiddleLeft;
            //
            // patientNumberTextBox
            //
            patientNumberTextBox.BackColor = Color.FromArgb(241, 243, 246);
            patientNumberTextBox.Location = new Point(185, 52);
            patientNumberTextBox.Name = "patientNumberTextBox";
            patientNumberTextBox.ReadOnly = true;
            patientNumberTextBox.Size = new Size(260, 27);
            patientNumberTextBox.TabIndex = 2;
            patientNumberTextBox.TabStop = false;
            //
            // firstNameLabel
            //
            firstNameLabel.ForeColor = Color.FromArgb(0, 55, 105);
            firstNameLabel.Location = new Point(20, 94);
            firstNameLabel.Name = "firstNameLabel";
            firstNameLabel.Size = new Size(160, 27);
            firstNameLabel.TabIndex = 3;
            firstNameLabel.Text = "First name *";
            firstNameLabel.TextAlign = ContentAlignment.MiddleLeft;
            //
            // firstNameTextBox
            //
            firstNameTextBox.Location = new Point(185, 94);
            firstNameTextBox.MaxLength = 60;
            firstNameTextBox.Name = "firstNameTextBox";
            firstNameTextBox.Size = new Size(260, 27);
            firstNameTextBox.TabIndex = 4;
            //
            // lastNameLabel
            //
            lastNameLabel.ForeColor = Color.FromArgb(0, 55, 105);
            lastNameLabel.Location = new Point(20, 136);
            lastNameLabel.Name = "lastNameLabel";
            lastNameLabel.Size = new Size(160, 27);
            lastNameLabel.TabIndex = 5;
            lastNameLabel.Text = "Last name *";
            lastNameLabel.TextAlign = ContentAlignment.MiddleLeft;
            //
            // lastNameTextBox
            //
            lastNameTextBox.Location = new Point(185, 136);
            lastNameTextBox.MaxLength = 60;
            lastNameTextBox.Name = "lastNameTextBox";
            lastNameTextBox.Size = new Size(260, 27);
            lastNameTextBox.TabIndex = 6;
            //
            // dateOfBirthLabel
            //
            dateOfBirthLabel.ForeColor = Color.FromArgb(0, 55, 105);
            dateOfBirthLabel.Location = new Point(20, 178);
            dateOfBirthLabel.Name = "dateOfBirthLabel";
            dateOfBirthLabel.Size = new Size(160, 27);
            dateOfBirthLabel.TabIndex = 7;
            dateOfBirthLabel.Text = "Date of birth *";
            dateOfBirthLabel.TextAlign = ContentAlignment.MiddleLeft;
            //
            // dateOfBirthPicker
            //
            dateOfBirthPicker.CustomFormat = "MMMM d, yyyy";
            dateOfBirthPicker.Format = DateTimePickerFormat.Custom;
            dateOfBirthPicker.Location = new Point(185, 178);
            dateOfBirthPicker.Name = "dateOfBirthPicker";
            dateOfBirthPicker.Size = new Size(260, 27);
            dateOfBirthPicker.TabIndex = 8;
            //
            // phoneLabel
            //
            phoneLabel.ForeColor = Color.FromArgb(0, 55, 105);
            phoneLabel.Location = new Point(20, 220);
            phoneLabel.Name = "phoneLabel";
            phoneLabel.Size = new Size(160, 27);
            phoneLabel.TabIndex = 9;
            phoneLabel.Text = "Phone *";
            phoneLabel.TextAlign = ContentAlignment.MiddleLeft;
            //
            // phoneTextBox
            //
            phoneTextBox.Location = new Point(185, 220);
            phoneTextBox.MaxLength = 20;
            phoneTextBox.Name = "phoneTextBox";
            phoneTextBox.Size = new Size(260, 27);
            phoneTextBox.TabIndex = 10;
            //
            // emailLabel
            //
            emailLabel.ForeColor = Color.FromArgb(0, 55, 105);
            emailLabel.Location = new Point(20, 262);
            emailLabel.Name = "emailLabel";
            emailLabel.Size = new Size(160, 27);
            emailLabel.TabIndex = 11;
            emailLabel.Text = "Email (sign-in)";
            emailLabel.TextAlign = ContentAlignment.MiddleLeft;
            //
            // emailTextBox
            //
            emailTextBox.BackColor = Color.FromArgb(241, 243, 246);
            emailTextBox.Location = new Point(185, 262);
            emailTextBox.Name = "emailTextBox";
            emailTextBox.ReadOnly = true;
            emailTextBox.Size = new Size(260, 27);
            emailTextBox.TabIndex = 12;
            emailTextBox.TabStop = false;
            //
            // emergencyContactLabel
            //
            emergencyContactLabel.ForeColor = Color.FromArgb(0, 55, 105);
            emergencyContactLabel.Location = new Point(20, 304);
            emergencyContactLabel.Name = "emergencyContactLabel";
            emergencyContactLabel.Size = new Size(160, 27);
            emergencyContactLabel.TabIndex = 13;
            emergencyContactLabel.Text = "Emergency contact *";
            emergencyContactLabel.TextAlign = ContentAlignment.MiddleLeft;
            //
            // emergencyContactTextBox
            //
            emergencyContactTextBox.Location = new Point(185, 304);
            emergencyContactTextBox.MaxLength = 100;
            emergencyContactTextBox.Name = "emergencyContactTextBox";
            emergencyContactTextBox.Size = new Size(260, 27);
            emergencyContactTextBox.TabIndex = 14;
            //
            // emergencyPhoneLabel
            //
            emergencyPhoneLabel.ForeColor = Color.FromArgb(0, 55, 105);
            emergencyPhoneLabel.Location = new Point(20, 346);
            emergencyPhoneLabel.Name = "emergencyPhoneLabel";
            emergencyPhoneLabel.Size = new Size(160, 27);
            emergencyPhoneLabel.TabIndex = 15;
            emergencyPhoneLabel.Text = "Emergency phone *";
            emergencyPhoneLabel.TextAlign = ContentAlignment.MiddleLeft;
            //
            // emergencyPhoneTextBox
            //
            emergencyPhoneTextBox.Location = new Point(185, 346);
            emergencyPhoneTextBox.MaxLength = 20;
            emergencyPhoneTextBox.Name = "emergencyPhoneTextBox";
            emergencyPhoneTextBox.Size = new Size(260, 27);
            emergencyPhoneTextBox.TabIndex = 16;
            //
            // consentCheckBox
            //
            consentCheckBox.ForeColor = Color.FromArgb(0, 55, 105);
            consentCheckBox.Location = new Point(20, 388);
            consentCheckBox.Name = "consentCheckBox";
            consentCheckBox.Size = new Size(425, 48);
            consentCheckBox.TabIndex = 17;
            consentCheckBox.Text = "I consent to the clinic storing and using my health information for my care.";
            consentCheckBox.UseVisualStyleBackColor = true;
            //
            // medicalTitleLabel
            //
            medicalTitleLabel.AutoSize = true;
            medicalTitleLabel.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            medicalTitleLabel.ForeColor = Color.FromArgb(0, 55, 105);
            medicalTitleLabel.Location = new Point(480, 14);
            medicalTitleLabel.Name = "medicalTitleLabel";
            medicalTitleLabel.Size = new Size(170, 25);
            medicalTitleLabel.TabIndex = 18;
            medicalTitleLabel.Text = "Medical information";
            //
            // allergiesLabel
            //
            allergiesLabel.AutoSize = true;
            allergiesLabel.ForeColor = Color.FromArgb(0, 55, 105);
            allergiesLabel.Location = new Point(480, 52);
            allergiesLabel.Name = "allergiesLabel";
            allergiesLabel.Size = new Size(65, 20);
            allergiesLabel.TabIndex = 19;
            allergiesLabel.Text = "Allergies";
            //
            // allergiesTextBox
            //
            allergiesTextBox.BackColor = Color.FromArgb(241, 243, 246);
            allergiesTextBox.Location = new Point(480, 76);
            allergiesTextBox.Multiline = true;
            allergiesTextBox.Name = "allergiesTextBox";
            allergiesTextBox.ReadOnly = true;
            allergiesTextBox.ScrollBars = ScrollBars.Vertical;
            allergiesTextBox.Size = new Size(330, 90);
            allergiesTextBox.TabIndex = 20;
            allergiesTextBox.TabStop = false;
            //
            // medicalHistoryLabel
            //
            medicalHistoryLabel.AutoSize = true;
            medicalHistoryLabel.ForeColor = Color.FromArgb(0, 55, 105);
            medicalHistoryLabel.Location = new Point(480, 178);
            medicalHistoryLabel.Name = "medicalHistoryLabel";
            medicalHistoryLabel.Size = new Size(113, 20);
            medicalHistoryLabel.TabIndex = 21;
            medicalHistoryLabel.Text = "Medical history";
            //
            // medicalHistoryTextBox
            //
            medicalHistoryTextBox.BackColor = Color.FromArgb(241, 243, 246);
            medicalHistoryTextBox.Location = new Point(480, 202);
            medicalHistoryTextBox.Multiline = true;
            medicalHistoryTextBox.Name = "medicalHistoryTextBox";
            medicalHistoryTextBox.ReadOnly = true;
            medicalHistoryTextBox.ScrollBars = ScrollBars.Vertical;
            medicalHistoryTextBox.Size = new Size(330, 130);
            medicalHistoryTextBox.TabIndex = 22;
            medicalHistoryTextBox.TabStop = false;
            //
            // medicalNoteLabel
            //
            medicalNoteLabel.ForeColor = Color.FromArgb(96, 108, 122);
            medicalNoteLabel.Location = new Point(480, 340);
            medicalNoteLabel.Name = "medicalNoteLabel";
            medicalNoteLabel.Size = new Size(330, 48);
            medicalNoteLabel.TabIndex = 23;
            medicalNoteLabel.Text = "Medical information is kept by the clinic. Tell the receptionist or your provider if something is wrong.";
            //
            // saveChangesButton
            //
            saveChangesButton.BackColor = Color.FromArgb(35, 83, 125);
            saveChangesButton.FlatAppearance.BorderSize = 0;
            saveChangesButton.FlatStyle = FlatStyle.Flat;
            saveChangesButton.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            saveChangesButton.ForeColor = Color.White;
            saveChangesButton.Location = new Point(20, 450);
            saveChangesButton.Name = "saveChangesButton";
            saveChangesButton.Size = new Size(150, 42);
            saveChangesButton.TabIndex = 24;
            saveChangesButton.Text = "Save changes";
            saveChangesButton.UseVisualStyleBackColor = false;
            //
            // resetButton
            //
            resetButton.BackColor = Color.White;
            resetButton.FlatAppearance.BorderColor = Color.FromArgb(200, 210, 222);
            resetButton.FlatStyle = FlatStyle.Flat;
            resetButton.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            resetButton.ForeColor = Color.FromArgb(0, 55, 105);
            resetButton.Location = new Point(180, 450);
            resetButton.Name = "resetButton";
            resetButton.Size = new Size(110, 42);
            resetButton.TabIndex = 25;
            resetButton.Text = "Undo changes";
            resetButton.UseVisualStyleBackColor = false;
            //
            // changePasswordButton
            //
            changePasswordButton.BackColor = Color.White;
            changePasswordButton.FlatAppearance.BorderColor = Color.FromArgb(200, 210, 222);
            changePasswordButton.FlatStyle = FlatStyle.Flat;
            changePasswordButton.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            changePasswordButton.ForeColor = Color.FromArgb(0, 55, 105);
            changePasswordButton.Location = new Point(300, 450);
            changePasswordButton.Name = "changePasswordButton";
            changePasswordButton.Size = new Size(160, 42);
            changePasswordButton.TabIndex = 26;
            changePasswordButton.Text = "Change password...";
            changePasswordButton.UseVisualStyleBackColor = false;
            //
            // patientProfile
            //
            AcceptButton = saveChangesButton;
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(241, 243, 246);
            ClientSize = new Size(1100, 660);
            Controls.Add(contentPanel);
            Controls.Add(sidebarPanel);
            Controls.Add(headerPanel);
            Font = new Font("Segoe UI", 9F);
            MinimumSize = new Size(980, 620);
            Name = "patientProfile";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Family Care Clinic | My Profile";
            headerPanel.ResumeLayout(false);
            sidebarPanel.ResumeLayout(false);
            contentPanel.ResumeLayout(false);
            profilePanel.ResumeLayout(false);
            profilePanel.PerformLayout();
            ResumeLayout(false);
        }

        #endregion
    }
}

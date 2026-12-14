namespace Clinic_Appoinment_And_Patient_Record_System.Receptionist
{
    partial class receptionistPatients
    {
        private System.ComponentModel.IContainer components = null;
        private Panel sidebarPanel;
        private Panel mainPanel;
        private Panel headerPanel;
        private Panel contentPanel;
        private Label userLabel;
        private Button logoutButton;
        private Label titleLabel;
        private Label dateLabel;
        private Panel searchPanel;
        private Label searchTitleLabel;
        private Label searchCaptionLabel;
        private TextBox searchBox;
        private CheckBox includeInactiveCheckBox;
        private DataGridView patientGrid;
        private DataGridViewTextBoxColumn patientNumberColumn;
        private DataGridViewTextBoxColumn patientNameColumn;
        private DataGridViewTextBoxColumn patientPhoneColumn;
        private DataGridViewTextBoxColumn patientStatusColumn;
        private Panel profilePanel;
        private Label profileTitleLabel;
        private Label patientNumberLabel;
        private TextBox patientNumberBox;
        private Label dateOfBirthLabel;
        private DateTimePicker dateOfBirthPicker;
        private Label firstNameLabel;
        private TextBox firstNameBox;
        private Label lastNameLabel;
        private TextBox lastNameBox;
        private Label phoneLabel;
        private PhoneInput phoneBox;
        private Label emailLabel;
        private TextBox emailBox;
        private Label emergencyContactLabel;
        private TextBox emergencyContactBox;
        private Label emergencyPhoneLabel;
        private PhoneInput emergencyPhoneBox;
        private Label allergiesLabel;
        private TextBox allergiesBox;
        private Label medicalHistoryLabel;
        private TextBox medicalHistoryBox;
        private Label notesLabel;
        private TextBox notesBox;
        private CheckBox consentCheckBox;
        private CheckBox activeCheckBox;
        private Button saveButton;
        private Button newPatientButton;
        private Button markInactiveButton;
        private Panel historyPanel;
        private Label historyTitleLabel;
        private DataGridView historyGrid;
        private DataGridViewTextBoxColumn historyDateColumn;
        private DataGridViewTextBoxColumn historyProviderColumn;
        private DataGridViewTextBoxColumn historyTypeColumn;
        private DataGridViewTextBoxColumn historyReasonColumn;
        private DataGridViewTextBoxColumn historyStatusColumn;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle4 = new DataGridViewCellStyle();
            sidebarPanel = new Panel();
            clinicNameLabel = new Label();
            navigationPanel = new FlowLayoutPanel();
            dashboardButton = new Button();
            patientsButton = new Button();
            appointmentsButton = new Button();
            billingButton = new Button();
            logoutButton = new Button();
            userLabel = new Label();
            mainPanel = new Panel();
            contentPanel = new Panel();
            historyPanel = new Panel();
            historyGrid = new DataGridView();
            historyDateColumn = new DataGridViewTextBoxColumn();
            historyProviderColumn = new DataGridViewTextBoxColumn();
            historyTypeColumn = new DataGridViewTextBoxColumn();
            historyReasonColumn = new DataGridViewTextBoxColumn();
            historyStatusColumn = new DataGridViewTextBoxColumn();
            historyTitleLabel = new Label();
            profilePanel = new Panel();
            markInactiveButton = new Button();
            newPatientButton = new Button();
            saveButton = new Button();
            activeCheckBox = new CheckBox();
            consentCheckBox = new CheckBox();
            notesBox = new TextBox();
            notesLabel = new Label();
            medicalHistoryBox = new TextBox();
            medicalHistoryLabel = new Label();
            allergiesBox = new TextBox();
            allergiesLabel = new Label();
            emergencyPhoneBox = new PhoneInput();
            emergencyPhoneLabel = new Label();
            emergencyContactBox = new TextBox();
            emergencyContactLabel = new Label();
            emailBox = new TextBox();
            emailLabel = new Label();
            phoneBox = new PhoneInput();
            phoneLabel = new Label();
            lastNameBox = new TextBox();
            lastNameLabel = new Label();
            firstNameBox = new TextBox();
            firstNameLabel = new Label();
            dateOfBirthPicker = new DateTimePicker();
            dateOfBirthLabel = new Label();
            patientNumberBox = new TextBox();
            patientNumberLabel = new Label();
            profileTitleLabel = new Label();
            searchPanel = new Panel();
            patientGrid = new DataGridView();
            patientNumberColumn = new DataGridViewTextBoxColumn();
            patientNameColumn = new DataGridViewTextBoxColumn();
            patientPhoneColumn = new DataGridViewTextBoxColumn();
            patientStatusColumn = new DataGridViewTextBoxColumn();
            includeInactiveCheckBox = new CheckBox();
            searchBox = new TextBox();
            searchCaptionLabel = new Label();
            searchTitleLabel = new Label();
            headerPanel = new Panel();
            dateLabel = new Label();
            titleLabel = new Label();
            sidebarPanel.SuspendLayout();
            navigationPanel.SuspendLayout();
            mainPanel.SuspendLayout();
            contentPanel.SuspendLayout();
            historyPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)historyGrid).BeginInit();
            profilePanel.SuspendLayout();
            searchPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)patientGrid).BeginInit();
            headerPanel.SuspendLayout();
            SuspendLayout();
            // 
            // sidebarPanel
            // 
            sidebarPanel.BackColor = Color.FromArgb(25, 63, 96);
            sidebarPanel.Controls.Add(clinicNameLabel);
            sidebarPanel.Controls.Add(navigationPanel);
            sidebarPanel.Controls.Add(logoutButton);
            sidebarPanel.Controls.Add(userLabel);
            sidebarPanel.Dock = DockStyle.Left;
            sidebarPanel.Location = new Point(0, 0);
            sidebarPanel.Name = "sidebarPanel";
            sidebarPanel.Size = new Size(216, 780);
            sidebarPanel.TabIndex = 0;
            // 
            // clinicNameLabel
            // 
            clinicNameLabel.BackColor = Color.FromArgb(25, 63, 96);
            clinicNameLabel.Dock = DockStyle.Top;
            clinicNameLabel.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            clinicNameLabel.ForeColor = Color.White;
            clinicNameLabel.Location = new Point(0, 0);
            clinicNameLabel.Name = "clinicNameLabel";
            clinicNameLabel.Padding = new Padding(20, 18, 0, 0);
            clinicNameLabel.Size = new Size(216, 78);
            clinicNameLabel.TabIndex = 9;
            clinicNameLabel.Text = "Front Desk";
            // 
            // navigationPanel
            // 
            navigationPanel.Controls.Add(dashboardButton);
            navigationPanel.Controls.Add(patientsButton);
            navigationPanel.Controls.Add(appointmentsButton);
            navigationPanel.Controls.Add(billingButton);
            navigationPanel.FlowDirection = FlowDirection.TopDown;
            navigationPanel.Location = new Point(0, 81);
            navigationPanel.Name = "navigationPanel";
            navigationPanel.Size = new Size(216, 342);
            navigationPanel.TabIndex = 8;
            navigationPanel.WrapContents = false;
            // 
            // dashboardButton
            // 
            dashboardButton.BackColor = Color.FromArgb(25, 63, 96);
            dashboardButton.FlatAppearance.BorderSize = 0;
            dashboardButton.FlatStyle = FlatStyle.Flat;
            dashboardButton.Font = new Font("Segoe UI", 10F);
            dashboardButton.ForeColor = Color.White;
            dashboardButton.Location = new Point(0, 3);
            dashboardButton.Margin = new Padding(0, 3, 0, 3);
            dashboardButton.Name = "dashboardButton";
            dashboardButton.Padding = new Padding(21, 0, 0, 0);
            dashboardButton.Size = new Size(216, 48);
            dashboardButton.TabIndex = 5;
            dashboardButton.Text = "Dashboard";
            dashboardButton.TextAlign = ContentAlignment.MiddleLeft;
            dashboardButton.UseVisualStyleBackColor = false;
            // 
            // patientsButton
            // 
            patientsButton.BackColor = Color.FromArgb(0, 145, 137);
            patientsButton.FlatAppearance.BorderSize = 0;
            patientsButton.FlatStyle = FlatStyle.Flat;
            patientsButton.Font = new Font("Segoe UI", 10F);
            patientsButton.ForeColor = Color.White;
            patientsButton.Location = new Point(0, 57);
            patientsButton.Margin = new Padding(0, 3, 0, 3);
            patientsButton.Name = "patientsButton";
            patientsButton.Padding = new Padding(21, 0, 0, 0);
            patientsButton.Size = new Size(216, 48);
            patientsButton.TabIndex = 4;
            patientsButton.Text = "Patients";
            patientsButton.TextAlign = ContentAlignment.MiddleLeft;
            patientsButton.UseVisualStyleBackColor = false;
            // 
            // appointmentsButton
            // 
            appointmentsButton.BackColor = Color.FromArgb(25, 63, 96);
            appointmentsButton.FlatAppearance.BorderSize = 0;
            appointmentsButton.FlatStyle = FlatStyle.Flat;
            appointmentsButton.Font = new Font("Segoe UI", 10F);
            appointmentsButton.ForeColor = Color.White;
            appointmentsButton.Location = new Point(0, 113);
            appointmentsButton.Margin = new Padding(0, 3, 0, 3);
            appointmentsButton.Name = "appointmentsButton";
            appointmentsButton.Padding = new Padding(21, 0, 0, 0);
            appointmentsButton.Size = new Size(216, 48);
            appointmentsButton.TabIndex = 3;
            appointmentsButton.Text = "Appointments";
            appointmentsButton.TextAlign = ContentAlignment.MiddleLeft;
            appointmentsButton.UseVisualStyleBackColor = false;
            // 
            // billingButton
            // 
            billingButton.BackColor = Color.FromArgb(25, 63, 96);
            billingButton.FlatAppearance.BorderSize = 0;
            billingButton.FlatStyle = FlatStyle.Flat;
            billingButton.Font = new Font("Segoe UI", 10F);
            billingButton.ForeColor = Color.White;
            billingButton.Location = new Point(0, 167);
            billingButton.Margin = new Padding(0, 3, 0, 3);
            billingButton.Name = "billingButton";
            billingButton.Padding = new Padding(21, 0, 0, 0);
            billingButton.Size = new Size(216, 48);
            billingButton.TabIndex = 2;
            billingButton.Text = "Billing";
            billingButton.TextAlign = ContentAlignment.MiddleLeft;
            billingButton.UseVisualStyleBackColor = false;
            // 
            // logoutButton
            // 
            logoutButton.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            logoutButton.BackColor = Color.FromArgb(47, 84, 121);
            logoutButton.FlatAppearance.BorderSize = 0;
            logoutButton.FlatStyle = FlatStyle.Flat;
            logoutButton.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            logoutButton.ForeColor = Color.White;
            logoutButton.Location = new Point(21, 713);
            logoutButton.Name = "logoutButton";
            logoutButton.Size = new Size(176, 34);
            logoutButton.TabIndex = 6;
            logoutButton.Text = "Log out";
            logoutButton.UseVisualStyleBackColor = false;
            // 
            // userLabel
            // 
            userLabel.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            userLabel.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            userLabel.ForeColor = Color.White;
            userLabel.Location = new Point(21, 661);
            userLabel.Name = "userLabel";
            userLabel.Size = new Size(176, 40);
            userLabel.TabIndex = 5;
            userLabel.Text = "Receptionist";
            // 
            // mainPanel
            // 
            mainPanel.BackColor = Color.FromArgb(240, 246, 249);
            mainPanel.Controls.Add(contentPanel);
            mainPanel.Controls.Add(headerPanel);
            mainPanel.Dock = DockStyle.Fill;
            mainPanel.Location = new Point(216, 0);
            mainPanel.Name = "mainPanel";
            mainPanel.Size = new Size(1084, 780);
            mainPanel.TabIndex = 1;
            // 
            // contentPanel
            // 
            contentPanel.BackColor = Color.FromArgb(240, 246, 249);
            contentPanel.Controls.Add(historyPanel);
            contentPanel.Controls.Add(profilePanel);
            contentPanel.Controls.Add(searchPanel);
            contentPanel.Dock = DockStyle.Fill;
            contentPanel.Location = new Point(0, 78);
            contentPanel.Name = "contentPanel";
            contentPanel.Size = new Size(1084, 702);
            contentPanel.TabIndex = 1;
            // 
            // historyPanel
            // 
            historyPanel.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            historyPanel.BackColor = Color.White;
            historyPanel.BorderStyle = BorderStyle.FixedSingle;
            historyPanel.Controls.Add(historyGrid);
            historyPanel.Controls.Add(historyTitleLabel);
            historyPanel.Location = new Point(417, 464);
            historyPanel.Name = "historyPanel";
            historyPanel.Size = new Size(646, 205);
            historyPanel.TabIndex = 2;
            // 
            // historyGrid
            // 
            historyGrid.AllowUserToAddRows = false;
            historyGrid.AllowUserToDeleteRows = false;
            historyGrid.AllowUserToResizeRows = false;
            historyGrid.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            historyGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            historyGrid.BackgroundColor = Color.White;
            historyGrid.BorderStyle = BorderStyle.None;
            historyGrid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            historyGrid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(239, 243, 246);
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            dataGridViewCellStyle1.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle1.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            historyGrid.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            historyGrid.ColumnHeadersHeight = 36;
            historyGrid.Columns.AddRange(new DataGridViewColumn[] { historyDateColumn, historyProviderColumn, historyTypeColumn, historyReasonColumn, historyStatusColumn });
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = SystemColors.Window;
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle2.ForeColor = SystemColors.ControlText;
            dataGridViewCellStyle2.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
            historyGrid.DefaultCellStyle = dataGridViewCellStyle2;
            historyGrid.EnableHeadersVisualStyles = false;
            historyGrid.Location = new Point(16, 43);
            historyGrid.MultiSelect = false;
            historyGrid.Name = "historyGrid";
            historyGrid.RowHeadersVisible = false;
            historyGrid.RowHeadersWidth = 51;
            historyGrid.RowTemplate.Height = 32;
            historyGrid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            historyGrid.Size = new Size(612, 146);
            historyGrid.TabIndex = 1;
            // 
            // historyDateColumn
            // 
            historyDateColumn.FillWeight = 105F;
            historyDateColumn.HeaderText = "Date";
            historyDateColumn.MinimumWidth = 6;
            historyDateColumn.Name = "historyDateColumn";
            historyDateColumn.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // historyProviderColumn
            // 
            historyProviderColumn.FillWeight = 95F;
            historyProviderColumn.HeaderText = "Provider";
            historyProviderColumn.MinimumWidth = 6;
            historyProviderColumn.Name = "historyProviderColumn";
            historyProviderColumn.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // historyTypeColumn
            // 
            historyTypeColumn.FillWeight = 105F;
            historyTypeColumn.HeaderText = "Type";
            historyTypeColumn.MinimumWidth = 6;
            historyTypeColumn.Name = "historyTypeColumn";
            historyTypeColumn.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // historyReasonColumn
            // 
            historyReasonColumn.FillWeight = 110F;
            historyReasonColumn.HeaderText = "Reason";
            historyReasonColumn.MinimumWidth = 6;
            historyReasonColumn.Name = "historyReasonColumn";
            historyReasonColumn.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // historyStatusColumn
            // 
            historyStatusColumn.FillWeight = 75F;
            historyStatusColumn.HeaderText = "Status";
            historyStatusColumn.MinimumWidth = 6;
            historyStatusColumn.Name = "historyStatusColumn";
            historyStatusColumn.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // historyTitleLabel
            // 
            historyTitleLabel.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            historyTitleLabel.ForeColor = Color.FromArgb(43, 51, 58);
            historyTitleLabel.Location = new Point(16, 8);
            historyTitleLabel.Name = "historyTitleLabel";
            historyTitleLabel.Size = new Size(580, 30);
            historyTitleLabel.TabIndex = 0;
            historyTitleLabel.Text = "Appointment history";
            historyTitleLabel.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // profilePanel
            // 
            profilePanel.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            profilePanel.BackColor = Color.White;
            profilePanel.BorderStyle = BorderStyle.FixedSingle;
            profilePanel.Controls.Add(markInactiveButton);
            profilePanel.Controls.Add(newPatientButton);
            profilePanel.Controls.Add(saveButton);
            profilePanel.Controls.Add(activeCheckBox);
            profilePanel.Controls.Add(consentCheckBox);
            profilePanel.Controls.Add(notesBox);
            profilePanel.Controls.Add(notesLabel);
            profilePanel.Controls.Add(medicalHistoryBox);
            profilePanel.Controls.Add(medicalHistoryLabel);
            profilePanel.Controls.Add(allergiesBox);
            profilePanel.Controls.Add(allergiesLabel);
            profilePanel.Controls.Add(emergencyPhoneBox);
            profilePanel.Controls.Add(emergencyPhoneLabel);
            profilePanel.Controls.Add(emergencyContactBox);
            profilePanel.Controls.Add(emergencyContactLabel);
            profilePanel.Controls.Add(emailBox);
            profilePanel.Controls.Add(emailLabel);
            profilePanel.Controls.Add(phoneBox);
            profilePanel.Controls.Add(phoneLabel);
            profilePanel.Controls.Add(lastNameBox);
            profilePanel.Controls.Add(lastNameLabel);
            profilePanel.Controls.Add(firstNameBox);
            profilePanel.Controls.Add(firstNameLabel);
            profilePanel.Controls.Add(dateOfBirthPicker);
            profilePanel.Controls.Add(dateOfBirthLabel);
            profilePanel.Controls.Add(patientNumberBox);
            profilePanel.Controls.Add(patientNumberLabel);
            profilePanel.Controls.Add(profileTitleLabel);
            profilePanel.Location = new Point(417, 20);
            profilePanel.Name = "profilePanel";
            profilePanel.Size = new Size(646, 424);
            profilePanel.TabIndex = 1;
            // 
            // markInactiveButton
            // 
            markInactiveButton.FlatStyle = FlatStyle.Flat;
            markInactiveButton.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            markInactiveButton.Location = new Point(262, 376);
            markInactiveButton.BackColor = Color.White;
            markInactiveButton.FlatAppearance.BorderColor = Color.FromArgb(190, 43, 43);
            markInactiveButton.ForeColor = Color.FromArgb(190, 43, 43);
            markInactiveButton.UseVisualStyleBackColor = false;
            markInactiveButton.Name = "markInactiveButton";
            markInactiveButton.Size = new Size(120, 34);
            markInactiveButton.TabIndex = 0;
            markInactiveButton.Text = "Mark Inactive";
            // 
            // newPatientButton
            // 
            newPatientButton.FlatStyle = FlatStyle.Flat;
            newPatientButton.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            newPatientButton.Location = new Point(142, 376);
            newPatientButton.BackColor = Color.White;
            newPatientButton.FlatAppearance.BorderColor = Color.FromArgb(200, 210, 222);
            newPatientButton.ForeColor = Color.FromArgb(0, 95, 90);
            newPatientButton.UseVisualStyleBackColor = false;
            newPatientButton.Name = "newPatientButton";
            newPatientButton.Size = new Size(112, 34);
            newPatientButton.TabIndex = 1;
            newPatientButton.Text = "New Patient";
            // 
            // saveButton
            // 
            saveButton.BackColor = Color.FromArgb(0, 145, 137);
            saveButton.FlatAppearance.BorderSize = 0;
            saveButton.FlatStyle = FlatStyle.Flat;
            saveButton.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            saveButton.ForeColor = Color.White;
            saveButton.Location = new Point(22, 376);
            saveButton.Name = "saveButton";
            saveButton.Size = new Size(112, 34);
            saveButton.TabIndex = 2;
            saveButton.Text = "Save Patient";
            saveButton.UseVisualStyleBackColor = false;
            // 
            // activeCheckBox
            // 
            activeCheckBox.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            activeCheckBox.Location = new Point(436, 336);
            activeCheckBox.Name = "activeCheckBox";
            activeCheckBox.Size = new Size(175, 24);
            activeCheckBox.TabIndex = 3;
            activeCheckBox.Text = "Active record";
            // 
            // consentCheckBox
            // 
            consentCheckBox.Location = new Point(128, 336);
            consentCheckBox.Name = "consentCheckBox";
            consentCheckBox.Size = new Size(250, 24);
            consentCheckBox.TabIndex = 4;
            consentCheckBox.Text = "Patient consent recorded";
            // 
            // notesBox
            // 
            notesBox.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            notesBox.Location = new Point(128, 279);
            notesBox.Multiline = true;
            notesBox.Name = "notesBox";
            notesBox.ScrollBars = ScrollBars.Vertical;
            notesBox.Size = new Size(498, 55);
            notesBox.TabIndex = 5;
            // 
            // notesLabel
            // 
            notesLabel.ForeColor = Color.FromArgb(113, 122, 129);
            notesLabel.Location = new Point(16, 279);
            notesLabel.Name = "notesLabel";
            notesLabel.Size = new Size(105, 24);
            notesLabel.TabIndex = 6;
            notesLabel.Text = "Notes";
            notesLabel.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // medicalHistoryBox
            // 
            medicalHistoryBox.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            medicalHistoryBox.Location = new Point(128, 216);
            medicalHistoryBox.Multiline = true;
            medicalHistoryBox.Name = "medicalHistoryBox";
            medicalHistoryBox.ScrollBars = ScrollBars.Vertical;
            medicalHistoryBox.Size = new Size(498, 56);
            medicalHistoryBox.TabIndex = 7;
            // 
            // medicalHistoryLabel
            // 
            medicalHistoryLabel.ForeColor = Color.FromArgb(113, 122, 129);
            medicalHistoryLabel.Location = new Point(16, 216);
            medicalHistoryLabel.Name = "medicalHistoryLabel";
            medicalHistoryLabel.Size = new Size(105, 24);
            medicalHistoryLabel.TabIndex = 8;
            medicalHistoryLabel.Text = "Medical history";
            medicalHistoryLabel.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // allergiesBox
            // 
            allergiesBox.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            allergiesBox.Location = new Point(128, 183);
            allergiesBox.Name = "allergiesBox";
            allergiesBox.Size = new Size(498, 27);
            allergiesBox.TabIndex = 9;
            // 
            // allergiesLabel
            // 
            allergiesLabel.ForeColor = Color.FromArgb(113, 122, 129);
            allergiesLabel.Location = new Point(16, 183);
            allergiesLabel.Name = "allergiesLabel";
            allergiesLabel.Size = new Size(105, 24);
            allergiesLabel.TabIndex = 10;
            allergiesLabel.Text = "Allergies";
            allergiesLabel.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // emergencyPhoneBox
            // 
            emergencyPhoneBox.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            emergencyPhoneBox.Location = new Point(444, 149);
            emergencyPhoneBox.Name = "emergencyPhoneBox";
            emergencyPhoneBox.Size = new Size(182, 27);
            emergencyPhoneBox.TabIndex = 11;
            // 
            // emergencyPhoneLabel
            // 
            emergencyPhoneLabel.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            emergencyPhoneLabel.ForeColor = Color.FromArgb(113, 122, 129);
            emergencyPhoneLabel.Location = new Point(340, 142);
            emergencyPhoneLabel.Name = "emergencyPhoneLabel";
            emergencyPhoneLabel.Size = new Size(98, 41);
            emergencyPhoneLabel.TabIndex = 12;
            emergencyPhoneLabel.Text = "Emergency\nPhone *";
            emergencyPhoneLabel.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // emergencyContactBox
            // 
            emergencyContactBox.Location = new Point(128, 149);
            emergencyContactBox.Name = "emergencyContactBox";
            emergencyContactBox.Size = new Size(182, 27);
            emergencyContactBox.TabIndex = 13;
            // 
            // emergencyContactLabel
            // 
            emergencyContactLabel.ForeColor = Color.FromArgb(113, 122, 129);
            emergencyContactLabel.Location = new Point(16, 139);
            emergencyContactLabel.Name = "emergencyContactLabel";
            emergencyContactLabel.Size = new Size(105, 44);
            emergencyContactLabel.TabIndex = 14;
            emergencyContactLabel.Text = "Emergency Contact *";
            emergencyContactLabel.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // emailBox
            // 
            emailBox.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            emailBox.Location = new Point(436, 115);
            emailBox.Name = "emailBox";
            emailBox.Size = new Size(190, 27);
            emailBox.TabIndex = 15;
            // 
            // emailLabel
            // 
            emailLabel.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            emailLabel.ForeColor = Color.FromArgb(113, 122, 129);
            emailLabel.Location = new Point(340, 115);
            emailLabel.Name = "emailLabel";
            emailLabel.Size = new Size(98, 24);
            emailLabel.TabIndex = 16;
            emailLabel.Text = "Email";
            emailLabel.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // phoneBox
            // 
            phoneBox.Location = new Point(128, 115);
            phoneBox.Name = "phoneBox";
            phoneBox.Size = new Size(182, 27);
            phoneBox.TabIndex = 17;
            // 
            // phoneLabel
            // 
            phoneLabel.ForeColor = Color.FromArgb(113, 122, 129);
            phoneLabel.Location = new Point(16, 115);
            phoneLabel.Name = "phoneLabel";
            phoneLabel.Size = new Size(105, 24);
            phoneLabel.TabIndex = 18;
            phoneLabel.Text = "Phone *";
            phoneLabel.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lastNameBox
            // 
            lastNameBox.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            lastNameBox.Location = new Point(436, 81);
            lastNameBox.Name = "lastNameBox";
            lastNameBox.Size = new Size(190, 27);
            lastNameBox.TabIndex = 19;
            // 
            // lastNameLabel
            // 
            lastNameLabel.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            lastNameLabel.ForeColor = Color.FromArgb(113, 122, 129);
            lastNameLabel.Location = new Point(339, 81);
            lastNameLabel.Name = "lastNameLabel";
            lastNameLabel.Size = new Size(98, 24);
            lastNameLabel.TabIndex = 20;
            lastNameLabel.Text = "Last name *";
            lastNameLabel.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // firstNameBox
            // 
            firstNameBox.Location = new Point(128, 81);
            firstNameBox.Name = "firstNameBox";
            firstNameBox.Size = new Size(182, 27);
            firstNameBox.TabIndex = 21;
            // 
            // firstNameLabel
            // 
            firstNameLabel.ForeColor = Color.FromArgb(113, 122, 129);
            firstNameLabel.Location = new Point(16, 81);
            firstNameLabel.Name = "firstNameLabel";
            firstNameLabel.Size = new Size(105, 24);
            firstNameLabel.TabIndex = 22;
            firstNameLabel.Text = "First name *";
            firstNameLabel.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // dateOfBirthPicker
            // 
            dateOfBirthPicker.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            dateOfBirthPicker.CustomFormat = "MMMM d, yyyy";
            dateOfBirthPicker.Format = DateTimePickerFormat.Custom;
            dateOfBirthPicker.Location = new Point(436, 48);
            dateOfBirthPicker.Name = "dateOfBirthPicker";
            dateOfBirthPicker.Size = new Size(190, 27);
            dateOfBirthPicker.TabIndex = 23;
            // 
            // dateOfBirthLabel
            // 
            dateOfBirthLabel.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            dateOfBirthLabel.ForeColor = Color.FromArgb(113, 122, 129);
            dateOfBirthLabel.Location = new Point(339, 48);
            dateOfBirthLabel.Name = "dateOfBirthLabel";
            dateOfBirthLabel.Size = new Size(98, 24);
            dateOfBirthLabel.TabIndex = 24;
            dateOfBirthLabel.Text = "Date of birth";
            dateOfBirthLabel.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // patientNumberBox
            // 
            patientNumberBox.BackColor = Color.FromArgb(241, 243, 246);
            patientNumberBox.Location = new Point(128, 48);
            patientNumberBox.Name = "patientNumberBox";
            patientNumberBox.ReadOnly = true;
            patientNumberBox.Size = new Size(182, 27);
            patientNumberBox.TabIndex = 25;
            patientNumberBox.TabStop = false;
            // 
            // patientNumberLabel
            // 
            patientNumberLabel.ForeColor = Color.FromArgb(113, 122, 129);
            patientNumberLabel.Location = new Point(16, 48);
            patientNumberLabel.Name = "patientNumberLabel";
            patientNumberLabel.Size = new Size(105, 24);
            patientNumberLabel.TabIndex = 26;
            patientNumberLabel.Text = "Patient No.";
            patientNumberLabel.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // profileTitleLabel
            // 
            profileTitleLabel.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            profileTitleLabel.ForeColor = Color.FromArgb(43, 51, 58);
            profileTitleLabel.Location = new Point(16, 10);
            profileTitleLabel.Name = "profileTitleLabel";
            profileTitleLabel.Size = new Size(570, 28);
            profileTitleLabel.TabIndex = 0;
            profileTitleLabel.Text = "Patient profile";
            profileTitleLabel.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // searchPanel
            // 
            searchPanel.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            searchPanel.BackColor = Color.White;
            searchPanel.BorderStyle = BorderStyle.FixedSingle;
            searchPanel.Controls.Add(patientGrid);
            searchPanel.Controls.Add(includeInactiveCheckBox);
            searchPanel.Controls.Add(searchBox);
            searchPanel.Controls.Add(searchCaptionLabel);
            searchPanel.Controls.Add(searchTitleLabel);
            searchPanel.Location = new Point(20, 20);
            searchPanel.Name = "searchPanel";
            searchPanel.Size = new Size(383, 638);
            searchPanel.TabIndex = 0;
            // 
            // patientGrid
            // 
            patientGrid.AllowUserToAddRows = false;
            patientGrid.AllowUserToDeleteRows = false;
            patientGrid.AllowUserToResizeRows = false;
            patientGrid.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            patientGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            patientGrid.BackgroundColor = Color.White;
            patientGrid.BorderStyle = BorderStyle.None;
            patientGrid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            patientGrid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = Color.FromArgb(239, 243, 246);
            dataGridViewCellStyle3.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            dataGridViewCellStyle3.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle3.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle3.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.True;
            patientGrid.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle3;
            patientGrid.ColumnHeadersHeight = 36;
            patientGrid.Columns.AddRange(new DataGridViewColumn[] { patientNumberColumn, patientNameColumn, patientPhoneColumn, patientStatusColumn });
            dataGridViewCellStyle4.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle4.BackColor = SystemColors.Window;
            dataGridViewCellStyle4.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle4.ForeColor = SystemColors.ControlText;
            dataGridViewCellStyle4.SelectionBackColor = Color.FromArgb(211, 235, 230);
            dataGridViewCellStyle4.SelectionForeColor = Color.FromArgb(43, 51, 58);
            dataGridViewCellStyle4.WrapMode = DataGridViewTriState.False;
            patientGrid.DefaultCellStyle = dataGridViewCellStyle4;
            patientGrid.EnableHeadersVisualStyles = false;
            patientGrid.Location = new Point(16, 107);
            patientGrid.MultiSelect = false;
            patientGrid.Name = "patientGrid";
            patientGrid.RowHeadersVisible = false;
            patientGrid.RowHeadersWidth = 51;
            patientGrid.RowTemplate.Height = 34;
            patientGrid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            patientGrid.Size = new Size(349, 513);
            patientGrid.TabIndex = 4;
            // 
            // patientNumberColumn
            // 
            patientNumberColumn.FillWeight = 115F;
            patientNumberColumn.HeaderText = "Number";
            patientNumberColumn.MinimumWidth = 6;
            patientNumberColumn.Name = "patientNumberColumn";
            patientNumberColumn.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // patientNameColumn
            // 
            patientNameColumn.FillWeight = 125F;
            patientNameColumn.HeaderText = "Name";
            patientNameColumn.MinimumWidth = 6;
            patientNameColumn.Name = "patientNameColumn";
            patientNameColumn.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // patientPhoneColumn
            // 
            patientPhoneColumn.FillWeight = 105F;
            patientPhoneColumn.HeaderText = "Phone";
            patientPhoneColumn.MinimumWidth = 6;
            patientPhoneColumn.Name = "patientPhoneColumn";
            patientPhoneColumn.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // patientStatusColumn
            // 
            patientStatusColumn.FillWeight = 70F;
            patientStatusColumn.HeaderText = "Status";
            patientStatusColumn.MinimumWidth = 6;
            patientStatusColumn.Name = "patientStatusColumn";
            patientStatusColumn.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // includeInactiveCheckBox
            // 
            includeInactiveCheckBox.Location = new Point(286, 45);
            includeInactiveCheckBox.Name = "includeInactiveCheckBox";
            includeInactiveCheckBox.Size = new Size(104, 56);
            includeInactiveCheckBox.TabIndex = 3;
            includeInactiveCheckBox.Text = "Include\ninactive";
            includeInactiveCheckBox.UseVisualStyleBackColor = true;
            // 
            // searchBox
            // 
            searchBox.Location = new Point(70, 47);
            searchBox.PlaceholderText = "Name, number or phone";
            searchBox.Name = "searchBox";
            searchBox.Size = new Size(215, 27);
            searchBox.TabIndex = 2;
            // 
            // searchCaptionLabel
            // 
            searchCaptionLabel.ForeColor = Color.FromArgb(113, 122, 129);
            searchCaptionLabel.Location = new Point(3, 47);
            searchCaptionLabel.Name = "searchCaptionLabel";
            searchCaptionLabel.Size = new Size(65, 26);
            searchCaptionLabel.TabIndex = 1;
            searchCaptionLabel.Text = "Search:";
            searchCaptionLabel.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // searchTitleLabel
            // 
            searchTitleLabel.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            searchTitleLabel.ForeColor = Color.FromArgb(43, 51, 58);
            searchTitleLabel.Location = new Point(16, 10);
            searchTitleLabel.Name = "searchTitleLabel";
            searchTitleLabel.Size = new Size(374, 32);
            searchTitleLabel.TabIndex = 0;
            searchTitleLabel.Text = "Find a patient";
            searchTitleLabel.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // headerPanel
            // 
            headerPanel.BackColor = Color.White;
            headerPanel.Controls.Add(dateLabel);
            headerPanel.Controls.Add(titleLabel);
            headerPanel.Dock = DockStyle.Top;
            headerPanel.Location = new Point(0, 0);
            headerPanel.Name = "headerPanel";
            headerPanel.Size = new Size(1084, 78);
            headerPanel.TabIndex = 0;
            // 
            // dateLabel
            // 
            dateLabel.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            dateLabel.ForeColor = Color.Gray;
            dateLabel.Location = new Point(800, 0);
            dateLabel.Name = "dateLabel";
            dateLabel.Size = new Size(260, 66);
            dateLabel.TabIndex = 1;
            dateLabel.TextAlign = ContentAlignment.MiddleRight;
            // 
            // titleLabel
            // 
            titleLabel.Font = new Font("Segoe UI", 22F, FontStyle.Bold);
            titleLabel.ForeColor = Color.FromArgb(35, 44, 52);
            titleLabel.Location = new Point(20, 9);
            titleLabel.Name = "titleLabel";
            titleLabel.Size = new Size(300, 57);
            titleLabel.TabIndex = 0;
            titleLabel.Text = "Patients";
            titleLabel.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // receptionistPatients
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(240, 246, 249);
            ClientSize = new Size(1300, 780);
            Controls.Add(mainPanel);
            Controls.Add(sidebarPanel);
            MinimumSize = new Size(1200, 700);
            Name = "receptionistPatients";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Family Care Clinic | Patients";
            sidebarPanel.ResumeLayout(false);
            navigationPanel.ResumeLayout(false);
            mainPanel.ResumeLayout(false);
            contentPanel.ResumeLayout(false);
            historyPanel.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)historyGrid).EndInit();
            profilePanel.ResumeLayout(false);
            profilePanel.PerformLayout();
            searchPanel.ResumeLayout(false);
            searchPanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)patientGrid).EndInit();
            headerPanel.ResumeLayout(false);
            ResumeLayout(false);
        }

        private FlowLayoutPanel navigationPanel;
        private Button dashboardButton;
        private Button patientsButton;
        private Button appointmentsButton;
        private Button billingButton;
        private Label clinicNameLabel;
    }
}

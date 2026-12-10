namespace Clinic_Appoinment_And_Patient_Record_System.Receptionist
{
    partial class receptionistAppointments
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
        private Panel bookingPanel;
        private Label bookingTitleLabel;
        private Label patientLabel;
        private ComboBox patientComboBox;
        private Label providerLabel;
        private ComboBox providerComboBox;
        private Label typeLabel;
        private ComboBox typeComboBox;
        private Label dateLabelInput;
        private DateTimePicker appointmentDatePicker;
        private Button findSlotsButton;
        private Label availableSlotsLabel;
        private Label timeSlotLabel;
        private DataGridView timeSlotsGrid;
        private DataGridViewTextBoxColumn timeSlotColumn1;
        private DataGridViewTextBoxColumn timeSlotColumn2;
        private DataGridViewTextBoxColumn timeSlotColumn3;
        private Label reasonLabel;
        private TextBox reasonTextBox;
        private Button bookAppointmentButton;
        private Button clearButton;
        private Panel appointmentsPanel;
        private Label appointmentsTitleLabel;
        private Label showLabel;
        private DateTimePicker filterDatePicker;
        private CheckBox allDatesCheckBox;
        private ComboBox providerFilterComboBox;
        private DataGridView appointmentsGrid;
        private DataGridViewTextBoxColumn appointmentDateColumn;
        private DataGridViewTextBoxColumn appointmentTimeColumn;
        private DataGridViewTextBoxColumn appointmentPatientColumn;
        private DataGridViewTextBoxColumn appointmentProviderColumn;
        private DataGridViewTextBoxColumn appointmentTypeColumn;
        private DataGridViewTextBoxColumn appointmentStatusColumn;
        private DataGridViewTextBoxColumn appointmentReasonColumn;
        private Button confirmButton;
        private Button rescheduleButton;
        private Button cancelAppointmentButton;
        private Button checkInButton;
        private Button viewHistoryButton;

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
            DataGridViewCellStyle dataGridViewCellStyle13 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle14 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle15 = new DataGridViewCellStyle();
            sidebarPanel = new Panel();
            navigationPanel = new FlowLayoutPanel();
            dashboardButton = new Button();
            patientsButton = new Button();
            appointmentsButton = new Button();
            billingButton = new Button();
            clinicNameLabel = new Label();
            userLabel = new Label();
            logoutButton = new Button();
            mainPanel = new Panel();
            contentPanel = new Panel();
            bookingPanel = new Panel();
            bookingTitleLabel = new Label();
            patientLabel = new Label();
            patientComboBox = new ComboBox();
            providerLabel = new Label();
            providerComboBox = new ComboBox();
            typeLabel = new Label();
            typeComboBox = new ComboBox();
            dateLabelInput = new Label();
            appointmentDatePicker = new DateTimePicker();
            findSlotsButton = new Button();
            availableSlotsLabel = new Label();
            timeSlotLabel = new Label();
            timeSlotsGrid = new DataGridView();
            timeSlotColumn1 = new DataGridViewTextBoxColumn();
            timeSlotColumn2 = new DataGridViewTextBoxColumn();
            timeSlotColumn3 = new DataGridViewTextBoxColumn();
            reasonLabel = new Label();
            reasonTextBox = new TextBox();
            bookAppointmentButton = new Button();
            clearButton = new Button();
            appointmentsPanel = new Panel();
            appointmentsTitleLabel = new Label();
            showLabel = new Label();
            filterDatePicker = new DateTimePicker();
            allDatesCheckBox = new CheckBox();
            providerFilterComboBox = new ComboBox();
            appointmentsGrid = new DataGridView();
            appointmentDateColumn = new DataGridViewTextBoxColumn();
            appointmentTimeColumn = new DataGridViewTextBoxColumn();
            appointmentPatientColumn = new DataGridViewTextBoxColumn();
            appointmentProviderColumn = new DataGridViewTextBoxColumn();
            appointmentTypeColumn = new DataGridViewTextBoxColumn();
            appointmentStatusColumn = new DataGridViewTextBoxColumn();
            appointmentReasonColumn = new DataGridViewTextBoxColumn();
            confirmButton = new Button();
            rescheduleButton = new Button();
            cancelAppointmentButton = new Button();
            checkInButton = new Button();
            viewHistoryButton = new Button();
            headerPanel = new Panel();
            titleLabel = new Label();
            dateLabel = new Label();
            sidebarPanel.SuspendLayout();
            navigationPanel.SuspendLayout();
            mainPanel.SuspendLayout();
            contentPanel.SuspendLayout();
            bookingPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)timeSlotsGrid).BeginInit();
            appointmentsPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)appointmentsGrid).BeginInit();
            headerPanel.SuspendLayout();
            SuspendLayout();
            // 
            // sidebarPanel
            // 
            sidebarPanel.BackColor = Color.FromArgb(25, 63, 96);
            sidebarPanel.Controls.Add(navigationPanel);
            sidebarPanel.Controls.Add(clinicNameLabel);
            sidebarPanel.Controls.Add(userLabel);
            sidebarPanel.Controls.Add(logoutButton);
            sidebarPanel.Dock = DockStyle.Left;
            sidebarPanel.Location = new Point(0, 0);
            sidebarPanel.Name = "sidebarPanel";
            sidebarPanel.Size = new Size(216, 731);
            sidebarPanel.TabIndex = 1;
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
            navigationPanel.TabIndex = 9;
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
            patientsButton.BackColor = Color.FromArgb(25, 63, 96);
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
            appointmentsButton.BackColor = Color.FromArgb(0, 145, 137);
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
            // clinicNameLabel
            // 
            clinicNameLabel.BackColor = Color.FromArgb(25, 63, 96);
            clinicNameLabel.Dock = DockStyle.Top;
            clinicNameLabel.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            clinicNameLabel.ForeColor = Color.White;
            clinicNameLabel.Location = new Point(0, 0);
            clinicNameLabel.Name = "clinicNameLabel";
            clinicNameLabel.Padding = new Padding(20, 18, 0, 0);
            clinicNameLabel.Size = new Size(216, 81);
            clinicNameLabel.TabIndex = 8;
            clinicNameLabel.Text = "Front Desk";
            // 
            // userLabel
            // 
            userLabel.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            userLabel.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            userLabel.ForeColor = Color.White;
            userLabel.Location = new Point(18, 634);
            userLabel.Name = "userLabel";
            userLabel.Size = new Size(156, 38);
            userLabel.TabIndex = 5;
            userLabel.Text = "Receptionist";
            // 
            // logoutButton
            // 
            logoutButton.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            logoutButton.BackColor = Color.FromArgb(47, 84, 121);
            logoutButton.FlatAppearance.BorderSize = 0;
            logoutButton.FlatStyle = FlatStyle.Flat;
            logoutButton.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            logoutButton.ForeColor = Color.White;
            logoutButton.Location = new Point(18, 681);
            logoutButton.Name = "logoutButton";
            logoutButton.Size = new Size(156, 32);
            logoutButton.TabIndex = 6;
            logoutButton.Text = "Log out";
            logoutButton.UseVisualStyleBackColor = false;
            // 
            // mainPanel
            // 
            mainPanel.BackColor = Color.FromArgb(240, 246, 249);
            mainPanel.Controls.Add(contentPanel);
            mainPanel.Controls.Add(headerPanel);
            mainPanel.Dock = DockStyle.Fill;
            mainPanel.Location = new Point(216, 0);
            mainPanel.Name = "mainPanel";
            mainPanel.Size = new Size(1011, 731);
            mainPanel.TabIndex = 0;
            // 
            // contentPanel
            // 
            contentPanel.BackColor = Color.FromArgb(240, 246, 249);
            contentPanel.Controls.Add(bookingPanel);
            contentPanel.Controls.Add(appointmentsPanel);
            contentPanel.Dock = DockStyle.Fill;
            contentPanel.Location = new Point(0, 81);
            contentPanel.Name = "contentPanel";
            contentPanel.Size = new Size(1011, 650);
            contentPanel.TabIndex = 0;
            // 
            // bookingPanel
            // 
            bookingPanel.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            bookingPanel.BackColor = Color.White;
            bookingPanel.BorderStyle = BorderStyle.FixedSingle;
            bookingPanel.Controls.Add(bookingTitleLabel);
            bookingPanel.Controls.Add(patientLabel);
            bookingPanel.Controls.Add(patientComboBox);
            bookingPanel.Controls.Add(providerLabel);
            bookingPanel.Controls.Add(providerComboBox);
            bookingPanel.Controls.Add(typeLabel);
            bookingPanel.Controls.Add(typeComboBox);
            bookingPanel.Controls.Add(dateLabelInput);
            bookingPanel.Controls.Add(appointmentDatePicker);
            bookingPanel.Controls.Add(findSlotsButton);
            bookingPanel.Controls.Add(availableSlotsLabel);
            bookingPanel.Controls.Add(timeSlotLabel);
            bookingPanel.Controls.Add(timeSlotsGrid);
            bookingPanel.Controls.Add(reasonLabel);
            bookingPanel.Controls.Add(reasonTextBox);
            bookingPanel.Controls.Add(bookAppointmentButton);
            bookingPanel.Controls.Add(clearButton);
            bookingPanel.Location = new Point(21, 19);
            bookingPanel.Name = "bookingPanel";
            bookingPanel.Size = new Size(358, 619);
            bookingPanel.TabIndex = 0;
            // 
            // bookingTitleLabel
            // 
            bookingTitleLabel.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            bookingTitleLabel.ForeColor = Color.FromArgb(43, 51, 58);
            bookingTitleLabel.Location = new Point(14, 10);
            bookingTitleLabel.Name = "bookingTitleLabel";
            bookingTitleLabel.Size = new Size(329, 27);
            bookingTitleLabel.TabIndex = 0;
            bookingTitleLabel.Text = "Book a new appointment";
            bookingTitleLabel.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // patientLabel
            // 
            patientLabel.ForeColor = Color.FromArgb(113, 122, 129);
            patientLabel.Location = new Point(14, 46);
            patientLabel.Name = "patientLabel";
            patientLabel.Size = new Size(76, 25);
            patientLabel.TabIndex = 1;
            patientLabel.Text = "Patient *";
            patientLabel.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // patientComboBox
            // 
            patientComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
            patientComboBox.Location = new Point(96, 46);
            patientComboBox.Name = "patientComboBox";
            patientComboBox.Size = new Size(244, 28);
            patientComboBox.TabIndex = 2;
            // 
            // providerLabel
            // 
            providerLabel.ForeColor = Color.FromArgb(113, 122, 129);
            providerLabel.Location = new Point(14, 78);
            providerLabel.Name = "providerLabel";
            providerLabel.Size = new Size(76, 25);
            providerLabel.TabIndex = 3;
            providerLabel.Text = "Provider *";
            providerLabel.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // providerComboBox
            // 
            providerComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
            providerComboBox.Location = new Point(96, 78);
            providerComboBox.Name = "providerComboBox";
            providerComboBox.Size = new Size(244, 28);
            providerComboBox.TabIndex = 4;
            // 
            // typeLabel
            // 
            typeLabel.ForeColor = Color.FromArgb(113, 122, 129);
            typeLabel.Location = new Point(14, 110);
            typeLabel.Name = "typeLabel";
            typeLabel.Size = new Size(76, 25);
            typeLabel.TabIndex = 5;
            typeLabel.Text = "Type *";
            typeLabel.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // typeComboBox
            // 
            typeComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
            typeComboBox.Location = new Point(96, 110);
            typeComboBox.Name = "typeComboBox";
            typeComboBox.Size = new Size(244, 28);
            typeComboBox.TabIndex = 6;
            // 
            // dateLabelInput
            // 
            dateLabelInput.ForeColor = Color.FromArgb(113, 122, 129);
            dateLabelInput.Location = new Point(14, 143);
            dateLabelInput.Name = "dateLabelInput";
            dateLabelInput.Size = new Size(76, 25);
            dateLabelInput.TabIndex = 7;
            dateLabelInput.Text = "Date *";
            dateLabelInput.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // appointmentDatePicker
            // 
            appointmentDatePicker.CustomFormat = "ddd, MMM d, yyyy";
            appointmentDatePicker.Format = DateTimePickerFormat.Custom;
            appointmentDatePicker.Location = new Point(96, 143);
            appointmentDatePicker.Name = "appointmentDatePicker";
            appointmentDatePicker.Size = new Size(244, 27);
            appointmentDatePicker.TabIndex = 8;
            // 
            // findSlotsButton
            // 
            findSlotsButton.FlatStyle = FlatStyle.Flat;
            findSlotsButton.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            findSlotsButton.Location = new Point(96, 176);
            findSlotsButton.BackColor = Color.White;
            findSlotsButton.FlatAppearance.BorderColor = Color.FromArgb(200, 210, 222);
            findSlotsButton.ForeColor = Color.FromArgb(0, 95, 90);
            findSlotsButton.UseVisualStyleBackColor = false;
            findSlotsButton.Name = "findSlotsButton";
            findSlotsButton.Size = new Size(137, 32);
            findSlotsButton.TabIndex = 9;
            findSlotsButton.Text = "Find available slots";
            // 
            // availableSlotsLabel
            // 
            availableSlotsLabel.ForeColor = Color.FromArgb(113, 122, 129);
            availableSlotsLabel.Location = new Point(14, 211);
            availableSlotsLabel.Name = "availableSlotsLabel";
            availableSlotsLabel.Size = new Size(326, 36);
            availableSlotsLabel.TabIndex = 10;
            availableSlotsLabel.Text = "26 free slot(s) for Dr. Ana Reyes - pick one:";
            availableSlotsLabel.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // timeSlotLabel
            // 
            timeSlotLabel.ForeColor = Color.FromArgb(113, 122, 129);
            timeSlotLabel.Location = new Point(14, 250);
            timeSlotLabel.Name = "timeSlotLabel";
            timeSlotLabel.Size = new Size(76, 38);
            timeSlotLabel.TabIndex = 11;
            timeSlotLabel.Text = "Time slot *";
            timeSlotLabel.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // timeSlotsGrid
            // 
            timeSlotsGrid.AllowUserToAddRows = false;
            timeSlotsGrid.AllowUserToDeleteRows = false;
            timeSlotsGrid.AllowUserToResizeColumns = false;
            timeSlotsGrid.AllowUserToResizeRows = false;
            timeSlotsGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            timeSlotsGrid.BackgroundColor = Color.White;
            timeSlotsGrid.ColumnHeadersHeight = 29;
            timeSlotsGrid.ColumnHeadersVisible = false;
            timeSlotsGrid.Columns.AddRange(new DataGridViewColumn[] { timeSlotColumn1, timeSlotColumn2, timeSlotColumn3 });
            dataGridViewCellStyle13.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle13.BackColor = SystemColors.Window;
            dataGridViewCellStyle13.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle13.ForeColor = SystemColors.ControlText;
            dataGridViewCellStyle13.SelectionBackColor = Color.FromArgb(0, 120, 215);
            dataGridViewCellStyle13.SelectionForeColor = Color.White;
            dataGridViewCellStyle13.WrapMode = DataGridViewTriState.False;
            timeSlotsGrid.DefaultCellStyle = dataGridViewCellStyle13;
            timeSlotsGrid.Location = new Point(96, 247);
            timeSlotsGrid.MultiSelect = false;
            timeSlotsGrid.Name = "timeSlotsGrid";
            timeSlotsGrid.RowHeadersVisible = false;
            timeSlotsGrid.RowHeadersWidth = 51;
            timeSlotsGrid.RowTemplate.Height = 26;
            timeSlotsGrid.ScrollBars = ScrollBars.None;
            timeSlotsGrid.SelectionMode = DataGridViewSelectionMode.CellSelect;
            timeSlotsGrid.Size = new Size(244, 180);
            timeSlotsGrid.TabIndex = 12;
            // 
            // timeSlotColumn1
            // 
            timeSlotColumn1.MinimumWidth = 6;
            timeSlotColumn1.Name = "timeSlotColumn1";
            timeSlotColumn1.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // timeSlotColumn2
            // 
            timeSlotColumn2.MinimumWidth = 6;
            timeSlotColumn2.Name = "timeSlotColumn2";
            timeSlotColumn2.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // timeSlotColumn3
            // 
            timeSlotColumn3.MinimumWidth = 6;
            timeSlotColumn3.Name = "timeSlotColumn3";
            timeSlotColumn3.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // reasonLabel
            // 
            reasonLabel.ForeColor = Color.FromArgb(113, 122, 129);
            reasonLabel.Location = new Point(14, 440);
            reasonLabel.Name = "reasonLabel";
            reasonLabel.Size = new Size(76, 25);
            reasonLabel.TabIndex = 13;
            reasonLabel.Text = "Reason *";
            reasonLabel.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // reasonTextBox
            // 
            reasonTextBox.Location = new Point(96, 437);
            reasonTextBox.Multiline = true;
            reasonTextBox.Name = "reasonTextBox";
            reasonTextBox.Size = new Size(244, 100);
            reasonTextBox.TabIndex = 14;
            // 
            // bookAppointmentButton
            // 
            bookAppointmentButton.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            bookAppointmentButton.BackColor = Color.FromArgb(0, 145, 137);
            bookAppointmentButton.FlatAppearance.BorderSize = 0;
            bookAppointmentButton.FlatStyle = FlatStyle.Flat;
            bookAppointmentButton.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            bookAppointmentButton.ForeColor = Color.White;
            bookAppointmentButton.Location = new Point(14, 567);
            bookAppointmentButton.Name = "bookAppointmentButton";
            bookAppointmentButton.Size = new Size(140, 32);
            bookAppointmentButton.TabIndex = 15;
            bookAppointmentButton.Text = "Book Appointment";
            bookAppointmentButton.UseVisualStyleBackColor = false;
            // 
            // clearButton
            // 
            clearButton.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            clearButton.FlatStyle = FlatStyle.Flat;
            clearButton.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            clearButton.Location = new Point(162, 567);
            clearButton.BackColor = Color.White;
            clearButton.FlatAppearance.BorderColor = Color.FromArgb(200, 210, 222);
            clearButton.ForeColor = Color.FromArgb(0, 95, 90);
            clearButton.UseVisualStyleBackColor = false;
            clearButton.Name = "clearButton";
            clearButton.Size = new Size(69, 32);
            clearButton.TabIndex = 16;
            clearButton.Text = "Clear";
            // 
            // appointmentsPanel
            // 
            appointmentsPanel.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            appointmentsPanel.BackColor = Color.White;
            appointmentsPanel.BorderStyle = BorderStyle.FixedSingle;
            appointmentsPanel.Controls.Add(appointmentsTitleLabel);
            appointmentsPanel.Controls.Add(showLabel);
            appointmentsPanel.Controls.Add(filterDatePicker);
            appointmentsPanel.Controls.Add(allDatesCheckBox);
            appointmentsPanel.Controls.Add(providerFilterComboBox);
            appointmentsPanel.Controls.Add(appointmentsGrid);
            appointmentsPanel.Controls.Add(confirmButton);
            appointmentsPanel.Controls.Add(rescheduleButton);
            appointmentsPanel.Controls.Add(cancelAppointmentButton);
            appointmentsPanel.Controls.Add(checkInButton);
            appointmentsPanel.Controls.Add(viewHistoryButton);
            appointmentsPanel.Location = new Point(395, 19);
            appointmentsPanel.Name = "appointmentsPanel";
            appointmentsPanel.Size = new Size(604, 619);
            appointmentsPanel.TabIndex = 1;
            // 
            // appointmentsTitleLabel
            // 
            appointmentsTitleLabel.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            appointmentsTitleLabel.ForeColor = Color.FromArgb(43, 51, 58);
            appointmentsTitleLabel.Location = new Point(14, 10);
            appointmentsTitleLabel.Name = "appointmentsTitleLabel";
            appointmentsTitleLabel.Size = new Size(507, 27);
            appointmentsTitleLabel.TabIndex = 0;
            appointmentsTitleLabel.Text = "Appointments";
            appointmentsTitleLabel.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // showLabel
            // 
            showLabel.Location = new Point(14, 42);
            showLabel.Name = "showLabel";
            showLabel.Size = new Size(52, 25);
            showLabel.TabIndex = 1;
            showLabel.Text = "Show:";
            showLabel.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // filterDatePicker
            // 
            filterDatePicker.Format = DateTimePickerFormat.Short;
            filterDatePicker.Location = new Point(68, 42);
            filterDatePicker.Name = "filterDatePicker";
            filterDatePicker.Size = new Size(130, 27);
            filterDatePicker.TabIndex = 2;
            // 
            // allDatesCheckBox
            // 
            allDatesCheckBox.Location = new Point(208, 42);
            allDatesCheckBox.Name = "allDatesCheckBox";
            allDatesCheckBox.Size = new Size(90, 25);
            allDatesCheckBox.TabIndex = 3;
            allDatesCheckBox.Text = "All dates";
            // 
            // providerFilterComboBox
            // 
            providerFilterComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
            providerFilterComboBox.Location = new Point(306, 42);
            providerFilterComboBox.Name = "providerFilterComboBox";
            providerFilterComboBox.Size = new Size(166, 28);
            providerFilterComboBox.TabIndex = 4;
            // 
            // appointmentsGrid
            // 
            appointmentsGrid.AllowUserToAddRows = false;
            appointmentsGrid.AllowUserToDeleteRows = false;
            appointmentsGrid.AllowUserToResizeRows = false;
            appointmentsGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            appointmentsGrid.BackgroundColor = Color.White;
            appointmentsGrid.BorderStyle = BorderStyle.None;
            appointmentsGrid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            appointmentsGrid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle14.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle14.BackColor = Color.FromArgb(239, 243, 246);
            dataGridViewCellStyle14.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            dataGridViewCellStyle14.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle14.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle14.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle14.WrapMode = DataGridViewTriState.True;
            appointmentsGrid.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle14;
            appointmentsGrid.ColumnHeadersHeight = 36;
            appointmentsGrid.Columns.AddRange(new DataGridViewColumn[] { appointmentDateColumn, appointmentTimeColumn, appointmentPatientColumn, appointmentProviderColumn, appointmentTypeColumn, appointmentStatusColumn, appointmentReasonColumn });
            dataGridViewCellStyle15.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle15.BackColor = SystemColors.Window;
            dataGridViewCellStyle15.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle15.ForeColor = SystemColors.ControlText;
            dataGridViewCellStyle15.SelectionBackColor = Color.FromArgb(211, 235, 230);
            dataGridViewCellStyle15.SelectionForeColor = Color.FromArgb(43, 51, 58);
            dataGridViewCellStyle15.WrapMode = DataGridViewTriState.True;
            appointmentsGrid.DefaultCellStyle = dataGridViewCellStyle15;
            appointmentsGrid.EnableHeadersVisualStyles = false;
            appointmentsGrid.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            appointmentsGrid.Location = new Point(14, 74);
            appointmentsGrid.MultiSelect = false;
            appointmentsGrid.Name = "appointmentsGrid";
            appointmentsGrid.RowHeadersVisible = false;
            appointmentsGrid.RowHeadersWidth = 51;
            appointmentsGrid.RowTemplate.Height = 32;
            appointmentsGrid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            appointmentsGrid.Size = new Size(574, 483);
            appointmentsGrid.TabIndex = 5;
            // 
            // appointmentDateColumn
            // 
            appointmentDateColumn.FillWeight = 55F;
            appointmentDateColumn.HeaderText = "Date";
            appointmentDateColumn.MinimumWidth = 6;
            appointmentDateColumn.Name = "appointmentDateColumn";
            // 
            // appointmentTimeColumn
            // 
            appointmentTimeColumn.FillWeight = 58F;
            appointmentTimeColumn.HeaderText = "Time";
            appointmentTimeColumn.MinimumWidth = 6;
            appointmentTimeColumn.Name = "appointmentTimeColumn";
            // 
            // appointmentPatientColumn
            // 
            appointmentPatientColumn.FillWeight = 92F;
            appointmentPatientColumn.HeaderText = "Patient";
            appointmentPatientColumn.MinimumWidth = 6;
            appointmentPatientColumn.Name = "appointmentPatientColumn";
            // 
            // appointmentProviderColumn
            // 
            appointmentProviderColumn.FillWeight = 104F;
            appointmentProviderColumn.HeaderText = "Provider";
            appointmentProviderColumn.MinimumWidth = 6;
            appointmentProviderColumn.Name = "appointmentProviderColumn";
            // 
            // appointmentTypeColumn
            // 
            appointmentTypeColumn.FillWeight = 86F;
            appointmentTypeColumn.HeaderText = "Type";
            appointmentTypeColumn.MinimumWidth = 6;
            appointmentTypeColumn.Name = "appointmentTypeColumn";
            // 
            // appointmentStatusColumn
            // 
            appointmentStatusColumn.FillWeight = 82F;
            appointmentStatusColumn.HeaderText = "Status";
            appointmentStatusColumn.MinimumWidth = 6;
            appointmentStatusColumn.Name = "appointmentStatusColumn";
            // 
            // appointmentReasonColumn
            // 
            appointmentReasonColumn.FillWeight = 76F;
            appointmentReasonColumn.HeaderText = "Reason";
            appointmentReasonColumn.MinimumWidth = 6;
            appointmentReasonColumn.Name = "appointmentReasonColumn";
            // 
            // confirmButton
            // 
            confirmButton.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            confirmButton.FlatStyle = FlatStyle.Flat;
            confirmButton.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            confirmButton.Location = new Point(14, 567);
            confirmButton.BackColor = Color.FromArgb(0, 145, 137);
            confirmButton.FlatAppearance.BorderSize = 0;
            confirmButton.ForeColor = Color.White;
            confirmButton.UseVisualStyleBackColor = false;
            confirmButton.Name = "confirmButton";
            confirmButton.Size = new Size(76, 32);
            confirmButton.TabIndex = 6;
            confirmButton.Text = "Confirm";
            // 
            // rescheduleButton
            // 
            rescheduleButton.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            rescheduleButton.FlatStyle = FlatStyle.Flat;
            rescheduleButton.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            rescheduleButton.Location = new Point(98, 567);
            rescheduleButton.BackColor = Color.White;
            rescheduleButton.FlatAppearance.BorderColor = Color.FromArgb(200, 210, 222);
            rescheduleButton.ForeColor = Color.FromArgb(0, 95, 90);
            rescheduleButton.UseVisualStyleBackColor = false;
            rescheduleButton.Name = "rescheduleButton";
            rescheduleButton.Size = new Size(98, 32);
            rescheduleButton.TabIndex = 7;
            rescheduleButton.Text = "Reschedule";
            // 
            // cancelAppointmentButton
            // 
            cancelAppointmentButton.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            cancelAppointmentButton.BackColor = Color.FromArgb(190, 43, 43);
            cancelAppointmentButton.FlatAppearance.BorderSize = 0;
            cancelAppointmentButton.FlatStyle = FlatStyle.Flat;
            cancelAppointmentButton.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            cancelAppointmentButton.ForeColor = Color.White;
            cancelAppointmentButton.Location = new Point(203, 567);
            cancelAppointmentButton.Name = "cancelAppointmentButton";
            cancelAppointmentButton.Size = new Size(103, 32);
            cancelAppointmentButton.TabIndex = 8;
            cancelAppointmentButton.Text = "Cancel Appt.";
            cancelAppointmentButton.UseVisualStyleBackColor = false;
            // 
            // checkInButton
            // 
            checkInButton.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            checkInButton.BackColor = Color.FromArgb(0, 145, 137);
            checkInButton.FlatAppearance.BorderSize = 0;
            checkInButton.FlatStyle = FlatStyle.Flat;
            checkInButton.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            checkInButton.ForeColor = Color.White;
            checkInButton.Location = new Point(313, 567);
            checkInButton.Name = "checkInButton";
            checkInButton.Size = new Size(82, 32);
            checkInButton.TabIndex = 9;
            checkInButton.Text = "Check In";
            checkInButton.UseVisualStyleBackColor = false;
            // 
            // viewHistoryButton
            // 
            viewHistoryButton.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            viewHistoryButton.FlatStyle = FlatStyle.Flat;
            viewHistoryButton.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            viewHistoryButton.Location = new Point(402, 567);
            viewHistoryButton.BackColor = Color.White;
            viewHistoryButton.FlatAppearance.BorderColor = Color.FromArgb(200, 210, 222);
            viewHistoryButton.ForeColor = Color.FromArgb(0, 95, 90);
            viewHistoryButton.UseVisualStyleBackColor = false;
            viewHistoryButton.Name = "viewHistoryButton";
            viewHistoryButton.Size = new Size(103, 32);
            viewHistoryButton.TabIndex = 10;
            viewHistoryButton.Text = "View History";
            // 
            // headerPanel
            // 
            headerPanel.BackColor = Color.White;
            headerPanel.Controls.Add(titleLabel);
            headerPanel.Controls.Add(dateLabel);
            headerPanel.Dock = DockStyle.Top;
            headerPanel.Location = new Point(0, 0);
            headerPanel.Name = "headerPanel";
            headerPanel.Size = new Size(1011, 81);
            headerPanel.TabIndex = 1;
            // 
            // titleLabel
            // 
            titleLabel.Font = new Font("Segoe UI", 22F, FontStyle.Bold);
            titleLabel.ForeColor = Color.FromArgb(35, 44, 52);
            titleLabel.Location = new Point(21, 9);
            titleLabel.Name = "titleLabel";
            titleLabel.Size = new Size(311, 63);
            titleLabel.TabIndex = 0;
            titleLabel.Text = "Appointments";
            titleLabel.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // dateLabel
            // 
            dateLabel.Dock = DockStyle.Right;
            dateLabel.Font = new Font("Segoe UI", 9F);
            dateLabel.ForeColor = Color.Gray;
            dateLabel.Location = new Point(1544, 0);
            dateLabel.Name = "dateLabel";
            dateLabel.Size = new Size(260, 63);
            dateLabel.TabIndex = 1;
            dateLabel.TextAlign = ContentAlignment.MiddleRight;
            // 
            // 
            // 
            // receptionistAppointments
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1227, 731);
            Controls.Add(mainPanel);
            Controls.Add(sidebarPanel);
            Font = new Font("Segoe UI", 9F);
            MinimumSize = new Size(1069, 669);
            Name = "receptionistAppointments";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Family Care Clinic | Appointments";
            sidebarPanel.ResumeLayout(false);
            navigationPanel.ResumeLayout(false);
            mainPanel.ResumeLayout(false);
            contentPanel.ResumeLayout(false);
            bookingPanel.ResumeLayout(false);
            bookingPanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)timeSlotsGrid).EndInit();
            appointmentsPanel.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)appointmentsGrid).EndInit();
            headerPanel.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private FlowLayoutPanel navigationPanel;
        private Button dashboardButton;
        private Button patientsButton;
        private Button appointmentsButton;
        private Button billingButton;
        private Label clinicNameLabel;
    }
}
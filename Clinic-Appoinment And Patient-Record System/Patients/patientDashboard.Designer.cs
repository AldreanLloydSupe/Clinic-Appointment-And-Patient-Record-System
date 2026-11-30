namespace Clinic_Appoinment_And_Patient_Record_System.Patients
{
    partial class patientDashboard
    {
        private System.Windows.Forms.Panel headerPanel;
        private System.Windows.Forms.Label titleLabel;
        private System.Windows.Forms.Label welcomeLabel;
        private System.Windows.Forms.Panel sidebarPanel;
        private System.Windows.Forms.Button dashboardButton;
        private System.Windows.Forms.Button bookAppointmentButton;
        private System.Windows.Forms.Button myAppointmentsButton;
        private System.Windows.Forms.Button myProfileButton;
        private System.Windows.Forms.Button logoutButton;
        private System.Windows.Forms.Panel contentPanel;
        private System.Windows.Forms.Panel summaryPanel;
        private System.Windows.Forms.Panel upcomingPanel;
        private System.Windows.Forms.Label upcomingTitleLabel;
        private System.Windows.Forms.Label upcomingDetailsLabel;
        private System.Windows.Forms.Panel appointmentsPanel;
        private System.Windows.Forms.Label appointmentsTitleLabel;
        private System.Windows.Forms.DataGridView appointmentsGrid;
        private System.Windows.Forms.Button rescheduleButton;
        private System.Windows.Forms.Button cancelButton;
        private System.Windows.Forms.Panel bookingPanel;
        private System.Windows.Forms.Label bookingTitleLabel;
        private System.Windows.Forms.Label providerLabel;
        private System.Windows.Forms.Label typeLabel;
        private System.Windows.Forms.Label dateLabel;
        private System.Windows.Forms.Label availableTimesLabel;
        private System.Windows.Forms.Label reasonLabel;
        private System.Windows.Forms.ComboBox providerComboBox;
        private System.Windows.Forms.ComboBox typeComboBox;
        private System.Windows.Forms.DateTimePicker appointmentDatePicker;
        private System.Windows.Forms.TextBox reasonTextBox;
        private System.Windows.Forms.Button time0900Button;
        private System.Windows.Forms.Button time0930Button;
        private System.Windows.Forms.Button time1000Button;
        private System.Windows.Forms.Button time1100Button;
        private System.Windows.Forms.Button time1130Button;
        private System.Windows.Forms.Button time1300Button;
        private System.Windows.Forms.Button requestAppointmentButton;
        private System.Windows.Forms.Label upcomingCountLabel;
        private System.Windows.Forms.Label upcomingTextLabel;
        private System.Windows.Forms.Label waitingCountLabel;
        private System.Windows.Forms.Label waitingTextLabel;
        private System.Windows.Forms.Label completedCountLabel;
        private System.Windows.Forms.Label completedTextLabel;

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
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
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
            bookingPanel = new Panel();
            requestAppointmentButton = new Button();
            time1300Button = new Button();
            time1130Button = new Button();
            time1100Button = new Button();
            time1000Button = new Button();
            time0930Button = new Button();
            time0900Button = new Button();
            reasonTextBox = new TextBox();
            appointmentDatePicker = new DateTimePicker();
            typeComboBox = new ComboBox();
            providerComboBox = new ComboBox();
            reasonLabel = new Label();
            availableTimesLabel = new Label();
            dateLabel = new Label();
            typeLabel = new Label();
            providerLabel = new Label();
            bookingTitleLabel = new Label();
            appointmentsPanel = new Panel();
            cancelButton = new Button();
            rescheduleButton = new Button();
            appointmentsGrid = new DataGridView();
            appointmentsTitleLabel = new Label();
            upcomingPanel = new Panel();
            upcomingDetailsLabel = new Label();
            upcomingTitleLabel = new Label();
            summaryPanel = new Panel();
            completedTextLabel = new Label();
            completedCountLabel = new Label();
            waitingTextLabel = new Label();
            waitingCountLabel = new Label();
            upcomingTextLabel = new Label();
            upcomingCountLabel = new Label();
            dataGridViewTextBoxColumn1 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn2 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn3 = new DataGridViewTextBoxColumn();
            headerPanel.SuspendLayout();
            sidebarPanel.SuspendLayout();
            contentPanel.SuspendLayout();
            bookingPanel.SuspendLayout();
            appointmentsPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)appointmentsGrid).BeginInit();
            upcomingPanel.SuspendLayout();
            summaryPanel.SuspendLayout();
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
            headerPanel.Size = new Size(963, 34);
            headerPanel.TabIndex = 0;
            // 
            // welcomeLabel
            // 
            welcomeLabel.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            welcomeLabel.AutoSize = true;
            welcomeLabel.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            welcomeLabel.ForeColor = Color.White;
            welcomeLabel.Location = new Point(787, 9);
            welcomeLabel.Name = "welcomeLabel";
            welcomeLabel.Size = new Size(60, 15);
            welcomeLabel.TabIndex = 0;
            welcomeLabel.Text = "Welcome";
            // 
            // titleLabel
            // 
            titleLabel.AutoSize = true;
            titleLabel.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            titleLabel.ForeColor = Color.White;
            titleLabel.Location = new Point(13, 9);
            titleLabel.Name = "titleLabel";
            titleLabel.Size = new Size(109, 15);
            titleLabel.TabIndex = 1;
            titleLabel.Text = "Patient Dashboard";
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
            sidebarPanel.Location = new Point(0, 34);
            sidebarPanel.Name = "sidebarPanel";
            sidebarPanel.Size = new Size(153, 566);
            sidebarPanel.TabIndex = 1;
            // 
            // logoutButton
            // 
            logoutButton.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            logoutButton.FlatAppearance.BorderSize = 0;
            logoutButton.FlatStyle = FlatStyle.Flat;
            logoutButton.ForeColor = Color.White;
            logoutButton.Location = new Point(0, 172);
            logoutButton.Name = "logoutButton";
            logoutButton.Size = new Size(153, 43);
            logoutButton.TabIndex = 0;
            logoutButton.Text = "Logout";
            logoutButton.TextAlign = ContentAlignment.MiddleLeft;
            logoutButton.UseVisualStyleBackColor = true;
            // 
            // myProfileButton
            // 
            myProfileButton.FlatAppearance.BorderSize = 0;
            myProfileButton.FlatStyle = FlatStyle.Flat;
            myProfileButton.ForeColor = Color.White;
            myProfileButton.Location = new Point(0, 129);
            myProfileButton.Name = "myProfileButton";
            myProfileButton.Size = new Size(153, 43);
            myProfileButton.TabIndex = 1;
            myProfileButton.Text = "My Profile";
            myProfileButton.TextAlign = ContentAlignment.MiddleLeft;
            myProfileButton.UseVisualStyleBackColor = true;
            // 
            // myAppointmentsButton
            // 
            myAppointmentsButton.FlatAppearance.BorderSize = 0;
            myAppointmentsButton.FlatStyle = FlatStyle.Flat;
            myAppointmentsButton.ForeColor = Color.White;
            myAppointmentsButton.Location = new Point(0, 86);
            myAppointmentsButton.Name = "myAppointmentsButton";
            myAppointmentsButton.Size = new Size(153, 43);
            myAppointmentsButton.TabIndex = 2;
            myAppointmentsButton.Text = "My Appointments";
            myAppointmentsButton.TextAlign = ContentAlignment.MiddleLeft;
            myAppointmentsButton.UseVisualStyleBackColor = true;
            // 
            // bookAppointmentButton
            // 
            bookAppointmentButton.FlatAppearance.BorderSize = 0;
            bookAppointmentButton.FlatStyle = FlatStyle.Flat;
            bookAppointmentButton.ForeColor = Color.White;
            bookAppointmentButton.Location = new Point(0, 43);
            bookAppointmentButton.Name = "bookAppointmentButton";
            bookAppointmentButton.Size = new Size(153, 43);
            bookAppointmentButton.TabIndex = 3;
            bookAppointmentButton.Text = "Book Appointment";
            bookAppointmentButton.TextAlign = ContentAlignment.MiddleLeft;
            bookAppointmentButton.UseVisualStyleBackColor = true;
            // 
            // dashboardButton
            // 
            dashboardButton.BackColor = Color.FromArgb(35, 83, 125);
            dashboardButton.FlatAppearance.BorderSize = 0;
            dashboardButton.FlatStyle = FlatStyle.Flat;
            dashboardButton.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            dashboardButton.ForeColor = Color.White;
            dashboardButton.Location = new Point(0, 0);
            dashboardButton.Name = "dashboardButton";
            dashboardButton.Size = new Size(153, 43);
            dashboardButton.TabIndex = 4;
            dashboardButton.Text = "Dashboard";
            dashboardButton.TextAlign = ContentAlignment.MiddleLeft;
            dashboardButton.UseVisualStyleBackColor = false;
            // 
            // contentPanel
            // 
            contentPanel.BackColor = Color.FromArgb(241, 243, 246);
            contentPanel.Controls.Add(bookingPanel);
            contentPanel.Controls.Add(appointmentsPanel);
            contentPanel.Controls.Add(upcomingPanel);
            contentPanel.Controls.Add(summaryPanel);
            contentPanel.Dock = DockStyle.Fill;
            contentPanel.Location = new Point(153, 34);
            contentPanel.Name = "contentPanel";
            contentPanel.Padding = new Padding(12);
            contentPanel.Size = new Size(810, 566);
            contentPanel.TabIndex = 2;
            // 
            // bookingPanel
            // 
            bookingPanel.BackColor = Color.White;
            bookingPanel.BorderStyle = BorderStyle.FixedSingle;
            bookingPanel.Controls.Add(requestAppointmentButton);
            bookingPanel.Controls.Add(time1300Button);
            bookingPanel.Controls.Add(time1130Button);
            bookingPanel.Controls.Add(time1100Button);
            bookingPanel.Controls.Add(time1000Button);
            bookingPanel.Controls.Add(time0930Button);
            bookingPanel.Controls.Add(time0900Button);
            bookingPanel.Controls.Add(reasonTextBox);
            bookingPanel.Controls.Add(appointmentDatePicker);
            bookingPanel.Controls.Add(typeComboBox);
            bookingPanel.Controls.Add(providerComboBox);
            bookingPanel.Controls.Add(reasonLabel);
            bookingPanel.Controls.Add(availableTimesLabel);
            bookingPanel.Controls.Add(dateLabel);
            bookingPanel.Controls.Add(typeLabel);
            bookingPanel.Controls.Add(providerLabel);
            bookingPanel.Controls.Add(bookingTitleLabel);
            bookingPanel.Location = new Point(432, 93);
            bookingPanel.Name = "bookingPanel";
            bookingPanel.Size = new Size(364, 491);
            bookingPanel.TabIndex = 0;
            // 
            // requestAppointmentButton
            // 
            requestAppointmentButton.BackColor = Color.FromArgb(35, 83, 125);
            requestAppointmentButton.FlatStyle = FlatStyle.Flat;
            requestAppointmentButton.ForeColor = Color.White;
            requestAppointmentButton.Location = new Point(10, 293);
            requestAppointmentButton.Name = "requestAppointmentButton";
            requestAppointmentButton.Size = new Size(150, 29);
            requestAppointmentButton.TabIndex = 0;
            requestAppointmentButton.Text = "Request appointment";
            requestAppointmentButton.UseVisualStyleBackColor = false;
            // 
            // time1300Button
            // 
            time1300Button.Location = new Point(242, 196);
            time1300Button.Name = "time1300Button";
            time1300Button.Size = new Size(111, 28);
            time1300Button.TabIndex = 1;
            time1300Button.Text = "13:00";
            // 
            // time1130Button
            // 
            time1130Button.Location = new Point(126, 196);
            time1130Button.Name = "time1130Button";
            time1130Button.Size = new Size(110, 28);
            time1130Button.TabIndex = 2;
            time1130Button.Text = "11:30";
            // 
            // time1100Button
            // 
            time1100Button.Location = new Point(10, 196);
            time1100Button.Name = "time1100Button";
            time1100Button.Size = new Size(110, 28);
            time1100Button.TabIndex = 3;
            time1100Button.Text = "11:00";
            // 
            // time1000Button
            // 
            time1000Button.Location = new Point(242, 162);
            time1000Button.Name = "time1000Button";
            time1000Button.Size = new Size(111, 28);
            time1000Button.TabIndex = 4;
            time1000Button.Text = "10:00";
            // 
            // time0930Button
            // 
            time0930Button.Location = new Point(126, 162);
            time0930Button.Name = "time0930Button";
            time0930Button.Size = new Size(110, 28);
            time0930Button.TabIndex = 5;
            time0930Button.Text = "09:30";
            // 
            // time0900Button
            // 
            time0900Button.Location = new Point(10, 162);
            time0900Button.Name = "time0900Button";
            time0900Button.Size = new Size(110, 28);
            time0900Button.TabIndex = 6;
            time0900Button.Text = "09:00";
            // 
            // reasonTextBox
            // 
            reasonTextBox.Location = new Point(61, 231);
            reasonTextBox.Multiline = true;
            reasonTextBox.Name = "reasonTextBox";
            reasonTextBox.Size = new Size(263, 44);
            reasonTextBox.TabIndex = 7;
            // 
            // appointmentDatePicker
            // 
            appointmentDatePicker.Checked = false;
            appointmentDatePicker.Format = DateTimePickerFormat.Short;
            appointmentDatePicker.Location = new Point(90, 100);
            appointmentDatePicker.Name = "appointmentDatePicker";
            appointmentDatePicker.ShowCheckBox = true;
            appointmentDatePicker.Size = new Size(263, 23);
            appointmentDatePicker.TabIndex = 8;
            // 
            // typeComboBox
            // 
            typeComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
            typeComboBox.Location = new Point(90, 68);
            typeComboBox.Name = "typeComboBox";
            typeComboBox.Size = new Size(263, 23);
            typeComboBox.TabIndex = 9;
            // 
            // providerComboBox
            // 
            providerComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
            providerComboBox.Location = new Point(90, 36);
            providerComboBox.Name = "providerComboBox";
            providerComboBox.Size = new Size(263, 23);
            providerComboBox.TabIndex = 10;
            // 
            // reasonLabel
            // 
            reasonLabel.AutoSize = true;
            reasonLabel.ForeColor = Color.FromArgb(0, 55, 105);
            reasonLabel.Location = new Point(10, 231);
            reasonLabel.Name = "reasonLabel";
            reasonLabel.Size = new Size(48, 15);
            reasonLabel.TabIndex = 11;
            reasonLabel.Text = "Reason:";
            // 
            // availableTimesLabel
            // 
            availableTimesLabel.AutoSize = true;
            availableTimesLabel.ForeColor = Color.FromArgb(0, 55, 105);
            availableTimesLabel.Location = new Point(10, 139);
            availableTimesLabel.Name = "availableTimesLabel";
            availableTimesLabel.Size = new Size(87, 15);
            availableTimesLabel.TabIndex = 12;
            availableTimesLabel.Text = "Available times";
            // 
            // dateLabel
            // 
            dateLabel.AutoSize = true;
            dateLabel.ForeColor = Color.FromArgb(0, 55, 105);
            dateLabel.Location = new Point(10, 107);
            dateLabel.Name = "dateLabel";
            dateLabel.Size = new Size(31, 15);
            dateLabel.TabIndex = 13;
            dateLabel.Text = "Date";
            // 
            // typeLabel
            // 
            typeLabel.AutoSize = true;
            typeLabel.ForeColor = Color.FromArgb(0, 55, 105);
            typeLabel.Location = new Point(10, 75);
            typeLabel.Name = "typeLabel";
            typeLabel.Size = new Size(32, 15);
            typeLabel.TabIndex = 14;
            typeLabel.Text = "Type";
            // 
            // providerLabel
            // 
            providerLabel.AutoSize = true;
            providerLabel.ForeColor = Color.FromArgb(0, 55, 105);
            providerLabel.Location = new Point(10, 43);
            providerLabel.Name = "providerLabel";
            providerLabel.Size = new Size(51, 15);
            providerLabel.TabIndex = 15;
            providerLabel.Text = "Provider";
            // 
            // bookingTitleLabel
            // 
            bookingTitleLabel.AutoSize = true;
            bookingTitleLabel.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            bookingTitleLabel.ForeColor = Color.FromArgb(0, 55, 105);
            bookingTitleLabel.Location = new Point(10, 12);
            bookingTitleLabel.Name = "bookingTitleLabel";
            bookingTitleLabel.Size = new Size(127, 15);
            bookingTitleLabel.TabIndex = 16;
            bookingTitleLabel.Text = "Book an appointment";
            // 
            // appointmentsPanel
            // 
            appointmentsPanel.BackColor = Color.White;
            appointmentsPanel.BorderStyle = BorderStyle.FixedSingle;
            appointmentsPanel.Controls.Add(cancelButton);
            appointmentsPanel.Controls.Add(rescheduleButton);
            appointmentsPanel.Controls.Add(appointmentsGrid);
            appointmentsPanel.Controls.Add(appointmentsTitleLabel);
            appointmentsPanel.Location = new Point(12, 170);
            appointmentsPanel.Name = "appointmentsPanel";
            appointmentsPanel.Size = new Size(410, 414);
            appointmentsPanel.TabIndex = 1;
            // 
            // cancelButton
            // 
            cancelButton.FlatStyle = FlatStyle.Flat;
            cancelButton.ForeColor = Color.FromArgb(0, 55, 105);
            cancelButton.Location = new Point(110, 145);
            cancelButton.Name = "cancelButton";
            cancelButton.Size = new Size(64, 29);
            cancelButton.TabIndex = 0;
            cancelButton.Text = "Cancel";
            // 
            // rescheduleButton
            // 
            rescheduleButton.FlatStyle = FlatStyle.Flat;
            rescheduleButton.ForeColor = Color.FromArgb(0, 55, 105);
            rescheduleButton.Location = new Point(10, 145);
            rescheduleButton.Name = "rescheduleButton";
            rescheduleButton.Size = new Size(91, 29);
            rescheduleButton.TabIndex = 1;
            rescheduleButton.Text = "Reschedule";
            // 
            // appointmentsGrid
            // 
            appointmentsGrid.AllowUserToAddRows = false;
            appointmentsGrid.AllowUserToDeleteRows = false;
            appointmentsGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            appointmentsGrid.BackgroundColor = Color.White;
            appointmentsGrid.BorderStyle = BorderStyle.None;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(218, 227, 237);
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            dataGridViewCellStyle1.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle1.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            appointmentsGrid.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            appointmentsGrid.Columns.AddRange(new DataGridViewColumn[] { dataGridViewTextBoxColumn1, dataGridViewTextBoxColumn2, dataGridViewTextBoxColumn3 });
            appointmentsGrid.EnableHeadersVisualStyles = false;
            appointmentsGrid.Location = new Point(10, 34);
            appointmentsGrid.Name = "appointmentsGrid";
            appointmentsGrid.ReadOnly = true;
            appointmentsGrid.RowHeadersVisible = false;
            appointmentsGrid.Size = new Size(388, 105);
            appointmentsGrid.TabIndex = 2;
            // 
            // appointmentsTitleLabel
            // 
            appointmentsTitleLabel.AutoSize = true;
            appointmentsTitleLabel.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            appointmentsTitleLabel.ForeColor = Color.FromArgb(0, 55, 105);
            appointmentsTitleLabel.Location = new Point(10, 12);
            appointmentsTitleLabel.Name = "appointmentsTitleLabel";
            appointmentsTitleLabel.Size = new Size(104, 15);
            appointmentsTitleLabel.TabIndex = 3;
            appointmentsTitleLabel.Text = "My appointments";
            // 
            // upcomingPanel
            // 
            upcomingPanel.BackColor = Color.FromArgb(231, 241, 251);
            upcomingPanel.BorderStyle = BorderStyle.FixedSingle;
            upcomingPanel.Controls.Add(upcomingDetailsLabel);
            upcomingPanel.Controls.Add(upcomingTitleLabel);
            upcomingPanel.Location = new Point(12, 93);
            upcomingPanel.Name = "upcomingPanel";
            upcomingPanel.Size = new Size(410, 69);
            upcomingPanel.TabIndex = 2;
            // 
            // upcomingDetailsLabel
            // 
            upcomingDetailsLabel.AutoSize = true;
            upcomingDetailsLabel.ForeColor = Color.FromArgb(0, 55, 105);
            upcomingDetailsLabel.Location = new Point(9, 27);
            upcomingDetailsLabel.Name = "upcomingDetailsLabel";
            upcomingDetailsLabel.Size = new Size(161, 15);
            upcomingDetailsLabel.TabIndex = 0;
            upcomingDetailsLabel.Text = "No upcoming appointments.";
            // 
            // upcomingTitleLabel
            // 
            upcomingTitleLabel.AutoSize = true;
            upcomingTitleLabel.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            upcomingTitleLabel.ForeColor = Color.FromArgb(0, 55, 105);
            upcomingTitleLabel.Location = new Point(9, 8);
            upcomingTitleLabel.Name = "upcomingTitleLabel";
            upcomingTitleLabel.Size = new Size(110, 15);
            upcomingTitleLabel.TabIndex = 1;
            upcomingTitleLabel.Text = "Next appointment";
            // 
            // summaryPanel
            // 
            summaryPanel.Controls.Add(completedTextLabel);
            summaryPanel.Controls.Add(completedCountLabel);
            summaryPanel.Controls.Add(waitingTextLabel);
            summaryPanel.Controls.Add(waitingCountLabel);
            summaryPanel.Controls.Add(upcomingTextLabel);
            summaryPanel.Controls.Add(upcomingCountLabel);
            summaryPanel.Location = new Point(12, 12);
            summaryPanel.Name = "summaryPanel";
            summaryPanel.Size = new Size(784, 70);
            summaryPanel.TabIndex = 0;
            // 
            // completedTextLabel
            // 
            completedTextLabel.AutoSize = true;
            completedTextLabel.ForeColor = Color.FromArgb(0, 55, 105);
            completedTextLabel.Location = new Point(532, 44);
            completedTextLabel.Name = "completedTextLabel";
            completedTextLabel.Size = new Size(95, 15);
            completedTextLabel.TabIndex = 0;
            completedTextLabel.Text = "Completed visits";
            // 
            // completedCountLabel
            // 
            completedCountLabel.AutoSize = true;
            completedCountLabel.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            completedCountLabel.ForeColor = Color.FromArgb(0, 55, 105);
            completedCountLabel.Location = new Point(532, 8);
            completedCountLabel.Name = "completedCountLabel";
            completedCountLabel.Size = new Size(33, 37);
            completedCountLabel.TabIndex = 1;
            completedCountLabel.Text = "0";
            // 
            // waitingTextLabel
            // 
            waitingTextLabel.AutoSize = true;
            waitingTextLabel.ForeColor = Color.FromArgb(0, 55, 105);
            waitingTextLabel.Location = new Point(271, 44);
            waitingTextLabel.Name = "waitingTextLabel";
            waitingTextLabel.Size = new Size(115, 15);
            waitingTextLabel.TabIndex = 2;
            waitingTextLabel.Text = "Waiting for approval";
            // 
            // waitingCountLabel
            // 
            waitingCountLabel.AutoSize = true;
            waitingCountLabel.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            waitingCountLabel.ForeColor = Color.FromArgb(0, 55, 105);
            waitingCountLabel.Location = new Point(271, 8);
            waitingCountLabel.Name = "waitingCountLabel";
            waitingCountLabel.Size = new Size(33, 37);
            waitingCountLabel.TabIndex = 3;
            waitingCountLabel.Text = "0";
            // 
            // upcomingTextLabel
            // 
            upcomingTextLabel.AutoSize = true;
            upcomingTextLabel.ForeColor = Color.FromArgb(0, 55, 105);
            upcomingTextLabel.Location = new Point(10, 44);
            upcomingTextLabel.Name = "upcomingTextLabel";
            upcomingTextLabel.Size = new Size(63, 15);
            upcomingTextLabel.TabIndex = 4;
            upcomingTextLabel.Text = "Upcoming";
            // 
            // upcomingCountLabel
            // 
            upcomingCountLabel.AutoSize = true;
            upcomingCountLabel.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            upcomingCountLabel.ForeColor = Color.FromArgb(0, 55, 105);
            upcomingCountLabel.Location = new Point(10, 8);
            upcomingCountLabel.Name = "upcomingCountLabel";
            upcomingCountLabel.Size = new Size(33, 37);
            upcomingCountLabel.TabIndex = 5;
            upcomingCountLabel.Text = "0";
            // 
            // dataGridViewTextBoxColumn1
            // 
            dataGridViewTextBoxColumn1.HeaderText = "Date and time";
            dataGridViewTextBoxColumn1.Name = "dataGridViewTextBoxColumn1";
            dataGridViewTextBoxColumn1.ReadOnly = true;
            // 
            // dataGridViewTextBoxColumn2
            // 
            dataGridViewTextBoxColumn2.HeaderText = "Provider";
            dataGridViewTextBoxColumn2.Name = "dataGridViewTextBoxColumn2";
            dataGridViewTextBoxColumn2.ReadOnly = true;
            // 
            // dataGridViewTextBoxColumn3
            // 
            dataGridViewTextBoxColumn3.HeaderText = "Status";
            dataGridViewTextBoxColumn3.Name = "dataGridViewTextBoxColumn3";
            dataGridViewTextBoxColumn3.ReadOnly = true;
            // 
            // patientDashboard
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(963, 600);
            Controls.Add(contentPanel);
            Controls.Add(sidebarPanel);
            Controls.Add(headerPanel);
            Font = new Font("Segoe UI", 9F);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "patientDashboard";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Patient Dashboard";
            headerPanel.ResumeLayout(false);
            headerPanel.PerformLayout();
            sidebarPanel.ResumeLayout(false);
            contentPanel.ResumeLayout(false);
            bookingPanel.ResumeLayout(false);
            bookingPanel.PerformLayout();
            appointmentsPanel.ResumeLayout(false);
            appointmentsPanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)appointmentsGrid).EndInit();
            upcomingPanel.ResumeLayout(false);
            upcomingPanel.PerformLayout();
            summaryPanel.ResumeLayout(false);
            summaryPanel.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn1;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn2;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn3;
    }
}
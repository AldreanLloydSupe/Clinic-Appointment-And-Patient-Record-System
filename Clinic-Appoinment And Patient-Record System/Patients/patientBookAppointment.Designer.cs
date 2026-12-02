namespace Clinic_Appoinment_And_Patient_Record_System.Patients
{
    partial class patientBookAppointment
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
        private System.Windows.Forms.Panel bookingPanel;
        private System.Windows.Forms.Panel availableTimesPanel;
        private System.Windows.Forms.Label bookingTitleLabel;
        private System.Windows.Forms.Label providerLabel;
        private System.Windows.Forms.Label appointmentTypeLabel;
        private System.Windows.Forms.Label dateLabel;
        private System.Windows.Forms.Label reasonLabel;
        private System.Windows.Forms.Label availableTimesLabel;
        private System.Windows.Forms.Label statusLabel;
        private System.Windows.Forms.ComboBox providerComboBox;
        private System.Windows.Forms.ComboBox appointmentTypeComboBox;
        private System.Windows.Forms.DateTimePicker appointmentDatePicker;
        private System.Windows.Forms.TextBox reasonTextBox;
        private System.Windows.Forms.Button time0900Button;
        private System.Windows.Forms.Button time0930Button;
        private System.Windows.Forms.Button time1000Button;
        private System.Windows.Forms.Button time1100Button;
        private System.Windows.Forms.Button time1130Button;
        private System.Windows.Forms.Button time1300Button;
        private System.Windows.Forms.Button requestAppointmentButton;
        private System.Windows.Forms.Button clearButton;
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
            availableTimesPanel = new Panel();
            statusLabel = new Label();
            time1300Button = new Button();
            time1130Button = new Button();
            time1100Button = new Button();
            time1000Button = new Button();
            time0930Button = new Button();
            time0900Button = new Button();
            availableTimesLabel = new Label();
            bookingPanel = new Panel();
            clearButton = new Button();
            requestAppointmentButton = new Button();
            reasonTextBox = new TextBox();
            appointmentDatePicker = new DateTimePicker();
            appointmentTypeComboBox = new ComboBox();
            providerComboBox = new ComboBox();
            reasonLabel = new Label();
            dateLabel = new Label();
            appointmentTypeLabel = new Label();
            providerLabel = new Label();
            bookingTitleLabel = new Label();
            headerPanel.SuspendLayout();
            sidebarPanel.SuspendLayout();
            contentPanel.SuspendLayout();
            availableTimesPanel.SuspendLayout();
            bookingPanel.SuspendLayout();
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
            headerPanel.Size = new Size(1099, 45);
            headerPanel.TabIndex = 0;
            // 
            // welcomeLabel
            // 
            welcomeLabel.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            welcomeLabel.AutoSize = true;
            welcomeLabel.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            welcomeLabel.ForeColor = Color.White;
            welcomeLabel.Location = new Point(897, 9);
            welcomeLabel.Name = "welcomeLabel";
            welcomeLabel.Size = new Size(202, 20);
            welcomeLabel.TabIndex = 1;
            welcomeLabel.Text = "Welcome, Sample Patient A";
            // 
            // titleLabel
            // 
            titleLabel.AutoSize = true;
            titleLabel.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            titleLabel.ForeColor = Color.White;
            titleLabel.Location = new Point(13, 9);
            titleLabel.Name = "titleLabel";
            titleLabel.Size = new Size(207, 20);
            titleLabel.TabIndex = 0;
            titleLabel.Text = "Patient - Book Appointment";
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
            sidebarPanel.Location = new Point(0, 45);
            sidebarPanel.Name = "sidebarPanel";
            sidebarPanel.Size = new Size(175, 589);
            sidebarPanel.TabIndex = 1;
            // 
            // logoutButton
            // 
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
            // 
            // myProfileButton
            // 
            myProfileButton.FlatAppearance.BorderSize = 0;
            myProfileButton.FlatStyle = FlatStyle.Flat;
            myProfileButton.ForeColor = Color.White;
            myProfileButton.Location = new Point(0, 172);
            myProfileButton.Name = "myProfileButton";
            myProfileButton.Size = new Size(175, 57);
            myProfileButton.TabIndex = 3;
            myProfileButton.Text = "My Profile";
            myProfileButton.TextAlign = ContentAlignment.MiddleLeft;
            myProfileButton.UseVisualStyleBackColor = true;
            myProfileButton.Click += myProfileButton_Click;
            // 
            // myAppointmentsButton
            // 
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
            myAppointmentsButton.Click += myAppointmentsButton_Click;
            // 
            // bookAppointmentButton
            // 
            bookAppointmentButton.BackColor = Color.FromArgb(35, 83, 125);
            bookAppointmentButton.FlatAppearance.BorderSize = 0;
            bookAppointmentButton.FlatStyle = FlatStyle.Flat;
            bookAppointmentButton.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            bookAppointmentButton.ForeColor = Color.White;
            bookAppointmentButton.Location = new Point(0, 57);
            bookAppointmentButton.Name = "bookAppointmentButton";
            bookAppointmentButton.Size = new Size(175, 57);
            bookAppointmentButton.TabIndex = 1;
            bookAppointmentButton.Text = "Book Appointment";
            bookAppointmentButton.TextAlign = ContentAlignment.MiddleLeft;
            bookAppointmentButton.UseVisualStyleBackColor = false;
            // 
            // dashboardButton
            // 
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
            dashboardButton.Click += dashboardButton_Click;
            // 
            // contentPanel
            // 
            contentPanel.BackColor = Color.FromArgb(241, 243, 246);
            contentPanel.Controls.Add(availableTimesPanel);
            contentPanel.Controls.Add(bookingPanel);
            contentPanel.Dock = DockStyle.Fill;
            contentPanel.Location = new Point(175, 45);
            contentPanel.Name = "contentPanel";
            contentPanel.Padding = new Padding(12);
            contentPanel.Size = new Size(924, 589);
            contentPanel.TabIndex = 2;
            // 
            // availableTimesPanel
            // 
            availableTimesPanel.BackColor = Color.White;
            availableTimesPanel.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            availableTimesPanel.BorderStyle = BorderStyle.FixedSingle;
            availableTimesPanel.Controls.Add(statusLabel);
            availableTimesPanel.Controls.Add(time1300Button);
            availableTimesPanel.Controls.Add(time1130Button);
            availableTimesPanel.Controls.Add(time1100Button);
            availableTimesPanel.Controls.Add(time1000Button);
            availableTimesPanel.Controls.Add(time0930Button);
            availableTimesPanel.Controls.Add(time0900Button);
            availableTimesPanel.Controls.Add(availableTimesLabel);
            availableTimesPanel.Location = new Point(434, 12);
            availableTimesPanel.Name = "availableTimesPanel";
            availableTimesPanel.Size = new Size(478, 575);
            availableTimesPanel.TabIndex = 1;
            // 
            // statusLabel
            // 
            statusLabel.AutoSize = true;
            statusLabel.ForeColor = Color.FromArgb(35, 83, 125);
            statusLabel.Location = new Point(10, 118);
            statusLabel.Name = "statusLabel";
            statusLabel.Size = new Size(395, 20);
            statusLabel.TabIndex = 7;
            statusLabel.Text = "Your request is sent as Requested. The clinic will confirm it.";
            // 
            // time1300Button
            // 
            time1300Button.Enabled = false;
            time1300Button.FlatStyle = FlatStyle.Flat;
            time1300Button.ForeColor = Color.FromArgb(0, 55, 105);
            time1300Button.Location = new Point(258, 73);
            time1300Button.Name = "time1300Button";
            time1300Button.Size = new Size(116, 30);
            time1300Button.TabIndex = 8;
            time1300Button.Text = "13:00 Break";
            time1300Button.UseVisualStyleBackColor = true;
            // 
            // time1130Button
            // 
            time1130Button.FlatStyle = FlatStyle.Flat;
            time1130Button.ForeColor = Color.FromArgb(0, 55, 105);
            time1130Button.Location = new Point(134, 73);
            time1130Button.Name = "time1130Button";
            time1130Button.Size = new Size(116, 30);
            time1130Button.TabIndex = 9;
            time1130Button.Text = "11:30";
            time1130Button.UseVisualStyleBackColor = true;
            // 
            // time1100Button
            // 
            time1100Button.FlatStyle = FlatStyle.Flat;
            time1100Button.ForeColor = Color.FromArgb(0, 55, 105);
            time1100Button.Location = new Point(10, 73);
            time1100Button.Name = "time1100Button";
            time1100Button.Size = new Size(116, 30);
            time1100Button.TabIndex = 10;
            time1100Button.Text = "11:00";
            time1100Button.UseVisualStyleBackColor = true;
            // 
            // time1000Button
            // 
            time1000Button.FlatStyle = FlatStyle.Flat;
            time1000Button.ForeColor = Color.FromArgb(0, 55, 105);
            time1000Button.Location = new Point(258, 35);
            time1000Button.Name = "time1000Button";
            time1000Button.Size = new Size(116, 30);
            time1000Button.TabIndex = 11;
            time1000Button.Text = "10:00";
            time1000Button.UseVisualStyleBackColor = true;
            // 
            // time0930Button
            // 
            time0930Button.Enabled = false;
            time0930Button.FlatStyle = FlatStyle.Flat;
            time0930Button.ForeColor = Color.FromArgb(0, 55, 105);
            time0930Button.Location = new Point(134, 35);
            time0930Button.Name = "time0930Button";
            time0930Button.Size = new Size(116, 30);
            time0930Button.TabIndex = 12;
            time0930Button.Text = "09:30 Taken";
            time0930Button.UseVisualStyleBackColor = true;
            // 
            // time0900Button
            // 
            time0900Button.FlatStyle = FlatStyle.Flat;
            time0900Button.ForeColor = Color.FromArgb(0, 55, 105);
            time0900Button.Location = new Point(10, 35);
            time0900Button.Name = "time0900Button";
            time0900Button.Size = new Size(116, 30);
            time0900Button.TabIndex = 13;
            time0900Button.Text = "09:00";
            time0900Button.UseVisualStyleBackColor = true;
            // 
            // availableTimesLabel
            // 
            availableTimesLabel.AutoSize = true;
            availableTimesLabel.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            availableTimesLabel.ForeColor = Color.FromArgb(0, 55, 105);
            availableTimesLabel.Location = new Point(10, 12);
            availableTimesLabel.Name = "availableTimesLabel";
            availableTimesLabel.Size = new Size(116, 20);
            availableTimesLabel.TabIndex = 0;
            availableTimesLabel.Text = "Available times";
            // 
            // bookingPanel
            // 
            bookingPanel.BackColor = Color.White;
            bookingPanel.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            bookingPanel.BorderStyle = BorderStyle.FixedSingle;
            bookingPanel.Controls.Add(clearButton);
            bookingPanel.Controls.Add(requestAppointmentButton);
            bookingPanel.Controls.Add(reasonTextBox);
            bookingPanel.Controls.Add(appointmentDatePicker);
            bookingPanel.Controls.Add(appointmentTypeComboBox);
            bookingPanel.Controls.Add(providerComboBox);
            bookingPanel.Controls.Add(reasonLabel);
            bookingPanel.Controls.Add(dateLabel);
            bookingPanel.Controls.Add(appointmentTypeLabel);
            bookingPanel.Controls.Add(providerLabel);
            bookingPanel.Controls.Add(bookingTitleLabel);
            bookingPanel.Location = new Point(12, 12);
            bookingPanel.Name = "bookingPanel";
            bookingPanel.Size = new Size(403, 575);
            bookingPanel.TabIndex = 0;
            // 
            // clearButton
            // 
            clearButton.FlatStyle = FlatStyle.Flat;
            clearButton.ForeColor = Color.FromArgb(35, 83, 125);
            clearButton.Location = new Point(172, 206);
            clearButton.Name = "clearButton";
            clearButton.Size = new Size(59, 30);
            clearButton.TabIndex = 6;
            clearButton.Text = "Clear";
            clearButton.UseVisualStyleBackColor = true;
            clearButton.Click += clearButton_Click;
            // 
            // requestAppointmentButton
            // 
            requestAppointmentButton.BackColor = Color.FromArgb(35, 83, 125);
            requestAppointmentButton.FlatAppearance.BorderSize = 0;
            requestAppointmentButton.FlatStyle = FlatStyle.Flat;
            requestAppointmentButton.ForeColor = Color.White;
            requestAppointmentButton.Location = new Point(10, 206);
            requestAppointmentButton.Name = "requestAppointmentButton";
            requestAppointmentButton.Size = new Size(154, 30);
            requestAppointmentButton.TabIndex = 5;
            requestAppointmentButton.Text = "Request appointment";
            requestAppointmentButton.UseVisualStyleBackColor = false;
            requestAppointmentButton.Click += requestAppointmentButton_Click;
            // 
            // reasonTextBox
            // 
            reasonTextBox.Location = new Point(146, 138);
            reasonTextBox.Multiline = true;
            reasonTextBox.Name = "reasonTextBox";
            reasonTextBox.ScrollBars = ScrollBars.Vertical;
            reasonTextBox.Size = new Size(228, 60);
            reasonTextBox.TabIndex = 4;
            // 
            // appointmentDatePicker
            // 
            appointmentDatePicker.CustomFormat = "MM/dd/yyyy";
            appointmentDatePicker.Format = DateTimePickerFormat.Custom;
            appointmentDatePicker.Location = new Point(146, 104);
            appointmentDatePicker.Name = "appointmentDatePicker";
            appointmentDatePicker.Size = new Size(228, 27);
            appointmentDatePicker.TabIndex = 3;
            // 
            // appointmentTypeComboBox
            // 
            appointmentTypeComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
            appointmentTypeComboBox.FormattingEnabled = true;
            appointmentTypeComboBox.Items.AddRange(new object[] { "Consultation (30 min)", "Follow-up (30 min)", "Annual check-up (60 min)" });
            appointmentTypeComboBox.Location = new Point(146, 70);
            appointmentTypeComboBox.Name = "appointmentTypeComboBox";
            appointmentTypeComboBox.Size = new Size(228, 28);
            appointmentTypeComboBox.TabIndex = 7;
            // 
            // providerComboBox
            // 
            providerComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
            providerComboBox.FormattingEnabled = true;
            providerComboBox.Items.AddRange(new object[] { "Dr. Provider 1 (General)", "Dr. Provider 2 (Pediatrics)", "Dr. Provider 3 (Dental)" });
            providerComboBox.Location = new Point(146, 36);
            providerComboBox.Name = "providerComboBox";
            providerComboBox.Size = new Size(228, 28);
            providerComboBox.TabIndex = 8;
            // 
            // reasonLabel
            // 
            reasonLabel.AutoSize = true;
            reasonLabel.ForeColor = Color.FromArgb(0, 55, 105);
            reasonLabel.Location = new Point(10, 145);
            reasonLabel.Name = "reasonLabel";
            reasonLabel.Size = new Size(110, 20);
            reasonLabel.TabIndex = 4;
            reasonLabel.Text = "Reason for visit";
            // 
            // dateLabel
            // 
            dateLabel.AutoSize = true;
            dateLabel.ForeColor = Color.FromArgb(0, 55, 105);
            dateLabel.Location = new Point(10, 111);
            dateLabel.Name = "dateLabel";
            dateLabel.Size = new Size(41, 20);
            dateLabel.TabIndex = 3;
            dateLabel.Text = "Date";
            // 
            // appointmentTypeLabel
            // 
            appointmentTypeLabel.AutoSize = true;
            appointmentTypeLabel.ForeColor = Color.FromArgb(0, 55, 105);
            appointmentTypeLabel.Location = new Point(10, 77);
            appointmentTypeLabel.Name = "appointmentTypeLabel";
            appointmentTypeLabel.Size = new Size(130, 20);
            appointmentTypeLabel.TabIndex = 2;
            appointmentTypeLabel.Text = "Appointment type";
            // 
            // providerLabel
            // 
            providerLabel.AutoSize = true;
            providerLabel.ForeColor = Color.FromArgb(0, 55, 105);
            providerLabel.Location = new Point(10, 43);
            providerLabel.Name = "providerLabel";
            providerLabel.Size = new Size(64, 20);
            providerLabel.TabIndex = 1;
            providerLabel.Text = "Provider";
            // 
            // bookingTitleLabel
            // 
            bookingTitleLabel.AutoSize = true;
            bookingTitleLabel.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            bookingTitleLabel.ForeColor = Color.FromArgb(0, 55, 105);
            bookingTitleLabel.Location = new Point(10, 12);
            bookingTitleLabel.Name = "bookingTitleLabel";
            bookingTitleLabel.Size = new Size(193, 20);
            bookingTitleLabel.TabIndex = 0;
            bookingTitleLabel.Text = "New appointment request";
            // 
            // patientBookAppointment
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1099, 634);
            Controls.Add(contentPanel);
            Controls.Add(sidebarPanel);
            Controls.Add(headerPanel);
            MinimumSize = new Size(850, 550);
            FormBorderStyle = FormBorderStyle.Sizable;
            MaximizeBox = true;
            Name = "patientBookAppointment";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Patient - Book Appointment";
            headerPanel.ResumeLayout(false);
            headerPanel.PerformLayout();
            sidebarPanel.ResumeLayout(false);
            contentPanel.ResumeLayout(false);
            availableTimesPanel.ResumeLayout(false);
            availableTimesPanel.PerformLayout();
            bookingPanel.ResumeLayout(false);
            bookingPanel.PerformLayout();
            ResumeLayout(false);
        }

        private static void ConfigureSidebarButton(Button button, string text, int top)
        {
            button.FlatAppearance.BorderSize = 0;
            button.FlatStyle = FlatStyle.Flat;
            button.ForeColor = Color.White;
            button.Location = new Point(0, top);
            button.Name = text.Replace(" ", string.Empty) + "Button";
            button.Size = new Size(150, 38);
            button.TabIndex = top / 38;
            button.Text = text;
            button.TextAlign = ContentAlignment.MiddleLeft;
            button.UseVisualStyleBackColor = true;
        }

        private static void ConfigureFieldLabel(Label label, string text, int left, int top)
        {
            label.AutoSize = true;
            label.ForeColor = Color.FromArgb(0, 55, 105);
            label.Location = new Point(left, top);
            label.Name = text.Replace(" ", string.Empty) + "Label";
            label.TabIndex = top;
            label.Text = text;
        }

        private static void ConfigureComboBox(ComboBox comboBox, int left, int top, string[] items)
        {
            comboBox.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBox.FormattingEnabled = true;
            comboBox.Items.AddRange(items);
            comboBox.Location = new Point(left, top);
            comboBox.Size = new Size(244, 23);
            comboBox.SelectedIndex = 0;
        }

        private static void ConfigureTimeButton(Button button, string text, int left, int top)
        {
            button.FlatStyle = FlatStyle.Flat;
            button.ForeColor = Color.FromArgb(0, 55, 105);
            button.Location = new Point(left, top);
            button.Size = new Size(116, 30);
            button.Text = text;
            button.UseVisualStyleBackColor = true;
        }

        #endregion
    }
}
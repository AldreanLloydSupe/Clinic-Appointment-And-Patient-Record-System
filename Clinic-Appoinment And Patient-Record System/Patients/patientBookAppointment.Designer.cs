namespace Clinic_Appoinment_And_Patient_Record_System.Patients
{
    partial class patientBookAppointment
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
        private TableLayoutPanel contentLayout;
        private Panel bookingPanel;
        private Label bookingTitleLabel;
        private Label providerLabel;
        private ComboBox providerComboBox;
        private Label appointmentTypeLabel;
        private ComboBox appointmentTypeComboBox;
        private Label appointmentDateLabel;
        private DateTimePicker appointmentDatePicker;
        private Label reasonLabel;
        private TextBox reasonTextBox;
        private Label statusLabel;
        private Button requestAppointmentButton;
        private Button clearButton;
        private Panel timesPanel;
        private FlowLayoutPanel slotsFlowPanel;
        private Label slotsInfoLabel;
        private Label timesTitleLabel;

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
            contentLayout = new TableLayoutPanel();
            bookingPanel = new Panel();
            bookingTitleLabel = new Label();
            providerLabel = new Label();
            providerComboBox = new ComboBox();
            appointmentTypeLabel = new Label();
            appointmentTypeComboBox = new ComboBox();
            appointmentDateLabel = new Label();
            appointmentDatePicker = new DateTimePicker();
            reasonLabel = new Label();
            reasonTextBox = new TextBox();
            statusLabel = new Label();
            requestAppointmentButton = new Button();
            clearButton = new Button();
            timesPanel = new Panel();
            slotsFlowPanel = new FlowLayoutPanel();
            slotsInfoLabel = new Label();
            timesTitleLabel = new Label();
            headerPanel.SuspendLayout();
            sidebarPanel.SuspendLayout();
            contentPanel.SuspendLayout();
            contentLayout.SuspendLayout();
            bookingPanel.SuspendLayout();
            timesPanel.SuspendLayout();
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
            titleLabel.Text = "Book Appointment";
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
            myProfileButton.BackColor = Color.FromArgb(25, 63, 96);
            myProfileButton.Dock = DockStyle.Top;
            myProfileButton.FlatAppearance.BorderSize = 0;
            myProfileButton.FlatStyle = FlatStyle.Flat;
            myProfileButton.Font = new Font("Segoe UI", 10F);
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
            bookAppointmentButton.BackColor = Color.FromArgb(35, 83, 125);
            bookAppointmentButton.Dock = DockStyle.Top;
            bookAppointmentButton.FlatAppearance.BorderSize = 0;
            bookAppointmentButton.FlatStyle = FlatStyle.Flat;
            bookAppointmentButton.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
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
            contentPanel.Controls.Add(contentLayout);
            contentPanel.Dock = DockStyle.Fill;
            contentPanel.Location = new Point(220, 64);
            contentPanel.Name = "contentPanel";
            contentPanel.Padding = new Padding(16);
            contentPanel.Size = new Size(880, 596);
            contentPanel.TabIndex = 0;
            //
            // contentLayout
            //
            contentLayout.ColumnCount = 2;
            contentLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 55F));
            contentLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 45F));
            contentLayout.Controls.Add(bookingPanel, 0, 0);
            contentLayout.Controls.Add(timesPanel, 1, 0);
            contentLayout.Dock = DockStyle.Fill;
            contentLayout.Location = new Point(16, 16);
            contentLayout.Name = "contentLayout";
            contentLayout.RowCount = 1;
            contentLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            contentLayout.Size = new Size(848, 564);
            contentLayout.TabIndex = 0;
            //
            // bookingPanel
            //
            bookingPanel.AutoScroll = true;
            bookingPanel.BackColor = Color.White;
            bookingPanel.BorderStyle = BorderStyle.FixedSingle;
            bookingPanel.Controls.Add(bookingTitleLabel);
            bookingPanel.Controls.Add(providerLabel);
            bookingPanel.Controls.Add(providerComboBox);
            bookingPanel.Controls.Add(appointmentTypeLabel);
            bookingPanel.Controls.Add(appointmentTypeComboBox);
            bookingPanel.Controls.Add(appointmentDateLabel);
            bookingPanel.Controls.Add(appointmentDatePicker);
            bookingPanel.Controls.Add(reasonLabel);
            bookingPanel.Controls.Add(reasonTextBox);
            bookingPanel.Controls.Add(statusLabel);
            bookingPanel.Controls.Add(requestAppointmentButton);
            bookingPanel.Controls.Add(clearButton);
            bookingPanel.Dock = DockStyle.Fill;
            bookingPanel.Location = new Point(0, 0);
            bookingPanel.Margin = new Padding(0, 0, 12, 0);
            bookingPanel.Name = "bookingPanel";
            bookingPanel.Size = new Size(454, 564);
            bookingPanel.TabIndex = 0;
            //
            // bookingTitleLabel
            //
            bookingTitleLabel.AutoSize = true;
            bookingTitleLabel.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            bookingTitleLabel.ForeColor = Color.FromArgb(0, 55, 105);
            bookingTitleLabel.Location = new Point(20, 16);
            bookingTitleLabel.Name = "bookingTitleLabel";
            bookingTitleLabel.Size = new Size(180, 25);
            bookingTitleLabel.TabIndex = 0;
            bookingTitleLabel.Text = "Appointment details";
            //
            // providerLabel
            //
            providerLabel.AutoSize = true;
            providerLabel.ForeColor = Color.FromArgb(0, 55, 105);
            providerLabel.Location = new Point(20, 58);
            providerLabel.Name = "providerLabel";
            providerLabel.Size = new Size(73, 20);
            providerLabel.TabIndex = 1;
            providerLabel.Text = "Provider *";
            //
            // providerComboBox
            //
            providerComboBox.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            providerComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
            providerComboBox.Location = new Point(20, 82);
            providerComboBox.Name = "providerComboBox";
            providerComboBox.Size = new Size(410, 28);
            providerComboBox.TabIndex = 2;
            //
            // appointmentTypeLabel
            //
            appointmentTypeLabel.AutoSize = true;
            appointmentTypeLabel.ForeColor = Color.FromArgb(0, 55, 105);
            appointmentTypeLabel.Location = new Point(20, 122);
            appointmentTypeLabel.Name = "appointmentTypeLabel";
            appointmentTypeLabel.Size = new Size(139, 20);
            appointmentTypeLabel.TabIndex = 3;
            appointmentTypeLabel.Text = "Appointment type *";
            //
            // appointmentTypeComboBox
            //
            appointmentTypeComboBox.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            appointmentTypeComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
            appointmentTypeComboBox.Location = new Point(20, 146);
            appointmentTypeComboBox.Name = "appointmentTypeComboBox";
            appointmentTypeComboBox.Size = new Size(410, 28);
            appointmentTypeComboBox.TabIndex = 4;
            //
            // appointmentDateLabel
            //
            appointmentDateLabel.AutoSize = true;
            appointmentDateLabel.ForeColor = Color.FromArgb(0, 55, 105);
            appointmentDateLabel.Location = new Point(20, 186);
            appointmentDateLabel.Name = "appointmentDateLabel";
            appointmentDateLabel.Size = new Size(51, 20);
            appointmentDateLabel.TabIndex = 5;
            appointmentDateLabel.Text = "Date *";
            //
            // appointmentDatePicker
            //
            appointmentDatePicker.CustomFormat = "dddd, MMMM d, yyyy";
            appointmentDatePicker.Format = DateTimePickerFormat.Custom;
            appointmentDatePicker.Location = new Point(20, 210);
            appointmentDatePicker.Name = "appointmentDatePicker";
            appointmentDatePicker.Size = new Size(300, 27);
            appointmentDatePicker.TabIndex = 6;
            //
            // reasonLabel
            //
            reasonLabel.AutoSize = true;
            reasonLabel.ForeColor = Color.FromArgb(0, 55, 105);
            reasonLabel.Location = new Point(20, 250);
            reasonLabel.Name = "reasonLabel";
            reasonLabel.Size = new Size(110, 20);
            reasonLabel.TabIndex = 7;
            reasonLabel.Text = "Reason for visit";
            //
            // reasonTextBox
            //
            reasonTextBox.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            reasonTextBox.Location = new Point(20, 274);
            reasonTextBox.MaxLength = 300;
            reasonTextBox.Multiline = true;
            reasonTextBox.Name = "reasonTextBox";
            reasonTextBox.PlaceholderText = "Describe your symptoms or the reason for the visit (optional)";
            reasonTextBox.ScrollBars = ScrollBars.Vertical;
            reasonTextBox.Size = new Size(410, 90);
            reasonTextBox.TabIndex = 8;
            //
            // statusLabel
            //
            statusLabel.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            statusLabel.ForeColor = Color.FromArgb(96, 108, 122);
            statusLabel.Location = new Point(20, 374);
            statusLabel.Name = "statusLabel";
            statusLabel.Size = new Size(410, 48);
            statusLabel.TabIndex = 9;
            statusLabel.Text = "Choose a provider, type and date, then pick a free time on the right.";
            //
            // requestAppointmentButton
            //
            requestAppointmentButton.BackColor = Color.FromArgb(35, 83, 125);
            requestAppointmentButton.FlatAppearance.BorderSize = 0;
            requestAppointmentButton.FlatStyle = FlatStyle.Flat;
            requestAppointmentButton.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            requestAppointmentButton.ForeColor = Color.White;
            requestAppointmentButton.Location = new Point(20, 430);
            requestAppointmentButton.Name = "requestAppointmentButton";
            requestAppointmentButton.Size = new Size(200, 42);
            requestAppointmentButton.TabIndex = 10;
            requestAppointmentButton.Text = "Request appointment";
            requestAppointmentButton.UseVisualStyleBackColor = false;
            //
            // clearButton
            //
            clearButton.BackColor = Color.White;
            clearButton.FlatAppearance.BorderColor = Color.FromArgb(200, 210, 222);
            clearButton.FlatStyle = FlatStyle.Flat;
            clearButton.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            clearButton.ForeColor = Color.FromArgb(0, 55, 105);
            clearButton.Location = new Point(230, 430);
            clearButton.Name = "clearButton";
            clearButton.Size = new Size(110, 42);
            clearButton.TabIndex = 11;
            clearButton.Text = "Clear";
            clearButton.UseVisualStyleBackColor = false;
            //
            // timesPanel
            //
            timesPanel.BackColor = Color.White;
            timesPanel.BorderStyle = BorderStyle.FixedSingle;
            timesPanel.Controls.Add(slotsFlowPanel);
            timesPanel.Controls.Add(slotsInfoLabel);
            timesPanel.Controls.Add(timesTitleLabel);
            timesPanel.Dock = DockStyle.Fill;
            timesPanel.Location = new Point(466, 0);
            timesPanel.Margin = new Padding(0);
            timesPanel.Name = "timesPanel";
            timesPanel.Padding = new Padding(20, 12, 12, 12);
            timesPanel.Size = new Size(382, 564);
            timesPanel.TabIndex = 1;
            //
            // slotsFlowPanel
            //
            slotsFlowPanel.AutoScroll = true;
            slotsFlowPanel.Dock = DockStyle.Fill;
            slotsFlowPanel.Location = new Point(20, 86);
            slotsFlowPanel.Name = "slotsFlowPanel";
            slotsFlowPanel.Size = new Size(348, 464);
            slotsFlowPanel.TabIndex = 2;
            //
            // slotsInfoLabel
            //
            slotsInfoLabel.Dock = DockStyle.Top;
            slotsInfoLabel.ForeColor = Color.FromArgb(96, 108, 122);
            slotsInfoLabel.Location = new Point(20, 42);
            slotsInfoLabel.Name = "slotsInfoLabel";
            slotsInfoLabel.Size = new Size(348, 44);
            slotsInfoLabel.TabIndex = 1;
            slotsInfoLabel.Text = "Free times appear here.";
            //
            // timesTitleLabel
            //
            timesTitleLabel.Dock = DockStyle.Top;
            timesTitleLabel.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            timesTitleLabel.ForeColor = Color.FromArgb(0, 55, 105);
            timesTitleLabel.Location = new Point(20, 12);
            timesTitleLabel.Name = "timesTitleLabel";
            timesTitleLabel.Size = new Size(348, 30);
            timesTitleLabel.TabIndex = 0;
            timesTitleLabel.Text = "Available times";
            //
            // patientBookAppointment
            //
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(241, 243, 246);
            ClientSize = new Size(1100, 660);
            Controls.Add(contentPanel);
            Controls.Add(sidebarPanel);
            Controls.Add(headerPanel);
            Font = new Font("Segoe UI", 9F);
            MinimumSize = new Size(980, 620);
            Name = "patientBookAppointment";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Family Care Clinic | Book Appointment";
            headerPanel.ResumeLayout(false);
            sidebarPanel.ResumeLayout(false);
            contentPanel.ResumeLayout(false);
            contentLayout.ResumeLayout(false);
            bookingPanel.ResumeLayout(false);
            bookingPanel.PerformLayout();
            timesPanel.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion
    }
}

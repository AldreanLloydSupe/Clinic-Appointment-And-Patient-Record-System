namespace Clinic_Appoinment_And_Patient_Record_System.Patients
{
    partial class patientMyAppointments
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
        private Label appointmentsTitleLabel;
        private Label statusFilterLabel;
        private ComboBox statusFilterComboBox;
        private DataGridView appointmentsGrid;
        private TextBox cancelReasonTextBox;
        private Label cancelReasonLabel;
        private Button rescheduleButton;
        private Button cancelAppointmentButton;
        private System.ComponentModel.IContainer components = null;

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
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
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
            cancelAppointmentButton = new Button();
            rescheduleButton = new Button();
            cancelReasonTextBox = new TextBox();
            cancelReasonLabel = new Label();
            appointmentsGrid = new DataGridView();
            dataGridViewTextBoxColumn1 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn2 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn3 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn4 = new DataGridViewTextBoxColumn();
            statusFilterComboBox = new ComboBox();
            statusFilterLabel = new Label();
            appointmentsTitleLabel = new Label();
            headerPanel.SuspendLayout();
            sidebarPanel.SuspendLayout();
            contentPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)appointmentsGrid).BeginInit();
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
            headerPanel.Size = new Size(1000, 45);
            headerPanel.TabIndex = 0;
            // 
            // welcomeLabel
            // 
            welcomeLabel.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            welcomeLabel.AutoSize = true;
            welcomeLabel.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            welcomeLabel.ForeColor = Color.White;
            welcomeLabel.Location = new Point(784, 9);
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
            titleLabel.Size = new Size(200, 20);
            titleLabel.TabIndex = 0;
            titleLabel.Text = "Patient - My Appointments";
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
            myAppointmentsButton.BackColor = Color.FromArgb(35, 83, 125);
            myAppointmentsButton.FlatAppearance.BorderSize = 0;
            myAppointmentsButton.FlatStyle = FlatStyle.Flat;
            myAppointmentsButton.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            myAppointmentsButton.ForeColor = Color.White;
            myAppointmentsButton.Location = new Point(0, 115);
            myAppointmentsButton.Name = "myAppointmentsButton";
            myAppointmentsButton.Size = new Size(175, 57);
            myAppointmentsButton.TabIndex = 2;
            myAppointmentsButton.Text = "My Appointments";
            myAppointmentsButton.TextAlign = ContentAlignment.MiddleLeft;
            myAppointmentsButton.UseVisualStyleBackColor = false;
            myAppointmentsButton.Click += myAppointmentsButton_Click;
            // 
            // bookAppointmentButton
            // 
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
            bookAppointmentButton.Click += bookAppointmentButton_Click;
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
            contentPanel.BackColor = Color.White;
            contentPanel.BorderStyle = BorderStyle.FixedSingle;
            contentPanel.Controls.Add(cancelAppointmentButton);
            contentPanel.Controls.Add(rescheduleButton);
            contentPanel.Controls.Add(cancelReasonTextBox);
            contentPanel.Controls.Add(cancelReasonLabel);
            contentPanel.Controls.Add(appointmentsGrid);
            contentPanel.Controls.Add(statusFilterComboBox);
            contentPanel.Controls.Add(statusFilterLabel);
            contentPanel.Controls.Add(appointmentsTitleLabel);
            contentPanel.Dock = DockStyle.Fill;
            contentPanel.Location = new Point(175, 45);
            contentPanel.Margin = new Padding(0);
            contentPanel.Name = "contentPanel";
            contentPanel.Padding = new Padding(10);
            contentPanel.Size = new Size(825, 589);
            contentPanel.TabIndex = 2;
            // 
            // cancelAppointmentButton
            // 
            cancelAppointmentButton.FlatStyle = FlatStyle.Flat;
            cancelAppointmentButton.ForeColor = Color.FromArgb(0, 55, 105);
            cancelAppointmentButton.Location = new Point(112, 266);
            cancelAppointmentButton.Name = "cancelAppointmentButton";
            cancelAppointmentButton.Size = new Size(146, 30);
            cancelAppointmentButton.TabIndex = 7;
            cancelAppointmentButton.Text = "Cancel appointment";
            cancelAppointmentButton.UseVisualStyleBackColor = true;
            cancelAppointmentButton.Click += cancelAppointmentButton_Click;
            // 
            // rescheduleButton
            // 
            rescheduleButton.FlatStyle = FlatStyle.Flat;
            rescheduleButton.ForeColor = Color.FromArgb(0, 55, 105);
            rescheduleButton.Location = new Point(10, 266);
            rescheduleButton.Name = "rescheduleButton";
            rescheduleButton.Size = new Size(94, 30);
            rescheduleButton.TabIndex = 6;
            rescheduleButton.Text = "Reschedule";
            rescheduleButton.UseVisualStyleBackColor = true;
            rescheduleButton.Click += rescheduleButton_Click;
            // 
            // cancelReasonTextBox
            // 
            cancelReasonTextBox.Location = new Point(130, 232);
            cancelReasonTextBox.Name = "cancelReasonTextBox";
            cancelReasonTextBox.Size = new Size(690, 27);
            cancelReasonTextBox.TabIndex = 5;
            // 
            // cancelReasonLabel
            // 
            cancelReasonLabel.AutoSize = true;
            cancelReasonLabel.ForeColor = Color.FromArgb(0, 55, 105);
            cancelReasonLabel.Location = new Point(10, 238);
            cancelReasonLabel.Name = "cancelReasonLabel";
            cancelReasonLabel.Size = new Size(101, 20);
            cancelReasonLabel.TabIndex = 4;
            cancelReasonLabel.Text = "Cancel reason";
            // 
            // appointmentsGrid
            // 
            appointmentsGrid.AllowUserToAddRows = false;
            appointmentsGrid.AllowUserToDeleteRows = false;
            appointmentsGrid.AllowUserToResizeRows = false;
            appointmentsGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            appointmentsGrid.BackgroundColor = Color.White;
            appointmentsGrid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            appointmentsGrid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(218, 228, 238);
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            dataGridViewCellStyle1.ForeColor = Color.FromArgb(0, 35, 70);
            dataGridViewCellStyle1.SelectionBackColor = Color.FromArgb(218, 228, 238);
            dataGridViewCellStyle1.SelectionForeColor = Color.FromArgb(0, 35, 70);
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            appointmentsGrid.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            appointmentsGrid.ColumnHeadersHeight = 28;
            appointmentsGrid.Columns.AddRange(new DataGridViewColumn[] { dataGridViewTextBoxColumn1, dataGridViewTextBoxColumn2, dataGridViewTextBoxColumn3, dataGridViewTextBoxColumn4 });
            appointmentsGrid.EnableHeadersVisualStyles = false;
            appointmentsGrid.Location = new Point(10, 76);
            appointmentsGrid.MultiSelect = false;
            appointmentsGrid.Name = "appointmentsGrid";
            appointmentsGrid.ReadOnly = true;
            appointmentsGrid.RowHeadersVisible = false;
            appointmentsGrid.RowHeadersWidth = 51;
            dataGridViewCellStyle2.BackColor = Color.FromArgb(255, 243, 205);
            dataGridViewCellStyle2.ForeColor = Color.FromArgb(0, 55, 105);
            dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(255, 243, 205);
            dataGridViewCellStyle2.SelectionForeColor = Color.FromArgb(0, 55, 105);
            appointmentsGrid.RowsDefaultCellStyle = dataGridViewCellStyle2;
            appointmentsGrid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            appointmentsGrid.Size = new Size(820, 141);
            appointmentsGrid.TabIndex = 3;
            // 
            // dataGridViewTextBoxColumn1
            // 
            dataGridViewTextBoxColumn1.HeaderText = "Date and time";
            dataGridViewTextBoxColumn1.MinimumWidth = 6;
            dataGridViewTextBoxColumn1.Name = "dataGridViewTextBoxColumn1";
            dataGridViewTextBoxColumn1.ReadOnly = true;
            // 
            // dataGridViewTextBoxColumn2
            // 
            dataGridViewTextBoxColumn2.HeaderText = "Provider";
            dataGridViewTextBoxColumn2.MinimumWidth = 6;
            dataGridViewTextBoxColumn2.Name = "dataGridViewTextBoxColumn2";
            dataGridViewTextBoxColumn2.ReadOnly = true;
            // 
            // dataGridViewTextBoxColumn3
            // 
            dataGridViewTextBoxColumn3.HeaderText = "Type";
            dataGridViewTextBoxColumn3.MinimumWidth = 6;
            dataGridViewTextBoxColumn3.Name = "dataGridViewTextBoxColumn3";
            dataGridViewTextBoxColumn3.ReadOnly = true;
            // 
            // dataGridViewTextBoxColumn4
            // 
            dataGridViewTextBoxColumn4.HeaderText = "Status";
            dataGridViewTextBoxColumn4.MinimumWidth = 6;
            dataGridViewTextBoxColumn4.Name = "dataGridViewTextBoxColumn4";
            dataGridViewTextBoxColumn4.ReadOnly = true;
            // 
            // statusFilterComboBox
            // 
            statusFilterComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
            statusFilterComboBox.FormattingEnabled = true;
            statusFilterComboBox.Items.AddRange(new object[] { "All", "Requested", "Confirmed", "Completed", "Cancelled" });
            statusFilterComboBox.Location = new Point(130, 42);
            statusFilterComboBox.Name = "statusFilterComboBox";
            statusFilterComboBox.Size = new Size(200, 28);
            statusFilterComboBox.TabIndex = 2;
            statusFilterComboBox.SelectedIndexChanged += statusFilterComboBox_SelectedIndexChanged;
            // 
            // statusFilterLabel
            // 
            statusFilterLabel.AutoSize = true;
            statusFilterLabel.ForeColor = Color.FromArgb(0, 55, 105);
            statusFilterLabel.Location = new Point(10, 46);
            statusFilterLabel.Name = "statusFilterLabel";
            statusFilterLabel.Size = new Size(87, 20);
            statusFilterLabel.TabIndex = 1;
            statusFilterLabel.Text = "Show status";
            // 
            // appointmentsTitleLabel
            // 
            appointmentsTitleLabel.AutoSize = true;
            appointmentsTitleLabel.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            appointmentsTitleLabel.ForeColor = Color.FromArgb(0, 55, 105);
            appointmentsTitleLabel.Location = new Point(10, 12);
            appointmentsTitleLabel.Name = "appointmentsTitleLabel";
            appointmentsTitleLabel.Size = new Size(133, 20);
            appointmentsTitleLabel.TabIndex = 0;
            appointmentsTitleLabel.Text = "My appointments";
            // 
            // patientMyAppointments
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1000, 634);
            Controls.Add(contentPanel);
            Controls.Add(sidebarPanel);
            Controls.Add(headerPanel);
            MinimumSize = new Size(850, 550);
            FormBorderStyle = FormBorderStyle.Sizable;
            MaximizeBox = true;
            Name = "patientMyAppointments";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Patient - My Appointments";
            headerPanel.ResumeLayout(false);
            headerPanel.PerformLayout();
            sidebarPanel.ResumeLayout(false);
            contentPanel.ResumeLayout(false);
            contentPanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)appointmentsGrid).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn1;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn2;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn3;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn4;
    }
}
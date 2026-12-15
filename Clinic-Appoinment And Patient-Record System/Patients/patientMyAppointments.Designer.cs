namespace Clinic_Appoinment_And_Patient_Record_System.Patients
{
    partial class patientMyAppointments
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
        private Panel appointmentsCard;
        private DataGridView appointmentsGrid;
        private DataGridViewTextBoxColumn dateColumn;
        private DataGridViewTextBoxColumn timeColumn;
        private DataGridViewTextBoxColumn providerColumn;
        private DataGridViewTextBoxColumn typeColumn;
        private DataGridViewTextBoxColumn reasonColumn;
        private DataGridViewTextBoxColumn statusColumn;
        private Panel actionsPanel;
        private Label cancelReasonLabel;
        private TextBox cancelReasonTextBox;
        private Button rescheduleButton;
        private Button cancelAppointmentButton;
        private Label policyLabel;
        private FlowLayoutPanel filterPanel;
        private Label statusFilterLabel;
        private ComboBox statusFilterComboBox;
        private Button refreshButton;
        private Label appointmentsTitleLabel;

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
            DataGridViewCellStyle headerStyle = new DataGridViewCellStyle();
            DataGridViewCellStyle cellStyle = new DataGridViewCellStyle();
            DataGridViewCellStyle alternateStyle = new DataGridViewCellStyle();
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
            appointmentsCard = new Panel();
            appointmentsGrid = new DataGridView();
            dateColumn = new DataGridViewTextBoxColumn();
            timeColumn = new DataGridViewTextBoxColumn();
            providerColumn = new DataGridViewTextBoxColumn();
            typeColumn = new DataGridViewTextBoxColumn();
            reasonColumn = new DataGridViewTextBoxColumn();
            statusColumn = new DataGridViewTextBoxColumn();
            actionsPanel = new Panel();
            cancelReasonLabel = new Label();
            cancelReasonTextBox = new TextBox();
            rescheduleButton = new Button();
            cancelAppointmentButton = new Button();
            policyLabel = new Label();
            filterPanel = new FlowLayoutPanel();
            statusFilterLabel = new Label();
            statusFilterComboBox = new ComboBox();
            refreshButton = new Button();
            appointmentsTitleLabel = new Label();
            headerPanel.SuspendLayout();
            sidebarPanel.SuspendLayout();
            contentPanel.SuspendLayout();
            appointmentsCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)appointmentsGrid).BeginInit();
            actionsPanel.SuspendLayout();
            filterPanel.SuspendLayout();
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
            titleLabel.Text = "My Appointments";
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
            myAppointmentsButton.BackColor = Color.FromArgb(35, 83, 125);
            myAppointmentsButton.Dock = DockStyle.Top;
            myAppointmentsButton.FlatAppearance.BorderSize = 0;
            myAppointmentsButton.FlatStyle = FlatStyle.Flat;
            myAppointmentsButton.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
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
            contentPanel.Controls.Add(appointmentsCard);
            contentPanel.Dock = DockStyle.Fill;
            contentPanel.Location = new Point(220, 64);
            contentPanel.Name = "contentPanel";
            contentPanel.Padding = new Padding(16);
            contentPanel.Size = new Size(880, 596);
            contentPanel.TabIndex = 0;
            //
            // appointmentsCard
            //
            appointmentsCard.BackColor = Color.White;
            appointmentsCard.BorderStyle = BorderStyle.FixedSingle;
            appointmentsCard.Controls.Add(appointmentsGrid);
            appointmentsCard.Controls.Add(actionsPanel);
            appointmentsCard.Controls.Add(filterPanel);
            appointmentsCard.Controls.Add(appointmentsTitleLabel);
            appointmentsCard.Dock = DockStyle.Fill;
            appointmentsCard.Location = new Point(16, 16);
            appointmentsCard.Name = "appointmentsCard";
            appointmentsCard.Padding = new Padding(16, 8, 16, 12);
            appointmentsCard.Size = new Size(848, 564);
            appointmentsCard.TabIndex = 0;
            //
            // appointmentsGrid
            //
            appointmentsGrid.AllowUserToAddRows = false;
            appointmentsGrid.AllowUserToDeleteRows = false;
            appointmentsGrid.AllowUserToResizeRows = false;
            alternateStyle.BackColor = Color.FromArgb(248, 250, 252);
            appointmentsGrid.AlternatingRowsDefaultCellStyle = alternateStyle;
            appointmentsGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            appointmentsGrid.BackgroundColor = Color.White;
            appointmentsGrid.BorderStyle = BorderStyle.None;
            appointmentsGrid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            appointmentsGrid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            headerStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            headerStyle.BackColor = Color.FromArgb(218, 228, 238);
            headerStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            headerStyle.ForeColor = Color.FromArgb(0, 35, 70);
            headerStyle.SelectionBackColor = Color.FromArgb(218, 228, 238);
            headerStyle.SelectionForeColor = Color.FromArgb(0, 35, 70);
            appointmentsGrid.ColumnHeadersDefaultCellStyle = headerStyle;
            appointmentsGrid.ColumnHeadersHeight = 34;
            appointmentsGrid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            appointmentsGrid.Columns.AddRange(new DataGridViewColumn[] { dateColumn, timeColumn, providerColumn, typeColumn, reasonColumn, statusColumn });
            cellStyle.BackColor = Color.White;
            cellStyle.Font = new Font("Segoe UI", 9F);
            cellStyle.ForeColor = Color.FromArgb(0, 55, 105);
            cellStyle.SelectionBackColor = Color.FromArgb(207, 224, 240);
            cellStyle.SelectionForeColor = Color.FromArgb(0, 35, 70);
            appointmentsGrid.DefaultCellStyle = cellStyle;
            appointmentsGrid.Dock = DockStyle.Fill;
            appointmentsGrid.EnableHeadersVisualStyles = false;
            appointmentsGrid.GridColor = Color.FromArgb(220, 226, 232);
            appointmentsGrid.Location = new Point(16, 82);
            appointmentsGrid.MultiSelect = false;
            appointmentsGrid.Name = "appointmentsGrid";
            appointmentsGrid.ReadOnly = true;
            appointmentsGrid.RowHeadersVisible = false;
            appointmentsGrid.RowHeadersWidth = 51;
            appointmentsGrid.RowTemplate.Height = 30;
            appointmentsGrid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            appointmentsGrid.Size = new Size(814, 362);
            appointmentsGrid.TabIndex = 2;
            //
            // dateColumn
            //
            dateColumn.HeaderText = "Date";
            dateColumn.MinimumWidth = 6;
            dateColumn.Name = "dateColumn";
            dateColumn.ReadOnly = true;
            //
            // timeColumn
            //
            timeColumn.FillWeight = 60F;
            timeColumn.HeaderText = "Time";
            timeColumn.MinimumWidth = 6;
            timeColumn.Name = "timeColumn";
            timeColumn.ReadOnly = true;
            //
            // providerColumn
            //
            providerColumn.HeaderText = "Provider";
            providerColumn.MinimumWidth = 6;
            providerColumn.Name = "providerColumn";
            providerColumn.ReadOnly = true;
            //
            // typeColumn
            //
            typeColumn.HeaderText = "Type";
            typeColumn.MinimumWidth = 6;
            typeColumn.Name = "typeColumn";
            typeColumn.ReadOnly = true;
            //
            // reasonColumn
            //
            reasonColumn.FillWeight = 120F;
            reasonColumn.HeaderText = "Reason";
            reasonColumn.MinimumWidth = 6;
            reasonColumn.Name = "reasonColumn";
            reasonColumn.ReadOnly = true;
            //
            // statusColumn
            //
            statusColumn.FillWeight = 70F;
            statusColumn.HeaderText = "Status";
            statusColumn.MinimumWidth = 6;
            statusColumn.Name = "statusColumn";
            statusColumn.ReadOnly = true;
            //
            // actionsPanel
            //
            actionsPanel.Controls.Add(cancelReasonLabel);
            actionsPanel.Controls.Add(cancelReasonTextBox);
            actionsPanel.Controls.Add(rescheduleButton);
            actionsPanel.Controls.Add(cancelAppointmentButton);
            actionsPanel.Controls.Add(policyLabel);
            actionsPanel.Dock = DockStyle.Bottom;
            actionsPanel.Location = new Point(16, 444);
            actionsPanel.Name = "actionsPanel";
            actionsPanel.Size = new Size(814, 106);
            actionsPanel.TabIndex = 3;
            //
            // cancelReasonLabel
            //
            cancelReasonLabel.AutoSize = true;
            cancelReasonLabel.ForeColor = Color.FromArgb(0, 55, 105);
            cancelReasonLabel.Location = new Point(0, 12);
            cancelReasonLabel.Name = "cancelReasonLabel";
            cancelReasonLabel.Size = new Size(233, 20);
            cancelReasonLabel.TabIndex = 0;
            cancelReasonLabel.Text = "Reason for cancelling (optional)";
            //
            // cancelReasonTextBox
            //
            cancelReasonTextBox.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            cancelReasonTextBox.Location = new Point(0, 38);
            cancelReasonTextBox.MaxLength = 300;
            cancelReasonTextBox.Name = "cancelReasonTextBox";
            cancelReasonTextBox.Size = new Size(470, 27);
            cancelReasonTextBox.TabIndex = 1;
            //
            // rescheduleButton
            //
            rescheduleButton.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            rescheduleButton.BackColor = Color.White;
            rescheduleButton.FlatAppearance.BorderColor = Color.FromArgb(200, 210, 222);
            rescheduleButton.FlatStyle = FlatStyle.Flat;
            rescheduleButton.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            rescheduleButton.ForeColor = Color.FromArgb(0, 55, 105);
            rescheduleButton.Location = new Point(484, 32);
            rescheduleButton.Name = "rescheduleButton";
            rescheduleButton.Size = new Size(150, 38);
            rescheduleButton.TabIndex = 2;
            rescheduleButton.Text = "Reschedule...";
            rescheduleButton.UseVisualStyleBackColor = false;
            //
            // cancelAppointmentButton
            //
            cancelAppointmentButton.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            cancelAppointmentButton.BackColor = Color.FromArgb(190, 43, 43);
            cancelAppointmentButton.FlatAppearance.BorderSize = 0;
            cancelAppointmentButton.FlatStyle = FlatStyle.Flat;
            cancelAppointmentButton.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            cancelAppointmentButton.ForeColor = Color.White;
            cancelAppointmentButton.Location = new Point(644, 32);
            cancelAppointmentButton.Name = "cancelAppointmentButton";
            cancelAppointmentButton.Size = new Size(170, 38);
            cancelAppointmentButton.TabIndex = 3;
            cancelAppointmentButton.Text = "Cancel appointment";
            cancelAppointmentButton.UseVisualStyleBackColor = false;
            //
            // policyLabel
            //
            policyLabel.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            policyLabel.ForeColor = Color.FromArgb(96, 108, 122);
            policyLabel.Location = new Point(0, 76);
            policyLabel.Name = "policyLabel";
            policyLabel.Size = new Size(814, 26);
            policyLabel.TabIndex = 4;
            policyLabel.Text = "Select an appointment to cancel or reschedule it.";
            //
            // filterPanel
            //
            filterPanel.Controls.Add(statusFilterLabel);
            filterPanel.Controls.Add(statusFilterComboBox);
            filterPanel.Controls.Add(refreshButton);
            filterPanel.Dock = DockStyle.Top;
            filterPanel.Location = new Point(16, 38);
            filterPanel.Name = "filterPanel";
            filterPanel.Size = new Size(814, 44);
            filterPanel.TabIndex = 1;
            filterPanel.WrapContents = false;
            //
            // statusFilterLabel
            //
            statusFilterLabel.AutoSize = true;
            statusFilterLabel.ForeColor = Color.FromArgb(0, 55, 105);
            statusFilterLabel.Location = new Point(0, 8);
            statusFilterLabel.Margin = new Padding(0, 8, 8, 0);
            statusFilterLabel.Name = "statusFilterLabel";
            statusFilterLabel.Size = new Size(45, 20);
            statusFilterLabel.TabIndex = 0;
            statusFilterLabel.Text = "Show:";
            //
            // statusFilterComboBox
            //
            statusFilterComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
            statusFilterComboBox.Items.AddRange(new object[] { "All appointments", "Upcoming", "Requested", "Confirmed", "Completed", "Cancelled", "No Show" });
            statusFilterComboBox.Location = new Point(53, 4);
            statusFilterComboBox.Margin = new Padding(0, 4, 10, 0);
            statusFilterComboBox.Name = "statusFilterComboBox";
            statusFilterComboBox.Size = new Size(190, 28);
            statusFilterComboBox.TabIndex = 1;
            //
            // refreshButton
            //
            refreshButton.BackColor = Color.White;
            refreshButton.FlatAppearance.BorderColor = Color.FromArgb(200, 210, 222);
            refreshButton.FlatStyle = FlatStyle.Flat;
            refreshButton.ForeColor = Color.FromArgb(0, 55, 105);
            refreshButton.Location = new Point(253, 3);
            refreshButton.Margin = new Padding(0, 3, 0, 0);
            refreshButton.Name = "refreshButton";
            refreshButton.Size = new Size(90, 32);
            refreshButton.TabIndex = 2;
            refreshButton.Text = "Refresh";
            refreshButton.UseVisualStyleBackColor = false;
            //
            // appointmentsTitleLabel
            //
            appointmentsTitleLabel.Dock = DockStyle.Top;
            appointmentsTitleLabel.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            appointmentsTitleLabel.ForeColor = Color.FromArgb(0, 55, 105);
            appointmentsTitleLabel.Location = new Point(16, 8);
            appointmentsTitleLabel.Name = "appointmentsTitleLabel";
            appointmentsTitleLabel.Size = new Size(814, 30);
            appointmentsTitleLabel.TabIndex = 0;
            appointmentsTitleLabel.Text = "Appointment history";
            appointmentsTitleLabel.TextAlign = ContentAlignment.MiddleLeft;
            //
            // patientMyAppointments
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
            Name = "patientMyAppointments";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Family Care Clinic | My Appointments";
            headerPanel.ResumeLayout(false);
            sidebarPanel.ResumeLayout(false);
            contentPanel.ResumeLayout(false);
            appointmentsCard.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)appointmentsGrid).EndInit();
            actionsPanel.ResumeLayout(false);
            actionsPanel.PerformLayout();
            filterPanel.ResumeLayout(false);
            filterPanel.PerformLayout();
            ResumeLayout(false);
        }

        #endregion
    }
}

namespace Clinic_Appoinment_And_Patient_Record_System.Admin
{
    partial class adminUsers
    {
        private Panel headerPanel;
        private Label titleLabel;
        private Label roleLabel;
        private Panel navigationPanel;
        private Button dashboardButton;
        private Button patientsButton;
        private Button appointmentsButton;
        private Button schedulesButton;
        private Button visitsButton;
        private Button billingButton;
        private Button reportsButton;
        private Button btnUsers;
        private Panel accountsPanel;
        private Label accountsTitleLabel;
        private TextBox searchTextBox;
        private Button allButton;
        private Button newRequestsButton;
        private Button patientFilterButton;
        private Button providerFilterButton;
        private Button receptionistFilterButton;
        private DataGridView usersGrid;
        private DataGridViewTextBoxColumn nameColumn;
        private DataGridViewTextBoxColumn usernameColumn;
        private DataGridViewTextBoxColumn roleColumn;
        private DataGridViewTextBoxColumn statusColumn;
        private DataGridViewTextBoxColumn registeredColumn;
        private Panel detailsPanel;
        private Label detailsTitleLabel;
        private Label detailsEmptyLabel;
        private StatusStrip statusStrip;
        private ToolStripStatusLabel statusLabel;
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
            titleLabel = new Label();
            roleLabel = new Label();
            navigationPanel = new Panel();
            btnUsers = new Button();
            reportsButton = new Button();
            billingButton = new Button();
            visitsButton = new Button();
            schedulesButton = new Button();
            appointmentsButton = new Button();
            patientsButton = new Button();
            dashboardButton = new Button();
            accountsPanel = new Panel();
            usersGrid = new DataGridView();
            receptionistFilterButton = new Button();
            providerFilterButton = new Button();
            patientFilterButton = new Button();
            newRequestsButton = new Button();
            allButton = new Button();
            searchTextBox = new TextBox();
            accountsTitleLabel = new Label();
            detailsPanel = new Panel();
            detailsEmptyLabel = new Label();
            detailsTitleLabel = new Label();
            statusStrip = new StatusStrip();
            statusLabel = new ToolStripStatusLabel();
            headerPanel.SuspendLayout();
            navigationPanel.SuspendLayout();
            accountsPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)usersGrid).BeginInit();
            detailsPanel.SuspendLayout();
            statusStrip.SuspendLayout();
            SuspendLayout();
            // 
            // headerPanel
            // 
            headerPanel.BackColor = Color.FromArgb(35, 83, 125);
            headerPanel.Controls.Add(titleLabel);
            headerPanel.Controls.Add(roleLabel);
            headerPanel.Location = new Point(0, 0);
            headerPanel.Name = "headerPanel";
            headerPanel.Size = new Size(960, 35);
            headerPanel.TabIndex = 4;
            // 
            // titleLabel
            // 
            titleLabel.AutoSize = true;
            titleLabel.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            titleLabel.ForeColor = Color.White;
            titleLabel.Location = new Point(12, 9);
            titleLabel.Name = "titleLabel";
            titleLabel.Size = new Size(157, 15);
            titleLabel.TabIndex = 0;
            titleLabel.Text = "Admin - Users and Settings";
            // 
            // roleLabel
            // 
            roleLabel.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            roleLabel.ForeColor = Color.White;
            roleLabel.Location = new Point(750, 7);
            roleLabel.Name = "roleLabel";
            roleLabel.Size = new Size(198, 20);
            roleLabel.TabIndex = 1;
            roleLabel.Text = "Role: Administrator";
            roleLabel.TextAlign = ContentAlignment.MiddleRight;
            // 
            // navigationPanel
            // 
            navigationPanel.BackColor = Color.White;
            navigationPanel.Controls.Add(btnUsers);
            navigationPanel.Controls.Add(reportsButton);
            navigationPanel.Controls.Add(billingButton);
            navigationPanel.Controls.Add(visitsButton);
            navigationPanel.Controls.Add(schedulesButton);
            navigationPanel.Controls.Add(appointmentsButton);
            navigationPanel.Controls.Add(patientsButton);
            navigationPanel.Controls.Add(dashboardButton);
            navigationPanel.Location = new Point(0, 35);
            navigationPanel.Name = "navigationPanel";
            navigationPanel.Size = new Size(960, 46);
            navigationPanel.TabIndex = 3;
            // 
            // btnUsers
            // 
            btnUsers.BackColor = Color.FromArgb(35, 83, 125);
            btnUsers.FlatAppearance.BorderColor = Color.FromArgb(35, 83, 125);
            btnUsers.FlatStyle = FlatStyle.Flat;
            btnUsers.ForeColor = Color.White;
            btnUsers.Location = new Point(110, 8);
            btnUsers.Name = "btnUsers";
            btnUsers.Size = new Size(75, 30);
            btnUsers.TabIndex = 0;
            btnUsers.Text = "Users";
            btnUsers.UseVisualStyleBackColor = false;
            // 
            // reportsButton
            // 
            reportsButton.BackColor = Color.White;
            reportsButton.FlatAppearance.BorderColor = Color.FromArgb(35, 83, 125);
            reportsButton.FlatStyle = FlatStyle.Flat;
            reportsButton.ForeColor = Color.FromArgb(0, 55, 105);
            reportsButton.Location = new Point(669, 8);
            reportsButton.Name = "reportsButton";
            reportsButton.Size = new Size(74, 30);
            reportsButton.TabIndex = 1;
            reportsButton.Text = "Reports";
            reportsButton.UseVisualStyleBackColor = false;
            // 
            // billingButton
            // 
            billingButton.BackColor = Color.White;
            billingButton.FlatAppearance.BorderColor = Color.FromArgb(35, 83, 125);
            billingButton.FlatStyle = FlatStyle.Flat;
            billingButton.ForeColor = Color.FromArgb(0, 55, 105);
            billingButton.Location = new Point(595, 8);
            billingButton.Name = "billingButton";
            billingButton.Size = new Size(66, 30);
            billingButton.TabIndex = 2;
            billingButton.Text = "Billing";
            billingButton.UseVisualStyleBackColor = false;
            // 
            // visitsButton
            // 
            visitsButton.BackColor = Color.White;
            visitsButton.FlatAppearance.BorderColor = Color.FromArgb(35, 83, 125);
            visitsButton.FlatStyle = FlatStyle.Flat;
            visitsButton.ForeColor = Color.FromArgb(0, 55, 105);
            visitsButton.Location = new Point(484, 8);
            visitsButton.Name = "visitsButton";
            visitsButton.Size = new Size(103, 30);
            visitsButton.TabIndex = 3;
            visitsButton.Text = "Visit Records";
            visitsButton.UseVisualStyleBackColor = false;
            // 
            // schedulesButton
            // 
            schedulesButton.BackColor = Color.White;
            schedulesButton.FlatAppearance.BorderColor = Color.FromArgb(35, 83, 125);
            schedulesButton.FlatStyle = FlatStyle.Flat;
            schedulesButton.ForeColor = Color.FromArgb(0, 55, 105);
            schedulesButton.Location = new Point(391, 8);
            schedulesButton.Name = "schedulesButton";
            schedulesButton.Size = new Size(87, 30);
            schedulesButton.TabIndex = 4;
            schedulesButton.Text = "Schedules";
            schedulesButton.UseVisualStyleBackColor = false;
            // 
            // appointmentsButton
            // 
            appointmentsButton.BackColor = Color.White;
            appointmentsButton.FlatAppearance.BorderColor = Color.FromArgb(35, 83, 125);
            appointmentsButton.FlatStyle = FlatStyle.Flat;
            appointmentsButton.ForeColor = Color.FromArgb(0, 55, 105);
            appointmentsButton.Location = new Point(273, 8);
            appointmentsButton.Name = "appointmentsButton";
            appointmentsButton.Size = new Size(112, 30);
            appointmentsButton.TabIndex = 5;
            appointmentsButton.Text = "Appointments";
            appointmentsButton.UseVisualStyleBackColor = false;
            // 
            // patientsButton
            // 
            patientsButton.BackColor = Color.White;
            patientsButton.FlatAppearance.BorderColor = Color.FromArgb(35, 83, 125);
            patientsButton.FlatStyle = FlatStyle.Flat;
            patientsButton.ForeColor = Color.FromArgb(0, 55, 105);
            patientsButton.Location = new Point(192, 8);
            patientsButton.Name = "patientsButton";
            patientsButton.Size = new Size(75, 30);
            patientsButton.TabIndex = 6;
            patientsButton.Text = "Patients";
            patientsButton.UseVisualStyleBackColor = false;
            // 
            // dashboardButton
            // 
            dashboardButton.BackColor = Color.White;
            dashboardButton.FlatAppearance.BorderColor = Color.FromArgb(35, 83, 125);
            dashboardButton.FlatStyle = FlatStyle.Flat;
            dashboardButton.ForeColor = Color.FromArgb(0, 55, 105);
            dashboardButton.Location = new Point(12, 8);
            dashboardButton.Name = "dashboardButton";
            dashboardButton.Size = new Size(92, 30);
            dashboardButton.TabIndex = 7;
            dashboardButton.Text = "Dashboard";
            dashboardButton.UseVisualStyleBackColor = false;
            // 
            // accountsPanel
            // 
            accountsPanel.BackColor = Color.White;
            accountsPanel.BorderStyle = BorderStyle.FixedSingle;
            accountsPanel.Controls.Add(usersGrid);
            accountsPanel.Controls.Add(receptionistFilterButton);
            accountsPanel.Controls.Add(providerFilterButton);
            accountsPanel.Controls.Add(patientFilterButton);
            accountsPanel.Controls.Add(newRequestsButton);
            accountsPanel.Controls.Add(allButton);
            accountsPanel.Controls.Add(searchTextBox);
            accountsPanel.Controls.Add(accountsTitleLabel);
            accountsPanel.Location = new Point(11, 94);
            accountsPanel.Name = "accountsPanel";
            accountsPanel.Size = new Size(556, 470);
            accountsPanel.TabIndex = 2;
            // 
            // usersGrid
            // 
            usersGrid.AllowUserToAddRows = false;
            usersGrid.AllowUserToDeleteRows = false;
            usersGrid.AllowUserToResizeRows = false;
            usersGrid.BackgroundColor = Color.White;
            usersGrid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            usersGrid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(218, 227, 237);
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            dataGridViewCellStyle1.ForeColor = Color.FromArgb(35, 83, 125);
            dataGridViewCellStyle1.SelectionBackColor = Color.FromArgb(218, 227, 237);
            dataGridViewCellStyle1.SelectionForeColor = Color.FromArgb(35, 83, 125);
            usersGrid.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            usersGrid.ColumnHeadersHeight = 30;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.White;
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle2.ForeColor = Color.FromArgb(20, 45, 70);
            dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(35, 83, 125);
            dataGridViewCellStyle2.SelectionForeColor = Color.White;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
            usersGrid.DefaultCellStyle = dataGridViewCellStyle2;
            usersGrid.EnableHeadersVisualStyles = false;
            usersGrid.Location = new Point(10, 105);
            usersGrid.MultiSelect = false;
            usersGrid.Name = "usersGrid";
            usersGrid.ReadOnly = true;
            usersGrid.RowHeadersVisible = false;
            usersGrid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            usersGrid.Size = new Size(533, 348);
            usersGrid.TabIndex = 0;
            // 
            // receptionistFilterButton
            // 
            receptionistFilterButton.BackColor = Color.White;
            receptionistFilterButton.FlatAppearance.BorderColor = Color.FromArgb(72, 91, 110);
            receptionistFilterButton.FlatStyle = FlatStyle.Flat;
            receptionistFilterButton.ForeColor = Color.FromArgb(0, 55, 105);
            receptionistFilterButton.Location = new Point(349, 70);
            receptionistFilterButton.Name = "receptionistFilterButton";
            receptionistFilterButton.Size = new Size(106, 25);
            receptionistFilterButton.TabIndex = 1;
            receptionistFilterButton.Text = "Receptionist 1";
            receptionistFilterButton.UseVisualStyleBackColor = false;
            // 
            // providerFilterButton
            // 
            providerFilterButton.BackColor = Color.White;
            providerFilterButton.FlatAppearance.BorderColor = Color.FromArgb(72, 91, 110);
            providerFilterButton.FlatStyle = FlatStyle.Flat;
            providerFilterButton.ForeColor = Color.FromArgb(0, 55, 105);
            providerFilterButton.Location = new Point(261, 70);
            providerFilterButton.Name = "providerFilterButton";
            providerFilterButton.Size = new Size(82, 25);
            providerFilterButton.TabIndex = 2;
            providerFilterButton.Text = "Provider 2";
            providerFilterButton.UseVisualStyleBackColor = false;
            // 
            // patientFilterButton
            // 
            patientFilterButton.BackColor = Color.White;
            patientFilterButton.FlatAppearance.BorderColor = Color.FromArgb(72, 91, 110);
            patientFilterButton.FlatStyle = FlatStyle.Flat;
            patientFilterButton.ForeColor = Color.FromArgb(0, 55, 105);
            patientFilterButton.Location = new Point(180, 70);
            patientFilterButton.Name = "patientFilterButton";
            patientFilterButton.Size = new Size(75, 25);
            patientFilterButton.TabIndex = 3;
            patientFilterButton.Text = "Patient 5";
            patientFilterButton.UseVisualStyleBackColor = false;
            // 
            // newRequestsButton
            // 
            newRequestsButton.BackColor = Color.White;
            newRequestsButton.FlatAppearance.BorderColor = Color.FromArgb(72, 91, 110);
            newRequestsButton.FlatStyle = FlatStyle.Flat;
            newRequestsButton.ForeColor = Color.FromArgb(0, 55, 105);
            newRequestsButton.Location = new Point(66, 70);
            newRequestsButton.Name = "newRequestsButton";
            newRequestsButton.Size = new Size(108, 25);
            newRequestsButton.TabIndex = 4;
            newRequestsButton.Text = "New requests 3";
            newRequestsButton.UseVisualStyleBackColor = false;
            // 
            // allButton
            // 
            allButton.BackColor = Color.FromArgb(35, 83, 125);
            allButton.FlatAppearance.BorderColor = Color.FromArgb(35, 83, 125);
            allButton.FlatStyle = FlatStyle.Flat;
            allButton.ForeColor = Color.White;
            allButton.Location = new Point(10, 70);
            allButton.Name = "allButton";
            allButton.Size = new Size(49, 25);
            allButton.TabIndex = 5;
            allButton.Text = "All 8";
            allButton.UseVisualStyleBackColor = false;
            // 
            // searchTextBox
            // 
            searchTextBox.BackColor = Color.White;
            searchTextBox.BorderStyle = BorderStyle.FixedSingle;
            searchTextBox.ForeColor = Color.FromArgb(20, 45, 70);
            searchTextBox.Location = new Point(10, 35);
            searchTextBox.Name = "searchTextBox";
            searchTextBox.PlaceholderText = "Search name or username";
            searchTextBox.Size = new Size(533, 23);
            searchTextBox.TabIndex = 6;
            // 
            // accountsTitleLabel
            // 
            accountsTitleLabel.AutoSize = true;
            accountsTitleLabel.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            accountsTitleLabel.ForeColor = Color.FromArgb(0, 55, 105);
            accountsTitleLabel.Location = new Point(10, 11);
            accountsTitleLabel.Name = "accountsTitleLabel";
            accountsTitleLabel.Size = new Size(85, 15);
            accountsTitleLabel.TabIndex = 7;
            accountsTitleLabel.Text = "User accounts";
            // 
            // detailsPanel
            // 
            detailsPanel.BackColor = Color.White;
            detailsPanel.BorderStyle = BorderStyle.FixedSingle;
            detailsPanel.Controls.Add(detailsEmptyLabel);
            detailsPanel.Controls.Add(detailsTitleLabel);
            detailsPanel.Location = new Point(579, 94);
            detailsPanel.Name = "detailsPanel";
            detailsPanel.Size = new Size(367, 470);
            detailsPanel.TabIndex = 1;
            // 
            // detailsEmptyLabel
            // 
            detailsEmptyLabel.Font = new Font("Segoe UI", 9F);
            detailsEmptyLabel.ForeColor = Color.FromArgb(91, 124, 153);
            detailsEmptyLabel.Location = new Point(10, 224);
            detailsEmptyLabel.Name = "detailsEmptyLabel";
            detailsEmptyLabel.Size = new Size(345, 22);
            detailsEmptyLabel.TabIndex = 0;
            detailsEmptyLabel.Text = "No user selected.";
            detailsEmptyLabel.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // detailsTitleLabel
            // 
            detailsTitleLabel.AutoSize = true;
            detailsTitleLabel.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            detailsTitleLabel.ForeColor = Color.FromArgb(0, 55, 105);
            detailsTitleLabel.Location = new Point(10, 11);
            detailsTitleLabel.Name = "detailsTitleLabel";
            detailsTitleLabel.Size = new Size(72, 15);
            detailsTitleLabel.TabIndex = 1;
            detailsTitleLabel.Text = "User details";
            // 
            // statusStrip
            // 
            statusStrip.BackColor = Color.FromArgb(241, 243, 246);
            statusStrip.ForeColor = Color.FromArgb(0, 55, 105);
            statusStrip.Items.AddRange(new ToolStripItem[] { statusLabel });
            statusStrip.Location = new Point(0, 578);
            statusStrip.Name = "statusStrip";
            statusStrip.Size = new Size(960, 22);
            statusStrip.TabIndex = 0;
            // 
            // statusLabel
            // 
            statusLabel.ForeColor = Color.FromArgb(0, 55, 105);
            statusLabel.Name = "statusLabel";
            statusLabel.Size = new Size(232, 17);
            statusLabel.Text = "Select a user to review or change their role.";
            // 
            // adminUsers
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(241, 243, 246);
            ClientSize = new Size(960, 600);
            Controls.Add(statusStrip);
            Controls.Add(detailsPanel);
            Controls.Add(accountsPanel);
            Controls.Add(navigationPanel);
            Controls.Add(headerPanel);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "adminUsers";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Admin - Users and Settings";
            headerPanel.ResumeLayout(false);
            headerPanel.PerformLayout();
            navigationPanel.ResumeLayout(false);
            accountsPanel.ResumeLayout(false);
            accountsPanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)usersGrid).EndInit();
            detailsPanel.ResumeLayout(false);
            detailsPanel.PerformLayout();
            statusStrip.ResumeLayout(false);
            statusStrip.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
    }
}

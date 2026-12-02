namespace Clinic_Appoinment_And_Patient_Record_System.Admin
{
    partial class adminDashboard
    {
        private System.Windows.Forms.Panel headerPanel;
        private System.Windows.Forms.Label dashboardTitleLabel;
        private System.Windows.Forms.Label roleLabel;
        private System.Windows.Forms.Panel navigationPanel;
        private System.Windows.Forms.Button dashboardButton;
        private System.Windows.Forms.Button patientsButton;
        private System.Windows.Forms.Button appointmentsButton;
        private System.Windows.Forms.Button visitsButton;
        private System.Windows.Forms.Button billingButton;
        private System.Windows.Forms.Button reportsButton;
        private System.Windows.Forms.Button logoutButton;
        private System.Windows.Forms.Panel summaryPanel;
        private System.Windows.Forms.Panel appointmentsSummaryPanel;
        private System.Windows.Forms.Panel patientsSummaryPanel;
        private System.Windows.Forms.Panel noShowsSummaryPanel;
        private System.Windows.Forms.Label appointmentsCountLabel;
        private System.Windows.Forms.Label appointmentsTextLabel;
        private System.Windows.Forms.Label patientsCountLabel;
        private System.Windows.Forms.Label patientsTextLabel;
        private System.Windows.Forms.Label noShowsCountLabel;
        private System.Windows.Forms.Label noShowsTextLabel;
        private System.Windows.Forms.Panel schedulePanel;
        private System.Windows.Forms.Label scheduleTitleLabel;
        private System.Windows.Forms.DataGridView scheduleGrid;
        private System.Windows.Forms.Button checkInButton;
        private System.Windows.Forms.Button noShowButton;
        private System.Windows.Forms.Panel providerQueuePanel;
        private System.Windows.Forms.Label providerQueueTitleLabel;
        private System.Windows.Forms.DataGridView providerQueueGrid;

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
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            headerPanel = new Panel();
            roleLabel = new Label();
            dashboardTitleLabel = new Label();
            navigationPanel = new Panel();
            reportsButton = new Button();
            logoutButton = new Button();
            billingButton = new Button();
            visitsButton = new Button();
            appointmentsButton = new Button();
            patientsButton = new Button();
            dashboardButton = new Button();
            summaryPanel = new Panel();
            noShowsSummaryPanel = new Panel();
            noShowsTextLabel = new Label();
            noShowsCountLabel = new Label();
            patientsSummaryPanel = new Panel();
            patientsTextLabel = new Label();
            patientsCountLabel = new Label();
            appointmentsSummaryPanel = new Panel();
            appointmentsTextLabel = new Label();
            appointmentsCountLabel = new Label();
            schedulePanel = new Panel();
            noShowButton = new Button();
            checkInButton = new Button();
            scheduleGrid = new DataGridView();
            scheduleTitleLabel = new Label();
            providerQueuePanel = new Panel();
            providerQueueGrid = new DataGridView();
            providerQueueTitleLabel = new Label();
            dataGridViewTextBoxColumn1 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn2 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn3 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn4 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn5 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn6 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn7 = new DataGridViewTextBoxColumn();
            headerPanel.SuspendLayout();
            navigationPanel.SuspendLayout();
            summaryPanel.SuspendLayout();
            noShowsSummaryPanel.SuspendLayout();
            patientsSummaryPanel.SuspendLayout();
            appointmentsSummaryPanel.SuspendLayout();
            schedulePanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)scheduleGrid).BeginInit();
            providerQueuePanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)providerQueueGrid).BeginInit();
            SuspendLayout();
            // 
            // headerPanel
            // 
            headerPanel.BackColor = Color.FromArgb(35, 83, 125);
            headerPanel.Controls.Add(roleLabel);
            headerPanel.Controls.Add(dashboardTitleLabel);
            headerPanel.Dock = DockStyle.Top;
            headerPanel.Location = new Point(0, 0);
            headerPanel.Name = "headerPanel";
            headerPanel.Size = new Size(959, 35);
            headerPanel.TabIndex = 0;
            // 
            // roleLabel
            // 
            roleLabel.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            roleLabel.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            roleLabel.ForeColor = Color.White;
            roleLabel.Location = new Point(12, 7);
            roleLabel.Name = "roleLabel";
            roleLabel.Size = new Size(340, 20);
            roleLabel.TextAlign = ContentAlignment.MiddleLeft;
            roleLabel.TabIndex = 1;
            roleLabel.Text = "Role: Administrator";
            // 
            // dashboardTitleLabel
            // 
            dashboardTitleLabel.AutoSize = true;
            dashboardTitleLabel.Visible = false;
            dashboardTitleLabel.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            dashboardTitleLabel.ForeColor = Color.White;
            dashboardTitleLabel.Location = new Point(12, 9);
            dashboardTitleLabel.Name = "dashboardTitleLabel";
            dashboardTitleLabel.Size = new Size(66, 15);
            dashboardTitleLabel.TabIndex = 0;
            dashboardTitleLabel.Text = "Dashboard";
            // 
            // navigationPanel
            // 
            navigationPanel.BackColor = Color.White;
            navigationPanel.Controls.Add(reportsButton);
            navigationPanel.Controls.Add(logoutButton);
            navigationPanel.Controls.Add(billingButton);
            navigationPanel.Controls.Add(visitsButton);
            navigationPanel.Controls.Add(appointmentsButton);
            navigationPanel.Controls.Add(patientsButton);
            navigationPanel.Controls.Add(dashboardButton);
            navigationPanel.Dock = DockStyle.Top;
            navigationPanel.Location = new Point(0, 35);
            navigationPanel.Name = "navigationPanel";
            navigationPanel.Size = new Size(959, 46);
            navigationPanel.TabIndex = 1;
            // 
            // reportsButton
            // 
            reportsButton.FlatStyle = FlatStyle.Flat;
            reportsButton.Font = new Font("Segoe UI", 9F);
            reportsButton.ForeColor = Color.FromArgb(0, 55, 105);
            reportsButton.Location = new Point(445, 8);
            reportsButton.Name = "reportsButton";
            reportsButton.Size = new Size(75, 30);
            reportsButton.TabIndex = 7;
            reportsButton.Text = "Reports";
            reportsButton.UseVisualStyleBackColor = true;
            // 
            // logoutButton
            // 
            logoutButton.FlatStyle = FlatStyle.Flat;
            logoutButton.ForeColor = Color.FromArgb(0, 55, 105);
            logoutButton.Location = new Point(850, 8);
            logoutButton.Name = "logoutButton";
            logoutButton.Size = new Size(90, 30);
            logoutButton.TabIndex = 8;
            logoutButton.Text = "Logout";
            logoutButton.UseVisualStyleBackColor = true;
            // 
            // billingButton
            // 
            billingButton.FlatStyle = FlatStyle.Flat;
            billingButton.Font = new Font("Segoe UI", 9F);
            billingButton.ForeColor = Color.FromArgb(0, 55, 105);
            billingButton.Location = new Point(375, 8);
            billingButton.Name = "billingButton";
            billingButton.Size = new Size(64, 30);
            billingButton.TabIndex = 6;
            billingButton.Text = "Billing";
            billingButton.UseVisualStyleBackColor = true;
            // 
            // visitsButton
            // 
            visitsButton.FlatStyle = FlatStyle.Flat;
            visitsButton.Font = new Font("Segoe UI", 9F);
            visitsButton.ForeColor = Color.FromArgb(0, 55, 105);
            visitsButton.Location = new Point(309, 8);
            visitsButton.Name = "visitsButton";
            visitsButton.Size = new Size(60, 30);
            visitsButton.TabIndex = 5;
            visitsButton.Text = "Visits";
            visitsButton.UseVisualStyleBackColor = true;
            // 
            // appointmentsButton
            // 
            appointmentsButton.FlatStyle = FlatStyle.Flat;
            appointmentsButton.Font = new Font("Segoe UI", 9F);
            appointmentsButton.ForeColor = Color.FromArgb(0, 55, 105);
            appointmentsButton.Location = new Point(192, 8);
            appointmentsButton.Name = "appointmentsButton";
            appointmentsButton.Size = new Size(111, 30);
            appointmentsButton.TabIndex = 4;
            appointmentsButton.Text = "Appointments";
            appointmentsButton.UseVisualStyleBackColor = true;
            // 
            // patientsButton
            // 
            patientsButton.FlatStyle = FlatStyle.Flat;
            patientsButton.Font = new Font("Segoe UI", 9F);
            patientsButton.ForeColor = Color.FromArgb(0, 55, 105);
            patientsButton.Location = new Point(111, 8);
            patientsButton.Name = "patientsButton";
            patientsButton.Size = new Size(75, 30);
            patientsButton.TabIndex = 3;
            patientsButton.Text = "Patients";
            patientsButton.UseVisualStyleBackColor = true;
            // 
            // dashboardButton
            // 
            dashboardButton.BackColor = Color.FromArgb(35, 83, 125);
            dashboardButton.FlatStyle = FlatStyle.Flat;
            dashboardButton.Font = new Font("Segoe UI", 9F);
            dashboardButton.ForeColor = Color.White;
            dashboardButton.Location = new Point(12, 8);
            dashboardButton.Name = "dashboardButton";
            dashboardButton.Size = new Size(93, 30);
            dashboardButton.TabIndex = 2;
            dashboardButton.Text = "Dashboard";
            dashboardButton.UseVisualStyleBackColor = false;
            // 
            // summaryPanel
            // 
            summaryPanel.Controls.Add(noShowsSummaryPanel);
            summaryPanel.Controls.Add(patientsSummaryPanel);
            summaryPanel.Controls.Add(appointmentsSummaryPanel);
            summaryPanel.Location = new Point(12, 94);
            summaryPanel.Name = "summaryPanel";
            summaryPanel.Size = new Size(600, 74);
            summaryPanel.TabIndex = 2;
            // 
            // noShowsSummaryPanel
            // 
            noShowsSummaryPanel.BorderStyle = BorderStyle.FixedSingle;
            noShowsSummaryPanel.Controls.Add(noShowsTextLabel);
            noShowsSummaryPanel.Controls.Add(noShowsCountLabel);
            noShowsSummaryPanel.Location = new Point(408, 0);
            noShowsSummaryPanel.Name = "noShowsSummaryPanel";
            noShowsSummaryPanel.Size = new Size(192, 74);
            noShowsSummaryPanel.TabIndex = 0;
            // 
            // noShowsTextLabel
            // 
            noShowsTextLabel.AutoSize = true;
            noShowsTextLabel.ForeColor = Color.FromArgb(0, 55, 105);
            noShowsTextLabel.Location = new Point(10, 46);
            noShowsTextLabel.Name = "noShowsTextLabel";
            noShowsTextLabel.Size = new Size(61, 15);
            noShowsTextLabel.TabIndex = 0;
            noShowsTextLabel.Text = "No-shows";
            // 
            // noShowsCountLabel
            // 
            noShowsCountLabel.AutoSize = true;
            noShowsCountLabel.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            noShowsCountLabel.ForeColor = Color.FromArgb(0, 55, 105);
            noShowsCountLabel.Location = new Point(10, 10);
            noShowsCountLabel.Name = "noShowsCountLabel";
            noShowsCountLabel.Size = new Size(33, 37);
            noShowsCountLabel.TabIndex = 1;
            noShowsCountLabel.Text = "0";
            // 
            // patientsSummaryPanel
            // 
            patientsSummaryPanel.BorderStyle = BorderStyle.FixedSingle;
            patientsSummaryPanel.Controls.Add(patientsTextLabel);
            patientsSummaryPanel.Controls.Add(patientsCountLabel);
            patientsSummaryPanel.Location = new Point(204, 0);
            patientsSummaryPanel.Name = "patientsSummaryPanel";
            patientsSummaryPanel.Size = new Size(192, 74);
            patientsSummaryPanel.TabIndex = 1;
            // 
            // patientsTextLabel
            // 
            patientsTextLabel.AutoSize = true;
            patientsTextLabel.ForeColor = Color.FromArgb(0, 55, 105);
            patientsTextLabel.Location = new Point(10, 46);
            patientsTextLabel.Name = "patientsTextLabel";
            patientsTextLabel.Size = new Size(91, 15);
            patientsTextLabel.TabIndex = 0;
            patientsTextLabel.Text = "Patients waiting";
            // 
            // patientsCountLabel
            // 
            patientsCountLabel.AutoSize = true;
            patientsCountLabel.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            patientsCountLabel.ForeColor = Color.FromArgb(0, 55, 105);
            patientsCountLabel.Location = new Point(10, 10);
            patientsCountLabel.Name = "patientsCountLabel";
            patientsCountLabel.Size = new Size(33, 37);
            patientsCountLabel.TabIndex = 1;
            patientsCountLabel.Text = "0";
            // 
            // appointmentsSummaryPanel
            // 
            appointmentsSummaryPanel.BorderStyle = BorderStyle.FixedSingle;
            appointmentsSummaryPanel.Controls.Add(appointmentsTextLabel);
            appointmentsSummaryPanel.Controls.Add(appointmentsCountLabel);
            appointmentsSummaryPanel.Location = new Point(0, 0);
            appointmentsSummaryPanel.Name = "appointmentsSummaryPanel";
            appointmentsSummaryPanel.Size = new Size(192, 74);
            appointmentsSummaryPanel.TabIndex = 2;
            // 
            // appointmentsTextLabel
            // 
            appointmentsTextLabel.AutoSize = true;
            appointmentsTextLabel.ForeColor = Color.FromArgb(0, 55, 105);
            appointmentsTextLabel.Location = new Point(10, 46);
            appointmentsTextLabel.Name = "appointmentsTextLabel";
            appointmentsTextLabel.Size = new Size(116, 15);
            appointmentsTextLabel.TabIndex = 0;
            appointmentsTextLabel.Text = "Appointments today";
            // 
            // appointmentsCountLabel
            // 
            appointmentsCountLabel.AutoSize = true;
            appointmentsCountLabel.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            appointmentsCountLabel.ForeColor = Color.FromArgb(0, 55, 105);
            appointmentsCountLabel.Location = new Point(10, 10);
            appointmentsCountLabel.Name = "appointmentsCountLabel";
            appointmentsCountLabel.Size = new Size(33, 37);
            appointmentsCountLabel.TabIndex = 1;
            appointmentsCountLabel.Text = "0";
            // 
            // schedulePanel
            // 
            schedulePanel.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            schedulePanel.BorderStyle = BorderStyle.FixedSingle;
            schedulePanel.Controls.Add(noShowButton);
            schedulePanel.Controls.Add(checkInButton);
            schedulePanel.Controls.Add(scheduleGrid);
            schedulePanel.Controls.Add(scheduleTitleLabel);
            schedulePanel.Location = new Point(12, 180);
            schedulePanel.Name = "schedulePanel";
            schedulePanel.Size = new Size(600, 408);
            schedulePanel.TabIndex = 3;
            // 
            // noShowButton
            // 
            noShowButton.FlatStyle = FlatStyle.Flat;
            noShowButton.ForeColor = Color.FromArgb(0, 55, 105);
            noShowButton.Location = new Point(98, 184);
            noShowButton.Name = "noShowButton";
            noShowButton.Size = new Size(113, 30);
            noShowButton.TabIndex = 0;
            noShowButton.Text = "Mark no-show";
            // 
            // checkInButton
            // 
            checkInButton.BackColor = Color.FromArgb(35, 83, 125);
            checkInButton.FlatStyle = FlatStyle.Flat;
            checkInButton.ForeColor = Color.White;
            checkInButton.Location = new Point(10, 184);
            checkInButton.Name = "checkInButton";
            checkInButton.Size = new Size(79, 30);
            checkInButton.TabIndex = 1;
            checkInButton.Text = "Check in";
            checkInButton.UseVisualStyleBackColor = false;
            // 
            // scheduleGrid
            // 
            scheduleGrid.AllowUserToAddRows = false;
            scheduleGrid.AllowUserToDeleteRows = false;
            scheduleGrid.AllowUserToResizeRows = false;
            scheduleGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            scheduleGrid.BackgroundColor = Color.White;
            scheduleGrid.BorderStyle = BorderStyle.None;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(218, 227, 237);
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            dataGridViewCellStyle1.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle1.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            scheduleGrid.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            scheduleGrid.Columns.AddRange(new DataGridViewColumn[] { dataGridViewTextBoxColumn4, dataGridViewTextBoxColumn5, dataGridViewTextBoxColumn6, dataGridViewTextBoxColumn7 });
            scheduleGrid.EnableHeadersVisualStyles = false;
            scheduleGrid.Location = new Point(10, 35);
            scheduleGrid.Name = "scheduleGrid";
            scheduleGrid.ReadOnly = true;
            scheduleGrid.RowHeadersVisible = false;
            scheduleGrid.Size = new Size(578, 141);
            scheduleGrid.TabIndex = 1;
            // 
            // scheduleTitleLabel
            // 
            scheduleTitleLabel.AutoSize = true;
            scheduleTitleLabel.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            scheduleTitleLabel.ForeColor = Color.FromArgb(0, 55, 105);
            scheduleTitleLabel.Location = new Point(10, 12);
            scheduleTitleLabel.Name = "scheduleTitleLabel";
            scheduleTitleLabel.Size = new Size(91, 15);
            scheduleTitleLabel.TabIndex = 2;
            scheduleTitleLabel.Text = "Today schedule";
            // 
            // providerQueuePanel
            // 
            providerQueuePanel.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Right;
            providerQueuePanel.BorderStyle = BorderStyle.FixedSingle;
            providerQueuePanel.Controls.Add(providerQueueGrid);
            providerQueuePanel.Controls.Add(providerQueueTitleLabel);
            providerQueuePanel.Location = new Point(624, 94);
            providerQueuePanel.Name = "providerQueuePanel";
            providerQueuePanel.Size = new Size(322, 494);
            providerQueuePanel.TabIndex = 4;
            // 
            // providerQueueGrid
            // 
            providerQueueGrid.AllowUserToAddRows = false;
            providerQueueGrid.AllowUserToDeleteRows = false;
            providerQueueGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            providerQueueGrid.BackgroundColor = Color.White;
            providerQueueGrid.BorderStyle = BorderStyle.None;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.FromArgb(218, 227, 237);
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            dataGridViewCellStyle2.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle2.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
            providerQueueGrid.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            providerQueueGrid.Columns.AddRange(new DataGridViewColumn[] { dataGridViewTextBoxColumn1, dataGridViewTextBoxColumn2, dataGridViewTextBoxColumn3 });
            providerQueueGrid.EnableHeadersVisualStyles = false;
            providerQueueGrid.Location = new Point(10, 35);
            providerQueueGrid.Name = "providerQueueGrid";
            providerQueueGrid.ReadOnly = true;
            providerQueueGrid.RowHeadersVisible = false;
            providerQueueGrid.Size = new Size(300, 85);
            providerQueueGrid.TabIndex = 1;
            // 
            // providerQueueTitleLabel
            // 
            providerQueueTitleLabel.AutoSize = true;
            providerQueueTitleLabel.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            providerQueueTitleLabel.ForeColor = Color.FromArgb(0, 55, 105);
            providerQueueTitleLabel.Location = new Point(10, 12);
            providerQueueTitleLabel.Name = "providerQueueTitleLabel";
            providerQueueTitleLabel.Size = new Size(93, 15);
            providerQueueTitleLabel.TabIndex = 2;
            providerQueueTitleLabel.Text = "Provider queue";
            // 
            // dataGridViewTextBoxColumn1
            // 
            dataGridViewTextBoxColumn1.HeaderText = "#";
            dataGridViewTextBoxColumn1.Name = "dataGridViewTextBoxColumn1";
            dataGridViewTextBoxColumn1.ReadOnly = true;
            // 
            // dataGridViewTextBoxColumn2
            // 
            dataGridViewTextBoxColumn2.HeaderText = "Patient";
            dataGridViewTextBoxColumn2.Name = "dataGridViewTextBoxColumn2";
            dataGridViewTextBoxColumn2.ReadOnly = true;
            // 
            // dataGridViewTextBoxColumn3
            // 
            dataGridViewTextBoxColumn3.HeaderText = "Arrived";
            dataGridViewTextBoxColumn3.Name = "dataGridViewTextBoxColumn3";
            dataGridViewTextBoxColumn3.ReadOnly = true;
            // 
            // dataGridViewTextBoxColumn4
            // 
            dataGridViewTextBoxColumn4.HeaderText = "Time";
            dataGridViewTextBoxColumn4.Name = "dataGridViewTextBoxColumn4";
            dataGridViewTextBoxColumn4.ReadOnly = true;
            // 
            // dataGridViewTextBoxColumn5
            // 
            dataGridViewTextBoxColumn5.HeaderText = "Patient";
            dataGridViewTextBoxColumn5.Name = "dataGridViewTextBoxColumn5";
            dataGridViewTextBoxColumn5.ReadOnly = true;
            // 
            // dataGridViewTextBoxColumn6
            // 
            dataGridViewTextBoxColumn6.HeaderText = "Provider";
            dataGridViewTextBoxColumn6.Name = "dataGridViewTextBoxColumn6";
            dataGridViewTextBoxColumn6.ReadOnly = true;
            // 
            // dataGridViewTextBoxColumn7
            // 
            dataGridViewTextBoxColumn7.HeaderText = "Status";
            dataGridViewTextBoxColumn7.Name = "dataGridViewTextBoxColumn7";
            dataGridViewTextBoxColumn7.ReadOnly = true;
            // 
            // adminDashboard
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(241, 243, 246);
            ClientSize = new Size(959, 604);
            Controls.Add(providerQueuePanel);
            Controls.Add(schedulePanel);
            Controls.Add(summaryPanel);
            Controls.Add(navigationPanel);
            Controls.Add(headerPanel);
            Font = new Font("Segoe UI", 9F);
            MinimumSize = new Size(959, 604);
            Name = "adminDashboard";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Dashboard";
            headerPanel.ResumeLayout(false);
            headerPanel.PerformLayout();
            navigationPanel.ResumeLayout(false);
            summaryPanel.ResumeLayout(false);
            noShowsSummaryPanel.ResumeLayout(false);
            noShowsSummaryPanel.PerformLayout();
            patientsSummaryPanel.ResumeLayout(false);
            patientsSummaryPanel.PerformLayout();
            appointmentsSummaryPanel.ResumeLayout(false);
            appointmentsSummaryPanel.PerformLayout();
            schedulePanel.ResumeLayout(false);
            schedulePanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)scheduleGrid).EndInit();
            providerQueuePanel.ResumeLayout(false);
            providerQueuePanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)providerQueueGrid).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn4;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn5;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn6;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn7;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn1;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn2;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn3;
    }
}
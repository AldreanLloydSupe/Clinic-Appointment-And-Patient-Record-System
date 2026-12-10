namespace Clinic_Appoinment_And_Patient_Record_System.Provider
{
    partial class providerDashboard
    {
        private Panel headerPanel;
        private Label titleLabel;
        private Label roleLabel;
        private Panel navigationPanel;
        private Button queueButton;
        private Button scheduleButton;
        private Button noteButton;
        private Button logoutButton;
        private Panel summaryPanel;
        private Label appointmentsCountLabel;
        private Label appointmentsCaptionLabel;
        private Label waitingCountLabel;
        private Label waitingCaptionLabel;
        private Label completedCountLabel;
        private Label completedCaptionLabel;
        private Panel appointmentsPanel;
        private Label appointmentsTitleLabel;
        private DataGridView appointmentsGrid;
        private Panel waitingPanel;
        private Label waitingTitleLabel;
        private DataGridView waitingGrid;
        private Button startVisitButton;
        private Button openNoteButton;
        private Label statusLabel;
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
            components = new System.ComponentModel.Container(); headerPanel = new Panel(); titleLabel = new Label(); roleLabel = new Label(); navigationPanel = new Panel(); queueButton = new Button(); scheduleButton = new Button(); noteButton = new Button(); logoutButton = new Button(); summaryPanel = new Panel(); appointmentsCountLabel = new Label(); appointmentsCaptionLabel = new Label(); waitingCountLabel = new Label(); waitingCaptionLabel = new Label(); completedCountLabel = new Label(); completedCaptionLabel = new Label(); appointmentsPanel = new Panel(); appointmentsTitleLabel = new Label(); appointmentsGrid = new DataGridView(); waitingPanel = new Panel(); waitingTitleLabel = new Label(); waitingGrid = new DataGridView(); startVisitButton = new Button(); openNoteButton = new Button(); statusLabel = new Label();
            headerPanel.SuspendLayout(); navigationPanel.SuspendLayout(); summaryPanel.SuspendLayout(); appointmentsPanel.SuspendLayout(); ((System.ComponentModel.ISupportInitialize)appointmentsGrid).BeginInit(); waitingPanel.SuspendLayout(); ((System.ComponentModel.ISupportInitialize)waitingGrid).BeginInit(); SuspendLayout();
            headerPanel.BackColor = Color.FromArgb(35, 83, 125); headerPanel.Dock = DockStyle.Top; headerPanel.Height = 35; headerPanel.Controls.Add(titleLabel); headerPanel.Controls.Add(roleLabel);
            titleLabel.AutoSize = true; titleLabel.Font = new Font("Segoe UI", 9F, FontStyle.Bold); titleLabel.ForeColor = Color.White; titleLabel.Location = new Point(12, 9); titleLabel.Text = "Provider Portal - Today's Queue"; roleLabel.AutoSize = false; roleLabel.Font = new Font("Segoe UI", 9F, FontStyle.Bold); roleLabel.ForeColor = Color.White; roleLabel.Location = new Point(600, 7); roleLabel.Size = new Size(340, 20); roleLabel.TextAlign = ContentAlignment.MiddleRight; roleLabel.Text = "Role: Provider - Dr. Provider 1";
            navigationPanel.BackColor = Color.White; navigationPanel.Dock = DockStyle.Top; navigationPanel.Height = 46; navigationPanel.Controls.Add(queueButton); navigationPanel.Controls.Add(scheduleButton); navigationPanel.Controls.Add(noteButton); navigationPanel.Controls.Add(logoutButton);
            queueButton.BackColor = Color.FromArgb(35, 83, 125); queueButton.FlatStyle = FlatStyle.Flat; queueButton.ForeColor = Color.White; queueButton.Location = new Point(13, 8); queueButton.Size = new Size(109, 30); queueButton.Text = "Today's Queue"; queueButton.UseVisualStyleBackColor = false; scheduleButton.FlatStyle = FlatStyle.Flat; scheduleButton.ForeColor = Color.FromArgb(0, 55, 105); scheduleButton.Location = new Point(130, 8); scheduleButton.Size = new Size(100, 30); scheduleButton.Text = "My Schedule"; noteButton.FlatStyle = FlatStyle.Flat; noteButton.ForeColor = Color.FromArgb(0, 55, 105); noteButton.Location = new Point(238, 8); noteButton.Size = new Size(81, 30); noteButton.Text = "Visit Note"; logoutButton.BackColor = Color.FromArgb(42, 77, 108); logoutButton.Dock = DockStyle.Right; logoutButton.FlatAppearance.BorderSize = 0; logoutButton.FlatStyle = FlatStyle.Flat; logoutButton.ForeColor = Color.White; logoutButton.Name = "logoutButton"; logoutButton.Size = new Size(90, 30); logoutButton.Text = "Log out"; logoutButton.UseVisualStyleBackColor = false; navigationPanel.Padding = new Padding(0, 8, 13, 8);
            summaryPanel.BackColor = Color.FromArgb(241, 243, 246); summaryPanel.Location = new Point(13, 91); summaryPanel.Size = new Size(600, 71); summaryPanel.Controls.Add(appointmentsCountLabel); summaryPanel.Controls.Add(appointmentsCaptionLabel); summaryPanel.Controls.Add(waitingCountLabel); summaryPanel.Controls.Add(waitingCaptionLabel); summaryPanel.Controls.Add(completedCountLabel); summaryPanel.Controls.Add(completedCaptionLabel);
            appointmentsCountLabel.AutoSize = true; appointmentsCountLabel.Font = new Font("Segoe UI", 18F, FontStyle.Bold); appointmentsCountLabel.ForeColor = Color.FromArgb(35, 83, 125); appointmentsCountLabel.Location = new Point(12, 11); appointmentsCountLabel.Text = "0"; appointmentsCaptionLabel.AutoSize = true; appointmentsCaptionLabel.Location = new Point(12, 43); appointmentsCaptionLabel.Text = "Appointments today"; waitingCountLabel.AutoSize = true; waitingCountLabel.Font = new Font("Segoe UI", 18F, FontStyle.Bold); waitingCountLabel.ForeColor = Color.FromArgb(35, 83, 125); waitingCountLabel.Location = new Point(215, 11); waitingCountLabel.Text = "0"; waitingCaptionLabel.AutoSize = true; waitingCaptionLabel.Location = new Point(215, 43); waitingCaptionLabel.Text = "Patients waiting"; completedCountLabel.AutoSize = true; completedCountLabel.Font = new Font("Segoe UI", 18F, FontStyle.Bold); completedCountLabel.ForeColor = Color.FromArgb(35, 83, 125); completedCountLabel.Location = new Point(418, 11); completedCountLabel.Text = "0"; completedCaptionLabel.AutoSize = true; completedCaptionLabel.Location = new Point(418, 43); completedCaptionLabel.Text = "Visits completed";
            appointmentsPanel.BackColor = Color.White; appointmentsPanel.BorderStyle = BorderStyle.FixedSingle; appointmentsPanel.Location = new Point(13, 174); appointmentsPanel.Size = new Size(600, 387); appointmentsPanel.Controls.Add(appointmentsTitleLabel); appointmentsPanel.Controls.Add(appointmentsGrid); appointmentsPanel.Controls.Add(startVisitButton); appointmentsPanel.Controls.Add(openNoteButton); appointmentsPanel.Controls.Add(statusLabel); appointmentsTitleLabel.AutoSize = true; appointmentsTitleLabel.Font = new Font("Segoe UI", 9F, FontStyle.Bold); appointmentsTitleLabel.ForeColor = Color.FromArgb(0, 55, 105); appointmentsTitleLabel.Location = new Point(10, 12); appointmentsTitleLabel.Text = "My appointments today";
            appointmentsGrid.AllowUserToAddRows = false; appointmentsGrid.AllowUserToDeleteRows = false; appointmentsGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill; appointmentsGrid.BackgroundColor = Color.White; appointmentsGrid.BorderStyle = BorderStyle.None; appointmentsGrid.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(218, 227, 237); appointmentsGrid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold); appointmentsGrid.EnableHeadersVisualStyles = false; appointmentsGrid.Location = new Point(10, 35); appointmentsGrid.ReadOnly = true; appointmentsGrid.RowHeadersVisible = false; appointmentsGrid.Size = new Size(578, 157); appointmentsGrid.Columns.Add("Time", "Time"); appointmentsGrid.Columns.Add("Patient", "Patient"); appointmentsGrid.Columns.Add("Type", "Type"); appointmentsGrid.Columns.Add("Status", "Status");
            startVisitButton.BackColor = Color.FromArgb(35, 83, 125); startVisitButton.FlatStyle = FlatStyle.Flat; startVisitButton.ForeColor = Color.White; startVisitButton.Location = new Point(10, 347); startVisitButton.Size = new Size(78, 28); startVisitButton.Text = "Start visit"; startVisitButton.UseVisualStyleBackColor = false; openNoteButton.FlatStyle = FlatStyle.Flat; openNoteButton.ForeColor = Color.FromArgb(0, 55, 105); openNoteButton.Location = new Point(96, 347); openNoteButton.Size = new Size(87, 28); openNoteButton.Text = "Open note"; statusLabel.AutoSize = true; statusLabel.ForeColor = Color.FromArgb(0, 55, 105); statusLabel.Location = new Point(10, 320); statusLabel.Text = "Ready.";
            waitingPanel.BackColor = Color.White; waitingPanel.BorderStyle = BorderStyle.FixedSingle; waitingPanel.Location = new Point(625, 91); waitingPanel.Size = new Size(321, 470); waitingPanel.Controls.Add(waitingTitleLabel); waitingPanel.Controls.Add(waitingGrid); waitingTitleLabel.AutoSize = true; waitingTitleLabel.Font = new Font("Segoe UI", 9F, FontStyle.Bold); waitingTitleLabel.ForeColor = Color.FromArgb(0, 55, 105); waitingTitleLabel.Location = new Point(10, 12); waitingTitleLabel.Text = "Waiting queue";
            waitingGrid.AllowUserToAddRows = false; waitingGrid.AllowUserToDeleteRows = false; waitingGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill; waitingGrid.BackgroundColor = Color.White; waitingGrid.BorderStyle = BorderStyle.None; waitingGrid.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(218, 227, 237); waitingGrid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold); waitingGrid.EnableHeadersVisualStyles = false; waitingGrid.Location = new Point(10, 35); waitingGrid.ReadOnly = true; waitingGrid.RowHeadersVisible = false; waitingGrid.Size = new Size(299, 78); waitingGrid.Columns.Add("Number", "#"); waitingGrid.Columns.Add("Patient", "Patient"); waitingGrid.Columns.Add("Arrived", "Arrived");
            AutoScaleDimensions = new SizeF(7F, 15F); AutoScaleMode = AutoScaleMode.Font; BackColor = Color.FromArgb(241, 243, 246); ClientSize = new Size(958, 600); MinimumSize = new Size(958, 600); Controls.Add(waitingPanel); Controls.Add(appointmentsPanel); Controls.Add(summaryPanel); Controls.Add(navigationPanel); Controls.Add(headerPanel); Font = new Font("Segoe UI", 9F); FormBorderStyle = FormBorderStyle.Sizable; MaximizeBox = true; Name = "providerDashboard"; StartPosition = FormStartPosition.CenterScreen; Text = "Provider Dashboard";
            headerPanel.ResumeLayout(false); headerPanel.PerformLayout(); navigationPanel.ResumeLayout(false); summaryPanel.ResumeLayout(false); summaryPanel.PerformLayout(); appointmentsPanel.ResumeLayout(false); appointmentsPanel.PerformLayout(); ((System.ComponentModel.ISupportInitialize)appointmentsGrid).EndInit(); waitingPanel.ResumeLayout(false); waitingPanel.PerformLayout(); ((System.ComponentModel.ISupportInitialize)waitingGrid).EndInit(); ResumeLayout(false);
        }

        #endregion
    }
}
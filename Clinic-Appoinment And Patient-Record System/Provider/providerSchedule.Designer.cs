namespace Clinic_Appoinment_And_Patient_Record_System.Provider
{
    partial class providerSchedule
    {
        private Panel headerPanel;
        private Label titleLabel;
        private Label roleLabel;
        private Panel navigationPanel;
        private Button queueButton;
        private Button scheduleButton;
        private Button noteButton;
        private Button logoutButton;
        private Panel schedulePanel;
        private Label scheduleTitleLabel;
        private DataGridView scheduleGrid;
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
            components = new System.ComponentModel.Container(); headerPanel = new Panel(); titleLabel = new Label(); roleLabel = new Label(); navigationPanel = new Panel(); queueButton = new Button(); scheduleButton = new Button(); noteButton = new Button(); logoutButton = new Button(); schedulePanel = new Panel(); scheduleTitleLabel = new Label(); scheduleGrid = new DataGridView(); statusLabel = new Label();
            headerPanel.SuspendLayout(); navigationPanel.SuspendLayout(); schedulePanel.SuspendLayout(); ((System.ComponentModel.ISupportInitialize)scheduleGrid).BeginInit(); SuspendLayout();
            headerPanel.BackColor = Color.FromArgb(35, 83, 125); headerPanel.Dock = DockStyle.Top; headerPanel.Height = 35; headerPanel.Controls.Add(titleLabel); headerPanel.Controls.Add(roleLabel);
            titleLabel.AutoSize = true; titleLabel.Font = new Font("Segoe UI", 9F, FontStyle.Bold); titleLabel.ForeColor = Color.White; titleLabel.Location = new Point(12, 9); titleLabel.Text = "Provider Portal - My Schedule"; roleLabel.AutoSize = false; roleLabel.Font = new Font("Segoe UI", 9F, FontStyle.Bold); roleLabel.ForeColor = Color.White; roleLabel.Location = new Point(600, 7); roleLabel.Size = new Size(340, 20); roleLabel.TextAlign = ContentAlignment.MiddleRight; roleLabel.Text = "Role: Provider - Dr. Provider 1";
            navigationPanel.BackColor = Color.White; navigationPanel.Dock = DockStyle.Top; navigationPanel.Height = 46; navigationPanel.Controls.Add(queueButton); navigationPanel.Controls.Add(scheduleButton); navigationPanel.Controls.Add(noteButton); navigationPanel.Controls.Add(logoutButton);
            queueButton.FlatStyle = FlatStyle.Flat; queueButton.ForeColor = Color.FromArgb(0, 55, 105); queueButton.Location = new Point(17, 8); queueButton.Size = new Size(109, 30); queueButton.Text = "Today's Queue"; scheduleButton.BackColor = Color.FromArgb(35, 83, 125); scheduleButton.FlatStyle = FlatStyle.Flat; scheduleButton.ForeColor = Color.White; scheduleButton.Location = new Point(134, 8); scheduleButton.Size = new Size(100, 30); scheduleButton.Text = "My Schedule"; scheduleButton.UseVisualStyleBackColor = false; noteButton.FlatStyle = FlatStyle.Flat; noteButton.ForeColor = Color.FromArgb(0, 55, 105); noteButton.Location = new Point(242, 8); noteButton.Size = new Size(81, 30); noteButton.Text = "Visit Note"; logoutButton.BackColor = Color.FromArgb(42, 77, 108); logoutButton.Dock = DockStyle.Right; logoutButton.FlatAppearance.BorderSize = 0; logoutButton.FlatStyle = FlatStyle.Flat; logoutButton.ForeColor = Color.White; logoutButton.Name = "logoutButton"; logoutButton.Size = new Size(90, 30); logoutButton.Text = "Log out"; logoutButton.UseVisualStyleBackColor = false; navigationPanel.Padding = new Padding(0, 8, 13, 8);
            schedulePanel.BackColor = Color.White; schedulePanel.BorderStyle = BorderStyle.FixedSingle; schedulePanel.Location = new Point(17, 92); schedulePanel.Size = new Size(934, 470); schedulePanel.Controls.Add(scheduleTitleLabel); schedulePanel.Controls.Add(scheduleGrid); schedulePanel.Controls.Add(statusLabel);
            scheduleTitleLabel.AutoSize = true; scheduleTitleLabel.Font = new Font("Segoe UI", 9F, FontStyle.Bold); scheduleTitleLabel.ForeColor = Color.FromArgb(0, 55, 105); scheduleTitleLabel.Location = new Point(10, 12); scheduleTitleLabel.Text = "My schedule - Monday - Hours 09:00-17:00 - Break 12:00-13:00";
            scheduleGrid.AllowUserToAddRows = false; scheduleGrid.AllowUserToDeleteRows = false; scheduleGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill; scheduleGrid.BackgroundColor = Color.White; scheduleGrid.BorderStyle = BorderStyle.None; scheduleGrid.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(218, 227, 237); scheduleGrid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold); scheduleGrid.EnableHeadersVisualStyles = false; scheduleGrid.Location = new Point(10, 34); scheduleGrid.ReadOnly = true; scheduleGrid.RowHeadersVisible = false; scheduleGrid.Size = new Size(910, 390); scheduleGrid.Columns.Add("Slot", "Slot"); scheduleGrid.Columns.Add("Patient", "Patient"); scheduleGrid.Columns.Add("Status", "Status"); scheduleGrid.Columns["Slot"].FillWeight = 20; scheduleGrid.Columns["Patient"].FillWeight = 50; scheduleGrid.Columns["Status"].FillWeight = 30;
            statusLabel.AutoSize = true; statusLabel.ForeColor = Color.FromArgb(0, 55, 105); statusLabel.Location = new Point(10, 435); statusLabel.Text = "Ready.";
            AutoScaleDimensions = new SizeF(7F, 15F); AutoScaleMode = AutoScaleMode.Font; BackColor = Color.FromArgb(241, 243, 246); ClientSize = new Size(968, 600); MinimumSize = new Size(968, 600); Controls.Add(schedulePanel); Controls.Add(navigationPanel); Controls.Add(headerPanel); Font = new Font("Segoe UI", 9F); FormBorderStyle = FormBorderStyle.Sizable; MaximizeBox = true; Name = "providerSchedule"; StartPosition = FormStartPosition.CenterScreen; Text = "Provider Schedule";
            headerPanel.ResumeLayout(false); headerPanel.PerformLayout(); navigationPanel.ResumeLayout(false); schedulePanel.ResumeLayout(false); schedulePanel.PerformLayout(); ((System.ComponentModel.ISupportInitialize)scheduleGrid).EndInit(); ResumeLayout(false);
        }

        #endregion
    }
}
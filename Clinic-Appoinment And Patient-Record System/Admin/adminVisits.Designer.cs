namespace Clinic_Appoinment_And_Patient_Record_System.Admin
{
    partial class adminVisits
    {
        private Panel headerPanel;
        private Label titleLabel;
        private Label roleLabel;
        private Panel navigationPanel;
        private Button dashboardButton;
        private Button patientsButton;
        private Button appointmentsButton;
        private Button visitsButton;
        private Button billingButton;
        private Button reportsButton;
        private Panel queuePanel;
        private Label queueTitleLabel;
        private DataGridView queueGrid;
        private Label priorVisitsLabel;
        private DataGridView priorVisitsGrid;
        private Panel notesPanel;
        private Label notesTitleLabel;
        private Label chiefComplaintLabel;
        private Label observationsLabel;
        private Label diagnosisLabel;
        private Label treatmentPlanLabel;
        private TextBox chiefComplaintTextBox;
        private TextBox observationsTextBox;
        private TextBox diagnosisTextBox;
        private TextBox treatmentPlanTextBox;
        private Button saveDraftButton;
        private Button completeButton;
        private Label visitDetailsLabel;
        private Label patientDetailsLabel;
        private Label providerDetailsLabel;
        private Label visitDateDetailsLabel;
        private Label visitStatusLabel;
        private Label visitStatusValueLabel;
        private TextBox patientDetailsTextBox;
        private TextBox providerDetailsTextBox;
        private DateTimePicker visitDatePicker;
        private ComboBox visitStatusComboBox;
        private Button cancelVisitButton;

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
            components = new System.ComponentModel.Container();
            headerPanel = new Panel(); titleLabel = new Label(); roleLabel = new Label(); navigationPanel = new Panel(); dashboardButton = new Button(); patientsButton = new Button(); appointmentsButton = new Button(); visitsButton = new Button(); billingButton = new Button(); reportsButton = new Button(); queuePanel = new Panel(); queueTitleLabel = new Label(); queueGrid = new DataGridView(); priorVisitsLabel = new Label(); priorVisitsGrid = new DataGridView(); notesPanel = new Panel(); notesTitleLabel = new Label(); chiefComplaintLabel = new Label(); observationsLabel = new Label(); diagnosisLabel = new Label(); treatmentPlanLabel = new Label(); chiefComplaintTextBox = new TextBox(); observationsTextBox = new TextBox(); diagnosisTextBox = new TextBox(); treatmentPlanTextBox = new TextBox(); saveDraftButton = new Button(); completeButton = new Button();
            visitDetailsLabel = new Label(); patientDetailsLabel = new Label(); providerDetailsLabel = new Label(); visitDateDetailsLabel = new Label(); visitStatusLabel = new Label(); visitStatusValueLabel = new Label(); patientDetailsTextBox = new TextBox(); providerDetailsTextBox = new TextBox(); visitDatePicker = new DateTimePicker(); visitStatusComboBox = new ComboBox(); cancelVisitButton = new Button();
            headerPanel.SuspendLayout(); navigationPanel.SuspendLayout(); queuePanel.SuspendLayout(); ((System.ComponentModel.ISupportInitialize)queueGrid).BeginInit(); ((System.ComponentModel.ISupportInitialize)priorVisitsGrid).BeginInit(); notesPanel.SuspendLayout(); SuspendLayout();
            headerPanel.BackColor = Color.FromArgb(35, 83, 125); headerPanel.Dock = DockStyle.Top; headerPanel.Height = 35; headerPanel.Controls.Add(titleLabel); headerPanel.Controls.Add(roleLabel);
            titleLabel.AutoSize = true; titleLabel.Font = new Font("Segoe UI", 9F, FontStyle.Bold); titleLabel.ForeColor = Color.White; titleLabel.Location = new Point(12, 9); titleLabel.Text = "Visit Record";
            roleLabel.AutoSize = false; roleLabel.Font = new Font("Segoe UI", 9F, FontStyle.Bold); roleLabel.ForeColor = Color.White; roleLabel.Location = new Point(600, 7); roleLabel.Size = new Size(340, 20); roleLabel.TextAlign = ContentAlignment.MiddleRight; roleLabel.Text = "Role: Administrator";
            navigationPanel.BackColor = Color.White; navigationPanel.Dock = DockStyle.Top; navigationPanel.Height = 46; navigationPanel.Controls.Add(dashboardButton); navigationPanel.Controls.Add(patientsButton); navigationPanel.Controls.Add(appointmentsButton); navigationPanel.Controls.Add(visitsButton); navigationPanel.Controls.Add(billingButton); navigationPanel.Controls.Add(reportsButton);
            dashboardButton.FlatStyle = FlatStyle.Flat; dashboardButton.ForeColor = Color.FromArgb(0, 55, 105); dashboardButton.Location = new Point(12, 8); dashboardButton.Size = new Size(93, 30); dashboardButton.Text = "Dashboard"; dashboardButton.UseVisualStyleBackColor = true;
            patientsButton.FlatStyle = FlatStyle.Flat; patientsButton.ForeColor = Color.FromArgb(0, 55, 105); patientsButton.Location = new Point(111, 8); patientsButton.Size = new Size(75, 30); patientsButton.Text = "Patients"; patientsButton.UseVisualStyleBackColor = true;
            appointmentsButton.FlatStyle = FlatStyle.Flat; appointmentsButton.ForeColor = Color.FromArgb(0, 55, 105); appointmentsButton.Location = new Point(192, 8); appointmentsButton.Size = new Size(111, 30); appointmentsButton.Text = "Appointments"; appointmentsButton.UseVisualStyleBackColor = true;
            visitsButton.BackColor = Color.FromArgb(35, 83, 125); visitsButton.FlatStyle = FlatStyle.Flat; visitsButton.ForeColor = Color.White; visitsButton.Location = new Point(309, 8); visitsButton.Size = new Size(60, 30); visitsButton.Text = "Visits"; visitsButton.UseVisualStyleBackColor = false;
            billingButton.FlatStyle = FlatStyle.Flat; billingButton.ForeColor = Color.FromArgb(0, 55, 105); billingButton.Location = new Point(375, 8); billingButton.Size = new Size(64, 30); billingButton.Text = "Billing"; billingButton.UseVisualStyleBackColor = true;
            reportsButton.FlatStyle = FlatStyle.Flat; reportsButton.ForeColor = Color.FromArgb(0, 55, 105); reportsButton.Location = new Point(445, 8); reportsButton.Size = new Size(75, 30); reportsButton.Text = "Reports"; reportsButton.UseVisualStyleBackColor = true;
            queuePanel.BackColor = Color.White; queuePanel.BorderStyle = BorderStyle.FixedSingle; queuePanel.Location = new Point(12, 94); queuePanel.Size = new Size(352, 494); queuePanel.Controls.Add(queueTitleLabel); queuePanel.Controls.Add(queueGrid); queuePanel.Controls.Add(priorVisitsLabel); queuePanel.Controls.Add(priorVisitsGrid);
            queueTitleLabel.AutoSize = true; queueTitleLabel.Font = new Font("Segoe UI", 9F, FontStyle.Bold); queueTitleLabel.ForeColor = Color.FromArgb(0, 55, 105); queueTitleLabel.Location = new Point(10, 12); queueTitleLabel.Text = "Today's visit queue";
            queueGrid.AllowUserToAddRows = false; queueGrid.AllowUserToDeleteRows = false; queueGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill; queueGrid.BackgroundColor = Color.White; queueGrid.BorderStyle = BorderStyle.None; queueGrid.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(218, 227, 237); queueGrid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold); queueGrid.EnableHeadersVisualStyles = false; queueGrid.Location = new Point(10, 35); queueGrid.ReadOnly = true; queueGrid.RowHeadersVisible = false; queueGrid.Size = new Size(330, 85); queueGrid.Columns.Add("Patient", "Patient"); queueGrid.Columns.Add("Status", "Status");
            priorVisitsLabel.AutoSize = true; priorVisitsLabel.Font = new Font("Segoe UI", 9F, FontStyle.Bold); priorVisitsLabel.ForeColor = Color.FromArgb(0, 55, 105); priorVisitsLabel.Location = new Point(10, 136); priorVisitsLabel.Text = "Previous visits";
            priorVisitsGrid.AllowUserToAddRows = false; priorVisitsGrid.AllowUserToDeleteRows = false; priorVisitsGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill; priorVisitsGrid.BackgroundColor = Color.White; priorVisitsGrid.BorderStyle = BorderStyle.None; priorVisitsGrid.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(218, 227, 237); priorVisitsGrid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold); priorVisitsGrid.EnableHeadersVisualStyles = false; priorVisitsGrid.Location = new Point(10, 158); priorVisitsGrid.ReadOnly = true; priorVisitsGrid.RowHeadersVisible = false; priorVisitsGrid.Size = new Size(330, 105); priorVisitsGrid.Columns.Add("Date", "Date"); priorVisitsGrid.Columns.Add("Diagnosis", "Diagnosis");
            notesPanel.BackColor = Color.White; notesPanel.BorderStyle = BorderStyle.FixedSingle; notesPanel.Location = new Point(376, 94); notesPanel.Size = new Size(570, 494); notesPanel.Controls.Add(notesTitleLabel); notesPanel.Controls.Add(visitDetailsLabel); notesPanel.Controls.Add(patientDetailsLabel); notesPanel.Controls.Add(providerDetailsLabel); notesPanel.Controls.Add(visitDateDetailsLabel); notesPanel.Controls.Add(visitStatusLabel); notesPanel.Controls.Add(visitStatusValueLabel); notesPanel.Controls.Add(patientDetailsTextBox); notesPanel.Controls.Add(providerDetailsTextBox); notesPanel.Controls.Add(visitDatePicker); notesPanel.Controls.Add(visitStatusComboBox); notesPanel.Controls.Add(chiefComplaintLabel); notesPanel.Controls.Add(observationsLabel); notesPanel.Controls.Add(diagnosisLabel); notesPanel.Controls.Add(treatmentPlanLabel); notesPanel.Controls.Add(chiefComplaintTextBox); notesPanel.Controls.Add(observationsTextBox); notesPanel.Controls.Add(diagnosisTextBox); notesPanel.Controls.Add(treatmentPlanTextBox); notesPanel.Controls.Add(saveDraftButton); notesPanel.Controls.Add(completeButton); notesPanel.Controls.Add(cancelVisitButton);
            notesTitleLabel.AutoSize = true; notesTitleLabel.Font = new Font("Segoe UI", 9F, FontStyle.Bold); notesTitleLabel.ForeColor = Color.FromArgb(0, 55, 105); notesTitleLabel.Location = new Point(10, 10); notesTitleLabel.Text = "Selected visit";
            visitDetailsLabel.AutoSize = true; visitDetailsLabel.Font = new Font("Segoe UI", 8F, FontStyle.Bold); visitDetailsLabel.ForeColor = Color.FromArgb(0, 55, 105); visitDetailsLabel.Location = new Point(10, 34); visitDetailsLabel.Text = "Visit details";
            patientDetailsLabel.AutoSize = true; patientDetailsLabel.Location = new Point(10, 60); patientDetailsLabel.Text = "Patient"; providerDetailsLabel.AutoSize = true; providerDetailsLabel.Location = new Point(10, 88); providerDetailsLabel.Text = "Provider"; visitDateDetailsLabel.AutoSize = true; visitDateDetailsLabel.Location = new Point(295, 60); visitDateDetailsLabel.Text = "Date"; visitStatusLabel.AutoSize = true; visitStatusLabel.Location = new Point(295, 88); visitStatusLabel.Text = "Status"; visitStatusValueLabel.AutoSize = true; visitStatusValueLabel.Location = new Point(365, 88); visitStatusValueLabel.Text = "No visit selected";
            patientDetailsTextBox.Location = new Point(70, 56); patientDetailsTextBox.ReadOnly = true; patientDetailsTextBox.Size = new Size(210, 23); providerDetailsTextBox.Location = new Point(70, 84); providerDetailsTextBox.ReadOnly = true; providerDetailsTextBox.Size = new Size(210, 23); visitDatePicker.Location = new Point(330, 56); visitDatePicker.Size = new Size(220, 23); visitDatePicker.Enabled = false; visitStatusComboBox.DropDownStyle = ComboBoxStyle.DropDownList; visitStatusComboBox.Location = new Point(365, 84); visitStatusComboBox.Size = new Size(185, 23); visitStatusComboBox.Items.AddRange(new object[] { "Scheduled", "Checked in", "In consultation", "Completed", "Cancelled", "No-show" }); visitStatusComboBox.Enabled = false;
            chiefComplaintLabel.AutoSize = true; chiefComplaintLabel.Location = new Point(10, 125); chiefComplaintLabel.Text = "Chief complaint"; observationsLabel.AutoSize = true; observationsLabel.Location = new Point(10, 189); observationsLabel.Text = "Observations"; diagnosisLabel.AutoSize = true; diagnosisLabel.Location = new Point(10, 253); diagnosisLabel.Text = "Diagnosis"; treatmentPlanLabel.AutoSize = true; treatmentPlanLabel.Location = new Point(10, 317); treatmentPlanLabel.Text = "Treatment plan";
            chiefComplaintTextBox.Location = new Point(120, 115); chiefComplaintTextBox.Multiline = true; chiefComplaintTextBox.ScrollBars = ScrollBars.Vertical; chiefComplaintTextBox.Size = new Size(430, 58); observationsTextBox.Location = new Point(120, 179); observationsTextBox.Multiline = true; observationsTextBox.ScrollBars = ScrollBars.Vertical; observationsTextBox.Size = new Size(430, 58); diagnosisTextBox.Location = new Point(120, 243); diagnosisTextBox.Multiline = true; diagnosisTextBox.ScrollBars = ScrollBars.Vertical; diagnosisTextBox.Size = new Size(430, 58); treatmentPlanTextBox.Location = new Point(120, 307); treatmentPlanTextBox.Multiline = true; treatmentPlanTextBox.ScrollBars = ScrollBars.Vertical; treatmentPlanTextBox.Size = new Size(430, 58);
            saveDraftButton.FlatStyle = FlatStyle.Flat; saveDraftButton.ForeColor = Color.FromArgb(0, 55, 105); saveDraftButton.Location = new Point(10, 380); saveDraftButton.Size = new Size(88, 30); saveDraftButton.Text = "Save draft"; saveDraftButton.UseVisualStyleBackColor = true;
            completeButton.BackColor = Color.FromArgb(35, 83, 125); completeButton.FlatStyle = FlatStyle.Flat; completeButton.ForeColor = Color.White; completeButton.Location = new Point(106, 380); completeButton.Size = new Size(125, 30); completeButton.Text = "Complete visit"; completeButton.UseVisualStyleBackColor = false;
            cancelVisitButton.FlatStyle = FlatStyle.Flat; cancelVisitButton.ForeColor = Color.FromArgb(150, 40, 40); cancelVisitButton.Location = new Point(241, 380); cancelVisitButton.Size = new Size(105, 30); cancelVisitButton.Text = "Cancel visit"; cancelVisitButton.UseVisualStyleBackColor = true;
            AutoScaleDimensions = new SizeF(7F, 15F); AutoScaleMode = AutoScaleMode.Font; BackColor = Color.FromArgb(241, 243, 246); ClientSize = new Size(958, 600); MinimumSize = new Size(958, 600); Controls.Add(notesPanel); Controls.Add(queuePanel); Controls.Add(navigationPanel); Controls.Add(headerPanel); Font = new Font("Segoe UI", 9F); FormBorderStyle = FormBorderStyle.Sizable; MaximizeBox = true; Name = "adminVisits"; StartPosition = FormStartPosition.CenterScreen; Text = "Visit Record";
            headerPanel.ResumeLayout(false); headerPanel.PerformLayout(); navigationPanel.ResumeLayout(false); queuePanel.ResumeLayout(false); queuePanel.PerformLayout(); ((System.ComponentModel.ISupportInitialize)queueGrid).EndInit(); ((System.ComponentModel.ISupportInitialize)priorVisitsGrid).EndInit(); notesPanel.ResumeLayout(false); notesPanel.PerformLayout(); ResumeLayout(false);
        }

        private static void ConfigureLabel(Label label, string text, int x, int y) { label.AutoSize = true; label.ForeColor = Color.FromArgb(0, 55, 105); label.Location = new Point(x, y); label.Text = text; }
        private static void ConfigureNotesBox(TextBox textBox, int x, int y) { textBox.Location = new Point(x, y); textBox.Multiline = true; textBox.ScrollBars = ScrollBars.Vertical; textBox.Size = new Size(439, 58); }
        private static void ConfigureGrid(DataGridView grid, Point location, Size size) { grid.AllowUserToAddRows = false; grid.AllowUserToDeleteRows = false; grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill; grid.BackgroundColor = Color.White; grid.BorderStyle = BorderStyle.None; grid.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(218, 227, 237); grid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold); grid.EnableHeadersVisualStyles = false; grid.Location = location; grid.ReadOnly = true; grid.RowHeadersVisible = false; grid.Size = size; }

        #endregion
    }
}
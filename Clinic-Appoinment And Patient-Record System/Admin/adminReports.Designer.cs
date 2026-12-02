namespace Clinic_Appoinment_And_Patient_Record_System.Admin
{
    partial class adminReports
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
        private Panel filterPanel;
        private Label fromLabel;
        private Label toLabel;
        private Label providerLabel;
        private DateTimePicker fromDatePicker;
        private DateTimePicker toDatePicker;
        private ComboBox providerComboBox;
        private Button runButton;
        private Button exportButton;
        private Button printButton;
        private Panel appointmentsPanel;
        private Label appointmentsTitleLabel;
        private DataGridView appointmentsGrid;
        private Panel billingPanel;
        private Label billingTitleLabel;
        private DataGridView billingGrid;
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
            components = new System.ComponentModel.Container(); headerPanel = new Panel(); titleLabel = new Label(); roleLabel = new Label(); navigationPanel = new Panel(); dashboardButton = new Button(); patientsButton = new Button(); appointmentsButton = new Button(); visitsButton = new Button(); billingButton = new Button(); reportsButton = new Button(); filterPanel = new Panel(); fromLabel = new Label(); toLabel = new Label(); providerLabel = new Label(); fromDatePicker = new DateTimePicker(); toDatePicker = new DateTimePicker(); providerComboBox = new ComboBox(); runButton = new Button(); exportButton = new Button(); printButton = new Button(); appointmentsPanel = new Panel(); appointmentsTitleLabel = new Label(); appointmentsGrid = new DataGridView(); billingPanel = new Panel(); billingTitleLabel = new Label(); billingGrid = new DataGridView();
            headerPanel.SuspendLayout(); navigationPanel.SuspendLayout(); filterPanel.SuspendLayout(); appointmentsPanel.SuspendLayout(); ((System.ComponentModel.ISupportInitialize)appointmentsGrid).BeginInit(); billingPanel.SuspendLayout(); ((System.ComponentModel.ISupportInitialize)billingGrid).BeginInit(); SuspendLayout();
            headerPanel.BackColor = Color.FromArgb(35, 83, 125); headerPanel.Dock = DockStyle.Top; headerPanel.Height = 35; headerPanel.Controls.Add(titleLabel); headerPanel.Controls.Add(roleLabel);
            titleLabel.AutoSize = true; titleLabel.Font = new Font("Segoe UI", 9F, FontStyle.Bold); titleLabel.ForeColor = Color.White; titleLabel.Location = new Point(12, 9); titleLabel.Text = "Reports Viewer"; roleLabel.AutoSize = false; roleLabel.Font = new Font("Segoe UI", 9F, FontStyle.Bold); roleLabel.ForeColor = Color.White; roleLabel.Location = new Point(600, 7); roleLabel.Size = new Size(340, 20); roleLabel.TextAlign = ContentAlignment.MiddleRight; roleLabel.Text = "Role: Administrator";
            navigationPanel.BackColor = Color.White; navigationPanel.Dock = DockStyle.Top; navigationPanel.Height = 46; navigationPanel.Controls.Add(dashboardButton); navigationPanel.Controls.Add(patientsButton); navigationPanel.Controls.Add(appointmentsButton); navigationPanel.Controls.Add(visitsButton); navigationPanel.Controls.Add(billingButton); navigationPanel.Controls.Add(reportsButton);
            dashboardButton.FlatStyle = FlatStyle.Flat; dashboardButton.ForeColor = Color.FromArgb(0, 55, 105); dashboardButton.Location = new Point(12, 8); dashboardButton.Size = new Size(93, 30); dashboardButton.Text = "Dashboard"; patientsButton.FlatStyle = FlatStyle.Flat; patientsButton.ForeColor = Color.FromArgb(0, 55, 105); patientsButton.Location = new Point(111, 8); patientsButton.Size = new Size(75, 30); patientsButton.Text = "Patients"; appointmentsButton.FlatStyle = FlatStyle.Flat; appointmentsButton.ForeColor = Color.FromArgb(0, 55, 105); appointmentsButton.Location = new Point(192, 8); appointmentsButton.Size = new Size(111, 30); appointmentsButton.Text = "Appointments"; visitsButton.FlatStyle = FlatStyle.Flat; visitsButton.ForeColor = Color.FromArgb(0, 55, 105); visitsButton.Location = new Point(309, 8); visitsButton.Size = new Size(60, 30); visitsButton.Text = "Visits"; billingButton.FlatStyle = FlatStyle.Flat; billingButton.ForeColor = Color.FromArgb(0, 55, 105); billingButton.Location = new Point(375, 8); billingButton.Size = new Size(64, 30); billingButton.Text = "Billing"; reportsButton.BackColor = Color.FromArgb(35, 83, 125); reportsButton.FlatStyle = FlatStyle.Flat; reportsButton.ForeColor = Color.White; reportsButton.Location = new Point(445, 8); reportsButton.Size = new Size(75, 30); reportsButton.Text = "Reports"; reportsButton.UseVisualStyleBackColor = false;
            filterPanel.BackColor = Color.White; filterPanel.Dock = DockStyle.Top; filterPanel.Height = 48; filterPanel.Controls.Add(fromLabel); filterPanel.Controls.Add(fromDatePicker); filterPanel.Controls.Add(toLabel); filterPanel.Controls.Add(toDatePicker); filterPanel.Controls.Add(providerLabel); filterPanel.Controls.Add(providerComboBox); filterPanel.Controls.Add(runButton); filterPanel.Controls.Add(exportButton); filterPanel.Controls.Add(printButton);
            fromLabel.AutoSize = true; fromLabel.Location = new Point(12, 14); fromLabel.Text = "From"; fromDatePicker.Format = DateTimePickerFormat.Short; fromDatePicker.ShowCheckBox = true; fromDatePicker.Checked = false; fromDatePicker.Location = new Point(45, 9); fromDatePicker.Size = new Size(116, 23); toLabel.AutoSize = true; toLabel.Location = new Point(168, 14); toLabel.Text = "To"; toDatePicker.Format = DateTimePickerFormat.Short; toDatePicker.ShowCheckBox = true; toDatePicker.Checked = false; toDatePicker.Location = new Point(190, 9); toDatePicker.Size = new Size(116, 23); providerLabel.AutoSize = true; providerLabel.Location = new Point(303, 14); providerLabel.Text = "Provider"; providerComboBox.DropDownStyle = ComboBoxStyle.DropDownList; providerComboBox.Location = new Point(359, 9); providerComboBox.Size = new Size(70, 23); providerComboBox.Items.Add("All"); providerComboBox.SelectedIndex = 0;
            runButton.BackColor = Color.FromArgb(35, 83, 125); runButton.FlatStyle = FlatStyle.Flat; runButton.ForeColor = Color.White; runButton.Location = new Point(432, 8); runButton.Size = new Size(52, 30); runButton.Text = "Run"; runButton.UseVisualStyleBackColor = false; exportButton.FlatStyle = FlatStyle.Flat; exportButton.ForeColor = Color.FromArgb(0, 55, 105); exportButton.Location = new Point(490, 8); exportButton.Size = new Size(94, 30); exportButton.Text = "Export CSV"; printButton.FlatStyle = FlatStyle.Flat; printButton.ForeColor = Color.FromArgb(0, 55, 105); printButton.Location = new Point(590, 8); printButton.Size = new Size(57, 30); printButton.Text = "Print";
            appointmentsPanel.BackColor = Color.White; appointmentsPanel.BorderStyle = BorderStyle.FixedSingle; appointmentsPanel.Location = new Point(12, 141); appointmentsPanel.Size = new Size(461, 445); appointmentsPanel.Controls.Add(appointmentsTitleLabel); appointmentsPanel.Controls.Add(appointmentsGrid); appointmentsTitleLabel.AutoSize = true; appointmentsTitleLabel.Font = new Font("Segoe UI", 9F, FontStyle.Bold); appointmentsTitleLabel.ForeColor = Color.FromArgb(0, 55, 105); appointmentsTitleLabel.Location = new Point(10, 12); appointmentsTitleLabel.Text = "Appointments by provider and status";
            appointmentsGrid.AllowUserToAddRows = false; appointmentsGrid.AllowUserToDeleteRows = false; appointmentsGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill; appointmentsGrid.BackgroundColor = Color.White; appointmentsGrid.BorderStyle = BorderStyle.None; appointmentsGrid.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(218, 227, 237); appointmentsGrid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold); appointmentsGrid.EnableHeadersVisualStyles = false; appointmentsGrid.Location = new Point(10, 35); appointmentsGrid.ReadOnly = true; appointmentsGrid.RowHeadersVisible = false; appointmentsGrid.Size = new Size(439, 85); appointmentsGrid.Columns.Add("Provider", "Provider"); appointmentsGrid.Columns.Add("Completed", "Completed"); appointmentsGrid.Columns.Add("Cancelled", "Cancelled"); appointmentsGrid.Columns.Add("NoShow", "No Show");
            billingPanel.BackColor = Color.White; billingPanel.BorderStyle = BorderStyle.FixedSingle; billingPanel.Location = new Point(485, 141); billingPanel.Size = new Size(461, 445); billingPanel.Controls.Add(billingTitleLabel); billingPanel.Controls.Add(billingGrid); billingTitleLabel.AutoSize = true; billingTitleLabel.Font = new Font("Segoe UI", 9F, FontStyle.Bold); billingTitleLabel.ForeColor = Color.FromArgb(0, 55, 105); billingTitleLabel.Location = new Point(10, 12); billingTitleLabel.Text = "Billing totals";
            billingGrid.AllowUserToAddRows = false; billingGrid.AllowUserToDeleteRows = false; billingGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill; billingGrid.BackgroundColor = Color.White; billingGrid.BorderStyle = BorderStyle.None; billingGrid.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(218, 227, 237); billingGrid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold); billingGrid.EnableHeadersVisualStyles = false; billingGrid.Location = new Point(10, 35); billingGrid.ReadOnly = true; billingGrid.RowHeadersVisible = false; billingGrid.Size = new Size(439, 56); billingGrid.Columns.Add("Billed", "Billed"); billingGrid.Columns.Add("Paid", "Paid"); billingGrid.Columns.Add("Outstanding", "Outstanding");
            AutoScaleDimensions = new SizeF(7F, 15F); AutoScaleMode = AutoScaleMode.Font; BackColor = Color.FromArgb(241, 243, 246); ClientSize = new Size(958, 600); MinimumSize = new Size(958, 600); Controls.Add(billingPanel); Controls.Add(appointmentsPanel); Controls.Add(filterPanel); Controls.Add(navigationPanel); Controls.Add(headerPanel); Font = new Font("Segoe UI", 9F); FormBorderStyle = FormBorderStyle.Sizable; MaximizeBox = true; Name = "adminReports"; StartPosition = FormStartPosition.CenterScreen; Text = "Reports Viewer";
            headerPanel.ResumeLayout(false); headerPanel.PerformLayout(); navigationPanel.ResumeLayout(false); filterPanel.ResumeLayout(false); filterPanel.PerformLayout(); appointmentsPanel.ResumeLayout(false); appointmentsPanel.PerformLayout(); ((System.ComponentModel.ISupportInitialize)appointmentsGrid).EndInit(); billingPanel.ResumeLayout(false); billingPanel.PerformLayout(); ((System.ComponentModel.ISupportInitialize)billingGrid).EndInit(); ResumeLayout(false);
        }

        #endregion
    }
}
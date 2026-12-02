namespace Clinic_Appoinment_And_Patient_Record_System.Admin
{
    partial class adminAppointment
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
        private Panel bookingPanel;
        private Label bookingTitleLabel;
        private Label patientLabel;
        private Label providerLabel;
        private Label typeLabel;
        private Label dateLabel;
        private Label reasonLabel;
        private Label cancelReasonLabel;
        private ComboBox patientComboBox;
        private ComboBox providerComboBox;
        private ComboBox typeComboBox;
        private DateTimePicker appointmentDatePicker;
        private TextBox reasonTextBox;
        private TextBox cancelReasonTextBox;
        private Button bookButton;
        private Button rescheduleButton;
        private Button cancelAppointmentButton;
        private Panel slotsPanel;
        private Label slotsTitleLabel;
        private Button slot0900Button;
        private Button slot0930Button;
        private Button slot1000Button;
        private Button slot1030Button;
        private Button slot1100Button;
        private Button slot1130Button;
        private Label slotsNoteLabel;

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
            headerPanel = new Panel(); titleLabel = new Label(); roleLabel = new Label(); navigationPanel = new Panel();
            dashboardButton = new Button(); patientsButton = new Button(); appointmentsButton = new Button(); visitsButton = new Button(); billingButton = new Button(); reportsButton = new Button();
            bookingPanel = new Panel(); bookingTitleLabel = new Label(); patientLabel = new Label(); providerLabel = new Label(); typeLabel = new Label(); dateLabel = new Label(); reasonLabel = new Label(); cancelReasonLabel = new Label();
            patientComboBox = new ComboBox(); providerComboBox = new ComboBox(); typeComboBox = new ComboBox(); appointmentDatePicker = new DateTimePicker(); reasonTextBox = new TextBox(); cancelReasonTextBox = new TextBox(); bookButton = new Button(); rescheduleButton = new Button(); cancelAppointmentButton = new Button();
            slotsPanel = new Panel(); slotsTitleLabel = new Label(); slot0900Button = new Button(); slot0930Button = new Button(); slot1000Button = new Button(); slot1030Button = new Button(); slot1100Button = new Button(); slot1130Button = new Button(); slotsNoteLabel = new Label();
            headerPanel.SuspendLayout(); navigationPanel.SuspendLayout(); bookingPanel.SuspendLayout(); slotsPanel.SuspendLayout(); SuspendLayout();
            headerPanel.BackColor = Color.FromArgb(35, 83, 125); headerPanel.Dock = DockStyle.Top; headerPanel.Height = 35; headerPanel.Controls.Add(titleLabel); headerPanel.Controls.Add(roleLabel);
            titleLabel.AutoSize = true; titleLabel.Font = new Font("Segoe UI", 9F, FontStyle.Bold); titleLabel.ForeColor = Color.White; titleLabel.Location = new Point(12, 9); titleLabel.Text = "Appointment Booking";
            roleLabel.AutoSize = false; roleLabel.Font = new Font("Segoe UI", 9F, FontStyle.Bold); roleLabel.ForeColor = Color.White; roleLabel.Location = new Point(600, 7); roleLabel.Size = new Size(340, 20); roleLabel.TextAlign = ContentAlignment.MiddleRight; roleLabel.Text = "Role: Administrator";
            navigationPanel.BackColor = Color.White; navigationPanel.Dock = DockStyle.Top; navigationPanel.Height = 46; navigationPanel.Controls.Add(dashboardButton); navigationPanel.Controls.Add(patientsButton); navigationPanel.Controls.Add(appointmentsButton); navigationPanel.Controls.Add(visitsButton); navigationPanel.Controls.Add(billingButton); navigationPanel.Controls.Add(reportsButton);
            dashboardButton.FlatStyle = FlatStyle.Flat; dashboardButton.ForeColor = Color.FromArgb(0, 55, 105); dashboardButton.Location = new Point(12, 8); dashboardButton.Size = new Size(93, 30); dashboardButton.Text = "Dashboard"; dashboardButton.UseVisualStyleBackColor = true;
            patientsButton.FlatStyle = FlatStyle.Flat; patientsButton.ForeColor = Color.FromArgb(0, 55, 105); patientsButton.Location = new Point(111, 8); patientsButton.Size = new Size(75, 30); patientsButton.Text = "Patients"; patientsButton.UseVisualStyleBackColor = true;
            appointmentsButton.FlatStyle = FlatStyle.Flat; appointmentsButton.ForeColor = Color.White; appointmentsButton.Location = new Point(192, 8); appointmentsButton.Size = new Size(111, 30); appointmentsButton.Text = "Appointments"; appointmentsButton.BackColor = Color.FromArgb(35, 83, 125); appointmentsButton.UseVisualStyleBackColor = false;
            visitsButton.FlatStyle = FlatStyle.Flat; visitsButton.ForeColor = Color.FromArgb(0, 55, 105); visitsButton.Location = new Point(309, 8); visitsButton.Size = new Size(60, 30); visitsButton.Text = "Visits"; visitsButton.UseVisualStyleBackColor = true;
            billingButton.FlatStyle = FlatStyle.Flat; billingButton.ForeColor = Color.FromArgb(0, 55, 105); billingButton.Location = new Point(375, 8); billingButton.Size = new Size(64, 30); billingButton.Text = "Billing"; billingButton.UseVisualStyleBackColor = true;
            reportsButton.FlatStyle = FlatStyle.Flat; reportsButton.ForeColor = Color.FromArgb(0, 55, 105); reportsButton.Location = new Point(445, 8); reportsButton.Size = new Size(75, 30); reportsButton.Text = "Reports"; reportsButton.UseVisualStyleBackColor = true;
            bookingPanel.BackColor = Color.White; bookingPanel.BorderStyle = BorderStyle.FixedSingle; bookingPanel.Location = new Point(12, 94); bookingPanel.Size = new Size(461, 494); bookingPanel.Controls.Add(bookingTitleLabel); bookingPanel.Controls.Add(patientLabel); bookingPanel.Controls.Add(providerLabel); bookingPanel.Controls.Add(typeLabel); bookingPanel.Controls.Add(dateLabel); bookingPanel.Controls.Add(reasonLabel); bookingPanel.Controls.Add(cancelReasonLabel); bookingPanel.Controls.Add(patientComboBox); bookingPanel.Controls.Add(providerComboBox); bookingPanel.Controls.Add(typeComboBox); bookingPanel.Controls.Add(appointmentDatePicker); bookingPanel.Controls.Add(reasonTextBox); bookingPanel.Controls.Add(cancelReasonTextBox); bookingPanel.Controls.Add(bookButton); bookingPanel.Controls.Add(rescheduleButton); bookingPanel.Controls.Add(cancelAppointmentButton);
            bookingTitleLabel.AutoSize = true; bookingTitleLabel.Font = new Font("Segoe UI", 9F, FontStyle.Bold); bookingTitleLabel.ForeColor = Color.FromArgb(0, 55, 105); bookingTitleLabel.Location = new Point(10, 12); bookingTitleLabel.Text = "Booking details";
            patientLabel.AutoSize = true; patientLabel.ForeColor = Color.FromArgb(0, 55, 105); patientLabel.Location = new Point(10, 43); patientLabel.Text = "Patient"; providerLabel.AutoSize = true; providerLabel.ForeColor = Color.FromArgb(0, 55, 105); providerLabel.Location = new Point(10, 75); providerLabel.Text = "Provider"; typeLabel.AutoSize = true; typeLabel.ForeColor = Color.FromArgb(0, 55, 105); typeLabel.Location = new Point(10, 107); typeLabel.Text = "Type"; dateLabel.AutoSize = true; dateLabel.ForeColor = Color.FromArgb(0, 55, 105); dateLabel.Location = new Point(10, 139); dateLabel.Text = "Date"; reasonLabel.AutoSize = true; reasonLabel.ForeColor = Color.FromArgb(0, 55, 105); reasonLabel.Location = new Point(10, 181); reasonLabel.Text = "Reason"; cancelReasonLabel.AutoSize = true; cancelReasonLabel.ForeColor = Color.FromArgb(0, 55, 105); cancelReasonLabel.Location = new Point(10, 245); cancelReasonLabel.Text = "Cancel reason";
            patientComboBox.DropDownStyle = ComboBoxStyle.DropDownList; patientComboBox.Location = new Point(120, 35); patientComboBox.Size = new Size(329, 23); providerComboBox.DropDownStyle = ComboBoxStyle.DropDownList; providerComboBox.Location = new Point(120, 67); providerComboBox.Size = new Size(329, 23); typeComboBox.DropDownStyle = ComboBoxStyle.DropDownList; typeComboBox.Location = new Point(120, 99); typeComboBox.Size = new Size(329, 23);
            appointmentDatePicker.Location = new Point(120, 131); appointmentDatePicker.Size = new Size(329, 23); appointmentDatePicker.Format = DateTimePickerFormat.Short; appointmentDatePicker.ShowCheckBox = true; appointmentDatePicker.Checked = false;
            reasonTextBox.Location = new Point(120, 173); reasonTextBox.Multiline = true; reasonTextBox.Size = new Size(329, 58); cancelReasonTextBox.Location = new Point(120, 237); cancelReasonTextBox.Size = new Size(329, 23);
            bookButton.BackColor = Color.FromArgb(35, 83, 125); bookButton.FlatStyle = FlatStyle.Flat; bookButton.ForeColor = Color.White; bookButton.Location = new Point(10, 271); bookButton.Size = new Size(59, 30); bookButton.Text = "Book"; bookButton.UseVisualStyleBackColor = false; rescheduleButton.FlatStyle = FlatStyle.Flat; rescheduleButton.ForeColor = Color.FromArgb(0, 55, 105); rescheduleButton.Location = new Point(77, 271); rescheduleButton.Size = new Size(95, 30); rescheduleButton.Text = "Reschedule"; rescheduleButton.UseVisualStyleBackColor = true; cancelAppointmentButton.FlatStyle = FlatStyle.Flat; cancelAppointmentButton.ForeColor = Color.FromArgb(0, 55, 105); cancelAppointmentButton.Location = new Point(183, 271); cancelAppointmentButton.Size = new Size(146, 30); cancelAppointmentButton.Text = "Cancel appointment"; cancelAppointmentButton.UseVisualStyleBackColor = true;
            slotsPanel.BackColor = Color.White; slotsPanel.BorderStyle = BorderStyle.FixedSingle; slotsPanel.Location = new Point(485, 94); slotsPanel.Size = new Size(461, 494); slotsPanel.Controls.Add(slotsTitleLabel); slotsPanel.Controls.Add(slot0900Button); slotsPanel.Controls.Add(slot0930Button); slotsPanel.Controls.Add(slot1000Button); slotsPanel.Controls.Add(slot1030Button); slotsPanel.Controls.Add(slot1100Button); slotsPanel.Controls.Add(slot1130Button); slotsPanel.Controls.Add(slotsNoteLabel);
            slotsTitleLabel.AutoSize = true; slotsTitleLabel.Font = new Font("Segoe UI", 9F, FontStyle.Bold); slotsTitleLabel.ForeColor = Color.FromArgb(0, 55, 105); slotsTitleLabel.Location = new Point(10, 12); slotsTitleLabel.Text = "Available time slots";
            slot0900Button.FlatStyle = FlatStyle.Flat; slot0900Button.ForeColor = Color.FromArgb(0, 55, 105); slot0900Button.Location = new Point(10, 35); slot0900Button.Size = new Size(141, 30); slot0900Button.Text = "09:00"; slot0900Button.UseVisualStyleBackColor = true; slot0930Button.FlatStyle = FlatStyle.Flat; slot0930Button.ForeColor = Color.FromArgb(0, 55, 105); slot0930Button.Location = new Point(159, 35); slot0930Button.Size = new Size(141, 30); slot0930Button.Text = "09:30"; slot0930Button.UseVisualStyleBackColor = true; slot1000Button.FlatStyle = FlatStyle.Flat; slot1000Button.ForeColor = Color.FromArgb(0, 55, 105); slot1000Button.Location = new Point(308, 35); slot1000Button.Size = new Size(141, 30); slot1000Button.Text = "10:00"; slot1000Button.UseVisualStyleBackColor = true;
            slot1030Button.FlatStyle = FlatStyle.Flat; slot1030Button.ForeColor = Color.FromArgb(0, 55, 105); slot1030Button.Location = new Point(10, 73); slot1030Button.Size = new Size(141, 30); slot1030Button.Text = "10:30"; slot1030Button.UseVisualStyleBackColor = true; slot1100Button.FlatStyle = FlatStyle.Flat; slot1100Button.ForeColor = Color.FromArgb(0, 55, 105); slot1100Button.Location = new Point(159, 73); slot1100Button.Size = new Size(141, 30); slot1100Button.Text = "11:00"; slot1100Button.UseVisualStyleBackColor = true; slot1130Button.FlatStyle = FlatStyle.Flat; slot1130Button.ForeColor = Color.FromArgb(0, 55, 105); slot1130Button.Location = new Point(308, 73); slot1130Button.Size = new Size(141, 30); slot1130Button.Text = "11:30"; slot1130Button.UseVisualStyleBackColor = true;
            slotsNoteLabel.AutoSize = true; slotsNoteLabel.ForeColor = Color.FromArgb(0, 55, 105); slotsNoteLabel.Location = new Point(10, 121); slotsNoteLabel.Text = "Availability will be loaded from the backend.";
            AutoScaleDimensions = new SizeF(7F, 15F); AutoScaleMode = AutoScaleMode.Font; BackColor = Color.FromArgb(241, 243, 246); ClientSize = new Size(958, 600); MinimumSize = new Size(958, 600); Controls.Add(slotsPanel); Controls.Add(bookingPanel); Controls.Add(navigationPanel); Controls.Add(headerPanel); Font = new Font("Segoe UI", 9F); FormBorderStyle = FormBorderStyle.Sizable; MaximizeBox = true; Name = "adminAppointment"; StartPosition = FormStartPosition.CenterScreen; Text = "Appointment Booking";
            headerPanel.ResumeLayout(false); headerPanel.PerformLayout(); navigationPanel.ResumeLayout(false); bookingPanel.ResumeLayout(false); bookingPanel.PerformLayout(); slotsPanel.ResumeLayout(false); slotsPanel.PerformLayout(); ResumeLayout(false);
        }

        private static void ConfigureLabel(Label label, string text, int x, int y, bool bold) { label.AutoSize = true; label.Font = new Font("Segoe UI", 9F, bold ? FontStyle.Bold : FontStyle.Regular); label.ForeColor = Color.FromArgb(0, 55, 105); label.Location = new Point(x, y); label.Text = text; }
        private static void ConfigureNavigationButton(Button button, string text, int x, int width) { button.FlatStyle = FlatStyle.Flat; button.ForeColor = Color.FromArgb(0, 55, 105); button.Location = new Point(x, 8); button.Size = new Size(width, 30); button.Text = text; button.UseVisualStyleBackColor = true; }
        private static void ConfigureComboBox(ComboBox comboBox, int x, int y) { comboBox.DropDownStyle = ComboBoxStyle.DropDownList; comboBox.Location = new Point(x, y); comboBox.Size = new Size(329, 23); }
        private static void ConfigureActionButton(Button button, string text, int x, int y, int width, bool primary) { button.BackColor = primary ? Color.FromArgb(35, 83, 125) : Color.White; button.FlatStyle = FlatStyle.Flat; button.ForeColor = primary ? Color.White : Color.FromArgb(0, 55, 105); button.Location = new Point(x, y); button.Size = new Size(width, 30); button.Text = text; button.UseVisualStyleBackColor = !primary; }
        private static void ConfigureSlotButton(Button button, string text, int x, int y) { button.FlatStyle = FlatStyle.Flat; button.ForeColor = Color.FromArgb(0, 55, 105); button.Location = new Point(x, y); button.Size = new Size(141, 30); button.Text = text; button.UseVisualStyleBackColor = true; }

        #endregion
    }
}
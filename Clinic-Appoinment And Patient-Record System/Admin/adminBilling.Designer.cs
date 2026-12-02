namespace Clinic_Appoinment_And_Patient_Record_System.Admin
{
    partial class adminBilling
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
        private Panel invoicePanel;
        private Label invoiceTitleLabel;
        private DataGridView chargesGrid;
        private Label statusLabel;
        private Panel paymentPanel;
        private Label paymentTitleLabel;
        private Label amountLabel;
        private Label dateLabel;
        private Label methodLabel;
        private TextBox amountTextBox;
        private DateTimePicker paymentDatePicker;
        private ComboBox methodComboBox;
        private Button savePaymentButton;
        private Button printReceiptButton;
        private Label patientLabel;
        private Label visitLabel;
        private ComboBox patientComboBox;
        private ComboBox visitComboBox;
        private Button addChargeButton;
        private Button removeChargeButton;
        private Label subtotalLabel;
        private Label totalLabel;
        private Label paidLabel;
        private Label balanceLabel;
        private Label balanceValueLabel;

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
            headerPanel = new Panel(); titleLabel = new Label(); roleLabel = new Label(); navigationPanel = new Panel(); dashboardButton = new Button(); patientsButton = new Button(); appointmentsButton = new Button(); visitsButton = new Button(); billingButton = new Button(); reportsButton = new Button();
            invoicePanel = new Panel(); invoiceTitleLabel = new Label(); chargesGrid = new DataGridView(); statusLabel = new Label(); paymentPanel = new Panel(); paymentTitleLabel = new Label(); amountLabel = new Label(); dateLabel = new Label(); methodLabel = new Label(); amountTextBox = new TextBox(); paymentDatePicker = new DateTimePicker(); methodComboBox = new ComboBox(); savePaymentButton = new Button(); printReceiptButton = new Button(); patientLabel = new Label(); visitLabel = new Label(); patientComboBox = new ComboBox(); visitComboBox = new ComboBox(); addChargeButton = new Button(); removeChargeButton = new Button(); subtotalLabel = new Label(); totalLabel = new Label(); paidLabel = new Label(); balanceLabel = new Label(); balanceValueLabel = new Label();
            headerPanel.SuspendLayout(); navigationPanel.SuspendLayout(); invoicePanel.SuspendLayout(); ((System.ComponentModel.ISupportInitialize)chargesGrid).BeginInit(); paymentPanel.SuspendLayout(); SuspendLayout();
            headerPanel.BackColor = Color.FromArgb(35, 83, 125); headerPanel.Dock = DockStyle.Top; headerPanel.Height = 35; headerPanel.Controls.Add(titleLabel); headerPanel.Controls.Add(roleLabel);
            titleLabel.AutoSize = true; titleLabel.Font = new Font("Segoe UI", 9F, FontStyle.Bold); titleLabel.ForeColor = Color.White; titleLabel.Location = new Point(12, 9); titleLabel.Text = "Billing and Receipt";
            roleLabel.AutoSize = false; roleLabel.Font = new Font("Segoe UI", 9F, FontStyle.Bold); roleLabel.ForeColor = Color.White; roleLabel.Location = new Point(600, 7); roleLabel.Size = new Size(340, 20); roleLabel.TextAlign = ContentAlignment.MiddleRight; roleLabel.Text = "Role: Administrator";
            navigationPanel.BackColor = Color.White; navigationPanel.Dock = DockStyle.Top; navigationPanel.Height = 46; navigationPanel.Controls.Add(dashboardButton); navigationPanel.Controls.Add(patientsButton); navigationPanel.Controls.Add(appointmentsButton); navigationPanel.Controls.Add(visitsButton); navigationPanel.Controls.Add(billingButton); navigationPanel.Controls.Add(reportsButton);
            dashboardButton.FlatStyle = FlatStyle.Flat; dashboardButton.ForeColor = Color.FromArgb(0, 55, 105); dashboardButton.Location = new Point(12, 8); dashboardButton.Size = new Size(93, 30); dashboardButton.Text = "Dashboard"; dashboardButton.UseVisualStyleBackColor = true;
            patientsButton.FlatStyle = FlatStyle.Flat; patientsButton.ForeColor = Color.FromArgb(0, 55, 105); patientsButton.Location = new Point(111, 8); patientsButton.Size = new Size(75, 30); patientsButton.Text = "Patients"; patientsButton.UseVisualStyleBackColor = true;
            appointmentsButton.FlatStyle = FlatStyle.Flat; appointmentsButton.ForeColor = Color.FromArgb(0, 55, 105); appointmentsButton.Location = new Point(192, 8); appointmentsButton.Size = new Size(111, 30); appointmentsButton.Text = "Appointments"; appointmentsButton.UseVisualStyleBackColor = true;
            visitsButton.FlatStyle = FlatStyle.Flat; visitsButton.ForeColor = Color.FromArgb(0, 55, 105); visitsButton.Location = new Point(309, 8); visitsButton.Size = new Size(60, 30); visitsButton.Text = "Visits"; visitsButton.UseVisualStyleBackColor = true;
            billingButton.BackColor = Color.FromArgb(35, 83, 125); billingButton.FlatStyle = FlatStyle.Flat; billingButton.ForeColor = Color.White; billingButton.Location = new Point(375, 8); billingButton.Size = new Size(64, 30); billingButton.Text = "Billing"; billingButton.UseVisualStyleBackColor = false;
            reportsButton.FlatStyle = FlatStyle.Flat; reportsButton.ForeColor = Color.FromArgb(0, 55, 105); reportsButton.Location = new Point(445, 8); reportsButton.Size = new Size(75, 30); reportsButton.Text = "Reports"; reportsButton.UseVisualStyleBackColor = true;
            invoicePanel.BackColor = Color.White; invoicePanel.BorderStyle = BorderStyle.FixedSingle; invoicePanel.Location = new Point(12, 92); invoicePanel.Size = new Size(461, 494); invoicePanel.Controls.Add(invoiceTitleLabel); invoicePanel.Controls.Add(patientLabel); invoicePanel.Controls.Add(patientComboBox); invoicePanel.Controls.Add(visitLabel); invoicePanel.Controls.Add(visitComboBox); invoicePanel.Controls.Add(chargesGrid); invoicePanel.Controls.Add(addChargeButton); invoicePanel.Controls.Add(removeChargeButton); invoicePanel.Controls.Add(subtotalLabel); invoicePanel.Controls.Add(totalLabel); invoicePanel.Controls.Add(paidLabel); invoicePanel.Controls.Add(balanceLabel); invoicePanel.Controls.Add(balanceValueLabel); invoicePanel.Controls.Add(statusLabel);
            invoiceTitleLabel.AutoSize = true; invoiceTitleLabel.Font = new Font("Segoe UI", 9F, FontStyle.Bold); invoiceTitleLabel.ForeColor = Color.FromArgb(0, 55, 105); invoiceTitleLabel.Location = new Point(10, 10); invoiceTitleLabel.Text = "Invoice and charges";
            patientLabel.AutoSize = true; patientLabel.Location = new Point(10, 40); patientLabel.Text = "Patient"; visitLabel.AutoSize = true; visitLabel.Location = new Point(10, 70); visitLabel.Text = "Visit";
            patientComboBox.DropDownStyle = ComboBoxStyle.DropDownList; patientComboBox.Location = new Point(70, 36); patientComboBox.Size = new Size(379, 23); visitComboBox.DropDownStyle = ComboBoxStyle.DropDownList; visitComboBox.Location = new Point(70, 66); visitComboBox.Size = new Size(379, 23);
            chargesGrid.AllowUserToAddRows = false; chargesGrid.AllowUserToDeleteRows = false; chargesGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill; chargesGrid.BackgroundColor = Color.White; chargesGrid.BorderStyle = BorderStyle.None; chargesGrid.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(218, 227, 237); chargesGrid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold); chargesGrid.EnableHeadersVisualStyles = false; chargesGrid.Location = new Point(10, 100); chargesGrid.RowHeadersVisible = false; chargesGrid.Size = new Size(439, 150); chargesGrid.Columns.Add("Description", "Description"); chargesGrid.Columns.Add("Quantity", "Qty"); chargesGrid.Columns.Add("UnitPrice", "Unit price"); chargesGrid.Columns.Add("LineTotal", "Total"); chargesGrid.Columns["LineTotal"].ReadOnly = true;
            addChargeButton.FlatStyle = FlatStyle.Flat; addChargeButton.Location = new Point(10, 258); addChargeButton.Size = new Size(90, 28); addChargeButton.Text = "Add charge"; removeChargeButton.FlatStyle = FlatStyle.Flat; removeChargeButton.Location = new Point(106, 258); removeChargeButton.Size = new Size(105, 28); removeChargeButton.Text = "Remove charge";
            subtotalLabel.AutoSize = true; subtotalLabel.Location = new Point(275, 300); subtotalLabel.Text = "Subtotal: 0.00"; totalLabel.AutoSize = true; totalLabel.Font = new Font("Segoe UI", 9F, FontStyle.Bold); totalLabel.Location = new Point(275, 324); totalLabel.Text = "Total: 0.00"; paidLabel.AutoSize = true; paidLabel.Location = new Point(275, 348); paidLabel.Text = "Paid: 0.00"; balanceLabel.AutoSize = true; balanceLabel.Font = new Font("Segoe UI", 9F, FontStyle.Bold); balanceLabel.Location = new Point(275, 372); balanceLabel.Text = "Balance:"; balanceValueLabel.AutoSize = true; balanceValueLabel.Font = new Font("Segoe UI", 9F, FontStyle.Bold); balanceValueLabel.Location = new Point(350, 372); balanceValueLabel.Text = "0.00";
            statusLabel.AutoSize = true; statusLabel.ForeColor = Color.FromArgb(0, 55, 105); statusLabel.Location = new Point(10, 420); statusLabel.Text = "Status: No invoice selected";
            paymentPanel.BackColor = Color.White; paymentPanel.BorderStyle = BorderStyle.FixedSingle; paymentPanel.Location = new Point(485, 92); paymentPanel.Size = new Size(461, 494); paymentPanel.Controls.Add(paymentTitleLabel); paymentPanel.Controls.Add(amountLabel); paymentPanel.Controls.Add(dateLabel); paymentPanel.Controls.Add(methodLabel); paymentPanel.Controls.Add(amountTextBox); paymentPanel.Controls.Add(paymentDatePicker); paymentPanel.Controls.Add(methodComboBox); paymentPanel.Controls.Add(savePaymentButton); paymentPanel.Controls.Add(printReceiptButton);
            paymentTitleLabel.AutoSize = true; paymentTitleLabel.Font = new Font("Segoe UI", 9F, FontStyle.Bold); paymentTitleLabel.ForeColor = Color.FromArgb(0, 55, 105); paymentTitleLabel.Location = new Point(10, 12); paymentTitleLabel.Text = "Record payment";
            amountLabel.AutoSize = true; amountLabel.Location = new Point(10, 55); amountLabel.Text = "Amount"; dateLabel.AutoSize = true; dateLabel.Location = new Point(10, 87); dateLabel.Text = "Date"; methodLabel.AutoSize = true; methodLabel.Location = new Point(10, 119); methodLabel.Text = "Method";
            amountTextBox.Location = new Point(120, 45); amountTextBox.Size = new Size(329, 23); paymentDatePicker.Location = new Point(120, 77); paymentDatePicker.Size = new Size(329, 23); paymentDatePicker.Format = DateTimePickerFormat.Short; paymentDatePicker.ShowCheckBox = true; paymentDatePicker.Checked = false; methodComboBox.DropDownStyle = ComboBoxStyle.DropDownList; methodComboBox.Location = new Point(120, 109); methodComboBox.Size = new Size(329, 23); methodComboBox.Items.AddRange(new object[] { "Cash", "Card", "Insurance", "Other" });
            savePaymentButton.BackColor = Color.FromArgb(35, 83, 125); savePaymentButton.FlatStyle = FlatStyle.Flat; savePaymentButton.ForeColor = Color.White; savePaymentButton.Location = new Point(10, 151); savePaymentButton.Size = new Size(110, 30); savePaymentButton.Text = "Save payment"; savePaymentButton.UseVisualStyleBackColor = false; printReceiptButton.FlatStyle = FlatStyle.Flat; printReceiptButton.Location = new Point(128, 151); printReceiptButton.Size = new Size(100, 30); printReceiptButton.Text = "Print receipt";
            AutoScaleDimensions = new SizeF(7F, 15F); AutoScaleMode = AutoScaleMode.Font; BackColor = Color.FromArgb(241, 243, 246); ClientSize = new Size(958, 600); MinimumSize = new Size(958, 600); Controls.Add(paymentPanel); Controls.Add(invoicePanel); Controls.Add(navigationPanel); Controls.Add(headerPanel); Font = new Font("Segoe UI", 9F); FormBorderStyle = FormBorderStyle.Sizable; MaximizeBox = true; Name = "adminBilling"; StartPosition = FormStartPosition.CenterScreen; Text = "Billing and Receipt";
            headerPanel.ResumeLayout(false); headerPanel.PerformLayout(); navigationPanel.ResumeLayout(false); invoicePanel.ResumeLayout(false); invoicePanel.PerformLayout(); ((System.ComponentModel.ISupportInitialize)chargesGrid).EndInit(); paymentPanel.ResumeLayout(false); paymentPanel.PerformLayout(); ResumeLayout(false);
        }

        #endregion
    }
}
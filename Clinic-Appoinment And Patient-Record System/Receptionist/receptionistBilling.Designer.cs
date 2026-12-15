namespace Clinic_Appoinment_And_Patient_Record_System.Receptionist
{
    partial class receptionistBilling
    {
        private System.ComponentModel.IContainer components = null;
        private Panel sidebarPanel;
        private Panel mainPanel;
        private Panel headerPanel;
        private Panel contentPanel;
        private Label userLabel;
        private Button logoutButton;
        private Label titleLabel;
        private Label dateLabel;
        private Panel invoicesPanel;
        private Label invoicesTitleLabel;
        private Label statusFilterLabel;
        private ComboBox statusFilterComboBox;
        private Label patientFilterLabel;
        private TextBox patientFilterTextBox;
        private DataGridView invoicesGrid;
        private DataGridViewTextBoxColumn invoiceNumberColumn;
        private DataGridViewTextBoxColumn invoiceDateColumn;
        private DataGridViewTextBoxColumn invoicePatientColumn;
        private DataGridViewTextBoxColumn invoiceDescriptionColumn;
        private DataGridViewTextBoxColumn invoiceAmountColumn;
        private DataGridViewTextBoxColumn invoicePaidColumn;
        private DataGridViewTextBoxColumn invoiceBalanceColumn;
        private DataGridViewTextBoxColumn invoiceStatusColumn;
        private Label invoiceTotalsLabel;
        private Panel newInvoicePanel;
        private Label newInvoiceTitleLabel;
        private Label invoicePatientLabel;
        private ComboBox invoicePatientComboBox;
        private Label chargeLabel;
        private ComboBox chargeComboBox;
        private Label descriptionLabel;
        private TextBox descriptionTextBox;
        private Label amountLabel;
        private TextBox amountTextBox;
        private Button createInvoiceButton;
        private Panel recordPaymentPanel;
        private Label recordPaymentTitleLabel;
        private Label selectedInvoiceSummaryLabel;
        private Label paymentAmountLabel;
        private TextBox paymentAmountTextBox;
        private Label paymentMethodLabel;
        private ComboBox paymentMethodComboBox;
        private Button recordPaymentButton;
        private Button receiptButton;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            sidebarPanel = new Panel();
            navigationPanel = new FlowLayoutPanel();
            dashboardButton = new Button();
            patientsButton = new Button();
            appointmentsButton = new Button();
            billingButton = new Button();
            clinicNameLabel = new Label();
            userLabel = new Label();
            logoutButton = new Button();
            mainPanel = new Panel();
            contentPanel = new Panel();
            invoicesPanel = new Panel();
            invoicesTitleLabel = new Label();
            statusFilterLabel = new Label();
            statusFilterComboBox = new ComboBox();
            patientFilterLabel = new Label();
            patientFilterTextBox = new TextBox();
            invoicesGrid = new DataGridView();
            invoiceNumberColumn = new DataGridViewTextBoxColumn();
            invoiceDateColumn = new DataGridViewTextBoxColumn();
            invoicePatientColumn = new DataGridViewTextBoxColumn();
            invoiceDescriptionColumn = new DataGridViewTextBoxColumn();
            invoiceAmountColumn = new DataGridViewTextBoxColumn();
            invoicePaidColumn = new DataGridViewTextBoxColumn();
            invoiceBalanceColumn = new DataGridViewTextBoxColumn();
            invoiceStatusColumn = new DataGridViewTextBoxColumn();
            invoiceTotalsLabel = new Label();
            newInvoicePanel = new Panel();
            newInvoiceTitleLabel = new Label();
            invoicePatientLabel = new Label();
            invoicePatientComboBox = new ComboBox();
            chargeLabel = new Label();
            chargeComboBox = new ComboBox();
            descriptionLabel = new Label();
            descriptionTextBox = new TextBox();
            amountLabel = new Label();
            amountTextBox = new TextBox();
            createInvoiceButton = new Button();
            recordPaymentPanel = new Panel();
            recordPaymentTitleLabel = new Label();
            selectedInvoiceSummaryLabel = new Label();
            paymentAmountLabel = new Label();
            paymentAmountTextBox = new TextBox();
            paymentMethodLabel = new Label();
            paymentMethodComboBox = new ComboBox();
            recordPaymentButton = new Button();
            receiptButton = new Button();
            headerPanel = new Panel();
            titleLabel = new Label();
            dateLabel = new Label();
            sidebarPanel.SuspendLayout();
            navigationPanel.SuspendLayout();
            mainPanel.SuspendLayout();
            contentPanel.SuspendLayout();
            invoicesPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)invoicesGrid).BeginInit();
            newInvoicePanel.SuspendLayout();
            recordPaymentPanel.SuspendLayout();
            headerPanel.SuspendLayout();
            SuspendLayout();
            // 
            // sidebarPanel
            // 
            sidebarPanel.BackColor = Color.FromArgb(25, 63, 96);
            sidebarPanel.Controls.Add(navigationPanel);
            sidebarPanel.Controls.Add(clinicNameLabel);
            sidebarPanel.Controls.Add(userLabel);
            sidebarPanel.Controls.Add(logoutButton);
            sidebarPanel.Dock = DockStyle.Left;
            sidebarPanel.Location = new Point(0, 0);
            sidebarPanel.Name = "sidebarPanel";
            sidebarPanel.Size = new Size(216, 731);
            sidebarPanel.TabIndex = 1;
            // 
            // navigationPanel
            // 
            navigationPanel.Controls.Add(dashboardButton);
            navigationPanel.Controls.Add(patientsButton);
            navigationPanel.Controls.Add(appointmentsButton);
            navigationPanel.Controls.Add(billingButton);
            navigationPanel.FlowDirection = FlowDirection.TopDown;
            navigationPanel.Location = new Point(0, 81);
            navigationPanel.Name = "navigationPanel";
            navigationPanel.Size = new Size(216, 342);
            navigationPanel.TabIndex = 11;
            navigationPanel.WrapContents = false;
            // 
            // dashboardButton
            // 
            dashboardButton.BackColor = Color.FromArgb(25, 63, 96);
            dashboardButton.FlatAppearance.BorderSize = 0;
            dashboardButton.FlatStyle = FlatStyle.Flat;
            dashboardButton.Font = new Font("Segoe UI", 10F);
            dashboardButton.ForeColor = Color.White;
            dashboardButton.Location = new Point(0, 3);
            dashboardButton.Margin = new Padding(0, 3, 0, 3);
            dashboardButton.Name = "dashboardButton";
            dashboardButton.Padding = new Padding(21, 0, 0, 0);
            dashboardButton.Size = new Size(216, 48);
            dashboardButton.TabIndex = 5;
            dashboardButton.Text = "Dashboard";
            dashboardButton.TextAlign = ContentAlignment.MiddleLeft;
            dashboardButton.UseVisualStyleBackColor = false;
            // 
            // patientsButton
            // 
            patientsButton.BackColor = Color.FromArgb(25, 63, 96);
            patientsButton.FlatAppearance.BorderSize = 0;
            patientsButton.FlatStyle = FlatStyle.Flat;
            patientsButton.Font = new Font("Segoe UI", 10F);
            patientsButton.ForeColor = Color.White;
            patientsButton.Location = new Point(0, 57);
            patientsButton.Margin = new Padding(0, 3, 0, 3);
            patientsButton.Name = "patientsButton";
            patientsButton.Padding = new Padding(21, 0, 0, 0);
            patientsButton.Size = new Size(216, 48);
            patientsButton.TabIndex = 4;
            patientsButton.Text = "Patients";
            patientsButton.TextAlign = ContentAlignment.MiddleLeft;
            patientsButton.UseVisualStyleBackColor = false;
            // 
            // appointmentsButton
            // 
            appointmentsButton.BackColor = Color.FromArgb(25, 63, 96);
            appointmentsButton.FlatAppearance.BorderSize = 0;
            appointmentsButton.FlatStyle = FlatStyle.Flat;
            appointmentsButton.Font = new Font("Segoe UI", 10F);
            appointmentsButton.ForeColor = Color.White;
            appointmentsButton.Location = new Point(0, 113);
            appointmentsButton.Margin = new Padding(0, 3, 0, 3);
            appointmentsButton.Name = "appointmentsButton";
            appointmentsButton.Padding = new Padding(21, 0, 0, 0);
            appointmentsButton.Size = new Size(216, 48);
            appointmentsButton.TabIndex = 3;
            appointmentsButton.Text = "Appointments";
            appointmentsButton.TextAlign = ContentAlignment.MiddleLeft;
            appointmentsButton.UseVisualStyleBackColor = false;
            // 
            // billingButton
            // 
            billingButton.BackColor = Color.FromArgb(0, 145, 137);
            billingButton.FlatAppearance.BorderSize = 0;
            billingButton.FlatStyle = FlatStyle.Flat;
            billingButton.Font = new Font("Segoe UI", 10F);
            billingButton.ForeColor = Color.White;
            billingButton.Location = new Point(0, 167);
            billingButton.Margin = new Padding(0, 3, 0, 3);
            billingButton.Name = "billingButton";
            billingButton.Padding = new Padding(21, 0, 0, 0);
            billingButton.Size = new Size(216, 48);
            billingButton.TabIndex = 2;
            billingButton.Text = "Billing";
            billingButton.TextAlign = ContentAlignment.MiddleLeft;
            billingButton.UseVisualStyleBackColor = false;
            // 
            // clinicNameLabel
            // 
            clinicNameLabel.BackColor = Color.FromArgb(25, 63, 96);
            clinicNameLabel.Dock = DockStyle.Top;
            clinicNameLabel.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            clinicNameLabel.ForeColor = Color.White;
            clinicNameLabel.Location = new Point(0, 0);
            clinicNameLabel.Name = "clinicNameLabel";
            clinicNameLabel.Padding = new Padding(20, 18, 0, 0);
            clinicNameLabel.Size = new Size(216, 81);
            clinicNameLabel.TabIndex = 10;
            clinicNameLabel.Text = "Front Desk";
            // 
            // userLabel
            // 
            userLabel.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            userLabel.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            userLabel.ForeColor = Color.White;
            userLabel.Location = new Point(18, 634);
            userLabel.Name = "userLabel";
            userLabel.Size = new Size(156, 38);
            userLabel.TabIndex = 5;
            userLabel.Text = "Receptionist";
            // 
            // logoutButton
            // 
            logoutButton.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            logoutButton.BackColor = Color.FromArgb(47, 84, 121);
            logoutButton.FlatAppearance.BorderSize = 0;
            logoutButton.FlatStyle = FlatStyle.Flat;
            logoutButton.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            logoutButton.ForeColor = Color.White;
            logoutButton.Location = new Point(18, 681);
            logoutButton.Name = "logoutButton";
            logoutButton.Size = new Size(156, 32);
            logoutButton.TabIndex = 6;
            logoutButton.Text = "Log out";
            logoutButton.UseVisualStyleBackColor = false;
            // 
            // mainPanel
            // 
            mainPanel.BackColor = Color.FromArgb(240, 246, 249);
            mainPanel.Controls.Add(contentPanel);
            mainPanel.Controls.Add(headerPanel);
            mainPanel.Dock = DockStyle.Fill;
            mainPanel.Location = new Point(216, 0);
            mainPanel.Name = "mainPanel";
            mainPanel.Size = new Size(1092, 731);
            mainPanel.TabIndex = 0;
            // 
            // contentPanel
            // 
            contentPanel.BackColor = Color.FromArgb(240, 246, 249);
            contentPanel.Controls.Add(invoicesPanel);
            contentPanel.Controls.Add(newInvoicePanel);
            contentPanel.Controls.Add(recordPaymentPanel);
            contentPanel.Dock = DockStyle.Fill;
            contentPanel.Location = new Point(0, 63);
            contentPanel.Name = "contentPanel";
            contentPanel.Size = new Size(1092, 668);
            contentPanel.TabIndex = 0;
            // 
            // invoicesPanel
            // 
            invoicesPanel.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            invoicesPanel.BackColor = Color.White;
            invoicesPanel.BorderStyle = BorderStyle.FixedSingle;
            invoicesPanel.Controls.Add(invoicesTitleLabel);
            invoicesPanel.Controls.Add(statusFilterLabel);
            invoicesPanel.Controls.Add(statusFilterComboBox);
            invoicesPanel.Controls.Add(patientFilterLabel);
            invoicesPanel.Controls.Add(patientFilterTextBox);
            invoicesPanel.Controls.Add(invoicesGrid);
            invoicesPanel.Controls.Add(invoiceTotalsLabel);
            invoicesPanel.Location = new Point(18, 19);
            invoicesPanel.Name = "invoicesPanel";
            invoicesPanel.Size = new Size(636, 637);
            invoicesPanel.TabIndex = 0;
            // 
            // invoicesTitleLabel
            // 
            invoicesTitleLabel.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            invoicesTitleLabel.ForeColor = Color.FromArgb(43, 51, 58);
            invoicesTitleLabel.Location = new Point(14, 10);
            invoicesTitleLabel.Name = "invoicesTitleLabel";
            invoicesTitleLabel.Size = new Size(507, 27);
            invoicesTitleLabel.TabIndex = 0;
            invoicesTitleLabel.Text = "Invoices";
            invoicesTitleLabel.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // statusFilterLabel
            // 
            statusFilterLabel.ForeColor = Color.FromArgb(43, 51, 58);
            statusFilterLabel.Location = new Point(14, 42);
            statusFilterLabel.Name = "statusFilterLabel";
            statusFilterLabel.Size = new Size(54, 25);
            statusFilterLabel.TabIndex = 1;
            statusFilterLabel.Text = "Status:";
            statusFilterLabel.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // statusFilterComboBox
            // 
            statusFilterComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
            statusFilterComboBox.Location = new Point(70, 42);
            statusFilterComboBox.Name = "statusFilterComboBox";
            statusFilterComboBox.Size = new Size(126, 28);
            statusFilterComboBox.TabIndex = 2;
            // 
            // patientFilterLabel
            // 
            patientFilterLabel.ForeColor = Color.FromArgb(43, 51, 58);
            patientFilterLabel.Location = new Point(206, 42);
            patientFilterLabel.Name = "patientFilterLabel";
            patientFilterLabel.Size = new Size(65, 25);
            patientFilterLabel.TabIndex = 3;
            patientFilterLabel.Text = "Patient:";
            patientFilterLabel.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // patientFilterTextBox
            // 
            patientFilterTextBox.Location = new Point(277, 42);
            patientFilterTextBox.Name = "patientFilterTextBox";
            patientFilterTextBox.Size = new Size(259, 27);
            patientFilterTextBox.TabIndex = 4;
            // 
            // invoicesGrid
            // 
            invoicesGrid.AllowUserToAddRows = false;
            invoicesGrid.AllowUserToDeleteRows = false;
            invoicesGrid.AllowUserToResizeRows = false;
            invoicesGrid.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            invoicesGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            invoicesGrid.BackgroundColor = Color.White;
            invoicesGrid.BorderStyle = BorderStyle.None;
            invoicesGrid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            invoicesGrid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(239, 243, 246);
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            dataGridViewCellStyle1.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle1.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            invoicesGrid.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            invoicesGrid.ColumnHeadersHeight = 36;
            invoicesGrid.Columns.AddRange(new DataGridViewColumn[] { invoiceNumberColumn, invoiceDateColumn, invoicePatientColumn, invoiceDescriptionColumn, invoiceAmountColumn, invoicePaidColumn, invoiceBalanceColumn, invoiceStatusColumn });
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = SystemColors.Window;
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle2.ForeColor = SystemColors.ControlText;
            dataGridViewCellStyle2.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
            invoicesGrid.DefaultCellStyle = dataGridViewCellStyle2;
            invoicesGrid.EnableHeadersVisualStyles = false;
            invoicesGrid.Location = new Point(14, 74);
            invoicesGrid.MultiSelect = false;
            invoicesGrid.Name = "invoicesGrid";
            invoicesGrid.RowHeadersVisible = false;
            invoicesGrid.RowHeadersWidth = 51;
            invoicesGrid.RowTemplate.Height = 32;
            invoicesGrid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            invoicesGrid.Size = new Size(606, 486);
            invoicesGrid.TabIndex = 5;
            // 
            // invoiceNumberColumn
            // 
            invoiceNumberColumn.FillWeight = 60F;
            invoiceNumberColumn.HeaderText = "Invoice";
            invoiceNumberColumn.MinimumWidth = 6;
            invoiceNumberColumn.Name = "invoiceNumberColumn";
            // 
            // invoiceDateColumn
            // 
            invoiceDateColumn.FillWeight = 42F;
            invoiceDateColumn.HeaderText = "Date";
            invoiceDateColumn.MinimumWidth = 6;
            invoiceDateColumn.Name = "invoiceDateColumn";
            // 
            // invoicePatientColumn
            // 
            invoicePatientColumn.FillWeight = 80F;
            invoicePatientColumn.HeaderText = "Patient";
            invoicePatientColumn.MinimumWidth = 6;
            invoicePatientColumn.Name = "invoicePatientColumn";
            // 
            // invoiceDescriptionColumn
            // 
            invoiceDescriptionColumn.FillWeight = 108F;
            invoiceDescriptionColumn.HeaderText = "Description";
            invoiceDescriptionColumn.MinimumWidth = 6;
            invoiceDescriptionColumn.Name = "invoiceDescriptionColumn";
            // 
            // invoiceAmountColumn
            // 
            invoiceAmountColumn.FillWeight = 70F;
            invoiceAmountColumn.HeaderText = "Amount";
            invoiceAmountColumn.MinimumWidth = 6;
            invoiceAmountColumn.Name = "invoiceAmountColumn";
            // 
            // invoicePaidColumn
            // 
            invoicePaidColumn.FillWeight = 57F;
            invoicePaidColumn.HeaderText = "Paid";
            invoicePaidColumn.MinimumWidth = 6;
            invoicePaidColumn.Name = "invoicePaidColumn";
            // 
            // invoiceBalanceColumn
            // 
            invoiceBalanceColumn.FillWeight = 70F;
            invoiceBalanceColumn.HeaderText = "Balance";
            invoiceBalanceColumn.MinimumWidth = 6;
            invoiceBalanceColumn.Name = "invoiceBalanceColumn";
            // 
            // invoiceStatusColumn
            // 
            invoiceStatusColumn.FillWeight = 74F;
            invoiceStatusColumn.HeaderText = "Status";
            invoiceStatusColumn.MinimumWidth = 6;
            invoiceStatusColumn.Name = "invoiceStatusColumn";
            // 
            // invoiceTotalsLabel
            // 
            invoiceTotalsLabel.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            invoiceTotalsLabel.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            invoiceTotalsLabel.ForeColor = Color.FromArgb(43, 51, 58);
            invoiceTotalsLabel.Location = new Point(14, 597);
            invoiceTotalsLabel.Name = "invoiceTotalsLabel";
            invoiceTotalsLabel.Size = new Size(521, 23);
            invoiceTotalsLabel.TabIndex = 6;
            invoiceTotalsLabel.Text = "Total billed: ₱0.00    Collected: ₱0.00    Outstanding: ₱0.00";
            invoiceTotalsLabel.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // newInvoicePanel
            // 
            newInvoicePanel.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            newInvoicePanel.BackColor = Color.White;
            newInvoicePanel.BorderStyle = BorderStyle.FixedSingle;
            newInvoicePanel.Controls.Add(newInvoiceTitleLabel);
            newInvoicePanel.Controls.Add(invoicePatientLabel);
            newInvoicePanel.Controls.Add(invoicePatientComboBox);
            newInvoicePanel.Controls.Add(chargeLabel);
            newInvoicePanel.Controls.Add(chargeComboBox);
            newInvoicePanel.Controls.Add(descriptionLabel);
            newInvoicePanel.Controls.Add(descriptionTextBox);
            newInvoicePanel.Controls.Add(amountLabel);
            newInvoicePanel.Controls.Add(amountTextBox);
            newInvoicePanel.Controls.Add(createInvoiceButton);
            newInvoicePanel.Location = new Point(660, 19);
            newInvoicePanel.Name = "newInvoicePanel";
            newInvoicePanel.Size = new Size(420, 296);
            newInvoicePanel.TabIndex = 1;
            // 
            // newInvoiceTitleLabel
            // 
            newInvoiceTitleLabel.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            newInvoiceTitleLabel.ForeColor = Color.FromArgb(43, 51, 58);
            newInvoiceTitleLabel.Location = new Point(14, 10);
            newInvoiceTitleLabel.Name = "newInvoiceTitleLabel";
            newInvoiceTitleLabel.Size = new Size(329, 27);
            newInvoiceTitleLabel.TabIndex = 0;
            newInvoiceTitleLabel.Text = "New invoice / charge";
            newInvoiceTitleLabel.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // invoicePatientLabel
            // 
            invoicePatientLabel.ForeColor = Color.FromArgb(113, 122, 129);
            invoicePatientLabel.Location = new Point(14, 46);
            invoicePatientLabel.Name = "invoicePatientLabel";
            invoicePatientLabel.Size = new Size(96, 25);
            invoicePatientLabel.TabIndex = 1;
            invoicePatientLabel.Text = "Patient *";
            invoicePatientLabel.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // invoicePatientComboBox
            // 
            invoicePatientComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
            invoicePatientComboBox.Location = new Point(112, 46);
            invoicePatientComboBox.Name = "invoicePatientComboBox";
            invoicePatientComboBox.Size = new Size(217, 28);
            invoicePatientComboBox.TabIndex = 2;
            // 
            // chargeLabel
            // 
            chargeLabel.ForeColor = Color.FromArgb(113, 122, 129);
            chargeLabel.Location = new Point(14, 78);
            chargeLabel.Name = "chargeLabel";
            chargeLabel.Size = new Size(96, 25);
            chargeLabel.TabIndex = 3;
            chargeLabel.Text = "Charge *";
            chargeLabel.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // chargeComboBox
            // 
            chargeComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
            chargeComboBox.Location = new Point(112, 78);
            chargeComboBox.Name = "chargeComboBox";
            chargeComboBox.Size = new Size(217, 28);
            chargeComboBox.TabIndex = 4;
            // 
            // descriptionLabel
            // 
            descriptionLabel.ForeColor = Color.FromArgb(113, 122, 129);
            descriptionLabel.Location = new Point(14, 110);
            descriptionLabel.Name = "descriptionLabel";
            descriptionLabel.Size = new Size(96, 25);
            descriptionLabel.TabIndex = 5;
            descriptionLabel.Text = "Description";
            descriptionLabel.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // descriptionTextBox
            // 
            descriptionTextBox.Location = new Point(112, 110);
            descriptionTextBox.Name = "descriptionTextBox";
            descriptionTextBox.Size = new Size(217, 27);
            descriptionTextBox.TabIndex = 6;
            // 
            // amountLabel
            // 
            amountLabel.ForeColor = Color.FromArgb(113, 122, 129);
            amountLabel.Location = new Point(14, 143);
            amountLabel.Name = "amountLabel";
            amountLabel.Size = new Size(96, 25);
            amountLabel.TabIndex = 7;
            amountLabel.Text = "Amount *";
            amountLabel.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // amountTextBox
            // 
            amountTextBox.Location = new Point(112, 143);
            amountTextBox.Name = "amountTextBox";
            amountTextBox.Size = new Size(217, 27);
            amountTextBox.TabIndex = 8;
            // 
            // createInvoiceButton
            // 
            createInvoiceButton.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            createInvoiceButton.BackColor = Color.FromArgb(0, 145, 137);
            createInvoiceButton.FlatAppearance.BorderSize = 0;
            createInvoiceButton.FlatStyle = FlatStyle.Flat;
            createInvoiceButton.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            createInvoiceButton.ForeColor = Color.White;
            createInvoiceButton.Location = new Point(14, 248);
            createInvoiceButton.Name = "createInvoiceButton";
            createInvoiceButton.Size = new Size(123, 32);
            createInvoiceButton.TabIndex = 9;
            createInvoiceButton.Text = "Create Invoice";
            createInvoiceButton.UseVisualStyleBackColor = false;
            // 
            // recordPaymentPanel
            // 
            recordPaymentPanel.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Right;
            recordPaymentPanel.BackColor = Color.White;
            recordPaymentPanel.BorderStyle = BorderStyle.FixedSingle;
            recordPaymentPanel.Controls.Add(recordPaymentTitleLabel);
            recordPaymentPanel.Controls.Add(selectedInvoiceSummaryLabel);
            recordPaymentPanel.Controls.Add(paymentAmountLabel);
            recordPaymentPanel.Controls.Add(paymentAmountTextBox);
            recordPaymentPanel.Controls.Add(paymentMethodLabel);
            recordPaymentPanel.Controls.Add(paymentMethodComboBox);
            recordPaymentPanel.Controls.Add(recordPaymentButton);
            recordPaymentPanel.Controls.Add(receiptButton);
            recordPaymentPanel.Location = new Point(660, 329);
            recordPaymentPanel.Name = "recordPaymentPanel";
            recordPaymentPanel.Size = new Size(420, 297);
            recordPaymentPanel.TabIndex = 2;
            // 
            // recordPaymentTitleLabel
            // 
            recordPaymentTitleLabel.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            recordPaymentTitleLabel.ForeColor = Color.FromArgb(43, 51, 58);
            recordPaymentTitleLabel.Location = new Point(14, 10);
            recordPaymentTitleLabel.Name = "recordPaymentTitleLabel";
            recordPaymentTitleLabel.Size = new Size(329, 27);
            recordPaymentTitleLabel.TabIndex = 0;
            recordPaymentTitleLabel.Text = "Record payment";
            recordPaymentTitleLabel.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // selectedInvoiceSummaryLabel
            // 
            selectedInvoiceSummaryLabel.ForeColor = Color.FromArgb(67, 74, 80);
            selectedInvoiceSummaryLabel.Location = new Point(14, 40);
            selectedInvoiceSummaryLabel.Name = "selectedInvoiceSummaryLabel";
            selectedInvoiceSummaryLabel.Size = new Size(332, 82);
            selectedInvoiceSummaryLabel.TabIndex = 1;
            selectedInvoiceSummaryLabel.Text = "Select an invoice to record a payment.";
            // 
            // paymentAmountLabel
            // 
            paymentAmountLabel.ForeColor = Color.FromArgb(113, 122, 129);
            paymentAmountLabel.Location = new Point(14, 124);
            paymentAmountLabel.Name = "paymentAmountLabel";
            paymentAmountLabel.Size = new Size(96, 25);
            paymentAmountLabel.TabIndex = 2;
            paymentAmountLabel.Text = "Amount received *";
            paymentAmountLabel.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // paymentAmountTextBox
            // 
            paymentAmountTextBox.Location = new Point(112, 124);
            paymentAmountTextBox.Name = "paymentAmountTextBox";
            paymentAmountTextBox.Size = new Size(217, 27);
            paymentAmountTextBox.TabIndex = 3;
            // 
            // paymentMethodLabel
            // 
            paymentMethodLabel.ForeColor = Color.FromArgb(113, 122, 129);
            paymentMethodLabel.Location = new Point(14, 156);
            paymentMethodLabel.Name = "paymentMethodLabel";
            paymentMethodLabel.Size = new Size(96, 25);
            paymentMethodLabel.TabIndex = 4;
            paymentMethodLabel.Text = "Method *";
            paymentMethodLabel.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // paymentMethodComboBox
            // 
            paymentMethodComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
            paymentMethodComboBox.Location = new Point(112, 156);
            paymentMethodComboBox.Name = "paymentMethodComboBox";
            paymentMethodComboBox.Size = new Size(217, 28);
            paymentMethodComboBox.TabIndex = 5;
            // 
            // recordPaymentButton
            // 
            recordPaymentButton.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            recordPaymentButton.BackColor = Color.FromArgb(0, 145, 137);
            recordPaymentButton.FlatAppearance.BorderSize = 0;
            recordPaymentButton.FlatStyle = FlatStyle.Flat;
            recordPaymentButton.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            recordPaymentButton.ForeColor = Color.White;
            recordPaymentButton.Location = new Point(14, 248);
            recordPaymentButton.Name = "recordPaymentButton";
            recordPaymentButton.Size = new Size(123, 32);
            recordPaymentButton.TabIndex = 6;
            recordPaymentButton.Text = "Record Payment";
            recordPaymentButton.UseVisualStyleBackColor = false;
            // 
            // receiptButton
            // 
            receiptButton.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            receiptButton.FlatStyle = FlatStyle.Flat;
            receiptButton.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            receiptButton.Location = new Point(144, 248);
            receiptButton.BackColor = Color.White;
            receiptButton.FlatAppearance.BorderColor = Color.FromArgb(200, 210, 222);
            receiptButton.ForeColor = Color.FromArgb(0, 95, 90);
            receiptButton.UseVisualStyleBackColor = false;
            receiptButton.Name = "receiptButton";
            receiptButton.Size = new Size(130, 32);
            receiptButton.TabIndex = 7;
            receiptButton.Text = "Receipt / Print";
            // 
            // headerPanel
            // 
            headerPanel.BackColor = Color.White;
            headerPanel.Controls.Add(titleLabel);
            headerPanel.Controls.Add(dateLabel);
            headerPanel.Dock = DockStyle.Top;
            headerPanel.Location = new Point(0, 0);
            headerPanel.Name = "headerPanel";
            headerPanel.Size = new Size(1092, 63);
            headerPanel.TabIndex = 1;
            // 
            // titleLabel
            // 
            titleLabel.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            titleLabel.ForeColor = Color.FromArgb(35, 44, 52);
            titleLabel.Location = new Point(21, 0);
            titleLabel.Name = "titleLabel";
            titleLabel.Size = new Size(356, 63);
            titleLabel.TabIndex = 0;
            titleLabel.Text = "Billing & Payments";
            titleLabel.UseMnemonic = false;
            titleLabel.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // dateLabel
            // 
            dateLabel.Dock = DockStyle.Right;
            dateLabel.ForeColor = Color.Gray;
            dateLabel.Location = new Point(1040, 0);
            dateLabel.Name = "dateLabel";
            dateLabel.Size = new Size(260, 63);
            dateLabel.TabIndex = 1;
            dateLabel.TextAlign = ContentAlignment.MiddleRight;
            // 
            // receptionistBilling
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(240, 246, 249);
            ClientSize = new Size(1308, 731);
            Controls.Add(mainPanel);
            Controls.Add(sidebarPanel);
            Font = new Font("Segoe UI", 9F);
            MinimumSize = new Size(1158, 734);
            Name = "receptionistBilling";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Family Care Clinic | Billing & Payments";
            sidebarPanel.ResumeLayout(false);
            navigationPanel.ResumeLayout(false);
            mainPanel.ResumeLayout(false);
            contentPanel.ResumeLayout(false);
            invoicesPanel.ResumeLayout(false);
            invoicesPanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)invoicesGrid).EndInit();
            newInvoicePanel.ResumeLayout(false);
            newInvoicePanel.PerformLayout();
            recordPaymentPanel.ResumeLayout(false);
            recordPaymentPanel.PerformLayout();
            headerPanel.ResumeLayout(false);
            ResumeLayout(false);
        }

        private FlowLayoutPanel navigationPanel;
        private Button dashboardButton;
        private Button patientsButton;
        private Button appointmentsButton;
        private Button billingButton;
        private Label clinicNameLabel;
    }
}

namespace Clinic_Appoinment_And_Patient_Record_System.Receptionist
{
    partial class receptionistDashboard
    {
        private System.ComponentModel.IContainer components = null;
        private Panel sidebarPanel;
        private Panel mainPanel;
        private Panel headerPanel;
        private Panel contentPanel;
        private Button dashboardButton;
        private Button patientsButton;
        private Button appointmentsButton;
        private Button billingButton;
        private Label userLabel;
        private Button logoutButton;
        private Label titleLabel;
        private Label dateLabel;
        private Panel appointmentsCard;
        private Panel waitingCard;
        private Panel consultationCard;
        private Panel completedCard;
        private Panel appointmentsAccent;
        private Panel waitingAccent;
        private Panel consultationAccent;
        private Panel completedAccent;
        private Label appointmentsCaption;
        private Label waitingCaption;
        private Label consultationCaption;
        private Label completedCaption;
        private Label appointmentsValue;
        private Label waitingValue;
        private Label consultationValue;
        private Label completedValue;
        private Panel alertPanel;
        private Label alertLabel;
        private Panel schedulePanel;
        private Label scheduleTitleLabel;
        private DataGridView scheduleGrid;
        private Button checkInButton;
        private Button noShowButton;
        private Button refreshButton;
        private Panel queuePanel;
        private Label queueTitleLabel;
        private DataGridView providerQueueGrid;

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
            flowLayoutPanel1 = new FlowLayoutPanel();
            dashboardButton = new Button();
            patientsButton = new Button();
            appointmentsButton = new Button();
            billingButton = new Button();
            logoutButton = new Button();
            userLabel = new Label();
            clinicNameLabel = new Label();
            mainPanel = new Panel();
            contentPanel = new Panel();
            queuePanel = new Panel();
            providerQueueGrid = new DataGridView();
            dataGridViewTextBoxColumn6 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn7 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn8 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn9 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn10 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn11 = new DataGridViewTextBoxColumn();
            queueTitleLabel = new Label();
            schedulePanel = new Panel();
            refreshButton = new Button();
            noShowButton = new Button();
            checkInButton = new Button();
            scheduleGrid = new DataGridView();
            dataGridViewTextBoxColumn1 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn2 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn3 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn4 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn5 = new DataGridViewTextBoxColumn();
            scheduleTitleLabel = new Label();
            alertPanel = new Panel();
            alertLabel = new Label();
            completedCard = new Panel();
            completedValue = new Label();
            completedCaption = new Label();
            completedAccent = new Panel();
            consultationCard = new Panel();
            consultationValue = new Label();
            consultationCaption = new Label();
            consultationAccent = new Panel();
            waitingCard = new Panel();
            waitingValue = new Label();
            waitingCaption = new Label();
            waitingAccent = new Panel();
            appointmentsCard = new Panel();
            appointmentsValue = new Label();
            appointmentsCaption = new Label();
            appointmentsAccent = new Panel();
            headerPanel = new Panel();
            dateLabel = new Label();
            titleLabel = new Label();
            label1 = new Label();
            button1 = new Button();
            sidebarPanel.SuspendLayout();
            flowLayoutPanel1.SuspendLayout();
            mainPanel.SuspendLayout();
            contentPanel.SuspendLayout();
            queuePanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)providerQueueGrid).BeginInit();
            schedulePanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)scheduleGrid).BeginInit();
            alertPanel.SuspendLayout();
            completedCard.SuspendLayout();
            consultationCard.SuspendLayout();
            waitingCard.SuspendLayout();
            appointmentsCard.SuspendLayout();
            headerPanel.SuspendLayout();
            SuspendLayout();
            // 
            // sidebarPanel
            // 
            sidebarPanel.BackColor = Color.FromArgb(25, 63, 96);
            sidebarPanel.Controls.Add(label1);
            sidebarPanel.Controls.Add(button1);
            sidebarPanel.Controls.Add(flowLayoutPanel1);
            sidebarPanel.Controls.Add(logoutButton);
            sidebarPanel.Controls.Add(userLabel);
            sidebarPanel.Controls.Add(clinicNameLabel);
            sidebarPanel.Dock = DockStyle.Left;
            sidebarPanel.Location = new Point(0, 0);
            sidebarPanel.Name = "sidebarPanel";
            sidebarPanel.Size = new Size(216, 816);
            sidebarPanel.TabIndex = 1;
            // 
            // flowLayoutPanel1
            // 
            flowLayoutPanel1.Controls.Add(dashboardButton);
            flowLayoutPanel1.Controls.Add(patientsButton);
            flowLayoutPanel1.Controls.Add(appointmentsButton);
            flowLayoutPanel1.Controls.Add(billingButton);
            flowLayoutPanel1.FlowDirection = FlowDirection.TopDown;
            flowLayoutPanel1.Location = new Point(0, 81);
            flowLayoutPanel1.Name = "flowLayoutPanel1";
            flowLayoutPanel1.Size = new Size(216, 342);
            flowLayoutPanel1.TabIndex = 7;
            flowLayoutPanel1.WrapContents = false;
            // 
            // dashboardButton
            // 
            dashboardButton.BackColor = Color.FromArgb(0, 145, 137);
            dashboardButton.FlatAppearance.BorderSize = 0;
            dashboardButton.FlatStyle = FlatStyle.Flat;
            dashboardButton.Font = new Font("Segoe UI", 10F);
            dashboardButton.ForeColor = Color.White;
            dashboardButton.Location = new Point(3, 3);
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
            patientsButton.Location = new Point(3, 57);
            patientsButton.Name = "patientsButton";
            patientsButton.Padding = new Padding(21, 0, 0, 0);
            patientsButton.Size = new Size(216, 50);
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
            appointmentsButton.Location = new Point(3, 113);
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
            billingButton.BackColor = Color.FromArgb(25, 63, 96);
            billingButton.FlatAppearance.BorderSize = 0;
            billingButton.FlatStyle = FlatStyle.Flat;
            billingButton.Font = new Font("Segoe UI", 10F);
            billingButton.ForeColor = Color.White;
            billingButton.Location = new Point(3, 167);
            billingButton.Name = "billingButton";
            billingButton.Padding = new Padding(21, 0, 0, 0);
            billingButton.Size = new Size(216, 48);
            billingButton.TabIndex = 2;
            billingButton.Text = "Billing";
            billingButton.TextAlign = ContentAlignment.MiddleLeft;
            billingButton.UseVisualStyleBackColor = false;
            // 
            // logoutButton
            // 
            logoutButton.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            logoutButton.BackColor = Color.FromArgb(47, 84, 121);
            logoutButton.FlatAppearance.BorderSize = 0;
            logoutButton.FlatStyle = FlatStyle.Flat;
            logoutButton.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            logoutButton.ForeColor = Color.White;
            logoutButton.Location = new Point(20, 761);
            logoutButton.Name = "logoutButton";
            logoutButton.Size = new Size(176, 34);
            logoutButton.TabIndex = 0;
            logoutButton.Text = "Log out";
            logoutButton.UseVisualStyleBackColor = false;
            // 
            // userLabel
            // 
            userLabel.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            userLabel.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            userLabel.ForeColor = Color.White;
            userLabel.Location = new Point(20, 710);
            userLabel.Name = "userLabel";
            userLabel.Size = new Size(176, 40);
            userLabel.TabIndex = 1;
            userLabel.Text = "Maria Santos\nReceptionist";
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
            clinicNameLabel.Size = new Size(216, 69);
            clinicNameLabel.TabIndex = 6;
            clinicNameLabel.Text = "Front Desk";
            clinicNameLabel.Click += clinicNameLabel_Click;
            // 
            // mainPanel
            // 
            mainPanel.BackColor = Color.FromArgb(244, 247, 249);
            mainPanel.Controls.Add(contentPanel);
            mainPanel.Controls.Add(headerPanel);
            mainPanel.Dock = DockStyle.Fill;
            mainPanel.Location = new Point(216, 0);
            mainPanel.Name = "mainPanel";
            mainPanel.Size = new Size(1084, 816);
            mainPanel.TabIndex = 0;
            // 
            // contentPanel
            // 
            contentPanel.BackColor = Color.FromArgb(244, 247, 249);
            contentPanel.Controls.Add(queuePanel);
            contentPanel.Controls.Add(schedulePanel);
            contentPanel.Controls.Add(alertPanel);
            contentPanel.Controls.Add(completedCard);
            contentPanel.Controls.Add(consultationCard);
            contentPanel.Controls.Add(waitingCard);
            contentPanel.Controls.Add(appointmentsCard);
            contentPanel.Dock = DockStyle.Fill;
            contentPanel.Location = new Point(0, 81);
            contentPanel.Name = "contentPanel";
            contentPanel.Size = new Size(1084, 735);
            contentPanel.TabIndex = 0;
            // 
            // queuePanel
            // 
            queuePanel.BackColor = Color.White;
            queuePanel.BorderStyle = BorderStyle.FixedSingle;
            queuePanel.Controls.Add(providerQueueGrid);
            queuePanel.Controls.Add(queueTitleLabel);
            queuePanel.Location = new Point(655, 181);
            queuePanel.Name = "queuePanel";
            queuePanel.Size = new Size(407, 505);
            queuePanel.TabIndex = 0;
            // 
            // providerQueueGrid
            // 
            providerQueueGrid.AllowUserToAddRows = false;
            providerQueueGrid.AllowUserToDeleteRows = false;
            providerQueueGrid.AllowUserToResizeColumns = false;
            providerQueueGrid.AllowUserToResizeRows = false;
            providerQueueGrid.BackgroundColor = Color.White;
            providerQueueGrid.BorderStyle = BorderStyle.None;
            providerQueueGrid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            providerQueueGrid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 10F);
            providerQueueGrid.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            providerQueueGrid.ColumnHeadersHeight = 36;
            providerQueueGrid.Columns.AddRange(new DataGridViewColumn[] { dataGridViewTextBoxColumn6, dataGridViewTextBoxColumn7, dataGridViewTextBoxColumn8, dataGridViewTextBoxColumn9, dataGridViewTextBoxColumn10, dataGridViewTextBoxColumn11 });
            providerQueueGrid.GridColor = Color.FromArgb(220, 225, 228);
            providerQueueGrid.Location = new Point(16, 52);
            providerQueueGrid.Name = "providerQueueGrid";
            providerQueueGrid.RowHeadersVisible = false;
            providerQueueGrid.RowHeadersWidth = 51;
            providerQueueGrid.RowTemplate.Height = 32;
            providerQueueGrid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            providerQueueGrid.Size = new Size(375, 355);
            providerQueueGrid.TabIndex = 0;
            // 
            // dataGridViewTextBoxColumn6
            // 
            dataGridViewTextBoxColumn6.MinimumWidth = 6;
            dataGridViewTextBoxColumn6.Name = "dataGridViewTextBoxColumn6";
            dataGridViewTextBoxColumn6.Width = 125;
            // 
            // dataGridViewTextBoxColumn7
            // 
            dataGridViewTextBoxColumn7.MinimumWidth = 6;
            dataGridViewTextBoxColumn7.Name = "dataGridViewTextBoxColumn7";
            dataGridViewTextBoxColumn7.Width = 125;
            // 
            // dataGridViewTextBoxColumn8
            // 
            dataGridViewTextBoxColumn8.MinimumWidth = 6;
            dataGridViewTextBoxColumn8.Name = "dataGridViewTextBoxColumn8";
            dataGridViewTextBoxColumn8.Width = 125;
            // 
            // dataGridViewTextBoxColumn9
            // 
            dataGridViewTextBoxColumn9.MinimumWidth = 6;
            dataGridViewTextBoxColumn9.Name = "dataGridViewTextBoxColumn9";
            dataGridViewTextBoxColumn9.Width = 125;
            // 
            // dataGridViewTextBoxColumn10
            // 
            dataGridViewTextBoxColumn10.MinimumWidth = 6;
            dataGridViewTextBoxColumn10.Name = "dataGridViewTextBoxColumn10";
            dataGridViewTextBoxColumn10.Width = 125;
            // 
            // dataGridViewTextBoxColumn11
            // 
            dataGridViewTextBoxColumn11.MinimumWidth = 6;
            dataGridViewTextBoxColumn11.Name = "dataGridViewTextBoxColumn11";
            dataGridViewTextBoxColumn11.Width = 125;
            // 
            // queueTitleLabel
            // 
            queueTitleLabel.AutoSize = true;
            queueTitleLabel.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            queueTitleLabel.ForeColor = Color.FromArgb(45, 50, 55);
            queueTitleLabel.Location = new Point(16, 14);
            queueTitleLabel.Name = "queueTitleLabel";
            queueTitleLabel.Size = new Size(303, 28);
            queueTitleLabel.TabIndex = 1;
            queueTitleLabel.Text = "Provider queue (waiting room)";
            // 
            // schedulePanel
            // 
            schedulePanel.BackColor = Color.White;
            schedulePanel.BorderStyle = BorderStyle.FixedSingle;
            schedulePanel.Controls.Add(refreshButton);
            schedulePanel.Controls.Add(noShowButton);
            schedulePanel.Controls.Add(checkInButton);
            schedulePanel.Controls.Add(scheduleGrid);
            schedulePanel.Controls.Add(scheduleTitleLabel);
            schedulePanel.Location = new Point(20, 181);
            schedulePanel.Name = "schedulePanel";
            schedulePanel.Size = new Size(620, 505);
            schedulePanel.TabIndex = 1;
            // 
            // refreshButton
            // 
            refreshButton.BackColor = Color.White;
            refreshButton.FlatStyle = FlatStyle.Flat;
            refreshButton.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            refreshButton.ForeColor = Color.FromArgb(50, 55, 60);
            refreshButton.Location = new Point(249, 456);
            refreshButton.Name = "refreshButton";
            refreshButton.Size = new Size(90, 34);
            refreshButton.TabIndex = 0;
            refreshButton.Text = "Refresh";
            refreshButton.UseVisualStyleBackColor = false;
            // 
            // noShowButton
            // 
            noShowButton.BackColor = Color.FromArgb(193, 44, 44);
            noShowButton.FlatStyle = FlatStyle.Flat;
            noShowButton.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            noShowButton.ForeColor = Color.White;
            noShowButton.Location = new Point(113, 456);
            noShowButton.Name = "noShowButton";
            noShowButton.Size = new Size(128, 34);
            noShowButton.TabIndex = 1;
            noShowButton.Text = "Mark No-Show";
            noShowButton.UseVisualStyleBackColor = false;
            // 
            // checkInButton
            // 
            checkInButton.BackColor = Color.FromArgb(0, 145, 137);
            checkInButton.FlatStyle = FlatStyle.Flat;
            checkInButton.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            checkInButton.ForeColor = Color.White;
            checkInButton.Location = new Point(16, 456);
            checkInButton.Name = "checkInButton";
            checkInButton.Size = new Size(90, 34);
            checkInButton.TabIndex = 2;
            checkInButton.Text = "Check In";
            checkInButton.UseVisualStyleBackColor = false;
            // 
            // scheduleGrid
            // 
            scheduleGrid.AllowUserToAddRows = false;
            scheduleGrid.AllowUserToDeleteRows = false;
            scheduleGrid.AllowUserToResizeColumns = false;
            scheduleGrid.AllowUserToResizeRows = false;
            scheduleGrid.BackgroundColor = Color.White;
            scheduleGrid.BorderStyle = BorderStyle.None;
            scheduleGrid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            scheduleGrid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 10F);
            scheduleGrid.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            scheduleGrid.ColumnHeadersHeight = 36;
            scheduleGrid.Columns.AddRange(new DataGridViewColumn[] { dataGridViewTextBoxColumn1, dataGridViewTextBoxColumn2, dataGridViewTextBoxColumn3, dataGridViewTextBoxColumn4, dataGridViewTextBoxColumn5 });
            scheduleGrid.GridColor = Color.FromArgb(220, 225, 228);
            scheduleGrid.Location = new Point(16, 52);
            scheduleGrid.Name = "scheduleGrid";
            scheduleGrid.RowHeadersVisible = false;
            scheduleGrid.RowHeadersWidth = 51;
            scheduleGrid.RowTemplate.Height = 32;
            scheduleGrid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            scheduleGrid.Size = new Size(588, 355);
            scheduleGrid.TabIndex = 3;
            // 
            // dataGridViewTextBoxColumn1
            // 
            dataGridViewTextBoxColumn1.MinimumWidth = 6;
            dataGridViewTextBoxColumn1.Name = "dataGridViewTextBoxColumn1";
            dataGridViewTextBoxColumn1.Width = 125;
            // 
            // dataGridViewTextBoxColumn2
            // 
            dataGridViewTextBoxColumn2.MinimumWidth = 6;
            dataGridViewTextBoxColumn2.Name = "dataGridViewTextBoxColumn2";
            dataGridViewTextBoxColumn2.Width = 125;
            // 
            // dataGridViewTextBoxColumn3
            // 
            dataGridViewTextBoxColumn3.MinimumWidth = 6;
            dataGridViewTextBoxColumn3.Name = "dataGridViewTextBoxColumn3";
            dataGridViewTextBoxColumn3.Width = 125;
            // 
            // dataGridViewTextBoxColumn4
            // 
            dataGridViewTextBoxColumn4.MinimumWidth = 6;
            dataGridViewTextBoxColumn4.Name = "dataGridViewTextBoxColumn4";
            dataGridViewTextBoxColumn4.Width = 125;
            // 
            // dataGridViewTextBoxColumn5
            // 
            dataGridViewTextBoxColumn5.MinimumWidth = 6;
            dataGridViewTextBoxColumn5.Name = "dataGridViewTextBoxColumn5";
            dataGridViewTextBoxColumn5.Width = 125;
            // 
            // scheduleTitleLabel
            // 
            scheduleTitleLabel.AutoSize = true;
            scheduleTitleLabel.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            scheduleTitleLabel.ForeColor = Color.FromArgb(45, 50, 55);
            scheduleTitleLabel.Location = new Point(16, 14);
            scheduleTitleLabel.Name = "scheduleTitleLabel";
            scheduleTitleLabel.Size = new Size(171, 28);
            scheduleTitleLabel.TabIndex = 4;
            scheduleTitleLabel.Text = "Today's schedule";
            // 
            // alertPanel
            // 
            alertPanel.BackColor = Color.FromArgb(255, 232, 235);
            alertPanel.Controls.Add(alertLabel);
            alertPanel.Location = new Point(20, 119);
            alertPanel.Name = "alertPanel";
            alertPanel.Size = new Size(1042, 35);
            alertPanel.TabIndex = 2;
            // 
            // alertLabel
            // 
            alertLabel.Dock = DockStyle.Fill;
            alertLabel.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            alertLabel.ForeColor = Color.FromArgb(188, 54, 57);
            alertLabel.Location = new Point(0, 0);
            alertLabel.Name = "alertLabel";
            alertLabel.Padding = new Padding(12, 8, 0, 0);
            alertLabel.Size = new Size(1042, 35);
            alertLabel.TabIndex = 0;
            alertLabel.Text = "▲ 1 confirmed patient(s) are running late (over 15 min). Contact them or mark as no-show.";
            // 
            // completedCard
            // 
            completedCard.BackColor = Color.White;
            completedCard.BorderStyle = BorderStyle.FixedSingle;
            completedCard.Controls.Add(completedValue);
            completedCard.Controls.Add(completedCaption);
            completedCard.Controls.Add(completedAccent);
            completedCard.Location = new Point(815, 20);
            completedCard.Name = "completedCard";
            completedCard.Size = new Size(250, 87);
            completedCard.TabIndex = 3;
            // 
            // completedValue
            // 
            completedValue.AutoSize = true;
            completedValue.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            completedValue.ForeColor = Color.FromArgb(48, 125, 62);
            completedValue.Location = new Point(25, 32);
            completedValue.Name = "completedValue";
            completedValue.Size = new Size(40, 46);
            completedValue.TabIndex = 0;
            completedValue.Text = "1";
            // 
            // completedCaption
            // 
            completedCaption.AutoSize = true;
            completedCaption.Font = new Font("Segoe UI", 9F);
            completedCaption.ForeColor = Color.FromArgb(120, 125, 130);
            completedCaption.Location = new Point(25, 12);
            completedCaption.Name = "completedCaption";
            completedCaption.Size = new Size(83, 20);
            completedCaption.TabIndex = 1;
            completedCaption.Text = "Completed";
            // 
            // completedAccent
            // 
            completedAccent.BackColor = Color.FromArgb(48, 125, 62);
            completedAccent.Dock = DockStyle.Left;
            completedAccent.Location = new Point(0, 0);
            completedAccent.Name = "completedAccent";
            completedAccent.Size = new Size(5, 85);
            completedAccent.TabIndex = 2;
            // 
            // consultationCard
            // 
            consultationCard.BackColor = Color.White;
            consultationCard.BorderStyle = BorderStyle.FixedSingle;
            consultationCard.Controls.Add(consultationValue);
            consultationCard.Controls.Add(consultationCaption);
            consultationCard.Controls.Add(consultationAccent);
            consultationCard.Location = new Point(550, 20);
            consultationCard.Name = "consultationCard";
            consultationCard.Size = new Size(250, 87);
            consultationCard.TabIndex = 4;
            // 
            // consultationValue
            // 
            consultationValue.AutoSize = true;
            consultationValue.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            consultationValue.ForeColor = Color.FromArgb(115, 45, 145);
            consultationValue.Location = new Point(25, 32);
            consultationValue.Name = "consultationValue";
            consultationValue.Size = new Size(40, 46);
            consultationValue.TabIndex = 0;
            consultationValue.Text = "1";
            // 
            // consultationCaption
            // 
            consultationCaption.AutoSize = true;
            consultationCaption.Font = new Font("Segoe UI", 9F);
            consultationCaption.ForeColor = Color.FromArgb(120, 125, 130);
            consultationCaption.Location = new Point(25, 12);
            consultationCaption.Name = "consultationCaption";
            consultationCaption.Size = new Size(106, 20);
            consultationCaption.TabIndex = 1;
            consultationCaption.Text = "In consultation";
            // 
            // consultationAccent
            // 
            consultationAccent.BackColor = Color.FromArgb(115, 45, 145);
            consultationAccent.Dock = DockStyle.Left;
            consultationAccent.Location = new Point(0, 0);
            consultationAccent.Name = "consultationAccent";
            consultationAccent.Size = new Size(5, 85);
            consultationAccent.TabIndex = 2;
            // 
            // waitingCard
            // 
            waitingCard.BackColor = Color.White;
            waitingCard.BorderStyle = BorderStyle.FixedSingle;
            waitingCard.Controls.Add(waitingValue);
            waitingCard.Controls.Add(waitingCaption);
            waitingCard.Controls.Add(waitingAccent);
            waitingCard.Location = new Point(285, 20);
            waitingCard.Name = "waitingCard";
            waitingCard.Size = new Size(250, 87);
            waitingCard.TabIndex = 5;
            // 
            // waitingValue
            // 
            waitingValue.AutoSize = true;
            waitingValue.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            waitingValue.ForeColor = Color.FromArgb(225, 141, 0);
            waitingValue.Location = new Point(25, 32);
            waitingValue.Name = "waitingValue";
            waitingValue.Size = new Size(40, 46);
            waitingValue.TabIndex = 0;
            waitingValue.Text = "1";
            // 
            // waitingCaption
            // 
            waitingCaption.AutoSize = true;
            waitingCaption.Font = new Font("Segoe UI", 9F);
            waitingCaption.ForeColor = Color.FromArgb(120, 125, 130);
            waitingCaption.Location = new Point(25, 12);
            waitingCaption.Name = "waitingCaption";
            waitingCaption.Size = new Size(117, 20);
            waitingCaption.TabIndex = 1;
            waitingCaption.Text = "Waiting patients";
            // 
            // waitingAccent
            // 
            waitingAccent.BackColor = Color.FromArgb(225, 141, 0);
            waitingAccent.Dock = DockStyle.Left;
            waitingAccent.Location = new Point(0, 0);
            waitingAccent.Name = "waitingAccent";
            waitingAccent.Size = new Size(5, 85);
            waitingAccent.TabIndex = 2;
            // 
            // appointmentsCard
            // 
            appointmentsCard.BackColor = Color.White;
            appointmentsCard.BorderStyle = BorderStyle.FixedSingle;
            appointmentsCard.Controls.Add(appointmentsValue);
            appointmentsCard.Controls.Add(appointmentsCaption);
            appointmentsCard.Controls.Add(appointmentsAccent);
            appointmentsCard.Location = new Point(20, 20);
            appointmentsCard.Name = "appointmentsCard";
            appointmentsCard.Size = new Size(250, 87);
            appointmentsCard.TabIndex = 6;
            // 
            // appointmentsValue
            // 
            appointmentsValue.AutoSize = true;
            appointmentsValue.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            appointmentsValue.ForeColor = Color.FromArgb(38, 126, 196);
            appointmentsValue.Location = new Point(25, 32);
            appointmentsValue.Name = "appointmentsValue";
            appointmentsValue.Size = new Size(40, 46);
            appointmentsValue.TabIndex = 0;
            appointmentsValue.Text = "7";
            // 
            // appointmentsCaption
            // 
            appointmentsCaption.AutoSize = true;
            appointmentsCaption.Font = new Font("Segoe UI", 9F);
            appointmentsCaption.ForeColor = Color.FromArgb(120, 125, 130);
            appointmentsCaption.Location = new Point(25, 12);
            appointmentsCaption.Name = "appointmentsCaption";
            appointmentsCaption.Size = new Size(154, 20);
            appointmentsCaption.TabIndex = 1;
            appointmentsCaption.Text = "Today's appointments";
            // 
            // appointmentsAccent
            // 
            appointmentsAccent.BackColor = Color.FromArgb(38, 126, 196);
            appointmentsAccent.Dock = DockStyle.Left;
            appointmentsAccent.Location = new Point(0, 0);
            appointmentsAccent.Name = "appointmentsAccent";
            appointmentsAccent.Size = new Size(5, 85);
            appointmentsAccent.TabIndex = 2;
            // 
            // headerPanel
            // 
            headerPanel.BackColor = Color.White;
            headerPanel.Controls.Add(dateLabel);
            headerPanel.Controls.Add(titleLabel);
            headerPanel.Dock = DockStyle.Top;
            headerPanel.Location = new Point(0, 0);
            headerPanel.Name = "headerPanel";
            headerPanel.Size = new Size(1084, 81);
            headerPanel.TabIndex = 1;
            // 
            // dateLabel
            // 
            dateLabel.Dock = DockStyle.Right;
            dateLabel.Font = new Font("Segoe UI", 9F);
            dateLabel.ForeColor = Color.FromArgb(115, 120, 125);
            dateLabel.Location = new Point(864, 0);
            dateLabel.Name = "dateLabel";
            dateLabel.Size = new Size(220, 81);
            dateLabel.TabIndex = 0;
            dateLabel.Text = "Thursday, December 3, 2026\n2:56 PM";
            dateLabel.TextAlign = ContentAlignment.MiddleRight;
            // 
            // titleLabel
            // 
            titleLabel.AutoSize = true;
            titleLabel.Font = new Font("Segoe UI", 22F, FontStyle.Bold);
            titleLabel.ForeColor = Color.FromArgb(30, 35, 40);
            titleLabel.Location = new Point(20, 19);
            titleLabel.Name = "titleLabel";
            titleLabel.Size = new Size(211, 50);
            titleLabel.TabIndex = 1;
            titleLabel.Text = "Dashboard";
            titleLabel.Click += titleLabel_Click;
            // 
            // label1
            // 
            label1.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            label1.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label1.ForeColor = Color.White;
            label1.Location = new Point(20, 605);
            label1.Name = "label1";
            label1.Size = new Size(156, 38);
            label1.TabIndex = 8;
            label1.Text = "Maria Santos\nReceptionist";
            // 
            // button1
            // 
            button1.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            button1.BackColor = Color.FromArgb(47, 84, 121);
            button1.FlatAppearance.BorderSize = 0;
            button1.FlatStyle = FlatStyle.Flat;
            button1.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            button1.ForeColor = Color.White;
            button1.Location = new Point(20, 652);
            button1.Name = "button1";
            button1.Size = new Size(156, 32);
            button1.TabIndex = 9;
            button1.Text = "Log out";
            button1.UseVisualStyleBackColor = false;
            // 
            // receptionistDashboard
            // 
            AutoScaleDimensions = new SizeF(9F, 23F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(244, 247, 249);
            ClientSize = new Size(1300, 816);
            Controls.Add(mainPanel);
            Controls.Add(sidebarPanel);
            Font = new Font("Segoe UI", 10F);
            MinimumSize = new Size(1120, 680);
            Name = "receptionistDashboard";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Receptionist Dashboard";
            sidebarPanel.ResumeLayout(false);
            flowLayoutPanel1.ResumeLayout(false);
            mainPanel.ResumeLayout(false);
            contentPanel.ResumeLayout(false);
            queuePanel.ResumeLayout(false);
            queuePanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)providerQueueGrid).EndInit();
            schedulePanel.ResumeLayout(false);
            schedulePanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)scheduleGrid).EndInit();
            alertPanel.ResumeLayout(false);
            completedCard.ResumeLayout(false);
            completedCard.PerformLayout();
            consultationCard.ResumeLayout(false);
            consultationCard.PerformLayout();
            waitingCard.ResumeLayout(false);
            waitingCard.PerformLayout();
            appointmentsCard.ResumeLayout(false);
            appointmentsCard.PerformLayout();
            headerPanel.ResumeLayout(false);
            headerPanel.PerformLayout();
            ResumeLayout(false);
        }

        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn6;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn7;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn8;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn9;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn10;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn11;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn1;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn2;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn3;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn4;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn5;
        private FlowLayoutPanel flowLayoutPanel1;
        private Label clinicNameLabel;
        private Label label1;
        private Button button1;
    }
}
namespace Clinic_Appoinment_And_Patient_Record_System.Patients
{
    partial class patientDashboard
    {
        private System.ComponentModel.IContainer components = null;
        private Panel headerPanel;
        private Label titleLabel;
        private Label welcomeLabel;
        private Panel sidebarPanel;
        private Button dashboardButton;
        private Button bookAppointmentButton;
        private Button myAppointmentsButton;
        private Button myProfileButton;
        private Button logoutButton;
        private Panel contentPanel;
        private TableLayoutPanel contentLayout;
        private TableLayoutPanel cardsLayout;
        private Panel upcomingCardPanel;
        private Label upcomingCountLabel;
        private Label upcomingCaptionLabel;
        private Panel requestedCardPanel;
        private Label requestedCountLabel;
        private Label requestedCaptionLabel;
        private Panel completedCardPanel;
        private Label completedCountLabel;
        private Label completedCaptionLabel;
        private Panel nextPanel;
        private Label nextAppointmentLabel;
        private Label nextTitleLabel;
        private Panel upcomingPanel;
        private DataGridView upcomingGrid;
        private DataGridViewTextBoxColumn dateColumn;
        private DataGridViewTextBoxColumn timeColumn;
        private DataGridViewTextBoxColumn providerColumn;
        private DataGridViewTextBoxColumn typeColumn;
        private DataGridViewTextBoxColumn statusColumn;
        private FlowLayoutPanel upcomingActionsPanel;
        private Button bookNowButton;
        private Button viewAllButton;
        private Label upcomingTitleLabel;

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
            DataGridViewCellStyle headerStyle = new DataGridViewCellStyle();
            DataGridViewCellStyle cellStyle = new DataGridViewCellStyle();
            DataGridViewCellStyle alternateStyle = new DataGridViewCellStyle();
            headerPanel = new Panel();
            welcomeLabel = new Label();
            titleLabel = new Label();
            sidebarPanel = new Panel();
            logoutButton = new Button();
            myProfileButton = new Button();
            myAppointmentsButton = new Button();
            bookAppointmentButton = new Button();
            dashboardButton = new Button();
            contentPanel = new Panel();
            contentLayout = new TableLayoutPanel();
            cardsLayout = new TableLayoutPanel();
            upcomingCardPanel = new Panel();
            upcomingCountLabel = new Label();
            upcomingCaptionLabel = new Label();
            requestedCardPanel = new Panel();
            requestedCountLabel = new Label();
            requestedCaptionLabel = new Label();
            completedCardPanel = new Panel();
            completedCountLabel = new Label();
            completedCaptionLabel = new Label();
            nextPanel = new Panel();
            nextAppointmentLabel = new Label();
            nextTitleLabel = new Label();
            upcomingPanel = new Panel();
            upcomingGrid = new DataGridView();
            dateColumn = new DataGridViewTextBoxColumn();
            timeColumn = new DataGridViewTextBoxColumn();
            providerColumn = new DataGridViewTextBoxColumn();
            typeColumn = new DataGridViewTextBoxColumn();
            statusColumn = new DataGridViewTextBoxColumn();
            upcomingActionsPanel = new FlowLayoutPanel();
            bookNowButton = new Button();
            viewAllButton = new Button();
            upcomingTitleLabel = new Label();
            headerPanel.SuspendLayout();
            sidebarPanel.SuspendLayout();
            contentPanel.SuspendLayout();
            contentLayout.SuspendLayout();
            cardsLayout.SuspendLayout();
            upcomingCardPanel.SuspendLayout();
            requestedCardPanel.SuspendLayout();
            completedCardPanel.SuspendLayout();
            nextPanel.SuspendLayout();
            upcomingPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)upcomingGrid).BeginInit();
            upcomingActionsPanel.SuspendLayout();
            SuspendLayout();
            //
            // headerPanel
            //
            headerPanel.BackColor = Color.FromArgb(35, 83, 125);
            headerPanel.Controls.Add(welcomeLabel);
            headerPanel.Controls.Add(titleLabel);
            headerPanel.Dock = DockStyle.Top;
            headerPanel.Location = new Point(0, 0);
            headerPanel.Name = "headerPanel";
            headerPanel.Padding = new Padding(20, 0, 20, 0);
            headerPanel.Size = new Size(1100, 64);
            headerPanel.TabIndex = 2;
            //
            // welcomeLabel
            //
            welcomeLabel.Dock = DockStyle.Right;
            welcomeLabel.Font = new Font("Segoe UI", 10F);
            welcomeLabel.ForeColor = Color.White;
            welcomeLabel.Location = new Point(660, 0);
            welcomeLabel.Name = "welcomeLabel";
            welcomeLabel.Size = new Size(420, 64);
            welcomeLabel.TabIndex = 1;
            welcomeLabel.Text = "Welcome";
            welcomeLabel.TextAlign = ContentAlignment.MiddleRight;
            //
            // titleLabel
            //
            titleLabel.Dock = DockStyle.Left;
            titleLabel.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            titleLabel.ForeColor = Color.White;
            titleLabel.Location = new Point(20, 0);
            titleLabel.Name = "titleLabel";
            titleLabel.Size = new Size(400, 64);
            titleLabel.TabIndex = 0;
            titleLabel.Text = "Patient Dashboard";
            titleLabel.TextAlign = ContentAlignment.MiddleLeft;
            //
            // sidebarPanel
            //
            sidebarPanel.BackColor = Color.FromArgb(25, 63, 96);
            sidebarPanel.Controls.Add(logoutButton);
            sidebarPanel.Controls.Add(myProfileButton);
            sidebarPanel.Controls.Add(myAppointmentsButton);
            sidebarPanel.Controls.Add(bookAppointmentButton);
            sidebarPanel.Controls.Add(dashboardButton);
            sidebarPanel.Dock = DockStyle.Left;
            sidebarPanel.Location = new Point(0, 64);
            sidebarPanel.Name = "sidebarPanel";
            sidebarPanel.Padding = new Padding(0, 12, 0, 12);
            sidebarPanel.Size = new Size(220, 596);
            sidebarPanel.TabIndex = 1;
            //
            // logoutButton
            //
            logoutButton.BackColor = Color.FromArgb(19, 50, 77);
            logoutButton.Dock = DockStyle.Bottom;
            logoutButton.FlatAppearance.BorderSize = 0;
            logoutButton.FlatStyle = FlatStyle.Flat;
            logoutButton.Font = new Font("Segoe UI", 10F);
            logoutButton.ForeColor = Color.White;
            logoutButton.Location = new Point(0, 536);
            logoutButton.Name = "logoutButton";
            logoutButton.Size = new Size(220, 48);
            logoutButton.TabIndex = 4;
            logoutButton.Text = "Log out";
            logoutButton.UseVisualStyleBackColor = false;
            //
            // myProfileButton
            //
            myProfileButton.BackColor = Color.FromArgb(25, 63, 96);
            myProfileButton.Dock = DockStyle.Top;
            myProfileButton.FlatAppearance.BorderSize = 0;
            myProfileButton.FlatStyle = FlatStyle.Flat;
            myProfileButton.Font = new Font("Segoe UI", 10F);
            myProfileButton.ForeColor = Color.White;
            myProfileButton.Location = new Point(0, 168);
            myProfileButton.Name = "myProfileButton";
            myProfileButton.Padding = new Padding(16, 0, 0, 0);
            myProfileButton.Size = new Size(220, 52);
            myProfileButton.TabIndex = 3;
            myProfileButton.Text = "My Profile";
            myProfileButton.TextAlign = ContentAlignment.MiddleLeft;
            myProfileButton.UseVisualStyleBackColor = false;
            //
            // myAppointmentsButton
            //
            myAppointmentsButton.BackColor = Color.FromArgb(25, 63, 96);
            myAppointmentsButton.Dock = DockStyle.Top;
            myAppointmentsButton.FlatAppearance.BorderSize = 0;
            myAppointmentsButton.FlatStyle = FlatStyle.Flat;
            myAppointmentsButton.Font = new Font("Segoe UI", 10F);
            myAppointmentsButton.ForeColor = Color.White;
            myAppointmentsButton.Location = new Point(0, 116);
            myAppointmentsButton.Name = "myAppointmentsButton";
            myAppointmentsButton.Padding = new Padding(16, 0, 0, 0);
            myAppointmentsButton.Size = new Size(220, 52);
            myAppointmentsButton.TabIndex = 2;
            myAppointmentsButton.Text = "My Appointments";
            myAppointmentsButton.TextAlign = ContentAlignment.MiddleLeft;
            myAppointmentsButton.UseVisualStyleBackColor = false;
            //
            // bookAppointmentButton
            //
            bookAppointmentButton.BackColor = Color.FromArgb(25, 63, 96);
            bookAppointmentButton.Dock = DockStyle.Top;
            bookAppointmentButton.FlatAppearance.BorderSize = 0;
            bookAppointmentButton.FlatStyle = FlatStyle.Flat;
            bookAppointmentButton.Font = new Font("Segoe UI", 10F);
            bookAppointmentButton.ForeColor = Color.White;
            bookAppointmentButton.Location = new Point(0, 64);
            bookAppointmentButton.Name = "bookAppointmentButton";
            bookAppointmentButton.Padding = new Padding(16, 0, 0, 0);
            bookAppointmentButton.Size = new Size(220, 52);
            bookAppointmentButton.TabIndex = 1;
            bookAppointmentButton.Text = "Book Appointment";
            bookAppointmentButton.TextAlign = ContentAlignment.MiddleLeft;
            bookAppointmentButton.UseVisualStyleBackColor = false;
            //
            // dashboardButton
            //
            dashboardButton.BackColor = Color.FromArgb(35, 83, 125);
            dashboardButton.Dock = DockStyle.Top;
            dashboardButton.FlatAppearance.BorderSize = 0;
            dashboardButton.FlatStyle = FlatStyle.Flat;
            dashboardButton.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            dashboardButton.ForeColor = Color.White;
            dashboardButton.Location = new Point(0, 12);
            dashboardButton.Name = "dashboardButton";
            dashboardButton.Padding = new Padding(16, 0, 0, 0);
            dashboardButton.Size = new Size(220, 52);
            dashboardButton.TabIndex = 0;
            dashboardButton.Text = "Dashboard";
            dashboardButton.TextAlign = ContentAlignment.MiddleLeft;
            dashboardButton.UseVisualStyleBackColor = false;
            //
            // contentPanel
            //
            contentPanel.BackColor = Color.FromArgb(241, 243, 246);
            contentPanel.Controls.Add(contentLayout);
            contentPanel.Dock = DockStyle.Fill;
            contentPanel.Location = new Point(220, 64);
            contentPanel.Name = "contentPanel";
            contentPanel.Padding = new Padding(16);
            contentPanel.Size = new Size(880, 596);
            contentPanel.TabIndex = 0;
            //
            // contentLayout
            //
            contentLayout.ColumnCount = 1;
            contentLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            contentLayout.Controls.Add(cardsLayout, 0, 0);
            contentLayout.Controls.Add(nextPanel, 0, 1);
            contentLayout.Controls.Add(upcomingPanel, 0, 2);
            contentLayout.Dock = DockStyle.Fill;
            contentLayout.Location = new Point(16, 16);
            contentLayout.Name = "contentLayout";
            contentLayout.RowCount = 3;
            contentLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 104F));
            contentLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 92F));
            contentLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            contentLayout.Size = new Size(848, 564);
            contentLayout.TabIndex = 0;
            //
            // cardsLayout
            //
            cardsLayout.ColumnCount = 3;
            cardsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33F));
            cardsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33F));
            cardsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.34F));
            cardsLayout.Controls.Add(upcomingCardPanel, 0, 0);
            cardsLayout.Controls.Add(requestedCardPanel, 1, 0);
            cardsLayout.Controls.Add(completedCardPanel, 2, 0);
            cardsLayout.Dock = DockStyle.Fill;
            cardsLayout.Location = new Point(0, 0);
            cardsLayout.Margin = new Padding(0);
            cardsLayout.Name = "cardsLayout";
            cardsLayout.RowCount = 1;
            cardsLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            cardsLayout.Size = new Size(848, 104);
            cardsLayout.TabIndex = 0;
            //
            // upcomingCardPanel
            //
            upcomingCardPanel.BackColor = Color.White;
            upcomingCardPanel.BorderStyle = BorderStyle.FixedSingle;
            upcomingCardPanel.Controls.Add(upcomingCountLabel);
            upcomingCardPanel.Controls.Add(upcomingCaptionLabel);
            upcomingCardPanel.Dock = DockStyle.Fill;
            upcomingCardPanel.Location = new Point(0, 0);
            upcomingCardPanel.Margin = new Padding(0, 0, 12, 12);
            upcomingCardPanel.Name = "upcomingCardPanel";
            upcomingCardPanel.Size = new Size(270, 92);
            upcomingCardPanel.TabIndex = 0;
            //
            // upcomingCountLabel
            //
            upcomingCountLabel.Dock = DockStyle.Fill;
            upcomingCountLabel.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            upcomingCountLabel.ForeColor = Color.FromArgb(0, 55, 105);
            upcomingCountLabel.Location = new Point(0, 0);
            upcomingCountLabel.Name = "upcomingCountLabel";
            upcomingCountLabel.Padding = new Padding(14, 0, 0, 0);
            upcomingCountLabel.Size = new Size(268, 58);
            upcomingCountLabel.TabIndex = 0;
            upcomingCountLabel.Text = "-";
            upcomingCountLabel.TextAlign = ContentAlignment.MiddleLeft;
            //
            // upcomingCaptionLabel
            //
            upcomingCaptionLabel.Dock = DockStyle.Bottom;
            upcomingCaptionLabel.ForeColor = Color.FromArgb(96, 108, 122);
            upcomingCaptionLabel.Location = new Point(0, 58);
            upcomingCaptionLabel.Name = "upcomingCaptionLabel";
            upcomingCaptionLabel.Padding = new Padding(16, 0, 0, 8);
            upcomingCaptionLabel.Size = new Size(268, 32);
            upcomingCaptionLabel.TabIndex = 1;
            upcomingCaptionLabel.Text = "Upcoming appointments";
            //
            // requestedCardPanel
            //
            requestedCardPanel.BackColor = Color.White;
            requestedCardPanel.BorderStyle = BorderStyle.FixedSingle;
            requestedCardPanel.Controls.Add(requestedCountLabel);
            requestedCardPanel.Controls.Add(requestedCaptionLabel);
            requestedCardPanel.Dock = DockStyle.Fill;
            requestedCardPanel.Location = new Point(282, 0);
            requestedCardPanel.Margin = new Padding(0, 0, 12, 12);
            requestedCardPanel.Name = "requestedCardPanel";
            requestedCardPanel.Size = new Size(270, 92);
            requestedCardPanel.TabIndex = 1;
            //
            // requestedCountLabel
            //
            requestedCountLabel.Dock = DockStyle.Fill;
            requestedCountLabel.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            requestedCountLabel.ForeColor = Color.FromArgb(178, 112, 0);
            requestedCountLabel.Location = new Point(0, 0);
            requestedCountLabel.Name = "requestedCountLabel";
            requestedCountLabel.Padding = new Padding(14, 0, 0, 0);
            requestedCountLabel.Size = new Size(268, 58);
            requestedCountLabel.TabIndex = 0;
            requestedCountLabel.Text = "-";
            requestedCountLabel.TextAlign = ContentAlignment.MiddleLeft;
            //
            // requestedCaptionLabel
            //
            requestedCaptionLabel.Dock = DockStyle.Bottom;
            requestedCaptionLabel.ForeColor = Color.FromArgb(96, 108, 122);
            requestedCaptionLabel.Location = new Point(0, 58);
            requestedCaptionLabel.Name = "requestedCaptionLabel";
            requestedCaptionLabel.Padding = new Padding(16, 0, 0, 8);
            requestedCaptionLabel.Size = new Size(268, 32);
            requestedCaptionLabel.TabIndex = 1;
            requestedCaptionLabel.Text = "Waiting for confirmation";
            //
            // completedCardPanel
            //
            completedCardPanel.BackColor = Color.White;
            completedCardPanel.BorderStyle = BorderStyle.FixedSingle;
            completedCardPanel.Controls.Add(completedCountLabel);
            completedCardPanel.Controls.Add(completedCaptionLabel);
            completedCardPanel.Dock = DockStyle.Fill;
            completedCardPanel.Location = new Point(564, 0);
            completedCardPanel.Margin = new Padding(0, 0, 0, 12);
            completedCardPanel.Name = "completedCardPanel";
            completedCardPanel.Size = new Size(284, 92);
            completedCardPanel.TabIndex = 2;
            //
            // completedCountLabel
            //
            completedCountLabel.Dock = DockStyle.Fill;
            completedCountLabel.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            completedCountLabel.ForeColor = Color.FromArgb(48, 125, 62);
            completedCountLabel.Location = new Point(0, 0);
            completedCountLabel.Name = "completedCountLabel";
            completedCountLabel.Padding = new Padding(14, 0, 0, 0);
            completedCountLabel.Size = new Size(282, 58);
            completedCountLabel.TabIndex = 0;
            completedCountLabel.Text = "-";
            completedCountLabel.TextAlign = ContentAlignment.MiddleLeft;
            //
            // completedCaptionLabel
            //
            completedCaptionLabel.Dock = DockStyle.Bottom;
            completedCaptionLabel.ForeColor = Color.FromArgb(96, 108, 122);
            completedCaptionLabel.Location = new Point(0, 58);
            completedCaptionLabel.Name = "completedCaptionLabel";
            completedCaptionLabel.Padding = new Padding(16, 0, 0, 8);
            completedCaptionLabel.Size = new Size(282, 32);
            completedCaptionLabel.TabIndex = 1;
            completedCaptionLabel.Text = "Completed visits";
            //
            // nextPanel
            //
            nextPanel.BackColor = Color.White;
            nextPanel.BorderStyle = BorderStyle.FixedSingle;
            nextPanel.Controls.Add(nextAppointmentLabel);
            nextPanel.Controls.Add(nextTitleLabel);
            nextPanel.Dock = DockStyle.Fill;
            nextPanel.Location = new Point(0, 104);
            nextPanel.Margin = new Padding(0, 0, 0, 12);
            nextPanel.Name = "nextPanel";
            nextPanel.Padding = new Padding(16, 8, 16, 8);
            nextPanel.Size = new Size(848, 80);
            nextPanel.TabIndex = 1;
            //
            // nextAppointmentLabel
            //
            nextAppointmentLabel.Dock = DockStyle.Fill;
            nextAppointmentLabel.Font = new Font("Segoe UI", 11F);
            nextAppointmentLabel.ForeColor = Color.FromArgb(0, 55, 105);
            nextAppointmentLabel.Location = new Point(16, 34);
            nextAppointmentLabel.Name = "nextAppointmentLabel";
            nextAppointmentLabel.Size = new Size(814, 36);
            nextAppointmentLabel.TabIndex = 1;
            nextAppointmentLabel.Text = "Loading...";
            nextAppointmentLabel.TextAlign = ContentAlignment.MiddleLeft;
            //
            // nextTitleLabel
            //
            nextTitleLabel.Dock = DockStyle.Top;
            nextTitleLabel.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            nextTitleLabel.ForeColor = Color.FromArgb(96, 108, 122);
            nextTitleLabel.Location = new Point(16, 8);
            nextTitleLabel.Name = "nextTitleLabel";
            nextTitleLabel.Size = new Size(814, 26);
            nextTitleLabel.TabIndex = 0;
            nextTitleLabel.Text = "NEXT APPOINTMENT";
            //
            // upcomingPanel
            //
            upcomingPanel.BackColor = Color.White;
            upcomingPanel.BorderStyle = BorderStyle.FixedSingle;
            upcomingPanel.Controls.Add(upcomingGrid);
            upcomingPanel.Controls.Add(upcomingActionsPanel);
            upcomingPanel.Controls.Add(upcomingTitleLabel);
            upcomingPanel.Dock = DockStyle.Fill;
            upcomingPanel.Location = new Point(0, 196);
            upcomingPanel.Margin = new Padding(0);
            upcomingPanel.Name = "upcomingPanel";
            upcomingPanel.Padding = new Padding(16, 8, 16, 12);
            upcomingPanel.Size = new Size(848, 368);
            upcomingPanel.TabIndex = 2;
            //
            // upcomingGrid
            //
            upcomingGrid.AllowUserToAddRows = false;
            upcomingGrid.AllowUserToDeleteRows = false;
            upcomingGrid.AllowUserToResizeRows = false;
            alternateStyle.BackColor = Color.FromArgb(248, 250, 252);
            upcomingGrid.AlternatingRowsDefaultCellStyle = alternateStyle;
            upcomingGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            upcomingGrid.BackgroundColor = Color.White;
            upcomingGrid.BorderStyle = BorderStyle.None;
            upcomingGrid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            upcomingGrid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            headerStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            headerStyle.BackColor = Color.FromArgb(218, 228, 238);
            headerStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            headerStyle.ForeColor = Color.FromArgb(0, 35, 70);
            headerStyle.SelectionBackColor = Color.FromArgb(218, 228, 238);
            headerStyle.SelectionForeColor = Color.FromArgb(0, 35, 70);
            upcomingGrid.ColumnHeadersDefaultCellStyle = headerStyle;
            upcomingGrid.ColumnHeadersHeight = 34;
            upcomingGrid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            upcomingGrid.Columns.AddRange(new DataGridViewColumn[] { dateColumn, timeColumn, providerColumn, typeColumn, statusColumn });
            cellStyle.BackColor = Color.White;
            cellStyle.Font = new Font("Segoe UI", 9F);
            cellStyle.ForeColor = Color.FromArgb(0, 55, 105);
            cellStyle.SelectionBackColor = Color.FromArgb(207, 224, 240);
            cellStyle.SelectionForeColor = Color.FromArgb(0, 35, 70);
            upcomingGrid.DefaultCellStyle = cellStyle;
            upcomingGrid.Dock = DockStyle.Fill;
            upcomingGrid.EnableHeadersVisualStyles = false;
            upcomingGrid.GridColor = Color.FromArgb(220, 226, 232);
            upcomingGrid.Location = new Point(16, 38);
            upcomingGrid.MultiSelect = false;
            upcomingGrid.Name = "upcomingGrid";
            upcomingGrid.ReadOnly = true;
            upcomingGrid.RowHeadersVisible = false;
            upcomingGrid.RowHeadersWidth = 51;
            upcomingGrid.RowTemplate.Height = 30;
            upcomingGrid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            upcomingGrid.Size = new Size(814, 264);
            upcomingGrid.TabIndex = 1;
            //
            // dateColumn
            //
            dateColumn.HeaderText = "Date";
            dateColumn.MinimumWidth = 6;
            dateColumn.Name = "dateColumn";
            dateColumn.ReadOnly = true;
            //
            // timeColumn
            //
            timeColumn.FillWeight = 60F;
            timeColumn.HeaderText = "Time";
            timeColumn.MinimumWidth = 6;
            timeColumn.Name = "timeColumn";
            timeColumn.ReadOnly = true;
            //
            // providerColumn
            //
            providerColumn.HeaderText = "Provider";
            providerColumn.MinimumWidth = 6;
            providerColumn.Name = "providerColumn";
            providerColumn.ReadOnly = true;
            //
            // typeColumn
            //
            typeColumn.HeaderText = "Type";
            typeColumn.MinimumWidth = 6;
            typeColumn.Name = "typeColumn";
            typeColumn.ReadOnly = true;
            //
            // statusColumn
            //
            statusColumn.FillWeight = 70F;
            statusColumn.HeaderText = "Status";
            statusColumn.MinimumWidth = 6;
            statusColumn.Name = "statusColumn";
            statusColumn.ReadOnly = true;
            //
            // upcomingActionsPanel
            //
            upcomingActionsPanel.Controls.Add(bookNowButton);
            upcomingActionsPanel.Controls.Add(viewAllButton);
            upcomingActionsPanel.Dock = DockStyle.Bottom;
            upcomingActionsPanel.Location = new Point(16, 302);
            upcomingActionsPanel.Name = "upcomingActionsPanel";
            upcomingActionsPanel.Padding = new Padding(0, 10, 0, 0);
            upcomingActionsPanel.Size = new Size(814, 52);
            upcomingActionsPanel.TabIndex = 2;
            upcomingActionsPanel.WrapContents = false;
            //
            // bookNowButton
            //
            bookNowButton.BackColor = Color.FromArgb(35, 83, 125);
            bookNowButton.FlatAppearance.BorderSize = 0;
            bookNowButton.FlatStyle = FlatStyle.Flat;
            bookNowButton.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            bookNowButton.ForeColor = Color.White;
            bookNowButton.Location = new Point(0, 10);
            bookNowButton.Margin = new Padding(0, 0, 10, 0);
            bookNowButton.Name = "bookNowButton";
            bookNowButton.Size = new Size(170, 38);
            bookNowButton.TabIndex = 0;
            bookNowButton.Text = "Book appointment";
            bookNowButton.UseVisualStyleBackColor = false;
            //
            // viewAllButton
            //
            viewAllButton.BackColor = Color.White;
            viewAllButton.FlatAppearance.BorderColor = Color.FromArgb(200, 210, 222);
            viewAllButton.FlatStyle = FlatStyle.Flat;
            viewAllButton.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            viewAllButton.ForeColor = Color.FromArgb(0, 55, 105);
            viewAllButton.Location = new Point(180, 10);
            viewAllButton.Margin = new Padding(0);
            viewAllButton.Name = "viewAllButton";
            viewAllButton.Size = new Size(190, 38);
            viewAllButton.TabIndex = 1;
            viewAllButton.Text = "View all appointments";
            viewAllButton.UseVisualStyleBackColor = false;
            //
            // upcomingTitleLabel
            //
            upcomingTitleLabel.Dock = DockStyle.Top;
            upcomingTitleLabel.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            upcomingTitleLabel.ForeColor = Color.FromArgb(0, 55, 105);
            upcomingTitleLabel.Location = new Point(16, 8);
            upcomingTitleLabel.Name = "upcomingTitleLabel";
            upcomingTitleLabel.Size = new Size(814, 30);
            upcomingTitleLabel.TabIndex = 0;
            upcomingTitleLabel.Text = "Upcoming appointments";
            upcomingTitleLabel.TextAlign = ContentAlignment.MiddleLeft;
            //
            // patientDashboard
            //
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(241, 243, 246);
            ClientSize = new Size(1100, 660);
            Controls.Add(contentPanel);
            Controls.Add(sidebarPanel);
            Controls.Add(headerPanel);
            Font = new Font("Segoe UI", 9F);
            MinimumSize = new Size(980, 620);
            Name = "patientDashboard";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Family Care Clinic | Patient Dashboard";
            headerPanel.ResumeLayout(false);
            sidebarPanel.ResumeLayout(false);
            contentPanel.ResumeLayout(false);
            contentLayout.ResumeLayout(false);
            cardsLayout.ResumeLayout(false);
            upcomingCardPanel.ResumeLayout(false);
            requestedCardPanel.ResumeLayout(false);
            completedCardPanel.ResumeLayout(false);
            nextPanel.ResumeLayout(false);
            upcomingPanel.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)upcomingGrid).EndInit();
            upcomingActionsPanel.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion
    }
}

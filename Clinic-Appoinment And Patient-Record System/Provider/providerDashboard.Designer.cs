namespace Clinic_Appoinment_And_Patient_Record_System.Provider
{
    partial class providerDashboard
    {
        private System.ComponentModel.IContainer components = null;
        private Panel headerPanel;
        private Label titleLabel;
        private Label roleLabel;
        private Panel sidebarPanel;
        private Button queueButton;
        private Button scheduleButton;
        private Button noteButton;
        private Button logoutButton;
        private Panel contentPanel;
        private TableLayoutPanel contentLayout;
        private TableLayoutPanel cardsLayout;
        private Panel todayCardPanel;
        private Label todayCountLabel;
        private Label todayCaptionLabel;
        private Panel waitingCardPanel;
        private Label waitingCountLabel;
        private Label waitingCaptionLabel;
        private Panel inProgressCardPanel;
        private Label inProgressCountLabel;
        private Label inProgressCaptionLabel;
        private Panel completedCardPanel;
        private Label completedCountLabel;
        private Label completedCaptionLabel;
        private TableLayoutPanel mainLayout;
        private Panel appointmentsPanel;
        private DataGridView appointmentsGrid;
        private DataGridViewTextBoxColumn timeColumn;
        private DataGridViewTextBoxColumn patientColumn;
        private DataGridViewTextBoxColumn typeColumn;
        private DataGridViewTextBoxColumn reasonColumn;
        private DataGridViewTextBoxColumn statusColumn;
        private FlowLayoutPanel actionsPanel;
        private Button startVisitButton;
        private Button openNoteButton;
        private Button refreshButton;
        private Label statusLabel;
        private Label appointmentsTitleLabel;
        private Panel waitingPanel;
        private DataGridView waitingGrid;
        private DataGridViewTextBoxColumn waitingPatientColumn;
        private DataGridViewTextBoxColumn waitingArrivedColumn;
        private DataGridViewTextBoxColumn waitingMinutesColumn;
        private Label waitingTitleLabel;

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
            DataGridViewCellStyle waitingHeaderStyle = new DataGridViewCellStyle();
            DataGridViewCellStyle waitingCellStyle = new DataGridViewCellStyle();
            headerPanel = new Panel();
            roleLabel = new Label();
            titleLabel = new Label();
            sidebarPanel = new Panel();
            logoutButton = new Button();
            noteButton = new Button();
            scheduleButton = new Button();
            queueButton = new Button();
            contentPanel = new Panel();
            contentLayout = new TableLayoutPanel();
            cardsLayout = new TableLayoutPanel();
            todayCardPanel = new Panel();
            todayCountLabel = new Label();
            todayCaptionLabel = new Label();
            waitingCardPanel = new Panel();
            waitingCountLabel = new Label();
            waitingCaptionLabel = new Label();
            inProgressCardPanel = new Panel();
            inProgressCountLabel = new Label();
            inProgressCaptionLabel = new Label();
            completedCardPanel = new Panel();
            completedCountLabel = new Label();
            completedCaptionLabel = new Label();
            mainLayout = new TableLayoutPanel();
            appointmentsPanel = new Panel();
            appointmentsGrid = new DataGridView();
            timeColumn = new DataGridViewTextBoxColumn();
            patientColumn = new DataGridViewTextBoxColumn();
            typeColumn = new DataGridViewTextBoxColumn();
            reasonColumn = new DataGridViewTextBoxColumn();
            statusColumn = new DataGridViewTextBoxColumn();
            actionsPanel = new FlowLayoutPanel();
            startVisitButton = new Button();
            openNoteButton = new Button();
            refreshButton = new Button();
            statusLabel = new Label();
            appointmentsTitleLabel = new Label();
            waitingPanel = new Panel();
            waitingGrid = new DataGridView();
            waitingPatientColumn = new DataGridViewTextBoxColumn();
            waitingArrivedColumn = new DataGridViewTextBoxColumn();
            waitingMinutesColumn = new DataGridViewTextBoxColumn();
            waitingTitleLabel = new Label();
            headerPanel.SuspendLayout();
            sidebarPanel.SuspendLayout();
            contentPanel.SuspendLayout();
            contentLayout.SuspendLayout();
            cardsLayout.SuspendLayout();
            todayCardPanel.SuspendLayout();
            waitingCardPanel.SuspendLayout();
            inProgressCardPanel.SuspendLayout();
            completedCardPanel.SuspendLayout();
            mainLayout.SuspendLayout();
            appointmentsPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)appointmentsGrid).BeginInit();
            actionsPanel.SuspendLayout();
            waitingPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)waitingGrid).BeginInit();
            SuspendLayout();
            //
            // headerPanel
            //
            headerPanel.BackColor = Color.FromArgb(35, 83, 125);
            headerPanel.Controls.Add(roleLabel);
            headerPanel.Controls.Add(titleLabel);
            headerPanel.Dock = DockStyle.Top;
            headerPanel.Location = new Point(0, 0);
            headerPanel.Name = "headerPanel";
            headerPanel.Padding = new Padding(20, 0, 20, 0);
            headerPanel.Size = new Size(1100, 64);
            headerPanel.TabIndex = 2;
            //
            // roleLabel
            //
            roleLabel.Dock = DockStyle.Right;
            roleLabel.Font = new Font("Segoe UI", 10F);
            roleLabel.ForeColor = Color.White;
            roleLabel.Location = new Point(660, 0);
            roleLabel.Name = "roleLabel";
            roleLabel.Size = new Size(420, 64);
            roleLabel.TabIndex = 1;
            roleLabel.Text = "Provider";
            roleLabel.TextAlign = ContentAlignment.MiddleRight;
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
            titleLabel.Text = "Today's Queue";
            titleLabel.TextAlign = ContentAlignment.MiddleLeft;
            //
            // sidebarPanel
            //
            sidebarPanel.BackColor = Color.FromArgb(25, 63, 96);
            sidebarPanel.Controls.Add(logoutButton);
            sidebarPanel.Controls.Add(noteButton);
            sidebarPanel.Controls.Add(scheduleButton);
            sidebarPanel.Controls.Add(queueButton);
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
            logoutButton.TabIndex = 3;
            logoutButton.Text = "Log out";
            logoutButton.UseVisualStyleBackColor = false;
            //
            // noteButton
            //
            noteButton.BackColor = Color.FromArgb(25, 63, 96);
            noteButton.Dock = DockStyle.Top;
            noteButton.FlatAppearance.BorderSize = 0;
            noteButton.FlatStyle = FlatStyle.Flat;
            noteButton.Font = new Font("Segoe UI", 10F);
            noteButton.ForeColor = Color.White;
            noteButton.Location = new Point(0, 116);
            noteButton.Name = "noteButton";
            noteButton.Padding = new Padding(16, 0, 0, 0);
            noteButton.Size = new Size(220, 52);
            noteButton.TabIndex = 2;
            noteButton.Text = "Visit Notes";
            noteButton.TextAlign = ContentAlignment.MiddleLeft;
            noteButton.UseVisualStyleBackColor = false;
            //
            // scheduleButton
            //
            scheduleButton.BackColor = Color.FromArgb(25, 63, 96);
            scheduleButton.Dock = DockStyle.Top;
            scheduleButton.FlatAppearance.BorderSize = 0;
            scheduleButton.FlatStyle = FlatStyle.Flat;
            scheduleButton.Font = new Font("Segoe UI", 10F);
            scheduleButton.ForeColor = Color.White;
            scheduleButton.Location = new Point(0, 64);
            scheduleButton.Name = "scheduleButton";
            scheduleButton.Padding = new Padding(16, 0, 0, 0);
            scheduleButton.Size = new Size(220, 52);
            scheduleButton.TabIndex = 1;
            scheduleButton.Text = "My Schedule";
            scheduleButton.TextAlign = ContentAlignment.MiddleLeft;
            scheduleButton.UseVisualStyleBackColor = false;
            //
            // queueButton
            //
            queueButton.BackColor = Color.FromArgb(35, 83, 125);
            queueButton.Dock = DockStyle.Top;
            queueButton.FlatAppearance.BorderSize = 0;
            queueButton.FlatStyle = FlatStyle.Flat;
            queueButton.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            queueButton.ForeColor = Color.White;
            queueButton.Location = new Point(0, 12);
            queueButton.Name = "queueButton";
            queueButton.Padding = new Padding(16, 0, 0, 0);
            queueButton.Size = new Size(220, 52);
            queueButton.TabIndex = 0;
            queueButton.Text = "Today's Queue";
            queueButton.TextAlign = ContentAlignment.MiddleLeft;
            queueButton.UseVisualStyleBackColor = false;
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
            contentLayout.Controls.Add(mainLayout, 0, 1);
            contentLayout.Dock = DockStyle.Fill;
            contentLayout.Location = new Point(16, 16);
            contentLayout.Name = "contentLayout";
            contentLayout.RowCount = 2;
            contentLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 104F));
            contentLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            contentLayout.Size = new Size(848, 564);
            contentLayout.TabIndex = 0;
            //
            // cardsLayout
            //
            cardsLayout.ColumnCount = 4;
            cardsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            cardsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            cardsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            cardsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            cardsLayout.Controls.Add(todayCardPanel, 0, 0);
            cardsLayout.Controls.Add(waitingCardPanel, 1, 0);
            cardsLayout.Controls.Add(inProgressCardPanel, 2, 0);
            cardsLayout.Controls.Add(completedCardPanel, 3, 0);
            cardsLayout.Dock = DockStyle.Fill;
            cardsLayout.Location = new Point(0, 0);
            cardsLayout.Margin = new Padding(0);
            cardsLayout.Name = "cardsLayout";
            cardsLayout.RowCount = 1;
            cardsLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            cardsLayout.Size = new Size(848, 104);
            cardsLayout.TabIndex = 0;
            //
            // todayCardPanel
            //
            todayCardPanel.BackColor = Color.White;
            todayCardPanel.BorderStyle = BorderStyle.FixedSingle;
            todayCardPanel.Controls.Add(todayCountLabel);
            todayCardPanel.Controls.Add(todayCaptionLabel);
            todayCardPanel.Dock = DockStyle.Fill;
            todayCardPanel.Location = new Point(0, 0);
            todayCardPanel.Margin = new Padding(0, 0, 12, 12);
            todayCardPanel.Name = "todayCardPanel";
            todayCardPanel.Size = new Size(200, 92);
            todayCardPanel.TabIndex = 0;
            //
            // todayCountLabel
            //
            todayCountLabel.Dock = DockStyle.Fill;
            todayCountLabel.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            todayCountLabel.ForeColor = Color.FromArgb(0, 55, 105);
            todayCountLabel.Location = new Point(0, 0);
            todayCountLabel.Name = "todayCountLabel";
            todayCountLabel.Padding = new Padding(14, 0, 0, 0);
            todayCountLabel.Size = new Size(198, 58);
            todayCountLabel.TabIndex = 0;
            todayCountLabel.Text = "-";
            todayCountLabel.TextAlign = ContentAlignment.MiddleLeft;
            //
            // todayCaptionLabel
            //
            todayCaptionLabel.Dock = DockStyle.Bottom;
            todayCaptionLabel.ForeColor = Color.FromArgb(96, 108, 122);
            todayCaptionLabel.Location = new Point(0, 58);
            todayCaptionLabel.Name = "todayCaptionLabel";
            todayCaptionLabel.Padding = new Padding(16, 0, 0, 8);
            todayCaptionLabel.Size = new Size(198, 32);
            todayCaptionLabel.TabIndex = 1;
            todayCaptionLabel.Text = "Appointments today";
            //
            // waitingCardPanel
            //
            waitingCardPanel.BackColor = Color.White;
            waitingCardPanel.BorderStyle = BorderStyle.FixedSingle;
            waitingCardPanel.Controls.Add(waitingCountLabel);
            waitingCardPanel.Controls.Add(waitingCaptionLabel);
            waitingCardPanel.Dock = DockStyle.Fill;
            waitingCardPanel.Location = new Point(212, 0);
            waitingCardPanel.Margin = new Padding(0, 0, 12, 12);
            waitingCardPanel.Name = "waitingCardPanel";
            waitingCardPanel.Size = new Size(200, 92);
            waitingCardPanel.TabIndex = 1;
            //
            // waitingCountLabel
            //
            waitingCountLabel.Dock = DockStyle.Fill;
            waitingCountLabel.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            waitingCountLabel.ForeColor = Color.FromArgb(0, 130, 120);
            waitingCountLabel.Location = new Point(0, 0);
            waitingCountLabel.Name = "waitingCountLabel";
            waitingCountLabel.Padding = new Padding(14, 0, 0, 0);
            waitingCountLabel.Size = new Size(198, 58);
            waitingCountLabel.TabIndex = 0;
            waitingCountLabel.Text = "-";
            waitingCountLabel.TextAlign = ContentAlignment.MiddleLeft;
            //
            // waitingCaptionLabel
            //
            waitingCaptionLabel.Dock = DockStyle.Bottom;
            waitingCaptionLabel.ForeColor = Color.FromArgb(96, 108, 122);
            waitingCaptionLabel.Location = new Point(0, 58);
            waitingCaptionLabel.Name = "waitingCaptionLabel";
            waitingCaptionLabel.Padding = new Padding(16, 0, 0, 8);
            waitingCaptionLabel.Size = new Size(198, 32);
            waitingCaptionLabel.TabIndex = 1;
            waitingCaptionLabel.Text = "Patients waiting";
            //
            // inProgressCardPanel
            //
            inProgressCardPanel.BackColor = Color.White;
            inProgressCardPanel.BorderStyle = BorderStyle.FixedSingle;
            inProgressCardPanel.Controls.Add(inProgressCountLabel);
            inProgressCardPanel.Controls.Add(inProgressCaptionLabel);
            inProgressCardPanel.Dock = DockStyle.Fill;
            inProgressCardPanel.Location = new Point(424, 0);
            inProgressCardPanel.Margin = new Padding(0, 0, 12, 12);
            inProgressCardPanel.Name = "inProgressCardPanel";
            inProgressCardPanel.Size = new Size(200, 92);
            inProgressCardPanel.TabIndex = 2;
            //
            // inProgressCountLabel
            //
            inProgressCountLabel.Dock = DockStyle.Fill;
            inProgressCountLabel.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            inProgressCountLabel.ForeColor = Color.FromArgb(112, 47, 145);
            inProgressCountLabel.Location = new Point(0, 0);
            inProgressCountLabel.Name = "inProgressCountLabel";
            inProgressCountLabel.Padding = new Padding(14, 0, 0, 0);
            inProgressCountLabel.Size = new Size(198, 58);
            inProgressCountLabel.TabIndex = 0;
            inProgressCountLabel.Text = "-";
            inProgressCountLabel.TextAlign = ContentAlignment.MiddleLeft;
            //
            // inProgressCaptionLabel
            //
            inProgressCaptionLabel.Dock = DockStyle.Bottom;
            inProgressCaptionLabel.ForeColor = Color.FromArgb(96, 108, 122);
            inProgressCaptionLabel.Location = new Point(0, 58);
            inProgressCaptionLabel.Name = "inProgressCaptionLabel";
            inProgressCaptionLabel.Padding = new Padding(16, 0, 0, 8);
            inProgressCaptionLabel.Size = new Size(198, 32);
            inProgressCaptionLabel.TabIndex = 1;
            inProgressCaptionLabel.Text = "In consultation";
            //
            // completedCardPanel
            //
            completedCardPanel.BackColor = Color.White;
            completedCardPanel.BorderStyle = BorderStyle.FixedSingle;
            completedCardPanel.Controls.Add(completedCountLabel);
            completedCardPanel.Controls.Add(completedCaptionLabel);
            completedCardPanel.Dock = DockStyle.Fill;
            completedCardPanel.Location = new Point(636, 0);
            completedCardPanel.Margin = new Padding(0, 0, 0, 12);
            completedCardPanel.Name = "completedCardPanel";
            completedCardPanel.Size = new Size(212, 92);
            completedCardPanel.TabIndex = 3;
            //
            // completedCountLabel
            //
            completedCountLabel.Dock = DockStyle.Fill;
            completedCountLabel.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            completedCountLabel.ForeColor = Color.FromArgb(48, 125, 62);
            completedCountLabel.Location = new Point(0, 0);
            completedCountLabel.Name = "completedCountLabel";
            completedCountLabel.Padding = new Padding(14, 0, 0, 0);
            completedCountLabel.Size = new Size(210, 58);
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
            completedCaptionLabel.Size = new Size(210, 32);
            completedCaptionLabel.TabIndex = 1;
            completedCaptionLabel.Text = "Visits completed";
            //
            // mainLayout
            //
            mainLayout.ColumnCount = 2;
            mainLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 64F));
            mainLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 36F));
            mainLayout.Controls.Add(appointmentsPanel, 0, 0);
            mainLayout.Controls.Add(waitingPanel, 1, 0);
            mainLayout.Dock = DockStyle.Fill;
            mainLayout.Location = new Point(0, 104);
            mainLayout.Margin = new Padding(0);
            mainLayout.Name = "mainLayout";
            mainLayout.RowCount = 1;
            mainLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            mainLayout.Size = new Size(848, 460);
            mainLayout.TabIndex = 1;
            //
            // appointmentsPanel
            //
            appointmentsPanel.BackColor = Color.White;
            appointmentsPanel.BorderStyle = BorderStyle.FixedSingle;
            appointmentsPanel.Controls.Add(appointmentsGrid);
            appointmentsPanel.Controls.Add(actionsPanel);
            appointmentsPanel.Controls.Add(statusLabel);
            appointmentsPanel.Controls.Add(appointmentsTitleLabel);
            appointmentsPanel.Dock = DockStyle.Fill;
            appointmentsPanel.Location = new Point(0, 0);
            appointmentsPanel.Margin = new Padding(0, 0, 12, 0);
            appointmentsPanel.Name = "appointmentsPanel";
            appointmentsPanel.Padding = new Padding(14, 8, 14, 10);
            appointmentsPanel.Size = new Size(530, 460);
            appointmentsPanel.TabIndex = 0;
            //
            // appointmentsGrid
            //
            appointmentsGrid.AllowUserToAddRows = false;
            appointmentsGrid.AllowUserToDeleteRows = false;
            appointmentsGrid.AllowUserToResizeRows = false;
            appointmentsGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            appointmentsGrid.BackgroundColor = Color.White;
            appointmentsGrid.BorderStyle = BorderStyle.None;
            appointmentsGrid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            appointmentsGrid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            headerStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            headerStyle.BackColor = Color.FromArgb(218, 228, 238);
            headerStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            headerStyle.ForeColor = Color.FromArgb(0, 35, 70);
            headerStyle.SelectionBackColor = Color.FromArgb(218, 228, 238);
            headerStyle.SelectionForeColor = Color.FromArgb(0, 35, 70);
            appointmentsGrid.ColumnHeadersDefaultCellStyle = headerStyle;
            appointmentsGrid.ColumnHeadersHeight = 34;
            appointmentsGrid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            appointmentsGrid.Columns.AddRange(new DataGridViewColumn[] { timeColumn, patientColumn, typeColumn, reasonColumn, statusColumn });
            cellStyle.BackColor = Color.White;
            cellStyle.Font = new Font("Segoe UI", 9F);
            cellStyle.ForeColor = Color.FromArgb(0, 55, 105);
            cellStyle.SelectionBackColor = Color.FromArgb(207, 224, 240);
            cellStyle.SelectionForeColor = Color.FromArgb(0, 35, 70);
            appointmentsGrid.DefaultCellStyle = cellStyle;
            appointmentsGrid.Dock = DockStyle.Fill;
            appointmentsGrid.EnableHeadersVisualStyles = false;
            appointmentsGrid.GridColor = Color.FromArgb(220, 226, 232);
            appointmentsGrid.Location = new Point(14, 38);
            appointmentsGrid.MultiSelect = false;
            appointmentsGrid.Name = "appointmentsGrid";
            appointmentsGrid.ReadOnly = true;
            appointmentsGrid.RowHeadersVisible = false;
            appointmentsGrid.RowHeadersWidth = 51;
            appointmentsGrid.RowTemplate.Height = 30;
            appointmentsGrid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            appointmentsGrid.Size = new Size(500, 330);
            appointmentsGrid.TabIndex = 1;
            //
            // timeColumn
            //
            timeColumn.FillWeight = 60F;
            timeColumn.HeaderText = "Time";
            timeColumn.MinimumWidth = 6;
            timeColumn.Name = "timeColumn";
            timeColumn.ReadOnly = true;
            //
            // patientColumn
            //
            patientColumn.FillWeight = 120F;
            patientColumn.HeaderText = "Patient";
            patientColumn.MinimumWidth = 6;
            patientColumn.Name = "patientColumn";
            patientColumn.ReadOnly = true;
            //
            // typeColumn
            //
            typeColumn.HeaderText = "Type";
            typeColumn.MinimumWidth = 6;
            typeColumn.Name = "typeColumn";
            typeColumn.ReadOnly = true;
            //
            // reasonColumn
            //
            reasonColumn.HeaderText = "Reason";
            reasonColumn.MinimumWidth = 6;
            reasonColumn.Name = "reasonColumn";
            reasonColumn.ReadOnly = true;
            //
            // statusColumn
            //
            statusColumn.FillWeight = 80F;
            statusColumn.HeaderText = "Status";
            statusColumn.MinimumWidth = 6;
            statusColumn.Name = "statusColumn";
            statusColumn.ReadOnly = true;
            //
            // actionsPanel
            //
            actionsPanel.Controls.Add(startVisitButton);
            actionsPanel.Controls.Add(openNoteButton);
            actionsPanel.Controls.Add(refreshButton);
            actionsPanel.Dock = DockStyle.Bottom;
            actionsPanel.Location = new Point(14, 368);
            actionsPanel.Name = "actionsPanel";
            actionsPanel.Padding = new Padding(0, 8, 0, 0);
            actionsPanel.Size = new Size(500, 52);
            actionsPanel.TabIndex = 2;
            actionsPanel.WrapContents = false;
            //
            // startVisitButton
            //
            startVisitButton.BackColor = Color.FromArgb(35, 83, 125);
            startVisitButton.FlatAppearance.BorderSize = 0;
            startVisitButton.FlatStyle = FlatStyle.Flat;
            startVisitButton.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            startVisitButton.ForeColor = Color.White;
            startVisitButton.Location = new Point(0, 8);
            startVisitButton.Margin = new Padding(0, 0, 8, 0);
            startVisitButton.Name = "startVisitButton";
            startVisitButton.Size = new Size(120, 38);
            startVisitButton.TabIndex = 0;
            startVisitButton.Text = "Start visit";
            startVisitButton.UseVisualStyleBackColor = false;
            //
            // openNoteButton
            //
            openNoteButton.BackColor = Color.White;
            openNoteButton.FlatAppearance.BorderColor = Color.FromArgb(200, 210, 222);
            openNoteButton.FlatStyle = FlatStyle.Flat;
            openNoteButton.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            openNoteButton.ForeColor = Color.FromArgb(0, 55, 105);
            openNoteButton.Location = new Point(128, 8);
            openNoteButton.Margin = new Padding(0, 0, 8, 0);
            openNoteButton.Name = "openNoteButton";
            openNoteButton.Size = new Size(150, 38);
            openNoteButton.TabIndex = 1;
            openNoteButton.Text = "Open visit note";
            openNoteButton.UseVisualStyleBackColor = false;
            //
            // refreshButton
            //
            refreshButton.BackColor = Color.White;
            refreshButton.FlatAppearance.BorderColor = Color.FromArgb(200, 210, 222);
            refreshButton.FlatStyle = FlatStyle.Flat;
            refreshButton.ForeColor = Color.FromArgb(0, 55, 105);
            refreshButton.Location = new Point(286, 8);
            refreshButton.Margin = new Padding(0);
            refreshButton.Name = "refreshButton";
            refreshButton.Size = new Size(90, 38);
            refreshButton.TabIndex = 2;
            refreshButton.Text = "Refresh";
            refreshButton.UseVisualStyleBackColor = false;
            //
            // statusLabel
            //
            statusLabel.Dock = DockStyle.Bottom;
            statusLabel.ForeColor = Color.FromArgb(96, 108, 122);
            statusLabel.Location = new Point(14, 420);
            statusLabel.Name = "statusLabel";
            statusLabel.Size = new Size(500, 28);
            statusLabel.TabIndex = 3;
            statusLabel.Text = "Select a checked-in patient and press Start visit.";
            statusLabel.TextAlign = ContentAlignment.MiddleLeft;
            //
            // appointmentsTitleLabel
            //
            appointmentsTitleLabel.Dock = DockStyle.Top;
            appointmentsTitleLabel.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            appointmentsTitleLabel.ForeColor = Color.FromArgb(0, 55, 105);
            appointmentsTitleLabel.Location = new Point(14, 8);
            appointmentsTitleLabel.Name = "appointmentsTitleLabel";
            appointmentsTitleLabel.Size = new Size(500, 30);
            appointmentsTitleLabel.TabIndex = 0;
            appointmentsTitleLabel.Text = "My appointments today";
            appointmentsTitleLabel.TextAlign = ContentAlignment.MiddleLeft;
            //
            // waitingPanel
            //
            waitingPanel.BackColor = Color.White;
            waitingPanel.BorderStyle = BorderStyle.FixedSingle;
            waitingPanel.Controls.Add(waitingGrid);
            waitingPanel.Controls.Add(waitingTitleLabel);
            waitingPanel.Dock = DockStyle.Fill;
            waitingPanel.Location = new Point(542, 0);
            waitingPanel.Margin = new Padding(0);
            waitingPanel.Name = "waitingPanel";
            waitingPanel.Padding = new Padding(14, 8, 14, 10);
            waitingPanel.Size = new Size(306, 460);
            waitingPanel.TabIndex = 1;
            //
            // waitingGrid
            //
            waitingGrid.AllowUserToAddRows = false;
            waitingGrid.AllowUserToDeleteRows = false;
            waitingGrid.AllowUserToResizeRows = false;
            waitingGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            waitingGrid.BackgroundColor = Color.White;
            waitingGrid.BorderStyle = BorderStyle.None;
            waitingGrid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            waitingGrid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            waitingHeaderStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            waitingHeaderStyle.BackColor = Color.FromArgb(218, 228, 238);
            waitingHeaderStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            waitingHeaderStyle.ForeColor = Color.FromArgb(0, 35, 70);
            waitingHeaderStyle.SelectionBackColor = Color.FromArgb(218, 228, 238);
            waitingHeaderStyle.SelectionForeColor = Color.FromArgb(0, 35, 70);
            waitingGrid.ColumnHeadersDefaultCellStyle = waitingHeaderStyle;
            waitingGrid.ColumnHeadersHeight = 34;
            waitingGrid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            waitingGrid.Columns.AddRange(new DataGridViewColumn[] { waitingPatientColumn, waitingArrivedColumn, waitingMinutesColumn });
            waitingCellStyle.BackColor = Color.White;
            waitingCellStyle.Font = new Font("Segoe UI", 9F);
            waitingCellStyle.ForeColor = Color.FromArgb(0, 55, 105);
            waitingCellStyle.SelectionBackColor = Color.FromArgb(207, 224, 240);
            waitingCellStyle.SelectionForeColor = Color.FromArgb(0, 35, 70);
            waitingGrid.DefaultCellStyle = waitingCellStyle;
            waitingGrid.Dock = DockStyle.Fill;
            waitingGrid.EnableHeadersVisualStyles = false;
            waitingGrid.GridColor = Color.FromArgb(220, 226, 232);
            waitingGrid.Location = new Point(14, 38);
            waitingGrid.MultiSelect = false;
            waitingGrid.Name = "waitingGrid";
            waitingGrid.ReadOnly = true;
            waitingGrid.RowHeadersVisible = false;
            waitingGrid.RowHeadersWidth = 51;
            waitingGrid.RowTemplate.Height = 30;
            waitingGrid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            waitingGrid.Size = new Size(276, 410);
            waitingGrid.TabIndex = 1;
            waitingGrid.TabStop = false;
            //
            // waitingPatientColumn
            //
            waitingPatientColumn.FillWeight = 140F;
            waitingPatientColumn.HeaderText = "Patient";
            waitingPatientColumn.MinimumWidth = 6;
            waitingPatientColumn.Name = "waitingPatientColumn";
            waitingPatientColumn.ReadOnly = true;
            //
            // waitingArrivedColumn
            //
            waitingArrivedColumn.FillWeight = 80F;
            waitingArrivedColumn.HeaderText = "Arrived";
            waitingArrivedColumn.MinimumWidth = 6;
            waitingArrivedColumn.Name = "waitingArrivedColumn";
            waitingArrivedColumn.ReadOnly = true;
            //
            // waitingMinutesColumn
            //
            waitingMinutesColumn.FillWeight = 60F;
            waitingMinutesColumn.HeaderText = "Waiting";
            waitingMinutesColumn.MinimumWidth = 6;
            waitingMinutesColumn.Name = "waitingMinutesColumn";
            waitingMinutesColumn.ReadOnly = true;
            //
            // waitingTitleLabel
            //
            waitingTitleLabel.Dock = DockStyle.Top;
            waitingTitleLabel.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            waitingTitleLabel.ForeColor = Color.FromArgb(0, 55, 105);
            waitingTitleLabel.Location = new Point(14, 8);
            waitingTitleLabel.Name = "waitingTitleLabel";
            waitingTitleLabel.Size = new Size(276, 30);
            waitingTitleLabel.TabIndex = 0;
            waitingTitleLabel.Text = "Waiting room";
            waitingTitleLabel.TextAlign = ContentAlignment.MiddleLeft;
            //
            // providerDashboard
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
            Name = "providerDashboard";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Family Care Clinic | Provider Dashboard";
            headerPanel.ResumeLayout(false);
            sidebarPanel.ResumeLayout(false);
            contentPanel.ResumeLayout(false);
            contentLayout.ResumeLayout(false);
            cardsLayout.ResumeLayout(false);
            todayCardPanel.ResumeLayout(false);
            waitingCardPanel.ResumeLayout(false);
            inProgressCardPanel.ResumeLayout(false);
            completedCardPanel.ResumeLayout(false);
            mainLayout.ResumeLayout(false);
            appointmentsPanel.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)appointmentsGrid).EndInit();
            actionsPanel.ResumeLayout(false);
            waitingPanel.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)waitingGrid).EndInit();
            ResumeLayout(false);
        }

        #endregion
    }
}

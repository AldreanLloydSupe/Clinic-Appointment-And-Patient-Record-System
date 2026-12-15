using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace Clinic_Appoinment_And_Patient_Record_System.Admin
{
    partial class adminReports
    {
        private IContainer components = null;
        private Panel sidebarPanel;
        private Panel brandPanel;
        private Panel profilePanel;
        private Panel mainPanel;
        private Panel headerPanel;
        private Panel contentPanel;
        private Panel filterPanel;
        private Panel appointmentsPanel;
        private Panel cancellationsPanel;
        private Panel billingPanel;
        private Panel visitsPanel;
        private FlowLayoutPanel navigationPanel;
        private TableLayoutPanel contentLayout;
        private TableLayoutPanel reportsLayout;
        private TableLayoutPanel filterLayout;
        private FlowLayoutPanel filterActionsPanel;
        private TableLayoutPanel cancellationChartLayout;
        private Label clinicNameLabel;
        private Label pageTitleLabel;
        private Label dateLabel;
        private Label adminNameLabel;
        private Label roleLabel;
        private Label filtersTitleLabel;
        private Label fromLabel;
        private Label toLabel;
        private Label providerLabel;
        private Label appointmentsTitleLabel;
        private Label cancellationsTitleLabel;
        private Label billingTitleLabel;
        private Label visitsTitleLabel;
        private Button dashboardButton;
        private Button usersButton;
        private Button providersButton;
        private Button settingsButton;
        private Button reportsButton;
        private Button accessLogButton;
        private Button logoutButton;
        private Button runButton;
        private Button exportCsvButton;
        private Button exportPdfButton;
        private DateTimePicker fromDatePicker;
        private DateTimePicker toDatePicker;
        private ComboBox providerComboBox;
        private DataGridView appointmentsGrid;
        private DataGridView billingGrid;
        private DataGridView visitsGrid;
        private Label mondayLabel;
        private Label tuesdayLabel;
        private Label wednesdayLabel;
        private Label thursdayLabel;
        private Label fridayLabel;
        private Label saturdayLabel;
        private Label sundayLabel;
        private Label mondayCountLabel;
        private Label tuesdayCountLabel;
        private Label wednesdayCountLabel;
        private Label thursdayCountLabel;
        private Label fridayCountLabel;
        private Label saturdayCountLabel;
        private Label sundayCountLabel;
        private ProgressBar mondayBar;
        private ProgressBar tuesdayBar;
        private ProgressBar wednesdayBar;
        private ProgressBar thursdayBar;
        private ProgressBar fridayBar;
        private ProgressBar saturdayBar;
        private ProgressBar sundayBar;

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
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle4 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle5 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle6 = new DataGridViewCellStyle();
            sidebarPanel = new Panel();
            navigationPanel = new FlowLayoutPanel();
            dashboardButton = new Button();
            usersButton = new Button();
            providersButton = new Button();
            settingsButton = new Button();
            reportsButton = new Button();
            accessLogButton = new Button();
            profilePanel = new Panel();
            logoutButton = new Button();
            roleLabel = new Label();
            adminNameLabel = new Label();
            brandPanel = new Panel();
            clinicNameLabel = new Label();
            mainPanel = new Panel();
            contentPanel = new Panel();
            contentLayout = new TableLayoutPanel();
            filterPanel = new Panel();
            filterLayout = new TableLayoutPanel();
            filtersTitleLabel = new Label();
            filterActionsPanel = new FlowLayoutPanel();
            exportPdfButton = new Button();
            exportCsvButton = new Button();
            runButton = new Button();
            fromLabel = new Label();
            fromDatePicker = new DateTimePicker();
            toLabel = new Label();
            toDatePicker = new DateTimePicker();
            providerLabel = new Label();
            providerComboBox = new ComboBox();
            reportsLayout = new TableLayoutPanel();
            appointmentsPanel = new Panel();
            appointmentsGrid = new DataGridView();
            dataGridViewTextBoxColumn9 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn10 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn11 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn12 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn13 = new DataGridViewTextBoxColumn();
            appointmentsTitleLabel = new Label();
            cancellationsPanel = new Panel();
            cancellationChartLayout = new TableLayoutPanel();
            mondayLabel = new Label();
            mondayBar = new ProgressBar();
            mondayCountLabel = new Label();
            tuesdayLabel = new Label();
            tuesdayBar = new ProgressBar();
            tuesdayCountLabel = new Label();
            wednesdayLabel = new Label();
            wednesdayBar = new ProgressBar();
            wednesdayCountLabel = new Label();
            thursdayLabel = new Label();
            thursdayBar = new ProgressBar();
            thursdayCountLabel = new Label();
            fridayLabel = new Label();
            fridayBar = new ProgressBar();
            fridayCountLabel = new Label();
            saturdayLabel = new Label();
            saturdayBar = new ProgressBar();
            saturdayCountLabel = new Label();
            sundayLabel = new Label();
            sundayBar = new ProgressBar();
            sundayCountLabel = new Label();
            cancellationsTitleLabel = new Label();
            billingPanel = new Panel();
            billingGrid = new DataGridView();
            dataGridViewTextBoxColumn1 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn2 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn3 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn4 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn5 = new DataGridViewTextBoxColumn();
            billingTitleLabel = new Label();
            visitsPanel = new Panel();
            visitsGrid = new DataGridView();
            dataGridViewTextBoxColumn6 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn7 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn8 = new DataGridViewTextBoxColumn();
            visitsTitleLabel = new Label();
            headerPanel = new Panel();
            dateLabel = new Label();
            pageTitleLabel = new Label();
            sidebarPanel.SuspendLayout();
            navigationPanel.SuspendLayout();
            profilePanel.SuspendLayout();
            brandPanel.SuspendLayout();
            mainPanel.SuspendLayout();
            contentPanel.SuspendLayout();
            contentLayout.SuspendLayout();
            filterPanel.SuspendLayout();
            filterLayout.SuspendLayout();
            filterActionsPanel.SuspendLayout();
            reportsLayout.SuspendLayout();
            appointmentsPanel.SuspendLayout();
            ((ISupportInitialize)appointmentsGrid).BeginInit();
            cancellationsPanel.SuspendLayout();
            cancellationChartLayout.SuspendLayout();
            billingPanel.SuspendLayout();
            ((ISupportInitialize)billingGrid).BeginInit();
            visitsPanel.SuspendLayout();
            ((ISupportInitialize)visitsGrid).BeginInit();
            headerPanel.SuspendLayout();
            SuspendLayout();
            // 
            // sidebarPanel
            // 
            sidebarPanel.BackColor = Color.FromArgb(22, 52, 80);
            sidebarPanel.Controls.Add(navigationPanel);
            sidebarPanel.Controls.Add(profilePanel);
            sidebarPanel.Controls.Add(brandPanel);
            sidebarPanel.Dock = DockStyle.Left;
            sidebarPanel.Location = new Point(0, 0);
            sidebarPanel.Margin = new Padding(3, 4, 3, 4);
            sidebarPanel.Name = "sidebarPanel";
            sidebarPanel.Size = new Size(247, 780);
            sidebarPanel.TabIndex = 1;
            // 
            // navigationPanel
            // 
            navigationPanel.BackColor = Color.FromArgb(22, 52, 80);
            navigationPanel.Controls.Add(dashboardButton);
            navigationPanel.Controls.Add(usersButton);
            navigationPanel.Controls.Add(providersButton);
            navigationPanel.Controls.Add(settingsButton);
            navigationPanel.Controls.Add(reportsButton);
            navigationPanel.Controls.Add(accessLogButton);
            navigationPanel.Dock = DockStyle.Top;
            navigationPanel.FlowDirection = FlowDirection.TopDown;
            navigationPanel.Location = new Point(0, 109);
            navigationPanel.Margin = new Padding(3, 4, 3, 4);
            navigationPanel.Name = "navigationPanel";
            navigationPanel.Size = new Size(247, 432);
            navigationPanel.TabIndex = 0;
            navigationPanel.WrapContents = false;
            // 
            // dashboardButton
            // 
            dashboardButton.BackColor = Color.FromArgb(22, 52, 80);
            dashboardButton.FlatAppearance.BorderSize = 0;
            dashboardButton.FlatStyle = FlatStyle.Flat;
            dashboardButton.Font = new Font("Segoe UI", 10F);
            dashboardButton.ForeColor = Color.White;
            dashboardButton.Location = new Point(0, 4);
            dashboardButton.Margin = new Padding(0, 4, 0, 4);
            dashboardButton.Name = "dashboardButton";
            dashboardButton.Size = new Size(247, 64);
            dashboardButton.TabIndex = 0;
            dashboardButton.Text = "   Dashboard";
            dashboardButton.TextAlign = ContentAlignment.MiddleLeft;
            dashboardButton.UseVisualStyleBackColor = false;
            // 
            // usersButton
            // 
            usersButton.BackColor = Color.FromArgb(22, 52, 80);
            usersButton.FlatAppearance.BorderSize = 0;
            usersButton.FlatStyle = FlatStyle.Flat;
            usersButton.Font = new Font("Segoe UI", 10F);
            usersButton.ForeColor = Color.White;
            usersButton.Location = new Point(0, 76);
            usersButton.Margin = new Padding(0, 4, 0, 4);
            usersButton.Name = "usersButton";
            usersButton.Size = new Size(247, 64);
            usersButton.TabIndex = 1;
            usersButton.Text = "   Users";
            usersButton.TextAlign = ContentAlignment.MiddleLeft;
            usersButton.UseVisualStyleBackColor = false;
            // 
            // providersButton
            // 
            providersButton.BackColor = Color.FromArgb(22, 52, 80);
            providersButton.FlatAppearance.BorderSize = 0;
            providersButton.FlatStyle = FlatStyle.Flat;
            providersButton.Font = new Font("Segoe UI", 10F);
            providersButton.ForeColor = Color.White;
            providersButton.Location = new Point(0, 148);
            providersButton.Margin = new Padding(0, 4, 0, 4);
            providersButton.Name = "providersButton";
            providersButton.Size = new Size(247, 64);
            providersButton.TabIndex = 2;
            providersButton.Text = "   Providers";
            providersButton.TextAlign = ContentAlignment.MiddleLeft;
            providersButton.UseVisualStyleBackColor = false;
            // 
            // settingsButton
            // 
            settingsButton.BackColor = Color.FromArgb(22, 52, 80);
            settingsButton.FlatAppearance.BorderSize = 0;
            settingsButton.FlatStyle = FlatStyle.Flat;
            settingsButton.Font = new Font("Segoe UI", 10F);
            settingsButton.ForeColor = Color.White;
            settingsButton.Location = new Point(0, 220);
            settingsButton.Margin = new Padding(0, 4, 0, 4);
            settingsButton.Name = "settingsButton";
            settingsButton.Size = new Size(247, 64);
            settingsButton.TabIndex = 3;
            settingsButton.Text = "   Settings";
            settingsButton.TextAlign = ContentAlignment.MiddleLeft;
            settingsButton.UseVisualStyleBackColor = false;
            // 
            // reportsButton
            // 
            reportsButton.BackColor = Color.FromArgb(0, 137, 125);
            reportsButton.FlatAppearance.BorderSize = 0;
            reportsButton.FlatStyle = FlatStyle.Flat;
            reportsButton.Font = new Font("Segoe UI", 10F);
            reportsButton.ForeColor = Color.White;
            reportsButton.Location = new Point(0, 292);
            reportsButton.Margin = new Padding(0, 4, 0, 4);
            reportsButton.Name = "reportsButton";
            reportsButton.Size = new Size(247, 64);
            reportsButton.TabIndex = 4;
            reportsButton.Text = "   Reports";
            reportsButton.TextAlign = ContentAlignment.MiddleLeft;
            reportsButton.UseVisualStyleBackColor = false;
            // 
            // accessLogButton
            // 
            accessLogButton.BackColor = Color.FromArgb(22, 52, 80);
            accessLogButton.FlatAppearance.BorderSize = 0;
            accessLogButton.FlatStyle = FlatStyle.Flat;
            accessLogButton.Font = new Font("Segoe UI", 10F);
            accessLogButton.ForeColor = Color.White;
            accessLogButton.Location = new Point(0, 364);
            accessLogButton.Margin = new Padding(0, 4, 0, 4);
            accessLogButton.Name = "accessLogButton";
            accessLogButton.Size = new Size(247, 64);
            accessLogButton.TabIndex = 5;
            accessLogButton.Text = "   Access Log";
            accessLogButton.TextAlign = ContentAlignment.MiddleLeft;
            accessLogButton.UseVisualStyleBackColor = false;
            // 
            // profilePanel
            // 
            profilePanel.BackColor = Color.FromArgb(22, 52, 80);
            profilePanel.Controls.Add(logoutButton);
            profilePanel.Controls.Add(roleLabel);
            profilePanel.Controls.Add(adminNameLabel);
            profilePanel.Dock = DockStyle.Bottom;
            profilePanel.Location = new Point(0, 641);
            profilePanel.Margin = new Padding(3, 4, 3, 4);
            profilePanel.Name = "profilePanel";
            profilePanel.Padding = new Padding(23, 11, 23, 19);
            profilePanel.Size = new Size(247, 139);
            profilePanel.TabIndex = 1;
            // 
            // logoutButton
            // 
            logoutButton.BackColor = Color.FromArgb(42, 77, 108);
            logoutButton.Dock = DockStyle.Bottom;
            logoutButton.FlatAppearance.BorderSize = 0;
            logoutButton.FlatStyle = FlatStyle.Flat;
            logoutButton.ForeColor = Color.White;
            logoutButton.Location = new Point(23, 72);
            logoutButton.Margin = new Padding(3, 4, 3, 4);
            logoutButton.Name = "logoutButton";
            logoutButton.Size = new Size(201, 48);
            logoutButton.TabIndex = 0;
            logoutButton.Text = "Log out";
            logoutButton.UseVisualStyleBackColor = false;
            // 
            // roleLabel
            // 
            roleLabel.Dock = DockStyle.Top;
            roleLabel.Font = new Font("Segoe UI", 8F);
            roleLabel.ForeColor = Color.White;
            roleLabel.Location = new Point(23, 40);
            roleLabel.Name = "roleLabel";
            roleLabel.Size = new Size(201, 27);
            roleLabel.TabIndex = 1;
            roleLabel.Text = "Administrator";
            // 
            // adminNameLabel
            // 
            adminNameLabel.Dock = DockStyle.Top;
            adminNameLabel.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            adminNameLabel.ForeColor = Color.White;
            adminNameLabel.Location = new Point(23, 11);
            adminNameLabel.Name = "adminNameLabel";
            adminNameLabel.Size = new Size(201, 29);
            adminNameLabel.TabIndex = 2;
            adminNameLabel.Text = "System Administrator";
            adminNameLabel.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // brandPanel
            // 
            brandPanel.BackColor = Color.FromArgb(20, 48, 73);
            brandPanel.Controls.Add(clinicNameLabel);
            brandPanel.Dock = DockStyle.Top;
            brandPanel.Location = new Point(0, 0);
            brandPanel.Margin = new Padding(3, 4, 3, 4);
            brandPanel.Name = "brandPanel";
            brandPanel.Size = new Size(247, 109);
            brandPanel.TabIndex = 2;
            // 
            // clinicNameLabel
            // 
            clinicNameLabel.Dock = DockStyle.Fill;
            clinicNameLabel.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            clinicNameLabel.ForeColor = Color.White;
            clinicNameLabel.Location = new Point(0, 0);
            clinicNameLabel.Name = "clinicNameLabel";
            clinicNameLabel.Padding = new Padding(23, 0, 0, 0);
            clinicNameLabel.Size = new Size(247, 109);
            clinicNameLabel.TabIndex = 0;
            clinicNameLabel.Text = "Admin";
            clinicNameLabel.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // mainPanel
            // 
            mainPanel.BackColor = Color.FromArgb(243, 246, 249);
            mainPanel.Controls.Add(contentPanel);
            mainPanel.Controls.Add(headerPanel);
            mainPanel.Dock = DockStyle.Fill;
            mainPanel.Location = new Point(247, 0);
            mainPanel.Margin = new Padding(3, 4, 3, 4);
            mainPanel.Name = "mainPanel";
            mainPanel.Size = new Size(1033, 780);
            mainPanel.TabIndex = 0;
            // 
            // contentPanel
            // 
            contentPanel.AutoScroll = true;
            contentPanel.BackColor = Color.FromArgb(243, 246, 249);
            contentPanel.Controls.Add(contentLayout);
            contentPanel.Dock = DockStyle.Fill;
            contentPanel.Location = new Point(0, 88);
            contentPanel.Margin = new Padding(3, 4, 3, 4);
            contentPanel.Name = "contentPanel";
            contentPanel.Padding = new Padding(21, 24, 21, 24);
            contentPanel.Size = new Size(1033, 692);
            contentPanel.TabIndex = 0;
            // 
            // contentLayout
            // 
            contentLayout.BackColor = Color.FromArgb(243, 246, 249);
            contentLayout.ColumnCount = 1;
            contentLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            contentLayout.Controls.Add(filterPanel, 0, 0);
            contentLayout.Controls.Add(reportsLayout, 0, 1);
            contentLayout.Dock = DockStyle.Fill;
            contentLayout.Location = new Point(21, 24);
            contentLayout.Margin = new Padding(3, 4, 3, 4);
            contentLayout.Name = "contentLayout";
            contentLayout.RowCount = 2;
            contentLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 128F));
            contentLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            contentLayout.Size = new Size(991, 644);
            contentLayout.TabIndex = 0;
            // 
            // filterPanel
            // 
            filterPanel.BackColor = Color.White;
            filterPanel.BorderStyle = BorderStyle.FixedSingle;
            filterPanel.Controls.Add(filterLayout);
            filterPanel.Dock = DockStyle.Fill;
            filterPanel.Location = new Point(0, 0);
            filterPanel.Margin = new Padding(0, 0, 0, 19);
            filterPanel.Name = "filterPanel";
            filterPanel.Padding = new Padding(18, 11, 18, 11);
            filterPanel.Size = new Size(991, 109);
            filterPanel.TabIndex = 0;
            // 
            // filterLayout
            // 
            filterLayout.ColumnCount = 6;
            filterLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 60F));
            filterLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 30F));
            filterLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 40F));
            filterLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 30F));
            filterLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 84F));
            filterLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 40F));
            filterLayout.Controls.Add(filtersTitleLabel, 0, 0);
            filterLayout.Controls.Add(filterActionsPanel, 3, 0);
            filterLayout.Controls.Add(fromLabel, 0, 1);
            filterLayout.Controls.Add(fromDatePicker, 1, 1);
            filterLayout.Controls.Add(toLabel, 2, 1);
            filterLayout.Controls.Add(toDatePicker, 3, 1);
            filterLayout.Controls.Add(providerLabel, 4, 1);
            filterLayout.Controls.Add(providerComboBox, 5, 1);
            filterLayout.Dock = DockStyle.Fill;
            filterLayout.Location = new Point(18, 11);
            filterLayout.Margin = new Padding(3, 4, 3, 4);
            filterLayout.Name = "filterLayout";
            filterLayout.RowCount = 2;
            filterLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 42F));
            filterLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            filterLayout.Size = new Size(953, 85);
            filterLayout.TabIndex = 0;
            // 
            // filtersTitleLabel
            // 
            filterLayout.SetColumnSpan(filtersTitleLabel, 3);
            filtersTitleLabel.Dock = DockStyle.Fill;
            filtersTitleLabel.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            filtersTitleLabel.ForeColor = Color.FromArgb(53, 65, 77);
            filtersTitleLabel.Location = new Point(3, 0);
            filtersTitleLabel.Name = "filtersTitleLabel";
            filtersTitleLabel.Size = new Size(324, 42);
            filtersTitleLabel.TabIndex = 0;
            filtersTitleLabel.Text = "Filters";
            filtersTitleLabel.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // filterActionsPanel
            // 
            filterLayout.SetColumnSpan(filterActionsPanel, 3);
            filterActionsPanel.Controls.Add(exportPdfButton);
            filterActionsPanel.Controls.Add(exportCsvButton);
            filterActionsPanel.Controls.Add(runButton);
            filterActionsPanel.Dock = DockStyle.Fill;
            filterActionsPanel.FlowDirection = FlowDirection.RightToLeft;
            filterActionsPanel.Location = new Point(330, 0);
            filterActionsPanel.Margin = new Padding(0);
            filterActionsPanel.Name = "filterActionsPanel";
            filterActionsPanel.Size = new Size(623, 42);
            filterActionsPanel.TabIndex = 9;
            filterActionsPanel.WrapContents = false;
            // 
            // exportPdfButton
            // 
            exportPdfButton.BackColor = Color.White;
            exportPdfButton.FlatAppearance.BorderColor = Color.FromArgb(218, 225, 232);
            exportPdfButton.FlatStyle = FlatStyle.Flat;
            exportPdfButton.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            exportPdfButton.ForeColor = Color.FromArgb(53, 65, 77);
            exportPdfButton.Location = new Point(503, 4);
            exportPdfButton.Margin = new Padding(8, 4, 0, 0);
            exportPdfButton.Name = "exportPdfButton";
            exportPdfButton.Size = new Size(120, 34);
            exportPdfButton.TabIndex = 9;
            exportPdfButton.Text = "Export PDF";
            exportPdfButton.UseVisualStyleBackColor = false;
            // 
            // exportCsvButton
            // 
            exportCsvButton.BackColor = Color.White;
            exportCsvButton.FlatAppearance.BorderColor = Color.FromArgb(218, 225, 232);
            exportCsvButton.FlatStyle = FlatStyle.Flat;
            exportCsvButton.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            exportCsvButton.ForeColor = Color.FromArgb(53, 65, 77);
            exportCsvButton.Location = new Point(375, 4);
            exportCsvButton.Margin = new Padding(8, 4, 0, 0);
            exportCsvButton.Name = "exportCsvButton";
            exportCsvButton.Size = new Size(120, 34);
            exportCsvButton.TabIndex = 8;
            exportCsvButton.Text = "Export CSV";
            exportCsvButton.UseVisualStyleBackColor = false;
            // 
            // runButton
            // 
            runButton.BackColor = Color.FromArgb(0, 137, 125);
            runButton.FlatAppearance.BorderSize = 0;
            runButton.FlatStyle = FlatStyle.Flat;
            runButton.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            runButton.ForeColor = Color.White;
            runButton.Location = new Point(247, 4);
            runButton.Margin = new Padding(8, 4, 0, 0);
            runButton.Name = "runButton";
            runButton.Size = new Size(120, 34);
            runButton.TabIndex = 7;
            runButton.Text = "Run Report";
            runButton.UseVisualStyleBackColor = false;
            // 
            // fromLabel
            // 
            fromLabel.Dock = DockStyle.Fill;
            fromLabel.Font = new Font("Segoe UI", 9F);
            fromLabel.ForeColor = Color.FromArgb(53, 65, 77);
            fromLabel.Location = new Point(3, 42);
            fromLabel.Name = "fromLabel";
            fromLabel.Size = new Size(54, 43);
            fromLabel.TabIndex = 1;
            fromLabel.Text = "From:";
            fromLabel.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // fromDatePicker
            // 
            fromDatePicker.CustomFormat = "MMM d, yyyy";
            fromDatePicker.Dock = DockStyle.Fill;
            fromDatePicker.Font = new Font("Segoe UI", 9F);
            fromDatePicker.Format = DateTimePickerFormat.Custom;
            fromDatePicker.Location = new Point(65, 46);
            fromDatePicker.Margin = new Padding(5, 4, 9, 4);
            fromDatePicker.Name = "fromDatePicker";
            fromDatePicker.Size = new Size(216, 27);
            fromDatePicker.TabIndex = 2;
            fromDatePicker.Value = new DateTime(2026, 12, 1, 0, 0, 0, 0);
            // 
            // toLabel
            // 
            toLabel.Dock = DockStyle.Fill;
            toLabel.Font = new Font("Segoe UI", 9F);
            toLabel.ForeColor = Color.FromArgb(53, 65, 77);
            toLabel.Location = new Point(293, 42);
            toLabel.Name = "toLabel";
            toLabel.Size = new Size(34, 43);
            toLabel.TabIndex = 3;
            toLabel.Text = "To:";
            toLabel.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // toDatePicker
            // 
            toDatePicker.CustomFormat = "MMM d, yyyy";
            toDatePicker.Dock = DockStyle.Fill;
            toDatePicker.Font = new Font("Segoe UI", 9F);
            toDatePicker.Format = DateTimePickerFormat.Custom;
            toDatePicker.Location = new Point(335, 46);
            toDatePicker.Margin = new Padding(5, 4, 9, 4);
            toDatePicker.Name = "toDatePicker";
            toDatePicker.Size = new Size(216, 27);
            toDatePicker.TabIndex = 4;
            toDatePicker.Value = new DateTime(2026, 12, 7, 0, 0, 0, 0);
            // 
            // providerLabel
            // 
            providerLabel.Dock = DockStyle.Fill;
            providerLabel.Font = new Font("Segoe UI", 9F);
            providerLabel.ForeColor = Color.FromArgb(53, 65, 77);
            providerLabel.Location = new Point(563, 42);
            providerLabel.Name = "providerLabel";
            providerLabel.Size = new Size(78, 43);
            providerLabel.TabIndex = 5;
            providerLabel.Text = "Provider:";
            providerLabel.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // providerComboBox
            // 
            providerComboBox.Dock = DockStyle.Fill;
            providerComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
            providerComboBox.Font = new Font("Segoe UI", 9F);
            providerComboBox.FormattingEnabled = true;
            providerComboBox.Items.AddRange(new object[] { "All providers" });
            providerComboBox.Location = new Point(649, 46);
            providerComboBox.Margin = new Padding(5, 4, 9, 4);
            providerComboBox.Name = "providerComboBox";
            providerComboBox.Size = new Size(295, 28);
            providerComboBox.TabIndex = 6;
            // 
            // reportsLayout
            // 
            reportsLayout.BackColor = Color.FromArgb(243, 246, 249);
            reportsLayout.ColumnCount = 2;
            reportsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            reportsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            reportsLayout.Controls.Add(appointmentsPanel, 0, 0);
            reportsLayout.Controls.Add(cancellationsPanel, 1, 0);
            reportsLayout.Controls.Add(billingPanel, 0, 1);
            reportsLayout.Controls.Add(visitsPanel, 1, 1);
            reportsLayout.Dock = DockStyle.Fill;
            reportsLayout.Location = new Point(3, 132);
            reportsLayout.Margin = new Padding(3, 4, 3, 4);
            reportsLayout.Name = "reportsLayout";
            reportsLayout.RowCount = 2;
            reportsLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            reportsLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            reportsLayout.Size = new Size(985, 508);
            reportsLayout.TabIndex = 1;
            // 
            // appointmentsPanel
            // 
            appointmentsPanel.BackColor = Color.White;
            appointmentsPanel.BorderStyle = BorderStyle.FixedSingle;
            appointmentsPanel.Controls.Add(appointmentsGrid);
            appointmentsPanel.Controls.Add(appointmentsTitleLabel);
            appointmentsPanel.Dock = DockStyle.Fill;
            appointmentsPanel.Location = new Point(0, 0);
            appointmentsPanel.Margin = new Padding(0, 0, 9, 11);
            appointmentsPanel.Name = "appointmentsPanel";
            appointmentsPanel.Padding = new Padding(18, 13, 18, 19);
            appointmentsPanel.Size = new Size(483, 243);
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
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(239, 243, 246);
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            dataGridViewCellStyle1.ForeColor = Color.FromArgb(53, 65, 77);
            dataGridViewCellStyle1.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            appointmentsGrid.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            appointmentsGrid.ColumnHeadersHeight = 36;
            appointmentsGrid.Columns.AddRange(new DataGridViewColumn[] { dataGridViewTextBoxColumn9, dataGridViewTextBoxColumn10, dataGridViewTextBoxColumn11, dataGridViewTextBoxColumn12, dataGridViewTextBoxColumn13 });
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = SystemColors.Window;
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle2.ForeColor = Color.FromArgb(53, 65, 77);
            dataGridViewCellStyle2.SelectionBackColor = Color.White;
            dataGridViewCellStyle2.SelectionForeColor = Color.FromArgb(53, 65, 77);
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
            appointmentsGrid.DefaultCellStyle = dataGridViewCellStyle2;
            appointmentsGrid.Dock = DockStyle.Fill;
            appointmentsGrid.EnableHeadersVisualStyles = false;
            appointmentsGrid.GridColor = Color.FromArgb(220, 226, 232);
            appointmentsGrid.Location = new Point(18, 58);
            appointmentsGrid.Margin = new Padding(3, 4, 3, 4);
            appointmentsGrid.MultiSelect = false;
            appointmentsGrid.Name = "appointmentsGrid";
            appointmentsGrid.ReadOnly = true;
            appointmentsGrid.RowHeadersVisible = false;
            appointmentsGrid.RowHeadersWidth = 51;
            appointmentsGrid.RowTemplate.Height = 31;
            appointmentsGrid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            appointmentsGrid.Size = new Size(445, 164);
            appointmentsGrid.TabIndex = 0;
            // 
            // dataGridViewTextBoxColumn9
            // 
            dataGridViewTextBoxColumn9.HeaderText = "Provider";
            dataGridViewTextBoxColumn9.MinimumWidth = 6;
            dataGridViewTextBoxColumn9.Name = "dataGridViewTextBoxColumn9";
            dataGridViewTextBoxColumn9.ReadOnly = true;
            // 
            // dataGridViewTextBoxColumn10
            // 
            dataGridViewTextBoxColumn10.HeaderText = "Total";
            dataGridViewTextBoxColumn10.MinimumWidth = 6;
            dataGridViewTextBoxColumn10.Name = "dataGridViewTextBoxColumn10";
            dataGridViewTextBoxColumn10.ReadOnly = true;
            // 
            // dataGridViewTextBoxColumn11
            // 
            dataGridViewTextBoxColumn11.HeaderText = "Completed";
            dataGridViewTextBoxColumn11.MinimumWidth = 6;
            dataGridViewTextBoxColumn11.Name = "dataGridViewTextBoxColumn11";
            dataGridViewTextBoxColumn11.ReadOnly = true;
            // 
            // dataGridViewTextBoxColumn12
            // 
            dataGridViewTextBoxColumn12.HeaderText = "Cancelled";
            dataGridViewTextBoxColumn12.MinimumWidth = 6;
            dataGridViewTextBoxColumn12.Name = "dataGridViewTextBoxColumn12";
            dataGridViewTextBoxColumn12.ReadOnly = true;
            // 
            // dataGridViewTextBoxColumn13
            // 
            dataGridViewTextBoxColumn13.HeaderText = "No Show";
            dataGridViewTextBoxColumn13.MinimumWidth = 6;
            dataGridViewTextBoxColumn13.Name = "dataGridViewTextBoxColumn13";
            dataGridViewTextBoxColumn13.ReadOnly = true;
            // 
            // appointmentsTitleLabel
            // 
            appointmentsTitleLabel.Dock = DockStyle.Top;
            appointmentsTitleLabel.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            appointmentsTitleLabel.ForeColor = Color.FromArgb(53, 65, 77);
            appointmentsTitleLabel.Location = new Point(18, 13);
            appointmentsTitleLabel.Name = "appointmentsTitleLabel";
            appointmentsTitleLabel.Size = new Size(445, 45);
            appointmentsTitleLabel.TabIndex = 1;
            appointmentsTitleLabel.Text = "Appointments by provider and status";
            appointmentsTitleLabel.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // cancellationsPanel
            // 
            cancellationsPanel.BackColor = Color.White;
            cancellationsPanel.BorderStyle = BorderStyle.FixedSingle;
            cancellationsPanel.Controls.Add(cancellationChartLayout);
            cancellationsPanel.Controls.Add(cancellationsTitleLabel);
            cancellationsPanel.Dock = DockStyle.Fill;
            cancellationsPanel.Location = new Point(501, 0);
            cancellationsPanel.Margin = new Padding(9, 0, 0, 11);
            cancellationsPanel.Name = "cancellationsPanel";
            cancellationsPanel.Padding = new Padding(18, 13, 18, 19);
            cancellationsPanel.Size = new Size(484, 243);
            cancellationsPanel.TabIndex = 1;
            // 
            // cancellationChartLayout
            // 
            cancellationChartLayout.ColumnCount = 3;
            cancellationChartLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 73F));
            cancellationChartLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            cancellationChartLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 37F));
            cancellationChartLayout.Controls.Add(mondayLabel, 0, 0);
            cancellationChartLayout.Controls.Add(mondayBar, 1, 0);
            cancellationChartLayout.Controls.Add(mondayCountLabel, 2, 0);
            cancellationChartLayout.Controls.Add(tuesdayLabel, 0, 1);
            cancellationChartLayout.Controls.Add(tuesdayBar, 1, 1);
            cancellationChartLayout.Controls.Add(tuesdayCountLabel, 2, 1);
            cancellationChartLayout.Controls.Add(wednesdayLabel, 0, 2);
            cancellationChartLayout.Controls.Add(wednesdayBar, 1, 2);
            cancellationChartLayout.Controls.Add(wednesdayCountLabel, 2, 2);
            cancellationChartLayout.Controls.Add(thursdayLabel, 0, 3);
            cancellationChartLayout.Controls.Add(thursdayBar, 1, 3);
            cancellationChartLayout.Controls.Add(thursdayCountLabel, 2, 3);
            cancellationChartLayout.Controls.Add(fridayLabel, 0, 4);
            cancellationChartLayout.Controls.Add(fridayBar, 1, 4);
            cancellationChartLayout.Controls.Add(fridayCountLabel, 2, 4);
            cancellationChartLayout.Controls.Add(saturdayLabel, 0, 5);
            cancellationChartLayout.Controls.Add(saturdayBar, 1, 5);
            cancellationChartLayout.Controls.Add(saturdayCountLabel, 2, 5);
            cancellationChartLayout.Controls.Add(sundayLabel, 0, 6);
            cancellationChartLayout.Controls.Add(sundayBar, 1, 6);
            cancellationChartLayout.Controls.Add(sundayCountLabel, 2, 6);
            cancellationChartLayout.Dock = DockStyle.Fill;
            cancellationChartLayout.Location = new Point(18, 58);
            cancellationChartLayout.Margin = new Padding(3, 4, 3, 4);
            cancellationChartLayout.Name = "cancellationChartLayout";
            cancellationChartLayout.RowCount = 7;
            cancellationChartLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 14.28F));
            cancellationChartLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 14.28F));
            cancellationChartLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 14.28F));
            cancellationChartLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 14.28F));
            cancellationChartLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 14.28F));
            cancellationChartLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 14.28F));
            cancellationChartLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 14.32F));
            cancellationChartLayout.Size = new Size(446, 164);
            cancellationChartLayout.TabIndex = 0;
            // 
            // mondayLabel
            // 
            mondayLabel.Dock = DockStyle.Fill;
            mondayLabel.Font = new Font("Segoe UI", 9F);
            mondayLabel.ForeColor = Color.FromArgb(111, 124, 139);
            mondayLabel.Location = new Point(3, 0);
            mondayLabel.Name = "mondayLabel";
            mondayLabel.Size = new Size(67, 23);
            mondayLabel.TabIndex = 0;
            mondayLabel.Text = "Mon 1";
            mondayLabel.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // mondayBar
            // 
            mondayBar.Dock = DockStyle.Fill;
            mondayBar.ForeColor = Color.FromArgb(0, 137, 125);
            mondayBar.Location = new Point(75, 8);
            mondayBar.Margin = new Padding(2, 8, 9, 8);
            mondayBar.Maximum = 5;
            mondayBar.Name = "mondayBar";
            mondayBar.Size = new Size(325, 7);
            mondayBar.Style = ProgressBarStyle.Continuous;
            mondayBar.TabIndex = 1;
            mondayBar.Value = 3;
            // 
            // mondayCountLabel
            // 
            mondayCountLabel.Dock = DockStyle.Fill;
            mondayCountLabel.Font = new Font("Segoe UI", 9F);
            mondayCountLabel.Location = new Point(412, 0);
            mondayCountLabel.Name = "mondayCountLabel";
            mondayCountLabel.Size = new Size(31, 23);
            mondayCountLabel.TabIndex = 2;
            mondayCountLabel.Text = "3";
            mondayCountLabel.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // tuesdayLabel
            // 
            tuesdayLabel.Dock = DockStyle.Fill;
            tuesdayLabel.Font = new Font("Segoe UI", 9F);
            tuesdayLabel.ForeColor = Color.FromArgb(111, 124, 139);
            tuesdayLabel.Location = new Point(3, 23);
            tuesdayLabel.Name = "tuesdayLabel";
            tuesdayLabel.Size = new Size(67, 23);
            tuesdayLabel.TabIndex = 3;
            tuesdayLabel.Text = "Tue 2";
            tuesdayLabel.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // tuesdayBar
            // 
            tuesdayBar.Dock = DockStyle.Fill;
            tuesdayBar.ForeColor = Color.FromArgb(0, 137, 125);
            tuesdayBar.Location = new Point(75, 31);
            tuesdayBar.Margin = new Padding(2, 8, 9, 8);
            tuesdayBar.Maximum = 5;
            tuesdayBar.Name = "tuesdayBar";
            tuesdayBar.Size = new Size(325, 7);
            tuesdayBar.Style = ProgressBarStyle.Continuous;
            tuesdayBar.TabIndex = 4;
            tuesdayBar.Value = 1;
            // 
            // tuesdayCountLabel
            // 
            tuesdayCountLabel.Dock = DockStyle.Fill;
            tuesdayCountLabel.Font = new Font("Segoe UI", 9F);
            tuesdayCountLabel.Location = new Point(412, 23);
            tuesdayCountLabel.Name = "tuesdayCountLabel";
            tuesdayCountLabel.Size = new Size(31, 23);
            tuesdayCountLabel.TabIndex = 5;
            tuesdayCountLabel.Text = "1";
            tuesdayCountLabel.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // wednesdayLabel
            // 
            wednesdayLabel.Dock = DockStyle.Fill;
            wednesdayLabel.Font = new Font("Segoe UI", 9F);
            wednesdayLabel.ForeColor = Color.FromArgb(111, 124, 139);
            wednesdayLabel.Location = new Point(3, 46);
            wednesdayLabel.Name = "wednesdayLabel";
            wednesdayLabel.Size = new Size(67, 23);
            wednesdayLabel.TabIndex = 6;
            wednesdayLabel.Text = "Wed 3";
            wednesdayLabel.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // wednesdayBar
            // 
            wednesdayBar.Dock = DockStyle.Fill;
            wednesdayBar.ForeColor = Color.FromArgb(0, 137, 125);
            wednesdayBar.Location = new Point(75, 54);
            wednesdayBar.Margin = new Padding(2, 8, 9, 8);
            wednesdayBar.Maximum = 5;
            wednesdayBar.Name = "wednesdayBar";
            wednesdayBar.Size = new Size(325, 7);
            wednesdayBar.Style = ProgressBarStyle.Continuous;
            wednesdayBar.TabIndex = 7;
            wednesdayBar.Value = 2;
            // 
            // wednesdayCountLabel
            // 
            wednesdayCountLabel.Dock = DockStyle.Fill;
            wednesdayCountLabel.Font = new Font("Segoe UI", 9F);
            wednesdayCountLabel.Location = new Point(412, 46);
            wednesdayCountLabel.Name = "wednesdayCountLabel";
            wednesdayCountLabel.Size = new Size(31, 23);
            wednesdayCountLabel.TabIndex = 8;
            wednesdayCountLabel.Text = "2";
            wednesdayCountLabel.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // thursdayLabel
            // 
            thursdayLabel.Dock = DockStyle.Fill;
            thursdayLabel.Font = new Font("Segoe UI", 9F);
            thursdayLabel.ForeColor = Color.FromArgb(111, 124, 139);
            thursdayLabel.Location = new Point(3, 69);
            thursdayLabel.Name = "thursdayLabel";
            thursdayLabel.Size = new Size(67, 23);
            thursdayLabel.TabIndex = 9;
            thursdayLabel.Text = "Thu 4";
            thursdayLabel.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // thursdayBar
            // 
            thursdayBar.Dock = DockStyle.Fill;
            thursdayBar.ForeColor = Color.FromArgb(0, 137, 125);
            thursdayBar.Location = new Point(75, 77);
            thursdayBar.Margin = new Padding(2, 8, 9, 8);
            thursdayBar.Maximum = 5;
            thursdayBar.Name = "thursdayBar";
            thursdayBar.Size = new Size(325, 7);
            thursdayBar.Style = ProgressBarStyle.Continuous;
            thursdayBar.TabIndex = 10;
            // 
            // thursdayCountLabel
            // 
            thursdayCountLabel.Dock = DockStyle.Fill;
            thursdayCountLabel.Font = new Font("Segoe UI", 9F);
            thursdayCountLabel.Location = new Point(412, 69);
            thursdayCountLabel.Name = "thursdayCountLabel";
            thursdayCountLabel.Size = new Size(31, 23);
            thursdayCountLabel.TabIndex = 11;
            thursdayCountLabel.Text = "0";
            thursdayCountLabel.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // fridayLabel
            // 
            fridayLabel.Dock = DockStyle.Fill;
            fridayLabel.Font = new Font("Segoe UI", 9F);
            fridayLabel.ForeColor = Color.FromArgb(111, 124, 139);
            fridayLabel.Location = new Point(3, 92);
            fridayLabel.Name = "fridayLabel";
            fridayLabel.Size = new Size(67, 23);
            fridayLabel.TabIndex = 12;
            fridayLabel.Text = "Fri 5";
            fridayLabel.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // fridayBar
            // 
            fridayBar.Dock = DockStyle.Fill;
            fridayBar.ForeColor = Color.FromArgb(0, 137, 125);
            fridayBar.Location = new Point(75, 100);
            fridayBar.Margin = new Padding(2, 8, 9, 8);
            fridayBar.Maximum = 5;
            fridayBar.Name = "fridayBar";
            fridayBar.Size = new Size(325, 7);
            fridayBar.Style = ProgressBarStyle.Continuous;
            fridayBar.TabIndex = 13;
            fridayBar.Value = 4;
            // 
            // fridayCountLabel
            // 
            fridayCountLabel.Dock = DockStyle.Fill;
            fridayCountLabel.Font = new Font("Segoe UI", 9F);
            fridayCountLabel.Location = new Point(412, 92);
            fridayCountLabel.Name = "fridayCountLabel";
            fridayCountLabel.Size = new Size(31, 23);
            fridayCountLabel.TabIndex = 14;
            fridayCountLabel.Text = "4";
            fridayCountLabel.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // saturdayLabel
            // 
            saturdayLabel.Dock = DockStyle.Fill;
            saturdayLabel.Font = new Font("Segoe UI", 9F);
            saturdayLabel.ForeColor = Color.FromArgb(111, 124, 139);
            saturdayLabel.Location = new Point(3, 115);
            saturdayLabel.Name = "saturdayLabel";
            saturdayLabel.Size = new Size(67, 23);
            saturdayLabel.TabIndex = 15;
            saturdayLabel.Text = "Sat 6";
            saturdayLabel.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // saturdayBar
            // 
            saturdayBar.Dock = DockStyle.Fill;
            saturdayBar.ForeColor = Color.FromArgb(0, 137, 125);
            saturdayBar.Location = new Point(75, 123);
            saturdayBar.Margin = new Padding(2, 8, 9, 8);
            saturdayBar.Maximum = 5;
            saturdayBar.Name = "saturdayBar";
            saturdayBar.Size = new Size(325, 7);
            saturdayBar.Style = ProgressBarStyle.Continuous;
            saturdayBar.TabIndex = 16;
            saturdayBar.Value = 1;
            // 
            // saturdayCountLabel
            // 
            saturdayCountLabel.Dock = DockStyle.Fill;
            saturdayCountLabel.Font = new Font("Segoe UI", 9F);
            saturdayCountLabel.Location = new Point(412, 115);
            saturdayCountLabel.Name = "saturdayCountLabel";
            saturdayCountLabel.Size = new Size(31, 23);
            saturdayCountLabel.TabIndex = 17;
            saturdayCountLabel.Text = "1";
            saturdayCountLabel.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // sundayLabel
            // 
            sundayLabel.Dock = DockStyle.Fill;
            sundayLabel.Font = new Font("Segoe UI", 9F);
            sundayLabel.ForeColor = Color.FromArgb(111, 124, 139);
            sundayLabel.Location = new Point(3, 138);
            sundayLabel.Name = "sundayLabel";
            sundayLabel.Size = new Size(67, 26);
            sundayLabel.TabIndex = 18;
            sundayLabel.Text = "Sun 7";
            sundayLabel.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // sundayBar
            // 
            sundayBar.Dock = DockStyle.Fill;
            sundayBar.ForeColor = Color.FromArgb(0, 137, 125);
            sundayBar.Location = new Point(75, 146);
            sundayBar.Margin = new Padding(2, 8, 9, 8);
            sundayBar.Maximum = 5;
            sundayBar.Name = "sundayBar";
            sundayBar.Size = new Size(325, 10);
            sundayBar.Style = ProgressBarStyle.Continuous;
            sundayBar.TabIndex = 19;
            sundayBar.Value = 2;
            // 
            // sundayCountLabel
            // 
            sundayCountLabel.Dock = DockStyle.Fill;
            sundayCountLabel.Font = new Font("Segoe UI", 9F);
            sundayCountLabel.Location = new Point(412, 138);
            sundayCountLabel.Name = "sundayCountLabel";
            sundayCountLabel.Size = new Size(31, 26);
            sundayCountLabel.TabIndex = 20;
            sundayCountLabel.Text = "2";
            sundayCountLabel.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // cancellationsTitleLabel
            // 
            cancellationsTitleLabel.Dock = DockStyle.Top;
            cancellationsTitleLabel.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            cancellationsTitleLabel.ForeColor = Color.FromArgb(53, 65, 77);
            cancellationsTitleLabel.Location = new Point(18, 13);
            cancellationsTitleLabel.Name = "cancellationsTitleLabel";
            cancellationsTitleLabel.Size = new Size(446, 45);
            cancellationsTitleLabel.TabIndex = 1;
            cancellationsTitleLabel.Text = "Cancellations and no-shows by day";
            cancellationsTitleLabel.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // billingPanel
            // 
            billingPanel.BackColor = Color.White;
            billingPanel.BorderStyle = BorderStyle.FixedSingle;
            billingPanel.Controls.Add(billingGrid);
            billingPanel.Controls.Add(billingTitleLabel);
            billingPanel.Dock = DockStyle.Fill;
            billingPanel.Location = new Point(0, 265);
            billingPanel.Margin = new Padding(0, 11, 9, 0);
            billingPanel.Name = "billingPanel";
            billingPanel.Padding = new Padding(18, 13, 18, 19);
            billingPanel.Size = new Size(483, 243);
            billingPanel.TabIndex = 2;
            // 
            // billingGrid
            // 
            billingGrid.AllowUserToAddRows = false;
            billingGrid.AllowUserToDeleteRows = false;
            billingGrid.AllowUserToResizeRows = false;
            billingGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            billingGrid.BackgroundColor = Color.White;
            billingGrid.BorderStyle = BorderStyle.None;
            billingGrid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            billingGrid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = Color.FromArgb(239, 243, 246);
            dataGridViewCellStyle3.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            dataGridViewCellStyle3.ForeColor = Color.FromArgb(53, 65, 77);
            dataGridViewCellStyle3.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle3.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.True;
            billingGrid.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle3;
            billingGrid.ColumnHeadersHeight = 36;
            billingGrid.Columns.AddRange(new DataGridViewColumn[] { dataGridViewTextBoxColumn1, dataGridViewTextBoxColumn2, dataGridViewTextBoxColumn3, dataGridViewTextBoxColumn4, dataGridViewTextBoxColumn5 });
            dataGridViewCellStyle4.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle4.BackColor = SystemColors.Window;
            dataGridViewCellStyle4.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle4.ForeColor = Color.FromArgb(53, 65, 77);
            dataGridViewCellStyle4.SelectionBackColor = Color.White;
            dataGridViewCellStyle4.SelectionForeColor = Color.FromArgb(53, 65, 77);
            dataGridViewCellStyle4.WrapMode = DataGridViewTriState.False;
            billingGrid.DefaultCellStyle = dataGridViewCellStyle4;
            billingGrid.Dock = DockStyle.Fill;
            billingGrid.EnableHeadersVisualStyles = false;
            billingGrid.GridColor = Color.FromArgb(220, 226, 232);
            billingGrid.Location = new Point(18, 58);
            billingGrid.Margin = new Padding(3, 4, 3, 4);
            billingGrid.MultiSelect = false;
            billingGrid.Name = "billingGrid";
            billingGrid.ReadOnly = true;
            billingGrid.RowHeadersVisible = false;
            billingGrid.RowHeadersWidth = 51;
            billingGrid.RowTemplate.Height = 31;
            billingGrid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            billingGrid.Size = new Size(445, 164);
            billingGrid.TabIndex = 0;
            // 
            // dataGridViewTextBoxColumn1
            // 
            dataGridViewTextBoxColumn1.HeaderText = "Date";
            dataGridViewTextBoxColumn1.MinimumWidth = 6;
            dataGridViewTextBoxColumn1.Name = "dataGridViewTextBoxColumn1";
            dataGridViewTextBoxColumn1.ReadOnly = true;
            // 
            // dataGridViewTextBoxColumn2
            // 
            dataGridViewTextBoxColumn2.HeaderText = "Invoices";
            dataGridViewTextBoxColumn2.MinimumWidth = 6;
            dataGridViewTextBoxColumn2.Name = "dataGridViewTextBoxColumn2";
            dataGridViewTextBoxColumn2.ReadOnly = true;
            // 
            // dataGridViewTextBoxColumn3
            // 
            dataGridViewTextBoxColumn3.HeaderText = "Billed";
            dataGridViewTextBoxColumn3.MinimumWidth = 6;
            dataGridViewTextBoxColumn3.Name = "dataGridViewTextBoxColumn3";
            dataGridViewTextBoxColumn3.ReadOnly = true;
            // 
            // dataGridViewTextBoxColumn4
            // 
            dataGridViewTextBoxColumn4.HeaderText = "Collected";
            dataGridViewTextBoxColumn4.MinimumWidth = 6;
            dataGridViewTextBoxColumn4.Name = "dataGridViewTextBoxColumn4";
            dataGridViewTextBoxColumn4.ReadOnly = true;
            // 
            // dataGridViewTextBoxColumn5
            // 
            dataGridViewTextBoxColumn5.HeaderText = "Balance";
            dataGridViewTextBoxColumn5.MinimumWidth = 6;
            dataGridViewTextBoxColumn5.Name = "dataGridViewTextBoxColumn5";
            dataGridViewTextBoxColumn5.ReadOnly = true;
            // 
            // billingTitleLabel
            // 
            billingTitleLabel.Dock = DockStyle.Top;
            billingTitleLabel.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            billingTitleLabel.ForeColor = Color.FromArgb(53, 65, 77);
            billingTitleLabel.Location = new Point(18, 13);
            billingTitleLabel.Name = "billingTitleLabel";
            billingTitleLabel.Size = new Size(445, 45);
            billingTitleLabel.TabIndex = 1;
            billingTitleLabel.Text = "Billing totals";
            billingTitleLabel.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // visitsPanel
            // 
            visitsPanel.BackColor = Color.White;
            visitsPanel.BorderStyle = BorderStyle.FixedSingle;
            visitsPanel.Controls.Add(visitsGrid);
            visitsPanel.Controls.Add(visitsTitleLabel);
            visitsPanel.Dock = DockStyle.Fill;
            visitsPanel.Location = new Point(501, 265);
            visitsPanel.Margin = new Padding(9, 11, 0, 0);
            visitsPanel.Name = "visitsPanel";
            visitsPanel.Padding = new Padding(18, 13, 18, 19);
            visitsPanel.Size = new Size(484, 243);
            visitsPanel.TabIndex = 3;
            // 
            // visitsGrid
            // 
            visitsGrid.AllowUserToAddRows = false;
            visitsGrid.AllowUserToDeleteRows = false;
            visitsGrid.AllowUserToResizeRows = false;
            visitsGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            visitsGrid.BackgroundColor = Color.White;
            visitsGrid.BorderStyle = BorderStyle.None;
            visitsGrid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            visitsGrid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle5.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle5.BackColor = Color.FromArgb(239, 243, 246);
            dataGridViewCellStyle5.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            dataGridViewCellStyle5.ForeColor = Color.FromArgb(53, 65, 77);
            dataGridViewCellStyle5.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle5.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle5.WrapMode = DataGridViewTriState.True;
            visitsGrid.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle5;
            visitsGrid.ColumnHeadersHeight = 36;
            visitsGrid.Columns.AddRange(new DataGridViewColumn[] { dataGridViewTextBoxColumn6, dataGridViewTextBoxColumn7, dataGridViewTextBoxColumn8 });
            dataGridViewCellStyle6.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle6.BackColor = SystemColors.Window;
            dataGridViewCellStyle6.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle6.ForeColor = Color.FromArgb(53, 65, 77);
            dataGridViewCellStyle6.SelectionBackColor = Color.White;
            dataGridViewCellStyle6.SelectionForeColor = Color.FromArgb(53, 65, 77);
            dataGridViewCellStyle6.WrapMode = DataGridViewTriState.False;
            visitsGrid.DefaultCellStyle = dataGridViewCellStyle6;
            visitsGrid.Dock = DockStyle.Fill;
            visitsGrid.EnableHeadersVisualStyles = false;
            visitsGrid.GridColor = Color.FromArgb(220, 226, 232);
            visitsGrid.Location = new Point(18, 58);
            visitsGrid.Margin = new Padding(3, 4, 3, 4);
            visitsGrid.MultiSelect = false;
            visitsGrid.Name = "visitsGrid";
            visitsGrid.ReadOnly = true;
            visitsGrid.RowHeadersVisible = false;
            visitsGrid.RowHeadersWidth = 51;
            visitsGrid.RowTemplate.Height = 31;
            visitsGrid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            visitsGrid.Size = new Size(446, 164);
            visitsGrid.TabIndex = 0;
            // 
            // dataGridViewTextBoxColumn6
            // 
            dataGridViewTextBoxColumn6.HeaderText = "Patient";
            dataGridViewTextBoxColumn6.MinimumWidth = 6;
            dataGridViewTextBoxColumn6.Name = "dataGridViewTextBoxColumn6";
            dataGridViewTextBoxColumn6.ReadOnly = true;
            // 
            // dataGridViewTextBoxColumn7
            // 
            dataGridViewTextBoxColumn7.HeaderText = "Visits";
            dataGridViewTextBoxColumn7.MinimumWidth = 6;
            dataGridViewTextBoxColumn7.Name = "dataGridViewTextBoxColumn7";
            dataGridViewTextBoxColumn7.ReadOnly = true;
            // 
            // dataGridViewTextBoxColumn8
            // 
            dataGridViewTextBoxColumn8.HeaderText = "Last visit";
            dataGridViewTextBoxColumn8.MinimumWidth = 6;
            dataGridViewTextBoxColumn8.Name = "dataGridViewTextBoxColumn8";
            dataGridViewTextBoxColumn8.ReadOnly = true;
            // 
            // visitsTitleLabel
            // 
            visitsTitleLabel.Dock = DockStyle.Top;
            visitsTitleLabel.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            visitsTitleLabel.ForeColor = Color.FromArgb(53, 65, 77);
            visitsTitleLabel.Location = new Point(18, 13);
            visitsTitleLabel.Name = "visitsTitleLabel";
            visitsTitleLabel.Size = new Size(446, 45);
            visitsTitleLabel.TabIndex = 1;
            visitsTitleLabel.Text = "Patient visit counts";
            visitsTitleLabel.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // headerPanel
            // 
            headerPanel.BackColor = Color.White;
            headerPanel.Controls.Add(dateLabel);
            headerPanel.Controls.Add(pageTitleLabel);
            headerPanel.Dock = DockStyle.Top;
            headerPanel.Location = new Point(0, 0);
            headerPanel.Margin = new Padding(3, 4, 3, 4);
            headerPanel.Name = "headerPanel";
            headerPanel.Padding = new Padding(27, 0, 27, 0);
            headerPanel.Size = new Size(1033, 88);
            headerPanel.TabIndex = 1;
            // 
            // dateLabel
            // 
            dateLabel.Dock = DockStyle.Right;
            dateLabel.Font = new Font("Segoe UI", 9F);
            dateLabel.ForeColor = Color.FromArgb(111, 124, 139);
            dateLabel.Location = new Point(732, 0);
            dateLabel.Name = "dateLabel";
            dateLabel.Size = new Size(274, 88);
            dateLabel.TabIndex = 0;
            dateLabel.Text = "Monday, December 7, 2026\r\n12:30 PM";
            dateLabel.TextAlign = ContentAlignment.MiddleRight;
            // 
            // pageTitleLabel
            // 
            pageTitleLabel.Dock = DockStyle.Left;
            pageTitleLabel.Font = new Font("Segoe UI", 17F, FontStyle.Bold);
            pageTitleLabel.ForeColor = Color.FromArgb(40, 50, 62);
            pageTitleLabel.Location = new Point(27, 0);
            pageTitleLabel.Name = "pageTitleLabel";
            pageTitleLabel.Size = new Size(343, 88);
            pageTitleLabel.TabIndex = 1;
            pageTitleLabel.Text = "Reports";
            pageTitleLabel.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // adminReports
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(243, 246, 249);
            ClientSize = new Size(1280, 780);
            Controls.Add(mainPanel);
            Controls.Add(sidebarPanel);
            Margin = new Padding(3, 4, 3, 4);
            MinimumSize = new Size(1120, 760);
            Name = "adminReports";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Family Care Clinic | Reports";
            sidebarPanel.ResumeLayout(false);
            navigationPanel.ResumeLayout(false);
            profilePanel.ResumeLayout(false);
            brandPanel.ResumeLayout(false);
            mainPanel.ResumeLayout(false);
            contentPanel.ResumeLayout(false);
            contentLayout.ResumeLayout(false);
            filterPanel.ResumeLayout(false);
            filterLayout.ResumeLayout(false);
            filterActionsPanel.ResumeLayout(false);
            reportsLayout.ResumeLayout(false);
            appointmentsPanel.ResumeLayout(false);
            ((ISupportInitialize)appointmentsGrid).EndInit();
            cancellationsPanel.ResumeLayout(false);
            cancellationChartLayout.ResumeLayout(false);
            billingPanel.ResumeLayout(false);
            ((ISupportInitialize)billingGrid).EndInit();
            visitsPanel.ResumeLayout(false);
            ((ISupportInitialize)visitsGrid).EndInit();
            headerPanel.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn9;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn10;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn11;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn12;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn13;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn1;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn2;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn3;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn4;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn5;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn6;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn7;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn8;
    }
}

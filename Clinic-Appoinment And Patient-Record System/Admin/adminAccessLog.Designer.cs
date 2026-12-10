using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace Clinic_Appoinment_And_Patient_Record_System.Admin
{
    partial class adminAccessLog
    {
        private IContainer components = null;
        private Panel sidebarPanel;
        private FlowLayoutPanel navigationPanel;
        private Button dashboardButton;
        private Button usersButton;
        private Button providersButton;
        private Button settingsButton;
        private Button reportsButton;
        private Button accessLogButton;
        private Panel profilePanel;
        private Button logoutButton;
        private Label roleLabel;
        private Label adminNameLabel;
        private Panel brandPanel;
        private Label clinicNameLabel;
        private Panel mainPanel;
        private Panel headerPanel;
        private Label dateLabel;
        private Label pageTitleLabel;
        private Panel contentPanel;
        private Panel logCardPanel;
        private TableLayoutPanel logLayout;
        private Label logTitleLabel;
        private FlowLayoutPanel filterFlowPanel;
        private Panel fromFilterPanel;
        private DateTimePicker fromDatePicker;
        private Label fromLabel;
        private Panel toFilterPanel;
        private DateTimePicker toDatePicker;
        private Label toLabel;
        private Panel userFilterPanel;
        private ComboBox userFilterComboBox;
        private Label userFilterLabel;
        private Panel roleFilterPanel;
        private ComboBox roleFilterComboBox;
        private Label roleFilterLabel;
        private Panel actionFilterPanel;
        private TextBox actionFilterTextBox;
        private Label actionFilterLabel;
        private FlowLayoutPanel filterButtonsPanel;
        private Button searchButton;
        private Button resetButton;
        private Button exportButton;
        private Label summaryLabel;
        private DataGridView logGrid;
        private DataGridViewTextBoxColumn whenColumn;
        private DataGridViewTextBoxColumn userColumn;
        private DataGridViewTextBoxColumn roleColumn;
        private DataGridViewTextBoxColumn actionColumn;
        private DataGridViewTextBoxColumn patientColumn;
        private DataGridViewTextBoxColumn visitColumn;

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
            DataGridViewCellStyle logHeaderStyle = new DataGridViewCellStyle();
            DataGridViewCellStyle logCellStyle = new DataGridViewCellStyle();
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
            logCardPanel = new Panel();
            logLayout = new TableLayoutPanel();
            logTitleLabel = new Label();
            filterFlowPanel = new FlowLayoutPanel();
            fromFilterPanel = new Panel();
            fromDatePicker = new DateTimePicker();
            fromLabel = new Label();
            toFilterPanel = new Panel();
            toDatePicker = new DateTimePicker();
            toLabel = new Label();
            userFilterPanel = new Panel();
            userFilterComboBox = new ComboBox();
            userFilterLabel = new Label();
            roleFilterPanel = new Panel();
            roleFilterComboBox = new ComboBox();
            roleFilterLabel = new Label();
            actionFilterPanel = new Panel();
            actionFilterTextBox = new TextBox();
            actionFilterLabel = new Label();
            filterButtonsPanel = new FlowLayoutPanel();
            searchButton = new Button();
            resetButton = new Button();
            exportButton = new Button();
            summaryLabel = new Label();
            logGrid = new DataGridView();
            whenColumn = new DataGridViewTextBoxColumn();
            userColumn = new DataGridViewTextBoxColumn();
            roleColumn = new DataGridViewTextBoxColumn();
            actionColumn = new DataGridViewTextBoxColumn();
            patientColumn = new DataGridViewTextBoxColumn();
            visitColumn = new DataGridViewTextBoxColumn();
            headerPanel = new Panel();
            dateLabel = new Label();
            pageTitleLabel = new Label();
            sidebarPanel.SuspendLayout();
            navigationPanel.SuspendLayout();
            profilePanel.SuspendLayout();
            brandPanel.SuspendLayout();
            mainPanel.SuspendLayout();
            contentPanel.SuspendLayout();
            logCardPanel.SuspendLayout();
            logLayout.SuspendLayout();
            filterFlowPanel.SuspendLayout();
            fromFilterPanel.SuspendLayout();
            toFilterPanel.SuspendLayout();
            userFilterPanel.SuspendLayout();
            roleFilterPanel.SuspendLayout();
            actionFilterPanel.SuspendLayout();
            filterButtonsPanel.SuspendLayout();
            ((ISupportInitialize)logGrid).BeginInit();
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
            sidebarPanel.Size = new Size(247, 1024);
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
            navigationPanel.Margin = new Padding(0);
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
            reportsButton.BackColor = Color.FromArgb(22, 52, 80);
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
            accessLogButton.BackColor = Color.FromArgb(0, 137, 125);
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
            profilePanel.Location = new Point(0, 885);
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
            mainPanel.Size = new Size(1238, 1024);
            mainPanel.TabIndex = 0;
            //
            // contentPanel
            //
            contentPanel.BackColor = Color.FromArgb(243, 246, 249);
            contentPanel.Controls.Add(logCardPanel);
            contentPanel.Dock = DockStyle.Fill;
            contentPanel.Location = new Point(0, 88);
            contentPanel.Margin = new Padding(3, 4, 3, 4);
            contentPanel.Name = "contentPanel";
            contentPanel.Padding = new Padding(21, 24, 21, 24);
            contentPanel.Size = new Size(1238, 936);
            contentPanel.TabIndex = 0;
            //
            // logCardPanel
            //
            logCardPanel.BackColor = Color.White;
            logCardPanel.BorderStyle = BorderStyle.FixedSingle;
            logCardPanel.Controls.Add(logLayout);
            logCardPanel.Dock = DockStyle.Fill;
            logCardPanel.Location = new Point(21, 24);
            logCardPanel.Name = "logCardPanel";
            logCardPanel.Padding = new Padding(18, 13, 18, 19);
            logCardPanel.Size = new Size(1196, 888);
            logCardPanel.TabIndex = 0;
            //
            // logLayout
            //
            logLayout.ColumnCount = 1;
            logLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            logLayout.Controls.Add(logTitleLabel, 0, 0);
            logLayout.Controls.Add(filterFlowPanel, 0, 1);
            logLayout.Controls.Add(summaryLabel, 0, 2);
            logLayout.Controls.Add(logGrid, 0, 3);
            logLayout.Dock = DockStyle.Fill;
            logLayout.Location = new Point(18, 13);
            logLayout.Name = "logLayout";
            logLayout.RowCount = 4;
            logLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 45F));
            logLayout.RowStyles.Add(new RowStyle());
            logLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 36F));
            logLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            logLayout.Size = new Size(1158, 854);
            logLayout.TabIndex = 0;
            //
            // logTitleLabel
            //
            logTitleLabel.Dock = DockStyle.Fill;
            logTitleLabel.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            logTitleLabel.ForeColor = Color.FromArgb(53, 65, 77);
            logTitleLabel.Location = new Point(3, 0);
            logTitleLabel.Name = "logTitleLabel";
            logTitleLabel.Size = new Size(1152, 45);
            logTitleLabel.TabIndex = 0;
            logTitleLabel.Text = "Sign-ins and record access";
            logTitleLabel.TextAlign = ContentAlignment.MiddleLeft;
            //
            // filterFlowPanel
            //
            filterFlowPanel.AutoSize = true;
            filterFlowPanel.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            filterFlowPanel.Controls.Add(fromFilterPanel);
            filterFlowPanel.Controls.Add(toFilterPanel);
            filterFlowPanel.Controls.Add(userFilterPanel);
            filterFlowPanel.Controls.Add(roleFilterPanel);
            filterFlowPanel.Controls.Add(actionFilterPanel);
            filterFlowPanel.Controls.Add(filterButtonsPanel);
            filterFlowPanel.Dock = DockStyle.Fill;
            filterFlowPanel.Location = new Point(3, 48);
            filterFlowPanel.Name = "filterFlowPanel";
            filterFlowPanel.Size = new Size(1152, 72);
            filterFlowPanel.TabIndex = 1;
            //
            // fromFilterPanel
            //
            fromFilterPanel.Controls.Add(fromDatePicker);
            fromFilterPanel.Controls.Add(fromLabel);
            fromFilterPanel.Location = new Point(0, 0);
            fromFilterPanel.Margin = new Padding(0, 0, 12, 8);
            fromFilterPanel.Name = "fromFilterPanel";
            fromFilterPanel.Size = new Size(150, 64);
            fromFilterPanel.TabIndex = 0;
            //
            // fromDatePicker
            //
            fromDatePicker.CustomFormat = "MMM d, yyyy";
            fromDatePicker.Dock = DockStyle.Top;
            fromDatePicker.Font = new Font("Segoe UI", 9F);
            fromDatePicker.Format = DateTimePickerFormat.Custom;
            fromDatePicker.Location = new Point(0, 26);
            fromDatePicker.Name = "fromDatePicker";
            fromDatePicker.Size = new Size(150, 27);
            fromDatePicker.TabIndex = 1;
            //
            // fromLabel
            //
            fromLabel.Dock = DockStyle.Top;
            fromLabel.Font = new Font("Segoe UI", 9F);
            fromLabel.ForeColor = Color.FromArgb(53, 65, 77);
            fromLabel.Location = new Point(0, 0);
            fromLabel.Name = "fromLabel";
            fromLabel.Size = new Size(150, 26);
            fromLabel.TabIndex = 0;
            fromLabel.Text = "From";
            //
            // toFilterPanel
            //
            toFilterPanel.Controls.Add(toDatePicker);
            toFilterPanel.Controls.Add(toLabel);
            toFilterPanel.Location = new Point(162, 0);
            toFilterPanel.Margin = new Padding(0, 0, 12, 8);
            toFilterPanel.Name = "toFilterPanel";
            toFilterPanel.Size = new Size(150, 64);
            toFilterPanel.TabIndex = 1;
            //
            // toDatePicker
            //
            toDatePicker.CustomFormat = "MMM d, yyyy";
            toDatePicker.Dock = DockStyle.Top;
            toDatePicker.Font = new Font("Segoe UI", 9F);
            toDatePicker.Format = DateTimePickerFormat.Custom;
            toDatePicker.Location = new Point(0, 26);
            toDatePicker.Name = "toDatePicker";
            toDatePicker.Size = new Size(150, 27);
            toDatePicker.TabIndex = 1;
            //
            // toLabel
            //
            toLabel.Dock = DockStyle.Top;
            toLabel.Font = new Font("Segoe UI", 9F);
            toLabel.ForeColor = Color.FromArgb(53, 65, 77);
            toLabel.Location = new Point(0, 0);
            toLabel.Name = "toLabel";
            toLabel.Size = new Size(150, 26);
            toLabel.TabIndex = 0;
            toLabel.Text = "To";
            //
            // userFilterPanel
            //
            userFilterPanel.Controls.Add(userFilterComboBox);
            userFilterPanel.Controls.Add(userFilterLabel);
            userFilterPanel.Location = new Point(324, 0);
            userFilterPanel.Margin = new Padding(0, 0, 12, 8);
            userFilterPanel.Name = "userFilterPanel";
            userFilterPanel.Size = new Size(230, 64);
            userFilterPanel.TabIndex = 2;
            //
            // userFilterComboBox
            //
            userFilterComboBox.Dock = DockStyle.Top;
            userFilterComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
            userFilterComboBox.Font = new Font("Segoe UI", 9F);
            userFilterComboBox.Location = new Point(0, 26);
            userFilterComboBox.Name = "userFilterComboBox";
            userFilterComboBox.Size = new Size(230, 28);
            userFilterComboBox.TabIndex = 1;
            //
            // userFilterLabel
            //
            userFilterLabel.Dock = DockStyle.Top;
            userFilterLabel.Font = new Font("Segoe UI", 9F);
            userFilterLabel.ForeColor = Color.FromArgb(53, 65, 77);
            userFilterLabel.Location = new Point(0, 0);
            userFilterLabel.Name = "userFilterLabel";
            userFilterLabel.Size = new Size(230, 26);
            userFilterLabel.TabIndex = 0;
            userFilterLabel.Text = "User";
            //
            // roleFilterPanel
            //
            roleFilterPanel.Controls.Add(roleFilterComboBox);
            roleFilterPanel.Controls.Add(roleFilterLabel);
            roleFilterPanel.Location = new Point(566, 0);
            roleFilterPanel.Margin = new Padding(0, 0, 12, 8);
            roleFilterPanel.Name = "roleFilterPanel";
            roleFilterPanel.Size = new Size(160, 64);
            roleFilterPanel.TabIndex = 3;
            //
            // roleFilterComboBox
            //
            roleFilterComboBox.Dock = DockStyle.Top;
            roleFilterComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
            roleFilterComboBox.Font = new Font("Segoe UI", 9F);
            roleFilterComboBox.Location = new Point(0, 26);
            roleFilterComboBox.Name = "roleFilterComboBox";
            roleFilterComboBox.Size = new Size(160, 28);
            roleFilterComboBox.TabIndex = 1;
            //
            // roleFilterLabel
            //
            roleFilterLabel.Dock = DockStyle.Top;
            roleFilterLabel.Font = new Font("Segoe UI", 9F);
            roleFilterLabel.ForeColor = Color.FromArgb(53, 65, 77);
            roleFilterLabel.Location = new Point(0, 0);
            roleFilterLabel.Name = "roleFilterLabel";
            roleFilterLabel.Size = new Size(160, 26);
            roleFilterLabel.TabIndex = 0;
            roleFilterLabel.Text = "Role";
            //
            // actionFilterPanel
            //
            actionFilterPanel.Controls.Add(actionFilterTextBox);
            actionFilterPanel.Controls.Add(actionFilterLabel);
            actionFilterPanel.Location = new Point(738, 0);
            actionFilterPanel.Margin = new Padding(0, 0, 12, 8);
            actionFilterPanel.Name = "actionFilterPanel";
            actionFilterPanel.Size = new Size(180, 64);
            actionFilterPanel.TabIndex = 4;
            //
            // actionFilterTextBox
            //
            actionFilterTextBox.Dock = DockStyle.Top;
            actionFilterTextBox.Font = new Font("Segoe UI", 9F);
            actionFilterTextBox.Location = new Point(0, 26);
            actionFilterTextBox.MaxLength = 30;
            actionFilterTextBox.Name = "actionFilterTextBox";
            actionFilterTextBox.PlaceholderText = "e.g. login";
            actionFilterTextBox.Size = new Size(180, 27);
            actionFilterTextBox.TabIndex = 1;
            //
            // actionFilterLabel
            //
            actionFilterLabel.Dock = DockStyle.Top;
            actionFilterLabel.Font = new Font("Segoe UI", 9F);
            actionFilterLabel.ForeColor = Color.FromArgb(53, 65, 77);
            actionFilterLabel.Location = new Point(0, 0);
            actionFilterLabel.Name = "actionFilterLabel";
            actionFilterLabel.Size = new Size(180, 26);
            actionFilterLabel.TabIndex = 0;
            actionFilterLabel.Text = "Action contains";
            //
            // filterButtonsPanel
            //
            filterButtonsPanel.Controls.Add(searchButton);
            filterButtonsPanel.Controls.Add(resetButton);
            filterButtonsPanel.Controls.Add(exportButton);
            filterButtonsPanel.Location = new Point(930, 0);
            filterButtonsPanel.Margin = new Padding(0, 0, 0, 8);
            filterButtonsPanel.Name = "filterButtonsPanel";
            filterButtonsPanel.Padding = new Padding(0, 20, 0, 0);
            filterButtonsPanel.Size = new Size(380, 64);
            filterButtonsPanel.TabIndex = 5;
            filterButtonsPanel.WrapContents = false;
            //
            // searchButton
            //
            searchButton.BackColor = Color.FromArgb(0, 137, 125);
            searchButton.FlatAppearance.BorderSize = 0;
            searchButton.FlatStyle = FlatStyle.Flat;
            searchButton.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            searchButton.ForeColor = Color.White;
            searchButton.Location = new Point(0, 20);
            searchButton.Margin = new Padding(0, 0, 8, 0);
            searchButton.Name = "searchButton";
            searchButton.Size = new Size(100, 38);
            searchButton.TabIndex = 0;
            searchButton.Text = "Search";
            searchButton.UseVisualStyleBackColor = false;
            //
            // resetButton
            //
            resetButton.BackColor = Color.White;
            resetButton.FlatAppearance.BorderColor = Color.FromArgb(218, 225, 232);
            resetButton.FlatStyle = FlatStyle.Flat;
            resetButton.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            resetButton.ForeColor = Color.FromArgb(53, 65, 77);
            resetButton.Location = new Point(108, 20);
            resetButton.Margin = new Padding(0, 0, 8, 0);
            resetButton.Name = "resetButton";
            resetButton.Size = new Size(100, 38);
            resetButton.TabIndex = 1;
            resetButton.Text = "Reset";
            resetButton.UseVisualStyleBackColor = false;
            //
            // exportButton
            //
            exportButton.BackColor = Color.White;
            exportButton.FlatAppearance.BorderColor = Color.FromArgb(218, 225, 232);
            exportButton.FlatStyle = FlatStyle.Flat;
            exportButton.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            exportButton.ForeColor = Color.FromArgb(53, 65, 77);
            exportButton.Location = new Point(216, 20);
            exportButton.Margin = new Padding(0);
            exportButton.Name = "exportButton";
            exportButton.Size = new Size(130, 38);
            exportButton.TabIndex = 2;
            exportButton.Text = "Export CSV";
            exportButton.UseVisualStyleBackColor = false;
            //
            // summaryLabel
            //
            summaryLabel.Dock = DockStyle.Fill;
            summaryLabel.Font = new Font("Segoe UI", 9F);
            summaryLabel.ForeColor = Color.FromArgb(111, 124, 139);
            summaryLabel.Location = new Point(3, 123);
            summaryLabel.Name = "summaryLabel";
            summaryLabel.Size = new Size(1152, 36);
            summaryLabel.TabIndex = 2;
            summaryLabel.TextAlign = ContentAlignment.MiddleLeft;
            //
            // logGrid
            //
            logGrid.AllowUserToAddRows = false;
            logGrid.AllowUserToDeleteRows = false;
            logGrid.AllowUserToResizeRows = false;
            logGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            logGrid.BackgroundColor = Color.White;
            logGrid.BorderStyle = BorderStyle.None;
            logGrid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            logGrid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            logHeaderStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            logHeaderStyle.BackColor = Color.FromArgb(239, 243, 246);
            logHeaderStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            logHeaderStyle.ForeColor = Color.FromArgb(53, 65, 77);
            logHeaderStyle.SelectionBackColor = Color.FromArgb(239, 243, 246);
            logHeaderStyle.SelectionForeColor = Color.FromArgb(53, 65, 77);
            logHeaderStyle.WrapMode = DataGridViewTriState.True;
            logGrid.ColumnHeadersDefaultCellStyle = logHeaderStyle;
            logGrid.ColumnHeadersHeight = 36;
            logGrid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            logGrid.Columns.AddRange(new DataGridViewColumn[] { whenColumn, userColumn, roleColumn, actionColumn, patientColumn, visitColumn });
            logCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            logCellStyle.BackColor = SystemColors.Window;
            logCellStyle.Font = new Font("Segoe UI", 9F);
            logCellStyle.ForeColor = Color.FromArgb(53, 65, 77);
            logCellStyle.SelectionBackColor = Color.FromArgb(207, 236, 232);
            logCellStyle.SelectionForeColor = Color.FromArgb(53, 65, 77);
            logCellStyle.WrapMode = DataGridViewTriState.False;
            logGrid.DefaultCellStyle = logCellStyle;
            logGrid.Dock = DockStyle.Fill;
            logGrid.EnableHeadersVisualStyles = false;
            logGrid.GridColor = Color.FromArgb(220, 226, 232);
            logGrid.Location = new Point(3, 162);
            logGrid.MultiSelect = false;
            logGrid.Name = "logGrid";
            logGrid.ReadOnly = true;
            logGrid.RowHeadersVisible = false;
            logGrid.RowHeadersWidth = 51;
            logGrid.RowTemplate.Height = 31;
            logGrid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            logGrid.Size = new Size(1152, 689);
            logGrid.TabIndex = 3;
            //
            // whenColumn
            //
            whenColumn.FillWeight = 90F;
            whenColumn.HeaderText = "When";
            whenColumn.MinimumWidth = 6;
            whenColumn.Name = "whenColumn";
            whenColumn.ReadOnly = true;
            //
            // userColumn
            //
            userColumn.FillWeight = 110F;
            userColumn.HeaderText = "User";
            userColumn.MinimumWidth = 6;
            userColumn.Name = "userColumn";
            userColumn.ReadOnly = true;
            //
            // roleColumn
            //
            roleColumn.FillWeight = 70F;
            roleColumn.HeaderText = "Role";
            roleColumn.MinimumWidth = 6;
            roleColumn.Name = "roleColumn";
            roleColumn.ReadOnly = true;
            //
            // actionColumn
            //
            actionColumn.FillWeight = 110F;
            actionColumn.HeaderText = "Action";
            actionColumn.MinimumWidth = 6;
            actionColumn.Name = "actionColumn";
            actionColumn.ReadOnly = true;
            //
            // patientColumn
            //
            patientColumn.FillWeight = 130F;
            patientColumn.HeaderText = "Patient";
            patientColumn.MinimumWidth = 6;
            patientColumn.Name = "patientColumn";
            patientColumn.ReadOnly = true;
            //
            // visitColumn
            //
            visitColumn.FillWeight = 50F;
            visitColumn.HeaderText = "Visit #";
            visitColumn.MinimumWidth = 6;
            visitColumn.Name = "visitColumn";
            visitColumn.ReadOnly = true;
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
            headerPanel.Size = new Size(1238, 88);
            headerPanel.TabIndex = 1;
            //
            // dateLabel
            //
            dateLabel.Dock = DockStyle.Right;
            dateLabel.Font = new Font("Segoe UI", 9F);
            dateLabel.ForeColor = Color.FromArgb(111, 124, 139);
            dateLabel.Location = new Point(937, 0);
            dateLabel.Name = "dateLabel";
            dateLabel.Size = new Size(274, 88);
            dateLabel.TabIndex = 0;
            dateLabel.TextAlign = ContentAlignment.MiddleRight;
            //
            // pageTitleLabel
            //
            pageTitleLabel.Dock = DockStyle.Left;
            pageTitleLabel.Font = new Font("Segoe UI", 17F, FontStyle.Bold);
            pageTitleLabel.ForeColor = Color.FromArgb(40, 50, 62);
            pageTitleLabel.Location = new Point(27, 0);
            pageTitleLabel.Name = "pageTitleLabel";
            pageTitleLabel.Size = new Size(400, 88);
            pageTitleLabel.TabIndex = 1;
            pageTitleLabel.Text = "Access log";
            pageTitleLabel.TextAlign = ContentAlignment.MiddleLeft;
            //
            // adminAccessLog
            //
            AcceptButton = searchButton;
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(243, 246, 249);
            ClientSize = new Size(1280, 780);
            Controls.Add(mainPanel);
            Controls.Add(sidebarPanel);
            Margin = new Padding(3, 4, 3, 4);
            MinimumSize = new Size(1120, 760);
            Name = "adminAccessLog";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Family Care Clinic | Access Log";
            sidebarPanel.ResumeLayout(false);
            navigationPanel.ResumeLayout(false);
            profilePanel.ResumeLayout(false);
            brandPanel.ResumeLayout(false);
            mainPanel.ResumeLayout(false);
            contentPanel.ResumeLayout(false);
            logCardPanel.ResumeLayout(false);
            logLayout.ResumeLayout(false);
            logLayout.PerformLayout();
            filterFlowPanel.ResumeLayout(false);
            fromFilterPanel.ResumeLayout(false);
            toFilterPanel.ResumeLayout(false);
            userFilterPanel.ResumeLayout(false);
            roleFilterPanel.ResumeLayout(false);
            actionFilterPanel.ResumeLayout(false);
            actionFilterPanel.PerformLayout();
            filterButtonsPanel.ResumeLayout(false);
            ((ISupportInitialize)logGrid).EndInit();
            headerPanel.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion
    }
}

using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace Clinic_Appoinment_And_Patient_Record_System.Admin
{
    partial class adminProviders
    {
        private IContainer components = null;
        private Panel sidebarPanel;
        private Panel brandPanel;
        private Panel profilePanel;
        private Panel mainPanel;
        private Panel headerPanel;
        private Panel contentPanel;
        private Panel providersPanel;
        private Panel accountProfilePanel;
        private Panel weeklyPanel;
        private Panel blockedPanel;
        private FlowLayoutPanel navigationPanel;
        private FlowLayoutPanel providerActionsPanel;
        private FlowLayoutPanel weeklyActionsPanel;
        private FlowLayoutPanel blockedActionsPanel;
        private TableLayoutPanel workspaceLayout;
        private TableLayoutPanel providersLayout;
        private TableLayoutPanel providerContentLayout;
        private TableLayoutPanel profileEditorLayout;
        private TableLayoutPanel weeklyLayout;
        private TableLayoutPanel blockedLayout;
        private Label clinicNameLabel;
        private Label pageTitleLabel;
        private Label dateLabel;
        private Label adminNameLabel;
        private Label roleLabel;
        private Label providersTitleLabel;
        private Label profileTitleLabel;
        private Label providerNameLabel;
        private Label loginAccountLabel;
        private Label specialtyLabel;
        private Label phoneLabel;
        private Label statusLabel;
        private Label weeklyTitleLabel;
        private Label blockedTitleLabel;
        private Button dashboardButton;
        private Button usersButton;
        private Button providersButton;
        private Button settingsButton;
        private Button reportsButton;
        private Button accessLogButton;
        private Button logoutButton;
        private Button addProviderButton;
        private Button deactivateProviderButton;
        private Button saveProfileButton;
        private Button editHoursButton;
        private Button addBlockButton;
        private Button removeBlockButton;
        private DataGridView providersGrid;
        private DataGridView weeklyGrid;
        private DataGridView blockedGrid;
        private TextBox providerNameTextBox;
        private TextBox loginAccountTextBox;
        private TextBox specialtyTextBox;
        private TextBox phoneTextBox;
        private CheckBox providerActiveCheckBox;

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
            workspaceLayout = new TableLayoutPanel();
            providersPanel = new Panel();
            providersLayout = new TableLayoutPanel();
            providersTitleLabel = new Label();
            providersGrid = new DataGridView();
            dataGridViewTextBoxColumn7 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn8 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn9 = new DataGridViewTextBoxColumn();
            providerActionsPanel = new FlowLayoutPanel();
            addProviderButton = new Button();
            deactivateProviderButton = new Button();
            providerContentLayout = new TableLayoutPanel();
            accountProfilePanel = new Panel();
            profileEditorLayout = new TableLayoutPanel();
            profileTitleLabel = new Label();
            providerNameLabel = new Label();
            providerNameTextBox = new TextBox();
            specialtyLabel = new Label();
            specialtyTextBox = new TextBox();
            loginAccountLabel = new Label();
            loginAccountTextBox = new TextBox();
            phoneLabel = new Label();
            phoneTextBox = new TextBox();
            statusLabel = new Label();
            providerActiveCheckBox = new CheckBox();
            saveProfileButton = new Button();
            lowerPanelsLayout = new TableLayoutPanel();
            weeklyPanel = new Panel();
            weeklyLayout = new TableLayoutPanel();
            weeklyTitleLabel = new Label();
            weeklyGrid = new DataGridView();
            dataGridViewTextBoxColumn1 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn2 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn3 = new DataGridViewTextBoxColumn();
            weeklyActionsPanel = new FlowLayoutPanel();
            editHoursButton = new Button();
            blockedPanel = new Panel();
            blockedLayout = new TableLayoutPanel();
            blockedTitleLabel = new Label();
            blockedGrid = new DataGridView();
            dataGridViewTextBoxColumn4 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn5 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn6 = new DataGridViewTextBoxColumn();
            blockedActionsPanel = new FlowLayoutPanel();
            addBlockButton = new Button();
            removeBlockButton = new Button();
            headerPanel = new Panel();
            dateLabel = new Label();
            pageTitleLabel = new Label();
            sidebarPanel.SuspendLayout();
            navigationPanel.SuspendLayout();
            profilePanel.SuspendLayout();
            brandPanel.SuspendLayout();
            mainPanel.SuspendLayout();
            contentPanel.SuspendLayout();
            workspaceLayout.SuspendLayout();
            providersPanel.SuspendLayout();
            providersLayout.SuspendLayout();
            ((ISupportInitialize)providersGrid).BeginInit();
            providerActionsPanel.SuspendLayout();
            providerContentLayout.SuspendLayout();
            accountProfilePanel.SuspendLayout();
            profileEditorLayout.SuspendLayout();
            lowerPanelsLayout.SuspendLayout();
            weeklyPanel.SuspendLayout();
            weeklyLayout.SuspendLayout();
            ((ISupportInitialize)weeklyGrid).BeginInit();
            weeklyActionsPanel.SuspendLayout();
            blockedPanel.SuspendLayout();
            blockedLayout.SuspendLayout();
            ((ISupportInitialize)blockedGrid).BeginInit();
            blockedActionsPanel.SuspendLayout();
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
            providersButton.BackColor = Color.FromArgb(0, 137, 125);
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
            contentPanel.Controls.Add(workspaceLayout);
            contentPanel.Dock = DockStyle.Fill;
            contentPanel.Location = new Point(0, 88);
            contentPanel.Margin = new Padding(3, 4, 3, 4);
            contentPanel.Name = "contentPanel";
            contentPanel.Padding = new Padding(21, 24, 21, 24);
            contentPanel.Size = new Size(1033, 692);
            contentPanel.TabIndex = 0;
            // 
            // workspaceLayout
            // 
            workspaceLayout.BackColor = Color.FromArgb(243, 246, 249);
            workspaceLayout.ColumnCount = 2;
            workspaceLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 30F));
            workspaceLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 70F));
            workspaceLayout.Controls.Add(providersPanel, 0, 0);
            workspaceLayout.Controls.Add(providerContentLayout, 1, 0);
            workspaceLayout.Dock = DockStyle.Fill;
            workspaceLayout.Location = new Point(21, 24);
            workspaceLayout.Margin = new Padding(3, 4, 3, 4);
            workspaceLayout.Name = "workspaceLayout";
            workspaceLayout.RowCount = 1;
            workspaceLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            workspaceLayout.Size = new Size(991, 644);
            workspaceLayout.TabIndex = 0;
            // 
            // providersPanel
            // 
            providersPanel.BackColor = Color.White;
            providersPanel.BorderStyle = BorderStyle.FixedSingle;
            providersPanel.Controls.Add(providersLayout);
            providersPanel.Dock = DockStyle.Fill;
            providersPanel.Location = new Point(0, 0);
            providersPanel.Margin = new Padding(0, 0, 16, 0);
            providersPanel.Name = "providersPanel";
            providersPanel.Padding = new Padding(18, 13, 18, 19);
            providersPanel.Size = new Size(281, 644);
            providersPanel.TabIndex = 0;
            // 
            // providersLayout
            // 
            providersLayout.ColumnCount = 1;
            providersLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            providersLayout.Controls.Add(providersTitleLabel, 0, 0);
            providersLayout.Controls.Add(providersGrid, 0, 1);
            providersLayout.Controls.Add(providerActionsPanel, 0, 2);
            providersLayout.Dock = DockStyle.Fill;
            providersLayout.Location = new Point(18, 13);
            providersLayout.Margin = new Padding(3, 4, 3, 4);
            providersLayout.Name = "providersLayout";
            providersLayout.RowCount = 3;
            providersLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 45F));
            providersLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            providersLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 64F));
            providersLayout.Size = new Size(243, 610);
            providersLayout.TabIndex = 0;
            // 
            // providersTitleLabel
            // 
            providersTitleLabel.Dock = DockStyle.Fill;
            providersTitleLabel.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            providersTitleLabel.ForeColor = Color.FromArgb(53, 65, 77);
            providersTitleLabel.Location = new Point(3, 0);
            providersTitleLabel.Name = "providersTitleLabel";
            providersTitleLabel.Size = new Size(237, 45);
            providersTitleLabel.TabIndex = 0;
            providersTitleLabel.Text = "Providers";
            providersTitleLabel.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // providersGrid
            // 
            providersGrid.AllowUserToAddRows = false;
            providersGrid.AllowUserToDeleteRows = false;
            providersGrid.AllowUserToResizeRows = false;
            providersGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            providersGrid.BackgroundColor = Color.White;
            providersGrid.BorderStyle = BorderStyle.None;
            providersGrid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            providersGrid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(239, 243, 246);
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            dataGridViewCellStyle1.ForeColor = Color.FromArgb(53, 65, 77);
            dataGridViewCellStyle1.SelectionBackColor = Color.FromArgb(239, 243, 246);
            dataGridViewCellStyle1.SelectionForeColor = Color.FromArgb(53, 65, 77);
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            providersGrid.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            providersGrid.ColumnHeadersHeight = 36;
            providersGrid.Columns.AddRange(new DataGridViewColumn[] { dataGridViewTextBoxColumn7, dataGridViewTextBoxColumn8, dataGridViewTextBoxColumn9 });
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = SystemColors.Window;
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle2.ForeColor = Color.FromArgb(53, 65, 77);
            dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(207, 236, 232);
            dataGridViewCellStyle2.SelectionForeColor = Color.FromArgb(53, 65, 77);
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
            providersGrid.DefaultCellStyle = dataGridViewCellStyle2;
            providersGrid.Dock = DockStyle.Fill;
            providersGrid.EnableHeadersVisualStyles = false;
            providersGrid.GridColor = Color.FromArgb(220, 226, 232);
            providersGrid.Location = new Point(3, 49);
            providersGrid.Margin = new Padding(3, 4, 3, 4);
            providersGrid.MultiSelect = false;
            providersGrid.Name = "providersGrid";
            providersGrid.ReadOnly = true;
            providersGrid.RowHeadersVisible = false;
            providersGrid.RowHeadersWidth = 51;
            providersGrid.RowTemplate.Height = 31;
            providersGrid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            providersGrid.Size = new Size(237, 493);
            providersGrid.TabIndex = 1;
            // 
            // dataGridViewTextBoxColumn7
            // 
            dataGridViewTextBoxColumn7.HeaderText = "Name";
            dataGridViewTextBoxColumn7.MinimumWidth = 6;
            dataGridViewTextBoxColumn7.Name = "dataGridViewTextBoxColumn7";
            dataGridViewTextBoxColumn7.ReadOnly = true;
            // 
            // dataGridViewTextBoxColumn8
            // 
            dataGridViewTextBoxColumn8.HeaderText = "Specialty";
            dataGridViewTextBoxColumn8.MinimumWidth = 6;
            dataGridViewTextBoxColumn8.Name = "dataGridViewTextBoxColumn8";
            dataGridViewTextBoxColumn8.ReadOnly = true;
            // 
            // dataGridViewTextBoxColumn9
            // 
            dataGridViewTextBoxColumn9.HeaderText = "Status";
            dataGridViewTextBoxColumn9.MinimumWidth = 6;
            dataGridViewTextBoxColumn9.Name = "dataGridViewTextBoxColumn9";
            dataGridViewTextBoxColumn9.ReadOnly = true;
            // 
            // providerActionsPanel
            // 
            providerActionsPanel.Controls.Add(addProviderButton);
            providerActionsPanel.Controls.Add(deactivateProviderButton);
            providerActionsPanel.Dock = DockStyle.Fill;
            providerActionsPanel.Location = new Point(3, 550);
            providerActionsPanel.Margin = new Padding(3, 4, 3, 4);
            providerActionsPanel.Name = "providerActionsPanel";
            providerActionsPanel.Size = new Size(237, 56);
            providerActionsPanel.TabIndex = 2;
            providerActionsPanel.WrapContents = false;
            // 
            // addProviderButton
            // 
            addProviderButton.BackColor = Color.FromArgb(0, 137, 125);
            addProviderButton.FlatAppearance.BorderSize = 0;
            addProviderButton.FlatStyle = FlatStyle.Flat;
            addProviderButton.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            addProviderButton.ForeColor = Color.White;
            addProviderButton.Location = new Point(0, 8);
            addProviderButton.Margin = new Padding(0, 8, 9, 0);
            addProviderButton.Name = "addProviderButton";
            addProviderButton.Size = new Size(88, 45);
            addProviderButton.TabIndex = 0;
            addProviderButton.Text = "+ Add";
            addProviderButton.UseVisualStyleBackColor = false;
            // 
            // deactivateProviderButton
            // 
            deactivateProviderButton.BackColor = Color.White;
            deactivateProviderButton.FlatAppearance.BorderColor = Color.FromArgb(218, 225, 232);
            deactivateProviderButton.FlatStyle = FlatStyle.Flat;
            deactivateProviderButton.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            deactivateProviderButton.ForeColor = Color.FromArgb(53, 65, 77);
            deactivateProviderButton.Location = new Point(97, 8);
            deactivateProviderButton.Margin = new Padding(0, 8, 9, 0);
            deactivateProviderButton.Name = "deactivateProviderButton";
            deactivateProviderButton.Size = new Size(98, 45);
            deactivateProviderButton.TabIndex = 1;
            deactivateProviderButton.Text = "Deactivate";
            deactivateProviderButton.UseVisualStyleBackColor = false;
            // 
            // providerContentLayout
            // 
            providerContentLayout.BackColor = Color.FromArgb(243, 246, 249);
            providerContentLayout.ColumnCount = 1;
            providerContentLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            providerContentLayout.Controls.Add(accountProfilePanel, 0, 0);
            providerContentLayout.Controls.Add(lowerPanelsLayout, 0, 1);
            providerContentLayout.Dock = DockStyle.Fill;
            providerContentLayout.Location = new Point(300, 4);
            providerContentLayout.Margin = new Padding(3, 4, 3, 4);
            providerContentLayout.Name = "providerContentLayout";
            providerContentLayout.RowCount = 2;
            providerContentLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 300F));
            providerContentLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            providerContentLayout.Size = new Size(688, 636);
            providerContentLayout.TabIndex = 1;
            // 
            // accountProfilePanel
            // 
            accountProfilePanel.BackColor = Color.White;
            accountProfilePanel.BorderStyle = BorderStyle.FixedSingle;
            accountProfilePanel.Controls.Add(profileEditorLayout);
            accountProfilePanel.Dock = DockStyle.Fill;
            accountProfilePanel.Location = new Point(0, 0);
            accountProfilePanel.Margin = new Padding(0, 0, 0, 19);
            accountProfilePanel.Name = "accountProfilePanel";
            accountProfilePanel.Padding = new Padding(18, 13, 18, 19);
            accountProfilePanel.Size = new Size(688, 281);
            accountProfilePanel.TabIndex = 0;
            // 
            // profileEditorLayout
            // 
            profileEditorLayout.ColumnCount = 4;
            profileEditorLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 128F));
            profileEditorLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            profileEditorLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 128F));
            profileEditorLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            profileEditorLayout.Controls.Add(profileTitleLabel, 0, 0);
            profileEditorLayout.Controls.Add(providerNameLabel, 0, 1);
            profileEditorLayout.Controls.Add(providerNameTextBox, 1, 1);
            profileEditorLayout.Controls.Add(specialtyLabel, 2, 1);
            profileEditorLayout.Controls.Add(specialtyTextBox, 3, 1);
            profileEditorLayout.Controls.Add(loginAccountLabel, 0, 2);
            profileEditorLayout.Controls.Add(loginAccountTextBox, 1, 2);
            profileEditorLayout.Controls.Add(phoneLabel, 2, 2);
            profileEditorLayout.Controls.Add(phoneTextBox, 3, 2);
            profileEditorLayout.Controls.Add(statusLabel, 0, 3);
            profileEditorLayout.Controls.Add(providerActiveCheckBox, 1, 3);
            profileEditorLayout.Controls.Add(saveProfileButton, 0, 5);
            profileEditorLayout.Dock = DockStyle.Fill;
            profileEditorLayout.Location = new Point(18, 13);
            profileEditorLayout.Margin = new Padding(3, 4, 3, 4);
            profileEditorLayout.Name = "profileEditorLayout";
            profileEditorLayout.RowCount = 6;
            profileEditorLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 45F));
            profileEditorLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 48F));
            profileEditorLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 48F));
            profileEditorLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
            profileEditorLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            profileEditorLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 53F));
            profileEditorLayout.Size = new Size(650, 247);
            profileEditorLayout.TabIndex = 0;
            // 
            // profileTitleLabel
            // 
            profileEditorLayout.SetColumnSpan(profileTitleLabel, 4);
            profileTitleLabel.Dock = DockStyle.Fill;
            profileTitleLabel.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            profileTitleLabel.ForeColor = Color.FromArgb(53, 65, 77);
            profileTitleLabel.Location = new Point(3, 0);
            profileTitleLabel.Name = "profileTitleLabel";
            profileTitleLabel.Size = new Size(644, 45);
            profileTitleLabel.TabIndex = 0;
            profileTitleLabel.Text = "Provider profile";
            profileTitleLabel.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // providerNameLabel
            // 
            providerNameLabel.Dock = DockStyle.Fill;
            providerNameLabel.Font = new Font("Segoe UI", 9F);
            providerNameLabel.ForeColor = Color.FromArgb(111, 124, 139);
            providerNameLabel.Location = new Point(3, 45);
            providerNameLabel.Name = "providerNameLabel";
            providerNameLabel.Size = new Size(122, 48);
            providerNameLabel.TabIndex = 1;
            providerNameLabel.Text = "Name *";
            providerNameLabel.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // providerNameTextBox
            // 
            providerNameTextBox.Dock = DockStyle.Fill;
            providerNameTextBox.Font = new Font("Segoe UI", 9F);
            providerNameTextBox.Location = new Point(137, 49);
            providerNameTextBox.Margin = new Padding(9, 4, 9, 4);
            providerNameTextBox.MaxLength = 100;
            providerNameTextBox.Name = "providerNameTextBox";
            providerNameTextBox.Size = new Size(179, 27);
            providerNameTextBox.TabIndex = 2;
            // 
            // specialtyLabel
            // 
            specialtyLabel.Dock = DockStyle.Fill;
            specialtyLabel.Font = new Font("Segoe UI", 9F);
            specialtyLabel.ForeColor = Color.FromArgb(111, 124, 139);
            specialtyLabel.Location = new Point(328, 45);
            specialtyLabel.Name = "specialtyLabel";
            specialtyLabel.Size = new Size(122, 48);
            specialtyLabel.TabIndex = 3;
            specialtyLabel.Text = "Specialty *";
            specialtyLabel.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // specialtyTextBox
            // 
            specialtyTextBox.Dock = DockStyle.Fill;
            specialtyTextBox.Font = new Font("Segoe UI", 9F);
            specialtyTextBox.Location = new Point(462, 49);
            specialtyTextBox.Margin = new Padding(9, 4, 0, 4);
            specialtyTextBox.MaxLength = 80;
            specialtyTextBox.Name = "specialtyTextBox";
            specialtyTextBox.Size = new Size(188, 27);
            specialtyTextBox.TabIndex = 4;
            // 
            // loginAccountLabel
            // 
            loginAccountLabel.Dock = DockStyle.Fill;
            loginAccountLabel.Font = new Font("Segoe UI", 9F);
            loginAccountLabel.ForeColor = Color.FromArgb(111, 124, 139);
            loginAccountLabel.Location = new Point(3, 93);
            loginAccountLabel.Name = "loginAccountLabel";
            loginAccountLabel.Size = new Size(122, 48);
            loginAccountLabel.TabIndex = 5;
            loginAccountLabel.Text = "Login account *";
            loginAccountLabel.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // loginAccountTextBox
            // 
            loginAccountTextBox.Dock = DockStyle.Fill;
            loginAccountTextBox.Font = new Font("Segoe UI", 9F);
            loginAccountTextBox.Location = new Point(137, 97);
            loginAccountTextBox.Margin = new Padding(9, 4, 9, 4);
            loginAccountTextBox.MaxLength = 50;
            loginAccountTextBox.Name = "loginAccountTextBox";
            loginAccountTextBox.Size = new Size(179, 27);
            loginAccountTextBox.TabIndex = 6;
            // 
            // phoneLabel
            // 
            phoneLabel.Dock = DockStyle.Fill;
            phoneLabel.Font = new Font("Segoe UI", 9F);
            phoneLabel.ForeColor = Color.FromArgb(111, 124, 139);
            phoneLabel.Location = new Point(328, 93);
            phoneLabel.Name = "phoneLabel";
            phoneLabel.Size = new Size(122, 48);
            phoneLabel.TabIndex = 7;
            phoneLabel.Text = "Phone";
            phoneLabel.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // phoneTextBox
            // 
            phoneTextBox.Dock = DockStyle.Fill;
            phoneTextBox.Font = new Font("Segoe UI", 9F);
            phoneTextBox.Location = new Point(462, 97);
            phoneTextBox.Margin = new Padding(9, 4, 0, 4);
            phoneTextBox.MaxLength = 20;
            phoneTextBox.Name = "phoneTextBox";
            phoneTextBox.Size = new Size(188, 27);
            phoneTextBox.TabIndex = 8;
            // 
            // statusLabel
            // 
            statusLabel.Dock = DockStyle.Fill;
            statusLabel.Font = new Font("Segoe UI", 9F);
            statusLabel.ForeColor = Color.FromArgb(111, 124, 139);
            statusLabel.Location = new Point(3, 141);
            statusLabel.Name = "statusLabel";
            statusLabel.Size = new Size(122, 40);
            statusLabel.TabIndex = 9;
            statusLabel.Text = "Status";
            statusLabel.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // providerActiveCheckBox
            // 
            providerActiveCheckBox.AutoSize = true;
            providerActiveCheckBox.Checked = true;
            providerActiveCheckBox.CheckState = CheckState.Checked;
            providerActiveCheckBox.Font = new Font("Segoe UI", 9F);
            providerActiveCheckBox.Location = new Point(131, 145);
            providerActiveCheckBox.Margin = new Padding(3, 4, 3, 4);
            providerActiveCheckBox.Name = "providerActiveCheckBox";
            providerActiveCheckBox.Size = new Size(72, 24);
            providerActiveCheckBox.TabIndex = 10;
            providerActiveCheckBox.Text = "Active";
            // 
            // saveProfileButton
            // 
            saveProfileButton.BackColor = Color.FromArgb(0, 137, 125);
            profileEditorLayout.SetColumnSpan(saveProfileButton, 4);
            saveProfileButton.FlatAppearance.BorderSize = 0;
            saveProfileButton.FlatStyle = FlatStyle.Flat;
            saveProfileButton.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            saveProfileButton.ForeColor = Color.White;
            saveProfileButton.Location = new Point(0, 199);
            saveProfileButton.Margin = new Padding(0, 5, 0, 0);
            saveProfileButton.Name = "saveProfileButton";
            saveProfileButton.Size = new Size(142, 45);
            saveProfileButton.TabIndex = 11;
            saveProfileButton.Text = "Save Profile";
            saveProfileButton.UseVisualStyleBackColor = false;
            // 
            // lowerPanelsLayout
            // 
            lowerPanelsLayout.BackColor = Color.FromArgb(243, 246, 249);
            lowerPanelsLayout.ColumnCount = 2;
            lowerPanelsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            lowerPanelsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            lowerPanelsLayout.Controls.Add(weeklyPanel, 0, 0);
            lowerPanelsLayout.Controls.Add(blockedPanel, 1, 0);
            lowerPanelsLayout.Dock = DockStyle.Fill;
            lowerPanelsLayout.Location = new Point(3, 304);
            lowerPanelsLayout.Margin = new Padding(3, 4, 3, 4);
            lowerPanelsLayout.Name = "lowerPanelsLayout";
            lowerPanelsLayout.RowCount = 1;
            lowerPanelsLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            lowerPanelsLayout.Size = new Size(682, 328);
            lowerPanelsLayout.TabIndex = 1;
            // 
            // weeklyPanel
            // 
            weeklyPanel.BackColor = Color.White;
            weeklyPanel.BorderStyle = BorderStyle.FixedSingle;
            weeklyPanel.Controls.Add(weeklyLayout);
            weeklyPanel.Dock = DockStyle.Fill;
            weeklyPanel.Location = new Point(0, 0);
            weeklyPanel.Margin = new Padding(0, 0, 16, 0);
            weeklyPanel.Name = "weeklyPanel";
            weeklyPanel.Padding = new Padding(18, 13, 18, 19);
            weeklyPanel.Size = new Size(325, 328);
            weeklyPanel.TabIndex = 0;
            // 
            // weeklyLayout
            // 
            weeklyLayout.ColumnCount = 1;
            weeklyLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            weeklyLayout.Controls.Add(weeklyTitleLabel, 0, 0);
            weeklyLayout.Controls.Add(weeklyGrid, 0, 1);
            weeklyLayout.Controls.Add(weeklyActionsPanel, 0, 2);
            weeklyLayout.Dock = DockStyle.Fill;
            weeklyLayout.Location = new Point(18, 13);
            weeklyLayout.Margin = new Padding(3, 4, 3, 4);
            weeklyLayout.Name = "weeklyLayout";
            weeklyLayout.RowCount = 3;
            weeklyLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 45F));
            weeklyLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            weeklyLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 64F));
            weeklyLayout.Size = new Size(287, 294);
            weeklyLayout.TabIndex = 0;
            // 
            // weeklyTitleLabel
            // 
            weeklyTitleLabel.Dock = DockStyle.Fill;
            weeklyTitleLabel.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            weeklyTitleLabel.ForeColor = Color.FromArgb(53, 65, 77);
            weeklyTitleLabel.Location = new Point(3, 0);
            weeklyTitleLabel.Name = "weeklyTitleLabel";
            weeklyTitleLabel.Size = new Size(281, 45);
            weeklyTitleLabel.TabIndex = 0;
            weeklyTitleLabel.Text = "Weekly availability";
            weeklyTitleLabel.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // weeklyGrid
            // 
            weeklyGrid.AllowUserToAddRows = false;
            weeklyGrid.AllowUserToDeleteRows = false;
            weeklyGrid.AllowUserToResizeRows = false;
            weeklyGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            weeklyGrid.BackgroundColor = Color.White;
            weeklyGrid.BorderStyle = BorderStyle.None;
            weeklyGrid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            weeklyGrid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = Color.FromArgb(239, 243, 246);
            dataGridViewCellStyle3.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            dataGridViewCellStyle3.ForeColor = Color.FromArgb(53, 65, 77);
            dataGridViewCellStyle3.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle3.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.True;
            weeklyGrid.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle3;
            weeklyGrid.ColumnHeadersHeight = 36;
            weeklyGrid.Columns.AddRange(new DataGridViewColumn[] { dataGridViewTextBoxColumn1, dataGridViewTextBoxColumn2, dataGridViewTextBoxColumn3 });
            dataGridViewCellStyle4.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle4.BackColor = SystemColors.Window;
            dataGridViewCellStyle4.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle4.ForeColor = Color.FromArgb(53, 65, 77);
            dataGridViewCellStyle4.SelectionBackColor = Color.White;
            dataGridViewCellStyle4.SelectionForeColor = Color.FromArgb(53, 65, 77);
            dataGridViewCellStyle4.WrapMode = DataGridViewTriState.False;
            weeklyGrid.DefaultCellStyle = dataGridViewCellStyle4;
            weeklyGrid.Dock = DockStyle.Fill;
            weeklyGrid.EnableHeadersVisualStyles = false;
            weeklyGrid.GridColor = Color.FromArgb(220, 226, 232);
            weeklyGrid.Location = new Point(3, 49);
            weeklyGrid.Margin = new Padding(3, 4, 3, 4);
            weeklyGrid.Name = "weeklyGrid";
            weeklyGrid.ReadOnly = true;
            weeklyGrid.RowHeadersVisible = false;
            weeklyGrid.RowHeadersWidth = 51;
            weeklyGrid.RowTemplate.Height = 31;
            weeklyGrid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            weeklyGrid.Size = new Size(281, 177);
            weeklyGrid.TabIndex = 1;
            // 
            // dataGridViewTextBoxColumn1
            // 
            dataGridViewTextBoxColumn1.HeaderText = "Day";
            dataGridViewTextBoxColumn1.MinimumWidth = 6;
            dataGridViewTextBoxColumn1.Name = "dataGridViewTextBoxColumn1";
            dataGridViewTextBoxColumn1.ReadOnly = true;
            // 
            // dataGridViewTextBoxColumn2
            // 
            dataGridViewTextBoxColumn2.HeaderText = "Hours";
            dataGridViewTextBoxColumn2.MinimumWidth = 6;
            dataGridViewTextBoxColumn2.Name = "dataGridViewTextBoxColumn2";
            dataGridViewTextBoxColumn2.ReadOnly = true;
            // 
            // dataGridViewTextBoxColumn3
            // 
            dataGridViewTextBoxColumn3.HeaderText = "Break";
            dataGridViewTextBoxColumn3.MinimumWidth = 6;
            dataGridViewTextBoxColumn3.Name = "dataGridViewTextBoxColumn3";
            dataGridViewTextBoxColumn3.ReadOnly = true;
            // 
            // weeklyActionsPanel
            // 
            weeklyActionsPanel.Controls.Add(editHoursButton);
            weeklyActionsPanel.Dock = DockStyle.Fill;
            weeklyActionsPanel.Location = new Point(3, 234);
            weeklyActionsPanel.Margin = new Padding(3, 4, 3, 4);
            weeklyActionsPanel.Name = "weeklyActionsPanel";
            weeklyActionsPanel.Size = new Size(281, 56);
            weeklyActionsPanel.TabIndex = 2;
            weeklyActionsPanel.WrapContents = false;
            // 
            // editHoursButton
            // 
            editHoursButton.BackColor = Color.White;
            editHoursButton.FlatAppearance.BorderColor = Color.FromArgb(218, 225, 232);
            editHoursButton.FlatStyle = FlatStyle.Flat;
            editHoursButton.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            editHoursButton.ForeColor = Color.FromArgb(53, 65, 77);
            editHoursButton.Location = new Point(0, 8);
            editHoursButton.Margin = new Padding(0, 8, 9, 0);
            editHoursButton.Name = "editHoursButton";
            editHoursButton.Size = new Size(117, 45);
            editHoursButton.TabIndex = 0;
            editHoursButton.Text = "Edit Hours";
            editHoursButton.UseVisualStyleBackColor = false;
            // 
            // blockedPanel
            // 
            blockedPanel.BackColor = Color.White;
            blockedPanel.BorderStyle = BorderStyle.FixedSingle;
            blockedPanel.Controls.Add(blockedLayout);
            blockedPanel.Dock = DockStyle.Fill;
            blockedPanel.Location = new Point(341, 0);
            blockedPanel.Margin = new Padding(0);
            blockedPanel.Name = "blockedPanel";
            blockedPanel.Padding = new Padding(18, 13, 18, 19);
            blockedPanel.Size = new Size(341, 328);
            blockedPanel.TabIndex = 1;
            // 
            // blockedLayout
            // 
            blockedLayout.ColumnCount = 1;
            blockedLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            blockedLayout.Controls.Add(blockedTitleLabel, 0, 0);
            blockedLayout.Controls.Add(blockedGrid, 0, 1);
            blockedLayout.Controls.Add(blockedActionsPanel, 0, 2);
            blockedLayout.Dock = DockStyle.Fill;
            blockedLayout.Location = new Point(18, 13);
            blockedLayout.Margin = new Padding(3, 4, 3, 4);
            blockedLayout.Name = "blockedLayout";
            blockedLayout.RowCount = 3;
            blockedLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 45F));
            blockedLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            blockedLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 64F));
            blockedLayout.Size = new Size(303, 294);
            blockedLayout.TabIndex = 0;
            // 
            // blockedTitleLabel
            // 
            blockedTitleLabel.Dock = DockStyle.Fill;
            blockedTitleLabel.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            blockedTitleLabel.ForeColor = Color.FromArgb(53, 65, 77);
            blockedTitleLabel.Location = new Point(3, 0);
            blockedTitleLabel.Name = "blockedTitleLabel";
            blockedTitleLabel.Size = new Size(297, 45);
            blockedTitleLabel.TabIndex = 0;
            blockedTitleLabel.Text = "Blocked time (leave, meetings)";
            blockedTitleLabel.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // blockedGrid
            // 
            blockedGrid.AllowUserToAddRows = false;
            blockedGrid.AllowUserToDeleteRows = false;
            blockedGrid.AllowUserToResizeRows = false;
            blockedGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            blockedGrid.BackgroundColor = Color.White;
            blockedGrid.BorderStyle = BorderStyle.None;
            blockedGrid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            blockedGrid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle5.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle5.BackColor = Color.FromArgb(239, 243, 246);
            dataGridViewCellStyle5.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            dataGridViewCellStyle5.ForeColor = Color.FromArgb(53, 65, 77);
            dataGridViewCellStyle5.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle5.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle5.WrapMode = DataGridViewTriState.True;
            blockedGrid.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle5;
            blockedGrid.ColumnHeadersHeight = 36;
            blockedGrid.Columns.AddRange(new DataGridViewColumn[] { dataGridViewTextBoxColumn4, dataGridViewTextBoxColumn5, dataGridViewTextBoxColumn6 });
            dataGridViewCellStyle6.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle6.BackColor = SystemColors.Window;
            dataGridViewCellStyle6.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle6.ForeColor = Color.FromArgb(53, 65, 77);
            dataGridViewCellStyle6.SelectionBackColor = Color.FromArgb(207, 236, 232);
            dataGridViewCellStyle6.SelectionForeColor = Color.FromArgb(53, 65, 77);
            dataGridViewCellStyle6.WrapMode = DataGridViewTriState.False;
            blockedGrid.DefaultCellStyle = dataGridViewCellStyle6;
            blockedGrid.Dock = DockStyle.Fill;
            blockedGrid.EnableHeadersVisualStyles = false;
            blockedGrid.GridColor = Color.FromArgb(220, 226, 232);
            blockedGrid.Location = new Point(3, 49);
            blockedGrid.Margin = new Padding(3, 4, 3, 4);
            blockedGrid.MultiSelect = false;
            blockedGrid.Name = "blockedGrid";
            blockedGrid.ReadOnly = true;
            blockedGrid.RowHeadersVisible = false;
            blockedGrid.RowHeadersWidth = 51;
            blockedGrid.RowTemplate.Height = 31;
            blockedGrid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            blockedGrid.Size = new Size(297, 177);
            blockedGrid.TabIndex = 1;
            // 
            // dataGridViewTextBoxColumn4
            // 
            dataGridViewTextBoxColumn4.HeaderText = "From";
            dataGridViewTextBoxColumn4.MinimumWidth = 6;
            dataGridViewTextBoxColumn4.Name = "dataGridViewTextBoxColumn4";
            dataGridViewTextBoxColumn4.ReadOnly = true;
            // 
            // dataGridViewTextBoxColumn5
            // 
            dataGridViewTextBoxColumn5.HeaderText = "To";
            dataGridViewTextBoxColumn5.MinimumWidth = 6;
            dataGridViewTextBoxColumn5.Name = "dataGridViewTextBoxColumn5";
            dataGridViewTextBoxColumn5.ReadOnly = true;
            // 
            // dataGridViewTextBoxColumn6
            // 
            dataGridViewTextBoxColumn6.HeaderText = "Reason";
            dataGridViewTextBoxColumn6.MinimumWidth = 6;
            dataGridViewTextBoxColumn6.Name = "dataGridViewTextBoxColumn6";
            dataGridViewTextBoxColumn6.ReadOnly = true;
            // 
            // blockedActionsPanel
            // 
            blockedActionsPanel.Controls.Add(addBlockButton);
            blockedActionsPanel.Controls.Add(removeBlockButton);
            blockedActionsPanel.Dock = DockStyle.Fill;
            blockedActionsPanel.Location = new Point(3, 234);
            blockedActionsPanel.Margin = new Padding(3, 4, 3, 4);
            blockedActionsPanel.Name = "blockedActionsPanel";
            blockedActionsPanel.Size = new Size(297, 56);
            blockedActionsPanel.TabIndex = 2;
            blockedActionsPanel.WrapContents = false;
            // 
            // addBlockButton
            // 
            addBlockButton.BackColor = Color.FromArgb(0, 137, 125);
            addBlockButton.FlatAppearance.BorderSize = 0;
            addBlockButton.FlatStyle = FlatStyle.Flat;
            addBlockButton.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            addBlockButton.ForeColor = Color.White;
            addBlockButton.Location = new Point(0, 8);
            addBlockButton.Margin = new Padding(0, 8, 9, 0);
            addBlockButton.Name = "addBlockButton";
            addBlockButton.Size = new Size(112, 45);
            addBlockButton.TabIndex = 0;
            addBlockButton.Text = "Add Block";
            addBlockButton.UseVisualStyleBackColor = false;
            // 
            // removeBlockButton
            // 
            removeBlockButton.BackColor = Color.FromArgb(197, 45, 45);
            removeBlockButton.FlatAppearance.BorderSize = 0;
            removeBlockButton.FlatStyle = FlatStyle.Flat;
            removeBlockButton.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            removeBlockButton.ForeColor = Color.White;
            removeBlockButton.Location = new Point(121, 8);
            removeBlockButton.Margin = new Padding(0, 8, 9, 0);
            removeBlockButton.Name = "removeBlockButton";
            removeBlockButton.Size = new Size(107, 45);
            removeBlockButton.TabIndex = 1;
            removeBlockButton.Text = "Remove";
            removeBlockButton.UseVisualStyleBackColor = false;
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
            pageTitleLabel.Size = new Size(640, 88);
            pageTitleLabel.TabIndex = 1;
            pageTitleLabel.Text = "Provider and schedule management";
            pageTitleLabel.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // adminProviders
            // 
            AcceptButton = saveProfileButton;
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(243, 246, 249);
            ClientSize = new Size(1280, 780);
            Controls.Add(mainPanel);
            Controls.Add(sidebarPanel);
            Margin = new Padding(3, 4, 3, 4);
            MinimumSize = new Size(1120, 760);
            Name = "adminProviders";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Family Care Clinic | Providers";
            sidebarPanel.ResumeLayout(false);
            navigationPanel.ResumeLayout(false);
            profilePanel.ResumeLayout(false);
            brandPanel.ResumeLayout(false);
            mainPanel.ResumeLayout(false);
            contentPanel.ResumeLayout(false);
            workspaceLayout.ResumeLayout(false);
            providersPanel.ResumeLayout(false);
            providersLayout.ResumeLayout(false);
            ((ISupportInitialize)providersGrid).EndInit();
            providerActionsPanel.ResumeLayout(false);
            providerContentLayout.ResumeLayout(false);
            accountProfilePanel.ResumeLayout(false);
            profileEditorLayout.ResumeLayout(false);
            profileEditorLayout.PerformLayout();
            lowerPanelsLayout.ResumeLayout(false);
            weeklyPanel.ResumeLayout(false);
            weeklyLayout.ResumeLayout(false);
            ((ISupportInitialize)weeklyGrid).EndInit();
            weeklyActionsPanel.ResumeLayout(false);
            blockedPanel.ResumeLayout(false);
            blockedLayout.ResumeLayout(false);
            ((ISupportInitialize)blockedGrid).EndInit();
            blockedActionsPanel.ResumeLayout(false);
            headerPanel.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private TableLayoutPanel lowerPanelsLayout;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn7;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn8;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn9;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn1;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn2;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn3;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn4;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn5;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn6;
    }
}

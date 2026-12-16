using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace Clinic_Appoinment_And_Patient_Record_System.Admin
{
    partial class adminUsers
    {
        private IContainer components = null;
        private Panel sidebarPanel;
        private Panel brandPanel;
        private Panel profilePanel;
        private Panel mainPanel;
        private Panel headerPanel;
        private Panel contentPanel;
        private Panel accountsPanel;
        private Panel searchPanel;
        private Panel editPanel;
        private FlowLayoutPanel navigationPanel;
        private FlowLayoutPanel accountActionsPanel;
        private FlowLayoutPanel editorActionsPanel;
        private TableLayoutPanel workspaceLayout;
        private TableLayoutPanel accountsLayout;
        private TableLayoutPanel editorLayout;
        private Label clinicNameLabel;
        private Label dashboardTitleLabel;
        private Label dateLabel;
        private Label adminNameLabel;
        private Label roleLabel;
        private Label accountsTitleLabel;
        private Label searchLabel;
        private Label roleFilterLabel;
        private Label editorTitleLabel;
        private Label usernameLabel;
        private Label firstNameLabel;
        private Label lastNameLabel;
        private Label userRoleLabel;
        private Label emailLabel;
        private Label phoneLabel;
        private Label specialtyLabel;
        private TextBox specialtyTextBox;
        private Label passwordLabel;
        private Label accountNoteLabel;
        private Button dashboardButton;
        private Button usersButton;
        private Button providersButton;
        private Button settingsButton;
        private Button reportsButton;
        private Button accessLogButton;
        private Button logoutButton;
        private Button addUserButton;
        private Button resetPasswordButton;
        private Button deactivateButton;
        private Button saveChangesButton;
        private Button cancelButton;
        private TextBox searchTextBox;
        private ComboBox roleFilterComboBox;
        private CheckBox showInactiveCheckBox;
        private DataGridView usersGrid;
        private TextBox usernameTextBox;
        private TextBox firstNameTextBox;
        private TextBox lastNameTextBox;
        private ComboBox userRoleComboBox;
        private TextBox emailTextBox;
        private PhoneInput phoneTextBox;
        private TextBox passwordTextBox;
        private CheckBox accountActiveCheckBox;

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
            accountsPanel = new Panel();
            accountsLayout = new TableLayoutPanel();
            accountsTitleLabel = new Label();
            searchPanel = new Panel();
            searchLabel = new Label();
            searchTextBox = new TextBox();
            roleFilterLabel = new Label();
            roleFilterComboBox = new ComboBox();
            showInactiveCheckBox = new CheckBox();
            usersGrid = new DataGridView();
            dataGridViewTextBoxColumn1 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn2 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn3 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn4 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn5 = new DataGridViewTextBoxColumn();
            accountActionsPanel = new FlowLayoutPanel();
            addUserButton = new Button();
            resetPasswordButton = new Button();
            deactivateButton = new Button();
            editPanel = new Panel();
            editorLayout = new TableLayoutPanel();
            editorTitleLabel = new Label();
            usernameLabel = new Label();
            usernameTextBox = new TextBox();
            firstNameLabel = new Label();
            firstNameTextBox = new TextBox();
            lastNameLabel = new Label();
            lastNameTextBox = new TextBox();
            userRoleLabel = new Label();
            userRoleComboBox = new ComboBox();
            emailLabel = new Label();
            emailTextBox = new TextBox();
            phoneLabel = new Label();
            specialtyLabel = new Label();
            specialtyTextBox = new TextBox();
            phoneTextBox = new PhoneInput();
            passwordLabel = new Label();
            passwordTextBox = new TextBox();
            accountActiveCheckBox = new CheckBox();
            accountNoteLabel = new Label();
            editorActionsPanel = new FlowLayoutPanel();
            saveChangesButton = new Button();
            cancelButton = new Button();
            headerPanel = new Panel();
            dateLabel = new Label();
            dashboardTitleLabel = new Label();
            sidebarPanel.SuspendLayout();
            navigationPanel.SuspendLayout();
            profilePanel.SuspendLayout();
            brandPanel.SuspendLayout();
            mainPanel.SuspendLayout();
            contentPanel.SuspendLayout();
            workspaceLayout.SuspendLayout();
            accountsPanel.SuspendLayout();
            accountsLayout.SuspendLayout();
            searchPanel.SuspendLayout();
            ((ISupportInitialize)usersGrid).BeginInit();
            accountActionsPanel.SuspendLayout();
            editPanel.SuspendLayout();
            editorLayout.SuspendLayout();
            editorActionsPanel.SuspendLayout();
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
            usersButton.BackColor = Color.FromArgb(0, 137, 125);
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
            contentPanel.AutoScroll = true;
            contentPanel.BackColor = Color.FromArgb(243, 246, 249);
            contentPanel.Controls.Add(workspaceLayout);
            contentPanel.Dock = DockStyle.Fill;
            contentPanel.Location = new Point(0, 88);
            contentPanel.Margin = new Padding(3, 4, 3, 4);
            contentPanel.Name = "contentPanel";
            contentPanel.Padding = new Padding(21, 24, 21, 24);
            contentPanel.Size = new Size(1238, 936);
            contentPanel.TabIndex = 0;
            // 
            // workspaceLayout
            // 
            workspaceLayout.BackColor = Color.FromArgb(243, 246, 249);
            workspaceLayout.ColumnCount = 2;
            workspaceLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 65F));
            workspaceLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 35F));
            workspaceLayout.Controls.Add(accountsPanel, 0, 0);
            workspaceLayout.Controls.Add(editPanel, 1, 0);
            workspaceLayout.Dock = DockStyle.Fill;
            workspaceLayout.Location = new Point(21, 24);
            workspaceLayout.Margin = new Padding(3, 4, 3, 4);
            workspaceLayout.Name = "workspaceLayout";
            workspaceLayout.RowCount = 1;
            workspaceLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            workspaceLayout.Size = new Size(1196, 888);
            workspaceLayout.TabIndex = 0;
            // 
            // accountsPanel
            // 
            accountsPanel.BackColor = Color.White;
            accountsPanel.BorderStyle = BorderStyle.FixedSingle;
            accountsPanel.Controls.Add(accountsLayout);
            accountsPanel.Dock = DockStyle.Fill;
            accountsPanel.Location = new Point(0, 0);
            accountsPanel.Margin = new Padding(0, 0, 16, 0);
            accountsPanel.Name = "accountsPanel";
            accountsPanel.Padding = new Padding(18, 13, 18, 19);
            accountsPanel.Size = new Size(761, 888);
            accountsPanel.TabIndex = 0;
            // 
            // accountsLayout
            // 
            accountsLayout.ColumnCount = 1;
            accountsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            accountsLayout.Controls.Add(accountsTitleLabel, 0, 0);
            accountsLayout.Controls.Add(searchPanel, 0, 1);
            accountsLayout.Controls.Add(usersGrid, 0, 2);
            accountsLayout.Controls.Add(accountActionsPanel, 0, 3);
            accountsLayout.Dock = DockStyle.Fill;
            accountsLayout.Location = new Point(18, 13);
            accountsLayout.Margin = new Padding(3, 4, 3, 4);
            accountsLayout.Name = "accountsLayout";
            accountsLayout.RowCount = 4;
            accountsLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 45F));
            accountsLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 56F));
            accountsLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            accountsLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 64F));
            accountsLayout.Size = new Size(723, 854);
            accountsLayout.TabIndex = 0;
            // 
            // accountsTitleLabel
            // 
            accountsTitleLabel.Dock = DockStyle.Fill;
            accountsTitleLabel.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            accountsTitleLabel.ForeColor = Color.FromArgb(53, 65, 77);
            accountsTitleLabel.Location = new Point(3, 0);
            accountsTitleLabel.Name = "accountsTitleLabel";
            accountsTitleLabel.Size = new Size(717, 45);
            accountsTitleLabel.TabIndex = 0;
            accountsTitleLabel.Text = "Accounts";
            accountsTitleLabel.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // searchPanel
            // 
            searchPanel.BackColor = Color.White;
            searchPanel.Controls.Add(searchLabel);
            searchPanel.Controls.Add(searchTextBox);
            searchPanel.Controls.Add(roleFilterLabel);
            searchPanel.Controls.Add(roleFilterComboBox);
            searchPanel.Controls.Add(showInactiveCheckBox);
            searchPanel.Dock = DockStyle.Fill;
            searchPanel.Location = new Point(3, 49);
            searchPanel.Margin = new Padding(3, 4, 3, 4);
            searchPanel.Name = "searchPanel";
            searchPanel.Size = new Size(717, 48);
            searchPanel.TabIndex = 1;
            // 
            // searchLabel
            // 
            searchLabel.AutoSize = true;
            searchLabel.Font = new Font("Segoe UI", 9F);
            searchLabel.ForeColor = Color.FromArgb(53, 65, 77);
            searchLabel.Location = new Point(0, 11);
            searchLabel.Name = "searchLabel";
            searchLabel.Size = new Size(56, 20);
            searchLabel.TabIndex = 0;
            searchLabel.Visible = false;
            searchLabel.Text = "Search:";
            // 
            // searchTextBox
            // 
            searchTextBox.Font = new Font("Segoe UI", 9F);
            searchTextBox.Location = new Point(0, 4);
            searchTextBox.Margin = new Padding(3, 4, 3, 4);
            searchTextBox.Name = "searchTextBox";
            searchTextBox.Size = new Size(170, 27);
            searchTextBox.MaxLength = 100;
            searchTextBox.PlaceholderText = "Search name or username";
            searchTextBox.TabIndex = 1;
            // 
            // roleFilterLabel
            // 
            roleFilterLabel.AutoSize = true;
            roleFilterLabel.Font = new Font("Segoe UI", 9F);
            roleFilterLabel.ForeColor = Color.FromArgb(53, 65, 77);
            roleFilterLabel.Location = new Point(327, 11);
            roleFilterLabel.Name = "roleFilterLabel";
            roleFilterLabel.Size = new Size(42, 20);
            roleFilterLabel.TabIndex = 2;
            roleFilterLabel.Visible = false;
            roleFilterLabel.Text = "Role:";
            // 
            // roleFilterComboBox
            // 
            roleFilterComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
            roleFilterComboBox.Font = new Font("Segoe UI", 9F);
            roleFilterComboBox.FormattingEnabled = true;
            roleFilterComboBox.Items.AddRange(new object[] { "All roles", "Administrator", "Receptionist", "Provider" });
            roleFilterComboBox.Location = new Point(180, 4);
            roleFilterComboBox.Margin = new Padding(3, 4, 3, 4);
            roleFilterComboBox.Name = "roleFilterComboBox";
            roleFilterComboBox.Size = new Size(140, 28);
            roleFilterComboBox.TabIndex = 3;
            // 
            // showInactiveCheckBox
            // 
            showInactiveCheckBox.AutoSize = true;
            showInactiveCheckBox.Font = new Font("Segoe UI", 9F);
            showInactiveCheckBox.Location = new Point(332, 6);
            showInactiveCheckBox.Margin = new Padding(3, 4, 3, 4);
            showInactiveCheckBox.Name = "showInactiveCheckBox";
            showInactiveCheckBox.Size = new Size(122, 24);
            showInactiveCheckBox.TabIndex = 4;
            showInactiveCheckBox.Text = "Show inactive";
            // 
            // usersGrid
            // 
            usersGrid.AllowUserToAddRows = false;
            usersGrid.AllowUserToDeleteRows = false;
            usersGrid.AllowUserToResizeRows = false;
            usersGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            usersGrid.BackgroundColor = Color.White;
            usersGrid.BorderStyle = BorderStyle.None;
            usersGrid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            usersGrid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(239, 243, 246);
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            dataGridViewCellStyle1.ForeColor = Color.FromArgb(53, 65, 77);
            dataGridViewCellStyle1.SelectionBackColor = Color.FromArgb(239, 243, 246);
            dataGridViewCellStyle1.SelectionForeColor = Color.FromArgb(53, 65, 77);
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            usersGrid.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            usersGrid.ColumnHeadersHeight = 36;
            usersGrid.Columns.AddRange(new DataGridViewColumn[] { dataGridViewTextBoxColumn1, dataGridViewTextBoxColumn2, dataGridViewTextBoxColumn3, dataGridViewTextBoxColumn4, dataGridViewTextBoxColumn5 });
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = SystemColors.Window;
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle2.ForeColor = Color.FromArgb(53, 65, 77);
            dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(207, 236, 232);
            dataGridViewCellStyle2.SelectionForeColor = Color.FromArgb(53, 65, 77);
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
            usersGrid.DefaultCellStyle = dataGridViewCellStyle2;
            usersGrid.EnableHeadersVisualStyles = false;
            usersGrid.GridColor = Color.FromArgb(220, 226, 232);
            usersGrid.Dock = DockStyle.Fill;
            usersGrid.Location = new Point(3, 105);
            usersGrid.Margin = new Padding(3, 4, 3, 4);
            usersGrid.MultiSelect = false;
            usersGrid.Name = "usersGrid";
            usersGrid.ReadOnly = true;
            usersGrid.RowHeadersVisible = false;
            usersGrid.RowHeadersWidth = 51;
            usersGrid.RowTemplate.Height = 31;
            usersGrid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            usersGrid.Size = new Size(717, 200);
            usersGrid.TabIndex = 2;
            // 
            // dataGridViewTextBoxColumn1
            // 
            dataGridViewTextBoxColumn1.HeaderText = "Username";
            dataGridViewTextBoxColumn1.MinimumWidth = 6;
            dataGridViewTextBoxColumn1.Name = "Username";
            dataGridViewTextBoxColumn1.ReadOnly = true;
            // 
            // dataGridViewTextBoxColumn2
            // 
            dataGridViewTextBoxColumn2.HeaderText = "Full name";
            dataGridViewTextBoxColumn2.MinimumWidth = 6;
            dataGridViewTextBoxColumn2.Name = "FullName";
            dataGridViewTextBoxColumn2.ReadOnly = true;
            // 
            // dataGridViewTextBoxColumn3
            // 
            dataGridViewTextBoxColumn3.HeaderText = "Role";
            dataGridViewTextBoxColumn3.MinimumWidth = 6;
            dataGridViewTextBoxColumn3.Name = "Role";
            dataGridViewTextBoxColumn3.ReadOnly = true;
            // 
            // dataGridViewTextBoxColumn4
            // 
            dataGridViewTextBoxColumn4.HeaderText = "Last login";
            dataGridViewTextBoxColumn4.MinimumWidth = 6;
            dataGridViewTextBoxColumn4.Name = "LastLogin";
            dataGridViewTextBoxColumn4.ReadOnly = true;
            // 
            // dataGridViewTextBoxColumn5
            // 
            dataGridViewTextBoxColumn5.HeaderText = "Status";
            dataGridViewTextBoxColumn5.MinimumWidth = 6;
            dataGridViewTextBoxColumn5.Name = "Status";
            dataGridViewTextBoxColumn5.ReadOnly = true;
            // 
            // accountActionsPanel
            // 
            accountActionsPanel.Controls.Add(addUserButton);
            accountActionsPanel.Controls.Add(resetPasswordButton);
            accountActionsPanel.Controls.Add(deactivateButton);
            accountActionsPanel.Dock = DockStyle.Fill;
            accountActionsPanel.Location = new Point(3, 794);
            accountActionsPanel.Margin = new Padding(3, 4, 3, 4);
            accountActionsPanel.Name = "accountActionsPanel";
            accountActionsPanel.Size = new Size(717, 56);
            accountActionsPanel.TabIndex = 3;
            accountActionsPanel.WrapContents = false;
            // 
            // addUserButton
            // 
            addUserButton.BackColor = Color.FromArgb(0, 137, 125);
            addUserButton.FlatAppearance.BorderSize = 0;
            addUserButton.FlatStyle = FlatStyle.Flat;
            addUserButton.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            addUserButton.ForeColor = Color.White;
            addUserButton.Location = new Point(0, 8);
            addUserButton.Margin = new Padding(0, 8, 9, 0);
            addUserButton.Name = "addUserButton";
            addUserButton.Size = new Size(105, 45);
            addUserButton.TabIndex = 0;
            addUserButton.Text = "Add User";
            addUserButton.UseVisualStyleBackColor = false;
            // 
            // resetPasswordButton
            // 
            resetPasswordButton.BackColor = Color.White;
            resetPasswordButton.FlatAppearance.BorderColor = Color.FromArgb(218, 225, 232);
            resetPasswordButton.FlatStyle = FlatStyle.Flat;
            resetPasswordButton.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            resetPasswordButton.ForeColor = Color.FromArgb(53, 65, 77);
            resetPasswordButton.Location = new Point(114, 8);
            resetPasswordButton.Margin = new Padding(0, 8, 9, 0);
            resetPasswordButton.Name = "resetPasswordButton";
            resetPasswordButton.Size = new Size(158, 45);
            resetPasswordButton.TabIndex = 1;
            resetPasswordButton.Text = "Reset Password";
            resetPasswordButton.UseVisualStyleBackColor = false;
            // 
            // deactivateButton
            // 
            deactivateButton.BackColor = Color.FromArgb(197, 45, 45);
            deactivateButton.FlatAppearance.BorderSize = 0;
            deactivateButton.FlatStyle = FlatStyle.Flat;
            deactivateButton.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            deactivateButton.ForeColor = Color.White;
            deactivateButton.Location = new Point(281, 8);
            deactivateButton.Margin = new Padding(0, 8, 0, 0);
            deactivateButton.Name = "deactivateButton";
            deactivateButton.Size = new Size(117, 45);
            deactivateButton.TabIndex = 2;
            deactivateButton.Text = "Delete";
            deactivateButton.UseVisualStyleBackColor = false;
            // 
            // editPanel
            // 
            editPanel.BackColor = Color.White;
            editPanel.BorderStyle = BorderStyle.FixedSingle;
            editPanel.Controls.Add(editorLayout);
            editPanel.Dock = DockStyle.Fill;
            editPanel.Location = new Point(777, 0);
            editPanel.Margin = new Padding(0);
            editPanel.Name = "editPanel";
            editPanel.Padding = new Padding(18, 13, 18, 19);
            editPanel.Size = new Size(419, 888);
            editPanel.TabIndex = 1;
            // 
            // editorLayout
            // 
            editorLayout.ColumnCount = 2;
            editorLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 128F));
            editorLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            editorLayout.Controls.Add(editorTitleLabel, 0, 0);
            editorLayout.Controls.Add(usernameLabel, 0, 1);
            editorLayout.Controls.Add(usernameTextBox, 1, 1);
            editorLayout.Controls.Add(firstNameLabel, 0, 2);
            editorLayout.Controls.Add(firstNameTextBox, 1, 2);
            editorLayout.Controls.Add(lastNameLabel, 0, 3);
            editorLayout.Controls.Add(lastNameTextBox, 1, 3);
            editorLayout.Controls.Add(userRoleLabel, 0, 4);
            editorLayout.Controls.Add(userRoleComboBox, 1, 4);
            editorLayout.Controls.Add(specialtyLabel, 0, 5);
            editorLayout.Controls.Add(specialtyTextBox, 1, 5);
            editorLayout.Controls.Add(emailLabel, 0, 6);
            editorLayout.Controls.Add(emailTextBox, 1, 6);
            editorLayout.Controls.Add(phoneLabel, 0, 7);
            editorLayout.Controls.Add(phoneTextBox, 1, 7);
            editorLayout.Controls.Add(passwordLabel, 0, 8);
            editorLayout.Controls.Add(passwordTextBox, 1, 8);
            editorLayout.Controls.Add(accountActiveCheckBox, 1, 9);
            editorLayout.Controls.Add(accountNoteLabel, 0, 10);
            editorLayout.Controls.Add(editorActionsPanel, 0, 12);
            editorLayout.Dock = DockStyle.Fill;
            editorLayout.Location = new Point(18, 13);
            editorLayout.Margin = new Padding(3, 4, 3, 4);
            editorLayout.Name = "editorLayout";
            editorLayout.RowCount = 13;
            editorLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 45F));
            editorLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 48F));
            editorLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 48F));
            editorLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 48F));
            editorLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 48F));
            editorLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 48F));
            editorLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 48F));
            editorLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 48F));
            editorLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 48F));
            editorLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 37F));
            editorLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 83F));
            editorLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            editorLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 56F));
            editorLayout.Size = new Size(381, 854);
            editorLayout.TabIndex = 0;
            // 
            // editorTitleLabel
            // 
            editorLayout.SetColumnSpan(editorTitleLabel, 2);
            editorTitleLabel.Dock = DockStyle.Fill;
            editorTitleLabel.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            editorTitleLabel.ForeColor = Color.FromArgb(53, 65, 77);
            editorTitleLabel.Location = new Point(3, 0);
            editorTitleLabel.Name = "editorTitleLabel";
            editorTitleLabel.Size = new Size(375, 45);
            editorTitleLabel.TabIndex = 0;
            editorTitleLabel.Text = "Edit account";
            editorTitleLabel.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // usernameLabel
            // 
            usernameLabel.Dock = DockStyle.Fill;
            usernameLabel.Font = new Font("Segoe UI", 9F);
            usernameLabel.ForeColor = Color.FromArgb(111, 124, 139);
            usernameLabel.Location = new Point(3, 45);
            usernameLabel.Name = "usernameLabel";
            usernameLabel.Size = new Size(122, 48);
            usernameLabel.TabIndex = 1;
            usernameLabel.Text = "Username *";
            usernameLabel.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // usernameTextBox
            // 
            usernameTextBox.Dock = DockStyle.Fill;
            usernameTextBox.Font = new Font("Segoe UI", 9F);
            usernameTextBox.Location = new Point(137, 49);
            usernameTextBox.Margin = new Padding(9, 4, 0, 4);
            usernameTextBox.MaxLength = 50;
            usernameTextBox.Name = "usernameTextBox";
            usernameTextBox.Size = new Size(244, 27);
            usernameTextBox.TabIndex = 2;
            // 
            // firstNameLabel
            // 
            firstNameLabel.Dock = DockStyle.Fill;
            firstNameLabel.Font = new Font("Segoe UI", 9F);
            firstNameLabel.ForeColor = Color.FromArgb(111, 124, 139);
            firstNameLabel.Location = new Point(3, 93);
            firstNameLabel.Name = "firstNameLabel";
            firstNameLabel.Size = new Size(122, 48);
            firstNameLabel.TabIndex = 3;
            firstNameLabel.Text = "First name *";
            firstNameLabel.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // firstNameTextBox
            // 
            firstNameTextBox.Dock = DockStyle.Fill;
            firstNameTextBox.Font = new Font("Segoe UI", 9F);
            firstNameTextBox.Location = new Point(137, 97);
            firstNameTextBox.Margin = new Padding(9, 4, 0, 4);
            firstNameTextBox.MaxLength = 60;
            firstNameTextBox.Name = "firstNameTextBox";
            firstNameTextBox.Size = new Size(244, 27);
            firstNameTextBox.TabIndex = 4;
            // 
            // lastNameLabel
            // 
            lastNameLabel.Dock = DockStyle.Fill;
            lastNameLabel.Font = new Font("Segoe UI", 9F);
            lastNameLabel.ForeColor = Color.FromArgb(111, 124, 139);
            lastNameLabel.Location = new Point(3, 141);
            lastNameLabel.Name = "lastNameLabel";
            lastNameLabel.Size = new Size(122, 48);
            lastNameLabel.TabIndex = 5;
            lastNameLabel.Text = "Last name *";
            lastNameLabel.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lastNameTextBox
            // 
            lastNameTextBox.Dock = DockStyle.Fill;
            lastNameTextBox.Font = new Font("Segoe UI", 9F);
            lastNameTextBox.Location = new Point(137, 145);
            lastNameTextBox.Margin = new Padding(9, 4, 0, 4);
            lastNameTextBox.MaxLength = 60;
            lastNameTextBox.Name = "lastNameTextBox";
            lastNameTextBox.Size = new Size(244, 27);
            lastNameTextBox.TabIndex = 6;
            // 
            // userRoleLabel
            // 
            userRoleLabel.Dock = DockStyle.Fill;
            userRoleLabel.Font = new Font("Segoe UI", 9F);
            userRoleLabel.ForeColor = Color.FromArgb(111, 124, 139);
            userRoleLabel.Location = new Point(3, 141);
            userRoleLabel.Name = "userRoleLabel";
            userRoleLabel.Size = new Size(122, 48);
            userRoleLabel.TabIndex = 7;
            userRoleLabel.Text = "Role *";
            userRoleLabel.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // userRoleComboBox
            // 
            userRoleComboBox.Dock = DockStyle.Fill;
            userRoleComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
            userRoleComboBox.Font = new Font("Segoe UI", 9F);
            userRoleComboBox.FormattingEnabled = true;
            userRoleComboBox.Items.AddRange(new object[] { "Administrator", "Receptionist", "Provider" });
            userRoleComboBox.Location = new Point(137, 145);
            userRoleComboBox.Margin = new Padding(9, 4, 0, 4);
            userRoleComboBox.Name = "userRoleComboBox";
            userRoleComboBox.Size = new Size(244, 28);
            userRoleComboBox.TabIndex = 8;
            // 
            // specialtyLabel
            // 
            specialtyLabel.Dock = DockStyle.Fill;
            specialtyLabel.Font = new Font("Segoe UI", 9F);
            specialtyLabel.ForeColor = Color.FromArgb(111, 124, 139);
            specialtyLabel.Location = new Point(3, 189);
            specialtyLabel.Name = "specialtyLabel";
            specialtyLabel.Size = new Size(122, 48);
            specialtyLabel.TabIndex = 9;
            specialtyLabel.Text = "Specialty *";
            specialtyLabel.TextAlign = ContentAlignment.MiddleLeft;
            specialtyLabel.Visible = false;
            // 
            // specialtyTextBox
            // 
            specialtyTextBox.Dock = DockStyle.Fill;
            specialtyTextBox.Font = new Font("Segoe UI", 9F);
            specialtyTextBox.Location = new Point(137, 193);
            specialtyTextBox.Margin = new Padding(9, 4, 0, 4);
            specialtyTextBox.MaxLength = 80;
            specialtyTextBox.Name = "specialtyTextBox";
            specialtyTextBox.Size = new Size(244, 27);
            specialtyTextBox.TabIndex = 10;
            specialtyTextBox.Visible = false;
            // 
            // emailLabel
            // 
            emailLabel.Dock = DockStyle.Fill;
            emailLabel.Font = new Font("Segoe UI", 9F);
            emailLabel.ForeColor = Color.FromArgb(111, 124, 139);
            emailLabel.Location = new Point(3, 237);
            emailLabel.Name = "emailLabel";
            emailLabel.Size = new Size(122, 48);
            emailLabel.TabIndex = 11;
            emailLabel.Text = "Email";
            emailLabel.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // emailTextBox
            // 
            emailTextBox.Dock = DockStyle.Fill;
            emailTextBox.Font = new Font("Segoe UI", 9F);
            emailTextBox.Location = new Point(137, 241);
            emailTextBox.Margin = new Padding(9, 4, 0, 4);
            emailTextBox.MaxLength = 100;
            emailTextBox.Name = "emailTextBox";
            emailTextBox.Size = new Size(244, 27);
            emailTextBox.TabIndex = 12;
            // 
            // phoneLabel
            // 
            phoneLabel.Dock = DockStyle.Fill;
            phoneLabel.Font = new Font("Segoe UI", 9F);
            phoneLabel.ForeColor = Color.FromArgb(111, 124, 139);
            phoneLabel.Location = new Point(3, 285);
            phoneLabel.Name = "phoneLabel";
            phoneLabel.Size = new Size(122, 48);
            phoneLabel.TabIndex = 13;
            phoneLabel.Text = "Phone";
            phoneLabel.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // phoneTextBox
            // 
            phoneTextBox.Dock = DockStyle.Fill;
            phoneTextBox.Font = new Font("Segoe UI", 9F);
            phoneTextBox.Location = new Point(137, 289);
            phoneTextBox.Margin = new Padding(9, 4, 0, 4);
            phoneTextBox.Name = "phoneTextBox";
            phoneTextBox.Size = new Size(244, 27);
            phoneTextBox.TabIndex = 14;
            // 
            // passwordLabel
            // 
            passwordLabel.Dock = DockStyle.Fill;
            passwordLabel.Font = new Font("Segoe UI", 9F);
            passwordLabel.ForeColor = Color.FromArgb(111, 124, 139);
            passwordLabel.Location = new Point(3, 333);
            passwordLabel.Name = "passwordLabel";
            passwordLabel.Size = new Size(122, 48);
            passwordLabel.TabIndex = 15;
            passwordLabel.Text = "Password";
            passwordLabel.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // passwordTextBox
            // 
            passwordTextBox.Dock = DockStyle.Fill;
            passwordTextBox.Font = new Font("Segoe UI", 9F);
            passwordTextBox.Location = new Point(137, 337);
            passwordTextBox.Margin = new Padding(9, 4, 0, 4);
            passwordTextBox.MaxLength = 128;
            passwordTextBox.Name = "passwordTextBox";
            passwordTextBox.PlaceholderText = "Leave blank to keep current";
            passwordTextBox.Size = new Size(244, 27);
            passwordTextBox.TabIndex = 16;
            passwordTextBox.UseSystemPasswordChar = true;
            // 
            // accountActiveCheckBox
            // 
            accountActiveCheckBox.AutoSize = true;
            accountActiveCheckBox.Checked = true;
            accountActiveCheckBox.CheckState = CheckState.Checked;
            accountActiveCheckBox.Font = new Font("Segoe UI", 9F);
            accountActiveCheckBox.Location = new Point(131, 385);
            accountActiveCheckBox.Margin = new Padding(3, 4, 3, 4);
            accountActiveCheckBox.Name = "accountActiveCheckBox";
            accountActiveCheckBox.Size = new Size(142, 24);
            accountActiveCheckBox.TabIndex = 17;
            accountActiveCheckBox.Text = "Account is active";
            // 
            // accountNoteLabel
            // 
            accountNoteLabel.BackColor = Color.FromArgb(239, 243, 246);
            editorLayout.SetColumnSpan(accountNoteLabel, 2);
            accountNoteLabel.Dock = DockStyle.Fill;
            accountNoteLabel.Font = new Font("Segoe UI", 9F);
            accountNoteLabel.ForeColor = Color.FromArgb(111, 124, 139);
            accountNoteLabel.Location = new Point(3, 418);
            accountNoteLabel.Name = "accountNoteLabel";
            accountNoteLabel.Padding = new Padding(11, 5, 9, 5);
            accountNoteLabel.Size = new Size(375, 83);
            accountNoteLabel.TabIndex = 18;
            accountNoteLabel.Text = "Delete removes an account from the database. Accounts linked to appointments or billing can only be deactivated. Leave the password blank to keep the current one.";
            accountNoteLabel.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // editorActionsPanel
            // 
            editorLayout.SetColumnSpan(editorActionsPanel, 2);
            editorActionsPanel.Controls.Add(saveChangesButton);
            editorActionsPanel.Controls.Add(cancelButton);
            editorActionsPanel.Dock = DockStyle.Fill;
            editorActionsPanel.Location = new Point(3, 802);
            editorActionsPanel.Margin = new Padding(3, 4, 3, 4);
            editorActionsPanel.Name = "editorActionsPanel";
            editorActionsPanel.Size = new Size(375, 48);
            editorActionsPanel.TabIndex = 19;
            editorActionsPanel.WrapContents = false;
            // 
            // saveChangesButton
            // 
            saveChangesButton.BackColor = Color.FromArgb(0, 137, 125);
            saveChangesButton.FlatAppearance.BorderSize = 0;
            saveChangesButton.FlatStyle = FlatStyle.Flat;
            saveChangesButton.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            saveChangesButton.ForeColor = Color.White;
            saveChangesButton.Location = new Point(0, 7);
            saveChangesButton.Margin = new Padding(0, 7, 9, 0);
            saveChangesButton.Name = "saveChangesButton";
            saveChangesButton.Size = new Size(142, 45);
            saveChangesButton.TabIndex = 0;
            saveChangesButton.Text = "Save Changes";
            saveChangesButton.UseVisualStyleBackColor = false;
            // 
            // cancelButton
            // 
            cancelButton.BackColor = Color.White;
            cancelButton.FlatAppearance.BorderColor = Color.FromArgb(218, 225, 232);
            cancelButton.FlatStyle = FlatStyle.Flat;
            cancelButton.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            cancelButton.ForeColor = Color.FromArgb(53, 65, 77);
            cancelButton.Location = new Point(151, 7);
            cancelButton.Margin = new Padding(0, 7, 9, 0);
            cancelButton.Name = "cancelButton";
            cancelButton.Size = new Size(94, 45);
            cancelButton.TabIndex = 1;
            cancelButton.Text = "Cancel";
            cancelButton.UseVisualStyleBackColor = false;
            // 
            // headerPanel
            // 
            headerPanel.BackColor = Color.White;
            headerPanel.Controls.Add(dateLabel);
            headerPanel.Controls.Add(dashboardTitleLabel);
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
            dateLabel.Text = "Monday, December 7, 2026\r\n12:30 PM";
            dateLabel.TextAlign = ContentAlignment.MiddleRight;
            // 
            // dashboardTitleLabel
            // 
            dashboardTitleLabel.Dock = DockStyle.Left;
            dashboardTitleLabel.Font = new Font("Segoe UI", 17F, FontStyle.Bold);
            dashboardTitleLabel.ForeColor = Color.FromArgb(40, 50, 62);
            dashboardTitleLabel.Location = new Point(27, 0);
            dashboardTitleLabel.Name = "dashboardTitleLabel";
            dashboardTitleLabel.Size = new Size(343, 88);
            dashboardTitleLabel.TabIndex = 1;
            dashboardTitleLabel.Text = "User management";
            dashboardTitleLabel.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // adminUsers
            // 
            AcceptButton = saveChangesButton;
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(243, 246, 249);
            ClientSize = new Size(1280, 780);
            Controls.Add(mainPanel);
            Controls.Add(sidebarPanel);
            Margin = new Padding(3, 4, 3, 4);
            MinimumSize = new Size(1120, 760);
            Name = "adminUsers";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Family Care Clinic | User management";
            sidebarPanel.ResumeLayout(false);
            navigationPanel.ResumeLayout(false);
            profilePanel.ResumeLayout(false);
            brandPanel.ResumeLayout(false);
            mainPanel.ResumeLayout(false);
            contentPanel.ResumeLayout(false);
            workspaceLayout.ResumeLayout(false);
            accountsPanel.ResumeLayout(false);
            accountsLayout.ResumeLayout(false);
            searchPanel.ResumeLayout(false);
            searchPanel.PerformLayout();
            ((ISupportInitialize)usersGrid).EndInit();
            accountActionsPanel.ResumeLayout(false);
            editPanel.ResumeLayout(false);
            editorLayout.ResumeLayout(false);
            editorLayout.PerformLayout();
            editorActionsPanel.ResumeLayout(false);
            headerPanel.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn1;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn2;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn3;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn4;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn5;
    }
}

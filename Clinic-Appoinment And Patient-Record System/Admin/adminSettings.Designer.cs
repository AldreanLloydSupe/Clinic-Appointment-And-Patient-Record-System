using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace Clinic_Appoinment_And_Patient_Record_System.Admin
{
    partial class adminSettings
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
        private TabControl settingsTabControl;
        private TabPage clinicTabPage;
        private TabPage schedulingTabPage;
        private TabPage typesTabPage;
        private TabPage securityTabPage;
        private FlowLayoutPanel actionBarPanel;
        private Button saveSettingsButton;
        private Button revertButton;
        private Label settingsStatusLabel;
        private Label clinicNameFieldLabel;
        private TextBox clinicNameTextBox;
        private Label addressLabel;
        private TextBox addressTextBox;
        private Label clinicPhoneLabel;
        private PhoneInput clinicPhoneTextBox;
        private Label clinicEmailLabel;
        private TextBox clinicEmailTextBox;
        private Label openingTimeLabel;
        private DateTimePicker openingTimePicker;
        private Label closingTimeLabel;
        private DateTimePicker closingTimePicker;
        private Label clinicNoteLabel;
        private Label slotMinutesLabel;
        private NumericUpDown slotMinutesUpDown;
        private Label maxDaysAheadLabel;
        private NumericUpDown maxDaysAheadUpDown;
        private Label cancellationCutoffLabel;
        private NumericUpDown cancellationCutoffUpDown;
        private Label schedulingNoteLabel;
        private Label minPasswordLengthLabel;
        private NumericUpDown minPasswordLengthUpDown;
        private Label securityNoteLabel;
        private TableLayoutPanel typesLayout;
        private DataGridView typesGrid;
        private DataGridViewTextBoxColumn typeNameColumn;
        private DataGridViewTextBoxColumn typeDurationColumn;
        private DataGridViewTextBoxColumn typeFeeColumn;
        private DataGridViewTextBoxColumn typeStatusColumn;
        private Panel typeEditorPanel;
        private Label typeEditorTitleLabel;
        private Label typeNameLabel;
        private TextBox typeNameTextBox;
        private Label typeDurationLabel;
        private NumericUpDown typeDurationUpDown;
        private Label typeFeeLabel;
        private NumericUpDown typeFeeUpDown;
        private CheckBox typeActiveCheckBox;
        private Button newTypeButton;
        private Button saveTypeButton;
        private Button deactivateTypeButton;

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
            DataGridViewCellStyle typesHeaderStyle = new DataGridViewCellStyle();
            DataGridViewCellStyle typesCellStyle = new DataGridViewCellStyle();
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
            settingsTabControl = new TabControl();
            clinicTabPage = new TabPage();
            clinicNameFieldLabel = new Label();
            clinicNameTextBox = new TextBox();
            addressLabel = new Label();
            addressTextBox = new TextBox();
            clinicPhoneLabel = new Label();
            clinicPhoneTextBox = new PhoneInput();
            clinicEmailLabel = new Label();
            clinicEmailTextBox = new TextBox();
            openingTimeLabel = new Label();
            openingTimePicker = new DateTimePicker();
            closingTimeLabel = new Label();
            closingTimePicker = new DateTimePicker();
            clinicNoteLabel = new Label();
            schedulingTabPage = new TabPage();
            slotMinutesLabel = new Label();
            slotMinutesUpDown = new NumericUpDown();
            maxDaysAheadLabel = new Label();
            maxDaysAheadUpDown = new NumericUpDown();
            cancellationCutoffLabel = new Label();
            cancellationCutoffUpDown = new NumericUpDown();
            schedulingNoteLabel = new Label();
            typesTabPage = new TabPage();
            typesLayout = new TableLayoutPanel();
            typesGrid = new DataGridView();
            typeNameColumn = new DataGridViewTextBoxColumn();
            typeDurationColumn = new DataGridViewTextBoxColumn();
            typeFeeColumn = new DataGridViewTextBoxColumn();
            typeStatusColumn = new DataGridViewTextBoxColumn();
            typeEditorPanel = new Panel();
            typeEditorTitleLabel = new Label();
            typeNameLabel = new Label();
            typeNameTextBox = new TextBox();
            typeDurationLabel = new Label();
            typeDurationUpDown = new NumericUpDown();
            typeFeeLabel = new Label();
            typeFeeUpDown = new NumericUpDown();
            typeActiveCheckBox = new CheckBox();
            newTypeButton = new Button();
            saveTypeButton = new Button();
            deactivateTypeButton = new Button();
            securityTabPage = new TabPage();
            minPasswordLengthLabel = new Label();
            minPasswordLengthUpDown = new NumericUpDown();
            securityNoteLabel = new Label();
            actionBarPanel = new FlowLayoutPanel();
            saveSettingsButton = new Button();
            revertButton = new Button();
            settingsStatusLabel = new Label();
            headerPanel = new Panel();
            dateLabel = new Label();
            pageTitleLabel = new Label();
            sidebarPanel.SuspendLayout();
            navigationPanel.SuspendLayout();
            profilePanel.SuspendLayout();
            brandPanel.SuspendLayout();
            mainPanel.SuspendLayout();
            contentPanel.SuspendLayout();
            settingsTabControl.SuspendLayout();
            clinicTabPage.SuspendLayout();
            schedulingTabPage.SuspendLayout();
            ((ISupportInitialize)slotMinutesUpDown).BeginInit();
            ((ISupportInitialize)maxDaysAheadUpDown).BeginInit();
            ((ISupportInitialize)cancellationCutoffUpDown).BeginInit();
            typesTabPage.SuspendLayout();
            typesLayout.SuspendLayout();
            ((ISupportInitialize)typesGrid).BeginInit();
            typeEditorPanel.SuspendLayout();
            ((ISupportInitialize)typeDurationUpDown).BeginInit();
            ((ISupportInitialize)typeFeeUpDown).BeginInit();
            securityTabPage.SuspendLayout();
            ((ISupportInitialize)minPasswordLengthUpDown).BeginInit();
            actionBarPanel.SuspendLayout();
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
            settingsButton.BackColor = Color.FromArgb(0, 137, 125);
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
            contentPanel.BackColor = Color.FromArgb(243, 246, 249);
            contentPanel.Controls.Add(settingsTabControl);
            contentPanel.Controls.Add(actionBarPanel);
            contentPanel.Dock = DockStyle.Fill;
            contentPanel.Location = new Point(0, 88);
            contentPanel.Margin = new Padding(3, 4, 3, 4);
            contentPanel.Name = "contentPanel";
            contentPanel.Padding = new Padding(21, 24, 21, 16);
            contentPanel.Size = new Size(1238, 936);
            contentPanel.TabIndex = 0;
            //
            // settingsTabControl
            //
            settingsTabControl.Controls.Add(clinicTabPage);
            settingsTabControl.Controls.Add(schedulingTabPage);
            settingsTabControl.Controls.Add(typesTabPage);
            settingsTabControl.Controls.Add(securityTabPage);
            settingsTabControl.Dock = DockStyle.Fill;
            settingsTabControl.Font = new Font("Segoe UI", 10F);
            settingsTabControl.Location = new Point(21, 24);
            settingsTabControl.Name = "settingsTabControl";
            settingsTabControl.Padding = new Point(16, 6);
            settingsTabControl.SelectedIndex = 0;
            settingsTabControl.Size = new Size(1196, 832);
            settingsTabControl.TabIndex = 0;
            //
            // clinicTabPage
            //
            clinicTabPage.AutoScroll = true;
            clinicTabPage.BackColor = Color.White;
            clinicTabPage.Controls.Add(clinicNameFieldLabel);
            clinicTabPage.Controls.Add(clinicNameTextBox);
            clinicTabPage.Controls.Add(addressLabel);
            clinicTabPage.Controls.Add(addressTextBox);
            clinicTabPage.Controls.Add(clinicPhoneLabel);
            clinicTabPage.Controls.Add(clinicPhoneTextBox);
            clinicTabPage.Controls.Add(clinicEmailLabel);
            clinicTabPage.Controls.Add(clinicEmailTextBox);
            clinicTabPage.Controls.Add(openingTimeLabel);
            clinicTabPage.Controls.Add(openingTimePicker);
            clinicTabPage.Controls.Add(closingTimeLabel);
            clinicTabPage.Controls.Add(closingTimePicker);
            clinicTabPage.Controls.Add(clinicNoteLabel);
            clinicTabPage.Location = new Point(4, 38);
            clinicTabPage.Name = "clinicTabPage";
            clinicTabPage.Padding = new Padding(24);
            clinicTabPage.Size = new Size(1188, 790);
            clinicTabPage.TabIndex = 0;
            clinicTabPage.Text = "Clinic info";
            //
            // clinicNameFieldLabel
            //
            clinicNameFieldLabel.Font = new Font("Segoe UI", 9F);
            clinicNameFieldLabel.ForeColor = Color.FromArgb(53, 65, 77);
            clinicNameFieldLabel.Location = new Point(28, 28);
            clinicNameFieldLabel.Name = "clinicNameFieldLabel";
            clinicNameFieldLabel.Size = new Size(260, 30);
            clinicNameFieldLabel.TabIndex = 0;
            clinicNameFieldLabel.Text = "Clinic name *";
            clinicNameFieldLabel.TextAlign = ContentAlignment.MiddleLeft;
            //
            // clinicNameTextBox
            //
            clinicNameTextBox.Font = new Font("Segoe UI", 9F);
            clinicNameTextBox.Location = new Point(300, 28);
            clinicNameTextBox.MaxLength = 100;
            clinicNameTextBox.Name = "clinicNameTextBox";
            clinicNameTextBox.Size = new Size(460, 27);
            clinicNameTextBox.TabIndex = 1;
            //
            // addressLabel
            //
            addressLabel.Font = new Font("Segoe UI", 9F);
            addressLabel.ForeColor = Color.FromArgb(53, 65, 77);
            addressLabel.Location = new Point(28, 84);
            addressLabel.Name = "addressLabel";
            addressLabel.Size = new Size(260, 30);
            addressLabel.TabIndex = 2;
            addressLabel.Text = "Address";
            addressLabel.TextAlign = ContentAlignment.MiddleLeft;
            //
            // addressTextBox
            //
            addressTextBox.Font = new Font("Segoe UI", 9F);
            addressTextBox.Location = new Point(300, 84);
            addressTextBox.MaxLength = 200;
            addressTextBox.Name = "addressTextBox";
            addressTextBox.Size = new Size(460, 27);
            addressTextBox.TabIndex = 3;
            //
            // clinicPhoneLabel
            //
            clinicPhoneLabel.Font = new Font("Segoe UI", 9F);
            clinicPhoneLabel.ForeColor = Color.FromArgb(53, 65, 77);
            clinicPhoneLabel.Location = new Point(28, 140);
            clinicPhoneLabel.Name = "clinicPhoneLabel";
            clinicPhoneLabel.Size = new Size(260, 30);
            clinicPhoneLabel.TabIndex = 4;
            clinicPhoneLabel.Text = "Phone";
            clinicPhoneLabel.TextAlign = ContentAlignment.MiddleLeft;
            //
            // clinicPhoneTextBox
            //
            clinicPhoneTextBox.Font = new Font("Segoe UI", 9F);
            clinicPhoneTextBox.Location = new Point(300, 140);
            clinicPhoneTextBox.AllowLandline = true;
            clinicPhoneTextBox.Name = "clinicPhoneTextBox";
            clinicPhoneTextBox.Size = new Size(220, 27);
            clinicPhoneTextBox.TabIndex = 5;
            //
            // clinicEmailLabel
            //
            clinicEmailLabel.Font = new Font("Segoe UI", 9F);
            clinicEmailLabel.ForeColor = Color.FromArgb(53, 65, 77);
            clinicEmailLabel.Location = new Point(28, 196);
            clinicEmailLabel.Name = "clinicEmailLabel";
            clinicEmailLabel.Size = new Size(260, 30);
            clinicEmailLabel.TabIndex = 6;
            clinicEmailLabel.Text = "Email";
            clinicEmailLabel.TextAlign = ContentAlignment.MiddleLeft;
            //
            // clinicEmailTextBox
            //
            clinicEmailTextBox.Font = new Font("Segoe UI", 9F);
            clinicEmailTextBox.Location = new Point(300, 196);
            clinicEmailTextBox.MaxLength = 100;
            clinicEmailTextBox.Name = "clinicEmailTextBox";
            clinicEmailTextBox.Size = new Size(460, 27);
            clinicEmailTextBox.TabIndex = 7;
            //
            // openingTimeLabel
            //
            openingTimeLabel.Font = new Font("Segoe UI", 9F);
            openingTimeLabel.ForeColor = Color.FromArgb(53, 65, 77);
            openingTimeLabel.Location = new Point(28, 252);
            openingTimeLabel.Name = "openingTimeLabel";
            openingTimeLabel.Size = new Size(260, 30);
            openingTimeLabel.TabIndex = 8;
            openingTimeLabel.Text = "Opening time";
            openingTimeLabel.TextAlign = ContentAlignment.MiddleLeft;
            //
            // openingTimePicker
            //
            openingTimePicker.CustomFormat = "hh:mm tt";
            openingTimePicker.Font = new Font("Segoe UI", 9F);
            openingTimePicker.Format = DateTimePickerFormat.Custom;
            openingTimePicker.Location = new Point(300, 252);
            openingTimePicker.Name = "openingTimePicker";
            openingTimePicker.ShowUpDown = true;
            openingTimePicker.Size = new Size(160, 27);
            openingTimePicker.TabIndex = 9;
            //
            // closingTimeLabel
            //
            closingTimeLabel.Font = new Font("Segoe UI", 9F);
            closingTimeLabel.ForeColor = Color.FromArgb(53, 65, 77);
            closingTimeLabel.Location = new Point(28, 308);
            closingTimeLabel.Name = "closingTimeLabel";
            closingTimeLabel.Size = new Size(260, 30);
            closingTimeLabel.TabIndex = 10;
            closingTimeLabel.Text = "Closing time";
            closingTimeLabel.TextAlign = ContentAlignment.MiddleLeft;
            //
            // closingTimePicker
            //
            closingTimePicker.CustomFormat = "hh:mm tt";
            closingTimePicker.Font = new Font("Segoe UI", 9F);
            closingTimePicker.Format = DateTimePickerFormat.Custom;
            closingTimePicker.Location = new Point(300, 308);
            closingTimePicker.Name = "closingTimePicker";
            closingTimePicker.ShowUpDown = true;
            closingTimePicker.Size = new Size(160, 27);
            closingTimePicker.TabIndex = 11;
            //
            // clinicNoteLabel
            //
            clinicNoteLabel.Font = new Font("Segoe UI", 9F);
            clinicNoteLabel.ForeColor = Color.FromArgb(111, 124, 139);
            clinicNoteLabel.Location = new Point(28, 370);
            clinicNoteLabel.Name = "clinicNoteLabel";
            clinicNoteLabel.Size = new Size(732, 52);
            clinicNoteLabel.TabIndex = 12;
            clinicNoteLabel.Text = "The clinic name is printed on receipts. Fields marked * are required.";
            //
            // schedulingTabPage
            //
            schedulingTabPage.AutoScroll = true;
            schedulingTabPage.BackColor = Color.White;
            schedulingTabPage.Controls.Add(slotMinutesLabel);
            schedulingTabPage.Controls.Add(slotMinutesUpDown);
            schedulingTabPage.Controls.Add(maxDaysAheadLabel);
            schedulingTabPage.Controls.Add(maxDaysAheadUpDown);
            schedulingTabPage.Controls.Add(cancellationCutoffLabel);
            schedulingTabPage.Controls.Add(cancellationCutoffUpDown);
            schedulingTabPage.Controls.Add(schedulingNoteLabel);
            schedulingTabPage.Location = new Point(4, 38);
            schedulingTabPage.Name = "schedulingTabPage";
            schedulingTabPage.Padding = new Padding(24);
            schedulingTabPage.Size = new Size(1188, 790);
            schedulingTabPage.TabIndex = 1;
            schedulingTabPage.Text = "Scheduling";
            //
            // slotMinutesLabel
            //
            slotMinutesLabel.Font = new Font("Segoe UI", 9F);
            slotMinutesLabel.ForeColor = Color.FromArgb(53, 65, 77);
            slotMinutesLabel.Location = new Point(28, 28);
            slotMinutesLabel.Name = "slotMinutesLabel";
            slotMinutesLabel.Size = new Size(260, 30);
            slotMinutesLabel.TabIndex = 0;
            slotMinutesLabel.Text = "Time slot length (minutes)";
            slotMinutesLabel.TextAlign = ContentAlignment.MiddleLeft;
            //
            // slotMinutesUpDown
            //
            slotMinutesUpDown.Font = new Font("Segoe UI", 9F);
            slotMinutesUpDown.Increment = new decimal(new int[] { 5, 0, 0, 0 });
            slotMinutesUpDown.Location = new Point(300, 28);
            slotMinutesUpDown.Maximum = new decimal(new int[] { 240, 0, 0, 0 });
            slotMinutesUpDown.Minimum = new decimal(new int[] { 5, 0, 0, 0 });
            slotMinutesUpDown.Name = "slotMinutesUpDown";
            slotMinutesUpDown.Size = new Size(120, 27);
            slotMinutesUpDown.TabIndex = 1;
            slotMinutesUpDown.Value = new decimal(new int[] { 15, 0, 0, 0 });
            //
            // maxDaysAheadLabel
            //
            maxDaysAheadLabel.Font = new Font("Segoe UI", 9F);
            maxDaysAheadLabel.ForeColor = Color.FromArgb(53, 65, 77);
            maxDaysAheadLabel.Location = new Point(28, 84);
            maxDaysAheadLabel.Name = "maxDaysAheadLabel";
            maxDaysAheadLabel.Size = new Size(260, 30);
            maxDaysAheadLabel.TabIndex = 2;
            maxDaysAheadLabel.Text = "Book at most (days ahead)";
            maxDaysAheadLabel.TextAlign = ContentAlignment.MiddleLeft;
            //
            // maxDaysAheadUpDown
            //
            maxDaysAheadUpDown.Font = new Font("Segoe UI", 9F);
            maxDaysAheadUpDown.Location = new Point(300, 84);
            maxDaysAheadUpDown.Maximum = new decimal(new int[] { 365, 0, 0, 0 });
            maxDaysAheadUpDown.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            maxDaysAheadUpDown.Name = "maxDaysAheadUpDown";
            maxDaysAheadUpDown.Size = new Size(120, 27);
            maxDaysAheadUpDown.TabIndex = 3;
            maxDaysAheadUpDown.Value = new decimal(new int[] { 90, 0, 0, 0 });
            //
            // cancellationCutoffLabel
            //
            cancellationCutoffLabel.Font = new Font("Segoe UI", 9F);
            cancellationCutoffLabel.ForeColor = Color.FromArgb(53, 65, 77);
            cancellationCutoffLabel.Location = new Point(28, 140);
            cancellationCutoffLabel.Name = "cancellationCutoffLabel";
            cancellationCutoffLabel.Size = new Size(260, 30);
            cancellationCutoffLabel.TabIndex = 4;
            cancellationCutoffLabel.Text = "Cancellation cutoff (hours)";
            cancellationCutoffLabel.TextAlign = ContentAlignment.MiddleLeft;
            //
            // cancellationCutoffUpDown
            //
            cancellationCutoffUpDown.Font = new Font("Segoe UI", 9F);
            cancellationCutoffUpDown.Location = new Point(300, 140);
            cancellationCutoffUpDown.Maximum = new decimal(new int[] { 168, 0, 0, 0 });
            cancellationCutoffUpDown.Name = "cancellationCutoffUpDown";
            cancellationCutoffUpDown.Size = new Size(120, 27);
            cancellationCutoffUpDown.TabIndex = 5;
            cancellationCutoffUpDown.Value = new decimal(new int[] { 24, 0, 0, 0 });
            //
            // schedulingNoteLabel
            //
            schedulingNoteLabel.Font = new Font("Segoe UI", 9F);
            schedulingNoteLabel.ForeColor = Color.FromArgb(111, 124, 139);
            schedulingNoteLabel.Location = new Point(28, 200);
            schedulingNoteLabel.Name = "schedulingNoteLabel";
            schedulingNoteLabel.Size = new Size(732, 76);
            schedulingNoteLabel.TabIndex = 6;
            schedulingNoteLabel.Text = "Patients cannot request appointments further ahead than \"Book at most\". The cancellation cutoff is how many hours before the appointment a patient may still cancel online.";
            //
            // typesTabPage
            //
            typesTabPage.BackColor = Color.White;
            typesTabPage.Controls.Add(typesLayout);
            typesTabPage.Location = new Point(4, 38);
            typesTabPage.Name = "typesTabPage";
            typesTabPage.Padding = new Padding(16);
            typesTabPage.Size = new Size(1188, 790);
            typesTabPage.TabIndex = 2;
            typesTabPage.Text = "Appointment types";
            //
            // typesLayout
            //
            typesLayout.ColumnCount = 2;
            typesLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 60F));
            typesLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 40F));
            typesLayout.Controls.Add(typesGrid, 0, 0);
            typesLayout.Controls.Add(typeEditorPanel, 1, 0);
            typesLayout.Dock = DockStyle.Fill;
            typesLayout.Location = new Point(16, 16);
            typesLayout.Name = "typesLayout";
            typesLayout.RowCount = 1;
            typesLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            typesLayout.Size = new Size(1156, 758);
            typesLayout.TabIndex = 0;
            //
            // typesGrid
            //
            typesGrid.AllowUserToAddRows = false;
            typesGrid.AllowUserToDeleteRows = false;
            typesGrid.AllowUserToResizeRows = false;
            typesGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            typesGrid.BackgroundColor = Color.White;
            typesGrid.BorderStyle = BorderStyle.FixedSingle;
            typesGrid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            typesGrid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            typesHeaderStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            typesHeaderStyle.BackColor = Color.FromArgb(239, 243, 246);
            typesHeaderStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            typesHeaderStyle.ForeColor = Color.FromArgb(53, 65, 77);
            typesHeaderStyle.SelectionBackColor = Color.FromArgb(239, 243, 246);
            typesHeaderStyle.SelectionForeColor = Color.FromArgb(53, 65, 77);
            typesHeaderStyle.WrapMode = DataGridViewTriState.True;
            typesGrid.ColumnHeadersDefaultCellStyle = typesHeaderStyle;
            typesGrid.ColumnHeadersHeight = 36;
            typesGrid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            typesGrid.Columns.AddRange(new DataGridViewColumn[] { typeNameColumn, typeDurationColumn, typeFeeColumn, typeStatusColumn });
            typesCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            typesCellStyle.BackColor = SystemColors.Window;
            typesCellStyle.Font = new Font("Segoe UI", 9F);
            typesCellStyle.ForeColor = Color.FromArgb(53, 65, 77);
            typesCellStyle.SelectionBackColor = Color.FromArgb(207, 236, 232);
            typesCellStyle.SelectionForeColor = Color.FromArgb(53, 65, 77);
            typesCellStyle.WrapMode = DataGridViewTriState.False;
            typesGrid.DefaultCellStyle = typesCellStyle;
            typesGrid.Dock = DockStyle.Fill;
            typesGrid.EnableHeadersVisualStyles = false;
            typesGrid.GridColor = Color.FromArgb(220, 226, 232);
            typesGrid.Location = new Point(0, 0);
            typesGrid.Margin = new Padding(0, 0, 16, 0);
            typesGrid.MultiSelect = false;
            typesGrid.Name = "typesGrid";
            typesGrid.ReadOnly = true;
            typesGrid.RowHeadersVisible = false;
            typesGrid.RowHeadersWidth = 51;
            typesGrid.RowTemplate.Height = 31;
            typesGrid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            typesGrid.Size = new Size(677, 758);
            typesGrid.TabIndex = 0;
            //
            // typeNameColumn
            //
            typeNameColumn.FillWeight = 160F;
            typeNameColumn.HeaderText = "Name";
            typeNameColumn.MinimumWidth = 6;
            typeNameColumn.Name = "typeNameColumn";
            typeNameColumn.ReadOnly = true;
            //
            // typeDurationColumn
            //
            typeDurationColumn.HeaderText = "Duration (min)";
            typeDurationColumn.MinimumWidth = 6;
            typeDurationColumn.Name = "typeDurationColumn";
            typeDurationColumn.ReadOnly = true;
            //
            // typeFeeColumn
            //
            typeFeeColumn.HeaderText = "Fee";
            typeFeeColumn.MinimumWidth = 6;
            typeFeeColumn.Name = "typeFeeColumn";
            typeFeeColumn.ReadOnly = true;
            //
            // typeStatusColumn
            //
            typeStatusColumn.HeaderText = "Status";
            typeStatusColumn.MinimumWidth = 6;
            typeStatusColumn.Name = "typeStatusColumn";
            typeStatusColumn.ReadOnly = true;
            //
            // typeEditorPanel
            //
            typeEditorPanel.BackColor = Color.White;
            typeEditorPanel.BorderStyle = BorderStyle.FixedSingle;
            typeEditorPanel.Controls.Add(typeEditorTitleLabel);
            typeEditorPanel.Controls.Add(typeNameLabel);
            typeEditorPanel.Controls.Add(typeNameTextBox);
            typeEditorPanel.Controls.Add(typeDurationLabel);
            typeEditorPanel.Controls.Add(typeDurationUpDown);
            typeEditorPanel.Controls.Add(typeFeeLabel);
            typeEditorPanel.Controls.Add(typeFeeUpDown);
            typeEditorPanel.Controls.Add(typeActiveCheckBox);
            typeEditorPanel.Controls.Add(newTypeButton);
            typeEditorPanel.Controls.Add(saveTypeButton);
            typeEditorPanel.Controls.Add(deactivateTypeButton);
            typeEditorPanel.Dock = DockStyle.Fill;
            typeEditorPanel.Location = new Point(693, 0);
            typeEditorPanel.Margin = new Padding(0);
            typeEditorPanel.Name = "typeEditorPanel";
            typeEditorPanel.Size = new Size(463, 758);
            typeEditorPanel.TabIndex = 1;
            //
            // typeEditorTitleLabel
            //
            typeEditorTitleLabel.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            typeEditorTitleLabel.ForeColor = Color.FromArgb(53, 65, 77);
            typeEditorTitleLabel.Location = new Point(20, 14);
            typeEditorTitleLabel.Name = "typeEditorTitleLabel";
            typeEditorTitleLabel.Size = new Size(400, 34);
            typeEditorTitleLabel.TabIndex = 0;
            typeEditorTitleLabel.Text = "Add appointment type";
            typeEditorTitleLabel.TextAlign = ContentAlignment.MiddleLeft;
            //
            // typeNameLabel
            //
            typeNameLabel.Font = new Font("Segoe UI", 9F);
            typeNameLabel.ForeColor = Color.FromArgb(53, 65, 77);
            typeNameLabel.Location = new Point(20, 60);
            typeNameLabel.Name = "typeNameLabel";
            typeNameLabel.Size = new Size(340, 26);
            typeNameLabel.TabIndex = 1;
            typeNameLabel.Text = "Name *";
            //
            // typeNameTextBox
            //
            typeNameTextBox.Font = new Font("Segoe UI", 9F);
            typeNameTextBox.Location = new Point(20, 88);
            typeNameTextBox.MaxLength = 60;
            typeNameTextBox.Name = "typeNameTextBox";
            typeNameTextBox.Size = new Size(400, 27);
            typeNameTextBox.TabIndex = 2;
            //
            // typeDurationLabel
            //
            typeDurationLabel.Font = new Font("Segoe UI", 9F);
            typeDurationLabel.ForeColor = Color.FromArgb(53, 65, 77);
            typeDurationLabel.Location = new Point(20, 132);
            typeDurationLabel.Name = "typeDurationLabel";
            typeDurationLabel.Size = new Size(340, 26);
            typeDurationLabel.TabIndex = 3;
            typeDurationLabel.Text = "Duration (minutes) *";
            //
            // typeDurationUpDown
            //
            typeDurationUpDown.Font = new Font("Segoe UI", 9F);
            typeDurationUpDown.Increment = new decimal(new int[] { 5, 0, 0, 0 });
            typeDurationUpDown.Location = new Point(20, 160);
            typeDurationUpDown.Maximum = new decimal(new int[] { 480, 0, 0, 0 });
            typeDurationUpDown.Minimum = new decimal(new int[] { 5, 0, 0, 0 });
            typeDurationUpDown.Name = "typeDurationUpDown";
            typeDurationUpDown.Size = new Size(140, 27);
            typeDurationUpDown.TabIndex = 4;
            typeDurationUpDown.Value = new decimal(new int[] { 30, 0, 0, 0 });
            //
            // typeFeeLabel
            //
            typeFeeLabel.Font = new Font("Segoe UI", 9F);
            typeFeeLabel.ForeColor = Color.FromArgb(53, 65, 77);
            typeFeeLabel.Location = new Point(20, 204);
            typeFeeLabel.Name = "typeFeeLabel";
            typeFeeLabel.Size = new Size(340, 26);
            typeFeeLabel.TabIndex = 5;
            typeFeeLabel.Text = "Fee";
            //
            // typeFeeUpDown
            //
            typeFeeUpDown.DecimalPlaces = 2;
            typeFeeUpDown.Font = new Font("Segoe UI", 9F);
            typeFeeUpDown.Increment = new decimal(new int[] { 50, 0, 0, 0 });
            typeFeeUpDown.Location = new Point(20, 232);
            typeFeeUpDown.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
            typeFeeUpDown.Name = "typeFeeUpDown";
            typeFeeUpDown.Size = new Size(160, 27);
            typeFeeUpDown.TabIndex = 6;
            typeFeeUpDown.ThousandsSeparator = true;
            //
            // typeActiveCheckBox
            //
            typeActiveCheckBox.Checked = true;
            typeActiveCheckBox.CheckState = CheckState.Checked;
            typeActiveCheckBox.Font = new Font("Segoe UI", 9F);
            typeActiveCheckBox.ForeColor = Color.FromArgb(53, 65, 77);
            typeActiveCheckBox.Location = new Point(20, 278);
            typeActiveCheckBox.Name = "typeActiveCheckBox";
            typeActiveCheckBox.Size = new Size(400, 30);
            typeActiveCheckBox.TabIndex = 7;
            typeActiveCheckBox.Text = "Active (patients and staff can book it)";
            typeActiveCheckBox.UseVisualStyleBackColor = true;
            //
            // newTypeButton
            //
            newTypeButton.BackColor = Color.White;
            newTypeButton.FlatAppearance.BorderColor = Color.FromArgb(218, 225, 232);
            newTypeButton.FlatStyle = FlatStyle.Flat;
            newTypeButton.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            newTypeButton.ForeColor = Color.FromArgb(53, 65, 77);
            newTypeButton.Location = new Point(20, 330);
            newTypeButton.Name = "newTypeButton";
            newTypeButton.Size = new Size(90, 42);
            newTypeButton.TabIndex = 8;
            newTypeButton.Text = "New";
            newTypeButton.UseVisualStyleBackColor = false;
            //
            // saveTypeButton
            //
            saveTypeButton.BackColor = Color.FromArgb(0, 137, 125);
            saveTypeButton.FlatAppearance.BorderSize = 0;
            saveTypeButton.FlatStyle = FlatStyle.Flat;
            saveTypeButton.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            saveTypeButton.ForeColor = Color.White;
            saveTypeButton.Location = new Point(118, 330);
            saveTypeButton.Name = "saveTypeButton";
            saveTypeButton.Size = new Size(120, 42);
            saveTypeButton.TabIndex = 9;
            saveTypeButton.Text = "Save Type";
            saveTypeButton.UseVisualStyleBackColor = false;
            //
            // deactivateTypeButton
            //
            deactivateTypeButton.BackColor = Color.FromArgb(197, 45, 45);
            deactivateTypeButton.FlatAppearance.BorderSize = 0;
            deactivateTypeButton.FlatStyle = FlatStyle.Flat;
            deactivateTypeButton.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            deactivateTypeButton.ForeColor = Color.White;
            deactivateTypeButton.Location = new Point(246, 330);
            deactivateTypeButton.Name = "deactivateTypeButton";
            deactivateTypeButton.Size = new Size(120, 42);
            deactivateTypeButton.TabIndex = 10;
            deactivateTypeButton.Text = "Deactivate";
            deactivateTypeButton.UseVisualStyleBackColor = false;
            //
            // securityTabPage
            //
            securityTabPage.AutoScroll = true;
            securityTabPage.BackColor = Color.White;
            securityTabPage.Controls.Add(minPasswordLengthLabel);
            securityTabPage.Controls.Add(minPasswordLengthUpDown);
            securityTabPage.Controls.Add(securityNoteLabel);
            securityTabPage.Location = new Point(4, 38);
            securityTabPage.Name = "securityTabPage";
            securityTabPage.Padding = new Padding(24);
            securityTabPage.Size = new Size(1188, 790);
            securityTabPage.TabIndex = 3;
            securityTabPage.Text = "Security";
            //
            // minPasswordLengthLabel
            //
            minPasswordLengthLabel.Font = new Font("Segoe UI", 9F);
            minPasswordLengthLabel.ForeColor = Color.FromArgb(53, 65, 77);
            minPasswordLengthLabel.Location = new Point(28, 28);
            minPasswordLengthLabel.Name = "minPasswordLengthLabel";
            minPasswordLengthLabel.Size = new Size(260, 30);
            minPasswordLengthLabel.TabIndex = 0;
            minPasswordLengthLabel.Text = "Minimum password length";
            minPasswordLengthLabel.TextAlign = ContentAlignment.MiddleLeft;
            //
            // minPasswordLengthUpDown
            //
            minPasswordLengthUpDown.Font = new Font("Segoe UI", 9F);
            minPasswordLengthUpDown.Location = new Point(300, 28);
            minPasswordLengthUpDown.Maximum = new decimal(new int[] { 64, 0, 0, 0 });
            minPasswordLengthUpDown.Minimum = new decimal(new int[] { 6, 0, 0, 0 });
            minPasswordLengthUpDown.Name = "minPasswordLengthUpDown";
            minPasswordLengthUpDown.Size = new Size(120, 27);
            minPasswordLengthUpDown.TabIndex = 1;
            minPasswordLengthUpDown.Value = new decimal(new int[] { 8, 0, 0, 0 });
            //
            // securityNoteLabel
            //
            securityNoteLabel.Font = new Font("Segoe UI", 9F);
            securityNoteLabel.ForeColor = Color.FromArgb(111, 124, 139);
            securityNoteLabel.Location = new Point(28, 84);
            securityNoteLabel.Name = "securityNoteLabel";
            securityNoteLabel.Size = new Size(732, 76);
            securityNoteLabel.TabIndex = 2;
            securityNoteLabel.Text = "Applies to passwords set by administrators and to staff creating their first password. Existing passwords keep working.";
            //
            // actionBarPanel
            //
            actionBarPanel.Controls.Add(saveSettingsButton);
            actionBarPanel.Controls.Add(revertButton);
            actionBarPanel.Controls.Add(settingsStatusLabel);
            actionBarPanel.Dock = DockStyle.Bottom;
            actionBarPanel.Location = new Point(21, 856);
            actionBarPanel.Name = "actionBarPanel";
            actionBarPanel.Padding = new Padding(0, 10, 0, 0);
            actionBarPanel.Size = new Size(1196, 64);
            actionBarPanel.TabIndex = 1;
            actionBarPanel.WrapContents = false;
            //
            // saveSettingsButton
            //
            saveSettingsButton.BackColor = Color.FromArgb(0, 137, 125);
            saveSettingsButton.FlatAppearance.BorderSize = 0;
            saveSettingsButton.FlatStyle = FlatStyle.Flat;
            saveSettingsButton.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            saveSettingsButton.ForeColor = Color.White;
            saveSettingsButton.Location = new Point(0, 10);
            saveSettingsButton.Margin = new Padding(0, 0, 9, 0);
            saveSettingsButton.Name = "saveSettingsButton";
            saveSettingsButton.Size = new Size(150, 45);
            saveSettingsButton.TabIndex = 0;
            saveSettingsButton.Text = "Save Settings";
            saveSettingsButton.UseVisualStyleBackColor = false;
            //
            // revertButton
            //
            revertButton.BackColor = Color.White;
            revertButton.FlatAppearance.BorderColor = Color.FromArgb(218, 225, 232);
            revertButton.FlatStyle = FlatStyle.Flat;
            revertButton.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            revertButton.ForeColor = Color.FromArgb(53, 65, 77);
            revertButton.Location = new Point(159, 10);
            revertButton.Margin = new Padding(0, 0, 16, 0);
            revertButton.Name = "revertButton";
            revertButton.Size = new Size(110, 45);
            revertButton.TabIndex = 1;
            revertButton.Text = "Revert";
            revertButton.UseVisualStyleBackColor = false;
            //
            // settingsStatusLabel
            //
            settingsStatusLabel.Font = new Font("Segoe UI", 9F);
            settingsStatusLabel.ForeColor = Color.FromArgb(111, 124, 139);
            settingsStatusLabel.Location = new Point(285, 10);
            settingsStatusLabel.Margin = new Padding(0);
            settingsStatusLabel.Name = "settingsStatusLabel";
            settingsStatusLabel.Size = new Size(600, 45);
            settingsStatusLabel.TabIndex = 2;
            settingsStatusLabel.TextAlign = ContentAlignment.MiddleLeft;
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
            pageTitleLabel.Text = "Clinic settings";
            pageTitleLabel.TextAlign = ContentAlignment.MiddleLeft;
            //
            // adminSettings
            //
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(243, 246, 249);
            ClientSize = new Size(1280, 780);
            Controls.Add(mainPanel);
            Controls.Add(sidebarPanel);
            Margin = new Padding(3, 4, 3, 4);
            MinimumSize = new Size(1120, 760);
            Name = "adminSettings";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Family Care Clinic | Settings";
            sidebarPanel.ResumeLayout(false);
            navigationPanel.ResumeLayout(false);
            profilePanel.ResumeLayout(false);
            brandPanel.ResumeLayout(false);
            mainPanel.ResumeLayout(false);
            contentPanel.ResumeLayout(false);
            settingsTabControl.ResumeLayout(false);
            clinicTabPage.ResumeLayout(false);
            clinicTabPage.PerformLayout();
            schedulingTabPage.ResumeLayout(false);
            ((ISupportInitialize)slotMinutesUpDown).EndInit();
            ((ISupportInitialize)maxDaysAheadUpDown).EndInit();
            ((ISupportInitialize)cancellationCutoffUpDown).EndInit();
            typesTabPage.ResumeLayout(false);
            typesLayout.ResumeLayout(false);
            ((ISupportInitialize)typesGrid).EndInit();
            typeEditorPanel.ResumeLayout(false);
            typeEditorPanel.PerformLayout();
            ((ISupportInitialize)typeDurationUpDown).EndInit();
            ((ISupportInitialize)typeFeeUpDown).EndInit();
            securityTabPage.ResumeLayout(false);
            ((ISupportInitialize)minPasswordLengthUpDown).EndInit();
            actionBarPanel.ResumeLayout(false);
            headerPanel.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion
    }
}

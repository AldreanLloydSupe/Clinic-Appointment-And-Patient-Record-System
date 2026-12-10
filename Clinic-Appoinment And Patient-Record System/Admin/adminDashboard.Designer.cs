using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace Clinic_Appoinment_And_Patient_Record_System.Admin
{
    partial class adminDashboard
    {
        private IContainer components = null;
        private Panel sidebarPanel;
        private Panel brandPanel;
        private Panel profilePanel;
        private Panel mainPanel;
        private Panel headerPanel;
        private Panel contentPanel;
        private Panel activeUsersCard;
        private Panel activeProvidersCard;
        private Panel registeredPatientsCard;
        private Panel todaysAppointmentsCard;
        private Panel activeUsersAccent;
        private Panel activeProvidersAccent;
        private Panel registeredPatientsAccent;
        private Panel todaysAppointmentsAccent;
        private Panel providerSectionPanel;
        private Panel activitySectionPanel;
        private FlowLayoutPanel navigationPanel;
        private TableLayoutPanel contentLayout;
        private TableLayoutPanel summaryPanel;
        private TableLayoutPanel sectionsLayout;
        private Label clinicNameLabel;
        private Label dashboardTitleLabel;
        private Label dateLabel;
        private Label adminNameLabel;
        private Label roleLabel;
        private Label activeUsersCaptionLabel;
        private Label activeUsersCountLabel;
        private Label activeProvidersCaptionLabel;
        private Label activeProvidersCountLabel;
        private Label registeredPatientsCaptionLabel;
        private Label registeredPatientsCountLabel;
        private Label todaysAppointmentsCaptionLabel;
        private Label todaysAppointmentsCountLabel;
        private Label alertLabel;
        private Label providerSectionTitleLabel;
        private Label activitySectionTitleLabel;
        private Button dashboardButton;
        private Button patientsButton;
        private Button appointmentsButton;
        private Button visitsButton;
        private Button billingButton;
        private Button reportsButton;
        private Button logoutButton;
        private Button viewReportButton;
        private DataGridView providerStatusGrid;
        private DataGridView recentActivityGrid;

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
            sidebarPanel = new Panel();
            navigationPanel = new FlowLayoutPanel();
            dashboardButton = new Button();
            patientsButton = new Button();
            appointmentsButton = new Button();
            visitsButton = new Button();
            billingButton = new Button();
            reportsButton = new Button();
            profilePanel = new Panel();
            logoutButton = new Button();
            roleLabel = new Label();
            adminNameLabel = new Label();
            brandPanel = new Panel();
            clinicNameLabel = new Label();
            mainPanel = new Panel();
            contentPanel = new Panel();
            contentLayout = new TableLayoutPanel();
            summaryPanel = new TableLayoutPanel();
            activeUsersCard = new Panel();
            activeUsersCountLabel = new Label();
            activeUsersCaptionLabel = new Label();
            activeUsersAccent = new Panel();
            activeProvidersCard = new Panel();
            activeProvidersCountLabel = new Label();
            activeProvidersCaptionLabel = new Label();
            activeProvidersAccent = new Panel();
            registeredPatientsCard = new Panel();
            registeredPatientsCountLabel = new Label();
            registeredPatientsCaptionLabel = new Label();
            registeredPatientsAccent = new Panel();
            todaysAppointmentsCard = new Panel();
            todaysAppointmentsCountLabel = new Label();
            todaysAppointmentsCaptionLabel = new Label();
            todaysAppointmentsAccent = new Panel();
            alertLabel = new Label();
            sectionsLayout = new TableLayoutPanel();
            providerSectionPanel = new Panel();
            providerStatusGrid = new DataGridView();
            dataGridViewTextBoxColumn4 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn5 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn6 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn7 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn8 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn9 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn10 = new DataGridViewTextBoxColumn();
            viewReportButton = new Button();
            providerSectionTitleLabel = new Label();
            activitySectionPanel = new Panel();
            recentActivityGrid = new DataGridView();
            dataGridViewTextBoxColumn1 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn2 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn3 = new DataGridViewTextBoxColumn();
            activitySectionTitleLabel = new Label();
            headerPanel = new Panel();
            dateLabel = new Label();
            dashboardTitleLabel = new Label();
            sidebarPanel.SuspendLayout();
            navigationPanel.SuspendLayout();
            profilePanel.SuspendLayout();
            brandPanel.SuspendLayout();
            mainPanel.SuspendLayout();
            contentPanel.SuspendLayout();
            contentLayout.SuspendLayout();
            summaryPanel.SuspendLayout();
            activeUsersCard.SuspendLayout();
            activeProvidersCard.SuspendLayout();
            registeredPatientsCard.SuspendLayout();
            todaysAppointmentsCard.SuspendLayout();
            sectionsLayout.SuspendLayout();
            providerSectionPanel.SuspendLayout();
            ((ISupportInitialize)providerStatusGrid).BeginInit();
            activitySectionPanel.SuspendLayout();
            ((ISupportInitialize)recentActivityGrid).BeginInit();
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
            navigationPanel.Controls.Add(patientsButton);
            navigationPanel.Controls.Add(appointmentsButton);
            navigationPanel.Controls.Add(visitsButton);
            navigationPanel.Controls.Add(billingButton);
            navigationPanel.Controls.Add(reportsButton);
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
            dashboardButton.BackColor = Color.FromArgb(0, 137, 125);
            dashboardButton.FlatAppearance.BorderSize = 0;
            dashboardButton.FlatStyle = FlatStyle.Flat;
            dashboardButton.Font = new Font("Segoe UI", 10F);
            dashboardButton.ForeColor = Color.White;
            dashboardButton.Location = new Point(3, 4);
            dashboardButton.Margin = new Padding(3, 4, 3, 4);
            dashboardButton.Name = "dashboardButton";
            dashboardButton.Size = new Size(247, 64);
            dashboardButton.TabIndex = 0;
            dashboardButton.Text = "   Dashboard";
            dashboardButton.TextAlign = ContentAlignment.MiddleLeft;
            dashboardButton.UseVisualStyleBackColor = false;
            // 
            // patientsButton
            // 
            patientsButton.BackColor = Color.FromArgb(22, 52, 80);
            patientsButton.FlatAppearance.BorderSize = 0;
            patientsButton.FlatStyle = FlatStyle.Flat;
            patientsButton.Font = new Font("Segoe UI", 10F);
            patientsButton.ForeColor = Color.White;
            patientsButton.Location = new Point(3, 76);
            patientsButton.Margin = new Padding(3, 4, 3, 4);
            patientsButton.Name = "patientsButton";
            patientsButton.Size = new Size(247, 64);
            patientsButton.TabIndex = 1;
            patientsButton.Text = "   Users";
            patientsButton.TextAlign = ContentAlignment.MiddleLeft;
            patientsButton.UseVisualStyleBackColor = false;
            // 
            // appointmentsButton
            // 
            appointmentsButton.BackColor = Color.FromArgb(22, 52, 80);
            appointmentsButton.FlatAppearance.BorderSize = 0;
            appointmentsButton.FlatStyle = FlatStyle.Flat;
            appointmentsButton.Font = new Font("Segoe UI", 10F);
            appointmentsButton.ForeColor = Color.White;
            appointmentsButton.Location = new Point(3, 148);
            appointmentsButton.Margin = new Padding(3, 4, 3, 4);
            appointmentsButton.Name = "appointmentsButton";
            appointmentsButton.Size = new Size(247, 64);
            appointmentsButton.TabIndex = 2;
            appointmentsButton.Text = "   Providers";
            appointmentsButton.TextAlign = ContentAlignment.MiddleLeft;
            appointmentsButton.UseVisualStyleBackColor = false;
            // 
            // visitsButton
            // 
            visitsButton.BackColor = Color.FromArgb(22, 52, 80);
            visitsButton.FlatAppearance.BorderSize = 0;
            visitsButton.FlatStyle = FlatStyle.Flat;
            visitsButton.Font = new Font("Segoe UI", 10F);
            visitsButton.ForeColor = Color.White;
            visitsButton.Location = new Point(3, 220);
            visitsButton.Margin = new Padding(3, 4, 3, 4);
            visitsButton.Name = "visitsButton";
            visitsButton.Size = new Size(247, 64);
            visitsButton.TabIndex = 3;
            visitsButton.Text = "   Settings";
            visitsButton.TextAlign = ContentAlignment.MiddleLeft;
            visitsButton.UseVisualStyleBackColor = false;
            // 
            // billingButton
            // 
            billingButton.BackColor = Color.FromArgb(22, 52, 80);
            billingButton.FlatAppearance.BorderSize = 0;
            billingButton.FlatStyle = FlatStyle.Flat;
            billingButton.Font = new Font("Segoe UI", 10F);
            billingButton.ForeColor = Color.White;
            billingButton.Location = new Point(3, 292);
            billingButton.Margin = new Padding(3, 4, 3, 4);
            billingButton.Name = "billingButton";
            billingButton.Size = new Size(247, 64);
            billingButton.TabIndex = 4;
            billingButton.Text = "   Reports";
            billingButton.TextAlign = ContentAlignment.MiddleLeft;
            billingButton.UseVisualStyleBackColor = false;
            // 
            // reportsButton
            // 
            reportsButton.BackColor = Color.FromArgb(22, 52, 80);
            reportsButton.FlatAppearance.BorderSize = 0;
            reportsButton.FlatStyle = FlatStyle.Flat;
            reportsButton.Font = new Font("Segoe UI", 10F);
            reportsButton.ForeColor = Color.White;
            reportsButton.Location = new Point(3, 364);
            reportsButton.Margin = new Padding(3, 4, 3, 4);
            reportsButton.Name = "reportsButton";
            reportsButton.Size = new Size(247, 64);
            reportsButton.TabIndex = 5;
            reportsButton.Text = "   Access Log";
            reportsButton.TextAlign = ContentAlignment.MiddleLeft;
            reportsButton.UseVisualStyleBackColor = false;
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
            contentPanel.Controls.Add(contentLayout);
            contentPanel.Dock = DockStyle.Fill;
            contentPanel.Location = new Point(0, 88);
            contentPanel.Margin = new Padding(3, 4, 3, 4);
            contentPanel.Name = "contentPanel";
            contentPanel.Padding = new Padding(21, 24, 21, 24);
            contentPanel.Size = new Size(1238, 936);
            contentPanel.TabIndex = 0;
            // 
            // contentLayout
            // 
            contentLayout.BackColor = Color.FromArgb(243, 246, 249);
            contentLayout.ColumnCount = 1;
            contentLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            contentLayout.Controls.Add(summaryPanel, 0, 0);
            contentLayout.Controls.Add(alertLabel, 0, 1);
            contentLayout.Controls.Add(sectionsLayout, 0, 2);
            contentLayout.Dock = DockStyle.Fill;
            contentLayout.Location = new Point(21, 24);
            contentLayout.Margin = new Padding(3, 4, 3, 4);
            contentLayout.Name = "contentLayout";
            contentLayout.RowCount = 3;
            contentLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 117F));
            contentLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 64F));
            contentLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            contentLayout.Size = new Size(1196, 888);
            contentLayout.TabIndex = 0;
            // 
            // summaryPanel
            // 
            summaryPanel.BackColor = Color.FromArgb(243, 246, 249);
            summaryPanel.ColumnCount = 4;
            summaryPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            summaryPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            summaryPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            summaryPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            summaryPanel.Controls.Add(activeUsersCard, 0, 0);
            summaryPanel.Controls.Add(activeProvidersCard, 1, 0);
            summaryPanel.Controls.Add(registeredPatientsCard, 2, 0);
            summaryPanel.Controls.Add(todaysAppointmentsCard, 3, 0);
            summaryPanel.Dock = DockStyle.Fill;
            summaryPanel.Location = new Point(3, 4);
            summaryPanel.Margin = new Padding(3, 4, 3, 4);
            summaryPanel.Name = "summaryPanel";
            summaryPanel.RowCount = 1;
            summaryPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            summaryPanel.Size = new Size(1190, 109);
            summaryPanel.TabIndex = 0;
            // 
            // activeUsersCard
            // 
            activeUsersCard.BackColor = Color.White;
            activeUsersCard.BorderStyle = BorderStyle.FixedSingle;
            activeUsersCard.Controls.Add(activeUsersCountLabel);
            activeUsersCard.Controls.Add(activeUsersCaptionLabel);
            activeUsersCard.Controls.Add(activeUsersAccent);
            activeUsersCard.Dock = DockStyle.Fill;
            activeUsersCard.Location = new Point(0, 0);
            activeUsersCard.Margin = new Padding(0, 0, 16, 0);
            activeUsersCard.Name = "activeUsersCard";
            activeUsersCard.Padding = new Padding(23, 11, 9, 11);
            activeUsersCard.Size = new Size(281, 109);
            activeUsersCard.TabIndex = 0;
            // 
            // activeUsersCountLabel
            // 
            activeUsersCountLabel.Dock = DockStyle.Fill;
            activeUsersCountLabel.Font = new Font("Segoe UI", 21F, FontStyle.Bold);
            activeUsersCountLabel.ForeColor = Color.FromArgb(36, 124, 218);
            activeUsersCountLabel.Location = new Point(29, 47);
            activeUsersCountLabel.Name = "activeUsersCountLabel";
            activeUsersCountLabel.Size = new Size(241, 49);
            activeUsersCountLabel.TabIndex = 0;
            activeUsersCountLabel.Text = "-";
            activeUsersCountLabel.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // activeUsersCaptionLabel
            // 
            activeUsersCaptionLabel.Dock = DockStyle.Top;
            activeUsersCaptionLabel.Font = new Font("Segoe UI", 9F);
            activeUsersCaptionLabel.ForeColor = Color.FromArgb(111, 124, 139);
            activeUsersCaptionLabel.Location = new Point(29, 11);
            activeUsersCaptionLabel.Name = "activeUsersCaptionLabel";
            activeUsersCaptionLabel.Size = new Size(241, 36);
            activeUsersCaptionLabel.TabIndex = 1;
            activeUsersCaptionLabel.Text = "Active user accounts";
            activeUsersCaptionLabel.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // activeUsersAccent
            // 
            activeUsersAccent.BackColor = Color.FromArgb(36, 124, 218);
            activeUsersAccent.Dock = DockStyle.Left;
            activeUsersAccent.Location = new Point(23, 11);
            activeUsersAccent.Margin = new Padding(3, 4, 3, 4);
            activeUsersAccent.Name = "activeUsersAccent";
            activeUsersAccent.Size = new Size(6, 85);
            activeUsersAccent.TabIndex = 2;
            // 
            // activeProvidersCard
            // 
            activeProvidersCard.BackColor = Color.White;
            activeProvidersCard.BorderStyle = BorderStyle.FixedSingle;
            activeProvidersCard.Controls.Add(activeProvidersCountLabel);
            activeProvidersCard.Controls.Add(activeProvidersCaptionLabel);
            activeProvidersCard.Controls.Add(activeProvidersAccent);
            activeProvidersCard.Dock = DockStyle.Fill;
            activeProvidersCard.Location = new Point(297, 0);
            activeProvidersCard.Margin = new Padding(0, 0, 16, 0);
            activeProvidersCard.Name = "activeProvidersCard";
            activeProvidersCard.Padding = new Padding(23, 11, 9, 11);
            activeProvidersCard.Size = new Size(281, 109);
            activeProvidersCard.TabIndex = 1;
            // 
            // activeProvidersCountLabel
            // 
            activeProvidersCountLabel.Dock = DockStyle.Fill;
            activeProvidersCountLabel.Font = new Font("Segoe UI", 21F, FontStyle.Bold);
            activeProvidersCountLabel.ForeColor = Color.FromArgb(0, 145, 130);
            activeProvidersCountLabel.Location = new Point(29, 47);
            activeProvidersCountLabel.Name = "activeProvidersCountLabel";
            activeProvidersCountLabel.Size = new Size(241, 49);
            activeProvidersCountLabel.TabIndex = 0;
            activeProvidersCountLabel.Text = "-";
            activeProvidersCountLabel.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // activeProvidersCaptionLabel
            // 
            activeProvidersCaptionLabel.Dock = DockStyle.Top;
            activeProvidersCaptionLabel.Font = new Font("Segoe UI", 9F);
            activeProvidersCaptionLabel.ForeColor = Color.FromArgb(111, 124, 139);
            activeProvidersCaptionLabel.Location = new Point(29, 11);
            activeProvidersCaptionLabel.Name = "activeProvidersCaptionLabel";
            activeProvidersCaptionLabel.Size = new Size(241, 36);
            activeProvidersCaptionLabel.TabIndex = 1;
            activeProvidersCaptionLabel.Text = "Active providers";
            activeProvidersCaptionLabel.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // activeProvidersAccent
            // 
            activeProvidersAccent.BackColor = Color.FromArgb(0, 145, 130);
            activeProvidersAccent.Dock = DockStyle.Left;
            activeProvidersAccent.Location = new Point(23, 11);
            activeProvidersAccent.Margin = new Padding(3, 4, 3, 4);
            activeProvidersAccent.Name = "activeProvidersAccent";
            activeProvidersAccent.Size = new Size(6, 85);
            activeProvidersAccent.TabIndex = 2;
            // 
            // registeredPatientsCard
            // 
            registeredPatientsCard.BackColor = Color.White;
            registeredPatientsCard.BorderStyle = BorderStyle.FixedSingle;
            registeredPatientsCard.Controls.Add(registeredPatientsCountLabel);
            registeredPatientsCard.Controls.Add(registeredPatientsCaptionLabel);
            registeredPatientsCard.Controls.Add(registeredPatientsAccent);
            registeredPatientsCard.Dock = DockStyle.Fill;
            registeredPatientsCard.Location = new Point(594, 0);
            registeredPatientsCard.Margin = new Padding(0, 0, 16, 0);
            registeredPatientsCard.Name = "registeredPatientsCard";
            registeredPatientsCard.Padding = new Padding(23, 11, 9, 11);
            registeredPatientsCard.Size = new Size(281, 109);
            registeredPatientsCard.TabIndex = 2;
            // 
            // registeredPatientsCountLabel
            // 
            registeredPatientsCountLabel.Dock = DockStyle.Fill;
            registeredPatientsCountLabel.Font = new Font("Segoe UI", 21F, FontStyle.Bold);
            registeredPatientsCountLabel.ForeColor = Color.FromArgb(123, 42, 171);
            registeredPatientsCountLabel.Location = new Point(29, 47);
            registeredPatientsCountLabel.Name = "registeredPatientsCountLabel";
            registeredPatientsCountLabel.Size = new Size(241, 49);
            registeredPatientsCountLabel.TabIndex = 0;
            registeredPatientsCountLabel.Text = "-";
            registeredPatientsCountLabel.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // registeredPatientsCaptionLabel
            // 
            registeredPatientsCaptionLabel.Dock = DockStyle.Top;
            registeredPatientsCaptionLabel.Font = new Font("Segoe UI", 9F);
            registeredPatientsCaptionLabel.ForeColor = Color.FromArgb(111, 124, 139);
            registeredPatientsCaptionLabel.Location = new Point(29, 11);
            registeredPatientsCaptionLabel.Name = "registeredPatientsCaptionLabel";
            registeredPatientsCaptionLabel.Size = new Size(241, 36);
            registeredPatientsCaptionLabel.TabIndex = 1;
            registeredPatientsCaptionLabel.Text = "Registered patients";
            registeredPatientsCaptionLabel.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // registeredPatientsAccent
            // 
            registeredPatientsAccent.BackColor = Color.FromArgb(123, 42, 171);
            registeredPatientsAccent.Dock = DockStyle.Left;
            registeredPatientsAccent.Location = new Point(23, 11);
            registeredPatientsAccent.Margin = new Padding(3, 4, 3, 4);
            registeredPatientsAccent.Name = "registeredPatientsAccent";
            registeredPatientsAccent.Size = new Size(6, 85);
            registeredPatientsAccent.TabIndex = 2;
            // 
            // todaysAppointmentsCard
            // 
            todaysAppointmentsCard.BackColor = Color.White;
            todaysAppointmentsCard.BorderStyle = BorderStyle.FixedSingle;
            todaysAppointmentsCard.Controls.Add(todaysAppointmentsCountLabel);
            todaysAppointmentsCard.Controls.Add(todaysAppointmentsCaptionLabel);
            todaysAppointmentsCard.Controls.Add(todaysAppointmentsAccent);
            todaysAppointmentsCard.Dock = DockStyle.Fill;
            todaysAppointmentsCard.Location = new Point(891, 0);
            todaysAppointmentsCard.Margin = new Padding(0);
            todaysAppointmentsCard.Name = "todaysAppointmentsCard";
            todaysAppointmentsCard.Padding = new Padding(23, 11, 9, 11);
            todaysAppointmentsCard.Size = new Size(299, 109);
            todaysAppointmentsCard.TabIndex = 3;
            // 
            // todaysAppointmentsCountLabel
            // 
            todaysAppointmentsCountLabel.Dock = DockStyle.Fill;
            todaysAppointmentsCountLabel.Font = new Font("Segoe UI", 21F, FontStyle.Bold);
            todaysAppointmentsCountLabel.ForeColor = Color.FromArgb(234, 133, 0);
            todaysAppointmentsCountLabel.Location = new Point(29, 47);
            todaysAppointmentsCountLabel.Name = "todaysAppointmentsCountLabel";
            todaysAppointmentsCountLabel.Size = new Size(259, 49);
            todaysAppointmentsCountLabel.TabIndex = 0;
            todaysAppointmentsCountLabel.Text = "-";
            todaysAppointmentsCountLabel.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // todaysAppointmentsCaptionLabel
            // 
            todaysAppointmentsCaptionLabel.Dock = DockStyle.Top;
            todaysAppointmentsCaptionLabel.Font = new Font("Segoe UI", 9F);
            todaysAppointmentsCaptionLabel.ForeColor = Color.FromArgb(111, 124, 139);
            todaysAppointmentsCaptionLabel.Location = new Point(29, 11);
            todaysAppointmentsCaptionLabel.Name = "todaysAppointmentsCaptionLabel";
            todaysAppointmentsCaptionLabel.Size = new Size(259, 36);
            todaysAppointmentsCaptionLabel.TabIndex = 1;
            todaysAppointmentsCaptionLabel.Text = "Today's appointments";
            todaysAppointmentsCaptionLabel.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // todaysAppointmentsAccent
            // 
            todaysAppointmentsAccent.BackColor = Color.FromArgb(234, 133, 0);
            todaysAppointmentsAccent.Dock = DockStyle.Left;
            todaysAppointmentsAccent.Location = new Point(23, 11);
            todaysAppointmentsAccent.Margin = new Padding(3, 4, 3, 4);
            todaysAppointmentsAccent.Name = "todaysAppointmentsAccent";
            todaysAppointmentsAccent.Size = new Size(6, 85);
            todaysAppointmentsAccent.TabIndex = 2;
            // 
            // alertLabel
            // 
            alertLabel.BackColor = Color.FromArgb(255, 244, 224);
            alertLabel.Dock = DockStyle.Fill;
            alertLabel.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            alertLabel.ForeColor = Color.FromArgb(211, 117, 0);
            alertLabel.Location = new Point(3, 117);
            alertLabel.Name = "alertLabel";
            alertLabel.Padding = new Padding(14, 0, 9, 0);
            alertLabel.Size = new Size(1190, 64);
            alertLabel.TabIndex = 1;
            alertLabel.Text = "ℹ Loading clinic status...";
            alertLabel.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // sectionsLayout
            // 
            sectionsLayout.BackColor = Color.FromArgb(243, 246, 249);
            sectionsLayout.ColumnCount = 2;
            sectionsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 60F));
            sectionsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 40F));
            sectionsLayout.Controls.Add(providerSectionPanel, 0, 0);
            sectionsLayout.Controls.Add(activitySectionPanel, 1, 0);
            sectionsLayout.Dock = DockStyle.Fill;
            sectionsLayout.Location = new Point(3, 185);
            sectionsLayout.Margin = new Padding(3, 4, 3, 4);
            sectionsLayout.Name = "sectionsLayout";
            sectionsLayout.Padding = new Padding(0, 5, 0, 0);
            sectionsLayout.RowCount = 1;
            sectionsLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            sectionsLayout.Size = new Size(1190, 699);
            sectionsLayout.TabIndex = 2;
            // 
            // providerSectionPanel
            // 
            providerSectionPanel.BackColor = Color.White;
            providerSectionPanel.BorderStyle = BorderStyle.FixedSingle;
            providerSectionPanel.Controls.Add(providerStatusGrid);
            providerSectionPanel.Controls.Add(viewReportButton);
            providerSectionPanel.Controls.Add(providerSectionTitleLabel);
            providerSectionPanel.Dock = DockStyle.Fill;
            providerSectionPanel.Location = new Point(0, 5);
            providerSectionPanel.Margin = new Padding(0, 0, 16, 0);
            providerSectionPanel.Name = "providerSectionPanel";
            providerSectionPanel.Padding = new Padding(18, 13, 18, 19);
            providerSectionPanel.Size = new Size(698, 694);
            providerSectionPanel.TabIndex = 0;
            // 
            // providerStatusGrid
            // 
            providerStatusGrid.AllowUserToAddRows = false;
            providerStatusGrid.AllowUserToDeleteRows = false;
            providerStatusGrid.AllowUserToResizeRows = false;
            providerStatusGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            providerStatusGrid.BackgroundColor = Color.White;
            providerStatusGrid.BorderStyle = BorderStyle.None;
            providerStatusGrid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            providerStatusGrid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            providerStatusGrid.ColumnHeadersHeight = 42;
            providerStatusGrid.Columns.AddRange(new DataGridViewColumn[] { dataGridViewTextBoxColumn4, dataGridViewTextBoxColumn5, dataGridViewTextBoxColumn6, dataGridViewTextBoxColumn7, dataGridViewTextBoxColumn8, dataGridViewTextBoxColumn9, dataGridViewTextBoxColumn10 });
            providerStatusGrid.EnableHeadersVisualStyles = false;
            providerStatusGrid.GridColor = Color.FromArgb(220, 226, 232);
            providerStatusGrid.Dock = DockStyle.Fill;
            providerStatusGrid.Location = new Point(0, 0);
            providerStatusGrid.Margin = new Padding(3, 4, 3, 4);
            providerStatusGrid.Name = "providerStatusGrid";
            providerStatusGrid.ReadOnly = true;
            providerStatusGrid.RowHeadersVisible = false;
            providerStatusGrid.RowHeadersWidth = 51;
            providerStatusGrid.RowTemplate.Height = 30;
            providerStatusGrid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            providerStatusGrid.Size = new Size(697, 340);
            providerStatusGrid.TabIndex = 0;
            // 
            // dataGridViewTextBoxColumn4
            // 
            dataGridViewTextBoxColumn4.HeaderText = "Provider";
            dataGridViewTextBoxColumn4.MinimumWidth = 6;
            dataGridViewTextBoxColumn4.Name = "dataGridViewTextBoxColumn4";
            dataGridViewTextBoxColumn4.ReadOnly = true;
            // 
            // dataGridViewTextBoxColumn5
            // 
            dataGridViewTextBoxColumn5.HeaderText = "Confirmed";
            dataGridViewTextBoxColumn5.MinimumWidth = 6;
            dataGridViewTextBoxColumn5.Name = "dataGridViewTextBoxColumn5";
            dataGridViewTextBoxColumn5.ReadOnly = true;
            // 
            // dataGridViewTextBoxColumn6
            // 
            dataGridViewTextBoxColumn6.HeaderText = "Checked\nin";
            dataGridViewTextBoxColumn6.MinimumWidth = 6;
            dataGridViewTextBoxColumn6.Name = "dataGridViewTextBoxColumn6";
            dataGridViewTextBoxColumn6.ReadOnly = true;
            // 
            // dataGridViewTextBoxColumn7
            // 
            dataGridViewTextBoxColumn7.HeaderText = "In\nProgress";
            dataGridViewTextBoxColumn7.MinimumWidth = 6;
            dataGridViewTextBoxColumn7.Name = "dataGridViewTextBoxColumn7";
            dataGridViewTextBoxColumn7.ReadOnly = true;
            // 
            // dataGridViewTextBoxColumn8
            // 
            dataGridViewTextBoxColumn8.HeaderText = "Completed";
            dataGridViewTextBoxColumn8.MinimumWidth = 6;
            dataGridViewTextBoxColumn8.Name = "dataGridViewTextBoxColumn8";
            dataGridViewTextBoxColumn8.ReadOnly = true;
            // 
            // dataGridViewTextBoxColumn9
            // 
            dataGridViewTextBoxColumn9.HeaderText = "Cancelled";
            dataGridViewTextBoxColumn9.MinimumWidth = 6;
            dataGridViewTextBoxColumn9.Name = "dataGridViewTextBoxColumn9";
            dataGridViewTextBoxColumn9.ReadOnly = true;
            // 
            // dataGridViewTextBoxColumn10
            // 
            dataGridViewTextBoxColumn10.HeaderText = "No\nShow";
            dataGridViewTextBoxColumn10.MinimumWidth = 6;
            dataGridViewTextBoxColumn10.Name = "dataGridViewTextBoxColumn10";
            dataGridViewTextBoxColumn10.ReadOnly = true;
            // 
            // viewReportButton
            // 
            viewReportButton.BackColor = Color.White;
            viewReportButton.Dock = DockStyle.Bottom;
            viewReportButton.FlatAppearance.BorderColor = Color.FromArgb(218, 225, 232);
            viewReportButton.FlatStyle = FlatStyle.Flat;
            viewReportButton.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            viewReportButton.ForeColor = Color.FromArgb(53, 65, 77);
            viewReportButton.Location = new Point(18, 625);
            viewReportButton.Margin = new Padding(3, 4, 3, 4);
            viewReportButton.Name = "viewReportButton";
            viewReportButton.Size = new Size(660, 48);
            viewReportButton.TabIndex = 1;
            viewReportButton.Text = "View full report";
            viewReportButton.UseVisualStyleBackColor = false;
            // 
            // providerSectionTitleLabel
            // 
            providerSectionTitleLabel.Dock = DockStyle.Top;
            providerSectionTitleLabel.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            providerSectionTitleLabel.ForeColor = Color.FromArgb(53, 65, 77);
            providerSectionTitleLabel.Location = new Point(18, 13);
            providerSectionTitleLabel.Name = "providerSectionTitleLabel";
            providerSectionTitleLabel.Size = new Size(660, 45);
            providerSectionTitleLabel.TabIndex = 2;
            providerSectionTitleLabel.Text = "Today by provider and status";
            providerSectionTitleLabel.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // activitySectionPanel
            // 
            activitySectionPanel.BackColor = Color.White;
            activitySectionPanel.BorderStyle = BorderStyle.FixedSingle;
            activitySectionPanel.Controls.Add(recentActivityGrid);
            activitySectionPanel.Controls.Add(activitySectionTitleLabel);
            activitySectionPanel.Dock = DockStyle.Fill;
            activitySectionPanel.Location = new Point(714, 5);
            activitySectionPanel.Margin = new Padding(0);
            activitySectionPanel.Name = "activitySectionPanel";
            activitySectionPanel.Padding = new Padding(18, 13, 18, 19);
            activitySectionPanel.Size = new Size(476, 694);
            activitySectionPanel.TabIndex = 1;
            // 
            // recentActivityGrid
            // 
            recentActivityGrid.AllowUserToAddRows = false;
            recentActivityGrid.AllowUserToDeleteRows = false;
            recentActivityGrid.AllowUserToResizeRows = false;
            recentActivityGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            recentActivityGrid.BackgroundColor = Color.White;
            recentActivityGrid.BorderStyle = BorderStyle.None;
            recentActivityGrid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            recentActivityGrid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            recentActivityGrid.ColumnHeadersHeight = 36;
            recentActivityGrid.Columns.AddRange(new DataGridViewColumn[] { dataGridViewTextBoxColumn1, dataGridViewTextBoxColumn2, dataGridViewTextBoxColumn3 });
            recentActivityGrid.EnableHeadersVisualStyles = false;
            recentActivityGrid.GridColor = Color.FromArgb(220, 226, 232);
            recentActivityGrid.Dock = DockStyle.Fill;
            recentActivityGrid.Location = new Point(0, 0);
            recentActivityGrid.Margin = new Padding(3, 4, 3, 4);
            recentActivityGrid.Name = "recentActivityGrid";
            recentActivityGrid.ReadOnly = true;
            recentActivityGrid.RowHeadersVisible = false;
            recentActivityGrid.RowHeadersWidth = 51;
            recentActivityGrid.RowTemplate.Height = 30;
            recentActivityGrid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            recentActivityGrid.Size = new Size(475, 509);
            recentActivityGrid.TabIndex = 0;
            // 
            // dataGridViewTextBoxColumn1
            // 
            dataGridViewTextBoxColumn1.HeaderText = "When";
            dataGridViewTextBoxColumn1.MinimumWidth = 6;
            dataGridViewTextBoxColumn1.Name = "dataGridViewTextBoxColumn1";
            dataGridViewTextBoxColumn1.ReadOnly = true;
            // 
            // dataGridViewTextBoxColumn2
            // 
            dataGridViewTextBoxColumn2.HeaderText = "User";
            dataGridViewTextBoxColumn2.MinimumWidth = 6;
            dataGridViewTextBoxColumn2.Name = "dataGridViewTextBoxColumn2";
            dataGridViewTextBoxColumn2.ReadOnly = true;
            // 
            // dataGridViewTextBoxColumn3
            // 
            dataGridViewTextBoxColumn3.HeaderText = "Action";
            dataGridViewTextBoxColumn3.MinimumWidth = 6;
            dataGridViewTextBoxColumn3.Name = "dataGridViewTextBoxColumn3";
            dataGridViewTextBoxColumn3.ReadOnly = true;
            // 
            // activitySectionTitleLabel
            // 
            activitySectionTitleLabel.Dock = DockStyle.Top;
            activitySectionTitleLabel.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            activitySectionTitleLabel.ForeColor = Color.FromArgb(53, 65, 77);
            activitySectionTitleLabel.Location = new Point(18, 13);
            activitySectionTitleLabel.Name = "activitySectionTitleLabel";
            activitySectionTitleLabel.Size = new Size(438, 45);
            activitySectionTitleLabel.TabIndex = 1;
            activitySectionTitleLabel.Text = "Recent account activity";
            activitySectionTitleLabel.TextAlign = ContentAlignment.MiddleLeft;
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
            dashboardTitleLabel.Text = "Dashboard";
            dashboardTitleLabel.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // adminDashboard
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(243, 246, 249);
            ClientSize = new Size(1485, 1024);
            Controls.Add(mainPanel);
            Controls.Add(sidebarPanel);
            Margin = new Padding(3, 4, 3, 4);
            MinimumSize = new Size(1140, 851);
            Name = "adminDashboard";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Family Care Clinic | Dashboard";
            sidebarPanel.ResumeLayout(false);
            navigationPanel.ResumeLayout(false);
            profilePanel.ResumeLayout(false);
            brandPanel.ResumeLayout(false);
            mainPanel.ResumeLayout(false);
            contentPanel.ResumeLayout(false);
            contentLayout.ResumeLayout(false);
            summaryPanel.ResumeLayout(false);
            activeUsersCard.ResumeLayout(false);
            activeProvidersCard.ResumeLayout(false);
            registeredPatientsCard.ResumeLayout(false);
            todaysAppointmentsCard.ResumeLayout(false);
            sectionsLayout.ResumeLayout(false);
            providerSectionPanel.ResumeLayout(false);
            ((ISupportInitialize)providerStatusGrid).EndInit();
            activitySectionPanel.ResumeLayout(false);
            ((ISupportInitialize)recentActivityGrid).EndInit();
            headerPanel.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn4;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn5;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn6;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn7;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn8;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn9;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn10;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn1;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn2;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn3;
    }
}

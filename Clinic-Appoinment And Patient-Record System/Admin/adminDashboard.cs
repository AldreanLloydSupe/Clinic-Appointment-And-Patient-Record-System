using System;
using System.Windows.Forms;
using Clinic_Appoinment_And_Patient_Record_System;

namespace Clinic_Appoinment_And_Patient_Record_System.Admin
{
    public partial class adminDashboard : Form
    {
        private readonly IFormNavigation navigation;

        public adminDashboard()
        {
            InitializeComponent();
            roleLabel.Text = UserSession.RoleDisplay("Administrator", "Administrator");
            dateLabel.Text = DateTime.Now.ToString("dddd, MMMM d, yyyy\r\nh:mm tt");
            navigation = new FormNavigationService(this);

            dashboardButton.Click += DashboardButton_Click;
            patientsButton.Click += UsersButton_Click;
            appointmentsButton.Click += ProvidersButton_Click;
            visitsButton.Click += SettingsButton_Click;
            billingButton.Click += ReportsButton_Click;
            reportsButton.Click += AccessLogButton_Click;
            logoutButton.Click += LogoutButton_Click;
            viewReportButton.Click += ReportsButton_Click;
        }

        private void DashboardButton_Click(object? sender, EventArgs e)
        {
            Activate();
        }

        private void UsersButton_Click(object? sender, EventArgs e)
        {
            navigation.ShowPage<adminUsers>();
        }

        private void ProvidersButton_Click(object? sender, EventArgs e)
        {
            navigation.ShowPage<adminProviders>();
        }

        private void SettingsButton_Click(object? sender, EventArgs e)
        {
            ShowUnavailableSection("Settings");
        }

        private void ReportsButton_Click(object? sender, EventArgs e)
        {
            navigation.ShowPage<adminReports>();
        }

        private void AccessLogButton_Click(object? sender, EventArgs e)
        {
            ShowUnavailableSection("Access Log");
        }

        private void LogoutButton_Click(object? sender, EventArgs e)
        {
            Close();
        }

        private static void ShowUnavailableSection(string sectionName)
        {
            MessageBox.Show(
                $"The {sectionName} section is not available yet.",
                "Coming soon",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }
    }
}

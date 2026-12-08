using System;
using System.Windows.Forms;
using Clinic_Appoinment_And_Patient_Record_System;

namespace Clinic_Appoinment_And_Patient_Record_System.Admin
{
    public partial class adminReports : Form
    {
        private readonly IFormNavigation navigation;

        public adminReports()
        {
            InitializeComponent();
            roleLabel.Text = UserSession.RoleDisplay("Administrator", "Administrator");
            dateLabel.Text = DateTime.Now.ToString("dddd, MMMM d, yyyy\r\nh:mm tt");
            navigation = new FormNavigationService(this);

            dashboardButton.Click += (_, _) => navigation.ReturnToRoot();
            usersButton.Click += (_, _) => navigation.ShowPage<adminUsers>();
            providersButton.Click += (_, _) => navigation.ShowPage<adminProviders>();
            settingsButton.Click += (_, _) => ShowUnavailableSection("Settings");
            reportsButton.Click += (_, _) => Activate();
            accessLogButton.Click += (_, _) => ShowUnavailableSection("Access Log");
            logoutButton.Click += (_, _) => Close();

            runButton.Click += RunButton_Click;
            exportCsvButton.Click += ExportCsvButton_Click;
            exportPdfButton.Click += ExportPdfButton_Click;
        }

        private void RunButton_Click(object? sender, EventArgs e)
        {
            MessageBox.Show("The report tables show sample data. Report filters are not connected to a data source yet.", "Reports", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private static void ExportCsvButton_Click(object? sender, EventArgs e)
        {
            MessageBox.Show("CSV export is not connected. The displayed report values are sample data.", "Export CSV", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private static void ExportPdfButton_Click(object? sender, EventArgs e)
        {
            MessageBox.Show("PDF export is not connected. The displayed report values are sample data.", "Export PDF", MessageBoxButtons.OK, MessageBoxIcon.Information);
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

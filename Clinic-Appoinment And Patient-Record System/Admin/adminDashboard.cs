using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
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
            navigation = new FormNavigationService(this);
            dashboardButton.Click += DashboardButton_Click;
            patientsButton.Click += PatientsButton_Click;
            appointmentsButton.Click += AppointmentsButton_Click;
            visitsButton.Click += VisitsButton_Click;
            billingButton.Click += BillingButton_Click;
            reportsButton.Click += ReportsButton_Click;
            logoutButton.Click += LogoutButton_Click;
        }

        private void DashboardButton_Click(object? sender, EventArgs e)
        {
            Activate();
        }

        private void PatientsButton_Click(object? sender, EventArgs e)
        {
            navigation.ShowPage<patiendRecords>();
        }

        private void AppointmentsButton_Click(object? sender, EventArgs e)
        {
            navigation.ShowPage<adminAppointment>();
        }

        private void VisitsButton_Click(object? sender, EventArgs e)
        {
            navigation.ShowPage<adminVisits>();
        }

        private void BillingButton_Click(object? sender, EventArgs e)
        {
            navigation.ShowPage<adminBilling>();
        }

        private void ReportsButton_Click(object? sender, EventArgs e)
        {
            navigation.ShowPage<adminReports>();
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

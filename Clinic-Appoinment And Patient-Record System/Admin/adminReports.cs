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
    public partial class adminReports : Form
    {
        private readonly IFormNavigation navigation;

        public adminReports()
        {
            InitializeComponent();
            roleLabel.Text = UserSession.RoleDisplay("Administrator", "Administrator");
            navigation = new FormNavigationService(this);
            dashboardButton.Click += (_, _) => navigation.ReturnToRoot();
            patientsButton.Click += (_, _) => navigation.ShowPage<patiendRecords>();
            appointmentsButton.Click += (_, _) => navigation.ShowPage<adminAppointment>();
            visitsButton.Click += (_, _) => navigation.ShowPage<adminVisits>();
            billingButton.Click += (_, _) => navigation.ShowPage<adminBilling>();
            reportsButton.Click += (_, _) => Activate();
            runButton.Click += RunButton_Click;
            exportButton.Click += ExportButton_Click;
            printButton.Click += PrintButton_Click;
        }

        private void RunButton_Click(object? sender, EventArgs e)
        {
            MessageBox.Show("There is no report data for the selected filters yet.", "Reports", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private static void ExportButton_Click(object? sender, EventArgs e)
        {
            MessageBox.Show("CSV export will be available when report data is connected.", "Export CSV", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private static void PrintButton_Click(object? sender, EventArgs e)
        {
            MessageBox.Show("Printing will be available when report data is connected.", "Print report", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}

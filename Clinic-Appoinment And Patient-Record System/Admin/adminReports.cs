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
            navigation = new FormNavigationService(this);
            dashboardButton.Click += (_, _) => Close();
            patientsButton.Click += (_, _) => navigation.OpenModal<patiendRecords>();
            appointmentsButton.Click += (_, _) => navigation.OpenModal<adminAppointment>();
            visitsButton.Click += (_, _) => navigation.OpenModal<adminVisits>();
            billingButton.Click += (_, _) => navigation.OpenModal<adminBilling>();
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

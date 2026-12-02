using System;
using System.Windows.Forms;

namespace Clinic_Appoinment_And_Patient_Record_System.Patients
{
    public partial class patientMyAppointments : Form
    {
        private readonly IFormNavigation navigation;

        public patientMyAppointments()
        {
            InitializeComponent();
            navigation = new FormNavigationService(this);
            welcomeLabel.Text = UserSession.WelcomeDisplay("Patient");
            dashboardButton.Click += (_, _) => navigation.ReturnToRoot();
            bookAppointmentButton.Click += (_, _) => navigation.ShowPage<patientBookAppointment>();
            myAppointmentsButton.Click += (_, _) => Activate();
            myProfileButton.Click += (_, _) => navigation.ShowPage<patientProfile>();
            logoutButton.Click += (_, _) => Close();
        }

        private void statusFilterComboBox_SelectedIndexChanged(object? sender, EventArgs e)
        {
            string selectedStatus = statusFilterComboBox.SelectedItem?.ToString() ?? "All";

            foreach (DataGridViewRow row in appointmentsGrid.Rows)
            {
                string rowStatus = row.Cells[3].Value?.ToString() ?? string.Empty;
                row.Visible = selectedStatus == "All" || rowStatus.Equals(selectedStatus, StringComparison.OrdinalIgnoreCase);
            }
        }

        private void rescheduleButton_Click(object? sender, EventArgs e)
        {
            if (appointmentsGrid.CurrentRow == null)
            {
                MessageBox.Show(
                    "Please select an appointment to reschedule.",
                    "Appointment required",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                return;
            }

            MessageBox.Show(
                "The selected appointment is ready to be rescheduled.",
                "Reschedule appointment",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        private void cancelAppointmentButton_Click(object? sender, EventArgs e)
        {
            if (appointmentsGrid.CurrentRow == null)
            {
                MessageBox.Show(
                    "Please select an appointment to cancel.",
                    "Appointment required",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                return;
            }

            if (string.IsNullOrWhiteSpace(cancelReasonTextBox.Text))
            {
                MessageBox.Show(
                    "Please enter a reason for cancelling the appointment.",
                    "Cancel reason required",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                cancelReasonTextBox.Focus();
                return;
            }

            appointmentsGrid.CurrentRow.Cells[3].Value = "Cancelled";
            cancelReasonTextBox.Clear();
            MessageBox.Show(
                "The appointment has been cancelled.",
                "Appointment cancelled",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        private void dashboardButton_Click(object sender, EventArgs e)
        {
            FormNavigationService navigation = new(this);
            navigation.OpenModal<patientDashboard>();
        }

        private void bookAppointmentButton_Click(object sender, EventArgs e)
        {
            FormNavigationService navigation = new(this);
            navigation.OpenModal<patientBookAppointment>();
        }

        private void myAppointmentsButton_Click(object sender, EventArgs e)
        {

        }

        private void myProfileButton_Click(object sender, EventArgs e)
        {
            FormNavigationService navigation = new(this);
            navigation.OpenModal<patientProfile>();
        }
    }
}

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
    public partial class adminAppointment : Form
    {
        private IReadOnlyList<AppointmentRecord> loadedAppointments = Array.Empty<AppointmentRecord>();
        private readonly IFormNavigation navigation;

        public adminAppointment()
        {
            InitializeComponent();
            roleLabel.Text = UserSession.RoleDisplay("Administrator", "Administrator");
            navigation = new FormNavigationService(this);
            dashboardButton.Click += (_, _) => navigation.ReturnToRoot();
            patientsButton.Click += (_, _) => navigation.ShowPage<patiendRecords>();
            appointmentsButton.Click += (_, _) => Activate();
            visitsButton.Click += (_, _) => navigation.ShowPage<adminVisits>();
            billingButton.Click += (_, _) => navigation.ShowPage<adminBilling>();
            reportsButton.Click += (_, _) => navigation.ShowPage<adminReports>();
            Load += AdminAppointment_Load;
            bookButton.Click += BookButton_Click;
            cancelAppointmentButton.Click += CancelAppointmentButton_Click;
        }

        private async void AdminAppointment_Load(object? sender, EventArgs e)
        {
            try
            {
                appointmentsButton.Enabled = false;
                loadedAppointments = await ClinicServices.Appointments.GetAllAsync();
                patientComboBox.Items.Clear();
                foreach (var appointment in loadedAppointments)
                {
                    patientComboBox.Items.Add($"{appointment.PatientName} - {appointment.AppointmentDate:d} {appointment.Status}");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Appointments could not be loaded. Check the database connection.\n\n{ex.Message}", "Database unavailable", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            finally
            {
                appointmentsButton.Enabled = true;
            }
        }

        private void BookButton_Click(object? sender, EventArgs e)
        {
            MessageBox.Show("Patient appointment requests are created from the patient booking screen.", "Appointment workflow", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void CancelAppointmentButton_Click(object? sender, EventArgs e)
        {
            if (patientComboBox.SelectedIndex < 0 || patientComboBox.SelectedIndex >= loadedAppointments.Count)
            {
                MessageBox.Show("Select an appointment record before cancelling it.", "Appointment required", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var appointment = loadedAppointments[patientComboBox.SelectedIndex];
            if (MessageBox.Show("Cancel the selected appointment?", "Cancel appointment", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            {
                return;
            }

            CancelAppointmentAsync(appointment.Id);
        }

        private async void CancelAppointmentAsync(long appointmentId)
        {
            try
            {
                await ClinicServices.Appointments.CancelAsync(appointmentId);
                MessageBox.Show("The appointment was cancelled.", "Appointment cancelled", MessageBoxButtons.OK, MessageBoxIcon.Information);
                await ReloadAppointmentsAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"The appointment could not be cancelled.\n\n{ex.Message}", "Database unavailable", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private async Task ReloadAppointmentsAsync()
        {
            loadedAppointments = await ClinicServices.Appointments.GetAllAsync();
            patientComboBox.Items.Clear();
            foreach (var appointment in loadedAppointments)
            {
                patientComboBox.Items.Add($"{appointment.PatientName} - {appointment.AppointmentDate:d} {appointment.Status}");
            }
        }
    }
}

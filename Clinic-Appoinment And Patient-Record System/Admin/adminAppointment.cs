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

        public adminAppointment()
        {
            InitializeComponent();
            Load += AdminAppointment_Load;
            bookButton.Click += BookButton_Click;
            cancelAppointmentButton.Click += CancelAppointmentButton_Click;
        }

        private void AdminAppointment_Load(object? sender, EventArgs e)
        {
            try
            {
                loadedAppointments = ClinicServices.Appointments.GetAllAsync().GetAwaiter().GetResult();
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

            try
            {
                ClinicServices.Appointments.CancelAsync(appointment.Id).GetAwaiter().GetResult();
                MessageBox.Show("The appointment was cancelled.", "Appointment cancelled", MessageBoxButtons.OK, MessageBoxIcon.Information);
                AdminAppointment_Load(this, EventArgs.Empty);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"The appointment could not be cancelled.\n\n{ex.Message}", "Database unavailable", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}

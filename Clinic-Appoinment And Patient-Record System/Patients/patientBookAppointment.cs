using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Text;
using System.Windows.Forms;
using Clinic_Appoinment_And_Patient_Record_System;

namespace Clinic_Appoinment_And_Patient_Record_System.Patients
{
    public partial class patientBookAppointment : Form
    {
        private readonly IFormNavigation navigation;
        private Button? selectedTimeButton;

        public patientBookAppointment()
        {
            InitializeComponent();
            CloseConfirmation.AttachExit(this);
            navigation = new FormNavigationService(this);
            welcomeLabel.Text = UserSession.WelcomeDisplay("Patient");
            dashboardButton.Click += (_, _) => navigation.ReturnToRoot();
            bookAppointmentButton.Click += (_, _) => Activate();
            myAppointmentsButton.Click += (_, _) => navigation.ShowPage<patientMyAppointments>();
            myProfileButton.Click += (_, _) => navigation.ShowPage<patientProfile>();
            logoutButton.Click += (_, _) => PatientUi.LogOut(this);
            Load += PatientBookAppointment_Load;

            foreach (Button timeButton in new[]
            {
                time0900Button,
                time1000Button,
                time1100Button,
                time1130Button
            })
            {
                timeButton.Click += timeButton_Click;
            }

            providerComboBox.DisplayMember = nameof(ProviderOption.FullName);
            providerComboBox.ValueMember = nameof(ProviderOption.ProviderId);
            appointmentTypeComboBox.DisplayMember = nameof(AppointmentTypeOption.TypeName);
            appointmentTypeComboBox.ValueMember = nameof(AppointmentTypeOption.AppointmentTypeId);
        }

        private async void PatientBookAppointment_Load(object? sender, EventArgs e)
        {
            try
            {
                providerComboBox.DataSource = await ClinicServices.Appointments.GetActiveProvidersAsync();
                appointmentTypeComboBox.DataSource = await ClinicServices.Appointments.GetActiveAppointmentTypesAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Appointment options could not be loaded from the database.\n\n{ex.Message}", "Database unavailable", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void timeButton_Click(object? sender, EventArgs e)
        {
            if (selectedTimeButton != null)
            {
                selectedTimeButton.BackColor = SystemColors.Control;
                selectedTimeButton.ForeColor = Color.FromArgb(0, 55, 105);
            }

            selectedTimeButton = sender as Button;
            if (selectedTimeButton != null)
            {
                selectedTimeButton.BackColor = Color.FromArgb(35, 83, 125);
                selectedTimeButton.ForeColor = Color.White;
            }
        }

        private void clearButton_Click(object? sender, EventArgs e)
        {
            appointmentDatePicker.Value = DateTime.Today;
            reasonTextBox.Clear();

            if (selectedTimeButton != null)
            {
                selectedTimeButton.BackColor = SystemColors.Control;
                selectedTimeButton.ForeColor = Color.FromArgb(0, 55, 105);
                selectedTimeButton = null;
            }
        }

        private async void requestAppointmentButton_Click(object? sender, EventArgs e)
        {
            if (selectedTimeButton == null)
            {
                MessageBox.Show(
                    "Please select an available time.",
                    "Appointment time required",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                return;
            }

            if (providerComboBox.SelectedItem is not ProviderOption provider ||
                appointmentTypeComboBox.SelectedItem is not AppointmentTypeOption appointmentType)
            {
                MessageBox.Show("Select a provider and appointment type.", "Appointment details required", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (PatientSession.Current is not { } patient ||
                !DateTime.TryParse(selectedTimeButton.Text, CultureInfo.CurrentCulture, DateTimeStyles.None, out var selectedTime))
            {
                MessageBox.Show("The patient session or selected time is invalid. Sign in again and select a valid time.", "Appointment details required", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            try
            {
                requestAppointmentButton.Enabled = false;
                clearButton.Enabled = false;
                Cursor = Cursors.WaitCursor;

                var appointment = new NewAppointment(
                    patient.PatientId,
                    patient.UserId,
                    provider.ProviderId,
                    appointmentType.AppointmentTypeId,
                    appointmentDatePicker.Value.Date.Add(selectedTime.TimeOfDay),
                    reasonTextBox.Text.Trim());

                await ClinicServices.Appointments.RequestAsync(appointment);
                MessageBox.Show("Your appointment request has been saved.", "Request submitted", MessageBoxButtons.OK, MessageBoxIcon.Information);
                clearButton.PerformClick();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"The appointment could not be saved. Check the database connection.\n\n{ex.Message}", "Database unavailable", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            finally
            {
                requestAppointmentButton.Enabled = true;
                clearButton.Enabled = true;
                Cursor = Cursors.Default;
            }
        }

    }
}

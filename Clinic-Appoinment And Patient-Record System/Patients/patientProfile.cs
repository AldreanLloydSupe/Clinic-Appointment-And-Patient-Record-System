using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Clinic_Appoinment_And_Patient_Record_System.Patients
{
    public partial class patientProfile : Form
    {
        private readonly IFormNavigation navigation;

        public patientProfile()
        {
            InitializeComponent();
            navigation = new FormNavigationService(this);
            welcomeLabel.Text = UserSession.WelcomeDisplay("Patient");
            dashboardButton.Click += (_, _) => navigation.ReturnToRoot();
            bookAppointmentButton.Click += (_, _) => navigation.ShowPage<patientBookAppointment>();
            myAppointmentsButton.Click += (_, _) => navigation.ShowPage<patientMyAppointments>();
            myProfileButton.Click += (_, _) => Activate();
            logoutButton.Click += (_, _) => Close();
        }

        private void saveChangesButton_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(fullNameTextBox.Text))
            {
                MessageBox.Show(
                    "Please enter your full name.",
                    "Full name required",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                fullNameTextBox.Focus();
                return;
            }

            MessageBox.Show(
                "Your profile changes have been saved.",
                "Profile updated",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        private void changePasswordButton_Click(object? sender, EventArgs e)
        {
            MessageBox.Show(
                "The password-change screen will be available here.",
                "Change password",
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
            FormNavigationService navigation = new(this);
            navigation.OpenModal<patientMyAppointments>();
        }
    }
}

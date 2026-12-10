using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using Clinic_Appoinment_And_Patient_Record_System;

namespace Clinic_Appoinment_And_Patient_Record_System.Patients
{
    public partial class patientDashboard : Form
    {
        private readonly IFormNavigation navigation;

        public patientDashboard()
        {
            InitializeComponent();
            CloseConfirmation.AttachExit(this);
            navigation = new FormNavigationService(this);
            welcomeLabel.Text = UserSession.WelcomeDisplay("Patient");
            dashboardButton.Click += (_, _) => Activate();
            bookAppointmentButton.Click += (_, _) => navigation.ShowPage<patientBookAppointment>();
            myAppointmentsButton.Click += (_, _) => navigation.ShowPage<patientMyAppointments>();
            myProfileButton.Click += (_, _) => navigation.ShowPage<patientProfile>();
            logoutButton.Click += (_, _) => PatientUi.LogOut(this);
        }

        private void bookAppointmentButton_Click(object sender, EventArgs e)
        {
        }
    }
}

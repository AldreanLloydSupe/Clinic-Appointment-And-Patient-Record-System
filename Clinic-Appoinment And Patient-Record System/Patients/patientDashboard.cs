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
        public patientDashboard()
        {
            InitializeComponent();
            var patient = PatientSession.Current;
            if (patient != null)
            {
                welcomeLabel.Text = $"Welcome, {patient.FullName}";
            }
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

        private void myProfileButton_Click(object sender, EventArgs e)
        {
            FormNavigationService navigation = new(this);
            navigation.OpenModal<patientProfile>();
        }
    }
}

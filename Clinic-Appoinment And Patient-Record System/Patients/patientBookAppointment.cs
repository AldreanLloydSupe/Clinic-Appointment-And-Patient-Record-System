using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Clinic_Appoinment_And_Patient_Record_System.Patients
{
    public partial class patientBookAppointment : Form
    {
        private Button? selectedTimeButton;

        public patientBookAppointment()
        {
            InitializeComponent();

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

        private void requestAppointmentButton_Click(object? sender, EventArgs e)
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

            MessageBox.Show(
                "Your appointment request has been submitted.",
                "Request submitted",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }
    }
}

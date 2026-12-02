using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Clinic_Appoinment_And_Patient_Record_System.Admin
{
    public partial class patiendRecords : Form
    {
        private readonly IFormNavigation navigation;

        public patiendRecords()
        {
            InitializeComponent();
            navigation = new FormNavigationService(this);
            roleLabel.Text = UserSession.RoleDisplay("Administrator", "Administrator");
            ApplyLayoutForDesigner();
            dashboardButton.Click += DashboardButton_Click;
            patientsButton.Click += (_, _) => Activate();
            appointmentsButton.Click += (_, _) => navigation.ShowPage<adminAppointment>();
            visitsButton.Click += (_, _) => navigation.ShowPage<adminVisits>();
            billingButton.Click += (_, _) => navigation.ShowPage<adminBilling>();
            reportsButton.Click += (_, _) => navigation.ShowPage<adminReports>();
        }

        private void DashboardButton_Click(object? sender, EventArgs e)
        {
            navigation.ReturnToRoot();
        }

        private void ApplyLayoutForDesigner()
        {
            ConfigureNavButton(dashboardButton, "Dashboard", 12, 93);
            ConfigureNavButton(patientsButton, "Patients", 111, 75);
            ConfigureNavButton(appointmentsButton, "Appointments", 192, 111);
            ConfigureNavButton(visitsButton, "Visits", 309, 60);
            ConfigureNavButton(billingButton, "Billing", 375, 64);
            ConfigureNavButton(reportsButton, "Reports", 445, 75);

            patientsButton.BackColor = Color.FromArgb(35, 83, 125);
            patientsButton.ForeColor = Color.White;
            patientsButton.UseVisualStyleBackColor = false;

            ConfigureGrid(patientsGrid, new Point(10, 67), new Size(439, 113));
            ConfigureGrid(historyGrid, new Point(10, 218), new Size(439, 105));

            ConfigureTextBox(searchTextBox, 120, 35, 329, 23);
            ConfigureTextBox(patientNumberTextBox, 120, 35, 329, 23);
            ConfigureTextBox(fullNameTextBox, 120, 67, 329, 23);
            ConfigureTextBox(contactTextBox, 120, 131, 329, 23);
            ConfigureTextBox(emergencyContactTextBox, 120, 163, 329, 23);
            ConfigureTextBox(allergiesTextBox, 120, 205, 329, 58);
            ConfigureTextBox(notesTextBox, 120, 279, 329, 58);
            allergiesTextBox.Multiline = true;
            notesTextBox.Multiline = true;

            dateOfBirthPicker.Location = new Point(120, 99);
            dateOfBirthPicker.Size = new Size(329, 23);
            dateOfBirthPicker.Format = DateTimePickerFormat.Short;
            dateOfBirthPicker.ShowCheckBox = true;
            dateOfBirthPicker.Checked = false;
            consentCheckBox.Location = new Point(124, 360);
            activeCheckBox.Location = new Point(124, 398);
            activeCheckBox.Checked = true;
        }
    }
}

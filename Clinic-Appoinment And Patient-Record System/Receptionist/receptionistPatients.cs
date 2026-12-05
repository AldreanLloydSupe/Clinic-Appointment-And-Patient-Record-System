using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using Clinic_Appoinment_And_Patient_Record_System.Admin;

namespace Clinic_Appoinment_And_Patient_Record_System.Receptionist
{
    public partial class receptionistPatients : Form
    {
        private readonly IFormNavigation navigation;
        private readonly List<PatientRecord> patients = new();
        private PatientRecord? selectedPatient;

        public receptionistPatients()
        {
            InitializeComponent();
            navigation = new FormNavigationService(this);
            dateLabel.Text = DateTime.Now.ToString("dddd, MMMM d, yyyy\nh:mm tt");

            dashboardButton.Click += (_, _) => navigation.ReturnToRoot();
            appointmentsButton.Click += (_, _) => navigation.ShowPage<receptionistAppointments>();
            billingButton.Click += (_, _) => navigation.ShowPage<receptionistBilling>();
            logoutButton.Click += (_, _) => Close();
            searchBox.TextChanged += (_, _) => RefreshPatientGrid();
            includeInactiveCheckBox.CheckedChanged += (_, _) => RefreshPatientGrid();
            patientGrid.SelectionChanged += (_, _) => LoadSelectedPatient();
            saveButton.Click += (_, _) => SavePatient();
            newPatientButton.Click += (_, _) => ClearProfile();
            markInactiveButton.Click += (_, _) => SetPatientActive(false);
            historyGrid.CellFormatting += HistoryGrid_CellFormatting;

            AddSamplePatients();
            AddSampleAppointments();
            RefreshPatientGrid();
        }

        private void AddSamplePatients()
        {
            patients.Add(new PatientRecord
            {
                Number = "P-2026-0001",
                FirstName = "Maria",
                LastName = "Cruz",
                Phone = "0917 555 0101",
                DateOfBirth = "March 14, 1988",
                Email = "maria.cruz@example.com",
                EmergencyContact = "Jose Cruz",
                EmergencyPhone = "0917 555 0102",
                Allergies = "Penicillin",
                MedicalHistory = "Hypertension",
                ConsentRecorded = true,
                IsActive = true
            });
            patients.Add(new PatientRecord
            {
                Number = "P-2026-0002",
                FirstName = "Juan",
                LastName = "Dela Cruz",
                Phone = "0917 555 0111",
                DateOfBirth = "June 2, 1990",
                Email = "juan.delacruz@example.com",
                EmergencyContact = "Ana Dela Cruz",
                EmergencyPhone = "0917 555 0112",
                IsActive = true
            });
        }

        private void AddSampleAppointments()
        {
            historyGrid.Rows.Add("Dec 3, 2026 3:00 PM", "Dr. Ana Reyes", "Follow-up Check-up", "Blood pressure check", "Requested");
            historyGrid.Rows.Add("Dec 3, 2026 9:00 AM", "Dr. Ana Reyes", "General Consultation", "Cough and colds", "Completed");
        }

        private void RefreshPatientGrid()
        {
            var query = searchBox.Text.Trim();
            var matches = patients.FindAll(patient =>
                (includeInactiveCheckBox.Checked || patient.IsActive) &&
                (query.Length == 0 || patient.Number.Contains(query, StringComparison.OrdinalIgnoreCase) ||
                 patient.FirstName.Contains(query, StringComparison.OrdinalIgnoreCase) ||
                 patient.LastName.Contains(query, StringComparison.OrdinalIgnoreCase) ||
                 patient.Phone.Contains(query, StringComparison.OrdinalIgnoreCase)));

            patientGrid.Rows.Clear();
            var selectedIndex = -1;
            foreach (var patient in matches)
            {
                var index = patientGrid.Rows.Add(patient.Number, $"{patient.LastName}, {patient.FirstName}", patient.Phone, patient.IsActive ? "Active" : "Inactive");
                patientGrid.Rows[index].Tag = patient;
                if (patient.IsActive)
                {
                    patientGrid.Rows[index].Cells[3].Style.ForeColor = Color.FromArgb(48, 125, 62);
                    patientGrid.Rows[index].Cells[3].Style.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
                }
                if (patient == selectedPatient)
                {
                    selectedIndex = index;
                }
            }

            if (patientGrid.Rows.Count == 0)
            {
                selectedPatient = null;
                ClearProfileFields();
                return;
            }

            if (selectedIndex < 0)
            {
                selectedIndex = 0;
            }
            patientGrid.CurrentCell = patientGrid.Rows[selectedIndex].Cells[0];
            patientGrid.Rows[selectedIndex].Selected = true;
            LoadSelectedPatient();
        }

        private void LoadSelectedPatient()
        {
            if (patientGrid.CurrentRow?.Tag is not PatientRecord patient)
            {
                return;
            }

            selectedPatient = patient;
            patientNumberBox.Text = patient.Number;
            firstNameBox.Text = patient.FirstName;
            lastNameBox.Text = patient.LastName;
            dateOfBirthBox.Text = patient.DateOfBirth;
            phoneBox.Text = patient.Phone;
            emailBox.Text = patient.Email;
            emergencyContactBox.Text = patient.EmergencyContact;
            emergencyPhoneBox.Text = patient.EmergencyPhone;
            allergiesBox.Text = patient.Allergies;
            medicalHistoryBox.Text = patient.MedicalHistory;
            notesBox.Text = patient.Notes;
            consentCheckBox.Checked = patient.ConsentRecorded;
            activeCheckBox.Checked = patient.IsActive;
        }

        private void SavePatient()
        {
            if (string.IsNullOrWhiteSpace(firstNameBox.Text) || string.IsNullOrWhiteSpace(lastNameBox.Text) || string.IsNullOrWhiteSpace(phoneBox.Text))
            {
                MessageBox.Show("Enter the patient's first name, last name, and phone number.", "Required information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (selectedPatient == null)
            {
                selectedPatient = new PatientRecord { Number = $"P-2026-{patients.Count + 1:0000}" };
                patients.Add(selectedPatient);
            }

            selectedPatient.FirstName = firstNameBox.Text.Trim();
            selectedPatient.LastName = lastNameBox.Text.Trim();
            selectedPatient.DateOfBirth = dateOfBirthBox.Text.Trim();
            selectedPatient.Phone = phoneBox.Text.Trim();
            selectedPatient.Email = emailBox.Text.Trim();
            selectedPatient.EmergencyContact = emergencyContactBox.Text.Trim();
            selectedPatient.EmergencyPhone = emergencyPhoneBox.Text.Trim();
            selectedPatient.Allergies = allergiesBox.Text.Trim();
            selectedPatient.MedicalHistory = medicalHistoryBox.Text.Trim();
            selectedPatient.Notes = notesBox.Text.Trim();
            selectedPatient.ConsentRecorded = consentCheckBox.Checked;
            selectedPatient.IsActive = activeCheckBox.Checked;
            RefreshPatientGrid();
        }

        private void ClearProfile()
        {
            selectedPatient = null;
            patientGrid.ClearSelection();
            patientGrid.CurrentCell = null;
            ClearProfileFields();
            firstNameBox.Focus();
        }

        private void ClearProfileFields()
        {
            patientNumberBox.Clear();
            firstNameBox.Clear();
            lastNameBox.Clear();
            dateOfBirthBox.Clear();
            phoneBox.Clear();
            emailBox.Clear();
            emergencyContactBox.Clear();
            emergencyPhoneBox.Clear();
            allergiesBox.Clear();
            medicalHistoryBox.Clear();
            notesBox.Clear();
            consentCheckBox.Checked = false;
            activeCheckBox.Checked = true;
        }

        private void SetPatientActive(bool isActive)
        {
            if (selectedPatient == null)
            {
                return;
            }

            selectedPatient.IsActive = isActive;
            activeCheckBox.Checked = isActive;
            RefreshPatientGrid();
        }

        private static void HistoryGrid_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.ColumnIndex != 4 || e.Value?.ToString() is not string status)
            {
                return;
            }

            e.CellStyle.ForeColor = status switch
            {
                "Completed" => Color.FromArgb(48, 125, 62),
                "Requested" => Color.FromArgb(218, 145, 0),
                _ => e.CellStyle.ForeColor
            };
            e.CellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        }

        private sealed class PatientRecord
        {
            public string Number { get; set; } = string.Empty;
            public string FirstName { get; set; } = string.Empty;
            public string LastName { get; set; } = string.Empty;
            public string Phone { get; set; } = string.Empty;
            public string DateOfBirth { get; set; } = string.Empty;
            public string Email { get; set; } = string.Empty;
            public string EmergencyContact { get; set; } = string.Empty;
            public string EmergencyPhone { get; set; } = string.Empty;
            public string Allergies { get; set; } = string.Empty;
            public string MedicalHistory { get; set; } = string.Empty;
            public string Notes { get; set; } = string.Empty;
            public bool ConsentRecorded { get; set; }
            public bool IsActive { get; set; }
        }
    }
}

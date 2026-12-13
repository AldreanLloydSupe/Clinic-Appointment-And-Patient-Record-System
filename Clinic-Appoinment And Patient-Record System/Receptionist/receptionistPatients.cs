using System;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;
using Clinic_Appoinment_And_Patient_Record_System.Admin;

namespace Clinic_Appoinment_And_Patient_Record_System.Receptionist
{
    public partial class receptionistPatients : Form
    {
        private readonly IFormNavigation navigation;
        private readonly System.Windows.Forms.Timer searchTimer = new() { Interval = 300 };
        private ReceptionData.PatientDetails? selectedPatient;
        private bool isFillingGrid;
        private bool suppressInactiveReload;
        private int profileRequest;
        private int? lastViewedPatientId;

        public receptionistPatients()
        {
            InitializeComponent();
            CloseConfirmation.AttachExit(this);
            UiLayout.UseVisualTabOrder(this);
            navigation = new FormNavigationService(this);
            dateLabel.Text = DateTime.Now.ToString("dddd, MMMM d, yyyy\nh:mm tt");
            ReceptionUi.ApplyUser(userLabel);
            patientGrid.ReadOnly = true;
            patientGrid.MultiSelect = false;
            historyGrid.ReadOnly = true;

            dashboardButton.Click += (_, _) => navigation.ReturnToRoot();
            appointmentsButton.Click += (_, _) => navigation.ShowPage<receptionistAppointments>();
            billingButton.Click += (_, _) => navigation.ShowPage<receptionistBilling>();
            logoutButton.Click += (_, _) => ReceptionUi.LogOut(this);

            searchBox.TextChanged += (_, _) => { searchTimer.Stop(); searchTimer.Start(); };
            searchTimer.Tick += async (_, _) => { searchTimer.Stop(); await LoadPatientsAsync(selectedPatient?.Id); };
            includeInactiveCheckBox.CheckedChanged += async (_, _) =>
            {
                if (!suppressInactiveReload)
                {
                    await LoadPatientsAsync(selectedPatient?.Id);
                }
            };
            patientGrid.SelectionChanged += async (_, _) =>
            {
                if (!isFillingGrid)
                {
                    await LoadSelectedPatientAsync();
                }
            };
            saveButton.Click += async (_, _) => await SavePatientAsync();
            newPatientButton.Click += (_, _) => ClearProfile();
            markInactiveButton.Click += async (_, _) => await MarkInactiveAsync();
            historyGrid.CellFormatting += HistoryGrid_CellFormatting;
            // Billing state per appointment (invoice number and what is still due); no clinical details.
            historyGrid.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "historyBillingColumn",
                HeaderText = "Billing",
                FillWeight = 95F,
                MinimumWidth = 6,
                SortMode = DataGridViewColumnSortMode.NotSortable
            });
            FormClosed += (_, _) => searchTimer.Dispose();

            Load += async (_, _) => await LoadPatientsAsync(null);
        }

        private async Task LoadPatientsAsync(int? selectId)
        {
            try
            {
                var patients = await ReceptionData.SearchPatientsAsync(searchBox.Text, includeInactiveCheckBox.Checked);

                isFillingGrid = true;
                patientGrid.Rows.Clear();
                var selectedIndex = -1;
                foreach (var patient in patients)
                {
                    var index = patientGrid.Rows.Add(patient.Number, patient.FullName, patient.Phone, patient.IsActive ? "Active" : "Inactive");
                    var row = patientGrid.Rows[index];
                    row.Tag = patient.Id;
                    row.Cells[3].Style.ForeColor = patient.IsActive ? Color.FromArgb(48, 125, 62) : Color.FromArgb(150, 150, 150);
                    row.Cells[3].Style.Font = UiFonts.Bold9;
                    if (patient.Id == selectId)
                    {
                        selectedIndex = index;
                    }
                }

                if (patientGrid.Rows.Count == 0)
                {
                    isFillingGrid = false;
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
                isFillingGrid = false;
                await LoadSelectedPatientAsync();
            }
            catch (Exception ex)
            {
                ReceptionUi.ShowDbError("Patients could not be loaded.", ex);
            }
            finally
            {
                isFillingGrid = false;
            }
        }

        private async Task LoadSelectedPatientAsync()
        {
            if (patientGrid.CurrentRow?.Tag is not int patientId)
            {
                return;
            }

            var request = ++profileRequest;
            try
            {
                var patient = await ReceptionData.GetPatientAsync(patientId);
                var history = await PatientRecordData.GetAppointmentHistoryAsync(patientId);
                if (request != profileRequest)
                {
                    return; // a newer selection is already loading
                }

                if (patient == null)
                {
                    selectedPatient = null;
                    ClearProfileFields();
                    return;
                }

                if (lastViewedPatientId != patientId)
                {
                    lastViewedPatientId = patientId;
                    _ = AuditLog.TryLogAsync(AuditLog.ViewedPatientRecord, patientId);
                }

                selectedPatient = patient;
                patientNumberBox.Text = patient.Number;
                firstNameBox.Text = patient.FirstName;
                lastNameBox.Text = patient.LastName;
                dateOfBirthBox.Text = patient.DateOfBirth?.ToString("MMMM d, yyyy", CultureInfo.CurrentCulture) ?? string.Empty;
                phoneBox.Text = patient.Phone;
                emailBox.Text = patient.Email;
                emergencyContactBox.Text = patient.EmergencyContactName;
                emergencyPhoneBox.Text = patient.EmergencyContactPhone;
                allergiesBox.Text = patient.Allergies;
                medicalHistoryBox.Text = patient.MedicalHistory;
                notesBox.Text = patient.Notes;
                consentCheckBox.Checked = patient.ConsentGiven;
                activeCheckBox.Checked = patient.IsActive;

                historyGrid.Rows.Clear();
                foreach (var appointment in history)
                {
                    historyGrid.Rows.Add(
                        appointment.Start.ToString("MMM d, yyyy h:mm tt"),
                        appointment.ProviderName,
                        appointment.TypeName,
                        appointment.Reason,
                        appointment.Status,
                        appointment.Billing);
                }
            }
            catch (Exception ex)
            {
                if (request == profileRequest)
                {
                    ReceptionUi.ShowDbError("The patient profile could not be loaded.", ex);
                }
            }
        }

        private async Task SavePatientAsync()
        {
            if (string.IsNullOrWhiteSpace(firstNameBox.Text) || string.IsNullOrWhiteSpace(lastNameBox.Text) || string.IsNullOrWhiteSpace(phoneBox.Text))
            {
                MessageBox.Show("Enter the patient's first name, last name, and phone number.", "Required information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            DateTime? dateOfBirth = null;
            var dobText = dateOfBirthBox.Text.Trim();
            if (dobText.Length > 0)
            {
                if (!DateTime.TryParse(dobText, CultureInfo.CurrentCulture, DateTimeStyles.AllowWhiteSpaces, out var parsed))
                {
                    MessageBox.Show("Enter the date of birth as a valid date, for example \"March 14, 1988\" or \"1988-03-14\".", "Invalid date of birth", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    dateOfBirthBox.Focus();
                    return;
                }
                if (parsed.Date > DateTime.Today || parsed.Year < 1900)
                {
                    MessageBox.Show("The date of birth cannot be in the future or before 1900.", "Invalid date of birth", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    dateOfBirthBox.Focus();
                    return;
                }
                dateOfBirth = parsed.Date;
            }

            var email = emailBox.Text.Trim();
            if (email.Length > 0 && (!email.Contains('@') || email.Length > 100))
            {
                MessageBox.Show("Enter a valid email address or leave it blank.", "Invalid email", MessageBoxButtons.OK, MessageBoxIcon.Information);
                emailBox.Focus();
                return;
            }

            if (firstNameBox.Text.Trim().Length > 60 || lastNameBox.Text.Trim().Length > 60 ||
                phoneBox.Text.Trim().Length > 20 || emergencyPhoneBox.Text.Trim().Length > 20 ||
                emergencyContactBox.Text.Trim().Length > 100 || allergiesBox.Text.Trim().Length > 500 ||
                medicalHistoryBox.Text.Trim().Length > 1000 || notesBox.Text.Trim().Length > 1000)
            {
                MessageBox.Show("One of the fields is too long (names 60, phone 20, emergency contact 100, allergies 500, history/notes 1000 characters).", "Text too long", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var patient = new ReceptionData.PatientDetails
            {
                Id = selectedPatient?.Id ?? 0,
                FirstName = firstNameBox.Text.Trim(),
                LastName = lastNameBox.Text.Trim(),
                DateOfBirth = dateOfBirth,
                Phone = phoneBox.Text.Trim(),
                Email = email,
                EmergencyContactName = emergencyContactBox.Text.Trim(),
                EmergencyContactPhone = emergencyPhoneBox.Text.Trim(),
                Allergies = allergiesBox.Text.Trim(),
                MedicalHistory = medicalHistoryBox.Text.Trim(),
                Notes = notesBox.Text.Trim(),
                ConsentGiven = consentCheckBox.Checked,
                IsActive = activeCheckBox.Checked
            };

            int patientId;
            saveButton.Enabled = false;
            try
            {
                if (patient.Id == 0 && await ReceptionData.FindPossibleDuplicatePatientAsync(patient) is string duplicate &&
                    MessageBox.Show(
                        $"A patient with the same name and birth date or phone number already exists:\n\n{duplicate}\n\nCreate a new record anyway?",
                        "Possible duplicate patient", MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2) != DialogResult.Yes)
                {
                    return;
                }

                patientId = await ReceptionData.SavePatientAsync(patient);
            }
            catch (Exception ex)
            {
                ReceptionUi.ShowDbError("The patient could not be saved.", ex);
                return;
            }
            finally
            {
                saveButton.Enabled = true;
            }

            bool created = selectedPatient == null;
            if (!patient.IsActive && !includeInactiveCheckBox.Checked)
            {
                // Keep the saved record visible without triggering a second, competing reload.
                suppressInactiveReload = true;
                includeInactiveCheckBox.Checked = true;
                suppressInactiveReload = false;
            }
            selectedPatient = null;
            await LoadPatientsAsync(patientId);

            if (created)
            {
                var number = selectedPatient?.Id == patientId ? selectedPatient.Number : string.Empty;
                MessageBox.Show(
                    number.Length > 0 ? $"Patient {number} was created." : "The patient was created.",
                    "Patient saved", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("The patient record was saved.", "Patient saved", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void ClearProfile()
        {
            profileRequest++;
            selectedPatient = null;
            isFillingGrid = true;
            patientGrid.ClearSelection();
            patientGrid.CurrentCell = null;
            isFillingGrid = false;
            ClearProfileFields();
            patientNumberBox.Text = "(assigned on save)";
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
            historyGrid.Rows.Clear();
        }

        private async Task MarkInactiveAsync()
        {
            if (selectedPatient == null)
            {
                MessageBox.Show("Select a patient first.", "No patient selected", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (!selectedPatient.IsActive)
            {
                MessageBox.Show("This patient record is already inactive.", "Mark inactive", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (MessageBox.Show($"Mark {selectedPatient.FirstName} {selectedPatient.LastName} ({selectedPatient.Number}) as inactive?", "Mark inactive", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            {
                return;
            }

            var patientId = selectedPatient.Id;
            markInactiveButton.Enabled = false;
            try
            {
                await ReceptionData.DeactivatePatientAsync(patientId);
            }
            catch (Exception ex)
            {
                ReceptionUi.ShowDbError("The patient could not be marked inactive.", ex);
                return;
            }
            finally
            {
                markInactiveButton.Enabled = true;
            }

            await LoadPatientsAsync(includeInactiveCheckBox.Checked ? patientId : null);
        }

        private static void HistoryGrid_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.ColumnIndex != 4 || e.Value?.ToString() is not string status || e.CellStyle == null)
            {
                return;
            }

            e.CellStyle.ForeColor = status switch
            {
                "Completed" => Color.FromArgb(48, 125, 62),
                "Requested" => Color.FromArgb(218, 145, 0),
                "Confirmed" or "Checked In" => Color.FromArgb(0, 130, 120),
                "In Progress" => Color.FromArgb(112, 47, 145),
                "Cancelled" or "No Show" => Color.FromArgb(190, 43, 43),
                _ => e.CellStyle.ForeColor
            };
            e.CellStyle.Font = UiFonts.Bold9;
        }
    }
}

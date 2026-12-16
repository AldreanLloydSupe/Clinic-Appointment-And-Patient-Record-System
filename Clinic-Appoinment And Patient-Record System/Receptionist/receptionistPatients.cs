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
        private ReceptionData.PatientDetails? selectedPatientValue;

        /// <summary>The patient shown in the profile; setting it also switches the button between "Mark Inactive" and "Mark Active".</summary>
        private ReceptionData.PatientDetails? selectedPatient
        {
            get => selectedPatientValue;
            set
            {
                selectedPatientValue = value;
                UpdateActiveToggleButton();
            }
        }
        private bool isFillingGrid;
        private bool suppressInactiveReload;
        private int profileRequest;
        private int? lastViewedPatientId;
        private const string DateOfBirthFormat = "MMMM d, yyyy";
        private bool dateOfBirthChosen;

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
            dateOfBirthPicker.MinDate = new DateTime(1900, 1, 1);
            dateOfBirthPicker.MaxDate = DateTime.Today;
            // The picker stays blank until a date is picked, so a birth date is never saved by accident.
            dateOfBirthPicker.ValueChanged += (_, _) => ShowDateOfBirth(true);
            dateOfBirthPicker.CloseUp += (_, _) => ShowDateOfBirth(true);
            ShowDateOfBirth(false);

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
            markInactiveButton.Click += async (_, _) => await ToggleActiveAsync();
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
                var patients = await ReceptionData.SearchPatientsAsync(searchBox.Text, includeInactiveCheckBox.Checked, newestFirst: true);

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
                SetDateOfBirth(patient.DateOfBirth);
                phoneBox.Value = patient.Phone;
                emailBox.Text = patient.Email;
                emergencyContactBox.Text = patient.EmergencyContactName;
                emergencyPhoneBox.Value = patient.EmergencyContactPhone;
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
            if (new RequiredFields()
                .Check(string.IsNullOrWhiteSpace(firstNameBox.Text), "First name", firstNameBox)
                .Check(string.IsNullOrWhiteSpace(lastNameBox.Text), "Last name", lastNameBox)
                .Check(!dateOfBirthChosen, "Date of birth", dateOfBirthPicker)
                .Check(phoneBox.IsEmpty, "Phone", phoneBox)
                .Check(string.IsNullOrWhiteSpace(emergencyContactBox.Text), "Emergency contact", emergencyContactBox)
                .Check(emergencyPhoneBox.IsEmpty, "Emergency phone", emergencyPhoneBox)
                .ShowIfMissing(this))
            {
                return;
            }

            if (dateOfBirthPicker.Value.Date >= DateTime.Today)
            {
                MessageBox.Show("The date of birth must be before today.", "Invalid date of birth", MessageBoxButtons.OK, MessageBoxIcon.Information);
                dateOfBirthPicker.Focus();
                return;
            }
            DateTime? dateOfBirth = dateOfBirthPicker.Value.Date;

            if (!phoneBox.IsValid)
            {
                MessageBox.Show(PhoneInput.InvalidMobileMessage, "Invalid phone number", MessageBoxButtons.OK, MessageBoxIcon.Information);
                phoneBox.Focus();
                return;
            }

            if (!emergencyPhoneBox.IsValid)
            {
                MessageBox.Show("Emergency phone: " + PhoneInput.InvalidMobileMessage, "Invalid phone number", MessageBoxButtons.OK, MessageBoxIcon.Information);
                emergencyPhoneBox.Focus();
                return;
            }

            var email = emailBox.Text.Trim();
            if (email.Length > 0 && (!email.Contains('@') || email.Length > 100))
            {
                MessageBox.Show("Enter a valid email address or leave it blank.", "Invalid email", MessageBoxButtons.OK, MessageBoxIcon.Information);
                emailBox.Focus();
                return;
            }

            if (firstNameBox.Text.Trim().Length > 60 || lastNameBox.Text.Trim().Length > 60 ||
                emergencyContactBox.Text.Trim().Length > 100 || allergiesBox.Text.Trim().Length > 500 ||
                medicalHistoryBox.Text.Trim().Length > 1000 || notesBox.Text.Trim().Length > 1000)
            {
                MessageBox.Show("One of the fields is too long (names 60, emergency contact 100, allergies 500, history/notes 1000 characters).", "Text too long", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var patient = new ReceptionData.PatientDetails
            {
                Id = selectedPatient?.Id ?? 0,
                FirstName = firstNameBox.Text.Trim(),
                LastName = lastNameBox.Text.Trim(),
                DateOfBirth = dateOfBirth,
                Phone = phoneBox.Value,
                Email = email,
                EmergencyContactName = emergencyContactBox.Text.Trim(),
                EmergencyContactPhone = emergencyPhoneBox.Value,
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

            var number = selectedPatient?.Id == patientId ? selectedPatient.Number : patient.Number;
            var message = created
                ? (number.Length > 0 ? $"Patient {number} was created." : "The patient was created.")
                : "The patient record was saved.";
            var icon = MessageBoxIcon.Information;
            switch (patient.PortalAccess)
            {
                case ReceptionData.PortalAccessResult.Created:
                    message += $"\n\nPatient portal: they can now log in with {patient.Email} (no password needed the first time). " +
                               "They will be asked to create their own password, then they can see their appointments.";
                    break;
                case ReceptionData.PortalAccessResult.EmailInUse:
                    message += $"\n\nNo patient-portal login was created: {patient.Email} is already used by another account. " +
                               "Use the patient's own email to give them portal access.";
                    icon = MessageBoxIcon.Warning;
                    break;
            }

            MessageBox.Show(message, "Patient saved", MessageBoxButtons.OK, icon);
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
            patientNumberBox.Text = "(assigned automatically)";
            firstNameBox.Focus();
        }

        private void ClearProfileFields()
        {
            patientNumberBox.Clear();
            firstNameBox.Clear();
            lastNameBox.Clear();
            SetDateOfBirth(null);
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

        /// <summary>Shows <paramref name="date"/> in the picker, or leaves it blank when there is no birth date.</summary>
        private void SetDateOfBirth(DateTime? date)
        {
            if (date is DateTime value)
            {
                var day = value.Date;
                dateOfBirthPicker.Value = day < dateOfBirthPicker.MinDate ? dateOfBirthPicker.MinDate
                    : day > dateOfBirthPicker.MaxDate ? dateOfBirthPicker.MaxDate : day;
                ShowDateOfBirth(true);
            }
            else
            {
                dateOfBirthPicker.Value = dateOfBirthPicker.MaxDate;
                ShowDateOfBirth(false);
            }
        }

        private void ShowDateOfBirth(bool chosen)
        {
            dateOfBirthChosen = chosen;
            // A single space renders the picker blank until the receptionist picks a date.
            dateOfBirthPicker.CustomFormat = chosen ? DateOfBirthFormat : " ";
        }

        /// <summary>
        /// Shows "Mark Inactive" (red) for an active patient and "Mark Active" (green) for an inactive one.
        /// Colours are set after Enabled because ButtonStyles restores the saved colours when a button is re-enabled.
        /// </summary>
        private void UpdateActiveToggleButton(bool busy = false)
        {
            var patient = selectedPatientValue;
            bool reactivate = patient is { IsActive: false };
            markInactiveButton.Text = reactivate ? "Mark Active" : "Mark Inactive";
            markInactiveButton.Enabled = !busy && patient != null;
            if (markInactiveButton.Enabled)
            {
                var colour = reactivate ? Color.FromArgb(48, 125, 62) : Color.FromArgb(190, 43, 43);
                markInactiveButton.ForeColor = colour;
                markInactiveButton.FlatAppearance.BorderColor = colour;
            }
        }

        private async Task ToggleActiveAsync()
        {
            if (selectedPatient == null)
            {
                MessageBox.Show("Select a patient first.", "No patient selected", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            bool activate = !selectedPatient.IsActive;
            string state = activate ? "active" : "inactive";
            if (MessageBox.Show($"Mark {selectedPatient.FirstName} {selectedPatient.LastName} ({selectedPatient.Number}) as {state}?", $"Mark {state}", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            {
                return;
            }

            var patientId = selectedPatient.Id;
            UpdateActiveToggleButton(busy: true);
            try
            {
                await ReceptionData.SetPatientActiveAsync(patientId, activate);
            }
            catch (Exception ex)
            {
                ReceptionUi.ShowDbError($"The patient could not be marked {state}.", ex);
                return;
            }
            finally
            {
                UpdateActiveToggleButton();
            }

            // A reactivated patient is always listed, so keep them selected.
            await LoadPatientsAsync(activate || includeInactiveCheckBox.Checked ? patientId : null);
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
                "Awaiting Patient" => StatusColors.AwaitingPatient,
                "Confirmed" or "Checked In" => Color.FromArgb(0, 130, 120),
                "In Progress" => Color.FromArgb(112, 47, 145),
                "Cancelled" or "No Show" => Color.FromArgb(190, 43, 43),
                _ => e.CellStyle.ForeColor
            };
            e.CellStyle.Font = UiFonts.Bold9;
        }
    }
}

using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Clinic_Appoinment_And_Patient_Record_System.Provider
{
    public partial class providerVisitnote : Form
    {
        /// <summary>Appointment to open when the page is shown (set by the queue/schedule before navigating).</summary>
        public static int? PendingAppointmentId { get; set; }

        private static readonly Color AllergyColor = Color.FromArgb(190, 43, 43);
        private static readonly Color DetailsColor = Color.FromArgb(96, 108, 122);

        private readonly IFormNavigation navigation;
        private ReceptionData.AppointmentItem? current;
        private ProviderVisitNote? currentNote;
        private bool isDirty;
        private bool suppressDirty;
        private bool suppressSelection;
        private int loadVersion;

        public providerVisitnote()
        {
            InitializeComponent();
            CloseConfirmation.AttachExit(this);
            navigation = new FormNavigationService(this);
            roleLabel.Text = ProviderUi.HeaderText();

            queueButton.Click += (_, _) => { if (ConfirmDiscard()) navigation.ReturnToRoot(); };
            scheduleButton.Click += (_, _) => { if (ConfirmDiscard()) navigation.ShowPage<providerSchedule>(); };
            noteButton.Click += (_, _) => Activate();
            logoutButton.Click += (_, _) => { if (ConfirmDiscard()) ProviderUi.LogOut(this); };

            appointmentComboBox.SelectedIndexChanged += AppointmentComboBox_SelectedIndexChanged;
            reloadButton.Click += async (_, _) => { if (ConfirmDiscard()) await LoadAppointmentsAsync(current?.Id); };
            saveNoteButton.Click += async (_, _) => await SaveAsync(complete: false);
            completeVisitButton.Click += async (_, _) => await SaveAsync(complete: true);

            foreach (var box in new[] { complaintTextBox, observationsTextBox, planTextBox })
            {
                box.TextChanged += (_, _) => MarkDirty();
            }
            foreach (var grid in new[] { diagnosesGrid, prescriptionsGrid })
            {
                grid.CellValueChanged += (_, _) => MarkDirty();
                grid.RowsRemoved += (_, _) => MarkDirty();
            }

            SetEditorEnabled(false);
            Load += async (_, _) =>
            {
                int? pending = PendingAppointmentId;
                PendingAppointmentId = null;
                await LoadAppointmentsAsync(pending);
            };
        }

        private sealed record VisitOption(ReceptionData.AppointmentItem Appointment)
        {
            public override string ToString() =>
                $"{Appointment.Start:ddd, MMM d  h:mm tt}  -  {Appointment.PatientName}  -  {Appointment.TypeName}  ({Appointment.Status})";
        }

        private async Task LoadAppointmentsAsync(int? selectId)
        {
            if (ProviderUi.RequireProviderId(this) is not int providerId)
            {
                return;
            }

            try
            {
                var appointments = await ProviderData.GetNoteableAppointmentsAsync(providerId);

                suppressSelection = true;
                appointmentComboBox.Items.Clear();
                foreach (var appointment in appointments)
                {
                    appointmentComboBox.Items.Add(new VisitOption(appointment));
                }

                var target = appointmentComboBox.Items.Cast<VisitOption>().FirstOrDefault(o => o.Appointment.Id == selectId);
                appointmentComboBox.SelectedItem = target;
                suppressSelection = false;

                if (target != null)
                {
                    await LoadVisitAsync(target.Appointment);
                }
                else
                {
                    ShowNoVisit(appointments.Count == 0
                        ? "No checked-in, in-progress or completed visits in the last 30 days."
                        : "Choose a visit from the list above.");
                }
            }
            catch (Exception ex)
            {
                suppressSelection = false;
                ProviderUi.ShowDbError(this, "Your visits could not be loaded.", ex);
            }
        }

        private async void AppointmentComboBox_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (suppressSelection || appointmentComboBox.SelectedItem is not VisitOption option || option.Appointment.Id == current?.Id)
            {
                return;
            }

            if (!ConfirmDiscard())
            {
                // Put the previous visit back without reloading it.
                suppressSelection = true;
                appointmentComboBox.SelectedItem = appointmentComboBox.Items.Cast<VisitOption>().FirstOrDefault(o => o.Appointment.Id == current?.Id);
                suppressSelection = false;
                return;
            }

            await LoadVisitAsync(option.Appointment);
        }

        private async Task LoadVisitAsync(ReceptionData.AppointmentItem appointment)
        {
            int version = ++loadVersion;
            UseWaitCursor = true;
            try
            {
                var patient = await ReceptionData.GetPatientAsync(appointment.PatientId);
                var note = await ProviderData.GetVisitNoteAsync(appointment.Id);
                if (version != loadVersion)
                {
                    return;
                }

                current = appointment;
                currentNote = note;
                _ = AuditLog.TryLogAsync(AuditLog.ViewedPatientRecord, appointment.PatientId, note?.VisitId);

                patientNameLabel.Text = $"{appointment.PatientName}   ({appointment.PatientNumber})";
                if (patient != null)
                {
                    string age = patient.DateOfBirth is DateTime dob ? $"{Age(dob)} yrs (born {dob:MMM d, yyyy})" : "DOB not recorded";
                    bool hasAllergies = !string.IsNullOrWhiteSpace(patient.Allergies);
                    patientDetailsLabel.Text = $"{age}   |   Allergies: {(hasAllergies ? patient.Allergies : "none recorded")}" +
                        (string.IsNullOrWhiteSpace(patient.MedicalHistory) ? string.Empty : $"   |   History: {patient.MedicalHistory}");
                    patientDetailsLabel.ForeColor = hasAllergies ? AllergyColor : DetailsColor;
                }
                else
                {
                    patientDetailsLabel.Text = string.Empty;
                }

                suppressDirty = true;
                complaintTextBox.Text = note?.ChiefComplaint ?? (appointment.Reason.Length > 300 ? appointment.Reason[..300] : appointment.Reason);
                observationsTextBox.Text = note?.Observations ?? string.Empty;
                planTextBox.Text = note?.TreatmentPlan ?? string.Empty;

                diagnosesGrid.Rows.Clear();
                foreach (var diagnosis in note?.Diagnoses ?? Array.Empty<ProviderDiagnosis>())
                {
                    diagnosesGrid.Rows.Add(diagnosis.Description, diagnosis.Code);
                }

                prescriptionsGrid.Rows.Clear();
                foreach (var prescription in note?.Prescriptions ?? Array.Empty<ProviderPrescription>())
                {
                    prescriptionsGrid.Rows.Add(prescription.Medication, prescription.Dosage, prescription.Frequency, prescription.Duration, prescription.Instructions);
                }
                suppressDirty = false;
                isDirty = false;

                SetEditorEnabled(true);
                UpdateStatus();
                complaintTextBox.Focus();
            }
            catch (Exception ex)
            {
                if (version == loadVersion)
                {
                    ProviderUi.ShowDbError(this, "The visit could not be loaded.", ex);
                }
            }
            finally
            {
                UseWaitCursor = false;
            }
        }

        private void ShowNoVisit(string message)
        {
            current = null;
            currentNote = null;
            suppressDirty = true;
            complaintTextBox.Clear();
            observationsTextBox.Clear();
            planTextBox.Clear();
            diagnosesGrid.Rows.Clear();
            prescriptionsGrid.Rows.Clear();
            suppressDirty = false;
            isDirty = false;
            patientNameLabel.Text = "No visit selected";
            patientDetailsLabel.Text = message;
            patientDetailsLabel.ForeColor = DetailsColor;
            noteStatusLabel.Text = string.Empty;
            SetEditorEnabled(false);
        }

        private void UpdateStatus()
        {
            if (current is null)
            {
                noteStatusLabel.Text = string.Empty;
                return;
            }

            bool completed = currentNote?.IsComplete == true || current.Status == "Completed";
            completeVisitButton.Enabled = !completed;
            saveNoteButton.Text = completed ? "Save changes" : "Save draft";

            string state = completed
                ? $"Visit completed{(currentNote?.CompletedAt is DateTime at ? $" on {at:MMM d, yyyy h:mm tt}" : string.Empty)}."
                : currentNote is null ? "New note - not saved yet." : "Draft saved.";
            noteStatusLabel.Text = isDirty ? $"{state}  Unsaved changes." : state;
        }

        private void MarkDirty()
        {
            if (suppressDirty || current is null)
            {
                return;
            }

            isDirty = true;
            UpdateStatus();
        }

        private bool ConfirmDiscard()
        {
            if (!isDirty)
            {
                return true;
            }

            return MessageBox.Show(this, "You have unsaved changes in this visit note. Discard them?", "Unsaved changes",
                MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2) == DialogResult.Yes;
        }

        private async Task SaveAsync(bool complete)
        {
            if (current is not { } appointment)
            {
                return;
            }

            diagnosesGrid.EndEdit();
            prescriptionsGrid.EndEdit();

            string complaint = complaintTextBox.Text.Trim();
            if (complaint.Length == 0)
            {
                MessageBox.Show(this, "Enter the chief complaint.", "Visit note", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                complaintTextBox.Focus();
                return;
            }

            var diagnoses = ReadDiagnoses(out string? diagnosisError);
            var prescriptions = ReadPrescriptions(out string? prescriptionError);
            string? validationError = diagnosisError ?? prescriptionError;
            if (validationError != null)
            {
                MessageBox.Show(this, validationError, "Visit note", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (complete)
            {
                string warning = diagnoses.Count == 0 ? "\n\nNo diagnosis has been entered." : string.Empty;
                if (MessageBox.Show(this,
                        $"Complete the visit for {appointment.PatientName}? The appointment will be marked Completed.{warning}",
                        "Complete visit", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                {
                    return;
                }
            }

            var note = new ProviderVisitNote(currentNote?.VisitId, appointment.Id, complaint,
                observationsTextBox.Text, planTextBox.Text, complete, null, diagnoses, prescriptions);

            SetBusy(true);
            try
            {
                int visitId = await ProviderData.SaveVisitNoteAsync(appointment, note, complete);
                await AuditLog.TryLogAsync(complete ? "Completed visit" : "Saved visit note", appointment.PatientId, visitId);
                isDirty = false;

                // Reload so the status (In Progress / Completed) and timestamps are current.
                await LoadAppointmentsAsync(appointment.Id);
                noteStatusLabel.Text = complete ? "Visit completed and saved." : $"Draft saved at {DateTime.Now:h:mm tt}.";
            }
            catch (Exception ex)
            {
                ProviderUi.ShowDbError(this, "The visit note could not be saved.", ex);
            }
            finally
            {
                SetBusy(false);
            }
        }

        private List<ProviderDiagnosis> ReadDiagnoses(out string? error)
        {
            error = null;
            var list = new List<ProviderDiagnosis>();
            foreach (DataGridViewRow row in diagnosesGrid.Rows)
            {
                if (row.IsNewRow) continue;
                string description = Cell(row, 0);
                string code = Cell(row, 1);
                if (description.Length == 0 && code.Length == 0) continue;
                if (description.Length == 0)
                {
                    error = $"Enter a description for diagnosis code '{code}'.";
                    return list;
                }
                list.Add(new ProviderDiagnosis(description, code));
            }
            return list;
        }

        private List<ProviderPrescription> ReadPrescriptions(out string? error)
        {
            error = null;
            var list = new List<ProviderPrescription>();
            foreach (DataGridViewRow row in prescriptionsGrid.Rows)
            {
                if (row.IsNewRow) continue;
                var values = Enumerable.Range(0, 5).Select(i => Cell(row, i)).ToArray();
                if (values.All(v => v.Length == 0)) continue;
                if (values[0].Length == 0)
                {
                    error = "Every prescription needs a medication name.";
                    return list;
                }
                list.Add(new ProviderPrescription(values[0], values[1], values[2], values[3], values[4]));
            }
            return list;
        }

        private static string Cell(DataGridViewRow row, int index) => Convert.ToString(row.Cells[index].Value)?.Trim() ?? string.Empty;

        private static int Age(DateTime dob)
        {
            var today = DateTime.Today;
            int age = today.Year - dob.Year;
            return dob.Date > today.AddYears(-age) ? age - 1 : age;
        }

        private void SetEditorEnabled(bool enabled)
        {
            complaintTextBox.Enabled = enabled;
            observationsTextBox.Enabled = enabled;
            planTextBox.Enabled = enabled;
            diagnosesGrid.Enabled = enabled;
            prescriptionsGrid.Enabled = enabled;
            saveNoteButton.Enabled = enabled;
            completeVisitButton.Enabled = enabled;
        }

        private void SetBusy(bool busy)
        {
            UseWaitCursor = busy;
            saveNoteButton.Enabled = !busy && current != null;
            completeVisitButton.Enabled = !busy && current != null && currentNote?.IsComplete != true && current.Status != "Completed";
            reloadButton.Enabled = !busy;
            appointmentComboBox.Enabled = !busy;
        }
    }
}

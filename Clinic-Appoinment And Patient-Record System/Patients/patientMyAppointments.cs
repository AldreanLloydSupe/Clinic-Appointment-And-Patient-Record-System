using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Clinic_Appoinment_And_Patient_Record_System.Patients
{
    public partial class patientMyAppointments : Form
    {
        private readonly IFormNavigation navigation;
        private List<ReceptionData.AppointmentItem> appointments = new();
        private bool isBusy;

        // Information only: the clinic's note on the selected appointment (e.g. why it was moved). Patients never
        // have to confirm or accept anything; appointments the front desk books or moves are confirmed by the clinic.
        private readonly Panel notePanel = new()
        {
            Dock = DockStyle.Bottom,
            Height = 64,
            BackColor = System.Drawing.Color.FromArgb(232, 241, 252),
            Padding = new Padding(12, 8, 12, 8),
            Visible = false
        };
        private readonly Label noteLabel = new()
        {
            Dock = DockStyle.Fill,
            ForeColor = System.Drawing.Color.FromArgb(28, 52, 84),
            Font = new System.Drawing.Font("Segoe UI", 9.5F)
        };

        public patientMyAppointments()
        {
            InitializeComponent();
            CloseConfirmation.AttachExit(this);
            navigation = new FormNavigationService(this);
            welcomeLabel.Text = UserSession.WelcomeDisplay("Patient");
            PatientUi.AddMyRecordsButton(sidebarPanel, myProfileButton, () => navigation.ShowPage<patientMyRecords>());

            dashboardButton.Click += (_, _) => navigation.ReturnToRoot();
            bookAppointmentButton.Click += (_, _) => navigation.ShowPage<patientBookAppointment>();
            myAppointmentsButton.Click += async (_, _) => await LoadAppointmentsAsync(SelectedAppointment?.Id);
            myProfileButton.Click += (_, _) => navigation.ShowPage<patientProfile>();
            logoutButton.Click += (_, _) => PatientUi.LogOut(this);

            statusFilterComboBox.SelectedIndex = 0;
            statusFilterComboBox.SelectedIndexChanged += (_, _) => FillGrid(SelectedAppointment?.Id);
            refreshButton.Click += async (_, _) => await LoadAppointmentsAsync(SelectedAppointment?.Id);
            appointmentsGrid.SelectionChanged += (_, _) => UpdateActions();
            appointmentsGrid.CellFormatting += (_, e) => PatientUi.FormatStatusCell(appointmentsGrid, e, statusColumn);
            cancelAppointmentButton.Click += CancelAppointmentButton_Click;
            rescheduleButton.Click += RescheduleButton_Click;

            notePanel.Controls.Add(noteLabel);
            appointmentsCard.Controls.Add(notePanel);
            // Dock just above the actions panel (docking runs from the back of the z-order to the front).
            appointmentsCard.Controls.SetChildIndex(notePanel, appointmentsCard.Controls.GetChildIndex(actionsPanel));

            Load += async (_, _) => await LoadAppointmentsAsync(null);
        }

        private ReceptionData.AppointmentItem? SelectedAppointment =>
            appointmentsGrid.CurrentRow?.Tag as ReceptionData.AppointmentItem;

        private async Task LoadAppointmentsAsync(int? selectId)
        {
            if (PatientSession.Current is not { } patient)
            {
                return;
            }

            SetBusy(true);
            try
            {
                appointments = await PatientPortalData.GetAppointmentsAsync(patient.PatientId);
                FillGrid(selectId);
            }
            catch (Exception ex)
            {
                PatientUi.ShowDbError(this, "Your appointments could not be loaded.", ex);
            }
            finally
            {
                SetBusy(false);
            }
        }

        private void FillGrid(int? selectId)
        {
            string filter = statusFilterComboBox.SelectedItem as string ?? "All appointments";
            IEnumerable<ReceptionData.AppointmentItem> rows = filter switch
            {
                "All appointments" => appointments.OrderByDescending(a => a.Start),
                "Upcoming" => appointments.Where(PatientPortalData.IsUpcoming).OrderBy(a => a.Start),
                _ => appointments.Where(a => a.Status == filter).OrderByDescending(a => a.Start)
            };

            appointmentsGrid.Rows.Clear();
            foreach (var appointment in rows)
            {
                int index = appointmentsGrid.Rows.Add(
                    appointment.Start.ToString("ddd, MMM d, yyyy", CultureInfo.CurrentCulture),
                    appointment.Start.ToString("h:mm tt", CultureInfo.CurrentCulture),
                    appointment.ProviderName,
                    appointment.TypeName,
                    appointment.Status == "Cancelled" && appointment.CancellationReason.Length > 0
                        ? $"{appointment.Reason} (cancelled: {appointment.CancellationReason})".Trim()
                        : appointment.Reason,
                    PatientPortalData.PatientStatusText(appointment.Status));
                appointmentsGrid.Rows[index].Tag = appointment;
            }

            var target = appointmentsGrid.Rows.Cast<DataGridViewRow>()
                .FirstOrDefault(r => selectId != null && (r.Tag as ReceptionData.AppointmentItem)?.Id == selectId);
            if (target != null)
            {
                appointmentsGrid.CurrentCell = target.Cells[0];
            }
            else
            {
                appointmentsGrid.ClearSelection();
                appointmentsGrid.CurrentCell = null;
            }

            appointmentsTitleLabel.Text = $"Appointment history ({appointmentsGrid.Rows.Count})";
            UpdateActions();
        }

        private void UpdateActions()
        {
            var selected = appointmentsGrid.SelectedRows.Count > 0 ? SelectedAppointment : null;
            bool changeable = selected != null && PatientPortalData.IsChangeable(selected);
            cancelAppointmentButton.Enabled = !isBusy && changeable;
            rescheduleButton.Enabled = !isBusy && changeable;
            cancelReasonTextBox.Enabled = !isBusy && changeable;

            bool hasNote = selected is { ClinicMessage.Length: > 0 } && selected.Status is not ("Cancelled" or "Completed" or "No Show");
            notePanel.Visible = hasNote;
            if (hasNote)
            {
                noteLabel.Text = $"Note from the clinic about your {selected!.Start:dddd, MMMM d 'at' h:mm tt} appointment:\n\"{selected.ClinicMessage}\"";
            }

            int cutoff = ClinicSettings.CancellationCutoffHours;
            policyLabel.Text = selected is null
                ? "Select an appointment to cancel or reschedule it."
                : changeable
                    ? $"Online changes are allowed up to {cutoff} hour(s) before the appointment. Rescheduled requests must be confirmed again."
                    : $"This appointment is {selected.Status.ToLowerInvariant()} and cannot be changed online.";
        }

        private async void CancelAppointmentButton_Click(object? sender, EventArgs e)
        {
            if (SelectedAppointment is not { } appointment || PatientUi.RequirePatient(this) is not { } patient)
            {
                return;
            }

            if (MessageBox.Show(
                    this,
                    $"Cancel your {appointment.TypeName} with {appointment.ProviderName} on {appointment.Start:dddd, MMMM d} at {appointment.Start:h:mm tt}?",
                    "Cancel appointment",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning,
                    MessageBoxDefaultButton.Button2) != DialogResult.Yes)
            {
                return;
            }

            SetBusy(true);
            try
            {
                await PatientPortalData.CancelAsync(patient.PatientId, appointment.Id, cancelReasonTextBox.Text.Trim());
                cancelReasonTextBox.Clear();
                MessageBox.Show(this, "Your appointment was cancelled.", "Appointment cancelled", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (InvalidOperationException ex)
            {
                MessageBox.Show(this, ex.Message, "Cannot cancel", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                PatientUi.ShowDbError(this, "The appointment could not be cancelled.", ex);
            }
            finally
            {
                SetBusy(false);
            }

            await LoadAppointmentsAsync(appointment.Id);
        }

        private async void RescheduleButton_Click(object? sender, EventArgs e)
        {
            if (SelectedAppointment is not { } appointment || PatientUi.RequirePatient(this) is not { } patient)
            {
                return;
            }

            using var dialog = new PatientUi.RescheduleDialog(appointment);
            if (dialog.ShowDialog(this) != DialogResult.OK || dialog.SelectedStart is not DateTime newStart)
            {
                return;
            }

            SetBusy(true);
            try
            {
                await PatientPortalData.RescheduleAsync(patient.PatientId, appointment.Id, newStart);
                MessageBox.Show(
                    this,
                    $"Your appointment was moved to {newStart:dddd, MMMM d} at {newStart:h:mm tt}. The clinic will confirm the new time.",
                    "Appointment rescheduled",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (InvalidOperationException ex)
            {
                MessageBox.Show(this, ex.Message, "Cannot reschedule", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                PatientUi.ShowDbError(this, "The appointment could not be rescheduled.", ex);
            }
            finally
            {
                SetBusy(false);
            }

            await LoadAppointmentsAsync(appointment.Id);
        }

        private void SetBusy(bool busy)
        {
            isBusy = busy;
            UseWaitCursor = busy;
            refreshButton.Enabled = !busy;
            UpdateActions();
        }
    }
}

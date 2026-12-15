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

        // Shown above the action buttons when the clinic proposed a new time for the selected appointment.
        private readonly Panel proposalPanel = new()
        {
            Dock = DockStyle.Bottom,
            Height = 86,
            BackColor = System.Drawing.Color.FromArgb(232, 241, 252),
            Padding = new Padding(12, 8, 12, 8),
            Visible = false
        };
        private readonly Label proposalLabel = new()
        {
            Dock = DockStyle.Fill,
            ForeColor = System.Drawing.Color.FromArgb(28, 52, 84),
            Font = new System.Drawing.Font("Segoe UI", 9.5F)
        };
        private readonly Button acceptButton = new()
        {
            Text = "Accept new time",
            Dock = DockStyle.Right,
            Width = 150,
            FlatStyle = FlatStyle.Flat,
            BackColor = StatusColors.AwaitingPatient,
            ForeColor = System.Drawing.Color.White,
            Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold),
            Cursor = Cursors.Hand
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

            acceptButton.FlatAppearance.BorderSize = 0;
            acceptButton.Click += AcceptButton_Click;
            proposalPanel.Controls.Add(proposalLabel);
            proposalPanel.Controls.Add(acceptButton);
            appointmentsCard.Controls.Add(proposalPanel);
            // Dock just above the actions panel (docking runs from the back of the z-order to the front).
            appointmentsCard.Controls.SetChildIndex(proposalPanel, appointmentsCard.Controls.GetChildIndex(actionsPanel));
            if (!statusFilterComboBox.Items.Contains("Awaiting Patient"))
            {
                statusFilterComboBox.Items.Insert(statusFilterComboBox.Items.IndexOf("Requested") + 1, "Awaiting Patient");
            }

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
                // Open on a new time the clinic proposed, so the patient sees it straight away.
                selectId ??= appointments.Where(PatientPortalData.IsAwaitingPatient).OrderBy(a => a.Start).FirstOrDefault()?.Id;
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
                    appointment.Status);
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

            bool proposal = selected != null && PatientPortalData.IsAwaitingPatient(selected);
            proposalPanel.Visible = proposal;
            acceptButton.Enabled = !isBusy && proposal;
            if (proposal)
            {
                proposalLabel.Text =
                    $"The clinic proposed a new time: {selected!.Start:dddd, MMMM d, yyyy 'at' h:mm tt} with {selected.ProviderName}." +
                    (selected.ClinicMessage.Length > 0 ? $"\nMessage from the clinic: \"{selected.ClinicMessage}\"" : string.Empty) +
                    "\nAccept it, choose another time with Reschedule, or cancel.";
            }

            int cutoff = ClinicSettings.CancellationCutoffHours;
            policyLabel.Text = selected is null
                ? "Select an appointment to cancel or reschedule it."
                : changeable
                    ? $"Online changes are allowed up to {cutoff} hour(s) before the appointment. Rescheduled requests must be confirmed again."
                    : $"This appointment is {selected.Status.ToLowerInvariant()} and cannot be changed online.";
        }

        private async void AcceptButton_Click(object? sender, EventArgs e)
        {
            if (SelectedAppointment is not { } appointment || PatientUi.RequirePatient(this) is not { } patient)
            {
                return;
            }

            if (MessageBox.Show(
                    this,
                    $"Accept the new time {appointment.Start:dddd, MMMM d} at {appointment.Start:h:mm tt} with {appointment.ProviderName}?",
                    "Accept new time",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question) != DialogResult.Yes)
            {
                return;
            }

            SetBusy(true);
            try
            {
                await PatientPortalData.AcceptProposedTimeAsync(patient.PatientId, appointment.Id);
                await AuditLog.TryLogAsync("Accepted proposed time", patient.PatientId);
                MessageBox.Show(this, "Thank you. The clinic will now confirm your appointment.", "New time accepted", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (InvalidOperationException ex)
            {
                MessageBox.Show(this, ex.Message, "Cannot accept", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                PatientUi.ShowDbError(this, "The new time could not be accepted.", ex);
            }
            finally
            {
                SetBusy(false);
            }

            await LoadAppointmentsAsync(appointment.Id);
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

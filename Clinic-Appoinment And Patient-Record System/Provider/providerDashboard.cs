using System;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using Clinic_Appoinment_And_Patient_Record_System.Patients;

namespace Clinic_Appoinment_And_Patient_Record_System.Provider
{
    public partial class providerDashboard : Form
    {
        private readonly IFormNavigation navigation;
        private readonly System.Windows.Forms.Timer refreshTimer = new() { Interval = 60_000 };
        private bool isLoading;

        public providerDashboard()
        {
            InitializeComponent();
            CloseConfirmation.AttachExit(this);
            navigation = new FormNavigationService(this);
            roleLabel.Text = ProviderUi.HeaderText();

            queueButton.Click += async (_, _) => await LoadQueueAsync(SelectedAppointment?.Id);
            scheduleButton.Click += (_, _) => navigation.ShowPage<providerSchedule>();
            noteButton.Click += (_, _) => OpenVisitNote(null);
            logoutButton.Click += (_, _) => ProviderUi.LogOut(this);

            startVisitButton.Click += StartVisitButton_Click;
            openNoteButton.Click += (_, _) => OpenVisitNote(SelectedAppointment);
            refreshButton.Click += async (_, _) => await LoadQueueAsync(SelectedAppointment?.Id);
            appointmentsGrid.SelectionChanged += (_, _) => UpdateActions();
            appointmentsGrid.CellDoubleClick += (_, e) => { if (e.RowIndex >= 0) OpenVisitNote(SelectedAppointment); };
            appointmentsGrid.CellFormatting += (_, e) => PatientUi.FormatStatusCell(appointmentsGrid, e, statusColumn);

            // Keep the waiting room current while the dashboard is open.
            refreshTimer.Tick += async (_, _) => { if (Visible) await LoadQueueAsync(SelectedAppointment?.Id); };
            FormClosed += (_, _) => refreshTimer.Dispose();

            VisibleChanged += async (_, _) =>
            {
                if (Visible)
                {
                    refreshTimer.Start();
                    await LoadQueueAsync(SelectedAppointment?.Id);
                }
                else
                {
                    refreshTimer.Stop();
                }
            };
        }

        private ReceptionData.AppointmentItem? SelectedAppointment =>
            appointmentsGrid.CurrentRow?.Tag as ReceptionData.AppointmentItem;

        private async Task LoadQueueAsync(int? selectId)
        {
            if (isLoading || ProviderData.CurrentProviderId is not int providerId)
            {
                if (ProviderData.CurrentProviderId is null)
                {
                    statusLabel.Text = "No provider profile is linked to this account.";
                }
                return;
            }

            isLoading = true;
            UseWaitCursor = true;
            try
            {
                var today = DateTime.Today;
                var appointments = (await ProviderData.GetVisibleAppointmentsAsync(providerId, today, today.AddDays(1)))
                    .Where(a => a.Status is not "Cancelled")
                    .OrderBy(a => a.Start)
                    .ToList();

                todayCountLabel.Text = appointments.Count(a => a.Status is not "No Show").ToString(CultureInfo.CurrentCulture);
                waitingCountLabel.Text = appointments.Count(a => a.Status == "Checked In").ToString(CultureInfo.CurrentCulture);
                inProgressCountLabel.Text = appointments.Count(a => a.Status == "In Progress").ToString(CultureInfo.CurrentCulture);
                completedCountLabel.Text = appointments.Count(a => a.Status == "Completed").ToString(CultureInfo.CurrentCulture);

                appointmentsGrid.Rows.Clear();
                foreach (var appointment in appointments)
                {
                    int index = appointmentsGrid.Rows.Add(
                        appointment.Start.ToString("h:mm tt", CultureInfo.CurrentCulture),
                        appointment.PatientName,
                        appointment.TypeName,
                        appointment.Reason,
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

                waitingGrid.Rows.Clear();
                foreach (var waiting in appointments.Where(a => a.Status == "Checked In").OrderBy(a => a.ArrivalTime ?? a.Start))
                {
                    var arrived = waiting.ArrivalTime;
                    waitingGrid.Rows.Add(
                        waiting.PatientName,
                        arrived?.ToString("h:mm tt", CultureInfo.CurrentCulture) ?? "-",
                        arrived is DateTime time ? $"{Math.Max(0, (int)(DateTime.Now - time).TotalMinutes)} min" : "-");
                }
                waitingGrid.ClearSelection();

                appointmentsTitleLabel.Text = $"My appointments today - {today:dddd, MMMM d}";
                UpdateActions();
            }
            catch (Exception ex)
            {
                statusLabel.Text = "Today's queue could not be loaded.";
                refreshTimer.Stop();
                ProviderUi.ShowDbError(this, "Today's queue could not be loaded.", ex);
            }
            finally
            {
                UseWaitCursor = false;
                isLoading = false;
            }
        }

        private void UpdateActions()
        {
            var selected = appointmentsGrid.SelectedRows.Count > 0 ? SelectedAppointment : null;
            // One button: Start visit for waiting patients, Finish visit while the consultation is in progress.
            bool inProgress = selected?.Status == "In Progress";
            startVisitButton.Text = inProgress ? "Finish visit" : "Start visit";
            startVisitButton.Enabled = inProgress || selected?.Status is "Checked In" or "Confirmed";
            openNoteButton.Enabled = selected?.Status is "Checked In" or "In Progress" or "Completed";

            statusLabel.Text = selected switch
            {
                null => "Select a checked-in patient and press Start visit.",
                { Status: "Checked In" } => $"{selected.PatientName} is waiting. Press Start visit to begin the consultation.",
                { Status: "Confirmed" } => $"{selected.PatientName} has not checked in yet.",
                { Status: "In Progress" } => $"Consultation with {selected.PatientName} is in progress. Press Finish visit when you are done.",
                { Status: "Completed" } => "This visit is completed. You can still open the visit note.",
                _ => $"This appointment is {selected.Status.ToLowerInvariant()}."
            };
        }

        private async void StartVisitButton_Click(object? sender, EventArgs e)
        {
            if (SelectedAppointment is not { } appointment)
            {
                return;
            }

            if (appointment.Status == "In Progress")
            {
                await FinishVisitAsync(appointment);
                return;
            }

            await StartVisitAsync(appointment);
        }

        private async Task StartVisitAsync(ReceptionData.AppointmentItem appointment)
        {
            if (appointment.Status == "Confirmed" &&
                MessageBox.Show(this, $"{appointment.PatientName} has not checked in at reception. Start the visit anyway?", "Start visit",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) != DialogResult.Yes)
            {
                return;
            }

            // Prevent a second click from starting the same visit twice while the first save is running.
            startVisitButton.Enabled = false;
            try
            {
                await ProviderData.StartVisitAsync(appointment);
                await LoadQueueAsync(appointment.Id);
                OpenVisitNote(appointment);
            }
            catch (InvalidOperationException ex)
            {
                MessageBox.Show(this, ex.Message, "Start visit", MessageBoxButtons.OK, MessageBoxIcon.Information);
                await LoadQueueAsync(appointment.Id);
            }
            catch (Exception ex)
            {
                ProviderUi.ShowDbError(this, "The visit could not be started.", ex);
            }
            finally
            {
                UpdateActions();
            }
        }

        /// <summary>
        /// Marks the consultation as done. The visit is billed at its appointment type's fee in the same step,
        /// so reception sees it on the Billing page as Unpaid. Then offers to start the next waiting patient.
        /// </summary>
        private async Task FinishVisitAsync(ReceptionData.AppointmentItem appointment)
        {
            startVisitButton.Enabled = false;
            try
            {
                var note = await ProviderData.GetVisitNoteAsync(appointment.Id);
                if (note is null || string.IsNullOrWhiteSpace(note.ChiefComplaint))
                {
                    if (MessageBox.Show(this,
                            $"No visit note was saved for {appointment.PatientName}.\n\nWrite one now before finishing the visit?",
                            "Visit note needed", MessageBoxButtons.YesNo, MessageBoxIcon.Information) == DialogResult.Yes)
                    {
                        OpenVisitNote(appointment);
                    }
                    return;
                }

                if (MessageBox.Show(this,
                        $"Finish the visit for {appointment.PatientName}?\n\nThe appointment will be marked Completed and a bill for \"{appointment.TypeName}\" will be sent to reception for payment.",
                        "Finish visit", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                {
                    return;
                }

                await ProviderData.FinishVisitAsync(appointment.Id);
                await AuditLog.TryLogAsync("Completed visit", appointment.PatientId, note.VisitId);
                await LoadQueueAsync(appointment.Id);
            }
            catch (InvalidOperationException ex)
            {
                MessageBox.Show(this, ex.Message, "Finish visit", MessageBoxButtons.OK, MessageBoxIcon.Information);
                await LoadQueueAsync(appointment.Id);
                return;
            }
            catch (Exception ex)
            {
                ProviderUi.ShowDbError(this, "The visit could not be finished.", ex);
                return;
            }
            finally
            {
                UpdateActions();
            }

            // Offer the next patient from the waiting room (longest waiting first).
            var next = appointmentsGrid.Rows.Cast<DataGridViewRow>()
                .Select(r => r.Tag as ReceptionData.AppointmentItem)
                .Where(a => a?.Status == "Checked In")
                .OrderBy(a => a!.ArrivalTime ?? a.Start)
                .FirstOrDefault();

            if (next is null)
            {
                MessageBox.Show(this, $"{appointment.PatientName}'s visit is completed.\n\nNo one else is waiting.", "Visit completed", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string waited = next.ArrivalTime is DateTime arrived ? $" (waiting {Math.Max(0, (int)(DateTime.Now - arrived).TotalMinutes)} min)" : string.Empty;
            if (MessageBox.Show(this,
                    $"{appointment.PatientName}'s visit is completed.\n\nNext in the waiting room:\n{next.PatientName}{waited}\n\nStart this visit now?",
                    "Visit completed", MessageBoxButtons.YesNo, MessageBoxIcon.Information) == DialogResult.Yes)
            {
                await LoadQueueAsync(next.Id);
                await StartVisitAsync(next);
            }
        }

        private void OpenVisitNote(ReceptionData.AppointmentItem? appointment)
        {
            providerVisitnote.PendingAppointmentId = appointment?.Id;
            navigation.ShowPage<providerVisitnote>();
        }
    }
}

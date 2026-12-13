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
                var appointments = (await ProviderData.GetAppointmentsAsync(providerId, today, today.AddDays(1)))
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
            startVisitButton.Enabled = selected?.Status is "Checked In" or "Confirmed";
            openNoteButton.Enabled = selected?.Status is "Checked In" or "In Progress" or "Completed";

            statusLabel.Text = selected switch
            {
                null => "Select a checked-in patient and press Start visit.",
                { Status: "Checked In" } => $"{selected.PatientName} is waiting. Press Start visit to begin the consultation.",
                { Status: "Confirmed" } => $"{selected.PatientName} has not checked in yet.",
                { Status: "In Progress" } => $"Consultation with {selected.PatientName} is in progress. Open the visit note to document it.",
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

        private void OpenVisitNote(ReceptionData.AppointmentItem? appointment)
        {
            providerVisitnote.PendingAppointmentId = appointment?.Id;
            navigation.ShowPage<providerVisitnote>();
        }
    }
}

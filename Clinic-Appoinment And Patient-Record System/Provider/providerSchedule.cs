using System;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using Clinic_Appoinment_And_Patient_Record_System.Patients;

namespace Clinic_Appoinment_And_Patient_Record_System.Provider
{
    public partial class providerSchedule : Form
    {
        private static readonly Color BlockedBack = Color.FromArgb(236, 238, 242);

        private readonly IFormNavigation navigation;
        private int loadVersion;

        public providerSchedule()
        {
            InitializeComponent();
            CloseConfirmation.AttachExit(this);
            navigation = new FormNavigationService(this);
            roleLabel.Text = ProviderUi.HeaderText();

            queueButton.Click += (_, _) => navigation.ReturnToRoot();
            scheduleButton.Click += async (_, _) => await LoadScheduleAsync();
            noteButton.Click += (_, _) => OpenVisitNote(null);
            logoutButton.Click += (_, _) => ProviderUi.LogOut(this);

            foreach (DataGridViewColumn column in scheduleGrid.Columns)
            {
                column.SortMode = DataGridViewColumnSortMode.NotSortable; // rows are already in time order
            }

            scheduleDatePicker.Value = DateTime.Today;
            scheduleDatePicker.ValueChanged += async (_, _) => await LoadScheduleAsync();
            previousDayButton.Click += (_, _) => scheduleDatePicker.Value = scheduleDatePicker.Value.Date.AddDays(-1);
            nextDayButton.Click += (_, _) => scheduleDatePicker.Value = scheduleDatePicker.Value.Date.AddDays(1);
            todayButton.Click += (_, _) => scheduleDatePicker.Value = DateTime.Today;
            openNoteButton.Click += (_, _) => OpenVisitNote(SelectedAppointment);
            scheduleGrid.SelectionChanged += (_, _) => UpdateActions();
            scheduleGrid.CellDoubleClick += (_, e) => { if (e.RowIndex >= 0 && SelectedAppointment != null) OpenVisitNote(SelectedAppointment); };
            scheduleGrid.CellFormatting += (_, e) => PatientUi.FormatStatusCell(scheduleGrid, e, statusColumn);

            Load += async (_, _) => await LoadScheduleAsync();
        }

        private ReceptionData.AppointmentItem? SelectedAppointment =>
            scheduleGrid.SelectedRows.Count > 0 ? scheduleGrid.CurrentRow?.Tag as ReceptionData.AppointmentItem : null;

        private async Task LoadScheduleAsync()
        {
            if (ProviderUi.RequireProviderId(this) is not int providerId)
            {
                return;
            }

            int version = ++loadVersion;
            DateTime day = scheduleDatePicker.Value.Date;
            UseWaitCursor = true;
            try
            {
                var hours = await ProviderData.GetWorkingHoursTextAsync(providerId, day);
                var blocks = await ProviderData.GetTimeBlocksForDayAsync(providerId, day);
                var appointments = (await ProviderData.GetAppointmentsAsync(providerId, day, day.AddDays(1)))
                    .OrderBy(a => a.Start)
                    .ToList();
                if (version != loadVersion)
                {
                    return;
                }

                string blocksText = blocks.Count == 0
                    ? "No blocked time."
                    : "Blocked: " + string.Join("; ", blocks.Select(b =>
                        $"{b.Start:h:mm tt} - {b.End:h:mm tt}{(string.IsNullOrWhiteSpace(b.Reason) ? "" : $" ({b.Reason})")}"));
                hoursLabel.Text = $"Working hours on {day:dddd}: {hours}\n{blocksText}";

                // Blocked periods and appointments in one list, ordered by start time.
                var entries = blocks
                    .Select(b => (Start: b.Start ?? day, Values: new object[]
                    {
                        b.Start?.ToString("h:mm tt", CultureInfo.CurrentCulture) ?? "-",
                        b.End?.ToString("h:mm tt", CultureInfo.CurrentCulture) ?? "-",
                        "(blocked)", string.Empty, b.Reason, "Blocked"
                    }, Appointment: (ReceptionData.AppointmentItem?)null))
                    .Concat(appointments.Select(a => (Start: a.Start, Values: new object[]
                    {
                        a.Start.ToString("h:mm tt", CultureInfo.CurrentCulture),
                        a.End.ToString("h:mm tt", CultureInfo.CurrentCulture),
                        a.PatientName, a.TypeName, a.Reason, a.Status
                    }, Appointment: (ReceptionData.AppointmentItem?)a)))
                    .OrderBy(e => e.Start);

                scheduleGrid.Rows.Clear();
                foreach (var entry in entries)
                {
                    int index = scheduleGrid.Rows.Add(entry.Values);
                    var row = scheduleGrid.Rows[index];
                    row.Tag = entry.Appointment;
                    if (entry.Appointment is null)
                    {
                        row.DefaultCellStyle.BackColor = BlockedBack;
                    }
                }
                scheduleGrid.ClearSelection();

                int active = appointments.Count(a => a.Status is not ("Cancelled" or "No Show"));
                statusLabel.Text = appointments.Count == 0
                    ? $"No appointments on {day:dddd, MMMM d}."
                    : $"{active} appointment(s) on {day:dddd, MMMM d}. Double-click an appointment to open its visit note.";
                UpdateActions();
            }
            catch (Exception ex)
            {
                if (version == loadVersion)
                {
                    statusLabel.Text = "The schedule could not be loaded.";
                    ProviderUi.ShowDbError(this, "The schedule could not be loaded.", ex);
                }
            }
            finally
            {
                UseWaitCursor = false;
            }
        }

        private void UpdateActions()
        {
            openNoteButton.Enabled = SelectedAppointment?.Status is "Checked In" or "In Progress" or "Completed";
        }

        private void OpenVisitNote(ReceptionData.AppointmentItem? appointment)
        {
            if (appointment != null && appointment.Status is not ("Checked In" or "In Progress" or "Completed"))
            {
                MessageBox.Show(this, "Visit notes can be written once the patient has checked in.", "Visit note", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            providerVisitnote.PendingAppointmentId = appointment?.Id;
            navigation.ShowPage<providerVisitnote>();
        }
    }
}

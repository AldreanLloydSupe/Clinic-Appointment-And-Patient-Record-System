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
        private List<AdminAvailabilityRow> weeklyHours = new();

        // "My weekly hours" bar (built in code, placed under the date navigation).
        private readonly FlowLayoutPanel myHoursPanel = new() { Dock = DockStyle.Top, Height = 46, WrapContents = false };
        private readonly Label weeklyHoursLabel = new()
        {
            AutoSize = false,
            Size = new Size(330, 38),
            TextAlign = ContentAlignment.MiddleLeft,
            Font = new Font("Segoe UI", 9F, FontStyle.Bold),
            ForeColor = Color.FromArgb(0, 55, 105),
            Margin = new Padding(0, 4, 8, 0),
            AutoEllipsis = true
        };
        private readonly Button editHoursButton = CreateBarButton("Edit weekly hours", 150, primary: true);
        private readonly Button blockTimeButton = CreateBarButton("Block time off", 130, primary: false);
        private readonly Button removeBlockButton = CreateBarButton("Remove block", 120, primary: false);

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

            BuildMyHoursBar();

            Load += async (_, _) => await LoadScheduleAsync();
        }

        private static Button CreateBarButton(string text, int width, bool primary)
        {
            var button = new Button
            {
                Text = text,
                Size = new Size(width, 34),
                Margin = new Padding(0, 4, 8, 0),
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                BackColor = primary ? Color.FromArgb(35, 83, 125) : Color.White,
                ForeColor = primary ? Color.White : Color.FromArgb(0, 55, 105),
                UseVisualStyleBackColor = false
            };
            button.FlatAppearance.BorderColor = Color.FromArgb(200, 210, 222);
            button.FlatAppearance.BorderSize = primary ? 0 : 1;
            return button;
        }

        private void BuildMyHoursBar()
        {
            myHoursPanel.Controls.Add(weeklyHoursLabel);
            myHoursPanel.Controls.Add(editHoursButton);
            myHoursPanel.Controls.Add(blockTimeButton);
            myHoursPanel.Controls.Add(removeBlockButton);
            scheduleCard.Controls.Add(myHoursPanel);
            // Dock order: date navigation on top, then this bar, then the day's hours text.
            scheduleCard.Controls.SetChildIndex(myHoursPanel, scheduleCard.Controls.GetChildIndex(datePanel));

            var tip = new ToolTip();
            tip.SetToolTip(editHoursButton, "Set the days and hours you see patients each week.");
            tip.SetToolTip(blockTimeButton, "Block a period (leave, meeting, seminar) so no appointments can be booked in it.");
            tip.SetToolTip(removeBlockButton, "Select a blocked row in the list below, then remove it.");

            editHoursButton.Click += async (_, _) => await EditWeeklyHoursAsync();
            blockTimeButton.Click += async (_, _) => await AddTimeBlockAsync();
            removeBlockButton.Click += async (_, _) => await RemoveTimeBlockAsync();
        }

        private string ProviderName => UserSession.Current?.DisplayName ?? "My schedule";

        private async Task EditWeeklyHoursAsync()
        {
            if (ProviderUi.RequireProviderId(this) is not int providerId)
            {
                return;
            }

            using var dialog = new WeeklyHoursDialog(ProviderName, weeklyHours);
            if (dialog.ShowDialog(this) != DialogResult.OK)
            {
                return;
            }

            SetBusy(true);
            try
            {
                await AdminData.ReplaceAvailabilityAsync(providerId, dialog.Result);
                await AuditLog.TryLogAsync("Updated own weekly hours");
                await LoadScheduleAsync();
                await WarnAboutConflictsAsync(providerId, a => !FitsWeeklyHours(a, dialog.Result), "outside your new weekly hours");
            }
            catch (Exception ex)
            {
                ProviderUi.ShowDbError(this, "Your weekly hours could not be saved.", ex);
            }
            finally
            {
                SetBusy(false);
            }
        }

        private async Task AddTimeBlockAsync()
        {
            if (ProviderUi.RequireProviderId(this) is not int providerId)
            {
                return;
            }

            using var dialog = new TimeBlockDialog(ProviderName, scheduleDatePicker.Value.Date);
            if (dialog.ShowDialog(this) != DialogResult.OK)
            {
                return;
            }

            SetBusy(true);
            try
            {
                await AdminData.AddTimeBlockAsync(providerId, dialog.From, dialog.To, dialog.Reason);
                await AuditLog.TryLogAsync("Added own time block");
                if (scheduleDatePicker.Value.Date != dialog.From.Date)
                {
                    scheduleDatePicker.Value = dialog.From.Date; // reloads the schedule for that day
                }
                else
                {
                    await LoadScheduleAsync();
                }
                await WarnAboutConflictsAsync(providerId, a => a.Start < dialog.To && a.End > dialog.From, "inside the blocked time");
            }
            catch (Exception ex)
            {
                ProviderUi.ShowDbError(this, "The blocked time could not be saved.", ex);
            }
            finally
            {
                SetBusy(false);
            }
        }

        private async Task RemoveTimeBlockAsync()
        {
            if (ProviderUi.RequireProviderId(this) is not int providerId)
            {
                return;
            }

            if (scheduleGrid.CurrentRow?.Tag is not AdminTimeBlockRow block || scheduleGrid.SelectedRows.Count == 0)
            {
                MessageBox.Show(this, "Select a blocked row (shown in grey) in the list, then press Remove block.", "Remove block", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (MessageBox.Show(this, $"Remove the blocked time {block.Start:MMM d, h:mm tt} - {block.End:h:mm tt}?\nPatients can then be booked in that time again.",
                    "Remove block", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            {
                return;
            }

            SetBusy(true);
            try
            {
                await AdminData.DeleteTimeBlockAsync(providerId, block.BlockId);
                await AuditLog.TryLogAsync("Removed own time block");
                await LoadScheduleAsync();
            }
            catch (Exception ex)
            {
                ProviderUi.ShowDbError(this, "The blocked time could not be removed.", ex);
            }
            finally
            {
                SetBusy(false);
            }
        }

        /// <summary>
        /// Upcoming (next 90 days) active appointments that no longer fit the schedule are not moved automatically;
        /// tell the provider so reception can reschedule them.
        /// </summary>
        private async Task WarnAboutConflictsAsync(int providerId, Func<ReceptionData.AppointmentItem, bool> conflicts, string where)
        {
            var upcoming = await ProviderData.GetAppointmentsAsync(providerId, DateTime.Now, DateTime.Today.AddDays(90));
            var affected = upcoming
                .Where(a => a.Start >= DateTime.Now && a.Status is "Requested" or "Confirmed" or "Awaiting Patient")
                .Where(conflicts)
                .OrderBy(a => a.Start)
                .ToList();
            if (affected.Count == 0)
            {
                return;
            }

            string list = string.Join("\n", affected.Take(8).Select(a => $"  • {a.Start:ddd, MMM d h:mm tt} - {a.PatientName}"));
            string more = affected.Count > 8 ? $"\n  ...and {affected.Count - 8} more" : string.Empty;
            MessageBox.Show(this,
                $"Saved. {affected.Count} booked appointment(s) are now {where}:\n\n{list}{more}\n\nThey were not moved. Ask reception to reschedule them.",
                "Appointments to reschedule", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        private static bool FitsWeeklyHours(ReceptionData.AppointmentItem appointment, IReadOnlyList<AdminAvailabilityRow> hours)
        {
            var day = appointment.Start.Date;
            return hours.Where(h => h.Day == appointment.Start.DayOfWeek && h.Start is not null && h.End is not null).Any(h =>
                appointment.Start >= day + h.Start!.Value && appointment.End <= day + h.End!.Value &&
                !(h.BreakStart is TimeSpan bs && h.BreakEnd is TimeSpan be && appointment.Start < day + be && appointment.End > day + bs));
        }

        private void SetBusy(bool busy)
        {
            UseWaitCursor = busy;
            editHoursButton.Enabled = !busy;
            blockTimeButton.Enabled = !busy;
            removeBlockButton.Enabled = !busy && scheduleGrid.SelectedRows.Count > 0 && scheduleGrid.CurrentRow?.Tag is AdminTimeBlockRow;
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
                weeklyHours = await AdminData.GetAvailabilityAsync(providerId);
                var hours = await ProviderData.GetWorkingHoursTextAsync(providerId, day);
                var blocks = await ProviderData.GetTimeBlocksForDayAsync(providerId, day);
                var appointments = (await ProviderData.GetVisibleAppointmentsAsync(providerId, day, day.AddDays(1)))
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
                weeklyHoursLabel.Text = $"My weekly hours: {ScheduleEditing.Summarize(weeklyHours)}";

                // Blocked periods and appointments in one list, ordered by start time.
                var entries = blocks
                    .Select(b => (Start: b.Start ?? day, Values: new object[]
                    {
                        b.Start?.ToString("h:mm tt", CultureInfo.CurrentCulture) ?? "-",
                        b.End?.ToString("h:mm tt", CultureInfo.CurrentCulture) ?? "-",
                        "(blocked)", string.Empty, b.Reason, "Blocked"
                    }, Tag: (object)b))
                    .Concat(appointments.Select(a => (Start: a.Start, Values: new object[]
                    {
                        a.Start.ToString("h:mm tt", CultureInfo.CurrentCulture),
                        a.End.ToString("h:mm tt", CultureInfo.CurrentCulture),
                        a.PatientName, a.TypeName, a.Reason, a.Status
                    }, Tag: (object)a)))
                    .OrderBy(e => e.Start);

                scheduleGrid.Rows.Clear();
                foreach (var entry in entries)
                {
                    int index = scheduleGrid.Rows.Add(entry.Values);
                    var row = scheduleGrid.Rows[index];
                    row.Tag = entry.Tag; // AppointmentItem, or AdminTimeBlockRow for blocked time
                    if (entry.Tag is AdminTimeBlockRow)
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
            removeBlockButton.Enabled = scheduleGrid.SelectedRows.Count > 0 && scheduleGrid.CurrentRow?.Tag is AdminTimeBlockRow;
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

using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using static Clinic_Appoinment_And_Patient_Record_System.ScheduleEditing;

namespace Clinic_Appoinment_And_Patient_Record_System
{
    /// <summary>
    /// Shared helpers for the schedule editors. The dialogs below are used both by the admin
    /// (Admin > Providers) and by providers editing their own schedule (My Schedule).
    /// </summary>
    internal static class ScheduleEditing
    {
        public static readonly DayOfWeek[] WeekOrder =
        {
            DayOfWeek.Monday, DayOfWeek.Tuesday, DayOfWeek.Wednesday, DayOfWeek.Thursday,
            DayOfWeek.Friday, DayOfWeek.Saturday, DayOfWeek.Sunday
        };

        public static DateTimePicker CreateTimePicker(TimeSpan time)
        {
            return new DateTimePicker
            {
                Format = DateTimePickerFormat.Custom,
                CustomFormat = "h:mm tt",
                ShowUpDown = true,
                Width = 110,
                Font = new Font("Segoe UI", 9F),
                Value = DateTime.Today.Add(time)
            };
        }

        public static TimeSpan ToMinutes(DateTimePicker picker)
        {
            var value = picker.Value;
            return new TimeSpan(value.Hour, value.Minute, 0);
        }

        /// <summary>True when the weekly hours include this weekday (and, for today, the day is not over yet).</summary>
        public static bool WorksOn(IReadOnlyList<AdminAvailabilityRow> hours, DateTime date)
        {
            var day = date.Date;
            return hours.Any(h => h.Day == day.DayOfWeek && h.Start is not null && h.End is not null &&
                                  (day != DateTime.Today || DateTime.Now < day + h.End.Value));
        }

        /// <summary>The first working day on or after <paramref name="from"/> (up to <paramref name="last"/>), or null.</summary>
        public static DateTime? NextWorkingDay(IReadOnlyList<AdminAvailabilityRow> hours, DateTime from, DateTime last)
        {
            for (var day = from.Date; day <= last.Date; day = day.AddDays(1))
            {
                if (WorksOn(hours, day))
                {
                    return day;
                }
            }
            return null;
        }

        /// <summary>
        /// Explanation of the provider's hours on the chosen booking date, e.g.
        /// "John Doe works on Wednesday, Dec 16 from 9:00 AM to 5:00 PM (break 12:00 PM to 1:00 PM)." or
        /// "John Doe does not work on Sunday, Dec 13. Next working day: Mon, Dec 14."
        /// </summary>
        public static string DescribeForDate(string providerName, IReadOnlyList<AdminAvailabilityRow> hours, DateTime date, DateTime last)
        {
            if (!hours.Any(h => h.Start is not null && h.End is not null))
            {
                return $"{providerName} has no working hours set yet, so no times can be booked. The doctor can set them in My Schedule.";
            }

            var day = date.Date;
            string when = $"{day:dddd, MMM d}";
            if (WorksOn(hours, day))
            {
                return $"{providerName} works on {when} from {DayHours(hours, day)}.";
            }

            string why = day == DateTime.Today && HoursOn(hours, day) is AdminAvailabilityRow today
                ? $"{providerName}'s hours today ({when}) ended at {FormatTime(today.End)}."
                : $"{providerName} does not work on {when}.";
            return NextWorkingDay(hours, day.AddDays(1), last) is DateTime next
                ? $"{why} Next working day: {next:ddd, MMM d}."
                : why;
        }

        private static AdminAvailabilityRow? HoursOn(IReadOnlyList<AdminAvailabilityRow> hours, DateTime date) =>
            hours.FirstOrDefault(h => h.Day == date.DayOfWeek && h.Start is not null && h.End is not null);

        /// <summary>"9:00 AM to 5:00 PM (break 12:00 PM to 1:00 PM)" for the weekday of <paramref name="date"/>.</summary>
        private static string DayHours(IReadOnlyList<AdminAvailabilityRow> hours, DateTime date)
        {
            if (HoursOn(hours, date) is not AdminAvailabilityRow h)
            {
                return "no hours set";
            }

            string text = $"{FormatTime(h.Start)} to {FormatTime(h.End)}";
            return h.BreakStart is not null && h.BreakEnd is not null
                ? $"{text} (break {FormatTime(h.BreakStart)} to {FormatTime(h.BreakEnd)})"
                : text;
        }

        private static string FormatTime(TimeSpan? time) => time is TimeSpan t ? DateTime.Today.Add(t).ToString("h:mm tt") : "?";

        /// <summary>"Mon-Fri 9:00 AM-5:00 PM, Sat 9:00 AM-12:00 PM" style summary of weekly hours.</summary>
        public static string Summarize(IReadOnlyList<AdminAvailabilityRow> hours)
        {
            var days = WeekOrder
                .Select(d => hours.FirstOrDefault(h => h.Day == d))
                .Where(h => h is { Start: not null, End: not null })
                .Select(h => (Day: h!.Day, Range: $"{Format(h.Start)}-{Format(h.End)}"))
                .ToList();
            if (days.Count == 0)
            {
                return "No working hours set";
            }

            // Group consecutive days with the same hours: Mon-Fri 9:00 AM-5:00 PM.
            var parts = new List<string>();
            int i = 0;
            while (i < days.Count)
            {
                int j = i;
                while (j + 1 < days.Count && days[j + 1].Range == days[i].Range &&
                       Array.IndexOf(WeekOrder, days[j + 1].Day) == Array.IndexOf(WeekOrder, days[j].Day) + 1)
                {
                    j++;
                }

                string dayText = i == j ? Short(days[i].Day) : $"{Short(days[i].Day)}-{Short(days[j].Day)}";
                parts.Add($"{dayText} {days[i].Range}");
                i = j + 1;
            }

            return string.Join(", ", parts);

            static string Short(DayOfWeek day) => day.ToString()[..3];
            static string Format(TimeSpan? time) => time is TimeSpan t ? DateTime.Today.Add(t).ToString("h:mm tt") : "?";
        }
    }

    /// <summary>Modal editor for a provider's weekly working hours (one time range per weekday).</summary>
    [System.ComponentModel.DesignerCategory("Code")]
    internal sealed class WeeklyHoursDialog : Form
    {
        private sealed class DayRow
        {
            public required DayOfWeek Day { get; init; }
            public required CheckBox Enabled { get; init; }
            public required DateTimePicker Start { get; init; }
            public required DateTimePicker End { get; init; }
            public required CheckBox HasBreak { get; init; }
            public required DateTimePicker BreakStart { get; init; }
            public required DateTimePicker BreakEnd { get; init; }
        }

        private readonly List<DayRow> rows = new();

        public List<AdminAvailabilityRow> Result { get; } = new();

        public WeeklyHoursDialog(string providerName, IReadOnlyList<AdminAvailabilityRow> current)
        {
            Text = $"Weekly hours - {providerName}";
            FormBorderStyle = FormBorderStyle.FixedDialog;
            StartPosition = FormStartPosition.CenterParent;
            MaximizeBox = false;
            MinimizeBox = false;
            ShowInTaskbar = false;
            AutoSize = true;
            AutoSizeMode = AutoSizeMode.GrowAndShrink;
            Font = new Font("Segoe UI", 9F);
            Padding = new Padding(12);

            var table = new TableLayoutPanel
            {
                AutoSize = true,
                ColumnCount = 6,
                Dock = DockStyle.Fill
            };

            string[] headers = { "Day", "Start", "End", "Break", "Break start", "Break end" };
            table.RowCount = 1;
            for (int column = 0; column < headers.Length; column++)
            {
                table.Controls.Add(new Label
                {
                    Text = headers[column],
                    AutoSize = true,
                    Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                    Margin = new Padding(3, 3, 3, 6)
                }, column, 0);
            }

            foreach (var day in WeekOrder)
            {
                var existing = current.FirstOrDefault(a => a.Day == day);
                var row = new DayRow
                {
                    Day = day,
                    Enabled = new CheckBox { Text = day.ToString(), AutoSize = true, Checked = existing is not null, Margin = new Padding(3, 6, 12, 3) },
                    Start = CreateTimePicker(existing?.Start ?? new TimeSpan(9, 0, 0)),
                    End = CreateTimePicker(existing?.End ?? new TimeSpan(17, 0, 0)),
                    HasBreak = new CheckBox
                    {
                        AutoSize = true,
                        Checked = existing is null || (existing.BreakStart is not null && existing.BreakEnd is not null),
                        Margin = new Padding(12, 6, 3, 3)
                    },
                    BreakStart = CreateTimePicker(existing?.BreakStart ?? new TimeSpan(12, 0, 0)),
                    BreakEnd = CreateTimePicker(existing?.BreakEnd ?? new TimeSpan(13, 0, 0))
                };

                row.Enabled.CheckedChanged += (_, _) => UpdateEnabled(row);
                row.HasBreak.CheckedChanged += (_, _) => UpdateEnabled(row);
                UpdateEnabled(row);

                int rowIndex = table.RowCount++;
                table.Controls.Add(row.Enabled, 0, rowIndex);
                table.Controls.Add(row.Start, 1, rowIndex);
                table.Controls.Add(row.End, 2, rowIndex);
                table.Controls.Add(row.HasBreak, 3, rowIndex);
                table.Controls.Add(row.BreakStart, 4, rowIndex);
                table.Controls.Add(row.BreakEnd, 5, rowIndex);
                rows.Add(row);
            }

            var okButton = new Button { Text = "Save Hours", AutoSize = true, Padding = new Padding(8, 2, 8, 2) };
            var cancelButton = new Button { Text = "Cancel", AutoSize = true, DialogResult = DialogResult.Cancel, Padding = new Padding(8, 2, 8, 2) };
            okButton.Click += OkButton_Click;

            var buttons = new FlowLayoutPanel
            {
                FlowDirection = FlowDirection.RightToLeft,
                AutoSize = true,
                Dock = DockStyle.Fill,
                Margin = new Padding(0, 12, 0, 0)
            };
            buttons.Controls.Add(cancelButton);
            buttons.Controls.Add(okButton);

            int buttonRow = table.RowCount++;
            table.Controls.Add(buttons, 0, buttonRow);
            table.SetColumnSpan(buttons, 6);

            Controls.Add(table);
            AcceptButton = okButton;
            CancelButton = cancelButton;
        }

        private static void UpdateEnabled(DayRow row)
        {
            bool on = row.Enabled.Checked;
            row.Start.Enabled = on;
            row.End.Enabled = on;
            row.HasBreak.Enabled = on;
            row.BreakStart.Enabled = on && row.HasBreak.Checked;
            row.BreakEnd.Enabled = on && row.HasBreak.Checked;
        }

        private void OkButton_Click(object? sender, EventArgs e)
        {
            var result = new List<AdminAvailabilityRow>();
            foreach (var row in rows.Where(r => r.Enabled.Checked))
            {
                var start = ToMinutes(row.Start);
                var end = ToMinutes(row.End);
                if (end <= start)
                {
                    Warn($"{row.Day}: the end time must be after the start time.");
                    return;
                }

                TimeSpan? breakStart = null;
                TimeSpan? breakEnd = null;
                if (row.HasBreak.Checked)
                {
                    breakStart = ToMinutes(row.BreakStart);
                    breakEnd = ToMinutes(row.BreakEnd);
                    if (breakEnd <= breakStart || breakStart < start || breakEnd > end)
                    {
                        Warn($"{row.Day}: the break must end after it starts and fall within the working hours.");
                        return;
                    }
                }

                result.Add(new AdminAvailabilityRow(row.Day, start, end, breakStart, breakEnd));
            }

            Result.Clear();
            Result.AddRange(result);
            DialogResult = DialogResult.OK;
        }

        private void Warn(string message)
        {
            MessageBox.Show(this, message, "Check the hours", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    /// <summary>Modal editor for a single blocked-time period.</summary>
    [System.ComponentModel.DesignerCategory("Code")]
    internal sealed class TimeBlockDialog : Form
    {
        private readonly DateTimePicker fromPicker;
        private readonly DateTimePicker toPicker;
        private readonly TextBox reasonTextBox;

        public DateTime From { get; private set; }
        public DateTime To { get; private set; }
        public string Reason { get; private set; } = string.Empty;

        public TimeBlockDialog(string providerName, DateTime? day = null)
        {
            var defaultDay = (day ?? DateTime.Today).Date;
            Text = $"Block time - {providerName}";
            FormBorderStyle = FormBorderStyle.FixedDialog;
            StartPosition = FormStartPosition.CenterParent;
            MaximizeBox = false;
            MinimizeBox = false;
            ShowInTaskbar = false;
            AutoSize = true;
            AutoSizeMode = AutoSizeMode.GrowAndShrink;
            Font = new Font("Segoe UI", 9F);
            Padding = new Padding(12);

            fromPicker = CreateDateTimePicker(defaultDay.AddHours(8));
            toPicker = CreateDateTimePicker(defaultDay.AddHours(17));
            reasonTextBox = new TextBox { Width = 260, MaxLength = 200 };

            var table = new TableLayoutPanel { AutoSize = true, ColumnCount = 2, Dock = DockStyle.Fill };
            AddRow(table, "From:", fromPicker);
            AddRow(table, "To:", toPicker);
            AddRow(table, "Reason:", reasonTextBox);

            var okButton = new Button { Text = "Add Block", AutoSize = true, Padding = new Padding(8, 2, 8, 2) };
            var cancelButton = new Button { Text = "Cancel", AutoSize = true, DialogResult = DialogResult.Cancel, Padding = new Padding(8, 2, 8, 2) };
            okButton.Click += OkButton_Click;

            var buttons = new FlowLayoutPanel
            {
                FlowDirection = FlowDirection.RightToLeft,
                AutoSize = true,
                Dock = DockStyle.Fill,
                Margin = new Padding(0, 12, 0, 0)
            };
            buttons.Controls.Add(cancelButton);
            buttons.Controls.Add(okButton);

            int buttonRow = table.RowCount++;
            table.Controls.Add(buttons, 0, buttonRow);
            table.SetColumnSpan(buttons, 2);

            Controls.Add(table);
            AcceptButton = okButton;
            CancelButton = cancelButton;
        }

        private static DateTimePicker CreateDateTimePicker(DateTime value)
        {
            return new DateTimePicker
            {
                Format = DateTimePickerFormat.Custom,
                CustomFormat = "MMM d, yyyy  h:mm tt",
                Width = 260,
                Value = value
            };
        }

        private static void AddRow(TableLayoutPanel table, string caption, Control control)
        {
            int row = table.RowCount++;
            table.Controls.Add(new Label { Text = caption, AutoSize = true, Margin = new Padding(3, 7, 9, 3) }, 0, row);
            table.Controls.Add(control, 1, row);
        }

        private void OkButton_Click(object? sender, EventArgs e)
        {
            var from = fromPicker.Value;
            var to = toPicker.Value;
            from = new DateTime(from.Year, from.Month, from.Day, from.Hour, from.Minute, 0);
            to = new DateTime(to.Year, to.Month, to.Day, to.Hour, to.Minute, 0);

            if (to <= from)
            {
                MessageBox.Show(this, "The end of the blocked time must be after its start.", "Check the dates", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            From = from;
            To = to;
            Reason = reasonTextBox.Text.Trim();
            DialogResult = DialogResult.OK;
        }
    }
}

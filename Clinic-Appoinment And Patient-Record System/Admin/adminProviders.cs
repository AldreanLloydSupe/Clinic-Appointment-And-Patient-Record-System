using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using Clinic_Appoinment_And_Patient_Record_System;

namespace Clinic_Appoinment_And_Patient_Record_System.Admin
{
    public partial class adminProviders : Form
    {
        private static readonly DayOfWeek[] WeekOrder =
        {
            DayOfWeek.Monday, DayOfWeek.Tuesday, DayOfWeek.Wednesday, DayOfWeek.Thursday,
            DayOfWeek.Friday, DayOfWeek.Saturday, DayOfWeek.Sunday
        };

        private readonly IFormNavigation navigation;
        private AdminProviderRow? selectedProvider;
        private List<AdminAvailabilityRow> currentAvailability = new();
        private bool suppressSelectionChanged;
        private int scheduleLoadVersion;

        public adminProviders()
        {
            InitializeComponent();
            CloseConfirmation.AttachExit(this);
            roleLabel.Text = UserSession.RoleDisplay("Administrator", "Administrator");
            dateLabel.Text = DateTime.Now.ToString("dddd, MMMM d, yyyy\r\nh:mm tt");
            navigation = new FormNavigationService(this);

            dashboardButton.Click += (_, _) => navigation.ReturnToRoot();
            usersButton.Click += (_, _) => navigation.ShowPage<adminUsers>();
            providersButton.Click += (_, _) => Activate();
            settingsButton.Click += (_, _) => ShowUnavailableSection("Settings");
            reportsButton.Click += (_, _) => navigation.ShowPage<adminReports>();
            accessLogButton.Click += (_, _) => ShowUnavailableSection("Access Log");
            logoutButton.Click += (_, _) => AdminUi.LogOut(this);

            providersGrid.SelectionChanged += ProvidersGrid_SelectionChanged;
            providersGrid.CellFormatting += ProvidersGrid_CellFormatting;
            addProviderButton.Click += AddProviderButton_Click;
            deactivateProviderButton.Click += DeactivateProviderButton_Click;
            saveProfileButton.Click += SaveProfileButton_Click;
            editHoursButton.Click += EditHoursButton_Click;
            addBlockButton.Click += AddBlockButton_Click;
            removeBlockButton.Click += RemoveBlockButton_Click;

            Load += async (_, _) =>
            {
                ClearEditor();
                await LoadProvidersAsync(null);
            };
        }

        private async Task LoadProvidersAsync(int? selectProviderId)
        {
            UseWaitCursor = true;
            try
            {
                var providers = await AdminData.GetProvidersAsync();

                suppressSelectionChanged = true;
                try
                {
                    providersGrid.Rows.Clear();
                    foreach (var provider in providers)
                    {
                        int index = providersGrid.Rows.Add(provider.Name, provider.Specialty, provider.IsActive ? "Active" : "Inactive");
                        providersGrid.Rows[index].Tag = provider;
                    }
                }
                finally
                {
                    suppressSelectionChanged = false;
                }

                DataGridViewRow? target = providersGrid.Rows.Cast<DataGridViewRow>()
                    .FirstOrDefault(row => selectProviderId is null || (row.Tag as AdminProviderRow)?.ProviderId == selectProviderId);

                suppressSelectionChanged = true;
                providersGrid.CurrentCell = target?.Cells[0];
                suppressSelectionChanged = false;

                if (target?.Tag is AdminProviderRow selected)
                {
                    await ShowProviderAsync(selected);
                }
                else
                {
                    ClearEditor();
                }
            }
            catch (Exception ex)
            {
                ShowLoadError("The providers", ex);
            }
            finally
            {
                UseWaitCursor = false;
            }
        }

        private async void ProvidersGrid_SelectionChanged(object? sender, EventArgs e)
        {
            if (suppressSelectionChanged)
            {
                return;
            }

            if (providersGrid.CurrentRow is { Visible: true, Tag: AdminProviderRow provider }
                && provider.ProviderId != selectedProvider?.ProviderId)
            {
                await ShowProviderAsync(provider);
            }
        }

        private void ProvidersGrid_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || providersGrid.Columns[e.ColumnIndex].Name != "Status")
            {
                return;
            }

            string status = e.Value?.ToString() ?? string.Empty;
            e.CellStyle.ForeColor = status == "Active"
                ? Color.FromArgb(52, 137, 77)
                : Color.FromArgb(197, 45, 45);
            e.CellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        }

        private async Task ShowProviderAsync(AdminProviderRow provider)
        {
            selectedProvider = provider;
            profileTitleLabel.Text = "Provider profile";
            providerNameTextBox.Text = provider.Name;
            specialtyTextBox.Text = provider.Specialty;
            loginAccountTextBox.Text = provider.Username;
            phoneTextBox.Text = provider.Phone;
            providerActiveCheckBox.Checked = provider.IsActive;
            await LoadScheduleAsync(provider.ProviderId);
        }

        private async Task LoadScheduleAsync(int providerId)
        {
            int version = ++scheduleLoadVersion;
            weeklyGrid.Rows.Clear();
            blockedGrid.Rows.Clear();
            currentAvailability = new List<AdminAvailabilityRow>();

            try
            {
                var availability = await AdminData.GetAvailabilityAsync(providerId);
                var blocks = await AdminData.GetTimeBlocksAsync(providerId, DateTime.Today);
                if (version != scheduleLoadVersion)
                {
                    return; // A different provider was selected meanwhile.
                }

                currentAvailability = availability;
                foreach (var day in WeekOrder)
                {
                    var slots = availability.Where(a => a.Day == day).ToList();
                    string hours = slots.Count == 0
                        ? "Not available"
                        : string.Join("; ", slots.Select(s => $"{FormatTime(s.Start)} - {FormatTime(s.End)}"));
                    var breaks = slots.Where(s => s.BreakStart is not null && s.BreakEnd is not null)
                        .Select(s => $"{FormatTime(s.BreakStart)} - {FormatTime(s.BreakEnd)}")
                        .ToList();
                    weeklyGrid.Rows.Add(day.ToString(), hours, slots.Count == 0 ? string.Empty : breaks.Count == 0 ? "None" : string.Join("; ", breaks));
                }

                foreach (var block in blocks)
                {
                    int index = blockedGrid.Rows.Add(FormatDateTime(block.Start), FormatDateTime(block.End), block.Reason);
                    blockedGrid.Rows[index].Tag = block.BlockId;
                }
            }
            catch (Exception ex)
            {
                if (version == scheduleLoadVersion)
                {
                    ShowLoadError("The provider schedule", ex);
                }
            }
        }

        private void ClearEditor()
        {
            scheduleLoadVersion++;
            selectedProvider = null;
            currentAvailability = new List<AdminAvailabilityRow>();
            profileTitleLabel.Text = "New provider";
            providerNameTextBox.Clear();
            specialtyTextBox.Clear();
            loginAccountTextBox.Clear();
            phoneTextBox.Clear();
            providerActiveCheckBox.Checked = true;
            weeklyGrid.Rows.Clear();
            blockedGrid.Rows.Clear();
        }

        private void AddProviderButton_Click(object? sender, EventArgs e)
        {
            suppressSelectionChanged = true;
            providersGrid.CurrentCell = null;
            suppressSelectionChanged = false;
            ClearEditor();
            providerNameTextBox.Focus();
        }

        private async void DeactivateProviderButton_Click(object? sender, EventArgs e)
        {
            if (selectedProvider is not { } provider)
            {
                MessageBox.Show("Select a provider first.", "Provider required", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (!provider.IsActive)
            {
                MessageBox.Show($"{provider.Name} is already inactive.", "Deactivate provider", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (MessageBox.Show(
                    $"Deactivate {provider.Name}? The provider will no longer be offered for new appointments. Existing records are kept.",
                    "Deactivate provider",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question) != DialogResult.Yes)
            {
                return;
            }

            SetBusy(true);
            try
            {
                await AdminData.DeactivateProviderAsync(provider.ProviderId);
                await AdminData.TryLogAsync("Deactivated provider");
                selectedProvider = null;
                await LoadProvidersAsync(provider.ProviderId);
            }
            catch (Exception ex)
            {
                ShowSaveError("The provider", ex);
            }
            finally
            {
                SetBusy(false);
            }
        }

        private async void SaveProfileButton_Click(object? sender, EventArgs e)
        {
            string name = providerNameTextBox.Text.Trim();
            string specialty = specialtyTextBox.Text.Trim();
            string account = loginAccountTextBox.Text.Trim();
            string phone = phoneTextBox.Text.Trim();
            var provider = selectedProvider;

            if (name.Length == 0 || specialty.Length == 0 || account.Length == 0)
            {
                ShowValidation("Enter a provider name, specialty, and login account.");
                return;
            }

            if (name.Length > 100 || specialty.Length > 80 || phone.Length > 20)
            {
                ShowValidation("The name can be at most 100 characters, the specialty 80, and the phone number 20.");
                return;
            }

            SetBusy(true);
            try
            {
                var linked = await AdminData.FindAccountForProviderAsync(account);
                if (linked is null)
                {
                    ShowValidation($"No login account named '{account}' exists. Create it on the Users page with the Provider role first.", "Login account not found");
                    return;
                }

                if (linked.Role != "Provider")
                {
                    ShowValidation($"The account '{account}' has the {linked.Role} role. A provider must use an account with the Provider role.", "Wrong account role");
                    return;
                }

                if (linked.ProviderId is int otherId && otherId != provider?.ProviderId)
                {
                    ShowValidation($"The account '{account}' is already linked to another provider profile.", "Account already linked");
                    return;
                }

                var input = new AdminProviderInput(linked.UserId, name, specialty, phone, providerActiveCheckBox.Checked);
                int providerId = await AdminData.SaveProviderAsync(provider?.ProviderId, input);
                await AdminData.TryLogAsync(provider is null ? "Created provider" : "Updated provider");

                selectedProvider = null;
                await LoadProvidersAsync(providerId);
                MessageBox.Show($"The profile for {name} was saved.", "Provider saved", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (MySqlConnector.MySqlException ex) when (ex.Number == 1062)
            {
                ShowValidation($"The account '{account}' is already linked to another provider profile.", "Account already linked");
            }
            catch (Exception ex)
            {
                ShowSaveError("The provider profile", ex);
            }
            finally
            {
                SetBusy(false);
            }
        }

        private async void EditHoursButton_Click(object? sender, EventArgs e)
        {
            if (selectedProvider is not { } provider)
            {
                MessageBox.Show("Select a saved provider before editing weekly hours.", "Provider required", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using var dialog = new WeeklyHoursDialog(provider.Name, currentAvailability);
            if (dialog.ShowDialog(this) != DialogResult.OK)
            {
                return;
            }

            SetBusy(true);
            try
            {
                await AdminData.ReplaceAvailabilityAsync(provider.ProviderId, dialog.Result);
                await AdminData.TryLogAsync("Updated provider hours");
                await LoadScheduleAsync(provider.ProviderId);
            }
            catch (Exception ex)
            {
                ShowSaveError("The weekly hours", ex);
            }
            finally
            {
                SetBusy(false);
            }
        }

        private async void AddBlockButton_Click(object? sender, EventArgs e)
        {
            if (selectedProvider is not { } provider)
            {
                MessageBox.Show("Select a saved provider before adding blocked time.", "Provider required", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using var dialog = new TimeBlockDialog(provider.Name);
            if (dialog.ShowDialog(this) != DialogResult.OK)
            {
                return;
            }

            SetBusy(true);
            try
            {
                await AdminData.AddTimeBlockAsync(provider.ProviderId, dialog.From, dialog.To, dialog.Reason);
                await AdminData.TryLogAsync("Added provider time block");
                await LoadScheduleAsync(provider.ProviderId);
            }
            catch (Exception ex)
            {
                ShowSaveError("The blocked time", ex);
            }
            finally
            {
                SetBusy(false);
            }
        }

        private async void RemoveBlockButton_Click(object? sender, EventArgs e)
        {
            if (selectedProvider is not { } provider || blockedGrid.CurrentRow is not { Tag: int blockId } row)
            {
                MessageBox.Show("Select a blocked-time row to remove.", "Block required", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string description = $"{row.Cells[0].Value} to {row.Cells[1].Value}";
            if (MessageBox.Show($"Remove the blocked time {description}?", "Remove block", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            {
                return;
            }

            SetBusy(true);
            try
            {
                await AdminData.DeleteTimeBlockAsync(provider.ProviderId, blockId);
                await AdminData.TryLogAsync("Removed provider time block");
                await LoadScheduleAsync(provider.ProviderId);
            }
            catch (Exception ex)
            {
                ShowSaveError("The blocked time", ex);
            }
            finally
            {
                SetBusy(false);
            }
        }

        private void SetBusy(bool busy)
        {
            UseWaitCursor = busy;
            addProviderButton.Enabled = !busy;
            deactivateProviderButton.Enabled = !busy;
            saveProfileButton.Enabled = !busy;
            editHoursButton.Enabled = !busy;
            addBlockButton.Enabled = !busy;
            removeBlockButton.Enabled = !busy;
        }

        private static string FormatTime(TimeSpan? time)
        {
            return time is { } value ? DateTime.Today.Add(value).ToString("h:mm tt") : "?";
        }

        private static string FormatDateTime(DateTime? value)
        {
            return value?.ToString("MMM d, yyyy h:mm tt") ?? string.Empty;
        }

        private static void ShowValidation(string message, string title = "Required information")
        {
            MessageBox.Show(message, title, MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        private static void ShowLoadError(string subject, Exception ex)
        {
            MessageBox.Show(
                $"{subject} could not be loaded.\n\n{ex.Message}",
                "Database unavailable",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
        }

        private static void ShowSaveError(string subject, Exception ex)
        {
            MessageBox.Show(
                $"{subject} could not be saved.\n\n{ex.Message}",
                "Database unavailable",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
        }

        private static void ShowUnavailableSection(string sectionName)
        {
            MessageBox.Show(
                $"The {sectionName} section is not available yet.",
                "Coming soon",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        private static DateTimePicker CreateTimePicker(TimeSpan time)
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

        private static TimeSpan ToMinutes(DateTimePicker picker)
        {
            var value = picker.Value;
            return new TimeSpan(value.Hour, value.Minute, 0);
        }

        /// <summary>Modal editor for a provider's weekly working hours (one time range per weekday).</summary>
        private sealed class WeeklyHoursDialog : Form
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
        private sealed class TimeBlockDialog : Form
        {
            private readonly DateTimePicker fromPicker;
            private readonly DateTimePicker toPicker;
            private readonly TextBox reasonTextBox;

            public DateTime From { get; private set; }
            public DateTime To { get; private set; }
            public string Reason { get; private set; } = string.Empty;

            public TimeBlockDialog(string providerName)
            {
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

                fromPicker = CreateDateTimePicker(DateTime.Today.AddHours(8));
                toPicker = CreateDateTimePicker(DateTime.Today.AddHours(17));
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
}

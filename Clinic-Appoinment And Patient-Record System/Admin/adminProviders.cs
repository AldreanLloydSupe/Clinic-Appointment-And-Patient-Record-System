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
        private AdminProviderRow? selectedProviderValue;

        /// <summary>The provider in the editor (null while adding one); setting it updates which buttons apply.</summary>
        private AdminProviderRow? selectedProvider
        {
            get => selectedProviderValue;
            set
            {
                selectedProviderValue = value;
                UpdateProviderActions();
            }
        }
        private List<AdminAvailabilityRow> currentAvailability = new();
        private bool suppressSelectionChanged;
        private int scheduleLoadVersion;

        public adminProviders()
        {
            InitializeComponent();
            CloseConfirmation.AttachExit(this);
            AdminUi.InitializePage(this, adminNameLabel, roleLabel, dateLabel);
            navigation = new FormNavigationService(this);

            // The provider's name comes from the linked login account (first and last name are edited on the Users page).
            providerNameTextBox.ReadOnly = true;
            providerNameTextBox.TabStop = false;
            providerNameTextBox.PlaceholderText = "Taken from the login account (edit on Users page)";

            dashboardButton.Click += (_, _) => navigation.ReturnToRoot();
            usersButton.Click += (_, _) => navigation.ShowPage<adminUsers>();
            providersButton.Click += (_, _) => Activate();
            settingsButton.Click += (_, _) => navigation.ShowPage<adminSettings>();
            reportsButton.Click += (_, _) => navigation.ShowPage<adminReports>();
            accessLogButton.Click += (_, _) => navigation.ShowPage<adminAccessLog>();
            logoutButton.Click += (_, _) => AdminUi.LogOut(this);

            providersGrid.SelectionChanged += ProvidersGrid_SelectionChanged;
            providersGrid.CellFormatting += ProvidersGrid_CellFormatting;
            addProviderButton.Click += AddProviderButton_Click;
            deactivateProviderButton.Click += DeactivateProviderButton_Click;
            saveProfileButton.Click += SaveProfileButton_Click;
            editHoursButton.Click += EditHoursButton_Click;
            addBlockButton.Click += AddBlockButton_Click;
            removeBlockButton.Click += RemoveBlockButton_Click;
            blockedGrid.SelectionChanged += (_, _) => UpdateProviderActions();
            UpdateProviderActions(); // nothing selected yet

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
            e.CellStyle.Font = UiFonts.Bold9;
        }

        private async Task ShowProviderAsync(AdminProviderRow provider)
        {
            selectedProvider = provider;
            profileTitleLabel.Text = "Provider profile";
            providerNameTextBox.Text = provider.Name;
            specialtyTextBox.Text = provider.Specialty;
            loginAccountTextBox.Text = provider.Username;
            phoneTextBox.Value = provider.Phone;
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
                // No block selected until the admin picks one, so "Remove block" starts grey.
                blockedGrid.ClearSelection();
                blockedGrid.CurrentCell = null;
                UpdateProviderActions();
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
            string phone = phoneTextBox.Value;
            var provider = selectedProvider;

            if (new RequiredFields()
                .Check(specialty.Length == 0, "Specialty", specialtyTextBox)
                .Check(account.Length == 0, "Login account", loginAccountTextBox)
                .ShowIfMissing(this, "Required information", MessageBoxIcon.Warning))
            {
                return;
            }

            if (specialty.Length > 80)
            {
                ShowValidation("The specialty can be at most 80 characters.");
                return;
            }

            if (!phoneTextBox.IsEmpty && !phoneTextBox.IsValid)
            {
                ShowValidation(PhoneInput.InvalidMobileMessage + " Or leave it blank.");
                phoneTextBox.Focus();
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
            isBusy = busy;
            addProviderButton.Enabled = !busy;
            saveProfileButton.Enabled = !busy;
            UpdateProviderActions();
        }

        private bool isBusy;

        /// <summary>
        /// Deactivate needs an active saved provider; weekly hours and blocked time need a saved provider;
        /// Remove block needs a selected blocked-time row.
        /// </summary>
        private void UpdateProviderActions()
        {
            var provider = selectedProvider;
            deactivateProviderButton.Enabled = !isBusy && provider is { IsActive: true };
            editHoursButton.Enabled = !isBusy && provider != null;
            addBlockButton.Enabled = !isBusy && provider != null;
            removeBlockButton.Enabled = !isBusy && provider != null &&
                blockedGrid.SelectedRows.Count > 0 && blockedGrid.CurrentRow?.Tag is int;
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
    }
}

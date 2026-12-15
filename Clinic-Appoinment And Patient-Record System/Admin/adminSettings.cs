using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using MySqlConnector;

namespace Clinic_Appoinment_And_Patient_Record_System.Admin
{
    public partial class adminSettings : Form
    {
        private static readonly Font StatusFont = new("Segoe UI", 9F, FontStyle.Bold);

        private readonly IFormNavigation navigation;
        private AdminAppointmentTypeRow? editingTypeValue;
        private bool isBusy;

        /// <summary>The appointment type in the editor (null for a new one); only an active saved type can be deactivated.</summary>
        private AdminAppointmentTypeRow? editingType
        {
            get => editingTypeValue;
            set
            {
                editingTypeValue = value;
                deactivateTypeButton.Enabled = !isBusy && value is { IsActive: true };
            }
        }
        private bool suppressSelectionChanged;

        public adminSettings()
        {
            InitializeComponent();
            CloseConfirmation.AttachExit(this);
            AdminUi.InitializePage(this, adminNameLabel, roleLabel, dateLabel);
            navigation = new FormNavigationService(this);

            dashboardButton.Click += (_, _) => navigation.ReturnToRoot();
            usersButton.Click += (_, _) => navigation.ShowPage<adminUsers>();
            providersButton.Click += (_, _) => navigation.ShowPage<adminProviders>();
            settingsButton.Click += (_, _) => Activate();
            reportsButton.Click += (_, _) => navigation.ShowPage<adminReports>();
            accessLogButton.Click += (_, _) => navigation.ShowPage<adminAccessLog>();
            logoutButton.Click += (_, _) => AdminUi.LogOut(this);

            settingsTabControl.SelectedIndexChanged += (_, _) => UpdateActionBar();
            saveSettingsButton.Click += SaveSettingsButton_Click;
            revertButton.Click += async (_, _) => await LoadSettingsAsync(showStatus: true);

            typesGrid.SelectionChanged += TypesGrid_SelectionChanged;
            typesGrid.CellFormatting += TypesGrid_CellFormatting;
            newTypeButton.Click += (_, _) => StartNewType();
            saveTypeButton.Click += SaveTypeButton_Click;
            deactivateTypeButton.Click += DeactivateTypeButton_Click;
            deactivateTypeButton.Enabled = false; // until an active type is selected

            Load += async (_, _) =>
            {
                ClearTypeEditor();
                await LoadSettingsAsync(showStatus: false);
                await LoadTypesAsync(null);
            };
        }

        // ------------------------------------------------------------ settings

        private void UpdateActionBar()
        {
            // The appointment types tab saves each type with its own buttons.
            actionBarPanel.Visible = settingsTabControl.SelectedTab != typesTabPage;
            AcceptButton = settingsTabControl.SelectedTab == typesTabPage ? saveTypeButton : saveSettingsButton;
        }

        private async Task LoadSettingsAsync(bool showStatus)
        {
            SetBusy(true);
            try
            {
                await ClinicSettings.LoadAsync();

                clinicNameTextBox.Text = ClinicSettings.Get(ClinicSettings.ClinicNameKey);
                addressTextBox.Text = ClinicSettings.Get(ClinicSettings.AddressKey);
                clinicPhoneTextBox.Value = ClinicSettings.Get(ClinicSettings.PhoneKey);
                clinicEmailTextBox.Text = ClinicSettings.Get(ClinicSettings.EmailKey);
                openingTimePicker.Value = DateTime.Today + ClinicSettings.OpeningTime;
                closingTimePicker.Value = DateTime.Today + ClinicSettings.ClosingTime;

                SetUpDown(slotMinutesUpDown, ClinicSettings.SlotMinutes);
                SetUpDown(maxDaysAheadUpDown, ClinicSettings.MaxBookingDaysAhead);
                SetUpDown(cancellationCutoffUpDown, ClinicSettings.CancellationCutoffHours);
                SetUpDown(minPasswordLengthUpDown, ClinicSettings.MinimumPasswordLength);

                settingsStatusLabel.Text = showStatus ? "Unsaved changes were discarded." : string.Empty;
            }
            catch (Exception ex)
            {
                settingsStatusLabel.Text = "The settings could not be loaded.";
                ShowDbError("The clinic settings could not be loaded.", ex);
            }
            finally
            {
                SetBusy(false);
                UpdateActionBar();
            }
        }

        private async void SaveSettingsButton_Click(object? sender, EventArgs e)
        {
            string clinicName = clinicNameTextBox.Text.Trim();
            string email = clinicEmailTextBox.Text.Trim();
            TimeSpan opening = openingTimePicker.Value.TimeOfDay;
            TimeSpan closing = closingTimePicker.Value.TimeOfDay;

            if (clinicName.Length == 0)
            {
                ShowValidation("Enter the clinic name.", clinicTabPage, clinicNameTextBox);
                return;
            }

            if (email.Length > 0 && (!email.Contains('@') || email.Contains(' ')))
            {
                ShowValidation("Enter a valid clinic email address, or leave it blank.", clinicTabPage, clinicEmailTextBox);
                return;
            }

            if (!clinicPhoneTextBox.IsEmpty && !clinicPhoneTextBox.IsValid)
            {
                ShowValidation("Enter a valid clinic phone number: +63 followed by 9 digits (landline) or 10 digits (mobile), or leave it blank.", clinicTabPage, clinicPhoneTextBox);
                return;
            }

            // Compare hours and minutes only (the pickers do not show seconds).
            opening = new TimeSpan(opening.Hours, opening.Minutes, 0);
            closing = new TimeSpan(closing.Hours, closing.Minutes, 0);
            if (closing <= opening)
            {
                ShowValidation("The closing time must be later than the opening time.", clinicTabPage, closingTimePicker);
                return;
            }

            var values = new Dictionary<string, string>
            {
                [ClinicSettings.ClinicNameKey] = clinicName,
                [ClinicSettings.AddressKey] = addressTextBox.Text.Trim(),
                [ClinicSettings.PhoneKey] = clinicPhoneTextBox.Value,
                [ClinicSettings.EmailKey] = email,
                [ClinicSettings.OpeningTimeKey] = ClinicSettings.FormatTime(opening),
                [ClinicSettings.ClosingTimeKey] = ClinicSettings.FormatTime(closing),
                [ClinicSettings.SlotMinutesKey] = ToInvariant(slotMinutesUpDown.Value),
                [ClinicSettings.MaxBookingDaysAheadKey] = ToInvariant(maxDaysAheadUpDown.Value),
                [ClinicSettings.CancellationCutoffHoursKey] = ToInvariant(cancellationCutoffUpDown.Value),
                [ClinicSettings.MinimumPasswordLengthKey] = ToInvariant(minPasswordLengthUpDown.Value)
            };

            SetBusy(true);
            try
            {
                await ClinicSettings.SaveAsync(values);
                await AuditLog.TryLogAsync("Updated clinic settings");
                settingsStatusLabel.Text = $"Settings saved at {DateTime.Now:h:mm tt}.";
            }
            catch (Exception ex)
            {
                ShowDbError("The clinic settings could not be saved.", ex);
            }
            finally
            {
                SetBusy(false);
            }
        }

        // ------------------------------------------------------------ appointment types

        private async Task LoadTypesAsync(int? selectId)
        {
            try
            {
                var types = await AdminData.GetAppointmentTypesAsync();

                suppressSelectionChanged = true;
                try
                {
                    typesGrid.Rows.Clear();
                    foreach (var type in types)
                    {
                        int index = typesGrid.Rows.Add(
                            type.Name,
                            type.DurationMinutes,
                            type.Fee.ToString("N2", CultureInfo.CurrentCulture),
                            type.IsActive ? "Active" : "Inactive");
                        typesGrid.Rows[index].Tag = type;
                    }
                    typesGrid.CurrentCell = null;
                }
                finally
                {
                    suppressSelectionChanged = false;
                }

                var target = typesGrid.Rows.Cast<DataGridViewRow>()
                    .FirstOrDefault(row => selectId is not null && (row.Tag as AdminAppointmentTypeRow)?.AppointmentTypeId == selectId);
                if (target?.Tag is AdminAppointmentTypeRow selected)
                {
                    typesGrid.CurrentCell = target.Cells[0];
                    LoadType(selected);
                }
                else
                {
                    ClearTypeEditor();
                }
            }
            catch (Exception ex)
            {
                ShowDbError("The appointment types could not be loaded.", ex);
            }
        }

        private void TypesGrid_SelectionChanged(object? sender, EventArgs e)
        {
            if (!suppressSelectionChanged && typesGrid.CurrentRow?.Tag is AdminAppointmentTypeRow type)
            {
                LoadType(type);
            }
        }

        private void TypesGrid_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || e.CellStyle is null || typesGrid.Columns[e.ColumnIndex] != typeStatusColumn)
            {
                return;
            }

            e.CellStyle.ForeColor = Equals(e.Value, "Active") ? Color.FromArgb(52, 137, 77) : Color.FromArgb(197, 45, 45);
            e.CellStyle.Font = StatusFont;
        }

        private void LoadType(AdminAppointmentTypeRow type)
        {
            editingType = type;
            typeEditorTitleLabel.Text = "Edit appointment type";
            typeNameTextBox.Text = type.Name;
            SetUpDown(typeDurationUpDown, type.DurationMinutes);
            typeFeeUpDown.Value = Math.Clamp(type.Fee, typeFeeUpDown.Minimum, typeFeeUpDown.Maximum);
            typeActiveCheckBox.Checked = type.IsActive;
        }

        private void ClearTypeEditor()
        {
            editingType = null;
            typeEditorTitleLabel.Text = "Add appointment type";
            typeNameTextBox.Clear();
            typeDurationUpDown.Value = 30;
            typeFeeUpDown.Value = 0;
            typeActiveCheckBox.Checked = true;
        }

        private void StartNewType()
        {
            suppressSelectionChanged = true;
            typesGrid.CurrentCell = null;
            suppressSelectionChanged = false;
            ClearTypeEditor();
            typeNameTextBox.Focus();
        }

        private async void SaveTypeButton_Click(object? sender, EventArgs e)
        {
            string name = typeNameTextBox.Text.Trim();
            if (name.Length == 0)
            {
                ShowValidation("Enter a name for the appointment type.", typesTabPage, typeNameTextBox);
                return;
            }

            var type = editingType;
            SetBusy(true);
            try
            {
                int id = await AdminData.SaveAppointmentTypeAsync(
                    type?.AppointmentTypeId,
                    name,
                    (int)typeDurationUpDown.Value,
                    typeFeeUpDown.Value,
                    typeActiveCheckBox.Checked);
                await AuditLog.TryLogAsync(type is null ? "Created appointment type" : "Updated appointment type");
                await LoadTypesAsync(id);
            }
            catch (MySqlException ex) when (ex.Number == 1062)
            {
                ShowValidation($"An appointment type named '{name}' already exists.", typesTabPage, typeNameTextBox);
            }
            catch (Exception ex)
            {
                ShowDbError("The appointment type could not be saved.", ex);
            }
            finally
            {
                SetBusy(false);
            }
        }

        private async void DeactivateTypeButton_Click(object? sender, EventArgs e)
        {
            if (editingType is not { } type)
            {
                MessageBox.Show(this, "Select an appointment type first.", "Appointment type required", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (!type.IsActive)
            {
                MessageBox.Show(this, $"'{type.Name}' is already inactive.", "Deactivate type", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (MessageBox.Show(
                    this,
                    $"Deactivate '{type.Name}'? It can no longer be booked. Existing appointments of this type are kept.",
                    "Deactivate type",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question,
                    MessageBoxDefaultButton.Button2) != DialogResult.Yes)
            {
                return;
            }

            SetBusy(true);
            try
            {
                await AdminData.DeactivateAppointmentTypeAsync(type.AppointmentTypeId);
                await AuditLog.TryLogAsync("Deactivated appointment type");
                await LoadTypesAsync(type.AppointmentTypeId);
            }
            catch (Exception ex)
            {
                ShowDbError("The appointment type could not be deactivated.", ex);
            }
            finally
            {
                SetBusy(false);
            }
        }

        // ------------------------------------------------------------ helpers

        private void SetBusy(bool busy)
        {
            UseWaitCursor = busy;
            saveSettingsButton.Enabled = !busy;
            revertButton.Enabled = !busy;
            newTypeButton.Enabled = !busy;
            saveTypeButton.Enabled = !busy;
            isBusy = busy;
            deactivateTypeButton.Enabled = !busy && editingTypeValue is { IsActive: true };
        }

        private static void SetUpDown(NumericUpDown upDown, decimal value)
        {
            upDown.Value = Math.Clamp(value, upDown.Minimum, upDown.Maximum);
        }

        private static string ToInvariant(decimal value) => ((int)value).ToString(CultureInfo.InvariantCulture);

        private void ShowValidation(string message, TabPage page, Control focus)
        {
            settingsTabControl.SelectedTab = page;
            MessageBox.Show(this, message, "Required information", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            focus.Focus();
        }

        private void ShowDbError(string message, Exception ex)
        {
            MessageBox.Show(this, $"{message}\n\n{ex.Message}", "Database unavailable", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }
}

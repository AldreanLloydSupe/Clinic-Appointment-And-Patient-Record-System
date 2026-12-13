using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using Clinic_Appoinment_And_Patient_Record_System.Admin;
using AppointmentItem = Clinic_Appoinment_And_Patient_Record_System.ReceptionData.AppointmentItem;

namespace Clinic_Appoinment_And_Patient_Record_System.Receptionist
{
    public partial class receptionistAppointments : Form
    {
        private const string AllProviders = "All providers";

        private readonly IFormNavigation navigation;
        private DateTime? selectedTimeSlot;
        private bool suppressFilterEvents = true;

        public receptionistAppointments()
        {
            InitializeComponent();
            CloseConfirmation.AttachExit(this);
            UiLayout.UseVisualTabOrder(this);
            navigation = new FormNavigationService(this);
            dateLabel.Text = DateTime.Now.ToString("dddd, MMMM d, yyyy\nh:mm tt");
            ReceptionUi.ApplyUser(userLabel);

            appointmentDatePicker.Value = DateTime.Today;
            filterDatePicker.Value = DateTime.Today;
            timeSlotsGrid.ScrollBars = ScrollBars.Vertical;
            timeSlotsGrid.ReadOnly = true;
            appointmentsGrid.ReadOnly = true;
            availableSlotsLabel.Text = "Choose a provider, type and date, then find slots.";
            reasonTextBox.MaxLength = 300;

            // Billing state per appointment ("INV-0001 - Paid" / "₱500.00 due" / "Not billed"); added in code.
            appointmentsGrid.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "appointmentBillingColumn",
                HeaderText = "Billing",
                FillWeight = 95F,
                MinimumWidth = 6,
                SortMode = DataGridViewColumnSortMode.NotSortable
            });

            WireEvents();
            Load += async (_, _) => await LoadFormAsync();
        }

        private void WireEvents()
        {
            dashboardButton.Click += (_, _) => navigation.ReturnToRoot();
            patientsButton.Click += (_, _) => navigation.ShowPage<receptionistPatients>();
            appointmentsButton.Click += async (_, _) => await LoadAppointmentsAsync();
            billingButton.Click += (_, _) => navigation.ShowPage<receptionistBilling>();
            logoutButton.Click += (_, _) => ReceptionUi.LogOut(this);

            findSlotsButton.Click += async (_, _) => await FindSlotsAsync();
            providerComboBox.SelectedIndexChanged += async (_, _) => await LoadProviderHoursAsync();
            typeComboBox.SelectedIndexChanged += (_, _) => ClearSlots();
            appointmentDatePicker.ValueChanged += (_, _) => ClearSlots();
            timeSlotsGrid.CellClick += (_, e) => SetSelectedTimeSlot(e.RowIndex, e.ColumnIndex);
            bookAppointmentButton.Click += async (_, _) => await BookAppointmentAsync();
            clearButton.Click += (_, _) => ClearBooking();

            filterDatePicker.ValueChanged += async (_, _) =>
            {
                if (!suppressFilterEvents) await LoadAppointmentsAsync();
            };
            allDatesCheckBox.CheckedChanged += async (_, _) =>
            {
                filterDatePicker.Enabled = !allDatesCheckBox.Checked;
                if (!suppressFilterEvents) await LoadAppointmentsAsync();
            };
            providerFilterComboBox.SelectedIndexChanged += async (_, _) =>
            {
                if (!suppressFilterEvents) await LoadAppointmentsAsync();
            };

            confirmButton.Click += async (_, _) => await ChangeSelectedStatusAsync("Confirmed");
            cancelAppointmentButton.Click += async (_, _) => await ChangeSelectedStatusAsync("Cancelled");
            checkInButton.Click += async (_, _) => await ChangeSelectedStatusAsync("Checked In");
            rescheduleButton.Click += async (_, _) => await RescheduleSelectedAppointmentAsync();
            viewHistoryButton.Click += (_, _) => ViewSelectedPatientHistory();
            appointmentsGrid.CellFormatting += AppointmentsGrid_CellFormatting;
        }

        private async Task LoadFormAsync()
        {
            try
            {
                var patients = await ReceptionData.SearchPatientsAsync(string.Empty, includeInactive: false);
                var providers = await ReceptionData.GetActiveProvidersAsync();
                var types = await ReceptionData.GetActiveTypesAsync();

                FillCombo(patientComboBox, patients.Cast<object>());
                FillCombo(providerComboBox, providers.Cast<object>());
                FillCombo(typeComboBox, types.Cast<object>());

                suppressFilterEvents = true;
                providerFilterComboBox.Items.Clear();
                providerFilterComboBox.Items.Add(AllProviders);
                providerFilterComboBox.Items.AddRange(providers.Cast<object>().ToArray());
                providerFilterComboBox.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                ReceptionUi.ShowDbError("Patients, providers and appointment types could not be loaded.", ex);
            }
            finally
            {
                suppressFilterEvents = false;
            }

            ClearSlots();
            await LoadAppointmentsAsync();
        }

        private static void FillCombo(ComboBox comboBox, IEnumerable<object> items)
        {
            comboBox.Items.Clear();
            comboBox.Items.AddRange(items.ToArray());
            comboBox.SelectedIndex = comboBox.Items.Count > 0 ? 0 : -1;
        }

        private async Task LoadAppointmentsAsync(int? selectId = null)
        {
            selectId ??= (appointmentsGrid.CurrentRow?.Tag as AppointmentItem)?.Id;
            try
            {
                DateTime? from = allDatesCheckBox.Checked ? null : filterDatePicker.Value.Date;
                DateTime? to = from?.AddDays(1);
                int? providerId = (providerFilterComboBox.SelectedItem as ReceptionData.ProviderItem)?.Id;
                var appointments = await ReceptionData.GetAppointmentsAsync(from, to, providerId);
                var billing = await PatientRecordData.GetBillingByAppointmentAsync(from ?? new DateTime(1900, 1, 1), to ?? new DateTime(9999, 1, 1));

                appointmentsGrid.Rows.Clear();
                foreach (var appointment in appointments)
                {
                    var index = appointmentsGrid.Rows.Add(
                        appointment.Start.ToString("MMM d"),
                        appointment.Start.ToString("h:mm tt"),
                        appointment.PatientName,
                        appointment.ProviderName,
                        appointment.TypeName,
                        appointment.Status,
                        appointment.Status == "Cancelled" && appointment.CancellationReason.Length > 0
                            ? $"{appointment.Reason} (Cancelled: {appointment.CancellationReason})"
                            : appointment.Reason,
                        ShortBilling(billing.GetValueOrDefault(appointment.Id, "-")));
                    appointmentsGrid.Rows[index].Tag = appointment;
                    if (appointment.Id == selectId)
                    {
                        appointmentsGrid.CurrentCell = appointmentsGrid.Rows[index].Cells[0];
                    }
                }

                appointmentsTitleLabel.Text = $"Appointments ({appointments.Count})";
            }
            catch (Exception ex)
            {
                ReceptionUi.ShowDbError("Appointments could not be loaded.", ex);
            }
        }

        private void ClearSlots()
        {
            selectedTimeSlot = null;
            timeSlotsGrid.Rows.Clear();
            if (providerComboBox.SelectedItem is ReceptionData.ProviderItem provider)
            {
                availableSlotsLabel.Text = providerHours is null || providerHoursFor != provider.Id
                    ? "Click \"Find available slots\" to see free times."
                    : ScheduleEditing.DescribeForDate(provider.Name, providerHours, appointmentDatePicker.Value, DateTime.Today.AddDays(365)) +
                      (ScheduleEditing.WorksOn(providerHours, appointmentDatePicker.Value) ? " Click \"Find available slots\" to see free times." : string.Empty);
            }
        }

        // Weekly hours of the selected provider, so the date picker follows the provider's schedule.
        private List<AdminAvailabilityRow>? providerHours;
        private int providerHoursFor;

        /// <summary>
        /// Loads the selected provider's weekly hours, moves the booking date to their next working day
        /// if they do not work on the chosen date, and shows their schedule above the time slots.
        /// </summary>
        private async Task LoadProviderHoursAsync()
        {
            ClearSlots();
            if (providerComboBox.SelectedItem is not ReceptionData.ProviderItem provider)
            {
                return;
            }

            try
            {
                var hours = await AdminData.GetAvailabilityAsync(provider.Id);
                if (providerComboBox.SelectedItem is not ReceptionData.ProviderItem current || current.Id != provider.Id)
                {
                    return; // another provider was selected meanwhile
                }

                providerHours = hours;
                providerHoursFor = provider.Id;
                if (!ScheduleEditing.WorksOn(hours, appointmentDatePicker.Value) &&
                    ScheduleEditing.NextWorkingDay(hours, appointmentDatePicker.Value.Date < DateTime.Today ? DateTime.Today : appointmentDatePicker.Value, DateTime.Today.AddDays(365)) is DateTime next)
                {
                    appointmentDatePicker.Value = next; // ValueChanged refreshes the hint
                }
                ClearSlots();
            }
            catch (Exception ex)
            {
                ReceptionUi.ShowDbError("The provider's working hours could not be loaded.", ex);
            }
        }

        private async Task FindSlotsAsync()
        {
            if (providerComboBox.SelectedItem is not ReceptionData.ProviderItem provider ||
                typeComboBox.SelectedItem is not ReceptionData.TypeItem type)
            {
                MessageBox.Show("Select a provider and an appointment type first.", "Find available slots", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var date = appointmentDatePicker.Value.Date;
            if (date < DateTime.Today)
            {
                MessageBox.Show("Choose today or a future date.", "Find available slots", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (providerHours is not null && providerHoursFor == provider.Id && !ScheduleEditing.WorksOn(providerHours, date))
            {
                ShowSlots(new List<DateTime>());
                availableSlotsLabel.Text = ScheduleEditing.DescribeForDate(provider.Name, providerHours, date, DateTime.Today.AddDays(365));
                return;
            }

            findSlotsButton.Enabled = false;
            try
            {
                var slots = await ReceptionData.GetFreeSlotsAsync(provider.Id, date, type.DurationMinutes);
                ShowSlots(slots);
                availableSlotsLabel.Text = slots.Count > 0
                    ? $"{slots.Count} free slot(s) for {provider.Name} - pick one:"
                    : $"No free slots for {provider.Name} on {date:MMM d}.";
            }
            catch (Exception ex)
            {
                ReceptionUi.ShowDbError("Available slots could not be loaded.", ex);
            }
            finally
            {
                findSlotsButton.Enabled = true;
            }
        }

        private void ShowSlots(List<DateTime> slots)
        {
            selectedTimeSlot = null;
            timeSlotsGrid.Rows.Clear();
            var columns = timeSlotsGrid.Columns.Count;
            for (var i = 0; i < slots.Count; i += columns)
            {
                var rowIndex = timeSlotsGrid.Rows.Add();
                var row = timeSlotsGrid.Rows[rowIndex];
                for (var c = 0; c < columns && i + c < slots.Count; c++)
                {
                    row.Cells[c].Value = slots[i + c].ToString("h:mm tt");
                    row.Cells[c].Tag = slots[i + c];
                }
            }
            timeSlotsGrid.ClearSelection();
            timeSlotsGrid.CurrentCell = null;
        }

        private void SetSelectedTimeSlot(int rowIndex, int columnIndex)
        {
            if (rowIndex < 0 || columnIndex < 0 || rowIndex >= timeSlotsGrid.Rows.Count)
            {
                return;
            }

            var cell = timeSlotsGrid.Rows[rowIndex].Cells[columnIndex];
            if (cell.Tag is not DateTime slot)
            {
                selectedTimeSlot = null;
                timeSlotsGrid.ClearSelection();
                return;
            }

            selectedTimeSlot = slot;
            timeSlotsGrid.ClearSelection();
            cell.Selected = true;
            timeSlotsGrid.CurrentCell = cell;
        }

        private async Task BookAppointmentAsync()
        {
            if (patientComboBox.SelectedItem is not ReceptionData.PatientItem patient ||
                providerComboBox.SelectedItem is not ReceptionData.ProviderItem provider ||
                typeComboBox.SelectedItem is not ReceptionData.TypeItem type ||
                string.IsNullOrWhiteSpace(reasonTextBox.Text) || selectedTimeSlot is not DateTime start)
            {
                MessageBox.Show("Select a patient, provider, appointment type, time slot, and enter a reason.", "Appointment details required", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (UserSession.CurrentUserId is not int userId)
            {
                MessageBox.Show("Booking is recorded under the signed-in staff account. Please sign in with a database (staff) account to book appointments.", "Sign in required", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            bookAppointmentButton.Enabled = false;
            try
            {
                int appointmentId;
                try
                {
                    appointmentId = await ClinicServices.Appointments.BookAsync(
                        new NewAppointment(patient.Id, userId, provider.Id, type.Id, start, reasonTextBox.Text.Trim()),
                        type.DurationMinutes);
                }
                catch (ReceptionData.SlotTakenException ex)
                {
                    MessageBox.Show($"{ex.Message}\n\nThe free slots have been refreshed.", "Slot taken", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    await FindSlotsAsync();
                    return;
                }

                MessageBox.Show($"Appointment requested for {patient.FullName} with {provider.Name} on {start:dddd, MMM d 'at' h:mm tt}.", "Appointment booked", MessageBoxButtons.OK, MessageBoxIcon.Information);
                reasonTextBox.Clear();
                await ShowDateAndReloadAsync(start.Date, appointmentId);
                await FindSlotsAsync();
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message, "Appointment not booked", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                ReceptionUi.ShowDbError("The appointment could not be saved.", ex);
            }
            finally
            {
                bookAppointmentButton.Enabled = true;
            }
        }

        private void ClearBooking()
        {
            reasonTextBox.Clear();
            ClearSlots();
            timeSlotsGrid.ClearSelection();
            if (patientComboBox.Items.Count > 0) patientComboBox.SelectedIndex = 0;
            if (providerComboBox.Items.Count > 0) providerComboBox.SelectedIndex = 0;
            if (typeComboBox.Items.Count > 0) typeComboBox.SelectedIndex = 0;
            appointmentDatePicker.Value = DateTime.Today;
            _ = LoadProviderHoursAsync(); // move to the provider's next working day if needed
        }

        private async Task ChangeSelectedStatusAsync(string status)
        {
            if (appointmentsGrid.CurrentRow?.Tag is not AppointmentItem appointment)
            {
                MessageBox.Show("Select an appointment first.", "No appointment selected", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string[] allowedFrom = status switch
            {
                "Confirmed" => new[] { "Requested" },
                "Checked In" => new[] { "Requested", "Confirmed" },
                "Cancelled" => new[] { "Requested", "Confirmed", "Checked In" },
                _ => Array.Empty<string>()
            };
            if (!allowedFrom.Contains(appointment.Status))
            {
                MessageBox.Show($"A {appointment.Status} appointment cannot be changed to {status}.", "Status not changed", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (status == "Checked In" && appointment.Start.Date != DateTime.Today)
            {
                MessageBox.Show("Patients can only be checked in on the day of their appointment.", "Check in", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string? cancellationReason = null;
            if (status == "Cancelled")
            {
                cancellationReason = ReceptionUi.Prompt(this, "Cancel appointment",
                    $"Cancel {appointment.PatientName}'s appointment on {appointment.Start:MMM d, h:mm tt}?\nReason (optional):");
                if (cancellationReason == null)
                {
                    return;
                }
            }

            // Prevent double submission while the status change is being saved.
            confirmButton.Enabled = false;
            cancelAppointmentButton.Enabled = false;
            checkInButton.Enabled = false;
            try
            {
                await ReceptionData.ChangeStatusAsync(appointment.Id, status, cancellationReason);
            }
            catch (InvalidOperationException ex)
            {
                MessageBox.Show(ex.Message, "Status not changed", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                ReceptionUi.ShowDbError("The appointment status could not be saved.", ex);
                return;
            }
            finally
            {
                confirmButton.Enabled = true;
                cancelAppointmentButton.Enabled = true;
                checkInButton.Enabled = true;
            }

            await LoadAppointmentsAsync(appointment.Id);
        }

        private async Task RescheduleSelectedAppointmentAsync()
        {
            if (appointmentsGrid.CurrentRow?.Tag is not AppointmentItem appointment || selectedTimeSlot is not DateTime newStart)
            {
                MessageBox.Show("Select an appointment and a new time slot first (use \"Find available slots\" for the appointment's provider).", "Reschedule appointment", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (appointment.Status is not ("Requested" or "Confirmed"))
            {
                MessageBox.Show($"Only Requested or Confirmed appointments can be rescheduled. This one is {appointment.Status}.", "Reschedule appointment", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (providerComboBox.SelectedItem is ReceptionData.ProviderItem slotProvider && slotProvider.Id != appointment.ProviderId)
            {
                MessageBox.Show($"The slots shown are for {slotProvider.Name}, but this appointment is with {appointment.ProviderName}. Select {appointment.ProviderName} and find slots again.", "Reschedule appointment", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (MessageBox.Show(
                    $"Move {appointment.PatientName}'s {appointment.TypeName} from {appointment.Start:MMM d, h:mm tt} to {newStart:MMM d, h:mm tt}?\nThe appointment will need to be confirmed again.",
                    "Reschedule appointment", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            {
                return;
            }

            rescheduleButton.Enabled = false;
            try
            {
                if (!await ReceptionData.IsSlotFreeAsync(appointment.ProviderId, newStart, appointment.DurationMinutes, appointment.Id))
                {
                    MessageBox.Show($"{newStart:MMM d, h:mm tt} is not free for a {appointment.DurationMinutes}-minute {appointment.TypeName} with {appointment.ProviderName}.", "Slot not available", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                await ReceptionData.RescheduleAsync(appointment.Id, newStart);
                await ShowDateAndReloadAsync(newStart.Date, appointment.Id);
                await FindSlotsAsync();
            }
            catch (Exception ex)
            {
                ReceptionUi.ShowDbError("The appointment could not be rescheduled.", ex);
            }
            finally
            {
                rescheduleButton.Enabled = true;
            }
        }

        private async Task ShowDateAndReloadAsync(DateTime date, int selectId)
        {
            suppressFilterEvents = true;
            allDatesCheckBox.Checked = false;
            filterDatePicker.Enabled = true;
            filterDatePicker.Value = date;
            suppressFilterEvents = false;
            await LoadAppointmentsAsync(selectId);
        }

        private void ViewSelectedPatientHistory()
        {
            int patientId;
            string patientName;
            if (appointmentsGrid.CurrentRow?.Tag is AppointmentItem selected)
            {
                patientId = selected.PatientId;
                patientName = selected.PatientName;
            }
            else if (patientComboBox.SelectedItem is ReceptionData.PatientItem patient)
            {
                patientId = patient.Id;
                patientName = patient.FullName;
            }
            else
            {
                MessageBox.Show("Select an appointment or a patient first.", "Appointment history", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using var dialog = new AppointmentHistoryDialog(patientId, patientName);
            dialog.ShowDialog(this);
        }

        /// <summary>"INV-0001 - Paid" becomes "Paid" so it fits the narrow list (the history window shows the number).</summary>
        private static string ShortBilling(string label)
        {
            int dash = label.IndexOf(" - ", StringComparison.Ordinal);
            return label.StartsWith("INV-", StringComparison.Ordinal) && dash > 0 ? label[(dash + 3)..] : label;
        }

        private void AppointmentsGrid_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex >= 0 && e.CellStyle != null && e.Value is string billingText &&
                appointmentsGrid.Columns[e.ColumnIndex].Name == "appointmentBillingColumn")
            {
                e.CellStyle.ForeColor = RecordUi.BillingColor(billingText);
                return;
            }

            if (e.ColumnIndex != 5 || e.Value?.ToString() is not string status || e.CellStyle == null)
            {
                return;
            }

            e.CellStyle.ForeColor = StatusColors.For(status);
            e.CellStyle.Font = UiFonts.Bold9;
        }
    }
}

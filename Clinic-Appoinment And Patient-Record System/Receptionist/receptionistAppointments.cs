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

        // Walk-in booking (today only): one button above the time slots, "Now" or "Wait (N in queue)".
        private static readonly Color WalkInColor = Color.FromArgb(0, 150, 136);
        private static readonly Color WalkInSelectedColor = Color.FromArgb(0, 105, 95);
        private readonly Button walkInButton = new()
        {
            Name = "walkInButton",
            Visible = false,
            FlatStyle = FlatStyle.Flat,
            BackColor = WalkInColor,
            ForeColor = Color.White,
            Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
            Cursor = Cursors.Hand,
            UseVisualStyleBackColor = false
        };
        private ReceptionData.WalkInOption? walkInOption;   // shown on the button
        private ReceptionData.WalkInOption? selectedWalkIn; // picked for booking
        private const int WalkInHeight = 34;
        private readonly int gridTop;
        private readonly int gridHeight;

        /// <summary>Set before opening this page (e.g. from the dashboard alert) to start on the pending-requests list.</summary>
        public static bool OpenWithPendingRequests { get; set; }

        /// <summary>Lists every upcoming appointment patients requested online that still needs confirming.</summary>
        private readonly CheckBox pendingCheckBox = new()
        {
            Name = "pendingCheckBox",
            Text = "Pending requests",
            AutoSize = true,
            Anchor = AnchorStyles.Top | AnchorStyles.Right,
            ForeColor = Color.FromArgb(178, 112, 0),
            Font = new Font("Segoe UI", 9F, FontStyle.Bold),
            Cursor = Cursors.Hand
        };

        private const string AllStatuses = "All statuses";

        /// <summary>Shows only appointments with the chosen status ("Requested" also covers older "Awaiting Patient").</summary>
        private readonly ComboBox statusFilterComboBox = new()
        {
            Name = "statusFilterComboBox",
            DropDownStyle = ComboBoxStyle.DropDownList,
            Width = 118
        };

        // Picks up new online requests (and status changes by other staff) without leaving the page.
        private readonly System.Windows.Forms.Timer refreshTimer = new() { Interval = 60_000 };
        private bool isLoadingAppointments;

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

            // "Pending requests" sits at the right end of the list's title row.
            appointmentsPanel.Controls.Add(pendingCheckBox);
            pendingCheckBox.Location = new Point(appointmentsPanel.ClientSize.Width - pendingCheckBox.PreferredSize.Width - 40, appointmentsTitleLabel.Top + 3);
            appointmentsTitleLabel.Width = pendingCheckBox.Left - appointmentsTitleLabel.Left - 8;

            // Status filter sits on the filter row, right of the provider filter.
            statusFilterComboBox.Font = providerFilterComboBox.Font;
            statusFilterComboBox.Items.AddRange(new object[]
            {
                AllStatuses, "Requested", "Confirmed", "Checked In", "In Progress", "Completed", "Cancelled", "No Show"
            });
            statusFilterComboBox.SelectedIndex = 0;
            appointmentsPanel.Controls.Add(statusFilterComboBox);
            statusFilterComboBox.Location = new Point(providerFilterComboBox.Right + 8, providerFilterComboBox.Top);

            // The walk-in button takes the top of the time slot area while it is shown (see ShowWalkIn).
            gridTop = timeSlotsGrid.Top;
            gridHeight = timeSlotsGrid.Height;
            walkInButton.FlatAppearance.BorderSize = 0;
            walkInButton.SetBounds(timeSlotsGrid.Left, timeSlotsGrid.Top, timeSlotsGrid.Width, WalkInHeight);
            walkInButton.Anchor = timeSlotsGrid.Anchor & ~AnchorStyles.Bottom;
            walkInButton.TabIndex = timeSlotsGrid.TabIndex;
            timeSlotsGrid.Parent!.Controls.Add(walkInButton);
            walkInButton.Click += (_, _) => SelectWalkIn();

            WireEvents();
            Load += async (_, _) => await LoadFormAsync();

            VisibleChanged += (_, _) =>
            {
                if (Visible && !IsDisposed) refreshTimer.Start();
                else refreshTimer.Stop();
            };
            refreshTimer.Tick += async (_, _) => { if (Visible && !isLoadingAppointments) await LoadAppointmentsAsync(); };
            FormClosed += (_, _) => refreshTimer.Dispose();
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
            statusFilterComboBox.SelectedIndexChanged += async (_, _) =>
            {
                if (!suppressFilterEvents) await LoadAppointmentsAsync();
            };
            pendingCheckBox.CheckedChanged += async (_, _) =>
            {
                UpdateFilterControls();
                if (!suppressFilterEvents) await LoadAppointmentsAsync();
            };

            confirmButton.Click += async (_, _) => await ChangeSelectedStatusAsync("Confirmed");
            cancelAppointmentButton.Click += async (_, _) => await ChangeSelectedStatusAsync("Cancelled");
            checkInButton.Click += async (_, _) => await ChangeSelectedStatusAsync("Checked In");
            rescheduleButton.Click += async (_, _) => await RescheduleSelectedAppointmentAsync();
            viewHistoryButton.Click += (_, _) => ViewSelectedPatientHistory();
            appointmentsGrid.CellFormatting += AppointmentsGrid_CellFormatting;

            // Grey out the actions that do not apply to the selected appointment.
            appointmentsGrid.SelectionChanged += (_, _) => UpdateActions();
            patientComboBox.SelectedIndexChanged += (_, _) => UpdateActions();
            UpdateActions();
        }

        private bool actionBusy;

        /// <summary>The appointment the user actually selected (null when no row is highlighted).</summary>
        private AppointmentItem? SelectedAppointment =>
            appointmentsGrid.SelectedRows.Count > 0 ? appointmentsGrid.CurrentRow?.Tag as AppointmentItem : null;

        /// <summary>Enables only the buttons that can act on the selected appointment's status.</summary>
        private void UpdateActions()
        {
            var a = SelectedAppointment;
            string status = a?.Status ?? string.Empty;
            // "Awaiting Patient" only exists on older appointments; the front desk confirms them directly.
            confirmButton.Enabled = !actionBusy && status is "Requested" or "Awaiting Patient";
            // Today's appointments, or a front-desk booking for a later day (checked in early, see CheckInEarlyAsync).
            checkInButton.Enabled = !actionBusy && status == "Confirmed" &&
                (a!.Start.Date == DateTime.Today || (a.Start.Date > DateTime.Today && a.BookedByStaff));
            cancelAppointmentButton.Enabled = !actionBusy && status is "Requested" or "Confirmed" or "Awaiting Patient" or "Checked In";
            rescheduleButton.Enabled = !actionBusy && a != null && ReceptionData.CanProposeReschedule(status) && a.Start >= DateTime.Today;
            viewHistoryButton.Enabled = a != null || patientComboBox.SelectedItem is ReceptionData.PatientItem;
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
                if (OpenWithPendingRequests)
                {
                    OpenWithPendingRequests = false;
                    suppressFilterEvents = true;
                    pendingCheckBox.Checked = true;
                }
                UpdateFilterControls();
                suppressFilterEvents = false;
            }

            ClearSlots();
            await LoadAppointmentsAsync();
        }

        /// <summary>
        /// Applies the Status filter (null or "All statuses" = everything; "Requested" includes older "Awaiting Patient")
        /// and orders the list by date and time, with Cancelled appointments at the bottom.
        /// </summary>
        internal static List<ReceptionData.AppointmentItem> ArrangeForList(IEnumerable<ReceptionData.AppointmentItem> appointments, string? status)
        {
            if (status is not null && status != AllStatuses)
            {
                appointments = appointments.Where(a => a.Status == status || (status == "Requested" && a.Status == "Awaiting Patient"));
            }

            return appointments
                .OrderBy(a => a.Status == "Cancelled")
                .ThenBy(a => a.Start)
                .ThenBy(a => a.Id)
                .ToList();
        }

        private static void FillCombo(ComboBox comboBox, IEnumerable<object> items)
        {
            comboBox.Items.Clear();
            comboBox.Items.AddRange(items.ToArray());
            comboBox.SelectedIndex = -1; // start unselected so nobody books the first patient/provider by accident
        }

        /// <summary>The date and provider filters do not apply to the pending-requests list.</summary>
        private void UpdateFilterControls()
        {
            bool pending = pendingCheckBox.Checked;
            allDatesCheckBox.Enabled = !pending;
            providerFilterComboBox.Enabled = !pending;
            statusFilterComboBox.Enabled = !pending;
            filterDatePicker.Enabled = !pending && !allDatesCheckBox.Checked;
        }

        private async Task LoadAppointmentsAsync(int? selectId = null)
        {
            selectId ??= SelectedAppointment?.Id;
            isLoadingAppointments = true;
            try
            {
                bool pendingOnly = pendingCheckBox.Checked;
                DateTime? from = pendingOnly ? DateTime.Today : allDatesCheckBox.Checked ? null : filterDatePicker.Value.Date;
                DateTime? to = pendingOnly ? null : from?.AddDays(1);
                int? providerId = pendingOnly ? null : (providerFilterComboBox.SelectedItem as ReceptionData.ProviderItem)?.Id;
                var appointments = await ReceptionData.GetAppointmentsAsync(from, to, providerId);
                if (pendingOnly)
                {
                    // Requests to confirm (patients' online bookings, plus older "Awaiting Patient" appointments).
                    appointments = appointments.Where(a => a.Status is "Requested" or "Awaiting Patient").ToList();
                }
                appointments = ArrangeForList(appointments, pendingOnly ? null : statusFilterComboBox.SelectedItem as string);
                int pendingCount = await ReceptionData.CountRequestedFromAsync(DateTime.Today);
                if (IsDisposed)
                {
                    return;
                }
                pendingCheckBox.Text = pendingCount > 0 ? $"Pending requests ({pendingCount})" : "Pending requests";
                var billing = await PatientRecordData.GetBillingByAppointmentAsync(from ?? new DateTime(1900, 1, 1), to ?? new DateTime(9999, 1, 1));

                appointmentsGrid.Rows.Clear();
                bool reselected = false;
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
                            : appointment.ClinicMessage.Length > 0
                                ? $"{appointment.Reason} (note to patient: {appointment.ClinicMessage})"
                                : appointment.Reason,
                        ShortBilling(billing.GetValueOrDefault(appointment.Id, "-")));
                    appointmentsGrid.Rows[index].Tag = appointment;
                    if (appointment.Id == selectId)
                    {
                        appointmentsGrid.CurrentCell = appointmentsGrid.Rows[index].Cells[0];
                        reselected = true;
                    }
                }

                // Start with nothing selected (WinForms would highlight the first row), so the actions start grey.
                if (!reselected)
                {
                    appointmentsGrid.ClearSelection();
                    appointmentsGrid.CurrentCell = null;
                }
                UpdateActions();

                appointmentsTitleLabel.Text = pendingOnly
                    ? $"Pending requests to confirm ({appointments.Count})"
                    : $"Appointments ({appointments.Count})";
            }
            catch (Exception ex)
            {
                refreshTimer.Stop(); // don't repeat the error every minute
                ReceptionUi.ShowDbError("Appointments could not be loaded.", ex);
            }
            finally
            {
                isLoadingAppointments = false;
            }
        }

        private void ClearSlots()
        {
            selectedTimeSlot = null;
            timeSlotsGrid.Rows.Clear();
            ShowWalkIn(null);
            if (providerComboBox.SelectedItem is not ReceptionData.ProviderItem provider)
            {
                providerHours = null;
                availableSlotsLabel.Text = "Choose a patient, provider and type first.";
            }
            else
            {
                availableSlotsLabel.Text = providerHours is null || providerHoursFor != provider.Id
                    ? "Click \"Find available slots\" to see free times."
                    : !ScheduleEditing.WorksOn(providerHours, appointmentDatePicker.Value)
                        ? $"Not available on {appointmentDatePicker.Value:ddd, MMM d} - click Find available slots for details."
                        : ScheduleEditing.DescribeForDate(provider.Name, providerHours, appointmentDatePicker.Value, DateTime.Today.AddDays(365));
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
                ShowWalkIn(null);
                availableSlotsLabel.Text = $"Not available on {date:ddd, MMM d}.";
                await OfferNextWorkingDayAsync(provider, date,
                    ScheduleEditing.DescribeForDate(provider.Name, providerHours, date, DateTime.Today.AddDays(365)));
                return;
            }

            bool noFreeSlots = false;
            findSlotsButton.Enabled = false;
            try
            {
                var slots = await ReceptionData.GetFreeSlotsAsync(provider.Id, date, type.DurationMinutes);
                // Walk-ins only for today, while the provider is working (not on break or blocked).
                var walkIn = date == DateTime.Today
                    ? await ReceptionData.GetWalkInOptionAsync(provider.Id)
                    : null;
                ShowSlots(slots);
                ShowWalkIn(walkIn);
                availableSlotsLabel.Text = walkIn is not null
                    ? $"Walk-in: click {walkIn.ButtonText.Split(' ')[0]} to check the patient in (no patient confirmation), est. start ~{walkIn.EstimatedStart:h:mm tt}. Or pick a time:"
                    : slots.Count > 0
                        ? $"{slots.Count} free slot(s) for {provider.Name} - pick one:"
                        : $"No free slots for {provider.Name} on {date:MMM d}.";
                noFreeSlots = walkIn is null && slots.Count == 0;
            }
            catch (Exception ex)
            {
                ReceptionUi.ShowDbError("Available slots could not be loaded.", ex);
            }
            finally
            {
                findSlotsButton.Enabled = true;
            }

            if (noFreeSlots)
            {
                await OfferNextWorkingDayAsync(provider, date, $"No free slots for {provider.Name} on {date:dddd, MMM d}.");
            }
        }

        /// <summary>
        /// Pop-up explaining why no time can be booked on <paramref name="date"/>. When the provider has a later
        /// working day, offers to switch the booking date to it and find slots there.
        /// </summary>
        private async Task OfferNextWorkingDayAsync(ReceptionData.ProviderItem provider, DateTime date, string reason)
        {
            DateTime? next = providerHours is not null && providerHoursFor == provider.Id
                ? ScheduleEditing.NextWorkingDay(providerHours, date.AddDays(1), DateTime.Today.AddDays(365))
                : null;

            if (next is not DateTime nextDay)
            {
                MessageBox.Show(reason, "Provider not available", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (MessageBox.Show($"{reason}\n\nSwitch to {nextDay:dddd, MMM d} and find available slots?",
                    "Provider not available", MessageBoxButtons.YesNo, MessageBoxIcon.Information) != DialogResult.Yes)
            {
                return;
            }

            appointmentDatePicker.Value = nextDay; // ValueChanged clears the old slots
            await FindSlotsAsync();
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
            selectedWalkIn = null; // a fixed time replaces the walk-in choice
            UpdateWalkInLook();
            timeSlotsGrid.ClearSelection();
            cell.Selected = true;
            timeSlotsGrid.CurrentCell = cell;
        }

        /// <summary>Shows the walk-in button ("Now" / "Wait (N in queue)") above the time slots, or hides it (null).</summary>
        private void ShowWalkIn(ReceptionData.WalkInOption? option)
        {
            walkInOption = option;
            selectedWalkIn = null;
            bool show = option is not null;
            walkInButton.Visible = show;
            timeSlotsGrid.Top = show ? gridTop + WalkInHeight + 4 : gridTop;
            timeSlotsGrid.Height = show ? gridHeight - WalkInHeight - 4 : gridHeight;
            UpdateWalkInLook();
        }

        private void SelectWalkIn()
        {
            if (walkInOption is null)
            {
                return;
            }

            selectedWalkIn = walkInOption;
            selectedTimeSlot = null; // the walk-in replaces any fixed time
            timeSlotsGrid.ClearSelection();
            timeSlotsGrid.CurrentCell = null;
            UpdateWalkInLook();
        }

        private void UpdateWalkInLook()
        {
            if (walkInOption is null)
            {
                return;
            }

            bool selected = selectedWalkIn is not null;
            walkInButton.Text = (selected ? "✓ " : string.Empty) + walkInOption.ButtonText;
            walkInButton.BackColor = selected ? WalkInSelectedColor : WalkInColor;
        }

        private async Task BookAppointmentAsync()
        {
            if (new RequiredFields()
                .Check(patientComboBox.SelectedItem is not ReceptionData.PatientItem, "Patient", patientComboBox)
                .Check(providerComboBox.SelectedItem is not ReceptionData.ProviderItem, "Provider", providerComboBox)
                .Check(typeComboBox.SelectedItem is not ReceptionData.TypeItem, "Type", typeComboBox)
                .Check(selectedTimeSlot is null && selectedWalkIn is null, "Time slot (or Now / Wait for a walk-in)", timeSlotsGrid)
                .Check(string.IsNullOrWhiteSpace(reasonTextBox.Text), "Reason", reasonTextBox)
                .ShowIfMissing(this, "Appointment details required"))
            {
                return;
            }

            var patient = (ReceptionData.PatientItem)patientComboBox.SelectedItem!;
            var provider = (ReceptionData.ProviderItem)providerComboBox.SelectedItem!;
            var type = (ReceptionData.TypeItem)typeComboBox.SelectedItem!;

            if (UserSession.CurrentUserId is not int userId)
            {
                MessageBox.Show("Booking is recorded under the signed-in staff account. Please sign in with a database (staff) account to book appointments.", "Sign in required", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (selectedWalkIn is not null)
            {
                await BookWalkInAsync(patient, provider, type, userId);
                return;
            }

            DateTime start = selectedTimeSlot!.Value;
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

                MessageBox.Show($"Appointment booked and confirmed for {patient.FullName} with {provider.Name} on {start:dddd, MMM d 'at' h:mm tt}.\n\nIt will appear for {provider.Name} once the patient is checked in.", "Appointment booked", MessageBoxButtons.OK, MessageBoxIcon.Information);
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

        /// <summary>
        /// Walk-in ("Now" / "Wait"): the patient is at the desk, so the visit is saved as Checked In and goes straight
        /// into the provider's waiting queue. The patient does not need to confirm anything on their Patient pages.
        /// </summary>
        private async Task BookWalkInAsync(ReceptionData.PatientItem patient, ReceptionData.ProviderItem provider, ReceptionData.TypeItem type, int userId)
        {
            bookAppointmentButton.Enabled = false;
            walkInButton.Enabled = false;
            try
            {
                int appointmentId;
                ReceptionData.WalkInOption booked;
                try
                {
                    // The start time is worked out again inside the booking transaction.
                    (appointmentId, booked) = await ClinicServices.Appointments.BookWalkInAsync(
                        new NewAppointment(patient.Id, userId, provider.Id, type.Id, DateTime.Now, reasonTextBox.Text.Trim()),
                        type.DurationMinutes);
                }
                catch (ReceptionData.SlotTakenException ex)
                {
                    MessageBox.Show($"{ex.Message}\n\nThe available times have been refreshed.", "Walk-in not booked", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    await FindSlotsAsync();
                    return;
                }

                await AuditLog.TryLogAsync("Booked walk-in", patient.Id);
                string when = booked.IsNow
                    ? "The provider can see them now."
                    : $"Queue position {booked.QueueCount + 1}, estimated start ~{booked.EstimatedStart:h:mm tt}.";
                MessageBox.Show(
                    $"{patient.FullName} is checked in with {provider.Name} as a walk-in.\n\n{when}\n\nNo confirmation is needed from the patient.",
                    "Walk-in checked in", MessageBoxButtons.OK, MessageBoxIcon.Information);
                reasonTextBox.Clear();
                await ShowDateAndReloadAsync(DateTime.Today, appointmentId);
                await FindSlotsAsync();
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message, "Walk-in not booked", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (InvalidOperationException ex)
            {
                MessageBox.Show(ex.Message, "Walk-in not booked", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                ReceptionUi.ShowDbError("The walk-in could not be saved.", ex);
            }
            finally
            {
                bookAppointmentButton.Enabled = true;
                walkInButton.Enabled = true;
            }
        }

        private void ClearBooking()
        {
            reasonTextBox.Clear();
            ClearSlots();
            timeSlotsGrid.ClearSelection();
            // Back to the blank state the page opens with (nothing pre-selected).
            patientComboBox.SelectedIndex = -1;
            providerComboBox.SelectedIndex = -1;
            typeComboBox.SelectedIndex = -1;
            appointmentDatePicker.Value = DateTime.Today;
            ClearSlots();
        }

        private async Task ChangeSelectedStatusAsync(string status)
        {
            if (SelectedAppointment is not AppointmentItem appointment)
            {
                MessageBox.Show("Select an appointment first.", "No appointment selected", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (status == "Checked In" && appointment.Status is "Requested" or "Awaiting Patient")
            {
                MessageBox.Show("Confirm the appointment before checking the patient in.", "Check in", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string[] allowedFrom = status switch
            {
                "Confirmed" => new[] { "Requested", "Awaiting Patient" },
                "Checked In" => new[] { "Confirmed" },
                "Cancelled" => new[] { "Requested", "Confirmed", "Awaiting Patient", "Checked In" },
                _ => Array.Empty<string>()
            };
            if (!allowedFrom.Contains(appointment.Status))
            {
                MessageBox.Show($"A {appointment.Status} appointment cannot be changed to {status}.", "Status not changed", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (status == "Checked In" && appointment.Start.Date > DateTime.Today && appointment.BookedByStaff)
            {
                // Booked by the front desk for a later day, but the patient is here now: pass them to the provider today.
                await CheckInEarlyAsync(appointment);
                return;
            }

            if (status == "Checked In" && appointment.Start.Date != DateTime.Today)
            {
                MessageBox.Show("Patients can only be checked in on the day of their appointment.", "Check in", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (status == "Checked In" && MessageBox.Show(
                    $"Check in {appointment.PatientName} for the {appointment.Start:h:mm tt} appointment with {appointment.ProviderName}?\n\n" +
                    $"They will be added to {appointment.ProviderName}'s waiting list.",
                    "Check in patient", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            {
                return;
            }

            string? cancellationReason = null;
            if (status == "Cancelled")
            {
                if (MessageBox.Show(
                        $"Are you sure you want to cancel {appointment.PatientName}'s appointment with {appointment.ProviderName} on {appointment.Start:ddd, MMM d 'at' h:mm tt}?\n\n" +
                        "This cannot be undone. The patient will need a new booking.",
                        "Cancel appointment", MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2) != DialogResult.Yes)
                {
                    return;
                }

                cancellationReason = ReceptionUi.Prompt(this, "Cancel appointment",
                    $"Cancel {appointment.PatientName}'s appointment on {appointment.Start:MMM d, h:mm tt}?\nReason (optional):");
                if (cancellationReason == null)
                {
                    return;
                }
            }

            // Prevent double submission while the status change is being saved.
            actionBusy = true;
            UpdateActions();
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
                actionBusy = false;
                UpdateActions();
            }

            await LoadAppointmentsAsync(appointment.Id);
        }

        /// <summary>
        /// Early check-in of a front-desk booking for a later day: after the receptionist agrees, the appointment is moved
        /// to today at the provider's next free place in the queue and checked in, so the provider sees the patient now.
        /// </summary>
        private async Task CheckInEarlyAsync(AppointmentItem appointment)
        {
            actionBusy = true;
            UpdateActions();
            try
            {
                var preview = await ReceptionData.GetWalkInOptionAsync(appointment.ProviderId, appointment.Id);
                if (preview is null)
                {
                    MessageBox.Show(
                        $"{appointment.ProviderName} is not taking patients right now (outside working hours, on a break or a blocked time).\n\n" +
                        $"Check {appointment.PatientName} in on {appointment.Start:dddd, MMMM d} instead.",
                        "Check in", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                string when = preview.IsNow
                    ? "now"
                    : $"~{preview.EstimatedStart:h:mm tt} (queue position {preview.QueueCount + 1})";
                if (MessageBox.Show(
                        $"{appointment.PatientName}'s appointment is on {appointment.Start:ddd, MMM d 'at' h:mm tt}.\n\n" +
                        $"Check them in now and pass them to {appointment.ProviderName}? The appointment will be moved to today, {when}.",
                        "Check in early", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                {
                    return;
                }

                var used = await ReceptionData.CheckInNowAsync(appointment.Id);
                await AuditLog.TryLogAsync("Checked in early", appointment.PatientId);
                MessageBox.Show(
                    $"{appointment.PatientName} is checked in with {appointment.ProviderName}" +
                    (used.IsNow ? " and can be seen now." : $" - queue position {used.QueueCount + 1}, estimated start ~{used.EstimatedStart:h:mm tt}."),
                    "Checked in", MessageBoxButtons.OK, MessageBoxIcon.Information);
                await ShowDateAndReloadAsync(DateTime.Today, appointment.Id);
            }
            catch (InvalidOperationException ex)
            {
                MessageBox.Show(ex.Message, "Check in", MessageBoxButtons.OK, MessageBoxIcon.Information);
                await LoadAppointmentsAsync(appointment.Id);
            }
            catch (ReceptionData.SlotTakenException ex)
            {
                MessageBox.Show(ex.Message, "Check in", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                ReceptionUi.ShowDbError("The patient could not be checked in.", ex);
            }
            finally
            {
                actionBusy = false;
                UpdateActions();
            }
        }

        private async Task RescheduleSelectedAppointmentAsync()
        {
            if (SelectedAppointment is not AppointmentItem appointment)
            {
                MessageBox.Show("Select the appointment to reschedule in the list first.", "Reschedule appointment", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (!ReceptionData.CanProposeReschedule(appointment.Status) || appointment.Start < DateTime.Today)
            {
                MessageBox.Show($"Only upcoming Requested, Confirmed or Awaiting Patient appointments can be rescheduled. This one is {appointment.Status}.", "Reschedule appointment", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using var dialog = new RescheduleProposalDialog(appointment);
            if (dialog.ShowDialog(this) != DialogResult.OK || dialog.SelectedStart is not DateTime newStart)
            {
                return;
            }

            actionBusy = true;
            UpdateActions();
            try
            {
                // The new time is confirmed at once; the patient does not have to accept it.
                await ReceptionData.ProposeRescheduleAsync(appointment.Id, newStart, dialog.Message);
                await AuditLog.TryLogAsync("Rescheduled appointment", appointment.PatientId);

                string note = dialog.Message.Length > 0 ? $"\n\nYour note is shown to the patient in My Appointments." : string.Empty;
                MessageBox.Show(
                    $"{appointment.PatientName}'s appointment was moved to {newStart:dddd, MMM d 'at' h:mm tt} and confirmed.{note}",
                    "Appointment rescheduled", MessageBoxButtons.OK, MessageBoxIcon.Information);

                await ShowDateAndReloadAsync(newStart.Date, appointment.Id);
            }
            catch (ReceptionData.SlotTakenException ex)
            {
                MessageBox.Show(ex.Message, "Slot not available", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (InvalidOperationException ex)
            {
                MessageBox.Show(ex.Message, "Reschedule appointment", MessageBoxButtons.OK, MessageBoxIcon.Information);
                await LoadAppointmentsAsync(appointment.Id);
            }
            catch (Exception ex)
            {
                ReceptionUi.ShowDbError("The appointment could not be rescheduled.", ex);
            }
            finally
            {
                actionBusy = false;
                UpdateActions();
            }
        }

        private async Task ShowDateAndReloadAsync(DateTime date, int selectId)
        {
            suppressFilterEvents = true;
            pendingCheckBox.Checked = false;
            allDatesCheckBox.Checked = false;
            filterDatePicker.Value = date;
            UpdateFilterControls();
            suppressFilterEvents = false;
            await LoadAppointmentsAsync(selectId);
        }

        private void ViewSelectedPatientHistory()
        {
            int patientId;
            string patientName;
            if (SelectedAppointment is AppointmentItem selected)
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

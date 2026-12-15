using System;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Clinic_Appoinment_And_Patient_Record_System.Patients
{
    public partial class patientBookAppointment : Form
    {
        private static readonly Color SlotBorder = Color.FromArgb(200, 210, 222);

        private readonly IFormNavigation navigation;
        private DateTime? selectedSlot;
        private Button? selectedSlotButton;
        private int slotsVersion;
        private bool optionsLoaded;

        public patientBookAppointment()
        {
            InitializeComponent();
            CloseConfirmation.AttachExit(this);
            navigation = new FormNavigationService(this);
            welcomeLabel.Text = UserSession.WelcomeDisplay("Patient");
            PatientUi.AddMyRecordsButton(sidebarPanel, myProfileButton, () => navigation.ShowPage<patientMyRecords>());

            dashboardButton.Click += (_, _) => navigation.ReturnToRoot();
            bookAppointmentButton.Click += (_, _) => Activate();
            myAppointmentsButton.Click += (_, _) => navigation.ShowPage<patientMyAppointments>();
            myProfileButton.Click += (_, _) => navigation.ShowPage<patientProfile>();
            logoutButton.Click += (_, _) => PatientUi.LogOut(this);

            ResetDateRange();
            providerComboBox.SelectedIndexChanged += async (_, _) => await LoadProviderHoursAsync();
            appointmentTypeComboBox.SelectedIndexChanged += async (_, _) => await LoadSlotsAsync();
            appointmentDatePicker.ValueChanged += async (_, _) => await LoadSlotsAsync();
            requestAppointmentButton.Click += RequestAppointmentButton_Click;
            clearButton.Click += async (_, _) => await ClearFormAsync();

            Load += PatientBookAppointment_Load;
        }

        private void ResetDateRange()
        {
            // Patients book from tomorrow (never today or a past date) up to the clinic's
            // "book at most N days ahead" setting. The same rule is enforced again when saving.
            DateTime earliest = ReceptionData.EarliestPatientBookingDate;
            DateTime latest = DateTime.Today.AddDays(Math.Max(1, ClinicSettings.MaxBookingDaysAhead));
            appointmentDatePicker.MinDate = DateTimePicker.MinimumDateTime;
            appointmentDatePicker.MaxDate = latest;
            appointmentDatePicker.MinDate = earliest;
            appointmentDatePicker.Value = earliest;
        }

        private async void PatientBookAppointment_Load(object? sender, EventArgs e)
        {
            try
            {
                var providers = await ReceptionData.GetActiveProvidersAsync();
                var types = await ReceptionData.GetActiveTypesAsync();

                providerComboBox.Items.Clear();
                providerComboBox.Items.AddRange(providers.Cast<object>().ToArray());
                appointmentTypeComboBox.Items.Clear();
                appointmentTypeComboBox.Items.AddRange(types.Cast<object>().ToArray());

                if (providers.Count == 0 || types.Count == 0)
                {
                    statusLabel.Text = "Online booking is not available right now (no active providers or appointment types). Please call the clinic.";
                    requestAppointmentButton.Enabled = false;
                }

                optionsLoaded = true;
                // Provider and type start unselected; the patient picks them before free times are shown.
                await LoadSlotsAsync();
            }
            catch (Exception ex)
            {
                statusLabel.Text = "Booking options could not be loaded.";
                requestAppointmentButton.Enabled = false;
                PatientUi.ShowDbError(this, "Appointment options could not be loaded from the database.", ex);
            }
        }

        // Weekly hours of the selected provider, so the date picker follows the provider's schedule.
        private List<AdminAvailabilityRow>? providerHours;
        private int providerHoursFor;

        /// <summary>Loads the provider's weekly hours and moves the date to their next working day if needed.</summary>
        private async Task LoadProviderHoursAsync()
        {
            if (!optionsLoaded || providerComboBox.SelectedItem is not ReceptionData.ProviderItem provider)
            {
                await LoadSlotsAsync();
                return;
            }

            try
            {
                var hours = await AdminData.GetAvailabilityAsync(provider.Id);
                if (providerComboBox.SelectedItem is not ReceptionData.ProviderItem current || current.Id != provider.Id)
                {
                    return;
                }

                providerHours = hours;
                providerHoursFor = provider.Id;
                if (!ScheduleEditing.WorksOn(hours, appointmentDatePicker.Value) &&
                    ScheduleEditing.NextWorkingDay(hours, appointmentDatePicker.Value, appointmentDatePicker.MaxDate) is DateTime next &&
                    next != appointmentDatePicker.Value.Date)
                {
                    appointmentDatePicker.Value = next; // ValueChanged reloads the free times
                    return;
                }
            }
            catch (Exception ex)
            {
                PatientUi.ShowDbError(this, "The doctor's working hours could not be loaded.", ex);
            }

            await LoadSlotsAsync();
        }

        private string ScheduleHint(ReceptionData.ProviderItem provider, DateTime date) =>
            providerHours is not null && providerHoursFor == provider.Id
                ? ScheduleEditing.DescribeForDate(provider.Name, providerHours, date, appointmentDatePicker.MaxDate) + " "
                : string.Empty;

        private async Task LoadSlotsAsync()
        {
            if (!optionsLoaded)
            {
                return;
            }

            int version = ++slotsVersion;
            ClearSlots();

            if (providerComboBox.SelectedItem is not ReceptionData.ProviderItem provider ||
                appointmentTypeComboBox.SelectedItem is not ReceptionData.TypeItem type)
            {
                slotsInfoLabel.Text = "Choose a provider and an appointment type.";
                return;
            }

            DateTime date = appointmentDatePicker.Value.Date;
            slotsInfoLabel.Text = "Loading free times...";
            try
            {
                var slots = await ReceptionData.GetFreeSlotsAsync(provider.Id, date, type.DurationMinutes);
                if (version != slotsVersion)
                {
                    return; // a newer selection is already loading
                }

                foreach (var slot in slots)
                {
                    var button = new Button
                    {
                        Text = slot.ToString("h:mm tt", CultureInfo.CurrentCulture),
                        Tag = slot,
                        Size = new Size(100, 38),
                        Margin = new Padding(0, 0, 8, 8),
                        FlatStyle = FlatStyle.Flat,
                        BackColor = Color.White,
                        ForeColor = PatientUi.TextColor,
                        Font = UiFonts.Bold9,
                        Cursor = Cursors.Hand
                    };
                    button.FlatAppearance.BorderColor = SlotBorder;
                    button.Click += SlotButton_Click;
                    slotsFlowPanel.Controls.Add(button);
                }

                bool working = providerHours is null || providerHoursFor != provider.Id || ScheduleEditing.WorksOn(providerHours, date);
                slotsInfoLabel.Text = ScheduleHint(provider, date) + (slots.Count == 0
                    ? working ? $"No free times left on {date:dddd, MMM d}. Try another date." : string.Empty
                    : $"{slots.Count} free time(s) on {date:dddd, MMM d} ({type.DurationMinutes} min). Click one to select it.");
            }
            catch (Exception ex)
            {
                if (version == slotsVersion)
                {
                    slotsInfoLabel.Text = "Free times could not be loaded.";
                    PatientUi.ShowDbError(this, "Free times could not be loaded.", ex);
                }
            }
        }

        private void ClearSlots()
        {
            selectedSlot = null;
            selectedSlotButton = null;
            foreach (Control control in slotsFlowPanel.Controls.Cast<Control>().ToList())
            {
                control.Dispose();
            }
            slotsFlowPanel.Controls.Clear();
        }

        private void SlotButton_Click(object? sender, EventArgs e)
        {
            if (sender is not Button { Tag: DateTime slot } button)
            {
                return;
            }

            if (selectedSlotButton != null)
            {
                selectedSlotButton.BackColor = Color.White;
                selectedSlotButton.ForeColor = PatientUi.TextColor;
            }

            selectedSlotButton = button;
            selectedSlot = slot;
            button.BackColor = PatientUi.PrimaryColor;
            button.ForeColor = Color.White;
            statusLabel.Text = $"Selected: {slot:dddd, MMMM d, yyyy} at {slot:h:mm tt}.";
        }

        private async Task ClearFormAsync()
        {
            reasonTextBox.Clear();
            ResetDateRange();
            // Back to the blank state the page opens with (nothing pre-selected).
            providerComboBox.SelectedIndex = -1;
            appointmentTypeComboBox.SelectedIndex = -1;
            statusLabel.Text = "Choose a provider, type and date, then pick a free time on the right.";
            await LoadSlotsAsync(); // shows "Choose a provider and an appointment type." and no times
        }

        private async void RequestAppointmentButton_Click(object? sender, EventArgs e)
        {
            if (PatientUi.RequirePatient(this) is not { } patient)
            {
                return;
            }

            if (new RequiredFields()
                .Check(providerComboBox.SelectedItem is not ReceptionData.ProviderItem, "Provider", providerComboBox)
                .Check(appointmentTypeComboBox.SelectedItem is not ReceptionData.TypeItem, "Appointment type", appointmentTypeComboBox)
                .Check(selectedSlot is null, "Time (pick one of the free times on the right)", slotsFlowPanel)
                .ShowIfMissing(this, "Appointment details required"))
            {
                return;
            }

            var provider = (ReceptionData.ProviderItem)providerComboBox.SelectedItem!;
            var type = (ReceptionData.TypeItem)appointmentTypeComboBox.SelectedItem!;
            DateTime start = selectedSlot!.Value;

            if (MessageBox.Show(
                    this,
                    $"Request a {type.Name} with {provider.Name} on {start:dddd, MMMM d, yyyy} at {start:h:mm tt}?",
                    "Confirm request",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question) != DialogResult.Yes)
            {
                return;
            }

            requestAppointmentButton.Enabled = false;
            clearButton.Enabled = false;
            UseWaitCursor = true;
            try
            {
                // The slot is re-checked and the booking saved in one database transaction,
                // so another patient who took the time since the list was loaded is detected here.
                try
                {
                    await ClinicServices.Appointments.BookAsync(new NewAppointment(
                        patient.PatientId,
                        patient.UserId,
                        provider.Id,
                        type.Id,
                        start,
                        reasonTextBox.Text.Trim()), type.DurationMinutes);
                }
                catch (ReceptionData.SlotTakenException ex)
                {
                    MessageBox.Show(this, $"{ex.Message}", "Time no longer available", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    await LoadSlotsAsync();
                    return;
                }

                MessageBox.Show(
                    this,
                    $"Your request for {start:dddd, MMMM d} at {start:h:mm tt} was sent.\n\nThe clinic will confirm it. You can follow its status under My Appointments.",
                    "Request submitted",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                await ClearFormAsync();
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(this, ex.Message, "Check the appointment", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                PatientUi.ShowDbError(this, "The appointment request could not be saved.", ex);
            }
            finally
            {
                requestAppointmentButton.Enabled = true;
                clearButton.Enabled = true;
                UseWaitCursor = false;
            }
        }
    }
}

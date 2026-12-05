using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using Clinic_Appoinment_And_Patient_Record_System.Admin;

namespace Clinic_Appoinment_And_Patient_Record_System.Receptionist
{
    public partial class receptionistAppointments : Form
    {
        private readonly IFormNavigation navigation;
        private readonly List<AppointmentRecord> appointments = new();
        private string? selectedTimeSlot;

        public receptionistAppointments()
        {
            InitializeComponent();
            navigation = new FormNavigationService(this);
            dateLabel.Text = DateTime.Now.ToString("dddd, MMMM d, yyyy\nh:mm tt");

            patientComboBox.Items.AddRange(new object[]
            {
                "P-2026-0004 - Garcia, Pedro",
                "P-2026-0001 - Cruz, Maria",
                "P-2026-0002 - Dela Cruz, Juan",
                "P-2026-0003 - Navarro, Teresa"
            });
            patientComboBox.SelectedIndex = 0;
            providerComboBox.Items.AddRange(new object[]
            {
                "Dr. Ana Reyes (General Medicine)",
                "Dr. Carla Mendoza (Dermatology)"
            });
            providerComboBox.SelectedIndex = 0;
            typeComboBox.Items.AddRange(new object[]
            {
                "General Consultation (30 min)",
                "Follow-up (15 min)",
                "Skin Consultation (30 min)"
            });
            typeComboBox.SelectedIndex = 0;
            providerFilterComboBox.Items.AddRange(new object[]
            {
                "All providers",
                "Dr. Ana Reyes",
                "Dr. Carla Mendoza"
            });
            providerFilterComboBox.SelectedIndex = 0;
            appointmentDatePicker.Value = new DateTime(2026, 12, 4);
            filterDatePicker.Value = new DateTime(2026, 12, 3);

            AddTimeSlots();
            AddSampleAppointments();
            WireEvents();
            SetSelectedTimeSlot(1, 1);
            RefreshAppointmentsGrid();
        }

        private void WireEvents()
        {
            dashboardButton.Click += (_, _) => navigation.ReturnToRoot();
            patientsButton.Click += (_, _) => navigation.ShowPage<receptionistPatients>();
            appointmentsButton.Click += (_, _) => { };
            billingButton.Click += (_, _) => navigation.ShowPage<receptionistBilling>();
            logoutButton.Click += (_, _) => Close();

            findSlotsButton.Click += (_, _) =>
                availableSlotsLabel.Text = $"26 free slot(s) for {GetProviderName(providerComboBox.Text)} - pick one:";
            timeSlotsGrid.CellClick += (_, e) => SetSelectedTimeSlot(e.RowIndex, e.ColumnIndex);
            bookAppointmentButton.Click += (_, _) => BookAppointment();
            clearButton.Click += (_, _) => ClearBooking();
            filterDatePicker.ValueChanged += (_, _) => RefreshAppointmentsGrid();
            allDatesCheckBox.CheckedChanged += (_, _) =>
            {
                filterDatePicker.Enabled = !allDatesCheckBox.Checked;
                RefreshAppointmentsGrid();
            };
            providerFilterComboBox.SelectedIndexChanged += (_, _) => RefreshAppointmentsGrid();

            confirmButton.Click += (_, _) => SetSelectedAppointmentStatus("Confirmed");
            cancelAppointmentButton.Click += (_, _) => SetSelectedAppointmentStatus("Cancelled");
            checkInButton.Click += (_, _) => SetSelectedAppointmentStatus("Checked In");
            rescheduleButton.Click += (_, _) => RescheduleSelectedAppointment();
            viewHistoryButton.Click += (_, _) => ViewSelectedPatientHistory();
            appointmentsGrid.CellFormatting += AppointmentsGrid_CellFormatting;
        }

        private void AddTimeSlots()
        {
            timeSlotsGrid.Rows.Add("9:00 AM", "9:15 AM", "9:30 AM");
            timeSlotsGrid.Rows.Add("9:45 AM", "10:00 AM", "10:15 AM");
            timeSlotsGrid.Rows.Add("10:30 AM", "10:45 AM", "11:00 AM");
            timeSlotsGrid.Rows.Add("11:15 AM", "1:00 PM", "1:15 PM");
        }

        private void AddSampleAppointments()
        {
            var date = new DateTime(2026, 12, 3);
            appointments.Add(new AppointmentRecord(date, "9:00 AM", "Cruz, Maria", "Dr. Ana Reyes", "General Consult.", "Completed", "Cough"));
            appointments.Add(new AppointmentRecord(date, "9:30 AM", "Dela Cruz, Juan", "Dr. Ana Reyes", "Follow-up", "Checked In", "Diabetes f/u"));
            appointments.Add(new AppointmentRecord(date, "10:00 AM", "Navarro, Teresa", "Dr. Ana Reyes", "General Consult.", "Confirmed", "Joint pain"));
            appointments.Add(new AppointmentRecord(date, "11:00 AM", "Garcia, Pedro", "Dr. Carla Mendoza", "Skin Consult.", "Confirmed", "Skin rash"));
            appointments.Add(new AppointmentRecord(date, "2:00 PM", "Garcia, Pedro", "Dr. Ana Reyes", "General Consult.", "Confirmed", "Fever"));
            appointments.Add(new AppointmentRecord(date, "3:00 PM", "Cruz, Maria", "Dr. Ana Reyes", "Follow-up", "Requested", "BP check"));
        }

        private void RefreshAppointmentsGrid()
        {
            appointmentsGrid.Rows.Clear();
            var selectedProvider = providerFilterComboBox.SelectedItem?.ToString() ?? "All providers";
            foreach (var appointment in appointments)
            {
                if (!allDatesCheckBox.Checked && appointment.Date.Date != filterDatePicker.Value.Date)
                {
                    continue;
                }
                if (selectedProvider != "All providers" && appointment.Provider != selectedProvider)
                {
                    continue;
                }

                var index = appointmentsGrid.Rows.Add(
                    appointment.Date.ToString("MMM d"), appointment.Time, appointment.Patient,
                    appointment.Provider, appointment.Type, appointment.Status, appointment.Reason);
                appointmentsGrid.Rows[index].Tag = appointment;
            }
        }

        private void SetSelectedTimeSlot(int rowIndex, int columnIndex)
        {
            if (rowIndex < 0 || columnIndex < 0 || rowIndex >= timeSlotsGrid.Rows.Count)
            {
                return;
            }

            selectedTimeSlot = timeSlotsGrid.Rows[rowIndex].Cells[columnIndex].Value?.ToString();
            timeSlotsGrid.ClearSelection();
            timeSlotsGrid.Rows[rowIndex].Cells[columnIndex].Selected = true;
            timeSlotsGrid.CurrentCell = timeSlotsGrid.Rows[rowIndex].Cells[columnIndex];
        }

        private void BookAppointment()
        {
            if (patientComboBox.SelectedItem == null || providerComboBox.SelectedItem == null || typeComboBox.SelectedItem == null ||
                string.IsNullOrWhiteSpace(reasonTextBox.Text) || string.IsNullOrWhiteSpace(selectedTimeSlot))
            {
                MessageBox.Show("Select a patient, provider, appointment type, time slot, and enter a reason.", "Appointment details required", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var patient = patientComboBox.Text;
            var patientSeparator = patient.IndexOf(" - ", StringComparison.Ordinal);
            patient = patientSeparator >= 0 ? patient[(patientSeparator + 3)..] : patient;
            var provider = GetProviderName(providerComboBox.Text);
            var type = typeComboBox.Text.Split(" (", StringSplitOptions.None)[0];
            appointments.Insert(0, new AppointmentRecord(appointmentDatePicker.Value.Date, selectedTimeSlot, patient, provider, type, "Requested", reasonTextBox.Text.Trim()));
            allDatesCheckBox.Checked = false;
            filterDatePicker.Value = appointmentDatePicker.Value.Date;
            RefreshAppointmentsGrid();
        }

        private void ClearBooking()
        {
            reasonTextBox.Clear();
            selectedTimeSlot = null;
            timeSlotsGrid.ClearSelection();
            patientComboBox.SelectedIndex = 0;
            providerComboBox.SelectedIndex = 0;
            typeComboBox.SelectedIndex = 0;
        }

        private void SetSelectedAppointmentStatus(string status)
        {
            if (appointmentsGrid.CurrentRow?.Tag is not AppointmentRecord appointment)
            {
                return;
            }

            appointment.Status = status;
            RefreshAppointmentsGrid();
        }

        private void RescheduleSelectedAppointment()
        {
            if (appointmentsGrid.CurrentRow?.Tag is not AppointmentRecord appointment || string.IsNullOrWhiteSpace(selectedTimeSlot))
            {
                MessageBox.Show("Select an appointment and a new time slot first.", "Reschedule appointment", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            appointment.Date = appointmentDatePicker.Value.Date;
            appointment.Time = selectedTimeSlot;
            appointment.Status = "Requested";
            allDatesCheckBox.Checked = false;
            filterDatePicker.Value = appointment.Date;
            RefreshAppointmentsGrid();
        }

        private void ViewSelectedPatientHistory()
        {
            if (appointmentsGrid.CurrentRow?.Tag is not AppointmentRecord selectedAppointment)
            {
                return;
            }

            var history = appointments.FindAll(item => item.Patient == selectedAppointment.Patient);
            var summary = string.Join(Environment.NewLine, history.ConvertAll(item => $"{item.Date:MMM d} {item.Time} - {item.Type} ({item.Status})"));
            MessageBox.Show(summary, $"Appointment history: {selectedAppointment.Patient}", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private static void AppointmentsGrid_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.ColumnIndex != 5 || e.Value?.ToString() is not string status)
            {
                return;
            }

            e.CellStyle.ForeColor = status switch
            {
                "Completed" => Color.FromArgb(48, 125, 62),
                "Checked In" => Color.FromArgb(47, 127, 185),
                "Confirmed" => Color.FromArgb(0, 130, 120),
                "Requested" => Color.FromArgb(218, 145, 0),
                "Cancelled" => Color.FromArgb(190, 43, 43),
                _ => e.CellStyle.ForeColor
            };
            e.CellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        }

        private static string GetProviderName(string provider)
        {
            var separator = provider.IndexOf(" (", StringComparison.Ordinal);
            return separator >= 0 ? provider[..separator] : provider;
        }

        private sealed class AppointmentRecord(DateTime date, string time, string patient, string provider, string type, string status, string reason)
        {
            public DateTime Date { get; set; } = date;
            public string Time { get; set; } = time;
            public string Patient { get; set; } = patient;
            public string Provider { get; set; } = provider;
            public string Type { get; set; } = type;
            public string Status { get; set; } = status;
            public string Reason { get; set; } = reason;
        }

        private void sidebarPanel_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}

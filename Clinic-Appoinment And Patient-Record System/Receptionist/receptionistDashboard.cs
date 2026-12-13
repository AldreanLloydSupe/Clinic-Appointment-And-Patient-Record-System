using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using Clinic_Appoinment_And_Patient_Record_System.Admin;

namespace Clinic_Appoinment_And_Patient_Record_System.Receptionist
{
    public partial class receptionistDashboard : Form
    {
        private readonly IFormNavigation navigation;
        private bool isLoading;

        public receptionistDashboard()
        {
            InitializeComponent();
            CloseConfirmation.AttachExit(this);
            UiLayout.UseVisualTabOrder(this);
            navigation = new FormNavigationService(this);
            dateLabel.Text = DateTime.Now.ToString("dddd, MMMM d, yyyy\nh:mm tt");
            ReceptionUi.ApplyUser(userLabel);
            ConfigureGrids();
            ConfigureResponsiveLayout();

            dashboardButton.Click += async (_, _) => { navigation.ReturnToRoot(); await LoadDashboardAsync(); };
            patientsButton.Click += (_, _) => navigation.ShowPage<receptionistPatients>();
            appointmentsButton.Click += (_, _) => navigation.ShowPage<receptionistAppointments>();
            billingButton.Click += (_, _) => navigation.ShowPage<receptionistBilling>();
            logoutButton.Click += (_, _) => ReceptionUi.LogOut(this);
            checkInButton.Click += async (_, _) => await SetSelectedAppointmentStatusAsync("Checked In");
            noShowButton.Click += async (_, _) => await SetSelectedAppointmentStatusAsync("No Show");
            refreshButton.Click += async (_, _) => await LoadDashboardAsync();

            Load += async (_, _) => await LoadDashboardAsync();
            // Refresh whenever the dashboard is shown again after visiting another receptionist page.
            VisibleChanged += async (_, _) =>
            {
                if (Visible && IsHandleCreated && !IsDisposed)
                {
                    await LoadDashboardAsync();
                }
            };
        }

        /// <summary>
        /// The designer places the cards and panels at fixed positions, which left large empty
        /// areas when the window is maximized. Stretch them to the available space instead.
        /// </summary>
        private void ConfigureResponsiveLayout()
        {
            foreach (var grid in new[] { scheduleGrid, providerQueueGrid })
            {
                grid.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            }
            foreach (var button in new Control[] { checkInButton, noShowButton, refreshButton })
            {
                button.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            }
            alertLabel.Dock = DockStyle.Fill;

            contentPanel.Resize += (_, _) => LayoutContent();
            LayoutContent();
        }

        private void LayoutContent()
        {
            const int margin = 20;
            const int gap = 15;
            int width = contentPanel.ClientSize.Width - 2 * margin;
            int height = contentPanel.ClientSize.Height;
            if (width < 400 || height < 300)
            {
                return;
            }

            var cards = new Control[] { appointmentsCard, waitingCard, consultationCard, completedCard };
            int cardWidth = (width - gap * (cards.Length - 1)) / cards.Length;
            for (var i = 0; i < cards.Length; i++)
            {
                cards[i].SetBounds(margin + i * (cardWidth + gap), margin, cardWidth, cards[i].Height);
            }

            int alertTop = margin + appointmentsCard.Height + 12;
            alertPanel.SetBounds(margin, alertTop, width, alertPanel.Height);

            int panelsTop = alertTop + alertPanel.Height + 27;
            int panelsHeight = Math.Max(250, height - panelsTop - margin);
            int scheduleWidth = (int)((width - gap) * 0.55);
            schedulePanel.SetBounds(margin, panelsTop, scheduleWidth, panelsHeight);
            queuePanel.SetBounds(margin + scheduleWidth + gap, panelsTop, width - scheduleWidth - gap, panelsHeight);
        }

        private void ConfigureGrids()
        {
            string[] scheduleHeaders = { "Time", "Patient", "Provider", "Type", "Status" };
            for (var i = 0; i < scheduleGrid.Columns.Count && i < scheduleHeaders.Length; i++)
            {
                scheduleGrid.Columns[i].HeaderText = scheduleHeaders[i];
            }
            scheduleGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            scheduleGrid.ReadOnly = true;
            scheduleGrid.MultiSelect = false;

            string[] queueHeaders = { "Provider", "Booked", "Waiting", "Consult", "Done", "Next" };
            float[] queueWeights = { 22, 16, 17, 16, 13, 18 };
            providerQueueGrid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            providerQueueGrid.DefaultCellStyle.Font = new Font("Segoe UI", 9F);
            for (var i = 0; i < providerQueueGrid.Columns.Count && i < queueHeaders.Length; i++)
            {
                providerQueueGrid.Columns[i].HeaderText = queueHeaders[i];
                providerQueueGrid.Columns[i].FillWeight = queueWeights[i];
                providerQueueGrid.Columns[i].MinimumWidth = 40;
            }
            providerQueueGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            // Let narrow headers wrap onto two lines instead of being cut off ("Boo...", "Wait...").
            providerQueueGrid.ColumnHeadersDefaultCellStyle.WrapMode = DataGridViewTriState.True;
            providerQueueGrid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            providerQueueGrid.ReadOnly = true;
        }

        private async Task LoadDashboardAsync()
        {
            if (isLoading)
            {
                return;
            }

            isLoading = true;
            UseWaitCursor = true;
            try
            {
                dateLabel.Text = DateTime.Now.ToString("dddd, MMMM d, yyyy\nh:mm tt");
                var today = DateTime.Today;
                var selectedId = scheduleGrid.CurrentRow?.Tag as int?;

                var appointments = await ReceptionData.GetAppointmentsAsync(today, today.AddDays(1));
                var providers = await ReceptionData.GetActiveProvidersAsync();
                var requested = await ReceptionData.CountRequestedFromAsync(today);
                if (IsDisposed)
                {
                    return; // closed (e.g. logged out) while loading
                }

                appointmentsValue.Text = appointments.Count(a => a.Status != "Cancelled").ToString();
                waitingValue.Text = appointments.Count(a => a.Status == "Checked In").ToString();
                consultationValue.Text = appointments.Count(a => a.Status == "In Progress").ToString();
                completedValue.Text = appointments.Count(a => a.Status == "Completed").ToString();

                FillSchedule(appointments, selectedId);
                FillProviderQueue(appointments, providers);
                UpdateAlert(appointments, requested);
            }
            catch (Exception ex)
            {
                if (!IsDisposed && UserSession.Current != null)
                {
                    ReceptionUi.ShowDbError("Today's schedule could not be loaded.", ex);
                }
            }
            finally
            {
                if (!IsDisposed) UseWaitCursor = false;
                isLoading = false;
            }
        }

        private void FillSchedule(List<ReceptionData.AppointmentItem> appointments, int? selectedId)
        {
            scheduleGrid.Rows.Clear();
            foreach (var appointment in appointments)
            {
                var index = scheduleGrid.Rows.Add(
                    appointment.Start.ToString("h:mm tt"),
                    appointment.PatientName,
                    appointment.ProviderName,
                    appointment.TypeName,
                    appointment.Status);
                scheduleGrid.Rows[index].Tag = appointment.Id;
                if (appointment.Id == selectedId)
                {
                    scheduleGrid.CurrentCell = scheduleGrid.Rows[index].Cells[0];
                }
            }

            ApplyStatusColors(scheduleGrid);
        }

        private void FillProviderQueue(List<ReceptionData.AppointmentItem> appointments, List<ReceptionData.ProviderItem> providers)
        {
            providerQueueGrid.Rows.Clear();

            // Active providers plus any provider who has appointments today.
            var providerRows = providers.Select(p => (p.Id, p.Name)).ToList();
            foreach (var extra in appointments.Select(a => (Id: a.ProviderId, Name: a.ProviderName)).Distinct())
            {
                if (providerRows.All(p => p.Id != extra.Id))
                {
                    providerRows.Add(extra);
                }
            }

            foreach (var provider in providerRows)
            {
                var mine = appointments.Where(a => a.ProviderId == provider.Id).ToList();
                var next = mine
                    .Where(a => a.Status == "Checked In")
                    .OrderBy(a => a.ArrivalTime ?? a.Start)
                    .FirstOrDefault()
                    ?? mine.Where(a => a.Status is "Confirmed" or "Requested" && a.Start >= DateTime.Now.AddMinutes(-15))
                        .OrderBy(a => a.Start)
                        .FirstOrDefault();

                providerQueueGrid.Rows.Add(
                    provider.Name,
                    mine.Count(a => a.Status != "Cancelled"),
                    mine.Count(a => a.Status == "Checked In"),
                    mine.Count(a => a.Status == "In Progress"),
                    mine.Count(a => a.Status == "Completed"),
                    next == null ? "-" : $"{next.Start:h:mm tt} {next.PatientName}");
            }
        }

        private void UpdateAlert(List<ReceptionData.AppointmentItem> appointments, int requested)
        {
            var late = appointments.Count(a => a.Status == "Confirmed" && a.ArrivalTime == null && a.Start < DateTime.Now.AddMinutes(-15));
            var messages = new List<string>();
            if (requested > 0)
            {
                messages.Add($"{requested} requested appointment(s) need confirmation.");
            }
            if (late > 0)
            {
                messages.Add($"{late} confirmed patient(s) are running late (over 15 min). Contact them or mark as no-show.");
            }

            alertPanel.BackColor = messages.Count > 0 ? Color.FromArgb(255, 232, 235) : Color.FromArgb(226, 244, 233);
            alertLabel.ForeColor = messages.Count > 0 ? Color.FromArgb(188, 54, 57) : Color.FromArgb(48, 125, 62);
            alertLabel.Text = messages.Count > 0
                ? "▲ " + string.Join("   ", messages)
                : "No appointments need attention right now.";
        }

        private async Task SetSelectedAppointmentStatusAsync(string status)
        {
            if (scheduleGrid.CurrentRow?.Tag is not int appointmentId)
            {
                MessageBox.Show("Select an appointment in today's schedule first.", "No appointment selected", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var currentStatus = scheduleGrid.CurrentRow.Cells[4].Value?.ToString() ?? string.Empty;
            if (currentStatus is not ("Requested" or "Confirmed"))
            {
                MessageBox.Show($"Only Requested or Confirmed appointments can be marked as {status}. This appointment is {currentStatus}.", "Status not changed", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            // Prevent double submission while the status change is being saved.
            checkInButton.Enabled = false;
            noShowButton.Enabled = false;
            try
            {
                await ReceptionData.ChangeStatusAsync(appointmentId, status);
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
                checkInButton.Enabled = true;
                noShowButton.Enabled = true;
            }

            await LoadDashboardAsync();
        }

        private static void ApplyStatusColors(DataGridView grid)
        {
            foreach (DataGridViewRow row in grid.Rows)
            {
                foreach (DataGridViewCell cell in row.Cells)
                {
                    var color = cell.Value?.ToString() switch
                    {
                        "Completed" => Color.FromArgb(48, 125, 62),
                        "In Progress" => Color.FromArgb(112, 47, 145),
                        "Requested" => Color.FromArgb(218, 145, 0),
                        "Confirmed" or "Checked In" => Color.FromArgb(0, 130, 120),
                        "Cancelled" or "No Show" => Color.FromArgb(190, 43, 43),
                        _ => Color.Empty
                    };

                    if (color != Color.Empty)
                    {
                        cell.Style.ForeColor = color;
                        cell.Style.Font = UiFonts.Bold9;
                    }
                }
            }
        }
    }
}

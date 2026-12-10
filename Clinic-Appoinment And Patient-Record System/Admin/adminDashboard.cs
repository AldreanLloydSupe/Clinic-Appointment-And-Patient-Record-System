using System;
using System.Windows.Forms;
using Clinic_Appoinment_And_Patient_Record_System;

namespace Clinic_Appoinment_And_Patient_Record_System.Admin
{
    public partial class adminDashboard : Form
    {
        private readonly IFormNavigation navigation;
        private bool isLoading;

        public adminDashboard()
        {
            InitializeComponent();
            CloseConfirmation.AttachExit(this);
            AdminUi.InitializePage(this, adminNameLabel, roleLabel, dateLabel);
            navigation = new FormNavigationService(this);

            dashboardButton.Click += DashboardButton_Click;
            usersButton.Click += UsersButton_Click;
            providersButton.Click += ProvidersButton_Click;
            settingsButton.Click += SettingsButton_Click;
            reportsButton.Click += ReportsButton_Click;
            accessLogButton.Click += AccessLogButton_Click;
            logoutButton.Click += LogoutButton_Click;
            viewReportButton.Click += ReportsButton_Click;

            // The dashboard is hidden while other admin pages are open and shown again afterwards,
            // so refresh every time it becomes visible (this also covers the first Load).
            VisibleChanged += async (_, _) =>
            {
                if (Visible)
                {
                    await LoadDashboardAsync();
                }
            };
        }

        private async System.Threading.Tasks.Task LoadDashboardAsync()
        {
            if (isLoading)
            {
                return;
            }

            isLoading = true;
            UseWaitCursor = true;
            try
            {
                DateTime today = DateTime.Today;
                dateLabel.Text = DateTime.Now.ToString("dddd, MMMM d, yyyy\r\nh:mm tt");

                var summary = await AdminData.GetDashboardSummaryAsync(today);
                activeUsersCountLabel.Text = summary.ActiveUsers.ToString();
                activeProvidersCountLabel.Text = summary.ActiveProviders.ToString();
                registeredPatientsCountLabel.Text = summary.RegisteredPatients.ToString();
                todaysAppointmentsCountLabel.Text = summary.TodaysAppointments.ToString();
                alertLabel.Text = summary.PendingRequests switch
                {
                    0 => "ℹ No appointment requests are waiting for confirmation.",
                    1 => "ℹ 1 appointment request is waiting for confirmation.",
                    _ => $"ℹ {summary.PendingRequests} appointment requests are waiting for confirmation."
                };

                var providerRows = await AdminData.GetProviderStatusForDayAsync(today);
                providerStatusGrid.Rows.Clear();
                foreach (var row in providerRows)
                {
                    providerStatusGrid.Rows.Add(row.Provider, row.Confirmed, row.CheckedIn, row.InProgress, row.Completed, row.Cancelled, row.NoShow);
                }

                var activity = await AdminData.GetRecentActivityAsync(20);
                recentActivityGrid.Rows.Clear();
                foreach (var item in activity)
                {
                    recentActivityGrid.Rows.Add(FormatWhen(item.When), item.User, item.Action);
                }
            }
            catch (Exception ex)
            {
                alertLabel.Text = "ℹ Dashboard data could not be loaded from the database.";
                MessageBox.Show(
                    $"The dashboard data could not be loaded.\n\n{ex.Message}",
                    "Database unavailable",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
            finally
            {
                UseWaitCursor = false;
                isLoading = false;
            }
        }

        private static string FormatWhen(DateTime when)
        {
            if (when.Date == DateTime.Today)
            {
                return when.ToString("h:mm tt");
            }

            return when.Date == DateTime.Today.AddDays(-1)
                ? $"Yesterday {when:h:mm tt}"
                : when.ToString("MMM d, h:mm tt");
        }

        private async void DashboardButton_Click(object? sender, EventArgs e)
        {
            Activate();
            await LoadDashboardAsync();
        }

        private void UsersButton_Click(object? sender, EventArgs e)
        {
            navigation.ShowPage<adminUsers>();
        }

        private void ProvidersButton_Click(object? sender, EventArgs e)
        {
            navigation.ShowPage<adminProviders>();
        }

        private void SettingsButton_Click(object? sender, EventArgs e)
        {
            navigation.ShowPage<adminSettings>();
        }

        private void ReportsButton_Click(object? sender, EventArgs e)
        {
            navigation.ShowPage<adminReports>();
        }

        private void AccessLogButton_Click(object? sender, EventArgs e)
        {
            navigation.ShowPage<adminAccessLog>();
        }

        private void LogoutButton_Click(object? sender, EventArgs e)
        {
            AdminUi.LogOut(this);
        }
    }
}

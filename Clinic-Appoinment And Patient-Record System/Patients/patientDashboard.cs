using System;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Clinic_Appoinment_And_Patient_Record_System.Patients
{
    public partial class patientDashboard : Form
    {
        private readonly IFormNavigation navigation;
        private bool isLoading;
        private System.Drawing.Color? nextDefaultColor;

        public patientDashboard()
        {
            InitializeComponent();
            CloseConfirmation.AttachExit(this);
            navigation = new FormNavigationService(this);
            welcomeLabel.Text = UserSession.WelcomeDisplay("Patient");
            PatientUi.AddMyRecordsButton(sidebarPanel, myProfileButton, () => navigation.ShowPage<patientMyRecords>());

            dashboardButton.Click += async (_, _) => await LoadDashboardAsync();
            bookAppointmentButton.Click += (_, _) => navigation.ShowPage<patientBookAppointment>();
            myAppointmentsButton.Click += (_, _) => navigation.ShowPage<patientMyAppointments>();
            myProfileButton.Click += (_, _) => navigation.ShowPage<patientProfile>();
            logoutButton.Click += (_, _) => PatientUi.LogOut(this);
            bookNowButton.Click += (_, _) => navigation.ShowPage<patientBookAppointment>();
            viewAllButton.Click += (_, _) => navigation.ShowPage<patientMyAppointments>();
            upcomingGrid.CellFormatting += (_, e) => PatientUi.FormatStatusCell(upcomingGrid, e, statusColumn);

            // The dashboard is hidden while other patient pages are open; refresh whenever it is shown again.
            VisibleChanged += async (_, _) =>
            {
                if (Visible)
                {
                    await LoadDashboardAsync();
                }
            };
        }

        private async Task LoadDashboardAsync()
        {
            if (isLoading || PatientSession.Current is not { } patient)
            {
                return;
            }

            isLoading = true;
            UseWaitCursor = true;
            try
            {
                var appointments = await PatientPortalData.GetAppointmentsAsync(patient.PatientId);
                var upcoming = appointments.Where(PatientPortalData.IsUpcoming).OrderBy(a => a.Start).ToList();

                upcomingCountLabel.Text = upcoming.Count.ToString(CultureInfo.CurrentCulture);
                requestedCountLabel.Text = upcoming.Count(a => a.Status is "Requested" or "Awaiting Patient").ToString(CultureInfo.CurrentCulture);
                completedCountLabel.Text = appointments.Count(a => a.Status == "Completed").ToString(CultureInfo.CurrentCulture);

                // A new time proposed by the clinic needs the patient's answer, so it is shown first.
                var proposal = upcoming.FirstOrDefault(PatientPortalData.IsAwaitingPatient);
                var next = proposal ?? upcoming.FirstOrDefault();
                nextAppointmentLabel.Text = next is null
                    ? "No upcoming appointments. Use \"Book appointment\" to request one."
                    : proposal is not null
                        ? $"The clinic proposed a new time: {proposal.Start:dddd, MMMM d} at {proposal.Start:h:mm tt} with {proposal.ProviderName}.  " +
                          "Please review it in My Appointments."
                        : $"{next.Start:dddd, MMMM d, yyyy} at {next.Start:h:mm tt}  -  {next.TypeName} with {next.ProviderName}  ({next.Status})";
                nextDefaultColor ??= nextAppointmentLabel.ForeColor; // the designer colour, captured before it is ever changed
                nextAppointmentLabel.ForeColor = proposal is not null ? StatusColors.AwaitingPatient : nextDefaultColor.Value;

                upcomingGrid.Rows.Clear();
                foreach (var appointment in upcoming)
                {
                    upcomingGrid.Rows.Add(
                        appointment.Start.ToString("ddd, MMM d, yyyy", CultureInfo.CurrentCulture),
                        appointment.Start.ToString("h:mm tt", CultureInfo.CurrentCulture),
                        appointment.ProviderName,
                        appointment.TypeName,
                        appointment.Status);
                }
                upcomingGrid.ClearSelection();
            }
            catch (Exception ex)
            {
                nextAppointmentLabel.Text = "Your appointments could not be loaded.";
                PatientUi.ShowDbError(this, "Your appointments could not be loaded.", ex);
            }
            finally
            {
                UseWaitCursor = false;
                isLoading = false;
            }
        }
    }
}

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Clinic_Appoinment_And_Patient_Record_System;

namespace Clinic_Appoinment_And_Patient_Record_System.Admin
{
    public partial class adminReports : Form
    {
        private const string AllProviders = "All providers";

        private readonly IFormNavigation navigation;
        private readonly (DayOfWeek Day, Label Caption, ProgressBar Bar, Label Count)[] weekdayRows;
        private bool reportLoaded;

        public adminReports()
        {
            InitializeComponent();
            CloseConfirmation.AttachExit(this);
            AdminUi.InitializePage(this, adminNameLabel, roleLabel, dateLabel);
            navigation = new FormNavigationService(this);

            dashboardButton.Click += (_, _) => navigation.ReturnToRoot();
            usersButton.Click += (_, _) => navigation.ShowPage<adminUsers>();
            providersButton.Click += (_, _) => navigation.ShowPage<adminProviders>();
            settingsButton.Click += (_, _) => navigation.ShowPage<adminSettings>();
            reportsButton.Click += (_, _) => Activate();
            accessLogButton.Click += (_, _) => navigation.ShowPage<adminAccessLog>();
            logoutButton.Click += (_, _) => AdminUi.LogOut(this);

            weekdayRows = new[]
            {
                (DayOfWeek.Monday, mondayLabel, mondayBar, mondayCountLabel),
                (DayOfWeek.Tuesday, tuesdayLabel, tuesdayBar, tuesdayCountLabel),
                (DayOfWeek.Wednesday, wednesdayLabel, wednesdayBar, wednesdayCountLabel),
                (DayOfWeek.Thursday, thursdayLabel, thursdayBar, thursdayCountLabel),
                (DayOfWeek.Friday, fridayLabel, fridayBar, fridayCountLabel),
                (DayOfWeek.Saturday, saturdayLabel, saturdayBar, saturdayCountLabel),
                (DayOfWeek.Sunday, sundayLabel, sundayBar, sundayCountLabel)
            };
            ShowCancellations(Enum.GetValues<DayOfWeek>().ToDictionary(d => d, _ => 0));

            fromDatePicker.Value = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
            toDatePicker.Value = DateTime.Today;
            providerComboBox.SelectedIndex = 0;

            runButton.Click += RunButton_Click;
            exportCsvButton.Click += ExportCsvButton_Click;
            exportPdfButton.Click += ExportPdfButton_Click;
            exportCsvButton.Enabled = false; // until a report has been run
            exportPdfButton.Enabled = false;
            Load += AdminReports_Load;
        }

        private async void AdminReports_Load(object? sender, EventArgs e)
        {
            try
            {
                var providers = await AdminData.GetProviderOptionsAsync();
                providerComboBox.Items.Clear();
                providerComboBox.Items.Add(AllProviders);
                foreach (var provider in providers)
                {
                    providerComboBox.Items.Add(provider);
                }
                providerComboBox.SelectedIndex = 0;
            }
            catch (Exception)
            {
                // Keep "All providers" only; the report below still runs and reports any database problem once.
                providerComboBox.Items.Clear();
                providerComboBox.Items.Add(AllProviders);
                providerComboBox.SelectedIndex = 0;
            }

            await RunReportAsync();
        }

        private async void RunButton_Click(object? sender, EventArgs e)
        {
            await RunReportAsync();
        }

        private async Task RunReportAsync()
        {
            DateTime from = fromDatePicker.Value.Date;
            DateTime toInclusive = toDatePicker.Value.Date;
            if (toInclusive < from)
            {
                MessageBox.Show("The 'To' date must be on or after the 'From' date.", "Check the dates", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DateTime toExclusive = toInclusive.AddDays(1);
            int? providerId = (providerComboBox.SelectedItem as AdminProviderOption)?.ProviderId;

            SetBusy(true);
            try
            {
                var appointments = await AdminData.GetAppointmentsByProviderAsync(from, toExclusive, providerId);
                var cancellations = await AdminData.GetCancellationsByWeekdayAsync(from, toExclusive, providerId);
                var billing = await AdminData.GetBillingByDayAsync(from, toExclusive, providerId);
                var visits = await AdminData.GetVisitsByPatientAsync(from, toExclusive, providerId);

                appointmentsGrid.Rows.Clear();
                foreach (var row in appointments)
                {
                    appointmentsGrid.Rows.Add(row.Provider, row.Total, row.Completed, row.Cancelled, row.NoShow);
                }

                ShowCancellations(cancellations);

                billingGrid.Rows.Clear();
                foreach (var row in billing)
                {
                    billingGrid.Rows.Add(
                        row.Day.ToString("MMM d, yyyy"),
                        row.Invoices,
                        row.Billed.ToString("N2"),
                        row.Collected.ToString("N2"),
                        row.Balance.ToString("N2"));
                }

                visitsGrid.Rows.Clear();
                foreach (var row in visits)
                {
                    visitsGrid.Rows.Add(row.Patient, row.Visits, row.LastVisit?.ToString("MMM d, yyyy") ?? string.Empty);
                }

                reportLoaded = true;
            }
            catch (Exception ex)
            {
                ShowLoadError(ex);
            }
            finally
            {
                SetBusy(false);
            }
        }

        private void ShowCancellations(IReadOnlyDictionary<DayOfWeek, int> counts)
        {
            int max = Math.Max(1, counts.Values.DefaultIfEmpty(0).Max());
            foreach (var (day, caption, bar, count) in weekdayRows)
            {
                int value = counts.TryGetValue(day, out var c) ? c : 0;
                caption.Text = day.ToString()[..3];
                bar.Minimum = 0;
                bar.Value = 0;
                bar.Maximum = max;
                bar.Value = value;
                count.Text = value.ToString();
            }
        }

        private void ExportCsvButton_Click(object? sender, EventArgs e)
        {
            if (!reportLoaded)
            {
                MessageBox.Show("Run the report before exporting it.", "Export CSV", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using var dialog = new SaveFileDialog
            {
                Title = "Export report to CSV",
                Filter = "CSV files (*.csv)|*.csv|All files (*.*)|*.*",
                DefaultExt = "csv",
                AddExtension = true,
                FileName = $"clinic-report-{fromDatePicker.Value:yyyyMMdd}-{toDatePicker.Value:yyyyMMdd}.csv"
            };

            if (dialog.ShowDialog(this) != DialogResult.OK)
            {
                return;
            }

            try
            {
                File.WriteAllText(dialog.FileName, BuildCsv(), new UTF8Encoding(true));
                MessageBox.Show($"The report was exported to:\n{dialog.FileName}", "Export CSV", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                MessageBox.Show($"The CSV file could not be written.\n\n{ex.Message}", "Export CSV", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private string BuildCsv()
        {
            var csv = new StringBuilder();
            AppendLine(csv, "Clinic report");
            AppendLine(csv, "From", fromDatePicker.Value.ToString("yyyy-MM-dd"));
            AppendLine(csv, "To", toDatePicker.Value.ToString("yyyy-MM-dd"));
            AppendLine(csv, "Provider", providerComboBox.SelectedItem?.ToString() ?? AllProviders);
            csv.AppendLine();

            AppendGrid(csv, appointmentsTitleLabel.Text, appointmentsGrid);

            AppendLine(csv, cancellationsTitleLabel.Text);
            AppendLine(csv, "Day", "Cancelled or no show");
            foreach (var (day, _, _, count) in weekdayRows)
            {
                AppendLine(csv, day.ToString(), count.Text);
            }
            csv.AppendLine();

            AppendGrid(csv, billingTitleLabel.Text, billingGrid);
            AppendGrid(csv, visitsTitleLabel.Text, visitsGrid);
            return csv.ToString();
        }

        private static void AppendGrid(StringBuilder csv, string title, DataGridView grid)
        {
            AppendLine(csv, title);
            var columns = grid.Columns.Cast<DataGridViewColumn>()
                .Where(c => c.Visible)
                .OrderBy(c => c.DisplayIndex)
                .ToList();
            AppendLine(csv, columns.Select(c => c.HeaderText.Replace("\r", string.Empty).Replace('\n', ' ')).ToArray());
            foreach (DataGridViewRow row in grid.Rows)
            {
                if (row.IsNewRow)
                {
                    continue;
                }

                AppendLine(csv, columns.Select(c => row.Cells[c.Index].Value?.ToString() ?? string.Empty).ToArray());
            }
            csv.AppendLine();
        }

        private static void AppendLine(StringBuilder csv, params string[] values)
        {
            csv.AppendLine(string.Join(",", values.Select(Escape)));
        }

        private static string Escape(string value)
        {
            return value.IndexOfAny(new[] { ',', '"', '\r', '\n' }) >= 0
                ? $"\"{value.Replace("\"", "\"\"")}\""
                : value;
        }

        /// <summary>Print preview of the report; choosing "Microsoft Print to PDF" saves it as a PDF file.</summary>
        private void ExportPdfButton_Click(object? sender, EventArgs e)
        {
            if (!reportLoaded)
            {
                MessageBox.Show("Run the report before exporting it.", "Export PDF", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var sections = new List<PrintSection>
            {
                GridSection(appointmentsTitleLabel.Text, appointmentsGrid),
                new PrintSection(
                    cancellationsTitleLabel.Text,
                    new[] { "Day", "Cancelled or no show" },
                    weekdayRows.Select(r => new[] { r.Day.ToString(), r.Count.Text }).ToList()),
                GridSection(billingTitleLabel.Text, billingGrid),
                GridSection(visitsTitleLabel.Text, visitsGrid)
            };

            var document = new TablePrintDocument(
                $"Clinic report {fromDatePicker.Value:yyyy-MM-dd} to {toDatePicker.Value:yyyy-MM-dd}",
                $"{ClinicSettings.ClinicName} - Clinic report",
                new[]
                {
                    $"Period: {fromDatePicker.Value:MMMM d, yyyy} to {toDatePicker.Value:MMMM d, yyyy}",
                    $"Provider: {providerComboBox.SelectedItem?.ToString() ?? AllProviders}",
                    "To save as PDF, press Print and choose \"Microsoft Print to PDF\"."
                },
                sections);

            TablePrintDocument.ShowPreview(this, document);
            _ = AuditLog.TryLogAsync("Exported report");
        }

        private static PrintSection GridSection(string title, DataGridView grid)
        {
            var columns = grid.Columns.Cast<DataGridViewColumn>().Where(c => c.Visible).OrderBy(c => c.DisplayIndex).ToList();
            return new PrintSection(
                title,
                columns.Select(c => c.HeaderText.Replace("\r", string.Empty).Replace('\n', ' ')).ToArray(),
                grid.Rows.Cast<DataGridViewRow>()
                    .Where(r => !r.IsNewRow)
                    .Select(r => columns.Select(c => r.Cells[c.Index].Value?.ToString() ?? string.Empty).ToArray())
                    .ToList(),
                columns.Select(c => c.FillWeight).ToArray());
        }

        private void SetBusy(bool busy)
        {
            UseWaitCursor = busy;
            runButton.Enabled = !busy;
            // Nothing to export until a report has been run.
            exportCsvButton.Enabled = !busy && reportLoaded;
            exportPdfButton.Enabled = !busy && reportLoaded;
        }

        private static void ShowLoadError(Exception ex)
        {
            MessageBox.Show(
                $"The report data could not be loaded.\n\n{ex.Message}",
                "Database unavailable",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
        }
    }
}

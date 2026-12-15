using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Clinic_Appoinment_And_Patient_Record_System.Admin
{
    public partial class adminAccessLog : Form
    {
        private const string AllUsers = "All users";
        private const string AllRoles = "All roles";
        private const int DefaultDays = 7;

        private static readonly Color FailedLoginColor = Color.FromArgb(197, 45, 45);

        private readonly IFormNavigation navigation;
        private List<AdminAccessLogRow> currentRows = new();
        private bool isSearching;

        public adminAccessLog()
        {
            InitializeComponent();
            CloseConfirmation.AttachExit(this);
            AdminUi.InitializePage(this, adminNameLabel, roleLabel, dateLabel);
            navigation = new FormNavigationService(this);

            dashboardButton.Click += (_, _) => navigation.ReturnToRoot();
            usersButton.Click += (_, _) => navigation.ShowPage<adminUsers>();
            providersButton.Click += (_, _) => navigation.ShowPage<adminProviders>();
            settingsButton.Click += (_, _) => navigation.ShowPage<adminSettings>();
            reportsButton.Click += (_, _) => navigation.ShowPage<adminReports>();
            accessLogButton.Click += async (_, _) =>
            {
                Activate();
                await SearchAsync();
            };
            logoutButton.Click += (_, _) => AdminUi.LogOut(this);

            searchButton.Click += async (_, _) => await SearchAsync();
            resetButton.Click += async (_, _) =>
            {
                ResetFilters();
                await SearchAsync();
            };
            exportButton.Click += ExportButton_Click;
            exportButton.Enabled = false; // until a search returns entries
            logGrid.CellFormatting += LogGrid_CellFormatting;

            ResetFilters();
            Load += AdminAccessLog_Load;
        }

        private async void AdminAccessLog_Load(object? sender, EventArgs e)
        {
            // A failed lookup only leaves that filter at "All"; the log itself still loads.
            try
            {
                var users = await AdminData.GetUserOptionsAsync();
                userFilterComboBox.Items.Clear();
                userFilterComboBox.Items.Add(AllUsers);
                foreach (var user in users)
                {
                    userFilterComboBox.Items.Add(user);
                }

                var roles = await AdminData.GetUiRolesAsync();
                roleFilterComboBox.Items.Clear();
                roleFilterComboBox.Items.Add(AllRoles);
                foreach (var role in roles)
                {
                    roleFilterComboBox.Items.Add(role);
                }
            }
            catch (Exception)
            {
                // Reported by SearchAsync below if the database is down.
            }

            ResetFilters();
            await SearchAsync();
        }

        private void ResetFilters()
        {
            fromDatePicker.Value = DateTime.Today.AddDays(-(DefaultDays - 1));
            toDatePicker.Value = DateTime.Today;
            actionFilterTextBox.Clear();

            if (userFilterComboBox.Items.Count == 0)
            {
                userFilterComboBox.Items.Add(AllUsers);
            }
            if (roleFilterComboBox.Items.Count == 0)
            {
                roleFilterComboBox.Items.Add(AllRoles);
            }

            userFilterComboBox.SelectedIndex = 0;
            roleFilterComboBox.SelectedIndex = 0;
        }

        private async Task SearchAsync()
        {
            if (isSearching)
            {
                return;
            }

            DateTime from = fromDatePicker.Value.Date;
            DateTime to = toDatePicker.Value.Date;
            if (from > to)
            {
                MessageBox.Show(this, "The From date must be on or before the To date.", "Check the dates", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                fromDatePicker.Focus();
                return;
            }

            int? userId = (userFilterComboBox.SelectedItem as AdminUserOption)?.UserId;
            string? role = roleFilterComboBox.SelectedItem is string selectedRole && selectedRole != AllRoles ? selectedRole : null;

            isSearching = true;
            SetBusy(true);
            try
            {
                currentRows = await AdminData.GetAccessLogAsync(from, to.AddDays(1), userId, role, actionFilterTextBox.Text);

                logGrid.Rows.Clear();
                foreach (var row in currentRows)
                {
                    logGrid.Rows.Add(
                        row.When.ToString("MMM d, yyyy h:mm tt", CultureInfo.CurrentCulture),
                        $"{row.User} ({row.Username})",
                        row.Role,
                        row.Action,
                        row.Patient,
                        row.VisitId?.ToString(CultureInfo.CurrentCulture) ?? string.Empty);
                }

                summaryLabel.Text = BuildSummary(from, to);
            }
            catch (Exception ex)
            {
                summaryLabel.Text = "The access log could not be loaded.";
                MessageBox.Show(this, $"The access log could not be loaded.\n\n{ex.Message}", "Database unavailable", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            finally
            {
                SetBusy(false);
                isSearching = false;
            }
        }

        private string BuildSummary(DateTime from, DateTime to)
        {
            string range = from == to
                ? from.ToString("MMM d, yyyy", CultureInfo.CurrentCulture)
                : $"{from:MMM d, yyyy} to {to:MMM d, yyyy}";

            if (currentRows.Count == 0)
            {
                return $"No entries for {range}.";
            }

            int users = currentRows.Select(r => r.Username).Distinct(StringComparer.OrdinalIgnoreCase).Count();
            int failed = currentRows.Count(r => r.Action == AuditLog.FailedLogin);
            string text = $"{currentRows.Count} entr{(currentRows.Count == 1 ? "y" : "ies")} from {users} user{(users == 1 ? "" : "s")} for {range}";
            if (failed > 0)
            {
                text += $" - {failed} failed login{(failed == 1 ? "" : "s")}";
            }
            if (currentRows.Count >= AdminData.AccessLogRowLimit)
            {
                text += $". Showing the newest {AdminData.AccessLogRowLimit}; narrow the filters to see older entries";
            }
            return text + ".";
        }

        private void LogGrid_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || e.CellStyle is null || logGrid.Columns[e.ColumnIndex] != actionColumn)
            {
                return;
            }

            if (Equals(e.Value, AuditLog.FailedLogin))
            {
                e.CellStyle.ForeColor = FailedLoginColor;
            }
        }

        private async void ExportButton_Click(object? sender, EventArgs e)
        {
            if (currentRows.Count == 0)
            {
                MessageBox.Show(this, "There are no entries to export. Run a search first.", "Export CSV", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using var dialog = new SaveFileDialog
            {
                Title = "Export access log",
                Filter = "CSV files (*.csv)|*.csv",
                FileName = $"access-log-{DateTime.Now:yyyyMMdd-HHmm}.csv",
                OverwritePrompt = true
            };

            if (dialog.ShowDialog(this) != DialogResult.OK)
            {
                return;
            }

            try
            {
                var csv = new StringBuilder();
                csv.AppendLine("When,User,Username,Role,Action,Patient,Visit");
                foreach (var row in currentRows)
                {
                    csv.AppendLine(string.Join(",",
                        Csv(row.When.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture)),
                        Csv(row.User),
                        Csv(row.Username),
                        Csv(row.Role),
                        Csv(row.Action),
                        Csv(row.Patient),
                        Csv(row.VisitId?.ToString(CultureInfo.InvariantCulture) ?? string.Empty)));
                }

                await File.WriteAllTextAsync(dialog.FileName, csv.ToString(), new UTF8Encoding(true));
                await AuditLog.TryLogAsync("Exported access log");
                MessageBox.Show(this, $"{currentRows.Count} entries were exported to:\n{dialog.FileName}", "Export CSV", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, $"The file could not be saved.\n\n{ex.Message}", "Export CSV", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        /// <summary>Quotes a CSV field and neutralises leading formula characters for spreadsheet apps.</summary>
        private static string Csv(string value)
        {
            if (value.Length > 0 && "=+-@".Contains(value[0]))
            {
                value = "'" + value;
            }

            return "\"" + value.Replace("\"", "\"\"") + "\"";
        }

        private void SetBusy(bool busy)
        {
            UseWaitCursor = busy;
            searchButton.Enabled = !busy;
            resetButton.Enabled = !busy;
            exportButton.Enabled = !busy && currentRows.Count > 0; // nothing to export without entries
        }
    }
}

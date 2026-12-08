using System;
using System.Drawing;
using System.Windows.Forms;
using Clinic_Appoinment_And_Patient_Record_System;

namespace Clinic_Appoinment_And_Patient_Record_System.Admin
{
    public partial class adminProviders : Form
    {
        private readonly IFormNavigation navigation;
        private DataGridViewRow? selectedProvider;

        public adminProviders()
        {
            InitializeComponent();
            roleLabel.Text = UserSession.RoleDisplay("Administrator", "Administrator");
            dateLabel.Text = DateTime.Now.ToString("dddd, MMMM d, yyyy\r\nh:mm tt");
            navigation = new FormNavigationService(this);

            dashboardButton.Click += (_, _) => navigation.ReturnToRoot();
            usersButton.Click += (_, _) => navigation.ShowPage<adminUsers>();
            providersButton.Click += (_, _) => Activate();
            settingsButton.Click += (_, _) => ShowUnavailableSection("Settings");
            reportsButton.Click += (_, _) => navigation.ShowPage<adminReports>();
            accessLogButton.Click += (_, _) => ShowUnavailableSection("Access Log");
            logoutButton.Click += (_, _) => Close();

            providersGrid.SelectionChanged += ProvidersGrid_SelectionChanged;
            providersGrid.CellFormatting += ProvidersGrid_CellFormatting;
            addProviderButton.Click += AddProviderButton_Click;
            deactivateProviderButton.Click += DeactivateProviderButton_Click;
            saveProfileButton.Click += SaveProfileButton_Click;
            editHoursButton.Click += EditHoursButton_Click;
            addBlockButton.Click += AddBlockButton_Click;
            removeBlockButton.Click += RemoveBlockButton_Click;

            if (providersGrid.Rows.Count > 0)
            {
                providersGrid.CurrentCell = providersGrid.Rows[0].Cells[0];
                LoadProvider(providersGrid.Rows[0]);
            }
        }

        private void ProvidersGrid_SelectionChanged(object? sender, EventArgs e)
        {
            if (providersGrid.CurrentRow is { } row && row.Visible)
            {
                LoadProvider(row);
            }
        }

        private void ProvidersGrid_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || providersGrid.Columns[e.ColumnIndex].Name != "Status")
            {
                return;
            }

            string status = e.Value?.ToString() ?? string.Empty;
            e.CellStyle.ForeColor = status == "Active"
                ? Color.FromArgb(52, 137, 77)
                : Color.FromArgb(197, 45, 45);
            e.CellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        }

        private void LoadProvider(DataGridViewRow row)
        {
            selectedProvider = row;
            providerNameTextBox.Text = row.Cells["Name"].Value?.ToString() ?? string.Empty;
            specialtyTextBox.Text = row.Cells["Specialty"].Value?.ToString() ?? string.Empty;
            providerActiveCheckBox.Checked = row.Cells["Status"].Value?.ToString() == "Active";

            string name = row.Cells["Name"].Value?.ToString() ?? string.Empty;
            if (name.Contains("Ana Reyes", StringComparison.OrdinalIgnoreCase))
            {
                loginAccountTextBox.Text = "dreyes";
                phoneTextBox.Text = "0917 555 0003";
            }
            else if (name.Contains("Luis Santos", StringComparison.OrdinalIgnoreCase))
            {
                loginAccountTextBox.Text = "dsantos";
                phoneTextBox.Text = string.Empty;
            }
            else if (name.Contains("Carla Mendoza", StringComparison.OrdinalIgnoreCase))
            {
                loginAccountTextBox.Text = "cmendoza";
                phoneTextBox.Text = string.Empty;
            }
            else
            {
                loginAccountTextBox.Clear();
                phoneTextBox.Clear();
            }
        }

        private void AddProviderButton_Click(object? sender, EventArgs e)
        {
            int rowIndex = providersGrid.Rows.Add("New provider", "General Medicine", "Active");
            providersGrid.CurrentCell = providersGrid.Rows[rowIndex].Cells[0];
            LoadProvider(providersGrid.Rows[rowIndex]);
            providerNameTextBox.SelectAll();
            providerNameTextBox.Focus();
        }

        private void DeactivateProviderButton_Click(object? sender, EventArgs e)
        {
            if (selectedProvider is null)
            {
                MessageBox.Show("Select a provider first.", "Provider required", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            selectedProvider.Cells["Status"].Value = "Inactive";
            providerActiveCheckBox.Checked = false;
            MessageBox.Show("The sample provider was marked inactive in this screen only. The change was not saved to the database.", "Sample provider updated", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void SaveProfileButton_Click(object? sender, EventArgs e)
        {
            string name = providerNameTextBox.Text.Trim();
            string specialty = specialtyTextBox.Text.Trim();
            string account = loginAccountTextBox.Text.Trim();
            if (name.Length == 0 || specialty.Length == 0 || account.Length == 0)
            {
                MessageBox.Show("Enter a provider name, specialty, and login account.", "Required information", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (selectedProvider is null)
            {
                int rowIndex = providersGrid.Rows.Add(name, specialty, providerActiveCheckBox.Checked ? "Active" : "Inactive");
                selectedProvider = providersGrid.Rows[rowIndex];
            }
            else
            {
                selectedProvider.Cells["Name"].Value = name;
                selectedProvider.Cells["Specialty"].Value = specialty;
                selectedProvider.Cells["Status"].Value = providerActiveCheckBox.Checked ? "Active" : "Inactive";
            }

            MessageBox.Show("The sample provider profile was updated in this screen only. Changes are not saved to the database.", "Sample profile updated", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void EditHoursButton_Click(object? sender, EventArgs e)
        {
            MessageBox.Show("Availability editing is not connected to provider storage. The displayed hours are sample data.", "Weekly availability", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void AddBlockButton_Click(object? sender, EventArgs e)
        {
            string day = DateTime.Now.ToString("MMM d");
            blockedGrid.Rows.Add($"{day}, 1 PM", $"{day}, 5 PM", "New block");
            MessageBox.Show("A sample blocked-time row was added locally. It was not saved to the database.", "Sample block added", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void RemoveBlockButton_Click(object? sender, EventArgs e)
        {
            if (blockedGrid.CurrentRow is null)
            {
                MessageBox.Show("Select a blocked-time row to remove.", "Block required", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            blockedGrid.Rows.Remove(blockedGrid.CurrentRow);
        }

        private static void ShowUnavailableSection(string sectionName)
        {
            MessageBox.Show(
                $"The {sectionName} section is not available yet.",
                "Coming soon",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }
    }
}

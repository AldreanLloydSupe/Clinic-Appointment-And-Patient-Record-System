using System;
using System.Drawing;
using System.Windows.Forms;
using Clinic_Appoinment_And_Patient_Record_System;

namespace Clinic_Appoinment_And_Patient_Record_System.Admin
{
    public partial class adminUsers : Form
    {
        private readonly IFormNavigation navigation;
        private DataGridViewRow? editingRow;

        public adminUsers()
        {
            InitializeComponent();
            roleLabel.Text = UserSession.RoleDisplay("Administrator", "Administrator");
            dateLabel.Text = DateTime.Now.ToString("dddd, MMMM d, yyyy\r\nh:mm tt");
            navigation = new FormNavigationService(this);

            dashboardButton.Click += (_, _) => navigation.ReturnToRoot();
            usersButton.Click += (_, _) => Activate();
            providersButton.Click += (_, _) => navigation.ShowPage<adminProviders>();
            settingsButton.Click += (_, _) => ShowUnavailableSection("Settings");
            reportsButton.Click += (_, _) => navigation.ShowPage<adminReports>();
            accessLogButton.Click += (_, _) => ShowUnavailableSection("Access Log");
            logoutButton.Click += (_, _) => Close();

            searchTextBox.TextChanged += (_, _) => ApplyFilters();
            roleFilterComboBox.SelectedIndexChanged += (_, _) => ApplyFilters();
            showInactiveCheckBox.CheckedChanged += (_, _) => ApplyFilters();
            usersGrid.SelectionChanged += UsersGrid_SelectionChanged;
            usersGrid.CellFormatting += UsersGrid_CellFormatting;
            addUserButton.Click += AddUserButton_Click;
            resetPasswordButton.Click += ResetPasswordButton_Click;
            deactivateButton.Click += DeactivateButton_Click;
            saveChangesButton.Click += SaveChangesButton_Click;
            cancelButton.Click += CancelButton_Click;

            if (usersGrid.Rows.Count > 1)
            {
                usersGrid.CurrentCell = usersGrid.Rows[1].Cells[0];
                LoadAccount(usersGrid.Rows[1]);
            }
        }

        private void ApplyFilters()
        {
            string search = searchTextBox.Text.Trim();
            string selectedRole = roleFilterComboBox.SelectedItem?.ToString() ?? "All roles";
            var currentRow = usersGrid.CurrentRow;

            if (currentRow is not null && !MatchesFilters(currentRow, search, selectedRole))
            {
                usersGrid.CurrentCell = null;
            }

            foreach (DataGridViewRow row in usersGrid.Rows)
            {
                row.Visible = MatchesFilters(row, search, selectedRole);
            }
        }

        private bool MatchesFilters(DataGridViewRow row, string search, string selectedRole)
        {
            string username = row.Cells["Username"].Value?.ToString() ?? string.Empty;
            string fullName = row.Cells["FullName"].Value?.ToString() ?? string.Empty;
            string role = row.Cells["Role"].Value?.ToString() ?? string.Empty;
            string status = row.Cells["Status"].Value?.ToString() ?? string.Empty;

            bool matchesSearch = search.Length == 0
                || username.Contains(search, StringComparison.OrdinalIgnoreCase)
                || fullName.Contains(search, StringComparison.OrdinalIgnoreCase);
            bool matchesRole = selectedRole == "All roles" || role == selectedRole;
            bool matchesStatus = showInactiveCheckBox.Checked || status != "Inactive";
            return matchesSearch && matchesRole && matchesStatus;
        }

        private void UsersGrid_SelectionChanged(object? sender, EventArgs e)
        {
            if (usersGrid.CurrentRow is { } row && row.Visible)
            {
                LoadAccount(row);
            }
        }

        private void UsersGrid_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || usersGrid.Columns[e.ColumnIndex].Name != "Status")
            {
                return;
            }

            string status = e.Value?.ToString() ?? string.Empty;
            e.CellStyle.ForeColor = status == "Active"
                ? Color.FromArgb(52, 137, 77)
                : Color.FromArgb(197, 45, 45);
            e.CellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        }

        private void LoadAccount(DataGridViewRow row)
        {
            editingRow = row;
            editorTitleLabel.Text = "Edit account";
            usernameTextBox.Text = row.Cells["Username"].Value?.ToString() ?? string.Empty;
            fullNameTextBox.Text = row.Cells["FullName"].Value?.ToString() ?? string.Empty;
            userRoleComboBox.SelectedItem = row.Cells["Role"].Value?.ToString();
            accountActiveCheckBox.Checked = row.Cells["Status"].Value?.ToString() == "Active";
            passwordTextBox.Clear();

            if (usernameTextBox.Text == "msantos")
            {
                emailTextBox.Text = "maria@clinic.example";
                phoneTextBox.Text = "0917 555 0002";
            }
            else
            {
                emailTextBox.Clear();
                phoneTextBox.Clear();
            }
        }

        private void AddUserButton_Click(object? sender, EventArgs e)
        {
            editingRow = null;
            editorTitleLabel.Text = "Add account";
            usernameTextBox.Clear();
            fullNameTextBox.Clear();
            userRoleComboBox.SelectedIndex = -1;
            emailTextBox.Clear();
            phoneTextBox.Clear();
            passwordTextBox.Clear();
            accountActiveCheckBox.Checked = true;
            usernameTextBox.Focus();
        }

        private void ResetPasswordButton_Click(object? sender, EventArgs e)
        {
            if (editingRow is null)
            {
                MessageBox.Show("Select an account before requesting a password reset.", "Account required", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            MessageBox.Show("Password reset is not connected to account storage. No password has been changed.", "Reset password", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void DeactivateButton_Click(object? sender, EventArgs e)
        {
            if (editingRow is null)
            {
                MessageBox.Show("Select an account before deactivating it.", "Account required", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (editingRow.Cells["Username"].Value?.ToString() == "admin")
            {
                MessageBox.Show("The system administrator account cannot be deactivated from this screen.", "Account protected", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            editingRow.Cells["Status"].Value = "Inactive";
            accountActiveCheckBox.Checked = false;
            ApplyFilters();
            MessageBox.Show("The sample account was marked inactive in this screen only. The change was not saved to the database.", "Sample account updated", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void SaveChangesButton_Click(object? sender, EventArgs e)
        {
            string username = usernameTextBox.Text.Trim();
            string fullName = fullNameTextBox.Text.Trim();
            string? role = userRoleComboBox.SelectedItem?.ToString();

            if (username.Length == 0 || fullName.Length == 0 || string.IsNullOrEmpty(role))
            {
                MessageBox.Show("Enter a username, full name, and role.", "Required information", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            foreach (DataGridViewRow row in usersGrid.Rows)
            {
                if (row != editingRow
                    && string.Equals(row.Cells["Username"].Value?.ToString(), username, StringComparison.OrdinalIgnoreCase))
                {
                    MessageBox.Show("That username is already listed.", "Duplicate username", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
            }

            string status = accountActiveCheckBox.Checked ? "Active" : "Inactive";
            if (editingRow is null)
            {
                int rowIndex = usersGrid.Rows.Add(username, fullName, role, "Never", status);
                editingRow = usersGrid.Rows[rowIndex];
            }
            else
            {
                editingRow.Cells["Username"].Value = username;
                editingRow.Cells["FullName"].Value = fullName;
                editingRow.Cells["Role"].Value = role;
                editingRow.Cells["Status"].Value = status;
            }

            ApplyFilters();
            if (editingRow.Visible)
            {
                usersGrid.CurrentCell = editingRow.Cells[0];
            }
            MessageBox.Show("The account was updated in this screen only. Changes are not saved to the database.", "Sample account updated", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void CancelButton_Click(object? sender, EventArgs e)
        {
            if (usersGrid.CurrentRow is { } row && row.Visible)
            {
                LoadAccount(row);
            }
            else
            {
                AddUserButton_Click(sender, e);
            }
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

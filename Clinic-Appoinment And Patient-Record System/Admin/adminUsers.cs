using System;
using System.Drawing;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using Clinic_Appoinment_And_Patient_Record_System;
using MySqlConnector;

namespace Clinic_Appoinment_And_Patient_Record_System.Admin
{
    public partial class adminUsers : Form
    {
        private const string AllRoles = "All roles";
        private const string PatientRole = "Patient";
        private const string ProviderRole = "Provider";

        private readonly IFormNavigation navigation;
        private AdminUserRow? editingAccountValue;
        private bool isBusy;

        /// <summary>The account in the editor (null while adding a new one); setting it updates which buttons apply.</summary>
        private AdminUserRow? editingAccount
        {
            get => editingAccountValue;
            set
            {
                editingAccountValue = value;
                UpdateAccountActions();
            }
        }

        /// <summary>Reset password and Delete need an existing account; nobody can delete the account they are signed in with.</summary>
        private void UpdateAccountActions()
        {
            var account = editingAccountValue;
            resetPasswordButton.Enabled = !isBusy && account != null;
            deactivateButton.Enabled = !isBusy && account != null && !IsSignedInAccount(account);
        }
        private bool suppressSelectionChanged;

        public adminUsers()
        {
            InitializeComponent();
            CloseConfirmation.AttachExit(this);
            AdminUi.InitializePage(this, adminNameLabel, roleLabel, dateLabel);
            navigation = new FormNavigationService(this);

            dashboardButton.Click += (_, _) => navigation.ReturnToRoot();
            usersButton.Click += (_, _) => Activate();
            providersButton.Click += (_, _) => navigation.ShowPage<adminProviders>();
            settingsButton.Click += (_, _) => navigation.ShowPage<adminSettings>();
            reportsButton.Click += (_, _) => navigation.ShowPage<adminReports>();
            accessLogButton.Click += (_, _) => navigation.ShowPage<adminAccessLog>();
            logoutButton.Click += (_, _) => AdminUi.LogOut(this);

            searchTextBox.TextChanged += (_, _) => ApplyFilters();
            roleFilterComboBox.SelectedIndexChanged += (_, _) => ApplyFilters();
            showInactiveCheckBox.CheckedChanged += (_, _) => ApplyFilters();
            userRoleComboBox.SelectedIndexChanged += (_, _) => UpdateSpecialtyVisibility();
            usersGrid.SelectionChanged += UsersGrid_SelectionChanged;
            usersGrid.CellFormatting += UsersGrid_CellFormatting;
            addUserButton.Click += AddUserButton_Click;
            resetPasswordButton.Click += ResetPasswordButton_Click;
            deactivateButton.Click += DeactivateButton_Click;
            saveChangesButton.Click += SaveChangesButton_Click;
            cancelButton.Click += CancelButton_Click;

            Load += AdminUsers_Load;
            UpdateAccountActions(); // nothing selected yet
        }

        private async void AdminUsers_Load(object? sender, EventArgs e)
        {
            ClearEditor();
            try
            {
                var roles = await AdminData.GetUiRolesAsync();
                if (roles.Count > 0)
                {
                    roleFilterComboBox.Items.Clear();
                    roleFilterComboBox.Items.Add(AllRoles);
                    userRoleComboBox.Items.Clear();
                    foreach (var role in roles)
                    {
                        roleFilterComboBox.Items.Add(role);
                        userRoleComboBox.Items.Add(role);
                    }
                }
            }
            catch (Exception)
            {
                // Keep the designer's role list; the user list below still loads and reports any database problem once.
            }

            suppressSelectionChanged = true;
            roleFilterComboBox.SelectedIndex = 0;
            suppressSelectionChanged = false;

            await LoadUsersAsync(null);
        }

        private async Task LoadUsersAsync(int? selectUserId)
        {
            UseWaitCursor = true;
            try
            {
                var users = await AdminData.GetUsersAsync();

                suppressSelectionChanged = true;
                try
                {
                    usersGrid.Rows.Clear();
                    foreach (var user in users)
                    {
                        int index = usersGrid.Rows.Add(
                            user.Username,
                            user.FullName,
                            user.Role,
                            user.LastLogin?.ToString("MMM d, yyyy h:mm tt") ?? "Never",
                            user.IsActive ? "Active" : "Inactive");
                        usersGrid.Rows[index].Tag = user;
                    }

                    ApplyFilters();
                }
                finally
                {
                    suppressSelectionChanged = false;
                }

                SelectUser(selectUserId);
            }
            catch (Exception ex)
            {
                ShowLoadError(ex);
            }
            finally
            {
                UseWaitCursor = false;
            }
        }

        private void SelectUser(int? userId)
        {
            DataGridViewRow? target = usersGrid.Rows.Cast<DataGridViewRow>()
                .FirstOrDefault(row => row.Visible && (userId is null || (row.Tag as AdminUserRow)?.UserId == userId));

            if (target is null && userId is not null)
            {
                // The edited account is hidden by the current filters; keep it in the editor.
                var hidden = usersGrid.Rows.Cast<DataGridViewRow>().FirstOrDefault(row => (row.Tag as AdminUserRow)?.UserId == userId);
                usersGrid.CurrentCell = null;
                if (hidden?.Tag is AdminUserRow account)
                {
                    LoadAccount(account);
                }
                return;
            }

            if (target is null)
            {
                usersGrid.CurrentCell = null;
                ClearEditor();
                return;
            }

            usersGrid.CurrentCell = target.Cells[0];
            if (target.Tag is AdminUserRow user)
            {
                LoadAccount(user);
            }
        }

        private void ApplyFilters()
        {
            string search = searchTextBox.Text.Trim();
            string selectedRole = roleFilterComboBox.SelectedItem?.ToString() ?? AllRoles;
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
            bool matchesRole = selectedRole == AllRoles || role == selectedRole;
            bool matchesStatus = showInactiveCheckBox.Checked || status != "Inactive";
            return matchesSearch && matchesRole && matchesStatus;
        }

        private void UsersGrid_SelectionChanged(object? sender, EventArgs e)
        {
            if (suppressSelectionChanged)
            {
                return;
            }

            if (usersGrid.CurrentRow is { Visible: true, Tag: AdminUserRow account })
            {
                LoadAccount(account);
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
            e.CellStyle.Font = UiFonts.Bold9;
        }

        private void LoadAccount(AdminUserRow account)
        {
            editingAccount = account;
            editorTitleLabel.Text = "Edit account";
            usernameTextBox.Text = account.Username;
            firstNameTextBox.Text = account.FirstName;
            lastNameTextBox.Text = account.LastName;
            if (!userRoleComboBox.Items.Contains(account.Role))
            {
                userRoleComboBox.Items.Add(account.Role);
            }
            userRoleComboBox.SelectedItem = account.Role;
            emailTextBox.Text = account.Email;
            phoneTextBox.Value = account.Phone;
            specialtyTextBox.Text = account.Specialty;
            accountActiveCheckBox.Checked = account.IsActive;
            passwordTextBox.Clear();
            passwordTextBox.PlaceholderText = "Leave blank to keep current";
            UpdateSpecialtyVisibility();
        }

        private void ClearEditor()
        {
            editingAccount = null;
            editorTitleLabel.Text = "Add account";
            usernameTextBox.Clear();
            firstNameTextBox.Clear();
            lastNameTextBox.Clear();
            userRoleComboBox.SelectedIndex = -1;
            emailTextBox.Clear();
            phoneTextBox.Clear();
            passwordTextBox.Clear();
            specialtyTextBox.Clear();
            passwordTextBox.PlaceholderText = "Optional - blank: user creates it at first login";
            accountActiveCheckBox.Checked = true;
            UpdateSpecialtyVisibility();
        }

        /// <summary>Specialty only applies to providers; for other roles its row collapses so no gap is left.</summary>
        private void UpdateSpecialtyVisibility()
        {
            bool isProvider = userRoleComboBox.SelectedItem?.ToString() == ProviderRole;
            editorLayout.SuspendLayout();
            specialtyLabel.Visible = isProvider;
            specialtyTextBox.Visible = isProvider;
            editorLayout.RowStyles[5].Height = isProvider ? 48F : 0F;
            editorLayout.ResumeLayout(true);
        }

        private void AddUserButton_Click(object? sender, EventArgs e)
        {
            suppressSelectionChanged = true;
            usersGrid.CurrentCell = null;
            suppressSelectionChanged = false;
            ClearEditor();
            usernameTextBox.Focus();
        }

        private async void ResetPasswordButton_Click(object? sender, EventArgs e)
        {
            if (editingAccount is not { } account)
            {
                MessageBox.Show("Select an account before resetting its password.", "Account required", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string typedPassword = passwordTextBox.Text;
            bool useTypedPassword = typedPassword.Length > 0;
            if (useTypedPassword && typedPassword.Length < AdminData.MinimumPasswordLength)
            {
                MessageBox.Show($"The new password must be at least {AdminData.MinimumPasswordLength} characters.", "Password too short", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                passwordTextBox.Focus();
                return;
            }

            // With an empty Password box the password is removed: the user signs in with only their
            // username or email and must create a new password before continuing.
            string login = string.IsNullOrWhiteSpace(account.Email) ? account.Username : $"{account.Username} or {account.Email}";
            string prompt = useTypedPassword
                ? $"Set the password entered in the Password box for '{account.Username}'?"
                : $"Reset the password of '{account.Username}'?\n\nThe current password will stop working. The user logs in with {login} and an empty password, then must create a new password.";
            if (MessageBox.Show(prompt, "Reset password", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            {
                return;
            }

            SetBusy(true);
            try
            {
                bool found = useTypedPassword
                    ? await AdminData.SetPasswordAsync(account.UserId, typedPassword) > 0
                    : await AdminData.ClearPasswordAsync(account.UserId) > 0;

                if (!found)
                {
                    MessageBox.Show("The account no longer exists.", "Reset password", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    await LoadUsersAsync(null);
                    return;
                }

                await AdminData.TryLogAsync("Reset password");
                passwordTextBox.Clear();

                if (!useTypedPassword)
                {
                    MessageBox.Show(
                        $"The password of '{account.Username}' was reset.\n\nAt their next login they enter {login} with an empty password and must create a new password.",
                        "Password reset",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show($"The password for '{account.Username}' was changed.", "Password reset", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                ShowSaveError("The password", ex);
            }
            finally
            {
                SetBusy(false);
            }
        }

        private async void DeactivateButton_Click(object? sender, EventArgs e)
        {
            if (editingAccount is not { } account)
            {
                MessageBox.Show("Select an account before deleting it.", "Account required", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (IsSignedInAccount(account))
            {
                MessageBox.Show("You cannot delete the account you are signed in with.", "Account protected", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            SetBusy(true);
            try
            {
                // Accounts referenced by appointments, visit history, invoices or payments cannot be removed
                // without destroying those records, so offer to deactivate them instead.
                if (await AdminData.GetDeleteBlockersAsync(account.UserId) is string blockers)
                {
                    if (!account.IsActive)
                    {
                        MessageBox.Show(
                            $"'{account.Username}' cannot be deleted because it is linked to {blockers}. Those clinic records must be kept.\n\nThe account is already inactive, so it cannot sign in.",
                            "Delete account", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        return;
                    }

                    if (MessageBox.Show(
                            $"'{account.Username}' cannot be deleted because it is linked to {blockers}. Those clinic records must be kept.\n\nDeactivate the account instead? The user will no longer be able to sign in.",
                            "Delete account", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
                    {
                        await AdminData.DeactivateUserAsync(account.UserId);
                        await AdminData.TryLogAsync("Deactivated user account");
                        await LoadUsersAsync(account.UserId);
                    }
                    return;
                }

                if (MessageBox.Show(
                        $"Permanently delete '{account.Username}'?\n\nThe account" +
                        (account.Role == PatientRole ? ", the patient record and medical profile" : account.Role == ProviderRole ? ", the provider profile and working hours" : string.Empty) +
                        " will be removed from the database. This cannot be undone.",
                        "Delete account",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Warning,
                        MessageBoxDefaultButton.Button2) != DialogResult.Yes)
                {
                    return;
                }

                if (await AdminData.DeleteUserAsync(account.UserId))
                {
                    await AdminData.TryLogAsync("Deleted user account");
                    MessageBox.Show($"The account '{account.Username}' was deleted.", "Account deleted", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("The account no longer exists.", "Delete account", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                ClearEditor();
                await LoadUsersAsync(null);
            }
            catch (InvalidOperationException ex)
            {
                MessageBox.Show(ex.Message, "Delete account", MessageBoxButtons.OK, MessageBoxIcon.Information);
                await LoadUsersAsync(account.UserId);
            }
            catch (Exception ex)
            {
                ShowSaveError("The account", ex);
            }
            finally
            {
                SetBusy(false);
            }
        }

        private async void SaveChangesButton_Click(object? sender, EventArgs e)
        {
            string username = usernameTextBox.Text.Trim();
            string firstName = firstNameTextBox.Text.Trim();
            string lastName = lastNameTextBox.Text.Trim();
            string? role = userRoleComboBox.SelectedItem?.ToString();
            string email = emailTextBox.Text.Trim();
            string phone = phoneTextBox.Value;
            string specialty = specialtyTextBox.Text.Trim();
            bool isProvider = role == ProviderRole;
            string password = passwordTextBox.Text;
            bool isActive = accountActiveCheckBox.Checked;
            var account = editingAccount;

            if (new RequiredFields()
                .Check(username.Length == 0, "Username", usernameTextBox)
                .Check(firstName.Length == 0, "First name", firstNameTextBox)
                .Check(lastName.Length == 0, "Last name", lastNameTextBox)
                .Check(string.IsNullOrEmpty(role), "Role", userRoleComboBox)
                .Check(isProvider && specialty.Length == 0, "Specialty", specialtyTextBox)
                .ShowIfMissing(this, "Required information", MessageBoxIcon.Warning))
            {
                return;
            }

            if (username.Length > 50 || username.Any(char.IsWhiteSpace))
            {
                ShowValidation("The username must be at most 50 characters and cannot contain spaces.");
                return;
            }

            if (firstName.Length > 60 || lastName.Length > 60)
            {
                ShowValidation("The first name and last name must each be at most 60 characters.");
                return;
            }

            if (isProvider && specialty.Length > 80)
            {
                ShowValidation("The specialty can be at most 80 characters.");
                specialtyTextBox.Focus();
                return;
            }

            if (email.Length > 100 || (email.Length > 0 && (!email.Contains('@') || email.Contains(' '))))
            {
                ShowValidation("Enter a valid email address (at most 100 characters), or leave it blank.");
                return;
            }

            if (!phoneTextBox.IsEmpty && !phoneTextBox.IsValid)
            {
                ShowValidation(PhoneInput.InvalidMobileMessage + " Or leave it blank.");
                phoneTextBox.Focus();
                return;
            }

            if (password.Length > 0 && password.Length < AdminData.MinimumPasswordLength)
            {
                ShowValidation($"The password must be at least {AdminData.MinimumPasswordLength} characters.");
                return;
            }

            if (account is not null && account.Role != role && (account.Role == PatientRole || role == PatientRole))
            {
                ShowValidation("An account cannot be switched to or from the Patient role.");
                return;
            }

            if (account is { HasProviderProfile: true } && role != ProviderRole)
            {
                ShowValidation("This account is linked to a provider profile, so its role must stay Provider.");
                return;
            }

            if (account is not null && IsSignedInAccount(account) && (!isActive || role != account.Role))
            {
                ShowValidation("You cannot deactivate or change the role of the account you are signed in with.");
                return;
            }

            // Leave the Password box empty to let the new user create their own password at first login.
            var input = new AdminUserInput(username, firstName, lastName, role!, email, phone, isProvider ? specialty : string.Empty, isActive, password.Length > 0 ? password : null);

            SetBusy(true);
            try
            {
                if (await AdminData.UsernameExistsAsync(username, account?.UserId))
                {
                    ShowValidation("That username is already in use. Choose a different one.", "Duplicate username");
                    return;
                }

                if (await AdminData.EmailInUseAsync(email, account?.UserId))
                {
                    ShowValidation("That email address is already used by another account.", "Duplicate email");
                    return;
                }

                int userId;
                if (account is null)
                {
                    userId = await AdminData.CreateUserAsync(input);
                    await AdminData.TryLogAsync("Created user account");
                }
                else
                {
                    userId = account.UserId;
                    await AdminData.UpdateUserAsync(userId, input);
                    await AdminData.TryLogAsync("Updated user account");
                }

                passwordTextBox.Clear();
                await LoadUsersAsync(userId);
                MessageBox.Show(
                    account is null
                        ? password.Length == 0
                            ? $"The account '{username}' was created.\n\n" +
                              $"The user logs in with their username or email ({(email.Length > 0 ? email : username)}) and leaves the password empty. " +
                              "They will then be asked to create their own password."
                            : $"The account '{username}' was created."
                        : $"The account '{username}' was saved.",
                    "Account saved",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (MySqlException ex) when (ex.Number == 1062)
            {
                ShowValidation("That username is already in use. Choose a different one.", "Duplicate username");
            }
            catch (Exception ex)
            {
                ShowSaveError("The account", ex);
            }
            finally
            {
                SetBusy(false);
            }
        }

        private void CancelButton_Click(object? sender, EventArgs e)
        {
            if (usersGrid.CurrentRow is { Visible: true, Tag: AdminUserRow account })
            {
                LoadAccount(account);
            }
            else
            {
                AddUserButton_Click(sender, e);
            }
        }

        private static bool IsSignedInAccount(AdminUserRow account)
        {
            return UserSession.CurrentUserId == account.UserId;
        }

        private void SetBusy(bool busy)
        {
            UseWaitCursor = busy;
            isBusy = busy;
            addUserButton.Enabled = !busy;
            saveChangesButton.Enabled = !busy;
            cancelButton.Enabled = !busy;
            UpdateAccountActions();
        }

        private static void ShowValidation(string message, string title = "Required information")
        {
            MessageBox.Show(message, title, MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        private static void ShowLoadError(Exception ex)
        {
            MessageBox.Show(
                $"The user accounts could not be loaded.\n\n{ex.Message}",
                "Database unavailable",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
        }

        private static void ShowSaveError(string subject, Exception ex)
        {
            MessageBox.Show(
                $"{subject} could not be saved.\n\n{ex.Message}",
                "Database unavailable",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
        }
    }
}

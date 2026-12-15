using Clinic_Appoinment_And_Patient_Record_System.Admin;
using Clinic_Appoinment_And_Patient_Record_System.Patients;
using Clinic_Appoinment_And_Patient_Record_System.Provider;
using Clinic_Appoinment_And_Patient_Record_System.Receptionist;

namespace Clinic_Appoinment_And_Patient_Record_System
{
    public partial class Form1 : NavigableForm
    {
        public Form1()
        {
            InitializeComponent();
            CloseConfirmation.AttachExit(this);
            loginButton.Click += LoginButton_Click;
            registerButton.Click += RegisterButton_Click;
            showPasswordCheckBox.CheckedChanged += (_, _) =>
                passwordTextBox.UseSystemPasswordChar = !showPasswordCheckBox.Checked;

            // After log out this same form is shown again: start typing in the username box.
            VisibleChanged += (_, _) =>
            {
                if (Visible)
                {
                    usernameTextBox.Focus();
                }
            };
        }

        /// <summary>
        /// Empties the login boxes once someone has signed in, so the form is blank when it
        /// reappears after log out and no credentials stay on the hidden form meanwhile.
        /// </summary>
        private void ClearCredentials()
        {
            usernameTextBox.Clear();
            passwordTextBox.Clear();
            showPasswordCheckBox.Checked = false;
        }

        private async void LoginButton_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(usernameTextBox.Text))
            {
                MessageBox.Show("Enter your username or email.", "Login", MessageBoxButtons.OK, MessageBoxIcon.Information);
                usernameTextBox.Focus();
                return;
            }

            loginButton.Enabled = false;
            registerButton.Enabled = false;
            Cursor = Cursors.WaitCursor;

            try
            {
                try
                {
                    var login = await StaffAuthService.AuthenticateAsync(usernameTextBox.Text, passwordTextBox.Text);
                    var staff = login.Account;
                    if (login.Status == StaffLoginStatus.PasswordSetupRequired && staff != null)
                    {
                        passwordTextBox.Clear();
                        staff = await CreateFirstPasswordAsync(staff);
                        if (staff == null)
                        {
                            return;
                        }
                    }

                    if (staff != null && await OpenStaffDashboardAsync(staff))
                    {
                        return;
                    }

                    // Patient account created by an administrator without a password: force the patient to create one.
                    var patient = await ClinicServices.Patients.FindAccountAsync(usernameTextBox.Text);
                    if (patient != null && PatientService.NeedsPassword(patient))
                    {
                        passwordTextBox.Clear();
                        patient = await CreateFirstPatientPasswordAsync(patient);
                        if (patient == null)
                        {
                            return;
                        }
                    }
                    else
                    {
                        patient = await ClinicServices.Patients.AuthenticateAsync(usernameTextBox.Text, passwordTextBox.Text);
                    }

                    if (patient != null)
                    {
                        PatientSession.Current = patient;
                        UserSession.Current = new AuthenticatedUser(patient.PatientCode, patient.FullName, "Patient", patient.UserId);
                        ClearCredentials();
                        await OnSignedInAsync();
                        Navigation.ShowPage<patientDashboard>();
                        return;
                    }
                }
                catch (Exception ex)
                {
                    passwordTextBox.Clear();
                    MessageBox.Show($"Login could not connect to the database.\n\n{ex.Message}", "Database unavailable", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                passwordTextBox.Clear();
                _ = AuditLog.TryLogFailedLoginAsync(usernameTextBox.Text);
                MessageBox.Show(
                    "Invalid username or password.",
                    "Login failed",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                passwordTextBox.Clear();
                MessageBox.Show($"Login could not connect to the database.\n\n{ex.Message}", "Database unavailable", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            finally
            {
                loginButton.Enabled = true;
                registerButton.Enabled = true;
                Cursor = Cursors.Default;
            }
        }

        /// <summary>Forces a user whose account has no password to create one. Returns null if they cancel.</summary>
        private async Task<StaffAccount?> CreateFirstPasswordAsync(StaffAccount staff)
        {
            using var dialog = new CreatePasswordDialog(staff.Username);
            if (dialog.ShowDialog(this) != DialogResult.OK)
            {
                MessageBox.Show("You must create a password before you can log in.", "Password required", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return null;
            }

            var updated = await StaffAuthService.SetFirstPasswordAsync(staff, dialog.Password);
            if (updated == null)
            {
                MessageBox.Show("The password could not be set because this account already has a password or was deactivated. Log in again.", "Password not set", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return null;
            }

            MessageBox.Show("Your password was created. Use it the next time you log in.", "Password created", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return updated;
        }

        /// <summary>Forces a patient whose account has no password to create one. Returns null if they cancel.</summary>
        private async Task<PatientAccount?> CreateFirstPatientPasswordAsync(PatientAccount patient)
        {
            using var dialog = new CreatePasswordDialog(usernameTextBox.Text.Trim());
            if (dialog.ShowDialog(this) != DialogResult.OK)
            {
                MessageBox.Show("You must create a password before you can log in.", "Password required", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return null;
            }

            var updated = await ClinicServices.Patients.SetFirstPasswordAsync(patient, dialog.Password);
            if (updated == null)
            {
                MessageBox.Show("The password could not be set because this account already has a password or was deactivated. Log in again.", "Password not set", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return null;
            }

            MessageBox.Show("Your password was created. Use it the next time you log in.", "Password created", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return updated;
        }

        private async Task<bool> OpenStaffDashboardAsync(StaffAccount staff)
        {
            if (staff.Role is not ("Administrator" or "Receptionist" or "Provider"))
            {
                return false;
            }

            PatientSession.Current = null;
            UserSession.Current = new AuthenticatedUser(staff.Username, staff.FullName, staff.Role, staff.UserId, staff.ProviderId);
            ClearCredentials();
            await OnSignedInAsync();
            switch (staff.Role)
            {
                case "Administrator":
                    Navigation.ShowPage<adminDashboard>();
                    break;
                case "Receptionist":
                    Navigation.ShowPage<receptionistDashboard>();
                    break;
                default:
                    Navigation.ShowPage<providerDashboard>();
                    break;
            }

            return true;
        }

        /// <summary>Loads clinic settings for the session and records the login (both best-effort).</summary>
        private static async Task OnSignedInAsync()
        {
            await ClinicSettings.TryLoadAsync();
            _ = AuditLog.TryLogAsync(AuditLog.Login);
        }

        private void RegisterButton_Click(object? sender, EventArgs e)
        {
            Navigation.ShowPage<Signup>();
        }
    }
}

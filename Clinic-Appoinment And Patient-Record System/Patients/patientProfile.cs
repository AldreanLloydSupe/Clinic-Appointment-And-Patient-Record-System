using System;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Clinic_Appoinment_And_Patient_Record_System.Patients
{
    public partial class patientProfile : Form
    {
        private readonly IFormNavigation navigation;
        private ReceptionData.PatientDetails? loadedProfile;

        public patientProfile()
        {
            InitializeComponent();
            CloseConfirmation.AttachExit(this);
            navigation = new FormNavigationService(this);
            welcomeLabel.Text = UserSession.WelcomeDisplay("Patient");
            PatientUi.AddMyRecordsButton(sidebarPanel, myProfileButton, () => navigation.ShowPage<patientMyRecords>());

            dashboardButton.Click += (_, _) => navigation.ReturnToRoot();
            bookAppointmentButton.Click += (_, _) => navigation.ShowPage<patientBookAppointment>();
            myAppointmentsButton.Click += (_, _) => navigation.ShowPage<patientMyAppointments>();
            myProfileButton.Click += (_, _) => Activate();
            logoutButton.Click += (_, _) => PatientUi.LogOut(this);

            dateOfBirthPicker.MinDate = new DateTime(1900, 1, 1);
            dateOfBirthPicker.MaxDate = DateTime.Today;
            saveChangesButton.Click += SaveChangesButton_Click;
            resetButton.Click += (_, _) => ShowProfile();
            changePasswordButton.Click += ChangePasswordButton_Click;

            Load += async (_, _) => await LoadProfileAsync();
        }

        private async Task LoadProfileAsync()
        {
            if (PatientSession.Current is not { } patient)
            {
                return;
            }

            SetBusy(true);
            try
            {
                loadedProfile = await PatientPortalData.GetProfileAsync(patient.PatientId);
                if (loadedProfile is null)
                {
                    MessageBox.Show(this, "Your patient record could not be found. Please contact the clinic.", "Profile", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                ShowProfile();
            }
            catch (Exception ex)
            {
                PatientUi.ShowDbError(this, "Your profile could not be loaded.", ex);
            }
            finally
            {
                SetBusy(false);
            }
        }

        private void ShowProfile()
        {
            if (loadedProfile is not { } profile)
            {
                return;
            }

            patientNumberTextBox.Text = profile.Number;
            firstNameTextBox.Text = profile.FirstName;
            lastNameTextBox.Text = profile.LastName;
            var dob = profile.DateOfBirth ?? DateTime.Today;
            dateOfBirthPicker.Value = dob < dateOfBirthPicker.MinDate ? dateOfBirthPicker.MinDate : dob > dateOfBirthPicker.MaxDate ? dateOfBirthPicker.MaxDate : dob;
            phoneTextBox.Text = profile.Phone;
            emailTextBox.Text = profile.Email.Length > 0 ? profile.Email : PatientSession.Current?.Email ?? string.Empty;
            emergencyContactTextBox.Text = profile.EmergencyContactName;
            emergencyPhoneTextBox.Text = profile.EmergencyContactPhone;
            consentCheckBox.Checked = profile.ConsentGiven;
            allergiesTextBox.Text = profile.Allergies.Length > 0 ? profile.Allergies : "None recorded";
            medicalHistoryTextBox.Text = profile.MedicalHistory.Length > 0 ? profile.MedicalHistory : "None recorded";
        }

        private async void SaveChangesButton_Click(object? sender, EventArgs e)
        {
            if (PatientUi.RequirePatient(this) is not { } patient)
            {
                return;
            }

            string firstName = firstNameTextBox.Text.Trim();
            string lastName = lastNameTextBox.Text.Trim();
            string phone = phoneTextBox.Text.Trim();
            string emergencyName = emergencyContactTextBox.Text.Trim();
            string emergencyPhone = emergencyPhoneTextBox.Text.Trim();

            if (firstName.Length == 0 || lastName.Length == 0 || phone.Length == 0 || emergencyName.Length == 0 || emergencyPhone.Length == 0)
            {
                Warn("Complete all fields marked with *.", firstName.Length == 0 ? firstNameTextBox : lastName.Length == 0 ? lastNameTextBox : phone.Length == 0 ? phoneTextBox : emergencyName.Length == 0 ? emergencyContactTextBox : emergencyPhoneTextBox);
                return;
            }

            if (!Signup.IsPhone(phone))
            {
                Warn("Enter a valid phone number (digits, spaces, +, - and parentheses; at least 7 digits).", phoneTextBox);
                return;
            }

            if (!Signup.IsPhone(emergencyPhone))
            {
                Warn("Enter a valid emergency phone number.", emergencyPhoneTextBox);
                return;
            }

            if (dateOfBirthPicker.Value.Date >= DateTime.Today)
            {
                Warn("Enter your date of birth.", dateOfBirthPicker);
                return;
            }

            SetBusy(true);
            try
            {
                await PatientPortalData.UpdateProfileAsync(patient.PatientId, patient.UserId, new PatientProfileInput(
                    firstName, lastName, dateOfBirthPicker.Value.Date, phone, emergencyName, emergencyPhone, consentCheckBox.Checked));

                // Keep the session and header in sync with the new name.
                PatientSession.Current = patient with { FullName = $"{firstName} {lastName}", Phone = phone };
                if (UserSession.Current is { } user)
                {
                    UserSession.Current = user with { DisplayName = $"{firstName} {lastName}" };
                }
                welcomeLabel.Text = UserSession.WelcomeDisplay("Patient");

                await AuditLog.TryLogAsync("Updated own profile", patient.PatientId);
                MessageBox.Show(this, "Your profile was saved.", "Profile updated", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                PatientUi.ShowDbError(this, "Your profile could not be saved.", ex);
            }
            finally
            {
                SetBusy(false);
            }

            await LoadProfileAsync();
        }

        private async void ChangePasswordButton_Click(object? sender, EventArgs e)
        {
            if (PatientUi.RequirePatient(this) is not { } patient)
            {
                return;
            }

            using var dialog = new PatientUi.ChangePasswordDialog();
            if (dialog.ShowDialog(this) != DialogResult.OK)
            {
                return;
            }

            SetBusy(true);
            try
            {
                if (await PatientPortalData.ChangePasswordAsync(patient.UserId, dialog.CurrentPassword, dialog.NewPassword))
                {
                    await AuditLog.TryLogAsync("Changed password");
                    MessageBox.Show(this, "Your password was changed. Use the new password next time you sign in.", "Password changed", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show(this, "Your current password is not correct. The password was not changed.", "Password not changed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(this, ex.Message, "Password not changed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                PatientUi.ShowDbError(this, "Your password could not be changed.", ex);
            }
            finally
            {
                SetBusy(false);
            }
        }

        private void Warn(string message, Control focus)
        {
            MessageBox.Show(this, message, "Check your details", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            focus.Focus();
        }

        private void SetBusy(bool busy)
        {
            UseWaitCursor = busy;
            saveChangesButton.Enabled = !busy;
            resetButton.Enabled = !busy;
            changePasswordButton.Enabled = !busy;
        }
    }
}

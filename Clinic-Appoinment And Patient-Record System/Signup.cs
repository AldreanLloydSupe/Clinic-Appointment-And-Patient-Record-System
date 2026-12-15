using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Clinic_Appoinment_And_Patient_Record_System
{
    public partial class Signup : NavigableForm
    {
        public Signup()
        {
            InitializeComponent();
            CloseConfirmation.AttachExit(this);
            dateOfBirthPicker.MaxDate = DateTime.Today;
            dateOfBirthPicker.MinDate = new DateTime(1900, 1, 1);
            dateOfBirthPicker.Value = DateTime.Today;
            backToLoginButton.Click += BackToLoginButton_Click;
            showPasswordCheckBox.CheckedChanged += (_, _) =>
            {
                bool showPassword = showPasswordCheckBox.Checked;
                passwordTextBox.UseSystemPasswordChar = !showPassword;
                confirmPasswordTextBox.UseSystemPasswordChar = !showPassword;
            };
        }

        private void BackToLoginButton_Click(object? sender, EventArgs e)
        {
            Close();
        }

        private async void registerButton_Click(object sender, EventArgs e)
        {
            if (new RequiredFields()
                .Check(string.IsNullOrWhiteSpace(firstNameTextBox.Text), "First name", firstNameTextBox)
                .Check(string.IsNullOrWhiteSpace(lastNameTextBox.Text), "Last name", lastNameTextBox)
                .Check(contactNumberTextBox.IsEmpty, "Contact number", contactNumberTextBox)
                .Check(string.IsNullOrWhiteSpace(emergencyContactNameTextBox.Text), "Emergency contact", emergencyContactNameTextBox)
                .Check(emergencyContactPhoneTextBox.IsEmpty, "Emergency phone", emergencyContactPhoneTextBox)
                .Check(string.IsNullOrWhiteSpace(usernameTextBox.Text), "Email", usernameTextBox)
                .Check(string.IsNullOrEmpty(passwordTextBox.Text), "Password", passwordTextBox)
                .Check(string.IsNullOrEmpty(confirmPasswordTextBox.Text), "Confirm password", confirmPasswordTextBox)
                .ShowIfMissing(this, "Registration required"))
            {
                return;
            }

            if (dateOfBirthPicker.Value.Date >= DateTime.Today)
            {
                MessageBox.Show("Select your date of birth.", "Check your details", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                dateOfBirthPicker.Focus();
                return;
            }

            string email = usernameTextBox.Text.Trim();
            int at = email.IndexOf('@');
            if (at <= 0 || at != email.LastIndexOf('@') || email.IndexOf('.', at) < at + 2 || email.EndsWith('.') || email.Contains(' '))
            {
                MessageBox.Show("Enter a valid email address, for example name@example.com.", "Check your details", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                usernameTextBox.Focus();
                return;
            }

            foreach (var phoneInput in new[] { contactNumberTextBox, emergencyContactPhoneTextBox })
            {
                if (!phoneInput.IsValid)
                {
                    MessageBox.Show(PhoneInput.InvalidMobileMessage, "Check your details", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    phoneInput.Focus();
                    return;
                }
            }

            int minimumLength = ClinicSettings.MinimumPasswordLength;
            if (passwordTextBox.Text.Length < minimumLength)
            {
                MessageBox.Show($"The password must be at least {minimumLength} characters.", "Check your details", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                passwordTextBox.Focus();
                return;
            }

            if (!passwordTextBox.Text.Equals(confirmPasswordTextBox.Text, StringComparison.Ordinal))
            {
                MessageBox.Show("The passwords do not match.", "Check your details", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                confirmPasswordTextBox.Focus();
                return;
            }

            try
            {
                registerButton.Enabled = false;
                Cursor = Cursors.WaitCursor;

                if (await AdminData.EmailInUseAsync(usernameTextBox.Text.Trim(), null))
                {
                    MessageBox.Show("An account with this email address already exists. Log in instead, or use a different email.", "Email already registered", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    usernameTextBox.Focus();
                    return;
                }

                await ClinicServices.Patients.RegisterAsync(
                    firstNameTextBox.Text,
                    lastNameTextBox.Text,
                    dateOfBirthPicker.Value.Date,
                    usernameTextBox.Text,
                    contactNumberTextBox.Value,
                    emergencyContactNameTextBox.Text,
                    emergencyContactPhoneTextBox.Value,
                    passwordTextBox.Text);
                MessageBox.Show("Patient account created. You can now log in.", "Registration complete", MessageBoxButtons.OK, MessageBoxIcon.Information);
                Close();
            }
            catch (MySqlConnector.MySqlException ex) when (ex.Number == 1062)
            {
                MessageBox.Show("An account with this email address already exists. Log in instead, or use a different email.", "Email already registered", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"The account could not be created. Check the database connection or email address.\n\n{ex.Message}", "Registration failed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            finally
            {
                registerButton.Enabled = true;
                Cursor = Cursors.Default;
            }
        }
    }
}

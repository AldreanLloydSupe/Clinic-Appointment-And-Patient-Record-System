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
            if (string.IsNullOrWhiteSpace(firstNameTextBox.Text) ||
                string.IsNullOrWhiteSpace(lastNameTextBox.Text) ||
                string.IsNullOrWhiteSpace(contactNumberTextBox.Text) ||
                string.IsNullOrWhiteSpace(emergencyContactNameTextBox.Text) ||
                string.IsNullOrWhiteSpace(emergencyContactPhoneTextBox.Text) ||
                string.IsNullOrWhiteSpace(usernameTextBox.Text) ||
                string.IsNullOrWhiteSpace(passwordTextBox.Text))
            {
                MessageBox.Show("Complete all registration fields.", "Registration required", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (!passwordTextBox.Text.Equals(confirmPasswordTextBox.Text, StringComparison.Ordinal))
            {
                MessageBox.Show("The passwords do not match.", "Registration failed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                registerButton.Enabled = false;
                Cursor = Cursors.WaitCursor;

                await ClinicServices.Patients.RegisterAsync(
                    firstNameTextBox.Text,
                    lastNameTextBox.Text,
                    dateOfBirthPicker.Value.Date,
                    usernameTextBox.Text,
                    contactNumberTextBox.Text,
                    emergencyContactNameTextBox.Text,
                    emergencyContactPhoneTextBox.Text,
                    passwordTextBox.Text);
                MessageBox.Show("Patient account created. You can now log in.", "Registration complete", MessageBoxButtons.OK, MessageBoxIcon.Information);
                Close();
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

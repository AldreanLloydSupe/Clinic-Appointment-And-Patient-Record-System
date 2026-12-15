using System;
using System.Drawing;
using System.Windows.Forms;

namespace Clinic_Appoinment_And_Patient_Record_System
{
    /// <summary>Shown at login when an account was created without a password.</summary>
    [System.ComponentModel.DesignerCategory("Code")]
    public sealed class CreatePasswordDialog : Form
    {
        private readonly TextBox passwordTextBox;
        private readonly TextBox confirmTextBox;

        public string Password => passwordTextBox.Text;

        public CreatePasswordDialog(string username)
        {
            Text = "Create your password";
            FormBorderStyle = FormBorderStyle.FixedDialog;
            StartPosition = FormStartPosition.CenterParent;
            MaximizeBox = false;
            MinimizeBox = false;
            ShowInTaskbar = false;
            Font = new Font("Segoe UI", 10F);
            ClientSize = new Size(420, 250);

            var infoLabel = new Label
            {
                Text = $"Welcome, {username}! Your account does not have a password yet.\nCreate one now (at least {StaffAuthService.MinimumPasswordLength} characters) to continue.",
                Location = new Point(20, 15),
                Size = new Size(380, 60)
            };
            var passwordLabel = new Label { Text = "New password", Location = new Point(20, 88), AutoSize = true };
            passwordTextBox = new TextBox { Location = new Point(160, 85), Width = 240, UseSystemPasswordChar = true };
            var confirmLabel = new Label { Text = "Confirm password", Location = new Point(20, 128), AutoSize = true };
            confirmTextBox = new TextBox { Location = new Point(160, 125), Width = 240, UseSystemPasswordChar = true };
            var showCheckBox = new CheckBox { Text = "Show password", Location = new Point(160, 160), AutoSize = true };
            showCheckBox.CheckedChanged += (_, _) =>
            {
                passwordTextBox.UseSystemPasswordChar = !showCheckBox.Checked;
                confirmTextBox.UseSystemPasswordChar = !showCheckBox.Checked;
            };

            var saveButton = new Button
            {
                Text = "Save password",
                Location = new Point(160, 200),
                Size = new Size(130, 34),
                BackColor = Color.FromArgb(0, 130, 120),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            var cancelButton = new Button
            {
                Text = "Cancel",
                Location = new Point(300, 200),
                Size = new Size(100, 34),
                DialogResult = DialogResult.Cancel
            };
            saveButton.Click += SaveButton_Click;

            Controls.AddRange(new Control[] { infoLabel, passwordLabel, passwordTextBox, confirmLabel, confirmTextBox, showCheckBox, saveButton, cancelButton });
            AcceptButton = saveButton;
            CancelButton = cancelButton;
        }

        private void SaveButton_Click(object? sender, EventArgs e)
        {
            if (passwordTextBox.Text.Length < StaffAuthService.MinimumPasswordLength)
            {
                MessageBox.Show($"The password must be at least {StaffAuthService.MinimumPasswordLength} characters.", "Password too short", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                passwordTextBox.Focus();
                return;
            }

            if (passwordTextBox.Text != confirmTextBox.Text)
            {
                MessageBox.Show("The passwords do not match.", "Passwords differ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                confirmTextBox.SelectAll();
                confirmTextBox.Focus();
                return;
            }

            DialogResult = DialogResult.OK;
            Close();
        }
    }
}

using System;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Clinic_Appoinment_And_Patient_Record_System.Patients
{
    /// <summary>Small UI helpers shared by the Patient screens.</summary>
    public static class PatientUi
    {
        public static readonly Color PrimaryColor = Color.FromArgb(35, 83, 125);
        public static readonly Color TextColor = Color.FromArgb(0, 55, 105);
        public static readonly Color MutedColor = Color.FromArgb(96, 108, 122);
        public static readonly Color DangerColor = Color.FromArgb(190, 43, 43);

        /// <summary>
        /// Adds the "My Records" sidebar button just above "My Profile", styled like it
        /// (the existing designer sidebars stay unchanged).
        /// </summary>
        public static Button AddMyRecordsButton(Panel sidebar, Button myProfileButton, Action open)
        {
            var button = new Button
            {
                Text = "My Records",
                Name = "myRecordsButton",
                Dock = DockStyle.Top,
                Size = myProfileButton.Size,
                BackColor = myProfileButton.BackColor,
                ForeColor = myProfileButton.ForeColor,
                Font = myProfileButton.Font,
                FlatStyle = FlatStyle.Flat,
                Padding = myProfileButton.Padding,
                TextAlign = ContentAlignment.MiddleLeft,
                UseVisualStyleBackColor = false,
                TabIndex = myProfileButton.TabIndex
            };
            button.FlatAppearance.BorderSize = 0;
            button.Click += (_, _) => open();

            sidebar.Controls.Add(button);
            // Top-docked controls stack from the end of the collection, so one index above
            // "My Profile" places the button directly above it.
            sidebar.Controls.SetChildIndex(button, sidebar.Controls.GetChildIndex(myProfileButton) + 1);
            return button;
        }

        /// <summary>Confirms, signs out and returns to the login screen.</summary>
        public static void LogOut(Form current) => LogoutHelper.ConfirmLogOut<patientDashboard>(current);

        /// <summary>The signed-in patient, or null (after showing a message) when the session is missing.</summary>
        public static PatientAccount? RequirePatient(IWin32Window owner)
        {
            if (PatientSession.Current is { } patient)
            {
                return patient;
            }

            MessageBox.Show(owner, "Your session has ended. Please sign in again.", "Sign in required", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return null;
        }

        /// <summary>Colours the "Status" column of an appointments grid (also used by the provider screens).</summary>
        public static void FormatStatusCell(DataGridView grid, DataGridViewCellFormattingEventArgs e, DataGridViewColumn statusColumn)
        {
            if (e.RowIndex < 0 || e.CellStyle is null || grid.Columns[e.ColumnIndex] != statusColumn || e.Value is not string status)
            {
                return;
            }

            e.CellStyle.ForeColor = StatusColors.For(status);
            e.CellStyle.SelectionForeColor = StatusColors.For(status);
            e.CellStyle.Font = UiFonts.Bold9;
        }

        public static void ShowDbError(IWin32Window owner, string message, Exception ex) =>
            MessageBox.Show(owner, $"{message}\n\n{ex.Message}", "Database unavailable", MessageBoxButtons.OK, MessageBoxIcon.Warning);

        /// <summary>Lets the patient pick a new date and a free time for an existing appointment.</summary>
        [System.ComponentModel.DesignerCategory("Code")]
        public sealed class RescheduleDialog : Form
        {
            private readonly ReceptionData.AppointmentItem appointment;
            private readonly DateTimePicker datePicker;
            private readonly ListBox slotsList;
            private readonly Label infoLabel;
            private readonly Button saveButton;
            private int loadVersion;

            public DateTime? SelectedStart => slotsList.SelectedItem is SlotItem slot ? slot.Start : null;

            public RescheduleDialog(ReceptionData.AppointmentItem appointment)
            {
                this.appointment = appointment;
                Text = "Reschedule appointment";
                FormBorderStyle = FormBorderStyle.FixedDialog;
                StartPosition = FormStartPosition.CenterParent;
                MaximizeBox = false;
                MinimizeBox = false;
                ShowInTaskbar = false;
                Font = new Font("Segoe UI", 9F);
                ClientSize = new Size(420, 420);
                BackColor = Color.White;

                var header = new Label
                {
                    Text = $"{appointment.TypeName} with {appointment.ProviderName}\nCurrently {appointment.Start:dddd, MMM d, yyyy h:mm tt}",
                    ForeColor = TextColor,
                    Location = new Point(16, 14),
                    Size = new Size(388, 44)
                };
                var dateLabel = new Label { Text = "New date", ForeColor = TextColor, Location = new Point(16, 66), AutoSize = true };
                datePicker = new DateTimePicker
                {
                    Format = DateTimePickerFormat.Custom,
                    CustomFormat = "dddd, MMMM d, yyyy",
                    Location = new Point(16, 90),
                    Width = 388,
                    // Like new bookings, a patient can only move an appointment to tomorrow or later.
                    MaxDate = DateTime.Today.AddDays(Math.Max(1, ClinicSettings.MaxBookingDaysAhead)),
                    MinDate = ReceptionData.EarliestPatientBookingDate,
                    TabIndex = 0
                };
                datePicker.Value = Clamp(appointment.Start.Date, datePicker.MinDate, datePicker.MaxDate);

                var slotsLabel = new Label { Text = "Available times", ForeColor = TextColor, Location = new Point(16, 128), AutoSize = true };
                slotsList = new ListBox { Location = new Point(16, 152), Size = new Size(388, 184), IntegralHeight = false, TabIndex = 1 };
                infoLabel = new Label { ForeColor = MutedColor, Location = new Point(16, 340), Size = new Size(388, 22) };

                saveButton = new Button
                {
                    Text = "Reschedule",
                    BackColor = PrimaryColor,
                    ForeColor = Color.White,
                    FlatStyle = FlatStyle.Flat,
                    Location = new Point(188, 370),
                    Size = new Size(120, 36),
                    Enabled = false,
                    TabIndex = 2
                };
                saveButton.FlatAppearance.BorderSize = 0;
                var cancelButton = new Button
                {
                    Text = "Back",
                    DialogResult = DialogResult.Cancel,
                    FlatStyle = FlatStyle.Flat,
                    Location = new Point(316, 370),
                    Size = new Size(88, 36),
                    TabIndex = 3
                };

                saveButton.Click += (_, _) => { if (SelectedStart != null) DialogResult = DialogResult.OK; };
                slotsList.SelectedIndexChanged += (_, _) => saveButton.Enabled = SelectedStart != null;
                slotsList.DoubleClick += (_, _) => { if (SelectedStart != null) DialogResult = DialogResult.OK; };
                datePicker.ValueChanged += async (_, _) => await LoadSlotsAsync();
                Shown += async (_, _) => await LoadSlotsAsync();

                Controls.AddRange(new Control[] { header, dateLabel, datePicker, slotsLabel, slotsList, infoLabel, saveButton, cancelButton });
                AcceptButton = saveButton;
                CancelButton = cancelButton;
                ButtonStyles.GreyWhenDisabled(this);
            }

            private async Task LoadSlotsAsync()
            {
                int version = ++loadVersion;
                slotsList.Items.Clear();
                saveButton.Enabled = false;
                infoLabel.Text = "Loading available times...";
                try
                {
                    var slots = await ReceptionData.GetFreeSlotsAsync(appointment.ProviderId, datePicker.Value.Date, appointment.DurationMinutes, appointment.Id);
                    if (version != loadVersion)
                    {
                        return;
                    }

                    foreach (var slot in slots)
                    {
                        slotsList.Items.Add(new SlotItem(slot));
                    }

                    infoLabel.Text = slots.Count == 0
                        ? "No free times on this day. Try another date."
                        : $"{slots.Count} free time(s). Rescheduled requests must be confirmed again.";
                }
                catch (Exception ex)
                {
                    if (version == loadVersion)
                    {
                        infoLabel.Text = "Times could not be loaded.";
                        ShowDbError(this, "Available times could not be loaded.", ex);
                    }
                }
            }

            private static DateTime Clamp(DateTime value, DateTime min, DateTime max) =>
                value < min ? min : value > max ? max : value;

            private sealed record SlotItem(DateTime Start)
            {
                public override string ToString() => Start.ToString("h:mm tt", CultureInfo.CurrentCulture);
            }
        }

        /// <summary>Asks for the current password and a new one (entered twice).</summary>
        [System.ComponentModel.DesignerCategory("Code")]
        public sealed class ChangePasswordDialog : Form
        {
            private readonly TextBox currentBox;
            private readonly TextBox newBox;
            private readonly TextBox confirmBox;

            public string CurrentPassword => currentBox.Text;
            public string NewPassword => newBox.Text;

            public ChangePasswordDialog()
            {
                Text = "Change password";
                FormBorderStyle = FormBorderStyle.FixedDialog;
                StartPosition = FormStartPosition.CenterParent;
                MaximizeBox = false;
                MinimizeBox = false;
                ShowInTaskbar = false;
                Font = new Font("Segoe UI", 9F);
                ClientSize = new Size(380, 290);
                BackColor = Color.White;

                currentBox = AddField("Current password", 16, 0);
                newBox = AddField($"New password (at least {ClinicSettings.MinimumPasswordLength} characters)", 82, 1);
                confirmBox = AddField("Confirm new password", 148, 2);

                var okButton = new Button
                {
                    Text = "Change password",
                    BackColor = PrimaryColor,
                    ForeColor = Color.White,
                    FlatStyle = FlatStyle.Flat,
                    Location = new Point(126, 232),
                    Size = new Size(146, 38),
                    TabIndex = 3
                };
                okButton.FlatAppearance.BorderSize = 0;
                var cancelButton = new Button
                {
                    Text = "Cancel",
                    DialogResult = DialogResult.Cancel,
                    FlatStyle = FlatStyle.Flat,
                    Location = new Point(280, 232),
                    Size = new Size(84, 38),
                    TabIndex = 4
                };
                okButton.Click += OkButton_Click;

                Controls.Add(okButton);
                Controls.Add(cancelButton);
                AcceptButton = okButton;
                CancelButton = cancelButton;
            }

            private TextBox AddField(string caption, int top, int tabIndex)
            {
                Controls.Add(new Label { Text = caption, ForeColor = TextColor, Location = new Point(16, top), AutoSize = true });
                var box = new TextBox
                {
                    Location = new Point(16, top + 24),
                    Width = 348,
                    UseSystemPasswordChar = true,
                    MaxLength = 128,
                    TabIndex = tabIndex
                };
                Controls.Add(box);
                return box;
            }

            private void OkButton_Click(object? sender, EventArgs e)
            {
                if (currentBox.Text.Length == 0)
                {
                    Warn("Enter your current password.", currentBox);
                    return;
                }

                if (newBox.Text.Length < ClinicSettings.MinimumPasswordLength)
                {
                    Warn($"The new password must be at least {ClinicSettings.MinimumPasswordLength} characters.", newBox);
                    return;
                }

                if (newBox.Text != confirmBox.Text)
                {
                    Warn("The new passwords do not match.", confirmBox);
                    return;
                }

                if (newBox.Text == currentBox.Text)
                {
                    Warn("The new password must be different from the current one.", newBox);
                    return;
                }

                DialogResult = DialogResult.OK;
            }

            private void Warn(string message, Control focus)
            {
                MessageBox.Show(this, message, "Change password", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                focus.Focus();
            }
        }
    }
}

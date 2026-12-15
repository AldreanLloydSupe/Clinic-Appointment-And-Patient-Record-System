using System;
using System.Drawing;
using System.Globalization;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Clinic_Appoinment_And_Patient_Record_System.Receptionist
{
    /// <summary>
    /// Front desk pop-up for moving an appointment: pick a new date and free time, and (when the patient can
    /// sign in) write a message. The patient then accepts the new time online before the front desk confirms it.
    /// For walk-in patients without a portal account the new time is confirmed directly.
    /// </summary>
    public sealed class RescheduleProposalDialog : Form
    {
        private static readonly Color Primary = Color.FromArgb(0, 150, 136);
        private static readonly Color TextColor = Color.FromArgb(43, 51, 58);
        private static readonly Color Muted = Color.FromArgb(105, 112, 120);

        private readonly ReceptionData.AppointmentItem appointment;
        private readonly DateTimePicker datePicker;
        private readonly ListBox slotsList;
        private readonly Label slotsInfoLabel;
        private readonly TextBox messageBox;
        private readonly Button sendButton;
        private string lastSuggestedMessage = string.Empty;
        private int loadVersion;

        public DateTime? SelectedStart => slotsList.SelectedItem is SlotItem slot ? slot.Start : null;

        /// <summary>The message for the patient (empty for walk-in patients without a portal account).</summary>
        public string Message => appointment.PatientHasPortal ? messageBox.Text.Trim() : string.Empty;

        public RescheduleProposalDialog(ReceptionData.AppointmentItem appointment)
        {
            this.appointment = appointment;
            bool online = appointment.PatientHasPortal;

            Text = "Reschedule appointment";
            FormBorderStyle = FormBorderStyle.FixedDialog;
            StartPosition = FormStartPosition.CenterParent;
            MaximizeBox = false;
            MinimizeBox = false;
            ShowInTaskbar = false;
            Font = new Font("Segoe UI", 9.5F);
            BackColor = Color.White;
            ClientSize = new Size(560, online ? 560 : 440);

            var header = new Label
            {
                Text = $"{appointment.PatientName}  ({appointment.PatientNumber})\n" +
                       $"{appointment.TypeName} with {appointment.ProviderName}\n" +
                       $"Currently: {appointment.Start:dddd, MMMM d, yyyy 'at' h:mm tt}  [{appointment.Status}]",
                ForeColor = TextColor,
                Location = new Point(18, 14),
                Size = new Size(524, 62)
            };

            var dateLabel = new Label { Text = "New date *", ForeColor = TextColor, Location = new Point(18, 86), AutoSize = true };
            datePicker = new DateTimePicker
            {
                Format = DateTimePickerFormat.Custom,
                CustomFormat = "dddd, MMMM d, yyyy",
                Location = new Point(18, 108),
                Width = 260,
                MinDate = DateTime.Today,
                MaxDate = DateTime.Today.AddDays(365),
                TabIndex = 0
            };
            datePicker.Value = appointment.Start.Date < DateTime.Today ? DateTime.Today : appointment.Start.Date;

            var slotsLabel = new Label { Text = "Free times *", ForeColor = TextColor, Location = new Point(18, 144), AutoSize = true };
            slotsList = new ListBox
            {
                Location = new Point(18, 166),
                Size = new Size(260, 196),
                IntegralHeight = false,
                TabIndex = 1
            };
            slotsInfoLabel = new Label { ForeColor = Muted, Location = new Point(18, 366), Size = new Size(524, 22) };

            var messageLabel = new Label
            {
                Text = online ? "Message to the patient" : "Walk-in patient (no online account)",
                ForeColor = TextColor,
                Location = new Point(296, 144),
                AutoSize = true
            };
            messageBox = new TextBox
            {
                Multiline = true,
                ScrollBars = ScrollBars.Vertical,
                MaxLength = 300,
                Location = new Point(296, 166),
                Size = new Size(246, 196),
                TabIndex = 2,
                Visible = online
            };
            var walkInNote = new Label
            {
                Text = "This patient cannot reply online. Agree the new time with them in person or by phone; " +
                       "it is saved as Confirmed straight away.",
                ForeColor = Muted,
                Location = new Point(296, 166),
                Size = new Size(246, 120),
                Visible = !online
            };

            var flowNote = new Label
            {
                Text = online
                    ? "The patient will see the new time and this message in their portal. After they accept it, " +
                      "the appointment returns to Pending requests for you to confirm. Only confirmed appointments can be checked in."
                    : string.Empty,
                ForeColor = Muted,
                Location = new Point(18, 396),
                Size = new Size(524, 60),
                Visible = online
            };

            int buttonsTop = online ? 504 : 384;
            sendButton = new Button
            {
                Text = online ? "Send to patient" : "Save && confirm",
                BackColor = Primary,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                Location = new Point(346, buttonsTop),
                Size = new Size(118, 38),
                Enabled = false,
                TabIndex = 3
            };
            sendButton.FlatAppearance.BorderSize = 0;
            var backButton = new Button
            {
                Text = "Back",
                DialogResult = DialogResult.Cancel,
                FlatStyle = FlatStyle.Flat,
                Location = new Point(472, buttonsTop),
                Size = new Size(70, 38),
                TabIndex = 4
            };

            sendButton.Click += SendButton_Click;
            slotsList.SelectedIndexChanged += (_, _) => OnSlotChanged();
            datePicker.ValueChanged += async (_, _) => await LoadSlotsAsync();
            Shown += async (_, _) => await LoadSlotsAsync();

            Controls.AddRange(new Control[]
            {
                header, dateLabel, datePicker, slotsLabel, slotsList, slotsInfoLabel,
                messageLabel, messageBox, walkInNote, flowNote, sendButton, backButton
            });
            CancelButton = backButton;
            ButtonStyles.GreyWhenDisabled(this);
        }

        private void OnSlotChanged()
        {
            sendButton.Enabled = SelectedStart != null;
            if (SelectedStart is not DateTime start || !appointment.PatientHasPortal)
            {
                return;
            }

            // Keep the suggested text in step with the chosen time, unless the receptionist has written their own.
            string suggestion = $"Sorry, the time you requested ({appointment.Start:MMM d, h:mm tt}) is not available. " +
                                $"We can see you on {start:dddd, MMMM d 'at' h:mm tt} instead. " +
                                "Please accept the new time in My Appointments, or choose another time.";
            if (messageBox.Text.Trim().Length == 0 || messageBox.Text == lastSuggestedMessage)
            {
                messageBox.Text = suggestion;
                lastSuggestedMessage = suggestion;
            }
        }

        private void SendButton_Click(object? sender, EventArgs e)
        {
            if (new RequiredFields()
                .Check(SelectedStart is null, "New time (pick one of the free times)", slotsList)
                .Check(appointment.PatientHasPortal && messageBox.Text.Trim().Length == 0, "Message to the patient", messageBox)
                .ShowIfMissing(this, "Reschedule appointment"))
            {
                return;
            }

            if (SelectedStart == appointment.Start)
            {
                MessageBox.Show(this, "That is the current time of this appointment. Pick a different time.", "Reschedule appointment",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            DialogResult = DialogResult.OK;
        }

        private async Task LoadSlotsAsync()
        {
            int version = ++loadVersion;
            slotsList.Items.Clear();
            sendButton.Enabled = false;
            slotsInfoLabel.Text = "Loading free times...";
            try
            {
                var slots = await ReceptionData.GetFreeSlotsAsync(appointment.ProviderId, datePicker.Value.Date, appointment.DurationMinutes, appointment.Id);
                if (version != loadVersion || IsDisposed)
                {
                    return;
                }

                foreach (var slot in slots)
                {
                    if (slot > DateTime.Now)
                    {
                        slotsList.Items.Add(new SlotItem(slot));
                    }
                }

                slotsInfoLabel.Text = slotsList.Items.Count == 0
                    ? $"{appointment.ProviderName} has no free {appointment.DurationMinutes}-minute times on this day. Try another date."
                    : $"{slotsList.Items.Count} free time(s) with {appointment.ProviderName} ({appointment.DurationMinutes} min).";
            }
            catch (Exception ex)
            {
                if (version == loadVersion && !IsDisposed)
                {
                    slotsInfoLabel.Text = "Free times could not be loaded.";
                    MessageBox.Show(this, $"Free times could not be loaded.\n\n{ex.Message}", "Database unavailable", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
        }

        private sealed record SlotItem(DateTime Start)
        {
            public override string ToString() => Start.ToString("h:mm tt", CultureInfo.CurrentCulture);
        }
    }
}

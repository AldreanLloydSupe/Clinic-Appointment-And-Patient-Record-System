using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Clinic_Appoinment_And_Patient_Record_System.Provider
{
    public partial class providerDashboard : Form
    {
        private readonly IFormNavigation navigation;

        public providerDashboard()
        {
            InitializeComponent();
            CloseConfirmation.AttachExit(this);
            logoutButton.Click += (_, _) => LogoutHelper.ConfirmLogOut<providerDashboard>(this);
            navigation = new FormNavigationService(this);
            roleLabel.Text = UserSession.RoleDisplay("Provider", "Dr. Provider 1");
            queueButton.Click += (_, _) => Activate();
            scheduleButton.Click += ScheduleButton_Click;
            noteButton.Click += NoteButton_Click;
            startVisitButton.Click += StartVisitButton_Click;
            openNoteButton.Click += OpenNoteButton_Click;
        }

        private void StartVisitButton_Click(object? sender, EventArgs e)
        {
            if (appointmentsGrid.CurrentRow is not { IsNewRow: false })
            {
                MessageBox.Show("Select an appointment before starting a visit.", "Appointment required", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            MessageBox.Show("The selected visit will be connected to the provider visit workflow.", "Start visit", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void OpenNoteButton_Click(object? sender, EventArgs e)
        {
            if (appointmentsGrid.CurrentRow is not { IsNewRow: false })
            {
                MessageBox.Show("Select an appointment before opening a note.", "Appointment required", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            MessageBox.Show("Visit notes will be connected to the selected visit.", "Visit note", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void ScheduleButton_Click(object? sender, EventArgs e)
        {
            navigation.ShowPage<providerSchedule>();
        }

        private void NoteButton_Click(object? sender, EventArgs e)
        {
            navigation.ShowPage<providerVisitnote>();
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

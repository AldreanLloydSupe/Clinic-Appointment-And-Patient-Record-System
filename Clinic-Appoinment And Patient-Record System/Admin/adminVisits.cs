using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using Clinic_Appoinment_And_Patient_Record_System;

namespace Clinic_Appoinment_And_Patient_Record_System.Admin
{
    public partial class adminVisits : Form
    {
        private readonly IFormNavigation navigation;

        public adminVisits()
        {
            InitializeComponent();
            roleLabel.Text = UserSession.RoleDisplay("Administrator", "Administrator");
            navigation = new FormNavigationService(this);
            dashboardButton.Click += (_, _) => navigation.ReturnToRoot();
            patientsButton.Click += (_, _) => navigation.ShowPage<patiendRecords>();
            appointmentsButton.Click += (_, _) => navigation.ShowPage<adminAppointment>();
            visitsButton.Click += (_, _) => Activate();
            billingButton.Click += (_, _) => navigation.ShowPage<adminBilling>();
            reportsButton.Click += (_, _) => navigation.ShowPage<adminReports>();
            queueGrid.SelectionChanged += QueueGrid_SelectionChanged;
            saveDraftButton.Click += SaveDraftButton_Click;
            completeButton.Click += CompleteButton_Click;
            cancelVisitButton.Click += CancelVisitButton_Click;
            SetVisitEditingEnabled(false);
        }

        private void QueueGrid_SelectionChanged(object? sender, EventArgs e)
        {
            var hasVisit = queueGrid.CurrentRow is { IsNewRow: false };
            SetVisitEditingEnabled(hasVisit);
            if (hasVisit)
            {
                visitStatusValueLabel.Text = "Scheduled";
                visitStatusComboBox.SelectedItem = "Scheduled";
            }
        }

        private void SetVisitEditingEnabled(bool enabled)
        {
            patientDetailsTextBox.Enabled = enabled;
            providerDetailsTextBox.Enabled = enabled;
            visitDatePicker.Enabled = enabled;
            visitStatusComboBox.Enabled = enabled;
            chiefComplaintTextBox.Enabled = enabled;
            observationsTextBox.Enabled = enabled;
            diagnosisTextBox.Enabled = enabled;
            treatmentPlanTextBox.Enabled = enabled;
            saveDraftButton.Enabled = enabled;
            completeButton.Enabled = enabled;
            cancelVisitButton.Enabled = enabled;
            visitStatusValueLabel.Text = enabled ? visitStatusValueLabel.Text : "No visit selected";
        }

        private void SaveDraftButton_Click(object? sender, EventArgs e)
        {
            if (!HasSelectedVisit())
            {
                ShowNoVisitSelected();
                return;
            }

            visitStatusComboBox.SelectedItem = "In consultation";
            visitStatusValueLabel.Text = "Draft saved";
            MessageBox.Show("The visit draft is ready to be saved when database storage is connected.", "Visit draft", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void CompleteButton_Click(object? sender, EventArgs e)
        {
            if (!HasSelectedVisit())
            {
                ShowNoVisitSelected();
                return;
            }

            if (string.IsNullOrWhiteSpace(chiefComplaintTextBox.Text) &&
                string.IsNullOrWhiteSpace(diagnosisTextBox.Text) &&
                string.IsNullOrWhiteSpace(treatmentPlanTextBox.Text))
            {
                MessageBox.Show("Add at least a chief complaint, diagnosis, or treatment plan before completing the visit.", "Incomplete visit", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            visitStatusComboBox.SelectedItem = "Completed";
            visitStatusValueLabel.Text = "Completed";
            MessageBox.Show("The visit is marked as completed locally. It can later trigger billing when database storage is added.", "Visit completed", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void CancelVisitButton_Click(object? sender, EventArgs e)
        {
            if (!HasSelectedVisit())
            {
                ShowNoVisitSelected();
                return;
            }

            if (MessageBox.Show("Cancel this visit? A cancellation reason can be required when the database is connected.", "Cancel visit", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                visitStatusComboBox.SelectedItem = "Cancelled";
                visitStatusValueLabel.Text = "Cancelled";
            }
        }

        private bool HasSelectedVisit()
        {
            return queueGrid.CurrentRow is { IsNewRow: false };
        }

        private static void ShowNoVisitSelected()
        {
            MessageBox.Show("Select a visit from today's queue first.", "No visit selected", MessageBoxButtons.OK, MessageBoxIcon.Information);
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

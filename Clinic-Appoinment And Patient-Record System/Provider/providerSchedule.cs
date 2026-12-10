using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Clinic_Appoinment_And_Patient_Record_System.Provider
{
    public partial class providerSchedule : Form
    {
        private readonly IFormNavigation navigation;

        public providerSchedule()
        {
            InitializeComponent();
            CloseConfirmation.AttachExit(this);
            logoutButton.Click += (_, _) => LogoutHelper.ConfirmLogOut<providerDashboard>(this);
            navigation = new FormNavigationService(this);
            roleLabel.Text = UserSession.RoleDisplay("Provider", "Dr. Provider 1");
            queueButton.Click += (_, _) => navigation.ReturnToRoot();
            scheduleButton.Click += (_, _) => Activate();
            noteButton.Click += (_, _) =>
            {
                navigation.ShowPage<providerVisitnote>();
            };
            Load += ProviderSchedule_Load;
        }

        private void ProviderSchedule_Load(object? sender, EventArgs e)
        {
            scheduleGrid.Rows.Clear();
            for (var hour = 9; hour <= 16; hour++)
            {
                AddSlot($"{hour:00}:00", hour is >= 12 and < 13 ? "Break" : "Available");
                AddSlot($"{hour:00}:30", hour is >= 12 and < 13 ? "Break" : "Available");
            }
        }

        private void AddSlot(string slot, string status)
        {
            var rowIndex = scheduleGrid.Rows.Add(slot, "", status);
            scheduleGrid.Rows[rowIndex].DefaultCellStyle.ForeColor = status == "Break" ? Color.FromArgb(90, 90, 90) : Color.FromArgb(0, 110, 70);
            if (status == "Break") scheduleGrid.Rows[rowIndex].DefaultCellStyle.BackColor = Color.FromArgb(232, 235, 239);
        }

        private static void ShowUnavailableSection(string sectionName)
        {
            MessageBox.Show($"The {sectionName} section is not available yet.", "Coming soon", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}

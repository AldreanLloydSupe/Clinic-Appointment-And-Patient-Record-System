using System;
using System.Drawing;
using System.Windows.Forms;
using Clinic_Appoinment_And_Patient_Record_System.Admin;

namespace Clinic_Appoinment_And_Patient_Record_System.Receptionist
{
    public partial class receptionistDashboard : Form
    {
        private readonly IFormNavigation navigation;

        public receptionistDashboard()
        {
            InitializeComponent();
            navigation = new FormNavigationService(this);
            dateLabel.Text = DateTime.Now.ToString("dddd, MMMM d, yyyy\nh:mm tt");

            dashboardButton.Click += (_, _) => navigation.ReturnToRoot();
            patientsButton.Click += (_, _) => navigation.ShowPage<receptionistPatients>();
            appointmentsButton.Click += (_, _) => navigation.ShowPage<receptionistAppointments>();
            billingButton.Click += (_, _) => navigation.ShowPage<receptionistBilling>();
            logoutButton.Click += (_, _) => Close();
            checkInButton.Click += (_, _) => SetSelectedAppointmentStatus("Checked In");
            noShowButton.Click += (_, _) => SetSelectedAppointmentStatus("No-Show");
            refreshButton.Click += (_, _) => ApplyStatusColors(scheduleGrid);

            ApplyStatusColors(scheduleGrid);
            ApplyStatusColors(providerQueueGrid);
        }

        private void SetSelectedAppointmentStatus(string status)
        {
            if (scheduleGrid.CurrentRow == null)
            {
                return;
            }

            scheduleGrid.CurrentRow.Cells[4].Value = status;
            ApplyStatusColors(scheduleGrid);
        }

        private static void ApplyStatusColors(DataGridView grid)
        {
            foreach (DataGridViewRow row in grid.Rows)
            {
                foreach (DataGridViewCell cell in row.Cells)
                {
                    var color = cell.Value?.ToString() switch
                    {
                        "Completed" => Color.FromArgb(48, 125, 62),
                        "In Progress" => Color.FromArgb(112, 47, 145),
                        "Requested" => Color.FromArgb(218, 145, 0),
                        "Confirmed" or "Checked In" => Color.FromArgb(0, 130, 120),
                        _ => Color.Empty
                    };

                    if (color != Color.Empty)
                    {
                        cell.Style.ForeColor = color;
                        cell.Style.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
                    }
                }
            }
        }

        private void clinicNameLabel_Click(object sender, EventArgs e)
        {

        }

        private void titleLabel_Click(object sender, EventArgs e)
        {

        }
    }
}
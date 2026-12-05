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
    public partial class adminUsers : Form
    {
        private readonly IFormNavigation navigation;
        private readonly DataTable usersTable = new DataTable();
        private string activeFilter = string.Empty;

        public adminUsers()
        {
            InitializeComponent();
            roleLabel.Text = UserSession.RoleDisplay("Administrator", "Administrator");
            navigation = new FormNavigationService(this);

            dashboardButton.Click += (_, _) => navigation.ReturnToRoot();
            patientsButton.Click += (_, _) => navigation.ShowPage<patiendRecords>();
            appointmentsButton.Click += (_, _) => navigation.ShowPage<adminAppointment>();
            schedulesButton.Click += (_, _) => navigation.ShowPage<adminAppointment>();
            visitsButton.Click += (_, _) => navigation.ShowPage<adminVisits>();
            billingButton.Click += (_, _) => navigation.ShowPage<adminBilling>();
            reportsButton.Click += (_, _) => navigation.ShowPage<adminReports>();
            btnUsers.Click += (_, _) => Activate();

            CreateDemoUsers();
            searchTextBox.TextChanged += (_, _) => ApplyUserFilter();
            allButton.Click += (_, _) => SetFilter(string.Empty);
            newRequestsButton.Click += (_, _) => SetFilter("Pending");
            patientFilterButton.Click += (_, _) => SetFilter("Patient");
            providerFilterButton.Click += (_, _) => SetFilter("Provider");
            receptionistFilterButton.Click += (_, _) => SetFilter("Receptionist");
            usersGrid.SelectionChanged += UsersGrid_SelectionChanged;
            usersGrid.CellFormatting += UsersGrid_CellFormatting;
        }

        private void CreateDemoUsers()
        {
            usersTable.Columns.Add("Name");
            usersTable.Columns.Add("Username");
            usersTable.Columns.Add("Role");
            usersTable.Columns.Add("Status");
            usersTable.Columns.Add("Registered");

            usersGrid.DataSource = usersTable;
            UpdateFilterCounts();
        }

        private void UpdateFilterCounts()
        {
            allButton.Text = $"All {usersTable.Rows.Count}";
            newRequestsButton.Text = $"New requests {usersTable.Select("Status = 'Pending'").Length}";
            patientFilterButton.Text = $"Patient {usersTable.Select("Role = 'Patient'").Length}";
            providerFilterButton.Text = $"Provider {usersTable.Select("Role = 'Provider'").Length}";
            receptionistFilterButton.Text = $"Receptionist {usersTable.Select("Role = 'Receptionist'").Length}";
        }

        private void SetFilter(string filter)
        {
            activeFilter = filter;
            ApplyUserFilter();
        }

        private void ApplyUserFilter()
        {
            string search = searchTextBox.Text.Replace("'", "''").Trim();
            List<string> filters = new List<string>();

            if (!string.IsNullOrEmpty(activeFilter))
            {
                filters.Add(activeFilter == "Pending"
                    ? "Status = 'Pending'"
                    : $"Role = '{activeFilter}'");
            }

            if (!string.IsNullOrEmpty(search))
            {
                filters.Add($"(Name LIKE '%{search}%' OR Username LIKE '%{search}%')");
            }

            usersTable.DefaultView.RowFilter = string.Join(" AND ", filters);
            statusLabel.Text = usersTable.DefaultView.Count == 1
                ? "1 user found. Select a user to review or change their role."
                : $"{usersTable.DefaultView.Count} users found. Select a user to review or change their role.";
        }

        private void UsersGrid_SelectionChanged(object? sender, EventArgs e)
        {
            if (usersGrid.CurrentRow == null || usersGrid.CurrentRow.DataBoundItem is not DataRowView selectedUser)
            {
                detailsEmptyLabel.Text = "No user selected.";
                return;
            }

            detailsEmptyLabel.Text = $"{selectedUser["Name"]}\r\n{selectedUser["Username"]}  •  {selectedUser["Role"]}\r\nStatus: {selectedUser["Status"]}";
        }

        private static void UsersGrid_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex != 3 || e.Value is not string status)
            {
                return;
            }

            e.CellStyle.ForeColor = status switch
            {
                "Active" => Color.FromArgb(60, 210, 135),
                "Pending" => Color.FromArgb(255, 190, 45),
                "Disabled" => Color.FromArgb(255, 80, 80),
                _ => Color.White
            };
        }
    }
}

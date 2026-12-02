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
    public partial class adminBilling : Form
    {
        private readonly IFormNavigation navigation;
        private decimal amountPaid;

        public adminBilling()
        {
            InitializeComponent();
            roleLabel.Text = UserSession.RoleDisplay("Administrator", "Administrator");
            navigation = new FormNavigationService(this);
            dashboardButton.Click += (_, _) => navigation.ReturnToRoot();
            patientsButton.Click += (_, _) => navigation.ShowPage<patiendRecords>();
            appointmentsButton.Click += (_, _) => navigation.ShowPage<adminAppointment>();
            visitsButton.Click += (_, _) => navigation.ShowPage<adminVisits>();
            billingButton.Click += (_, _) => Activate();
            reportsButton.Click += (_, _) => navigation.ShowPage<adminReports>();
            addChargeButton.Click += AddChargeButton_Click;
            removeChargeButton.Click += RemoveChargeButton_Click;
            chargesGrid.CellValueChanged += ChargesGrid_CellValueChanged;
            chargesGrid.RowsAdded += (_, _) => RecalculateTotals();
            chargesGrid.RowsRemoved += (_, _) => RecalculateTotals();
            savePaymentButton.Click += SavePaymentButton_Click;
            printReceiptButton.Click += PrintReceiptButton_Click;
            RecalculateTotals();
        }

        private void AddChargeButton_Click(object? sender, EventArgs e)
        {
            chargesGrid.Rows.Add("", 1, 0D, 0D);
            chargesGrid.CurrentCell = chargesGrid.Rows[^1].Cells[0];
            chargesGrid.BeginEdit(true);
        }

        private void RemoveChargeButton_Click(object? sender, EventArgs e)
        {
            if (chargesGrid.CurrentRow is { IsNewRow: false })
            {
                chargesGrid.Rows.Remove(chargesGrid.CurrentRow);
            }
        }

        private void ChargesGrid_CellValueChanged(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.ColumnIndex is 1 or 2)
            {
                var row = chargesGrid.Rows[e.RowIndex];
                if (decimal.TryParse(Convert.ToString(row.Cells[1].Value), out var quantity) &&
                    decimal.TryParse(Convert.ToString(row.Cells[2].Value), out var unitPrice))
                {
                    row.Cells[3].Value = Math.Max(0, quantity) * Math.Max(0, unitPrice);
                }
            }

            RecalculateTotals();
        }

        private void RecalculateTotals()
        {
            decimal subtotal = 0;
            foreach (DataGridViewRow row in chargesGrid.Rows)
            {
                if (decimal.TryParse(Convert.ToString(row.Cells[3].Value), out var lineTotal))
                {
                    subtotal += Math.Max(0, lineTotal);
                }
            }

            var balance = Math.Max(0, subtotal - amountPaid);
            subtotalLabel.Text = $"Subtotal: {subtotal:0.00}";
            totalLabel.Text = $"Total: {subtotal:0.00}";
            paidLabel.Text = $"Paid: {amountPaid:0.00}";
            balanceValueLabel.Text = balance.ToString("0.00");
            statusLabel.Text = subtotal <= 0 ? "Status: No invoice selected" : balance <= 0 ? "Status: Paid" : amountPaid > 0 ? "Status: Partially paid" : "Status: Unpaid";
        }

        private void SavePaymentButton_Click(object? sender, EventArgs e)
        {
            if (!decimal.TryParse(amountTextBox.Text, out var paymentAmount) || paymentAmount <= 0)
            {
                MessageBox.Show("Enter a payment amount greater than zero.", "Invalid payment", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var total = GetInvoiceTotal();
            if (total <= 0)
            {
                MessageBox.Show("Add at least one charge before recording a payment.", "No invoice total", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (paymentAmount > total - amountPaid)
            {
                MessageBox.Show("The payment cannot be greater than the remaining balance.", "Invalid payment", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!paymentDatePicker.Checked || methodComboBox.SelectedIndex < 0)
            {
                MessageBox.Show("Select a payment date and method.", "Incomplete payment", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            amountPaid += paymentAmount;
            amountTextBox.Clear();
            paymentDatePicker.Checked = false;
            methodComboBox.SelectedIndex = -1;
            RecalculateTotals();
        }

        private void PrintReceiptButton_Click(object? sender, EventArgs e)
        {
            if (GetInvoiceTotal() <= 0)
            {
                MessageBox.Show("Add charges before printing a receipt.", "No invoice total", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            MessageBox.Show("Receipt preview will be connected when invoice storage is added.", "Receipt", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private decimal GetInvoiceTotal()
        {
            decimal total = 0;
            foreach (DataGridViewRow row in chargesGrid.Rows)
            {
                if (decimal.TryParse(Convert.ToString(row.Cells[3].Value), out var lineTotal))
                {
                    total += Math.Max(0, lineTotal);
                }
            }

            return total;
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

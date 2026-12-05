using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using Clinic_Appoinment_And_Patient_Record_System.Admin;

namespace Clinic_Appoinment_And_Patient_Record_System.Receptionist
{
    public partial class receptionistBilling : Form
    {
        private readonly IFormNavigation navigation;
        private readonly List<InvoiceRecord> invoices = new();
        private InvoiceRecord? selectedInvoice;
        private int nextInvoiceNumber = 4;

        public receptionistBilling()
        {
            InitializeComponent();
            navigation = new FormNavigationService(this);
            dateLabel.Text = DateTime.Now.ToString("dddd, MMMM d, yyyy\nh:mm tt");

            statusFilterComboBox.Items.AddRange(new object[] { "All statuses", "Unpaid", "Partially Paid", "Paid" });
            statusFilterComboBox.SelectedIndex = 0;
            invoicePatientComboBox.Items.AddRange(new object[]
            {
                "P-2026-0002 - Dela Cruz, Juan",
                "P-2026-0001 - Cruz, Maria",
                "P-2026-0003 - Bautista, Liza",
                "P-2026-0004 - Garcia, Pedro"
            });
            invoicePatientComboBox.SelectedIndex = 0;
            chargeComboBox.Items.AddRange(new object[]
            {
                "Laboratory Test",
                "Pediatric Check-up",
                "General Consultation",
                "Other"
            });
            chargeComboBox.SelectedIndex = 0;
            paymentMethodComboBox.Items.AddRange(new object[] { "GCash", "Cash", "Card" });
            paymentMethodComboBox.SelectedIndex = 0;
            descriptionTextBox.Text = chargeComboBox.Text;

            dashboardButton.Click += (_, _) => navigation.ReturnToRoot();
            patientsButton.Click += (_, _) => navigation.ShowPage<receptionistPatients>();
            appointmentsButton.Click += (_, _) => navigation.ShowPage<receptionistAppointments>();
            billingButton.Click += (_, _) => { };
            logoutButton.Click += (_, _) => Close();
            statusFilterComboBox.SelectedIndexChanged += (_, _) => RefreshInvoicesGrid();
            patientFilterTextBox.TextChanged += (_, _) => RefreshInvoicesGrid();
            invoicesGrid.SelectionChanged += (_, _) => LoadSelectedInvoice();
            chargeComboBox.SelectedIndexChanged += (_, _) =>
            {
                if (chargeComboBox.Text != "Other")
                {
                    descriptionTextBox.Text = chargeComboBox.Text;
                }
            };
            createInvoiceButton.Click += (_, _) => CreateInvoice();
            recordPaymentButton.Click += (_, _) => RecordPayment();
            receiptButton.Click += (_, _) => ShowReceipt();
            invoicesGrid.CellFormatting += InvoicesGrid_CellFormatting;

            AddSampleInvoices();
            selectedInvoice = invoices[1];
            RefreshInvoicesGrid();
        }

        private void AddSampleInvoices()
        {
            var date = new DateTime(2026, 12, 3);
            invoices.Add(new InvoiceRecord("INV-0003", date, "Dela Cruz, Juan", "Laboratory Test", 750m, 0m));
            invoices.Add(new InvoiceRecord("INV-0002", date, "Bautista, Liza", "Pediatric Check-up", 600m, 200m));
            invoices.Add(new InvoiceRecord("INV-0001", date, "Cruz, Maria", "General Consultation", 500m, 500m));
        }

        private void RefreshInvoicesGrid()
        {
            invoicesGrid.Rows.Clear();
            var statusFilter = statusFilterComboBox.SelectedItem?.ToString() ?? "All statuses";
            var patientFilter = patientFilterTextBox.Text.Trim();
            var selectedIndex = -1;

            foreach (var invoice in invoices)
            {
                if (statusFilter != "All statuses" && invoice.Status != statusFilter)
                {
                    continue;
                }
                if (patientFilter.Length > 0 && !invoice.Patient.Contains(patientFilter, StringComparison.OrdinalIgnoreCase))
                {
                    continue;
                }

                var index = invoicesGrid.Rows.Add(
                    invoice.Number,
                    invoice.Date.ToString("MMM\nd"),
                    invoice.Patient,
                    invoice.Description,
                    invoice.Amount.ToString("₱#,##0.00"),
                    invoice.Paid.ToString("₱#,##0.00"),
                    invoice.Balance.ToString("₱#,##0.00"),
                    invoice.Status);
                invoicesGrid.Rows[index].Tag = invoice;
                if (invoice == selectedInvoice)
                {
                    selectedIndex = index;
                }
            }

            if (invoicesGrid.Rows.Count > 0)
            {
                if (selectedIndex < 0)
                {
                    selectedIndex = 0;
                }
                invoicesGrid.CurrentCell = invoicesGrid.Rows[selectedIndex].Cells[0];
                invoicesGrid.Rows[selectedIndex].Selected = true;
                LoadSelectedInvoice();
            }
            else
            {
                selectedInvoice = null;
                selectedInvoiceSummaryLabel.Text = "Select an invoice to record a payment.";
                paymentAmountTextBox.Clear();
            }

            UpdateInvoiceTotals();
        }

        private void LoadSelectedInvoice()
        {
            if (invoicesGrid.CurrentRow?.Tag is not InvoiceRecord invoice)
            {
                return;
            }

            selectedInvoice = invoice;
            selectedInvoiceSummaryLabel.Text =
                $"{invoice.Number} - {invoice.Patient}\n{invoice.Description}\nTotal ₱{invoice.Amount:0.00}   Paid ₱{invoice.Paid:0.00}   Balance ₱{invoice.Balance:0.00}   [{invoice.Status}]";
            paymentAmountTextBox.Text = invoice.Balance.ToString("0.00");
        }

        private void CreateInvoice()
        {
            if (invoicePatientComboBox.SelectedItem == null || chargeComboBox.SelectedItem == null ||
                string.IsNullOrWhiteSpace(descriptionTextBox.Text) ||
                !decimal.TryParse(amountTextBox.Text, out var amount) || amount <= 0)
            {
                MessageBox.Show("Select a patient and charge, enter a description, and enter an amount greater than zero.", "Invoice details required", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var patientText = invoicePatientComboBox.Text;
            var separator = patientText.IndexOf(" - ", StringComparison.Ordinal);
            var patientName = separator >= 0 ? patientText[(separator + 3)..] : patientText;
            var invoice = new InvoiceRecord(
                $"INV-{nextInvoiceNumber++:0000}",
                DateTime.Today,
                patientName,
                descriptionTextBox.Text.Trim(),
                amount,
                0m);
            invoices.Insert(0, invoice);
            statusFilterComboBox.SelectedIndex = 0;
            patientFilterTextBox.Clear();
            amountTextBox.Clear();
            RefreshInvoicesGrid();
        }

        private void RecordPayment()
        {
            if (selectedInvoice == null ||
                !decimal.TryParse(paymentAmountTextBox.Text, out var paymentAmount) || paymentAmount <= 0 ||
                paymentAmount > selectedInvoice.Balance || paymentMethodComboBox.SelectedItem == null)
            {
                MessageBox.Show("Select an invoice, payment method, and an amount within the remaining balance.", "Invalid payment", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            selectedInvoice.Paid += paymentAmount;
            RefreshInvoicesGrid();
        }

        private void ShowReceipt()
        {
            if (selectedInvoice == null)
            {
                MessageBox.Show("Select an invoice before printing a receipt.", "No invoice selected", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            MessageBox.Show(
                $"Receipt for {selectedInvoice.Number}\n{selectedInvoice.Patient}\nAmount paid: ₱{selectedInvoice.Paid:0.00}\nMethod: {paymentMethodComboBox.Text}",
                "Receipt / Print",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        private void UpdateInvoiceTotals()
        {
            decimal total = 0m;
            decimal collected = 0m;
            foreach (var invoice in invoices)
            {
                total += invoice.Amount;
                collected += invoice.Paid;
            }

            invoiceTotalsLabel.Text = $"Total billed: ₱{total:N2}    Collected: ₱{collected:N2}    Outstanding: ₱{total - collected:N2}";
        }

        private static void InvoicesGrid_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.ColumnIndex != 7 || e.Value?.ToString() is not string status)
            {
                return;
            }

            e.CellStyle.ForeColor = status switch
            {
                "Unpaid" => Color.FromArgb(190, 43, 43),
                "Partially Paid" => Color.FromArgb(218, 145, 0),
                "Paid" => Color.FromArgb(48, 125, 62),
                _ => e.CellStyle.ForeColor
            };
            e.CellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        }

        private sealed class InvoiceRecord(string number, DateTime date, string patient, string description, decimal amount, decimal paid)
        {
            public string Number { get; } = number;
            public DateTime Date { get; } = date;
            public string Patient { get; } = patient;
            public string Description { get; } = description;
            public decimal Amount { get; } = amount;
            public decimal Paid { get; set; } = paid;
            public decimal Balance => Math.Max(0m, Amount - Paid);
            public string Status => Balance <= 0m ? "Paid" : Paid > 0m ? "Partially Paid" : "Unpaid";
        }
    }
}

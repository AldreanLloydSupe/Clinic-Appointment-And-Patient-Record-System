using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using Clinic_Appoinment_And_Patient_Record_System.Admin;
using InvoiceSummary = Clinic_Appoinment_And_Patient_Record_System.ReceptionData.InvoiceSummary;

namespace Clinic_Appoinment_And_Patient_Record_System.Receptionist
{
    public partial class receptionistBilling : Form
    {
        private readonly IFormNavigation navigation;
        private List<InvoiceSummary> invoices = new();
        private InvoiceSummary? selectedInvoice;
        private bool isFillingGrid;

        /// <summary>Charge choice: an appointment type (with its fee) or "Other".</summary>
        private sealed record ChargeOption(ReceptionData.TypeItem? Type)
        {
            public override string ToString() => Type?.Name ?? "Other";
        }

        public receptionistBilling()
        {
            InitializeComponent();
            CloseConfirmation.AttachExit(this);
            UiLayout.UseVisualTabOrder(this);
            navigation = new FormNavigationService(this);
            dateLabel.Text = DateTime.Now.ToString("dddd, MMMM d, yyyy\nh:mm tt");
            ReceptionUi.ApplyUser(userLabel);
            invoicesGrid.ReadOnly = true;
            invoicesGrid.MultiSelect = false;
            descriptionTextBox.MaxLength = 200;

            statusFilterComboBox.Items.AddRange(new object[] { "All statuses", "Unpaid", "Partially Paid", "Paid" });
            statusFilterComboBox.SelectedIndex = 0;
            paymentMethodComboBox.Items.AddRange(new object[] { "Cash", "GCash", "Card" });
            paymentMethodComboBox.SelectedIndex = 0;

            dashboardButton.Click += (_, _) => navigation.ReturnToRoot();
            patientsButton.Click += (_, _) => navigation.ShowPage<receptionistPatients>();
            appointmentsButton.Click += (_, _) => navigation.ShowPage<receptionistAppointments>();
            billingButton.Click += async (_, _) => await LoadInvoicesAsync();
            logoutButton.Click += (_, _) => ReceptionUi.LogOut(this);
            statusFilterComboBox.SelectedIndexChanged += (_, _) => RefreshInvoicesGrid();
            patientFilterTextBox.TextChanged += (_, _) => RefreshInvoicesGrid();
            invoicesGrid.SelectionChanged += (_, _) =>
            {
                if (!isFillingGrid) LoadSelectedInvoice();
            };
            chargeComboBox.SelectedIndexChanged += (_, _) => ApplyChargeDefaults();
            createInvoiceButton.Click += async (_, _) => await CreateInvoiceAsync();
            recordPaymentButton.Click += async (_, _) => await RecordPaymentAsync();
            receiptButton.Click += async (_, _) => await ShowReceiptAsync();
            invoicesGrid.CellFormatting += InvoicesGrid_CellFormatting;

            Load += async (_, _) => await LoadFormAsync();
        }

        private async Task LoadFormAsync()
        {
            try
            {
                var patients = await ReceptionData.SearchPatientsAsync(string.Empty, includeInactive: false);
                var types = await ReceptionData.GetActiveTypesAsync();

                invoicePatientComboBox.Items.Clear();
                invoicePatientComboBox.Items.AddRange(patients.Cast<object>().ToArray());
                invoicePatientComboBox.SelectedIndex = invoicePatientComboBox.Items.Count > 0 ? 0 : -1;

                chargeComboBox.Items.Clear();
                chargeComboBox.Items.AddRange(types.Select(t => (object)new ChargeOption(t)).ToArray());
                chargeComboBox.Items.Add(new ChargeOption(null));
                chargeComboBox.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                ReceptionUi.ShowDbError("Patients and charges could not be loaded.", ex);
            }

            await LoadInvoicesAsync();
        }

        private void ApplyChargeDefaults()
        {
            if (chargeComboBox.SelectedItem is not ChargeOption charge)
            {
                return;
            }

            if (charge.Type != null)
            {
                descriptionTextBox.Text = charge.Type.Name;
                amountTextBox.Text = charge.Type.Fee.ToString("0.00", CultureInfo.CurrentCulture);
            }
            else
            {
                descriptionTextBox.Clear();
                amountTextBox.Clear();
                descriptionTextBox.Focus();
            }
        }

        private async Task LoadInvoicesAsync(int? selectId = null)
        {
            try
            {
                invoices = await ReceptionData.GetInvoicesAsync();
                if (selectId != null)
                {
                    selectedInvoice = invoices.FirstOrDefault(i => i.Id == selectId);
                }
                else if (selectedInvoice != null)
                {
                    selectedInvoice = invoices.FirstOrDefault(i => i.Id == selectedInvoice.Id);
                }
            }
            catch (Exception ex)
            {
                ReceptionUi.ShowDbError("Invoices could not be loaded.", ex);
            }

            RefreshInvoicesGrid();
        }

        private void RefreshInvoicesGrid()
        {
            var statusFilter = statusFilterComboBox.SelectedItem?.ToString() ?? "All statuses";
            var patientFilter = patientFilterTextBox.Text.Trim();
            var selectedIndex = -1;

            isFillingGrid = true;
            invoicesGrid.Rows.Clear();
            foreach (var invoice in invoices)
            {
                if (statusFilter != "All statuses" && invoice.Status != statusFilter)
                {
                    continue;
                }
                if (patientFilter.Length > 0 &&
                    !invoice.PatientName.Contains(patientFilter, StringComparison.OrdinalIgnoreCase) &&
                    !invoice.PatientNumber.Contains(patientFilter, StringComparison.OrdinalIgnoreCase) &&
                    !invoice.Number.Contains(patientFilter, StringComparison.OrdinalIgnoreCase))
                {
                    continue;
                }

                var index = invoicesGrid.Rows.Add(
                    invoice.Number,
                    invoice.Date.ToString("MMM\nd"),
                    invoice.PatientName,
                    invoice.Description,
                    invoice.Amount.ToString("₱#,##0.00"),
                    invoice.Paid.ToString("₱#,##0.00"),
                    invoice.Balance.ToString("₱#,##0.00"),
                    invoice.Status);
                invoicesGrid.Rows[index].Tag = invoice;
                if (invoice.Id == selectedInvoice?.Id)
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
                isFillingGrid = false;
                LoadSelectedInvoice();
            }
            else
            {
                isFillingGrid = false;
                selectedInvoice = null;
                selectedInvoiceSummaryLabel.Text = "Select an invoice to record a payment.";
                paymentAmountTextBox.Clear();
            }

            UpdateInvoiceTotals();
        }

        private void LoadSelectedInvoice()
        {
            if (invoicesGrid.CurrentRow?.Tag is not InvoiceSummary invoice)
            {
                return;
            }

            selectedInvoice = invoice;
            selectedInvoiceSummaryLabel.Text =
                $"{invoice.Number} - {invoice.PatientName}\n{invoice.Description}\nTotal ₱{invoice.Amount:N2}   Paid ₱{invoice.Paid:N2}   Balance ₱{invoice.Balance:N2}   [{invoice.Status}]";
            paymentAmountTextBox.Text = invoice.Balance.ToString("0.00", CultureInfo.CurrentCulture);
        }

        private async Task CreateInvoiceAsync()
        {
            if (invoicePatientComboBox.SelectedItem is not ReceptionData.PatientItem patient ||
                chargeComboBox.SelectedItem is not ChargeOption charge ||
                string.IsNullOrWhiteSpace(descriptionTextBox.Text) ||
                !decimal.TryParse(amountTextBox.Text.Replace("₱", string.Empty).Trim(), NumberStyles.Number, CultureInfo.CurrentCulture, out var amount) ||
                amount <= 0)
            {
                MessageBox.Show("Select a patient and charge, enter a description, and enter an amount greater than zero.", "Invoice details required", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            amount = Math.Round(amount, 2);
            if (amount > 99_999_999.99m)
            {
                MessageBox.Show("The amount is too large.", "Invoice details required", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (UserSession.CurrentUserId is not int userId)
            {
                MessageBox.Show("Invoices are recorded under the signed-in staff account. Please sign in with a database (staff) account.", "Sign in required", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            createInvoiceButton.Enabled = false;
            int invoiceId;
            try
            {
                invoiceId = await ReceptionData.CreateInvoiceAsync(patient.Id, charge.Type?.Id, descriptionTextBox.Text.Trim(), amount, userId);
            }
            catch (Exception ex)
            {
                ReceptionUi.ShowDbError("The invoice could not be saved.", ex);
                return;
            }
            finally
            {
                createInvoiceButton.Enabled = true;
            }

            statusFilterComboBox.SelectedIndex = 0;
            patientFilterTextBox.Clear();
            ApplyChargeDefaults();
            await LoadInvoicesAsync(invoiceId);
        }

        private async Task RecordPaymentAsync()
        {
            if (selectedInvoice == null ||
                !decimal.TryParse(paymentAmountTextBox.Text.Replace("₱", string.Empty).Trim(), NumberStyles.Number, CultureInfo.CurrentCulture, out var paymentAmount) ||
                paymentAmount <= 0 ||
                paymentAmount > selectedInvoice.Balance ||
                paymentMethodComboBox.SelectedItem == null)
            {
                MessageBox.Show("Select an invoice, payment method, and an amount within the remaining balance.", "Invalid payment", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (UserSession.CurrentUserId is not int userId)
            {
                MessageBox.Show("Payments are recorded under the signed-in staff account. Please sign in with a database (staff) account.", "Sign in required", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var invoiceId = selectedInvoice.Id;
            recordPaymentButton.Enabled = false;
            try
            {
                await ReceptionData.RecordPaymentAsync(invoiceId, Math.Round(paymentAmount, 2), paymentMethodComboBox.SelectedItem.ToString() ?? "Cash", userId);
            }
            catch (InvalidOperationException ex)
            {
                MessageBox.Show(ex.Message, "Payment not recorded", MessageBoxButtons.OK, MessageBoxIcon.Information);
                await LoadInvoicesAsync(invoiceId);
                return;
            }
            catch (Exception ex)
            {
                ReceptionUi.ShowDbError("The payment could not be saved.", ex);
                return;
            }
            finally
            {
                recordPaymentButton.Enabled = true;
            }

            await LoadInvoicesAsync(invoiceId);
        }

        private async Task ShowReceiptAsync()
        {
            if (selectedInvoice == null)
            {
                MessageBox.Show("Select an invoice before printing a receipt.", "No invoice selected", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var invoice = selectedInvoice;
            try
            {
                var clinicName = await ReceptionData.GetClinicNameAsync();
                var lines = await ReceptionData.GetInvoiceLinesAsync(invoice.Id);
                var payments = await ReceptionData.GetPaymentsAsync(invoice.Id);
                var total = lines.Sum(l => l.Quantity * l.UnitPrice);
                var paid = payments.Sum(p => p.Amount);

                var sections = new List<PrintSection>
                {
                    new PrintSection(
                        "Items",
                        new[] { "Description", "Qty", "Unit price", "Amount" },
                        lines.Select(l => new[] { l.Description, l.Quantity.ToString(), $"₱{l.UnitPrice:N2}", $"₱{l.Quantity * l.UnitPrice:N2}" }).ToList(),
                        new[] { 3f, 0.6f, 1.2f, 1.2f }),
                    new PrintSection(
                        "Payments",
                        new[] { "Date", "Method", "Received by", "Amount" },
                        payments.Select(p => new[] { p.Date?.ToString("MMM d, yyyy h:mm tt") ?? "-", p.Method, p.ReceivedBy, $"₱{p.Amount:N2}" }).ToList(),
                        new[] { 1.6f, 1f, 1.6f, 1.2f }),
                    new PrintSection(
                        "Summary",
                        Array.Empty<string>(),
                        new List<string[]>
                        {
                            new[] { "Total billed", $"₱{total:N2}" },
                            new[] { "Amount paid", $"₱{paid:N2}" },
                            new[] { "Balance due", $"₱{Math.Max(0m, total - paid):N2}" }
                        },
                        new[] { 3f, 1.2f })
                };

                var document = new TablePrintDocument(
                    $"Receipt {invoice.Number}",
                    $"{clinicName} - Official receipt",
                    new[]
                    {
                        $"Receipt for invoice {invoice.Number}   ({invoice.Date:MMMM d, yyyy})",
                        $"Patient: {invoice.PatientName} ({invoice.PatientNumber})",
                        $"Issued by: {UserSession.Current?.DisplayName ?? "Reception"}"
                    },
                    sections);

                TablePrintDocument.ShowPreview(this, document);
                _ = AuditLog.TryLogAsync("Printed receipt", invoice.PatientId);
            }
            catch (Exception ex)
            {
                ReceptionUi.ShowDbError("The receipt could not be loaded.", ex);
            }
        }

        private void UpdateInvoiceTotals()
        {
            var total = invoices.Sum(i => i.Amount);
            var collected = invoices.Sum(i => i.Paid);
            invoiceTotalsLabel.Text = $"Total billed: ₱{total:N2}    Collected: ₱{collected:N2}    Outstanding: ₱{Math.Max(0m, total - collected):N2}";
        }

        private static void InvoicesGrid_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.ColumnIndex != 7 || e.Value?.ToString() is not string status || e.CellStyle == null)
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
            e.CellStyle.Font = UiFonts.Bold9;
        }
    }
}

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

        /// <summary>Set by the dashboard's "Ready for checkout" panel before opening this page.</summary>
        public static ReceptionData.CheckoutItem? PendingCheckout { get; set; }

        /// <summary>The visit being checked out; the next invoice for this patient is linked to it.</summary>
        private ReceptionData.CheckoutItem? checkout;
        private List<InvoiceSummary> invoices = new();
        private InvoiceSummary? selectedInvoice;
        private bool isFillingGrid;

        // Multi-item invoices: the lines of the invoice being prepared (added in code; designer layout unchanged).
        private readonly List<ReceptionData.InvoiceLine> pendingLines = new();
        private readonly DataGridView linesGrid;
        private readonly NumericUpDown quantityUpDown;
        private readonly Button addItemButton;
        private readonly Button removeItemButton;
        private readonly Label linesTotalLabel;
        private readonly Button voidInvoiceButton;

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

            statusFilterComboBox.Items.AddRange(new object[] { "All statuses", "Unpaid", "Partially Paid", "Paid", "Voided" });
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
            // CurrentRow is only reliable once the current cell has moved (e.g. keyboard or code selection).
            invoicesGrid.CurrentCellChanged += (_, _) =>
            {
                if (!isFillingGrid) LoadSelectedInvoice();
            };
            chargeComboBox.SelectedIndexChanged += (_, _) => ApplyChargeDefaults();
            createInvoiceButton.Click += async (_, _) => await CreateInvoiceAsync();
            recordPaymentButton.Click += async (_, _) => await RecordPaymentAsync();
            receiptButton.Click += async (_, _) => await ShowReceiptAsync();
            invoicesGrid.CellFormatting += InvoicesGrid_CellFormatting;

            (linesGrid, quantityUpDown, addItemButton, removeItemButton, linesTotalLabel) = BuildInvoiceLineControls();
            addItemButton.Click += (_, _) => AddCurrentLine(showErrors: true);
            removeItemButton.Click += (_, _) => RemoveSelectedLine();

            voidInvoiceButton = BuildVoidButton();
            voidInvoiceButton.Click += async (_, _) => await VoidInvoiceAsync();

            Load += async (_, _) => await LoadFormAsync();
        }

        /// <summary>
        /// Adds quantity, "Add item", an items list and a total to the "New invoice" panel. The panel grows and the
        /// "Record payment" panel below it moves down and ends level with the invoice list.
        /// </summary>
        private (DataGridView, NumericUpDown, Button, Button, Label) BuildInvoiceLineControls()
        {
            const int extra = 44;
            int invoiceButtonGap = newInvoicePanel.Height - createInvoiceButton.Bottom;

            // The bottom buttons are positioned explicitly from the top, so resizing the panels below
            // cannot move them a second time through bottom anchoring.
            foreach (var button in new[] { createInvoiceButton, recordPaymentButton, receiptButton })
            {
                button.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            }

            newInvoicePanel.Height += extra;
            recordPaymentPanel.Top += extra;
            // Use the free space below: the payment panel now ends level with the invoice list.
            recordPaymentPanel.Height = Math.Max(recordPaymentPanel.Height - extra, invoicesPanel.Bottom - recordPaymentPanel.Top);
            createInvoiceButton.Top = newInvoicePanel.Height - invoiceButtonGap - createInvoiceButton.Height;
            // Payment buttons go right under the payment method field (the panel is now shorter).
            recordPaymentButton.Top = paymentMethodComboBox.Bottom + 18;
            receiptButton.Top = recordPaymentButton.Top;
            FitButtonRow(recordPaymentButton, receiptButton);
            FitButtonRow(createInvoiceButton);

            amountTextBox.Width = 90;
            var quantityLabel = new Label { Text = "Qty", Location = new Point(210, amountTextBox.Top + 3), AutoSize = true, ForeColor = amountLabel.ForeColor };
            var quantity = new NumericUpDown { Location = new Point(242, amountTextBox.Top), Width = 52, Minimum = 1, Maximum = 999, Value = 1 };
            var addButton = new Button
            {
                Text = "Add item",
                Location = new Point(302, amountTextBox.Top - 1),
                Size = new Size(104, 30),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.White,
                ForeColor = Color.FromArgb(0, 95, 90),
                Font = UiFonts.Bold9,
                UseVisualStyleBackColor = false
            };
            addButton.FlatAppearance.BorderColor = Color.FromArgb(200, 210, 222);

            var grid = RecordUi.CreateGrid();
            grid.Dock = DockStyle.None;
            grid.Location = new Point(14, amountTextBox.Bottom + 8);
            grid.Size = new Size(newInvoicePanel.Width - 28, 104);
            grid.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            grid.RowTemplate.Height = 24;
            grid.ColumnHeadersHeight = 26;
            grid.Columns.AddRange(
                RecordUi.Column("Item", 180),
                RecordUi.Column("Qty", 40, rightAlign: true),
                RecordUi.Column("Price", 70, rightAlign: true),
                RecordUi.Column("Amount", 75, rightAlign: true));

            // Bottom row: [Create Invoice] [Remove item]  ............ Total ₱0.00
            var removeButton = new Button
            {
                Text = "Remove item",
                Location = new Point(createInvoiceButton.Right + 8, createInvoiceButton.Top),
                Size = new Size(104, createInvoiceButton.Height),
                Anchor = AnchorStyles.Top | AnchorStyles.Left,
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.White,
                ForeColor = Color.FromArgb(190, 43, 43),
                Font = UiFonts.Bold9,
                UseVisualStyleBackColor = false,
                Enabled = false
            };
            removeButton.FlatAppearance.BorderColor = Color.FromArgb(200, 210, 222);
            var totalLabel = new Label
            {
                Location = new Point(removeButton.Right + 6, removeButton.Top),
                Size = new Size(newInvoicePanel.Width - removeButton.Right - 20, removeButton.Height),
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right,
                TextAlign = ContentAlignment.MiddleRight,
                Font = UiFonts.Bold10,
                ForeColor = Color.FromArgb(0, 55, 105)
            };

            newInvoicePanel.Controls.AddRange(new Control[] { quantityLabel, quantity, addButton, grid, removeButton, totalLabel });
            FitButtonRow(createInvoiceButton, removeButton);
            totalLabel.Left = removeButton.Right + 6;
            totalLabel.Width = newInvoicePanel.ClientSize.Width - totalLabel.Left - 14;
            quantity.TabIndex = amountTextBox.TabIndex + 1;
            addButton.TabIndex = amountTextBox.TabIndex + 2;
            grid.SelectionChanged += (_, _) => removeButton.Enabled = grid.CurrentRow != null;
            return (grid, quantity, addButton, removeButton, totalLabel);
        }

        private Button BuildVoidButton()
        {
            var button = new Button
            {
                Text = "Void invoice",
                Location = new Point(receiptButton.Right + 8, receiptButton.Top),
                Size = new Size(112, receiptButton.Height),
                Anchor = AnchorStyles.Top | AnchorStyles.Left,
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.White,
                ForeColor = Color.FromArgb(190, 43, 43),
                Font = UiFonts.Bold9,
                UseVisualStyleBackColor = false,
                Enabled = false
            };
            button.FlatAppearance.BorderColor = Color.FromArgb(190, 43, 43);
            recordPaymentPanel.Controls.Add(button);
            FitButtonRow(recordPaymentButton, receiptButton, button);
            return button;
        }

        /// <summary>Sizes buttons to their text (no clipped labels) and places them left to right, 8 px apart.</summary>
        private static void FitButtonRow(params Button[] buttons)
        {
            int left = buttons[0].Left;
            foreach (var button in buttons)
            {
                int textWidth = TextRenderer.MeasureText(button.Text, button.Font).Width;
                button.Width = Math.Max(96, textWidth + 18);
                button.Left = left;
                left = button.Right + 8;
            }
        }

        /// <summary>Reads the charge fields as one invoice line. Returns null (and optionally explains why) when they are incomplete.</summary>
        private ReceptionData.InvoiceLine? ReadCurrentLine(bool showErrors)
        {
            string description = descriptionTextBox.Text.Trim();
            string amountText = amountTextBox.Text.Replace("₱", string.Empty).Trim();
            var required = new RequiredFields()
                .Check(description.Length == 0, "Description", descriptionTextBox)
                .Check(amountText.Length == 0, "Amount", amountTextBox);
            if (required.AnyMissing)
            {
                if (showErrors)
                {
                    required.ShowIfMissing(this, "Invoice item");
                }
                return null;
            }

            if (!decimal.TryParse(amountText, NumberStyles.Number, CultureInfo.CurrentCulture, out var price) || price <= 0)
            {
                if (showErrors)
                {
                    MessageBox.Show("Amount must be a number greater than zero.", "Invoice item", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    amountTextBox.Focus();
                }
                return null;
            }

            price = Math.Round(price, 2);
            int quantity = (int)quantityUpDown.Value;
            if (price * quantity > 99_999_999.99m)
            {
                if (showErrors)
                {
                    MessageBox.Show("The amount is too large.", "Invoice item", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                return null;
            }

            return new ReceptionData.InvoiceLine(description, quantity, price);
        }

        private bool AddCurrentLine(bool showErrors)
        {
            if (pendingLines.Count >= ReceptionData.MaxInvoiceLines)
            {
                MessageBox.Show($"An invoice can have at most {ReceptionData.MaxInvoiceLines} items.", "Invoice item", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return false;
            }

            if (ReadCurrentLine(showErrors) is not { } line)
            {
                return false;
            }

            pendingLines.Add(line);
            RefreshLines();

            // Ready for the next item.
            quantityUpDown.Value = 1;
            descriptionTextBox.Clear();
            amountTextBox.Clear();
            chargeComboBox.Focus();
            return true;
        }

        private void RemoveSelectedLine()
        {
            if (linesGrid.CurrentRow is { Index: >= 0 } row && row.Index < pendingLines.Count)
            {
                pendingLines.RemoveAt(row.Index);
                RefreshLines();
            }
        }

        private void RefreshLines()
        {
            linesGrid.Rows.Clear();
            foreach (var line in pendingLines)
            {
                linesGrid.Rows.Add(line.Description, line.Quantity, $"₱{line.UnitPrice:N2}", $"₱{line.Total:N2}");
            }

            removeItemButton.Enabled = pendingLines.Count > 0 && linesGrid.CurrentRow != null;
            linesTotalLabel.Text = pendingLines.Count == 0 ? string.Empty : $"Total ₱{pendingLines.Sum(l => l.Total):N2}";
        }

        private void ClearLines()
        {
            pendingLines.Clear();
            RefreshLines();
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

            checkout = PendingCheckout;
            PendingCheckout = null;
            if (checkout is { InvoiceId: int existingInvoiceId })
            {
                // Already invoiced with a balance left: open that invoice so the payment can be recorded.
                checkout = null;
                await LoadInvoicesAsync(existingInvoiceId);
                paymentAmountTextBox.Focus();
                return;
            }

            if (checkout != null)
            {
                ApplyCheckout(checkout);
            }

            await LoadInvoicesAsync();
        }

        /// <summary>Fills in the "New invoice / charge" box for a completed visit.</summary>
        private void ApplyCheckout(ReceptionData.CheckoutItem visit)
        {
            var patient = invoicePatientComboBox.Items.OfType<ReceptionData.PatientItem>().FirstOrDefault(p => p.Id == visit.PatientId);
            if (patient is null)
            {
                checkout = null;
                MessageBox.Show($"{visit.PatientName} is not in the active patient list, so the invoice could not be filled in.", "Check out", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            invoicePatientComboBox.SelectedItem = patient;
            var charge = chargeComboBox.Items.OfType<ChargeOption>().FirstOrDefault(c => c.Type?.Id == visit.TypeId);
            if (charge != null)
            {
                chargeComboBox.SelectedItem = charge; // also fills description and fee
            }

            descriptionTextBox.Text = $"{visit.TypeName} - visit with {visit.ProviderName}";
            amountTextBox.Text = visit.Fee.ToString("0.00", CultureInfo.CurrentCulture);
            createInvoiceButton.Focus();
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
                UpdateInvoiceActions();
            }

            UpdateInvoiceTotals();
        }

        /// <summary>Payment, receipt and void only apply to a selected invoice in the right state.</summary>
        private void UpdateInvoiceActions()
        {
            var invoice = selectedInvoice;
            recordPaymentButton.Enabled = invoice is { IsVoided: false } && invoice.Balance > 0m;
            voidInvoiceButton.Enabled = invoice is { IsVoided: false } && invoice.Paid == 0m;
            receiptButton.Enabled = invoice != null;
        }

        private void LoadSelectedInvoice()
        {
            if (invoicesGrid.CurrentRow?.Tag is not InvoiceSummary invoice)
            {
                return;
            }

            selectedInvoice = invoice;
            selectedInvoiceSummaryLabel.Text = invoice.IsVoided
                ? $"{invoice.Number} - {invoice.PatientName}\nVOIDED {invoice.VoidedAt:MMM d, yyyy}{(invoice.VoidedBy.Length > 0 ? $" by {invoice.VoidedBy}" : "")}\nReason: {invoice.VoidReason}"
                : $"{invoice.Number} - {invoice.PatientName}\n{invoice.Description}\nTotal ₱{invoice.Amount:N2}   Paid ₱{invoice.Paid:N2}   Balance ₱{invoice.Balance:N2}   [{invoice.Status}]" +
                  (invoice.Balance > 0m ? $"\nFull payment required: ₱{invoice.Balance:N2} (no partial payments)" : string.Empty);
            // Bills are paid in full in one payment, so the amount always starts at the full balance.
            paymentAmountTextBox.Text = invoice.Balance > 0m ? invoice.Balance.ToString("0.00", CultureInfo.CurrentCulture) : string.Empty;
            UpdateInvoiceActions();
        }

        private async Task CreateInvoiceAsync()
        {
            if (invoicePatientComboBox.SelectedItem is not ReceptionData.PatientItem patient)
            {
                MessageBox.Show("Select a patient.", "Invoice details required", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            // Items: the ones added with "Add item", plus whatever is still in the charge fields.
            // With no items added, the fields alone make a one-item invoice (the usual checkout).
            bool fieldsFilled = descriptionTextBox.Text.Trim().Length > 0 || amountTextBox.Text.Trim().Length > 0;
            if (pendingLines.Count == 0 || fieldsFilled)
            {
                if (pendingLines.Count > 0)
                {
                    var answer = MessageBox.Show($"Add \"{descriptionTextBox.Text.Trim()}\" to the invoice as well?", "Create invoice",
                        MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question);
                    if (answer == DialogResult.Cancel || (answer == DialogResult.Yes && !AddCurrentLine(showErrors: true)))
                    {
                        return;
                    }
                }
                else if (!AddCurrentLine(showErrors: true))
                {
                    return;
                }
            }

            var lines = pendingLines.ToList();
            if (lines.Sum(l => l.Total) > 99_999_999.99m)
            {
                MessageBox.Show("The invoice total is too large.", "Invoice details required", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            int? firstTypeId = (chargeComboBox.SelectedItem as ChargeOption)?.Type?.Id ?? checkout?.TypeId;

            if (UserSession.CurrentUserId is not int userId)
            {
                MessageBox.Show("Invoices are recorded under the signed-in staff account. Please sign in with a database (staff) account.", "Sign in required", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            createInvoiceButton.Enabled = false;
            int invoiceId;
            try
            {
                // Link the invoice to the visit being checked out (only while that patient is still selected).
                int? visitId = checkout?.PatientId == patient.Id ? checkout.AppointmentId : null;
                invoiceId = await ReceptionData.CreateInvoiceAsync(patient.Id, firstTypeId, lines, userId, visitId);
                checkout = null;
                ClearLines();
            }
            catch (InvalidOperationException ex)
            {
                checkout = null;
                MessageBox.Show(ex.Message, "Invoice not created", MessageBoxButtons.OK, MessageBoxIcon.Information);
                await LoadInvoicesAsync();
                return;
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
            if (selectedInvoice is { IsVoided: true })
            {
                MessageBox.Show("This invoice has been voided, so no payment can be recorded on it.", "Invoice voided", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string amountText = paymentAmountTextBox.Text.Replace("₱", string.Empty).Trim();
            if (new RequiredFields()
                .Check(selectedInvoice == null, "Invoice (select one from the list)", invoicesGrid)
                .Check(amountText.Length == 0, "Amount received", paymentAmountTextBox)
                .Check(paymentMethodComboBox.SelectedItem == null, "Method", paymentMethodComboBox)
                .ShowIfMissing(this, "Payment details required"))
            {
                return;
            }

            if (selectedInvoice!.Balance <= 0m)
            {
                MessageBox.Show($"{selectedInvoice.Number} is already Paid. No further payment can be recorded on it.",
                    "Already paid", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (!decimal.TryParse(amountText, NumberStyles.Number, CultureInfo.CurrentCulture, out var paymentAmount) ||
                paymentAmount <= 0 || paymentAmount > 99_999_999m)
            {
                MessageBox.Show("Amount received must be a number greater than zero.", "Invalid payment", MessageBoxButtons.OK, MessageBoxIcon.Information);
                paymentAmountTextBox.Focus();
                return;
            }

            paymentAmount = Math.Round(paymentAmount, 2, MidpointRounding.AwayFromZero);
            if (paymentAmount < selectedInvoice.Balance)
            {
                // Partial payments are not accepted: the whole remaining balance must be paid at once.
                MessageBox.Show(ReceptionData.PartialPaymentMessage(selectedInvoice.Balance), "Partial payment not allowed",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                paymentAmountTextBox.Text = selectedInvoice.Balance.ToString("0.00", CultureInfo.CurrentCulture);
                paymentAmountTextBox.Focus();
                return;
            }

            if (UserSession.CurrentUserId is not int userId)
            {
                MessageBox.Show("Payments are recorded under the signed-in staff account. Please sign in with a database (staff) account.", "Sign in required", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var invoice = selectedInvoice;
            var invoiceId = invoice.Id;
            string method = paymentMethodComboBox.SelectedItem?.ToString() ?? "Cash";
            decimal change = paymentAmount - invoice.Balance;
            string changeText = change > 0m ? $"\nAmount received: ₱{paymentAmount:N2}\nChange to give back: ₱{change:N2}" : string.Empty;
            if (MessageBox.Show(
                    $"Confirm full payment for {invoice.Number} ({invoice.PatientName}) by {method}?\n\n{invoice.Description}\n\n" +
                    $"Original total: ₱{invoice.Amount:N2}\nPrevious balance: ₱{invoice.Balance:N2}\nAmount paid: – ₱{invoice.Balance:N2}\n" +
                    $"New remaining balance: ₱0.00 (Paid){changeText}",
                    "Confirm payment", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            {
                return;
            }

            recordPaymentButton.Enabled = false;
            ReceptionData.PaymentResult result;
            try
            {
                result = await ReceptionData.RecordPaymentAsync(invoiceId, paymentAmount, method, userId);
                await AuditLog.TryLogAsync("Recorded payment", invoice.PatientId);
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
                UpdateInvoiceActions(); // not simply "true": the invoice may now be paid or voided
            }

            await LoadInvoicesAsync(invoiceId);
            string changeLine = result.Change > 0m ? $"\n\nAmount received: ₱{result.AmountTendered:N2}\nCHANGE TO GIVE BACK: ₱{result.Change:N2}" : string.Empty;
            if (MessageBox.Show(
                    $"Payment recorded ({result.Reference}). {invoice.Number} is now Paid.\n\n" +
                    $"Previous balance: ₱{result.PreviousBalance:N2}\nAmount paid: – ₱{result.AmountPaid:N2}\nNew remaining balance: ₱{result.NewBalance:N2}" +
                    $"{changeLine}\n\nPrint the receipt now?",
                    "Payment recorded", MessageBoxButtons.YesNo, MessageBoxIcon.Information) == DialogResult.Yes)
            {
                await ShowReceiptAsync(invoiceId, result);
            }
        }

        private Task ShowReceiptAsync()
        {
            if (selectedInvoice == null)
            {
                MessageBox.Show("Select an invoice before printing a receipt.", "No invoice selected", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return Task.CompletedTask;
            }

            return ShowReceiptAsync(selectedInvoice.Id, null);
        }

        /// <summary>
        /// Receipt for an invoice. The "Payment transaction" section shows the latest payment (or <paramref name="justPaid"/>
        /// right after recording it, including the change handed back) as a deduction from the previous balance.
        /// </summary>
        private async Task ShowReceiptAsync(int invoiceId, ReceptionData.PaymentResult? justPaid)
        {
            var invoice = invoices.FirstOrDefault(i => i.Id == invoiceId) ?? selectedInvoice;
            if (invoice == null || invoice.Id != invoiceId)
            {
                return;
            }

            try
            {
                var clinicName = await ReceptionData.GetClinicNameAsync();
                var lines = await ReceptionData.GetInvoiceLinesAsync(invoice.Id);
                var payments = await ReceptionData.GetPaymentsAsync(invoice.Id);
                var total = lines.Sum(l => l.Quantity * l.UnitPrice);
                var paid = payments.Sum(p => p.Amount);
                var remaining = Math.Max(0m, total - paid);
                string status = invoice.IsVoided ? "VOIDED" : remaining <= 0m && payments.Count > 0 ? "PAID" : paid > 0m ? "PARTIALLY PAID" : "UNPAID";

                // Balance before and after each payment, in the order they were made.
                var history = new List<(ReceptionData.PaymentRow Payment, decimal Before, decimal After)>();
                decimal running = total;
                foreach (var payment in payments)
                {
                    decimal after = Math.Max(0m, running - payment.Amount);
                    history.Add((payment, running, after));
                    running = after;
                }

                var sections = new List<PrintSection>
                {
                    new PrintSection(
                        "Items",
                        new[] { "Description", "Qty", "Unit price", "Amount" },
                        lines.Select(l => new[] { l.Description, l.Quantity.ToString(), $"₱{l.UnitPrice:N2}", $"₱{l.Quantity * l.UnitPrice:N2}" }).ToList(),
                        new[] { 3f, 0.6f, 1.2f, 1.2f })
                };

                var transaction = justPaid is not null
                    ? history.FirstOrDefault(h => h.Payment.PaymentId == justPaid.PaymentId)
                    : history.LastOrDefault();
                if (transaction.Payment is { } shown)
                {
                    var rows = new List<string[]>
                    {
                        new[] { "Receipt / Reference No.", shown.Reference },
                        new[] { "Transaction date", shown.Date?.ToString("MMMM d, yyyy h:mm tt") ?? "-" },
                        new[] { "Payment method", shown.Method },
                        new[] { "Original total", $"₱{total:N2}" },
                        new[] { "Previous balance", $"₱{transaction.Before:N2}" },
                        new[] { "Amount paid (deducted)", $"– ₱{shown.Amount:N2}" },
                        new[] { "New remaining balance", $"₱{transaction.After:N2}" },
                        new[] { "Change in balance", $"–₱{transaction.Before - transaction.After:N2} (deduction)" }
                    };
                    if (justPaid is { Change: > 0m })
                    {
                        rows.Add(new[] { "Amount received", $"₱{justPaid.AmountTendered:N2}" });
                        rows.Add(new[] { "Change given", $"₱{justPaid.Change:N2}" });
                    }
                    rows.Add(new[] { "Payment status", transaction.After <= 0m ? "PAID" : "PARTIALLY PAID" });
                    sections.Add(new PrintSection("Payment transaction", Array.Empty<string>(), rows, new[] { 3f, 1.8f }));
                }

                sections.Add(new PrintSection(
                    "Payment history",
                    new[] { "Date", "Reference", "Method", "Received by", "Previous balance", "Paid", "New balance" },
                    history.Count == 0
                        ? new List<string[]> { new[] { "No payment recorded yet", "", "", "", "", "", "" } }
                        : history.Select(h => new[]
                        {
                            h.Payment.Date?.ToString("MMM d, yyyy h:mm tt") ?? "-",
                            h.Payment.Reference,
                            h.Payment.Method,
                            h.Payment.ReceivedBy,
                            $"₱{h.Before:N2}",
                            $"– ₱{h.Payment.Amount:N2}",
                            $"₱{h.After:N2}"
                        }).ToList(),
                    new[] { 1.5f, 1.1f, 0.8f, 1.3f, 1.2f, 1.1f, 1.1f }));

                sections.Add(new PrintSection(
                    "Summary",
                    Array.Empty<string>(),
                    new List<string[]>
                    {
                        new[] { "Original total", $"₱{total:N2}" },
                        new[] { "Total paid", $"– ₱{paid:N2}" },
                        new[] { "Remaining balance", $"₱{remaining:N2}" },
                        new[] { "Payment status", status }
                    },
                    new[] { 3f, 1.8f }));

                var heading = new List<string>
                {
                    $"Receipt for invoice {invoice.Number}   ({invoice.Date:MMMM d, yyyy})",
                    $"Patient: {invoice.PatientName} ({invoice.PatientNumber})",
                    $"Issued by: {UserSession.Current?.DisplayName ?? "Reception"}"
                };
                if (invoice.IsVoided)
                {
                    heading.Insert(0, $"*** VOIDED on {invoice.VoidedAt:MMMM d, yyyy} - {invoice.VoidReason} ***");
                }

                var document = new TablePrintDocument(
                    $"Receipt {invoice.Number}",
                    invoice.IsVoided ? $"{clinicName} - Receipt (VOIDED)" : $"{clinicName} - Official receipt",
                    heading,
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
            var active = invoices.Where(i => !i.IsVoided).ToList();
            var total = active.Sum(i => i.Amount);
            var collected = active.Sum(i => i.Paid);
            invoiceTotalsLabel.Text = $"Total billed: ₱{total:N2}    Collected: ₱{collected:N2}    Outstanding: ₱{Math.Max(0m, total - collected):N2}";
        }

        private static readonly Font StrikeFont = new("Segoe UI", 9F, FontStyle.Strikeout);

        /// <summary>Voids the selected unpaid invoice after asking for a reason. The invoice is kept, never deleted.</summary>
        private async Task VoidInvoiceAsync()
        {
            if (selectedInvoice is not { } invoice)
            {
                MessageBox.Show("Select an invoice to void.", "Void invoice", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (invoice.IsVoided)
            {
                MessageBox.Show("This invoice has already been voided.", "Void invoice", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (invoice.Paid > 0m)
            {
                MessageBox.Show("Payments have been recorded on this invoice, so it cannot be voided.", "Void invoice", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (UserSession.CurrentUserId is not int userId)
            {
                MessageBox.Show("Please sign in with a staff account to void invoices.", "Sign in required", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string? reason = ReceptionUi.Prompt(this, $"Void invoice {invoice.Number}",
                $"Reason for voiding {invoice.Number} ({invoice.PatientName}, ₱{invoice.Amount:N2}). The invoice is kept but will no longer count:");
            if (reason is null)
            {
                return;
            }

            reason = reason.Trim();
            if (reason.Length == 0)
            {
                MessageBox.Show("A reason is required to void an invoice.", "Void invoice", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (reason.Length > ReceptionData.VoidReasonMax)
            {
                reason = reason[..ReceptionData.VoidReasonMax];
            }

            voidInvoiceButton.Enabled = false;
            try
            {
                await ReceptionData.VoidInvoiceAsync(invoice.Id, reason, userId);
                await AuditLog.TryLogAsync("Voided invoice", invoice.PatientId);
                MessageBox.Show($"{invoice.Number} has been voided.\nIf it was for a visit, the visit is back in \"Ready for checkout\" so it can be billed again.",
                    "Invoice voided", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (InvalidOperationException ex)
            {
                MessageBox.Show(ex.Message, "Invoice not voided", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                ReceptionUi.ShowDbError("The invoice could not be voided.", ex);
            }

            await LoadInvoicesAsync(invoice.Id);
        }

        private void InvoicesGrid_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex >= 0 && e.CellStyle != null && invoicesGrid.Rows[e.RowIndex].Tag is InvoiceSummary { IsVoided: true })
            {
                // Voided invoices stay visible, greyed out and struck through.
                e.CellStyle.ForeColor = RecordUi.VoidedText;
                e.CellStyle.SelectionForeColor = RecordUi.VoidedText;
                e.CellStyle.Font = e.ColumnIndex == 7 ? UiFonts.Bold9 : StrikeFont;
                return;
            }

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

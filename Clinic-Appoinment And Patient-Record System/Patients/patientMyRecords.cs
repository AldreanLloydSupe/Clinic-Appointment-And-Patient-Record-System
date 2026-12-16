using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Clinic_Appoinment_And_Patient_Record_System.Patients
{
    /// <summary>
    /// "My Records": the signed-in patient's completed visits (diagnoses, prescriptions, treatment plan)
    /// and bills. Built in code with the same header/sidebar look as the other patient pages.
    /// Always uses the patient id of the session, never a value chosen on screen.
    /// </summary>
    [System.ComponentModel.DesignerCategory("Code")]
    public sealed class patientMyRecords : Form
    {
        private static readonly Color SidebarColor = Color.FromArgb(25, 63, 96);
        private static readonly Color ActiveColor = Color.FromArgb(35, 83, 125);
        private static readonly Color PaidColor = Color.FromArgb(48, 125, 62);
        private static readonly Color DueColor = Color.FromArgb(190, 43, 43);

        private readonly IFormNavigation navigation;
        private readonly VisitHistoryView visitsView;
        private readonly Label visitsInfoLabel;
        private readonly DataGridView billsGrid;
        private readonly DataGridViewTextBoxColumn billStatusColumn;
        private readonly RichTextBox billDetailsBox;
        private readonly Label balanceLabel;
        private int billRequest;

        public patientMyRecords()
        {
            Name = "patientMyRecords";
            Text = "Family Care Clinic | My Records";
            AutoScaleMode = AutoScaleMode.Font;
            AutoScaleDimensions = new SizeF(8F, 20F);
            Font = new Font("Segoe UI", 9F);
            BackColor = RecordUi.Page;
            ClientSize = new Size(1100, 660);
            MinimumSize = new Size(980, 620);
            StartPosition = FormStartPosition.CenterScreen;

            // ---------------------------------------------------------------- header
            var header = new Panel { Dock = DockStyle.Top, Height = 64, BackColor = ActiveColor, Padding = new Padding(20, 0, 20, 0) };
            var title = new Label
            {
                Text = "My Records",
                Dock = DockStyle.Left,
                Width = 400,
                Font = new Font("Segoe UI", 14F, FontStyle.Bold),
                ForeColor = Color.White,
                TextAlign = ContentAlignment.MiddleLeft
            };
            var welcome = new Label
            {
                Text = UserSession.WelcomeDisplay("Patient"),
                Dock = DockStyle.Right,
                Width = 420,
                Font = new Font("Segoe UI", 10F),
                ForeColor = Color.White,
                TextAlign = ContentAlignment.MiddleRight
            };
            header.Controls.Add(welcome);
            header.Controls.Add(title);

            // ---------------------------------------------------------------- sidebar
            navigation = new FormNavigationService(this);
            var sidebar = new Panel { Dock = DockStyle.Left, Width = 220, BackColor = SidebarColor, Padding = new Padding(0, 12, 0, 12) };
            var logoutButton = SidebarButton("Log out", false);
            logoutButton.Dock = DockStyle.Bottom;
            logoutButton.Height = 48;
            logoutButton.BackColor = Color.FromArgb(19, 50, 77);
            logoutButton.TextAlign = ContentAlignment.MiddleCenter;
            logoutButton.Padding = Padding.Empty;
            logoutButton.Click += (_, _) => PatientUi.LogOut(this);

            // Added bottom-up: top-docked controls added last appear first.
            sidebar.Controls.Add(logoutButton);
            sidebar.Controls.Add(SidebarButton("My Profile", false, () => navigation.ShowPage<patientProfile>()));
            sidebar.Controls.Add(SidebarButton("My Records", true, () => _ = LoadAllAsync()));
            sidebar.Controls.Add(SidebarButton("My Appointments", false, () => navigation.ShowPage<patientMyAppointments>()));
            sidebar.Controls.Add(SidebarButton("Book Appointment", false, () => navigation.ShowPage<patientBookAppointment>()));
            sidebar.Controls.Add(SidebarButton("Dashboard", false, () => navigation.ReturnToRoot()));

            // ---------------------------------------------------------------- content
            var content = new TableLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(16), ColumnCount = 1, RowCount = 2, BackColor = RecordUi.Page };
            content.RowStyles.Add(new RowStyle(SizeType.Percent, 56));
            content.RowStyles.Add(new RowStyle(SizeType.Percent, 44));

            // Visits card
            var visitsCard = Card();
            visitsCard.Margin = new Padding(0, 0, 0, 12);
            visitsView = new VisitHistoryView(showObservations: false);
            visitsInfoLabel = new Label
            {
                Dock = DockStyle.Top,
                Height = 24,
                ForeColor = RecordUi.Muted,
                Text = "Your completed visits. Select a visit to see the diagnosis, prescriptions and treatment plan."
            };
            visitsCard.Controls.Add(visitsView);
            visitsCard.Controls.Add(visitsInfoLabel);
            visitsCard.Controls.Add(RecordUi.CreateTitle("My visits"));

            // Bills card: list on the left, items and payments of the selected bill on the right
            var billsCard = Card();
            billsCard.Margin = new Padding(0);
            balanceLabel = new Label { Dock = DockStyle.Top, Height = 24, Font = UiFonts.Bold9, ForeColor = RecordUi.Muted };

            billsGrid = RecordUi.CreateGrid();
            billStatusColumn = RecordUi.Column("Status", 110);
            billsGrid.Columns.AddRange(
                RecordUi.Column("Invoice", 85),
                RecordUi.Column("Date", 75),
                RecordUi.Column("Items", 115),
                RecordUi.Column("Total", 95, rightAlign: true),
                RecordUi.Column("Balance", 90, rightAlign: true),
                billStatusColumn);
            billsGrid.CellFormatting += BillsGrid_CellFormatting;
            billsGrid.CurrentCellChanged += async (_, _) => await ShowSelectedBillAsync();

            billDetailsBox = new RichTextBox
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                BorderStyle = BorderStyle.FixedSingle,
                BackColor = Color.White,
                Font = UiFonts.Regular9,
                TabStop = false,
                Margin = new Padding(0)
            };

            var billsLayout = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1 };
            billsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 68));
            billsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 32));
            billsLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            billsGrid.Margin = new Padding(0, 0, 10, 0);
            billsLayout.Controls.Add(billsGrid, 0, 0);
            billsLayout.Controls.Add(billDetailsBox, 1, 0);

            billsCard.Controls.Add(billsLayout);
            billsCard.Controls.Add(balanceLabel);
            billsCard.Controls.Add(RecordUi.CreateTitle("My bills"));

            content.Controls.Add(visitsCard, 0, 0);
            content.Controls.Add(billsCard, 0, 1);

            Controls.Add(content);
            Controls.Add(sidebar);
            Controls.Add(header);

            CloseConfirmation.AttachExit(this);
            Load += async (_, _) => await LoadAllAsync();
        }

        private static Panel Card() => new()
        {
            Dock = DockStyle.Fill,
            BackColor = Color.White,
            BorderStyle = BorderStyle.FixedSingle,
            Padding = new Padding(16, 8, 16, 12)
        };

        private static Button SidebarButton(string text, bool active, Action? onClick = null)
        {
            var button = new Button
            {
                Text = text,
                Dock = DockStyle.Top,
                Height = 52,
                BackColor = active ? ActiveColor : SidebarColor,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10F, active ? FontStyle.Bold : FontStyle.Regular),
                FlatStyle = FlatStyle.Flat,
                Padding = new Padding(16, 0, 0, 0),
                TextAlign = ContentAlignment.MiddleLeft,
                UseVisualStyleBackColor = false
            };
            button.FlatAppearance.BorderSize = 0;
            if (onClick != null)
            {
                button.Click += (_, _) => onClick();
            }
            return button;
        }

        private async Task LoadAllAsync()
        {
            if (PatientUi.RequirePatient(this) is not { } patient)
            {
                return;
            }

            UseWaitCursor = true;
            try
            {
                var visits = await PatientRecordData.GetVisitHistoryAsync(patient.PatientId, includeObservations: false);
                visitsView.SetVisits(visits, "You have no completed visits yet. Your records appear here after each visit.");

                var bills = await ReceptionData.GetInvoicesAsync(patient.PatientId);
                FillBills(bills);
            }
            catch (Exception ex)
            {
                PatientUi.ShowDbError(this, "Your records could not be loaded.", ex);
            }
            finally
            {
                UseWaitCursor = false;
            }
        }

        private void FillBills(IReadOnlyList<ReceptionData.InvoiceSummary> bills)
        {
            billsGrid.Rows.Clear();
            billDetailsBox.Clear();
            foreach (var bill in bills)
            {
                int index = billsGrid.Rows.Add(bill.Number, bill.Date.ToString("MMM d"), bill.Description,
                    $"₱{bill.Amount:N2}", bill.IsVoided ? "-" : $"₱{bill.Balance:N2}", bill.Status);
                billsGrid.Rows[index].Tag = bill;
            }

            decimal outstanding = bills.Sum(b => b.Balance); // voided bills have no balance
            balanceLabel.Text = bills.Count == 0
                ? "You have no bills."
                : outstanding > 0m ? $"Outstanding balance: ₱{outstanding:N2}" : "All bills are paid. Thank you!";
            balanceLabel.ForeColor = outstanding > 0m ? DueColor : PaidColor;

            if (billsGrid.Rows.Count == 0)
            {
                billDetailsBox.Text = "Bills from your visits will appear here.";
                return;
            }

            // Show the newest bill's details right away (rows are tagged only after they are added).
            billsGrid.CurrentCell = billsGrid.Rows[0].Cells[0];
            _ = ShowSelectedBillAsync();
        }

        private async Task ShowSelectedBillAsync()
        {
            if (billsGrid.CurrentRow?.Tag is not ReceptionData.InvoiceSummary bill)
            {
                return;
            }

            int request = ++billRequest;
            try
            {
                var lines = await ReceptionData.GetInvoiceLinesAsync(bill.Id);
                var payments = await ReceptionData.GetPaymentsAsync(bill.Id);
                if (request != billRequest)
                {
                    return; // a newer selection is loading
                }

                var box = billDetailsBox;
                box.Clear();
                void Heading(string text)
                {
                    if (box.TextLength > 0) box.AppendText(Environment.NewLine);
                    box.SelectionFont = UiFonts.Bold10;
                    box.SelectionColor = RecordUi.Text;
                    box.AppendText(text + Environment.NewLine);
                    box.SelectionFont = UiFonts.Regular9;
                    box.SelectionColor = Color.FromArgb(33, 37, 41);
                }

                Heading($"{bill.Number} - {bill.Date:MMMM d, yyyy}");
                if (bill.IsVoided)
                {
                    box.SelectionColor = RecordUi.VoidedText;
                    box.AppendText($"This bill was cancelled (voided) on {bill.VoidedAt:MMM d, yyyy}. You do not need to pay it." + Environment.NewLine);
                }

                Heading("Items");
                foreach (var line in lines)
                {
                    string quantity = line.Quantity > 1 ? $" x{line.Quantity}" : string.Empty;
                    box.AppendText($"• {line.Description}{quantity}   ₱{line.Total:N2}" + Environment.NewLine);
                }
                box.AppendText($"Total: ₱{bill.Amount:N2}" + Environment.NewLine);

                Heading("Payments");
                if (payments.Count == 0)
                {
                    box.AppendText("No payments yet." + Environment.NewLine);
                }
                // Each payment is a deduction: previous balance -> new balance. Balances are worked out in the
                // order the payments were made, then listed newest first.
                var paymentLines = new List<string>();
                decimal running = bill.Amount;
                foreach (var payment in payments.OrderBy(p => p.Date).ThenBy(p => p.PaymentId))
                {
                    decimal after = Math.Max(0m, running - payment.Amount);
                    paymentLines.Add($"• {payment.Date:MMM d, yyyy}  {payment.Reference}  {payment.Method}   – ₱{payment.Amount:N2}   (balance ₱{running:N2} → ₱{after:N2})");
                    running = after;
                }
                for (int i = paymentLines.Count - 1; i >= 0; i--)
                {
                    box.AppendText(paymentLines[i] + Environment.NewLine);
                }

                if (!bill.IsVoided)
                {
                    box.SelectionFont = UiFonts.Bold9;
                    box.SelectionColor = bill.Balance > 0m ? DueColor : PaidColor;
                    box.AppendText(Environment.NewLine + (bill.Balance > 0m ? $"Balance due: ₱{bill.Balance:N2}" : "Paid in full"));
                }

                box.SelectionStart = 0;
                box.ScrollToCaret();
            }
            catch (Exception ex)
            {
                if (request == billRequest)
                {
                    billDetailsBox.Text = "The bill details could not be loaded.";
                    PatientUi.ShowDbError(this, "The bill details could not be loaded.", ex);
                }
            }
        }

        private void BillsGrid_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || e.CellStyle is null || billsGrid.Columns[e.ColumnIndex] != billStatusColumn || e.Value is not string status)
            {
                return;
            }

            var color = status switch
            {
                "Paid" => PaidColor,
                "Unpaid" => DueColor,
                _ => RecordUi.VoidedText
            };
            e.CellStyle.ForeColor = color;
            e.CellStyle.SelectionForeColor = color;
            e.CellStyle.Font = UiFonts.Bold9;
        }
    }
}

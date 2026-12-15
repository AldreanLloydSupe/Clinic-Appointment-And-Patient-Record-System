using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Clinic_Appoinment_And_Patient_Record_System;

/// <summary>Colours and control factories shared by the patient record screens (same look as the rest of the app).</summary>
internal static class RecordUi
{
    public static readonly Color Primary = Color.FromArgb(35, 83, 125);
    public static readonly Color Text = Color.FromArgb(0, 55, 105);
    public static readonly Color Muted = Color.FromArgb(96, 108, 122);
    public static readonly Color Border = Color.FromArgb(200, 210, 222);
    public static readonly Color Page = Color.FromArgb(241, 243, 246);
    public static readonly Color VoidedText = Color.FromArgb(150, 150, 150);
    public static readonly Color PaidColor = Color.FromArgb(48, 125, 62);
    public static readonly Color DueColor = Color.FromArgb(190, 43, 43);

    /// <summary>Colour of a billing label: green when paid, red when money is due or the visit is not billed.</summary>
    public static Color BillingColor(string billing) =>
        billing == "Paid" || billing.EndsWith("- Paid", StringComparison.Ordinal) ? PaidColor
        : billing.EndsWith(" due", StringComparison.Ordinal) || billing == "Not billed" ? DueColor
        : Muted;

    /// <summary>A read-only, full-row-select grid styled like the existing screens.</summary>
    public static DataGridView CreateGrid()
    {
        var grid = new DataGridView
        {
            Dock = DockStyle.Fill,
            ReadOnly = true,
            AllowUserToAddRows = false,
            AllowUserToDeleteRows = false,
            AllowUserToResizeRows = false,
            MultiSelect = false,
            SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
            BackgroundColor = Color.White,
            BorderStyle = BorderStyle.FixedSingle,
            RowHeadersVisible = false,
            EnableHeadersVisualStyles = false,
            GridColor = Color.FromArgb(220, 226, 232),
            ColumnHeadersHeight = 32,
            ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing,
            CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal
        };
        grid.ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle
        {
            BackColor = Color.FromArgb(218, 228, 238),
            ForeColor = Color.FromArgb(0, 35, 70),
            SelectionBackColor = Color.FromArgb(218, 228, 238),
            SelectionForeColor = Color.FromArgb(0, 35, 70),
            Font = UiFonts.Bold9,
            Alignment = DataGridViewContentAlignment.MiddleLeft
        };
        grid.DefaultCellStyle = new DataGridViewCellStyle
        {
            BackColor = Color.White,
            ForeColor = Color.FromArgb(33, 37, 41),
            SelectionBackColor = Color.FromArgb(207, 224, 240),
            SelectionForeColor = Color.FromArgb(0, 35, 70),
            Font = UiFonts.Regular9
        };
        grid.AlternatingRowsDefaultCellStyle = new DataGridViewCellStyle { BackColor = Color.FromArgb(248, 250, 252) };
        grid.RowTemplate.Height = 28;
        return grid;
    }

    public static DataGridViewTextBoxColumn Column(string header, float weight, bool rightAlign = false)
    {
        var column = new DataGridViewTextBoxColumn { HeaderText = header, FillWeight = weight, MinimumWidth = 40, SortMode = DataGridViewColumnSortMode.NotSortable };
        if (rightAlign)
        {
            column.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
        }
        return column;
    }

    public static Button CreateButton(string text, bool primary, int width = 130)
    {
        var button = new Button
        {
            Text = text,
            Size = new Size(width, 36),
            FlatStyle = FlatStyle.Flat,
            Font = UiFonts.Bold9,
            BackColor = primary ? Primary : Color.White,
            ForeColor = primary ? Color.White : Text,
            UseVisualStyleBackColor = false,
            Cursor = Cursors.Hand
        };
        button.FlatAppearance.BorderSize = primary ? 0 : 1;
        button.FlatAppearance.BorderColor = Border;
        return button;
    }

    public static Label CreateTitle(string text) => new()
    {
        Text = text,
        Dock = DockStyle.Top,
        Height = 30,
        Font = UiFonts.Bold10,
        ForeColor = Text,
        TextAlign = ContentAlignment.MiddleLeft
    };

    /// <summary>Formats a visit's details as readable text, e.g. for the details box next to a history list.</summary>
    public static void RenderVisit(RichTextBox box, VisitHistoryEntry visit, bool showObservations)
    {
        box.Clear();
        void Heading(string text)
        {
            if (box.TextLength > 0) box.AppendText(Environment.NewLine);
            box.SelectionFont = UiFonts.Bold10;
            box.SelectionColor = Text;
            box.AppendText(text + Environment.NewLine);
            box.SelectionFont = UiFonts.Regular9;
            box.SelectionColor = Color.FromArgb(33, 37, 41);
        }
        void Line(string text) => box.AppendText(text + Environment.NewLine);
        static string OrDash(string value) => string.IsNullOrWhiteSpace(value) ? "-" : value.Trim();

        box.SelectionFont = UiFonts.Bold10;
        box.SelectionColor = Text;
        box.AppendText($"{visit.Date:dddd, MMMM d, yyyy  h:mm tt}" + Environment.NewLine);
        box.SelectionFont = UiFonts.Regular9;
        box.SelectionColor = Muted;
        box.AppendText($"{OrDash(visit.TypeName)} with {OrDash(visit.ProviderName)}" + Environment.NewLine);
        box.SelectionColor = Color.FromArgb(33, 37, 41);

        Heading("Reason / chief complaint");
        Line(OrDash(visit.ChiefComplaint));

        if (showObservations)
        {
            Heading("Observations");
            Line(OrDash(visit.Observations));
        }

        Heading("Diagnosis");
        if (visit.Diagnoses.Count == 0)
        {
            Line("-");
        }
        foreach (var d in visit.Diagnoses)
        {
            Line(string.IsNullOrWhiteSpace(d.Code) ? $"• {d.Description}" : $"• {d.Description} ({d.Code})");
        }

        Heading("Prescriptions");
        if (visit.Prescriptions.Count == 0)
        {
            Line("-");
        }
        foreach (var p in visit.Prescriptions)
        {
            Line($"• {PrescriptionText(p)}");
        }

        Heading("Treatment plan");
        Line(OrDash(visit.TreatmentPlan));

        box.SelectionStart = 0;
        box.ScrollToCaret();
    }

    /// <summary>"Amoxicillin 500 mg - 3x a day - for 7 days. Take after meals".</summary>
    public static string PrescriptionText(ProviderPrescription p)
    {
        var parts = new[] { $"{p.Medication} {p.Dosage}".Trim(), p.Frequency, string.IsNullOrWhiteSpace(p.Duration) ? "" : $"for {p.Duration}" }
            .Where(s => !string.IsNullOrWhiteSpace(s));
        string text = string.Join(" - ", parts);
        return string.IsNullOrWhiteSpace(p.Instructions) ? text : $"{text}. {p.Instructions.Trim()}";
    }
}

/// <summary>
/// A list of past visits with the selected visit's details below it.
/// Used by the provider's "Patient history" window and the patient's "My Records" page.
/// </summary>
[System.ComponentModel.DesignerCategory("Code")]
internal sealed class VisitHistoryView : UserControl
{
    private readonly bool showObservations;
    private readonly DataGridView grid;
    private readonly RichTextBox details;
    private readonly Label emptyLabel;

    public VisitHistoryView(bool showObservations)
    {
        this.showObservations = showObservations;
        Dock = DockStyle.Fill;
        BackColor = Color.White;

        grid = RecordUi.CreateGrid();
        grid.Columns.AddRange(
            RecordUi.Column("Date", 80),
            RecordUi.Column("Doctor", 90),
            RecordUi.Column("Diagnosis", 130));
        grid.CurrentCellChanged += (_, _) => ShowSelected();

        details = new RichTextBox
        {
            Dock = DockStyle.Fill,
            ReadOnly = true,
            BorderStyle = BorderStyle.FixedSingle,
            BackColor = Color.White,
            Font = UiFonts.Regular9,
            DetectUrls = false,
            TabStop = false
        };

        emptyLabel = new Label
        {
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleCenter,
            ForeColor = RecordUi.Muted,
            Visible = false
        };

        // List on the left, details of the selected visit on the right.
        var gridHost = new Panel { Dock = DockStyle.Fill, Margin = new Padding(0, 0, 10, 0) };
        gridHost.Controls.Add(grid);
        gridHost.Controls.Add(emptyLabel);
        details.Margin = new Padding(0);

        var layout = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1 };
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        layout.Controls.Add(gridHost, 0, 0);
        layout.Controls.Add(details, 1, 0);
        Controls.Add(layout);
    }

    public int Count => grid.Rows.Count;

    public void SetVisits(IReadOnlyList<VisitHistoryEntry> visits, string emptyText)
    {
        grid.Rows.Clear();
        details.Clear();
        foreach (var visit in visits)
        {
            int index = grid.Rows.Add(visit.Date.ToString("MMM d, yyyy"), visit.ProviderName, visit.DiagnosisSummary);
            grid.Rows[index].Tag = visit;
        }

        bool empty = visits.Count == 0;
        emptyLabel.Text = emptyText;
        emptyLabel.Visible = empty;
        grid.Visible = !empty;
        if (empty)
        {
            details.Text = string.Empty;
            return;
        }

        grid.ClearSelection();
        grid.CurrentCell = grid.Rows[0].Cells[0];
        grid.Rows[0].Selected = true;
        ShowSelected();
    }

    private void ShowSelected()
    {
        if (grid.CurrentRow?.Tag is VisitHistoryEntry visit)
        {
            RecordUi.RenderVisit(details, visit, showObservations);
        }
    }
}

/// <summary>Provider window: the patient's earlier completed visits (full clinical details).</summary>
[System.ComponentModel.DesignerCategory("Code")]
internal sealed class VisitHistoryDialog : Form
{
    private readonly int patientId;
    private readonly int excludeAppointmentId;
    private readonly VisitHistoryView view;
    private readonly Label infoLabel;

    public VisitHistoryDialog(int patientId, string patientName, string allergies, int excludeAppointmentId)
    {
        this.patientId = patientId;
        this.excludeAppointmentId = excludeAppointmentId;

        Text = $"Patient history - {patientName}";
        StartPosition = FormStartPosition.CenterParent;
        ShowInTaskbar = false;
        MinimizeBox = false;
        Font = UiFonts.Regular9;
        BackColor = Color.White;
        ClientSize = new Size(900, 620);
        MinimumSize = new Size(700, 480);
        Padding = new Padding(16, 10, 16, 12);

        var title = RecordUi.CreateTitle($"Earlier visits of {patientName}");
        bool hasAllergies = !string.IsNullOrWhiteSpace(allergies);
        infoLabel = new Label
        {
            Dock = DockStyle.Top,
            Height = 26,
            ForeColor = hasAllergies ? PatientsAllergyColor : RecordUi.Muted,
            Font = hasAllergies ? UiFonts.Bold9 : UiFonts.Regular9,
            Text = hasAllergies ? $"Allergies: {allergies}" : "Allergies: none recorded"
        };

        view = new VisitHistoryView(showObservations: true);
        var viewHost = new Panel { Dock = DockStyle.Fill, Padding = new Padding(0, 4, 0, 8) };
        viewHost.Controls.Add(view);

        var closeButton = RecordUi.CreateButton("Close", primary: false, 100);
        closeButton.DialogResult = DialogResult.Cancel;
        var bottom = new FlowLayoutPanel { Dock = DockStyle.Bottom, Height = 42, FlowDirection = FlowDirection.RightToLeft };
        bottom.Controls.Add(closeButton);

        Controls.Add(viewHost);
        Controls.Add(bottom);
        Controls.Add(infoLabel);
        Controls.Add(title);
        CancelButton = closeButton;

        Shown += async (_, _) => await LoadAsync();
    }

    private static readonly Color PatientsAllergyColor = Color.FromArgb(190, 43, 43);

    private async Task LoadAsync()
    {
        UseWaitCursor = true;
        try
        {
            var visits = await PatientRecordData.GetVisitHistoryAsync(patientId, excludeAppointmentId, includeObservations: true);
            view.SetVisits(visits, "No earlier completed visits for this patient.");
            await AuditLog.TryLogAsync(AuditLog.ViewedPatientRecord, patientId);
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, $"The visit history could not be loaded.\n\n{ex.Message}", "Database unavailable", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
        finally
        {
            UseWaitCursor = false;
        }
    }
}

/// <summary>
/// Reception window: every appointment of a patient with its status and billing state
/// (e.g. "INV-0001 - Paid"). Contains no clinical details.
/// </summary>
[System.ComponentModel.DesignerCategory("Code")]
internal sealed class AppointmentHistoryDialog : Form
{
    private readonly int patientId;
    private readonly DataGridView grid;
    private readonly Label summaryLabel;
    private readonly DataGridViewTextBoxColumn statusColumn;
    private readonly DataGridViewTextBoxColumn billingColumn;

    public AppointmentHistoryDialog(int patientId, string patientName)
    {
        this.patientId = patientId;

        Text = $"Appointment history - {patientName}";
        StartPosition = FormStartPosition.CenterParent;
        ShowInTaskbar = false;
        MinimizeBox = false;
        Font = UiFonts.Regular9;
        BackColor = Color.White;
        ClientSize = new Size(960, 520);
        MinimumSize = new Size(720, 400);
        Padding = new Padding(16, 10, 16, 12);

        var title = RecordUi.CreateTitle($"Appointment history of {patientName}");
        summaryLabel = new Label { Dock = DockStyle.Top, Height = 26, ForeColor = RecordUi.Muted, Text = "Loading..." };

        grid = RecordUi.CreateGrid();
        statusColumn = RecordUi.Column("Status", 70);
        billingColumn = RecordUi.Column("Billing", 130);
        grid.Columns.AddRange(
            RecordUi.Column("Date", 80),
            RecordUi.Column("Time", 50),
            RecordUi.Column("Doctor", 95),
            RecordUi.Column("Service", 110),
            statusColumn,
            RecordUi.Column("Reason", 85),
            billingColumn);
        grid.CellFormatting += (_, e) =>
        {
            if (e.RowIndex < 0 || e.CellStyle is null || e.Value is not string text)
                return;
            if (grid.Columns[e.ColumnIndex] == statusColumn)
            {
                e.CellStyle.ForeColor = e.CellStyle.SelectionForeColor = StatusColors.For(text);
                e.CellStyle.Font = UiFonts.Bold9;
            }
            else if (grid.Columns[e.ColumnIndex] == billingColumn)
            {
                e.CellStyle.ForeColor = e.CellStyle.SelectionForeColor = RecordUi.BillingColor(text);
            }
        };
        var gridHost = new Panel { Dock = DockStyle.Fill, Padding = new Padding(0, 4, 0, 8) };
        gridHost.Controls.Add(grid);

        var closeButton = RecordUi.CreateButton("Close", primary: false, 100);
        closeButton.DialogResult = DialogResult.Cancel;
        var bottom = new FlowLayoutPanel { Dock = DockStyle.Bottom, Height = 42, FlowDirection = FlowDirection.RightToLeft };
        bottom.Controls.Add(closeButton);

        Controls.Add(gridHost);
        Controls.Add(bottom);
        Controls.Add(summaryLabel);
        Controls.Add(title);
        CancelButton = closeButton;

        Shown += async (_, _) => await LoadAsync();
    }

    private async Task LoadAsync()
    {
        UseWaitCursor = true;
        try
        {
            var rows = await PatientRecordData.GetAppointmentHistoryAsync(patientId);
            grid.Rows.Clear();
            foreach (var row in rows)
            {
                grid.Rows.Add(row.Start.ToString("MMM d, yyyy"), row.Start.ToString("h:mm tt"), row.ProviderName,
                    row.TypeName, row.Status, row.Reason, row.Billing);
            }

            int completed = rows.Count(r => r.Status == "Completed");
            int paid = rows.Count(r => r.Billing.EndsWith("- Paid", StringComparison.Ordinal));
            int upcoming = rows.Count(r => r.Status is "Requested" or "Confirmed" && r.Start >= DateTime.Now);
            summaryLabel.Text = rows.Count == 0
                ? "This patient has no appointments yet."
                : $"{rows.Count} appointment(s): {completed} completed ({paid} paid), {upcoming} upcoming.";
        }
        catch (Exception ex)
        {
            summaryLabel.Text = "Appointments could not be loaded.";
            MessageBox.Show(this, $"The appointment history could not be loaded.\n\n{ex.Message}", "Database unavailable", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
        finally
        {
            UseWaitCursor = false;
        }
    }
}

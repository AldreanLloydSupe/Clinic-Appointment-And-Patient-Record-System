using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Printing;
using System.Linq;
using System.Windows.Forms;

namespace Clinic_Appoinment_And_Patient_Record_System;

/// <summary>A titled block of wrapped text lines on a printed medical document. An empty heading prints only the lines.</summary>
public sealed record MedicalPrintBlock(string Heading, IReadOnlyList<string> Lines);

/// <summary>
/// Prints a one-or-more page clinic document: clinic letterhead (from Admin › Settings), a title,
/// patient details, text blocks and a signature line. Used for prescriptions and medical certificates.
/// </summary>
public sealed class MedicalPrintDocument : PrintDocument
{
    private readonly string title;
    private readonly IReadOnlyList<(string Label, string Value)> details;
    private readonly IReadOnlyList<MedicalPrintBlock> blocks;
    private readonly string signatureName;
    private readonly string signatureCaption;
    private readonly bool showRxSymbol;

    private readonly Font clinicFont = new("Segoe UI", 16F, FontStyle.Bold);
    private readonly Font titleFont = new("Segoe UI", 14F, FontStyle.Bold);
    private readonly Font rxFont = new("Times New Roman", 28F, FontStyle.Bold | FontStyle.Italic);
    private readonly Font headingFont = new("Segoe UI", 10.5F, FontStyle.Bold);
    private readonly Font bodyFont = new("Segoe UI", 10.5F);
    private readonly Font labelFont = new("Segoe UI", 10F, FontStyle.Bold);
    private readonly Font smallFont = new("Segoe UI", 8.5F);

    private int blockIndex;
    private int lineIndex;
    private int pageNumber;
    private bool signatureDone;

    public MedicalPrintDocument(string documentName, string title, IReadOnlyList<(string Label, string Value)> details,
        IReadOnlyList<MedicalPrintBlock> blocks, string signatureName, string signatureCaption, bool showRxSymbol = false)
    {
        DocumentName = documentName;
        this.title = title;
        this.details = details;
        this.blocks = blocks;
        this.signatureName = signatureName;
        this.signatureCaption = signatureCaption;
        this.showRxSymbol = showRxSymbol;
    }

    /// <summary>Shows the standard print preview (print, or save as PDF with "Microsoft Print to PDF").</summary>
    public static void ShowPreview(IWin32Window owner, MedicalPrintDocument document)
    {
        using (document)
        using (var preview = new PrintPreviewDialog
        {
            Document = document,
            Width = 900,
            Height = 900,
            StartPosition = FormStartPosition.CenterParent,
            UseAntiAlias = true,
            Text = $"Print preview - {document.DocumentName}"
        })
        {
            preview.ShowDialog(owner);
        }
    }

    /// <summary>"Dr. Juan Cruz" (adds the title unless the name already has it).</summary>
    public static string DoctorName(string name)
    {
        name = name.Trim();
        return name.StartsWith("Dr", StringComparison.OrdinalIgnoreCase) ? name : $"Dr. {name}";
    }

    protected override void OnBeginPrint(PrintEventArgs e)
    {
        base.OnBeginPrint(e);
        blockIndex = 0;
        lineIndex = -1; // -1 = heading of the current block not printed yet
        pageNumber = 0;
        signatureDone = false;
    }

    protected override void OnPrintPage(PrintPageEventArgs e)
    {
        base.OnPrintPage(e);
        var g = e.Graphics!;
        var area = e.MarginBounds;
        float y = area.Top;
        pageNumber++;

        y = DrawLetterhead(g, area, y);
        if (pageNumber == 1)
        {
            y = DrawTitleAndDetails(g, area, y);
        }

        float left = area.Left;
        float width = area.Width;
        float signatureHeight = 110;

        while (blockIndex < blocks.Count)
        {
            var block = blocks[blockIndex];
            if (lineIndex < 0)
            {
                // Keep a heading together with at least its first line.
                float needed = headingFont.GetHeight(g) + bodyFont.GetHeight(g) * 2;
                if (y + needed > area.Bottom && y > area.Top + 1)
                {
                    goto NextPage;
                }

                if (block.Heading.Length > 0)
                {
                    g.DrawString(block.Heading, headingFont, Brushes.Black, left, y);
                    y += headingFont.GetHeight(g) + 2;
                }
                lineIndex = 0;
            }

            while (lineIndex < block.Lines.Count)
            {
                string line = block.Lines[lineIndex];
                var size = g.MeasureString(line, bodyFont, (int)width);
                if (y + size.Height > area.Bottom)
                {
                    goto NextPage;
                }

                g.DrawString(line, bodyFont, Brushes.Black, new RectangleF(left, y, width, size.Height + 2));
                y += size.Height + 2;
                lineIndex++;
            }

            y += 12;
            blockIndex++;
            lineIndex = -1;
        }

        if (!signatureDone)
        {
            if (y + signatureHeight > area.Bottom && y > area.Top + 1)
            {
                goto NextPage;
            }

            DrawSignature(g, area, Math.Max(y + 30, area.Bottom - signatureHeight));
            signatureDone = true;
        }

    NextPage:
        g.DrawString($"Printed {DateTime.Now:MMM d, yyyy h:mm tt}", smallFont, Brushes.Gray, area.Left, area.Bottom + 12);
        g.DrawString($"Page {pageNumber}", smallFont, Brushes.Gray, area.Right - 50, area.Bottom + 12);
        e.HasMorePages = !signatureDone;
    }

    private float DrawLetterhead(Graphics g, Rectangle area, float y)
    {
        using var center = new StringFormat { Alignment = StringAlignment.Center };
        g.DrawString(ClinicSettings.ClinicName, clinicFont, Brushes.Black, new RectangleF(area.Left, y, area.Width, 40), center);
        y += clinicFont.GetHeight(g) + 2;

        var contact = new[]
        {
            ClinicSettings.Get(ClinicSettings.AddressKey),
            string.Join("   |   ", new[] { ClinicSettings.Get(ClinicSettings.PhoneKey), ClinicSettings.Get(ClinicSettings.EmailKey) }
                .Where(s => !string.IsNullOrWhiteSpace(s)))
        }.Where(s => !string.IsNullOrWhiteSpace(s));

        foreach (var line in contact)
        {
            g.DrawString(line, smallFont, Brushes.DimGray, new RectangleF(area.Left, y, area.Width, 20), center);
            y += smallFont.GetHeight(g) + 1;
        }

        y += 6;
        using var pen = new Pen(Color.FromArgb(35, 83, 125), 2);
        g.DrawLine(pen, area.Left, y, area.Right, y);
        return y + 14;
    }

    private float DrawTitleAndDetails(Graphics g, Rectangle area, float y)
    {
        using var center = new StringFormat { Alignment = StringAlignment.Center };
        g.DrawString(title, titleFont, Brushes.Black, new RectangleF(area.Left, y, area.Width, 30), center);
        y += titleFont.GetHeight(g) + 12;

        // Details in two columns: label in bold, value next to it.
        float columnWidth = area.Width / 2f;
        using var noWrap = new StringFormat { Trimming = StringTrimming.EllipsisCharacter, FormatFlags = StringFormatFlags.NoWrap };
        for (int i = 0; i < details.Count; i++)
        {
            var (label, value) = details[i];
            float x = area.Left + (i % 2) * columnWidth;
            g.DrawString(label + ":", labelFont, Brushes.Black, x, y);
            float labelWidth = g.MeasureString(label + ": ", labelFont).Width;
            g.DrawString(value, bodyFont, Brushes.Black, new RectangleF(x + labelWidth, y, columnWidth - labelWidth - 8, bodyFont.GetHeight(g) + 2), noWrap);
            if (i % 2 == 1 || i == details.Count - 1)
            {
                y += bodyFont.GetHeight(g) + 6;
            }
        }

        y += 4;
        g.DrawLine(Pens.LightGray, area.Left, y, area.Right, y);
        y += 12;

        if (showRxSymbol)
        {
            g.DrawString("Rx", rxFont, Brushes.Black, area.Left, y);
            y += rxFont.GetHeight(g) + 4;
        }

        return y;
    }

    private void DrawSignature(Graphics g, Rectangle area, float y)
    {
        float width = 260;
        float x = area.Right - width;
        using var center = new StringFormat { Alignment = StringAlignment.Center };
        g.DrawLine(Pens.Black, x, y + 40, area.Right, y + 40);
        g.DrawString(signatureName, labelFont, Brushes.Black, new RectangleF(x, y + 44, width, 22), center);
        g.DrawString(signatureCaption, smallFont, Brushes.DimGray, new RectangleF(x, y + 66, width, 20), center);
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            foreach (var font in new[] { clinicFont, titleFont, rxFont, headingFont, bodyFont, labelFont, smallFont })
            {
                font.Dispose();
            }
        }
        base.Dispose(disposing);
    }
}

/// <summary>Asks the provider for the diagnosis, recommendation and purpose printed on a medical certificate.</summary>
[System.ComponentModel.DesignerCategory("Code")]
internal sealed class MedicalCertificateDialog : Form
{
    private readonly TextBox diagnosisBox;
    private readonly TextBox recommendationBox;
    private readonly TextBox purposeBox;

    public string Diagnosis => diagnosisBox.Text.Trim();
    public string Recommendation => recommendationBox.Text.Trim();
    public string Purpose => purposeBox.Text.Trim();

    public MedicalCertificateDialog(string patientName, DateTime visitDate, string diagnosis)
    {
        Text = "Medical certificate";
        FormBorderStyle = FormBorderStyle.FixedDialog;
        StartPosition = FormStartPosition.CenterParent;
        MaximizeBox = false;
        MinimizeBox = false;
        ShowInTaskbar = false;
        Font = UiFonts.Regular9;
        BackColor = Color.White;
        ClientSize = new Size(520, 430);

        var header = new Label
        {
            Text = $"{patientName} - examined {visitDate:MMMM d, yyyy}",
            Font = UiFonts.Bold10,
            ForeColor = RecordUi.Text,
            Location = new Point(16, 14),
            Size = new Size(488, 24)
        };

        diagnosisBox = AddField("Diagnosis / findings", 48, 70, 0);
        diagnosisBox.Text = diagnosis;
        recommendationBox = AddField("Recommendation", 150, 70, 1);
        recommendationBox.PlaceholderText = $"e.g. Advised to rest for 3 days, from {visitDate:MMM d} to {visitDate.AddDays(2):MMM d, yyyy}.";
        purposeBox = AddField("Purpose (optional)", 252, 27, 2);
        purposeBox.Multiline = false;
        purposeBox.PlaceholderText = "e.g. school, work, travel";

        var note = new Label
        {
            Text = "The certificate is printed only; it is not stored. Its printing is recorded in the access log.",
            ForeColor = RecordUi.Muted,
            Location = new Point(16, 316),
            Size = new Size(488, 36)
        };

        var printButton = RecordUi.CreateButton("Preview && print", primary: true, 150);
        printButton.Location = new Point(246, 372);
        printButton.TabIndex = 3;
        var cancelButton = RecordUi.CreateButton("Cancel", primary: false, 100);
        cancelButton.Location = new Point(404, 372);
        cancelButton.DialogResult = DialogResult.Cancel;
        cancelButton.TabIndex = 4;

        printButton.Click += (_, _) =>
        {
            if (Diagnosis.Length == 0)
            {
                Warn("Enter the diagnosis or findings.", diagnosisBox);
                return;
            }
            if (Recommendation.Length == 0)
            {
                Warn("Enter the recommendation (for example the number of rest days).", recommendationBox);
                return;
            }
            DialogResult = DialogResult.OK;
        };

        Controls.AddRange(new Control[] { header, note, printButton, cancelButton });
        CancelButton = cancelButton;
        Shown += (_, _) => recommendationBox.Focus();
    }

    private TextBox AddField(string caption, int top, int height, int tabIndex)
    {
        Controls.Add(new Label { Text = caption, ForeColor = RecordUi.Text, Font = UiFonts.Bold9, Location = new Point(16, top), AutoSize = true });
        var box = new TextBox
        {
            Location = new Point(16, top + 22),
            Size = new Size(488, height),
            Multiline = true,
            ScrollBars = ScrollBars.Vertical,
            MaxLength = 400,
            TabIndex = tabIndex
        };
        Controls.Add(box);
        return box;
    }

    private void Warn(string message, Control focus)
    {
        MessageBox.Show(this, message, "Medical certificate", MessageBoxButtons.OK, MessageBoxIcon.Information);
        focus.Focus();
    }
}

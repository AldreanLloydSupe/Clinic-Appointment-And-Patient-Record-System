using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Printing;
using System.Linq;
using System.Windows.Forms;

namespace Clinic_Appoinment_And_Patient_Record_System;

/// <summary>A block of a printed document: an optional title, optional table headers, and rows of cells.</summary>
/// <param name="Weights">Relative column widths (defaults to equal widths).</param>
public sealed record PrintSection(string Title, string[] Headers, IReadOnlyList<string[]> Rows, float[]? Weights = null);

/// <summary>
/// Prints a title, a few heading lines and table sections over as many pages as needed.
/// Used for the admin report ("Export PDF" via "Microsoft Print to PDF") and billing receipts.
/// </summary>
public sealed class TablePrintDocument : PrintDocument
{
    private readonly string title;
    private readonly IReadOnlyList<string> headingLines;
    private readonly IReadOnlyList<PrintSection> sections;
    private readonly Font titleFont = new("Segoe UI", 15F, FontStyle.Bold);
    private readonly Font sectionFont = new("Segoe UI", 11F, FontStyle.Bold);
    private readonly Font headerFont = new("Segoe UI", 9F, FontStyle.Bold);
    private readonly Font bodyFont = new("Segoe UI", 9F);
    private int sectionIndex;
    private int rowIndex;
    private int pageNumber;

    public TablePrintDocument(string documentName, string title, IReadOnlyList<string> headingLines, IReadOnlyList<PrintSection> sections)
    {
        DocumentName = documentName;
        this.title = title;
        this.headingLines = headingLines;
        this.sections = sections;
    }

    /// <summary>Shows the standard print preview (the user can print or pick "Microsoft Print to PDF").</summary>
    public static void ShowPreview(IWin32Window owner, TablePrintDocument document)
    {
        using (document)
        using (var preview = new PrintPreviewDialog
        {
            Document = document,
            Width = 1000,
            Height = 760,
            StartPosition = FormStartPosition.CenterParent,
            UseAntiAlias = true,
            Text = $"Print preview - {document.DocumentName}"
        })
        {
            preview.ShowDialog(owner);
        }
    }

    protected override void OnBeginPrint(PrintEventArgs e)
    {
        base.OnBeginPrint(e);
        sectionIndex = 0;
        rowIndex = -1; // -1 = section title/header not printed yet
        pageNumber = 0;
    }

    protected override void OnPrintPage(PrintPageEventArgs e)
    {
        base.OnPrintPage(e);
        var g = e.Graphics!;
        var area = e.MarginBounds;
        float y = area.Top;
        pageNumber++;

        if (pageNumber == 1)
        {
            g.DrawString(title, titleFont, Brushes.Black, area.Left, y);
            y += titleFont.GetHeight(g) + 4;
            foreach (var line in headingLines)
            {
                g.DrawString(line, bodyFont, Brushes.DimGray, area.Left, y);
                y += bodyFont.GetHeight(g) + 2;
            }
            y += 10;
        }

        float rowHeight = bodyFont.GetHeight(g) + 6;
        while (sectionIndex < sections.Count)
        {
            var section = sections[sectionIndex];
            var widths = ColumnWidths(section, area.Width);

            if (rowIndex < 0)
            {
                float needed = sectionFont.GetHeight(g) + rowHeight * 2 + 8;
                if (y + needed > area.Bottom && y > area.Top + 1)
                {
                    break; // start the section on the next page
                }

                if (section.Title.Length > 0)
                {
                    g.DrawString(section.Title, sectionFont, Brushes.Black, area.Left, y);
                    y += sectionFont.GetHeight(g) + 4;
                }

                if (section.Headers.Length > 0)
                {
                    y = DrawRow(g, section.Headers, widths, area.Left, y, rowHeight, headerFont, header: true);
                }
                rowIndex = 0;
            }

            while (rowIndex < section.Rows.Count)
            {
                if (y + rowHeight > area.Bottom)
                {
                    goto NextPage;
                }

                y = DrawRow(g, section.Rows[rowIndex], widths, area.Left, y, rowHeight, bodyFont, header: false);
                rowIndex++;
            }

            if (section.Rows.Count == 0 && section.Headers.Length > 0)
            {
                g.DrawString("(no data)", bodyFont, Brushes.Gray, area.Left, y);
                y += rowHeight;
            }

            y += 14;
            sectionIndex++;
            rowIndex = -1;
        }

    NextPage:
        g.DrawString($"Page {pageNumber}", bodyFont, Brushes.Gray, area.Right - 60, area.Bottom + 10);
        g.DrawString($"Printed {DateTime.Now:MMM d, yyyy h:mm tt}", bodyFont, Brushes.Gray, area.Left, area.Bottom + 10);
        e.HasMorePages = sectionIndex < sections.Count;
    }

    private static float[] ColumnWidths(PrintSection section, float total)
    {
        int count = Math.Max(section.Headers.Length, section.Rows.Count > 0 ? section.Rows.Max(r => r.Length) : 1);
        var weights = section.Weights is { Length: > 0 } w && w.Length == count ? w : Enumerable.Repeat(1f, count).ToArray();
        float sum = weights.Sum();
        return weights.Select(x => total * x / sum).ToArray();
    }

    private static float DrawRow(Graphics g, string[] cells, float[] widths, float left, float y, float height, Font font, bool header)
    {
        if (header)
        {
            g.FillRectangle(Brushes.Gainsboro, left, y, widths.Sum(), height);
        }

        float x = left;
        using var format = new StringFormat { Trimming = StringTrimming.EllipsisCharacter, FormatFlags = StringFormatFlags.NoWrap, LineAlignment = StringAlignment.Center };
        for (int i = 0; i < widths.Length; i++)
        {
            string text = i < cells.Length ? cells[i] : string.Empty;
            g.DrawString(text, font, Brushes.Black, new RectangleF(x + 3, y, widths[i] - 6, height), format);
            x += widths[i];
        }

        g.DrawLine(Pens.LightGray, left, y + height, x, y + height);
        return y + height;
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            titleFont.Dispose();
            sectionFont.Dispose();
            headerFont.Dispose();
            bodyFont.Dispose();
        }
        base.Dispose(disposing);
    }
}

using System.Drawing;

namespace Clinic_Appoinment_And_Patient_Record_System;

/// <summary>
/// Shared fonts for cell formatting/painting. Creating a new Font on every
/// CellFormatting call leaks GDI handles, so grids reuse these instances.
/// </summary>
public static class UiFonts
{
    public static readonly Font Regular9 = new("Segoe UI", 9F);
    public static readonly Font Bold9 = new("Segoe UI", 9F, FontStyle.Bold);
    public static readonly Font Bold10 = new("Segoe UI", 10F, FontStyle.Bold);
}

/// <summary>One colour per appointment status, shared by the patient and provider screens.</summary>
public static class StatusColors
{
    public static Color For(string status) => status switch
    {
        "Completed" => Color.FromArgb(48, 125, 62),
        "Requested" or "Waiting for clinic confirmation" => Color.FromArgb(178, 112, 0),
        "Awaiting Patient" => AwaitingPatient,
        "Confirmed" or "Checked In" => Color.FromArgb(0, 130, 120),
        "In Progress" => Color.FromArgb(112, 47, 145),
        "Cancelled" or "No Show" => Color.FromArgb(190, 43, 43),
        _ => Color.FromArgb(0, 55, 105)
    };

    /// <summary>Older appointments from the former "patient accepts the new time" flow (front desk screens only).</summary>
    public static readonly Color AwaitingPatient = Color.FromArgb(37, 99, 175);
}

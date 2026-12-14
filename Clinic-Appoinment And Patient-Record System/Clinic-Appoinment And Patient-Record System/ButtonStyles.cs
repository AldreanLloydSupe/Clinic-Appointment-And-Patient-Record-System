using System.Collections.Generic;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;

namespace Clinic_Appoinment_And_Patient_Record_System;

/// <summary>
/// Flat WinForms buttons keep their custom BackColor when disabled (only the text dims), so a disabled
/// "Check In" still looks clickable. <see cref="GreyWhenDisabled"/> paints disabled buttons grey and puts
/// their own colours back when they are enabled again.
/// </summary>
public static class ButtonStyles
{
    public static readonly Color DisabledBack = Color.FromArgb(226, 229, 233);
    public static readonly Color DisabledFore = Color.FromArgb(150, 156, 163);
    public static readonly Color DisabledBorder = Color.FromArgb(210, 214, 219);

    private sealed record Look(Color Back, Color Fore, Color Border, Cursor Cursor);

    // Original colours of buttons that are currently greyed out (weak keys: disposed buttons are dropped).
    private static readonly ConditionalWeakTable<Button, Look> originals = new();
    private static readonly ConditionalWeakTable<Control, object> attached = new();

    /// <summary>Applies the grey disabled look to every button under <paramref name="root"/>, including ones added later.</summary>
    public static void GreyWhenDisabled(Control root)
    {
        if (attached.TryGetValue(root, out _))
        {
            return;
        }
        attached.Add(root, new object());

        if (root is Button button)
        {
            button.EnabledChanged += (_, _) => Apply(button);
            Apply(button);
            return;
        }

        foreach (Control child in root.Controls)
        {
            GreyWhenDisabled(child);
        }
        root.ControlAdded += (_, e) =>
        {
            if (e.Control != null)
            {
                GreyWhenDisabled(e.Control);
            }
        };
    }

    private static void Apply(Button button)
    {
        if (!button.Enabled)
        {
            if (!originals.TryGetValue(button, out _))
            {
                originals.Add(button, new Look(button.BackColor, button.ForeColor, button.FlatAppearance.BorderColor, button.Cursor));
            }
            button.BackColor = DisabledBack;
            button.ForeColor = DisabledFore;
            if (button.FlatStyle == FlatStyle.Flat)
            {
                button.FlatAppearance.BorderColor = DisabledBorder;
            }
            button.Cursor = Cursors.Default;
        }
        else if (originals.TryGetValue(button, out var look))
        {
            originals.Remove(button);
            button.BackColor = look.Back;
            button.ForeColor = look.Fore;
            button.FlatAppearance.BorderColor = look.Border;
            button.Cursor = look.Cursor;
        }
    }
}

using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace Clinic_Appoinment_And_Patient_Record_System;

/// <summary>
/// Collects the required fields a form is missing and shows them in one message box, e.g.
/// "Please complete the following required field(s):  • First name  • Phone", then focuses the first one.
/// Usage: <c>if (new RequiredFields().Check(box.Text.Length == 0, "First name", box).ShowIfMissing(this)) return;</c>
/// </summary>
public sealed class RequiredFields
{
    private readonly List<(string Label, Control? Control)> missing = new();

    /// <summary>Records <paramref name="label"/> as missing when <paramref name="isMissing"/> is true.</summary>
    public RequiredFields Check(bool isMissing, string label, Control? control = null)
    {
        if (isMissing)
        {
            missing.Add((label, control));
        }
        return this;
    }

    public bool AnyMissing => missing.Count > 0;

    /// <summary>
    /// Shows the list of missing fields and focuses the first one. Returns true when something was missing,
    /// so the caller can stop saving.
    /// </summary>
    public bool ShowIfMissing(IWin32Window? owner, string title = "Required information", MessageBoxIcon icon = MessageBoxIcon.Information)
    {
        if (missing.Count == 0)
        {
            return false;
        }

        string list = string.Join("\n", missing.Select(m => "  •  " + m.Label));
        string message = $"Please complete the following required field{(missing.Count == 1 ? "" : "s")}:\n\n{list}";
        if (owner is null)
        {
            MessageBox.Show(message, title, MessageBoxButtons.OK, icon);
        }
        else
        {
            MessageBox.Show(owner, message, title, MessageBoxButtons.OK, icon);
        }

        if (missing[0].Control is { } first)
        {
            // Bring the field's tab to the front first, otherwise it cannot take focus.
            for (Control? parent = first.Parent; parent is not null; parent = parent.Parent)
            {
                if (parent is TabPage page && page.Parent is TabControl tabs)
                {
                    tabs.SelectedTab = page;
                }
            }
            first.Focus();
        }
        return true;
    }
}

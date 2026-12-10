using System.Linq;
using System.Windows.Forms;

namespace Clinic_Appoinment_And_Patient_Record_System;

public static class UiLayout
{
    /// <summary>
    /// Sets the Tab order of every container to follow what the user sees: top to bottom, then left to right
    /// (controls whose tops are within <paramref name="rowTolerance"/> pixels count as one row).
    /// Run it after the first layout (e.g. in Load or Shown).
    /// </summary>
    public static void ApplyVisualTabOrder(Control root, int rowTolerance = 12)
    {
        var children = root.Controls.Cast<Control>().ToList();
        if (children.Count == 0)
        {
            return;
        }

        // TableLayoutPanels already order their cells logically; keep row/column order there.
        var ordered = root is TableLayoutPanel table
            ? children.OrderBy(c => table.GetRow(c)).ThenBy(c => table.GetColumn(c)).ToList()
            : children.OrderBy(c => c.Top / rowTolerance).ThenBy(c => c.Left).ToList();

        for (int i = 0; i < ordered.Count; i++)
        {
            ordered[i].TabIndex = i;
            ApplyVisualTabOrder(ordered[i], rowTolerance);
        }
    }

    /// <summary>Registers <see cref="ApplyVisualTabOrder"/> to run once the form has been laid out.</summary>
    public static void UseVisualTabOrder(Form form) =>
        form.Shown += (_, _) => ApplyVisualTabOrder(form);
}

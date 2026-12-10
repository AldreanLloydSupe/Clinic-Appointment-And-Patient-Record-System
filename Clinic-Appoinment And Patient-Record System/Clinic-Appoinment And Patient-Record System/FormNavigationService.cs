using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace Clinic_Appoinment_And_Patient_Record_System
{
    public sealed class FormNavigationService : IFormNavigation
    {
        private readonly Form owner;
        private readonly Form root;
        private static readonly Dictionary<string, Form> roots = new();
        private static readonly Dictionary<string, Form> activePages = new();

        public FormNavigationService(Form owner, Form? root = null)
        {
            this.owner = owner;
            this.root = root ?? ResolveRoot(owner);
            if (IsRootForm(owner))
            {
                roots[GetAreaKey(owner)] = owner;
            }
        }

        public void ShowPage<TForm>() where TForm : Form, new()
        {
            // Remember where the current page is so the next page opens in the same place and size
            // (pages of the same area share one window position instead of jumping around).
            var placement = CapturePlacement(owner);

            if (owner != root && !owner.IsDisposed)
            {
                activePages.Remove(GetAreaKey(owner));
                owner.Close();
            }

            var areaKey = GetAreaKey(root);
            if (activePages.TryGetValue(areaKey, out var previousPage) && !previousPage.IsDisposed && previousPage != owner)
            {
                activePages.Remove(areaKey);
                previousPage.Close();
            }

            root.Hide();
            var destination = new TForm();
            ApplyPlacement(destination, placement, sameArea: GetAreaKey(owner) == GetAreaKey(destination));
            activePages[areaKey] = destination;
            destination.FormClosed += (_, _) =>
            {
                if (activePages.TryGetValue(areaKey, out var activePage) && activePage == destination)
                {
                    activePages.Remove(areaKey);
                    if (!root.IsDisposed)
                    {
                        root.Show();
                        root.Activate();
                    }
                }
            };
            destination.Show();
            destination.Activate();
        }

        public void ReturnToRoot()
        {
            if (owner != root && !owner.IsDisposed && root != owner)
            {
                ApplyPlacement(root, CapturePlacement(owner), sameArea: true);
            }

            if (owner != root && !owner.IsDisposed)
            {
                activePages.Remove(GetAreaKey(owner));
                owner.Close();
            }

            root.Show();
            root.Activate();
        }

        private sealed record Placement(Rectangle Bounds, FormWindowState State, bool Visible);

        private static Placement CapturePlacement(Form form) =>
            new(form.WindowState == FormWindowState.Normal ? form.Bounds : form.RestoreBounds,
                form.WindowState,
                form.Visible && !form.IsDisposed);

        /// <summary>
        /// Opens <paramref name="form"/> where the previous page was. Pages of another area (e.g. login to a
        /// dashboard) keep their own size and are centred on the previous window instead.
        /// </summary>
        private static void ApplyPlacement(Form form, Placement placement, bool sameArea)
        {
            if (!placement.Visible || placement.State == FormWindowState.Minimized)
            {
                form.StartPosition = FormStartPosition.CenterScreen;
                return;
            }

            form.StartPosition = FormStartPosition.Manual;
            var screen = Screen.FromRectangle(placement.Bounds).WorkingArea;

            if (sameArea)
            {
                if (form.WindowState != FormWindowState.Normal)
                {
                    form.WindowState = FormWindowState.Normal;
                }

                var size = new Size(
                    Math.Max(placement.Bounds.Width, form.MinimumSize.Width),
                    Math.Max(placement.Bounds.Height, form.MinimumSize.Height));
                form.Bounds = Fit(new Rectangle(placement.Bounds.Location, size), screen);
                if (placement.State == FormWindowState.Maximized)
                {
                    form.WindowState = FormWindowState.Maximized;
                }
                return;
            }

            var centred = new Rectangle(
                placement.Bounds.Left + (placement.Bounds.Width - form.Width) / 2,
                placement.Bounds.Top + (placement.Bounds.Height - form.Height) / 2,
                form.Width,
                form.Height);
            form.Bounds = Fit(centred, screen);
        }

        /// <summary>Keeps a window inside the screen's working area (above the taskbar).</summary>
        private static Rectangle Fit(Rectangle bounds, Rectangle screen)
        {
            int width = Math.Min(bounds.Width, screen.Width);
            int height = Math.Min(bounds.Height, screen.Height);
            int left = Math.Clamp(bounds.Left, screen.Left, screen.Right - width);
            int top = Math.Clamp(bounds.Top, screen.Top, screen.Bottom - height);
            return new Rectangle(left, top, width, height);
        }

        private static Form ResolveRoot(Form form)
        {
            var key = GetAreaKey(form);
            return roots.TryGetValue(key, out var registeredRoot) && !registeredRoot.IsDisposed
                ? registeredRoot
                : form;
        }

        private static bool IsRootForm(Form form)
        {
            return form.Name.EndsWith("Dashboard", StringComparison.OrdinalIgnoreCase) || form is Form1;
        }

        private static string GetAreaKey(Form form)
        {
            return form.GetType().Namespace ?? string.Empty;
        }

    }
}

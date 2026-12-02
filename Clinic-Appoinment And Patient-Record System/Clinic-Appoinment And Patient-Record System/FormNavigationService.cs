using System.Windows.Forms;
using System.Collections.Generic;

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
            var destination = new TForm
            {
                StartPosition = FormStartPosition.CenterScreen
            };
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
            if (owner != root && !owner.IsDisposed)
            {
                activePages.Remove(GetAreaKey(owner));
                owner.Close();
            }

            root.Show();
            root.Activate();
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

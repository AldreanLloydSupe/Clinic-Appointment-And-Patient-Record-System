using System.Linq;
using System.Windows.Forms;

namespace Clinic_Appoinment_And_Patient_Record_System
{
    /// <summary>Shared "Log out" behaviour for the role areas (Admin, Patient, ...).</summary>
    public static class LogoutHelper
    {
        /// <summary>
        /// Asks for confirmation, then signs out and closes the current page and the area's
        /// dashboard (<typeparamref name="TDashboard"/>) so the login screen is shown again.
        /// </summary>
        public static void ConfirmLogOut<TDashboard>(Form current) where TDashboard : Form
        {
            var answer = MessageBox.Show(
                current,
                "Are you sure you want to log out?",
                "Confirm log out",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question,
                MessageBoxDefaultButton.Button2);

            if (answer != DialogResult.Yes)
            {
                return;
            }

            UserSession.SignOut();

            // Close the dashboard first: once it is disposed, closing a sub-page will not
            // bring it back, and closing the dashboard re-shows the login form.
            var dashboards = Application.OpenForms.OfType<TDashboard>().ToList();
            foreach (var dashboard in dashboards)
            {
                if (dashboard != current && !dashboard.IsDisposed)
                {
                    dashboard.Close();
                }
            }

            if (!current.IsDisposed)
            {
                current.Close();
            }
        }
    }
}

using System.Windows.Forms;

namespace Clinic_Appoinment_And_Patient_Record_System.Admin
{
    /// <summary>Small UI helpers shared by the Admin screens.</summary>
    public static class AdminUi
    {
        /// <summary>Confirms, signs out and returns to the login screen.</summary>
        public static void LogOut(Form current) => LogoutHelper.ConfirmLogOut<adminDashboard>(current);

        /// <summary>
        /// Common setup for every admin page: signed-in name/role in the sidebar, the current date,
        /// and a Tab order that follows the screen layout.
        /// </summary>
        public static void InitializePage(Form page, Label nameLabel, Label roleLabel, Label dateLabel)
        {
            var user = UserSession.Current;
            nameLabel.Text = user is { Role: "Administrator" } ? user.DisplayName : "Administrator";
            nameLabel.AutoEllipsis = true;
            roleLabel.Text = "Administrator";
            dateLabel.Text = System.DateTime.Now.ToString("dddd, MMMM d, yyyy\r\nh:mm tt");
            UiLayout.UseVisualTabOrder(page);
        }
    }
}

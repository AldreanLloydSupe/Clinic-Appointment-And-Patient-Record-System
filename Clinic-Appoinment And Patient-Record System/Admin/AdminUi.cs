using System.Windows.Forms;

namespace Clinic_Appoinment_And_Patient_Record_System.Admin
{
    /// <summary>Small UI helpers shared by the Admin screens.</summary>
    public static class AdminUi
    {
        /// <summary>Confirms, signs out and returns to the login screen.</summary>
        public static void LogOut(Form current) => LogoutHelper.ConfirmLogOut<adminDashboard>(current);
    }
}

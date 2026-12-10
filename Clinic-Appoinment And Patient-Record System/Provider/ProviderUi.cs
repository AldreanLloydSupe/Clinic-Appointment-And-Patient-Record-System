using System;
using System.Windows.Forms;

namespace Clinic_Appoinment_And_Patient_Record_System.Provider
{
    /// <summary>Small UI helpers shared by the Provider screens.</summary>
    public static class ProviderUi
    {
        /// <summary>Confirms, signs out and returns to the login screen.</summary>
        public static void LogOut(Form current) => LogoutHelper.ConfirmLogOut<providerDashboard>(current);

        /// <summary>"Dr. Name - Provider" for the header, from the signed-in user.</summary>
        public static string HeaderText() =>
            UserSession.Current is { Role: "Provider" } user ? $"{user.DisplayName}  |  Provider" : "Provider";

        /// <summary>The signed-in provider's id, or null (after showing a message) when it is missing.</summary>
        public static int? RequireProviderId(IWin32Window owner)
        {
            if (ProviderData.CurrentProviderId is int id)
            {
                return id;
            }

            MessageBox.Show(owner, "Your provider profile could not be found. Sign in again with a provider account.", "Provider required", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return null;
        }

        public static void ShowDbError(IWin32Window owner, string message, Exception ex) =>
            MessageBox.Show(owner, $"{message}\n\n{ex.Message}", "Database unavailable", MessageBoxButtons.OK, MessageBoxIcon.Warning);
    }
}

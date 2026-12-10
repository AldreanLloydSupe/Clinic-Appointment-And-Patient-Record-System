using System.Windows.Forms;

namespace Clinic_Appoinment_And_Patient_Record_System.Patients
{
    /// <summary>Small UI helpers shared by the Patient screens.</summary>
    public static class PatientUi
    {
        /// <summary>Confirms, signs out and returns to the login screen.</summary>
        public static void LogOut(Form current) => LogoutHelper.ConfirmLogOut<patientDashboard>(current);
    }
}

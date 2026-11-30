namespace Clinic_Appoinment_And_Patient_Record_System
{
    public sealed class AdminAuthenticator : IAdminAuthenticator
    {
        private const string AdminUsername = "admin";
        private const string AdminPassword = "password";

        public bool Authenticate(string username, string password)
        {
            return string.Equals(username, AdminUsername, StringComparison.Ordinal)
                && string.Equals(password, AdminPassword, StringComparison.Ordinal);
        }
    }
}

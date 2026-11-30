namespace Clinic_Appoinment_And_Patient_Record_System
{
    public interface IAdminAuthenticator
    {
        bool Authenticate(string username, string password);
    }
}

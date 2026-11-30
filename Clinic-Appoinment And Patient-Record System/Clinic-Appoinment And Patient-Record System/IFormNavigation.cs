using System.Windows.Forms;

namespace Clinic_Appoinment_And_Patient_Record_System
{
    public interface IFormNavigation
    {
        void OpenModal<TForm>() where TForm : Form, new();
    }
}

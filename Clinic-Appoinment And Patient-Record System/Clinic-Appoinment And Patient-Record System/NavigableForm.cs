using System.Windows.Forms;

namespace Clinic_Appoinment_And_Patient_Record_System
{
    public class NavigableForm : Form
    {
        protected IFormNavigation Navigation { get; }

        public NavigableForm()
        {
            Navigation = new FormNavigationService(this);
        }
    }
}

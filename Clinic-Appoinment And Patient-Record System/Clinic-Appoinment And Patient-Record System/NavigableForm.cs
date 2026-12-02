using System.Windows.Forms;

namespace Clinic_Appoinment_And_Patient_Record_System
{
    public class NavigableForm : Form
    {
        protected IFormNavigation Navigation { get; }
        protected Form NavigationRoot { get; }

        public NavigableForm(Form? navigationRoot = null)
        {
            NavigationRoot = navigationRoot ?? this;
            Navigation = new FormNavigationService(this, NavigationRoot);
        }
    }
}

using System.Windows.Forms;

namespace Clinic_Appoinment_And_Patient_Record_System
{
    public class NavigableForm : Form
    {
        protected IFormNavigation Navigation { get; }
        protected Form NavigationRoot { get; }

        public NavigableForm() : this(null)
        {
        }

        public NavigableForm(Form? navigationRoot)
        {
            NavigationRoot = navigationRoot ?? this;
            Navigation = new FormNavigationService(this, NavigationRoot);
        }
    }
}

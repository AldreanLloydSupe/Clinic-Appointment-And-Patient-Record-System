using System.Windows.Forms;

namespace Clinic_Appoinment_And_Patient_Record_System
{
    public sealed class FormNavigationService : IFormNavigation
    {
        private readonly Form owner;

        public FormNavigationService(Form owner)
        {
            this.owner = owner;
        }

        public void OpenModal<TForm>() where TForm : Form, new()
        {
            owner.Hide();

            using TForm destination = new();
            destination.ShowDialog(owner);

            owner.Show();
        }
    }
}

using Clinic_Appoinment_And_Patient_Record_System.Admin;

namespace Clinic_Appoinment_And_Patient_Record_System
{
    public partial class Form1 : NavigableForm
    {
        private readonly IAdminAuthenticator adminAuthenticator = new AdminAuthenticator();

        public Form1()
        {
            InitializeComponent();
            loginButton.Click += LoginButton_Click;
            registerButton.Click += RegisterButton_Click;
        }

        private void LoginButton_Click(object? sender, EventArgs e)
        {
            if (adminAuthenticator.Authenticate(usernameTextBox.Text, passwordTextBox.Text))
            {
                Navigation.OpenModal<adminDashboard>();
                return;
            }

            passwordTextBox.Clear();
            MessageBox.Show(
                "Invalid admin username or password.",
                "Login failed",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }

        private void RegisterButton_Click(object? sender, EventArgs e)
        {
            Navigation.OpenModal<Signup>();
        }

        private void loginButton_Click_1(object sender, EventArgs e)
        {

        }
    }
}

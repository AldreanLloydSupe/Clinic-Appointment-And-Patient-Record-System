using Clinic_Appoinment_And_Patient_Record_System.Admin;
using Clinic_Appoinment_And_Patient_Record_System.Patients;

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

            try
            {
                var patient = ClinicServices.Patients.AuthenticateAsync(usernameTextBox.Text, passwordTextBox.Text).GetAwaiter().GetResult();
                if (patient != null)
                {
                    PatientSession.Current = patient;
                    Navigation.OpenModal<patientDashboard>();
                    return;
                }
            }
            catch (Exception ex)
            {
                passwordTextBox.Clear();
                MessageBox.Show($"Login could not connect to the database.\n\n{ex.Message}", "Database unavailable", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            passwordTextBox.Clear();
            MessageBox.Show(
                "Invalid username or password.",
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

        private void registerButton_Click_1(object sender, EventArgs e)
        {

        }
    }
}

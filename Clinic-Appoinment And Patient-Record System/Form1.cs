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
            showPasswordCheckBox.CheckedChanged += (_, _) =>
                passwordTextBox.UseSystemPasswordChar = !showPasswordCheckBox.Checked;
        }

        private async void LoginButton_Click(object? sender, EventArgs e)
        {
            loginButton.Enabled = false;
            registerButton.Enabled = false;
            Cursor = Cursors.WaitCursor;

            try
            {
            if (adminAuthenticator.Authenticate(usernameTextBox.Text, passwordTextBox.Text))
            {
                UserSession.Current = new AuthenticatedUser("admin", "Administrator", "Administrator");
                Navigation.ShowPage<adminDashboard>();
                return;
            }

            try
            {
                var patient = await ClinicServices.Patients.AuthenticateAsync(usernameTextBox.Text, passwordTextBox.Text);
                if (patient != null)
                {
                    PatientSession.Current = patient;
                    UserSession.Current = new AuthenticatedUser(patient.PatientCode, patient.FullName, "Patient");
                    Navigation.ShowPage<patientDashboard>();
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
            catch (Exception ex)
            {
                passwordTextBox.Clear();
                MessageBox.Show($"Login could not connect to the database.\n\n{ex.Message}", "Database unavailable", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            finally
            {
                loginButton.Enabled = true;
                registerButton.Enabled = true;
                Cursor = Cursors.Default;
            }
        }

        private void RegisterButton_Click(object? sender, EventArgs e)
        {
            Navigation.ShowPage<Signup>();
        }

        private void loginButton_Click_1(object sender, EventArgs e)
        {

        }

        private void registerButton_Click_1(object sender, EventArgs e)
        {

        }
    }
}

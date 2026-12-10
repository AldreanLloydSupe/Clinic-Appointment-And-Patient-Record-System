using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Clinic_Appoinment_And_Patient_Record_System.Provider
{
    public partial class providerVisitnote : Form
    {
        private readonly IFormNavigation navigation;

        public providerVisitnote()
        {
            InitializeComponent();
            CloseConfirmation.AttachExit(this);
            logoutButton.Click += (_, _) => LogoutHelper.ConfirmLogOut<providerDashboard>(this);
            navigation = new FormNavigationService(this);
            roleLabel.Text = UserSession.RoleDisplay("Provider", "Dr. Provider 1");
            queueButton.Click += (_, _) => navigation.ReturnToRoot();
            scheduleButton.Click += (_, _) =>
            {
                navigation.ShowPage<providerSchedule>();
            };
            noteButton.Click += (_, _) => Activate();
        }
    }
}

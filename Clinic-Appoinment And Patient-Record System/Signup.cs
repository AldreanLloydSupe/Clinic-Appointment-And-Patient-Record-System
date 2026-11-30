using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Clinic_Appoinment_And_Patient_Record_System
{
    public partial class Signup : NavigableForm
    {
        public Signup()
        {
            InitializeComponent();
            backToLoginButton.Click += BackToLoginButton_Click;
        }

        private void BackToLoginButton_Click(object? sender, EventArgs e)
        {
            Close();
        }

        private void registerButton_Click(object sender, EventArgs e)
        {

        }
    }
}

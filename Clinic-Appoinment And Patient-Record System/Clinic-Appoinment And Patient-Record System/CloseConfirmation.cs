using System;
using System.Windows.Forms;

namespace Clinic_Appoinment_And_Patient_Record_System
{
    /// <summary>
    /// Intercepts the window's X button / Alt+F4 (WM_SYSCOMMAND SC_CLOSE) and runs a handler instead.
    /// Programmatic Close() calls (page navigation, Log out) are not affected.
    /// </summary>
    public static class CloseConfirmation
    {
        private const int WM_SYSCOMMAND = 0x0112;
        private const int SC_CLOSE = 0xF060;

        public static void Attach(Form form, Action onCloseRequested)
        {
            var interceptor = new Interceptor(form, onCloseRequested);
            if (form.IsHandleCreated)
            {
                interceptor.AssignHandle(form.Handle);
            }

            form.HandleCreated += (_, _) => interceptor.AssignHandle(form.Handle);
            form.HandleDestroyed += (_, _) => interceptor.ReleaseHandle();
        }

        /// <summary>
        /// X on any window: confirm, sign out and exit the whole application.
        /// Every page calls this right after InitializeComponent, so it also gives the page's buttons the grey
        /// disabled look (<see cref="ButtonStyles.GreyWhenDisabled"/>), including buttons added later in code.
        /// </summary>
        public static void AttachExit(Form form)
        {
            Attach(form, () => ConfirmExit(form));
            ButtonStyles.GreyWhenDisabled(form);
        }

        public static void ConfirmExit(Form owner)
        {
            var answer = MessageBox.Show(
                owner,
                "Are you sure you want to exit the application?",
                "Confirm exit",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question,
                MessageBoxDefaultButton.Button2);

            if (answer == DialogResult.Yes)
            {
                UserSession.SignOut();
                Application.Exit();
            }
        }

        private sealed class Interceptor : NativeWindow
        {
            private readonly Form form;
            private readonly Action onCloseRequested;

            public Interceptor(Form form, Action onCloseRequested)
            {
                this.form = form;
                this.onCloseRequested = onCloseRequested;
            }

            protected override void WndProc(ref Message m)
            {
                if (m.Msg == WM_SYSCOMMAND && (m.WParam.ToInt64() & 0xFFF0) == SC_CLOSE)
                {
                    // Run after this message returns so the handler may safely close the form.
                    form.BeginInvoke(onCloseRequested);
                    return;
                }

                base.WndProc(ref m);
            }
        }
    }
}

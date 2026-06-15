using System;
using System.Windows.Forms;

namespace RentalManagement.WindowsApp
{
    static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // Show login gate first
            using (var loginForm = new LoginForm())
            {
                var result = loginForm.ShowDialog();
                if (result != DialogResult.OK || loginForm.LoggedInAdmin == null)
                    return;   // User closed without logging in

                // Pass the logged-in admin to the main form
                var mainForm = new MainForm();
                mainForm.Text = $"Rental Management System  —  {loginForm.LoggedInAdmin.FullName}";
                Application.Run(mainForm);
            }
        }
    }
}

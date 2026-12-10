using TourDestination_VisitorFeed_App.Forms;

namespace TourDestination_VisitorFeed_App
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            while (true)
            {
                using var loginForm = new LoginForm();
                if (loginForm.ShowDialog() != DialogResult.OK || loginForm.AuthenticatedUser is null)
                    break;

                using var mainForm = new MainForm(loginForm.AuthenticatedUser);
                Application.Run(mainForm);

                if (!mainForm.SignOutRequested)
                    break;
            }
        }
    }
}

using ClinicManagementSystem.Database;
using ClinicManagementSystem.Forms;
using ClinicManagementSystem.Models;

namespace ClinicManagementSystem
{
    internal static class Program
    {
        public static AppUser? CurrentUser { get; set; }

        [STAThread]
        static void Main()
        {
            // Add at top of Main()
            QuestPDF.Settings.License = QuestPDF.Infrastructure.LicenseType.Community;
            ApplicationConfiguration.Initialize();

            // ── Step 1: Load local config (appsettings.json) ──
            LocalConfig.Load();

            // ── Step 2: First time setup if not configured ──
            if (!LocalConfig.IsConfigured)
            {
                var setup = new FirstTimeSetupForm();
                if (setup.ShowDialog() != DialogResult.OK)
                {
                    Application.Exit();
                    return;
                }
                LocalConfig.Load();
            }

            // ── Step 3: Test connection — if fails show options ──
            if (!LocalConfig.TestConnection(LocalConfig.ConnectionString))
            {
                var result = MessageBox.Show(
                    "❌  Cannot connect to database server!\n\n" +
                    "The server may be offline or IP has changed.\n\n" +
                    "Would you like to update the connection settings?",
                    "Connection Failed",
                    MessageBoxButtons.YesNoCancel,
                    MessageBoxIcon.Error);

                if (result == DialogResult.Yes)
                {
                    // Reset config so setup wizard shows again
                    LocalConfig.Save("", false, false);
                    var setup = new FirstTimeSetupForm();
                    if (setup.ShowDialog() != DialogResult.OK)
                    {
                        Application.Exit();
                        return;
                    }
                    LocalConfig.Load();
                }
                else if (result == DialogResult.Cancel
                      || result == DialogResult.No)
                {
                    Application.Exit();
                    return;
                }
            }

            // ── Step 4: Reload AppSettings from DB ──
            AppSettings.Reload();

            // ── Step 5: Show Login (your existing code) ──
            var login = new LoginForm();
            if (login.ShowDialog() == DialogResult.OK)
            {
                CurrentUser = login.LoggedInUser;

                // Log login
                new DAL.ActivityLogDAL().Log("LOGIN", "System",
                    $"User {CurrentUser!.Username} logged in");

                Application.Run(new Form1());

                // Log logout safely
                try
                {
                    string username = CurrentUser?.Username ?? "Unknown";
                    new DAL.ActivityLogDAL().Log("LOGOUT", "System",
                        $"User {username} logged out");
                }
                catch { }
            }
        }
    }
}
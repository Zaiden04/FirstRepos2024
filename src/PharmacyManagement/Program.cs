using PharmacyManagement.Data;
using PharmacyManagement.Forms;
using PharmacyManagement.Helpers;
using PharmacyManagement.Security;

namespace PharmacyManagement
{
    internal static class Program
    {
        /// <summary>
        /// Start of the application:
        /// 1. install the "safety net" for unexpected errors,
        /// 2. check that the database can be reached,
        /// 3. show the login form, then the dashboard. Logging out returns to the login form.
        /// </summary>
        [STAThread]
        private static void Main()
        {
            Application.SetHighDpiMode(HighDpiMode.SystemAware);
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // Errors that no form caught end up here instead of closing the program.
            Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
            AppDomain.CurrentDomain.UnhandledException += CurrentDomain_UnhandledException;

            try
            {
                if (!CheckDatabase())
                {
                    return;
                }

                while (true)
                {
                    // WinForms forgets this handler when Application.Run ends (after a
                    // logout), so it is installed again before every login.
                    Application.ThreadException += Application_ThreadException;

                    // Login. Closing the login form or clicking Exit ends the program.
                    using (LoginForm loginForm = new LoginForm())
                    {
                        if (loginForm.ShowDialog() != DialogResult.OK)
                        {
                            break;
                        }
                    }

                    // Dashboard. It closes when the user logs out or exits.
                    bool loggedOut;
                    using (MainDashboardForm dashboard = new MainDashboardForm())
                    {
                        Application.Run(dashboard);
                        loggedOut = dashboard.LoggedOut;
                    }

                    Session.Logout();
                    if (!loggedOut)
                    {
                        break;      // the window was closed: exit instead of showing the login again
                    }
                }
            }
            catch (Exception ex)
            {
                UiHelper.HandleException(ex, "starting the application");
            }
        }

        // Tries to connect; lets the user retry after fixing the problem.
        private static bool CheckDatabase()
        {
            while (true)
            {
                string error;
                try
                {
                    if (Db.TestConnection(out error))
                    {
                        return true;
                    }
                }
                catch (Exception ex)
                {
                    error = ex.Message;     // e.g. appsettings.json is missing or damaged
                }

                DialogResult answer = MessageBox.Show(
                    "Could not connect to the PharmacyDB database.\n\n"
                    + "1. Make sure SQL Server is running.\n"
                    + "2. Make sure the database was created with the scripts in the \"database\" folder.\n"
                    + "3. Check the connection string in this file:\n   " + Db.SettingsFilePath + "\n\n"
                    + "Details: " + error + "\n\n"
                    + "Try again?",
                    "Pharmacy Management System - database connection",
                    MessageBoxButtons.RetryCancel, MessageBoxIcon.Error);

                if (answer != DialogResult.Retry)
                {
                    return false;
                }

                Db.ConnectionString = null;     // read appsettings.json again on the next try
            }
        }

        private static void Application_ThreadException(object sender, ThreadExceptionEventArgs e)
        {
            UiHelper.HandleException(e.Exception, "processing your request");
        }

        private static void CurrentDomain_UnhandledException(object sender, UnhandledExceptionEventArgs e)
        {
            Exception ex = e.ExceptionObject as Exception;
            UiHelper.ShowError("An unexpected error occurred.\n\nDetails: "
                + (ex != null ? ex.Message : "unknown error"));
        }
    }
}

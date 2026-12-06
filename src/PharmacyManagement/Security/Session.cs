using PharmacyManagement.Models;

namespace PharmacyManagement.Security
{
    /// <summary>
    /// Remembers who is logged in while the application is running.
    /// The forms ask this class what the current user is allowed to do.
    /// </summary>
    public static class Session
    {
        /// <summary>The logged-in user, or null when nobody is logged in.</summary>
        public static User CurrentUser { get; private set; }

        public static bool IsLoggedIn
        {
            get { return CurrentUser != null; }
        }

        public static bool IsAdmin
        {
            get { return CurrentUser != null && CurrentUser.IsAdmin; }
        }

        public static void Login(User user)
        {
            if (user == null)
            {
                throw new ArgumentNullException(nameof(user));
            }
            CurrentUser = user;
        }

        public static void Logout()
        {
            CurrentUser = null;
        }

        /// <summary>
        /// Call this at the start of every admin-only operation.
        /// Hiding a button is not enough protection: this check makes sure the
        /// operation cannot run for a normal user even if the button is reached.
        /// </summary>
        public static void RequireAdmin()
        {
            if (!IsAdmin)
            {
                throw new UnauthorizedAccessException("Only an administrator can perform this action.");
            }
        }
    }
}

namespace PharmacyManagement.Models
{
    /// <summary>One row of the Users table (a login account).</summary>
    public class User
    {
        // The two values allowed in the Role column.
        public const string RoleAdmin = "Admin";
        public const string RoleUser = "User";

        public int UserID { get; set; }
        public string Username { get; set; }
        public string PasswordHash { get; set; }    // PBKDF2 hash, never the plain password
        public string Role { get; set; } = RoleUser;
        public int? EmployeeID { get; set; }        // null = not linked to an employee
        public bool IsActive { get; set; } = true;
        public int FailedLoginCount { get; set; }
        public DateTime? LockedUntil { get; set; }
        public DateTime? LastLoginAt { get; set; }
        public DateTime CreatedAt { get; set; }

        /// <summary>Name of the linked employee (filled by the JOIN in UserRepository), or null.</summary>
        public string EmployeeName { get; set; }

        public bool IsAdmin
        {
            get { return Role == RoleAdmin; }
        }
    }
}

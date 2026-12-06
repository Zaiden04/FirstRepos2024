using System.Data;
using Microsoft.Data.SqlClient;
using PharmacyManagement.Models;
using PharmacyManagement.Security;

namespace PharmacyManagement.Data
{
    /// <summary>
    /// All SQL for the Users table (login accounts), plus the rules that
    /// protect the accounts: unique usernames, the last administrator cannot
    /// be removed, and nobody can delete the account they are logged in with.
    /// </summary>
    public static class UserRepository
    {
        // Columns shown in the grid. LEFT JOIN: an account without an employee is still listed.
        private const string GridSelect = @"
            SELECT u.UserID,
                   u.Username,
                   u.Role,
                   e.FirstName + ' ' + e.LastName AS Employee,
                   u.IsActive    AS Active,
                   u.LastLoginAt AS [Last Login],
                   CASE WHEN u.LockedUntil > SYSDATETIME() THEN u.LockedUntil END AS [Locked Until]
            FROM dbo.Users u
            LEFT JOIN dbo.Employees e ON e.EmployeeID = u.EmployeeID";

        // Columns needed to build a User object.
        private const string ModelSelect = @"
            SELECT u.UserID, u.Username, u.PasswordHash, u.Role, u.EmployeeID, u.IsActive,
                   u.FailedLoginCount, u.LockedUntil, u.LastLoginAt, u.CreatedAt,
                   e.FirstName + ' ' + e.LastName AS EmployeeName,
                   e.IsActive AS EmployeeIsActive
            FROM dbo.Users u
            LEFT JOIN dbo.Employees e ON e.EmployeeID = u.EmployeeID";

        // ------------------------------------------------------------------
        // Reading
        // ------------------------------------------------------------------

        /// <summary>All accounts with the name of the linked employee, for the grid.</summary>
        public static DataTable GetAll()
        {
            return Db.Query(GridSelect + " ORDER BY u.Username");
        }

        /// <summary>
        /// Accounts filtered for the grid.
        /// text       : part of the username or employee name ("" = no text filter)
        /// role       : "Admin" or "User" ("" or null = both)
        /// activeOnly : true = hide deactivated accounts
        /// </summary>
        public static DataTable Search(string text, string role, bool activeOnly)
        {
            string sql = GridSelect + @"
            WHERE (@Text = '' OR u.Username LIKE @Pattern
                              OR e.FirstName + ' ' + e.LastName LIKE @Pattern)
              AND (@Role = '' OR u.Role = @Role)
              AND (@ActiveOnly = 0 OR u.IsActive = 1)
            ORDER BY u.Username";

            return Db.Query(sql,
                Db.P("@Text", (text ?? "").Trim()),
                Db.P("@Pattern", Db.LikePattern(text)),
                Db.P("@Role", (role ?? "").Trim()),
                Db.P("@ActiveOnly", activeOnly));
        }

        /// <summary>One account by id, or null when it does not exist.</summary>
        public static User GetById(int userId)
        {
            return ReadOne(ModelSelect + " WHERE u.UserID = @UserID", Db.P("@UserID", userId));
        }

        /// <summary>One account by username (upper/lower case does not matter), or null.</summary>
        public static User GetByUsername(string username)
        {
            return ReadOne(ModelSelect + " WHERE LOWER(u.Username) = LOWER(@Username)",
                Db.P("@Username", (username ?? "").Trim()));
        }

        // Runs the query with a SqlDataReader and converts the first row to a User.
        private static User ReadOne(string sql, SqlParameter parameter)
        {
            using (SqlConnection connection = Db.Open())
            using (SqlCommand command = new SqlCommand(sql, connection))
            {
                command.Parameters.Add(parameter);
                using (SqlDataReader reader = command.ExecuteReader())
                {
                    if (!reader.Read())
                    {
                        return null;
                    }

                    User user = new User();
                    user.UserID = reader.GetInt32(reader.GetOrdinal("UserID"));
                    user.Username = reader.GetString(reader.GetOrdinal("Username"));
                    user.PasswordHash = reader.GetString(reader.GetOrdinal("PasswordHash"));
                    user.Role = reader.GetString(reader.GetOrdinal("Role"));
                    user.EmployeeID = reader["EmployeeID"] as int?;         // null when the column is NULL
                    user.IsActive = reader.GetBoolean(reader.GetOrdinal("IsActive"));
                    user.FailedLoginCount = reader.GetInt32(reader.GetOrdinal("FailedLoginCount"));
                    user.LockedUntil = reader["LockedUntil"] as DateTime?;
                    user.LastLoginAt = reader["LastLoginAt"] as DateTime?;
                    user.CreatedAt = reader.GetDateTime(reader.GetOrdinal("CreatedAt"));
                    user.EmployeeName = reader["EmployeeName"] as string;
                    // NULL (no linked employee) counts as "active".
                    user.EmployeeIsActive = (reader["EmployeeIsActive"] as bool?) ?? true;
                    return user;
                }
            }
        }

        /// <summary>True when another account already uses this username (case-insensitive).</summary>
        public static bool UsernameExists(string username, int excludeUserId)
        {
            object count = Db.Scalar(
                "SELECT COUNT(*) FROM dbo.Users WHERE LOWER(Username) = LOWER(@Username) AND UserID <> @UserID",
                Db.P("@Username", (username ?? "").Trim()),
                Db.P("@UserID", excludeUserId));
            return Convert.ToInt32(count) > 0;
        }

        // Counts the administrators that can really log in: the account is active
        // and the linked employee (if there is one) is active too.
        private const string CountActiveAdminsSql = @"
            SELECT COUNT(*)
            FROM dbo.Users u {0}
            LEFT JOIN dbo.Employees e ON e.EmployeeID = u.EmployeeID
            WHERE u.Role = 'Admin'
              AND u.IsActive = 1
              AND (e.EmployeeID IS NULL OR e.IsActive = 1)";

        /// <summary>
        /// Number of administrators that can log in: the account is active, has
        /// the Admin role and is not linked to an inactive employee.
        /// </summary>
        public static int CountActiveAdmins()
        {
            return Convert.ToInt32(Db.Scalar(string.Format(CountActiveAdminsSql, "")));
        }

        /// <summary>
        /// The same count, but inside a transaction and with a lock on the Users
        /// table (TABLOCKX) that is kept until the transaction ends. While one
        /// administrator is changing accounts, a second one has to wait here, so
        /// two administrators can never remove each other at the same moment.
        /// Used by Update and Delete below and by EmployeeRepository.Update.
        /// </summary>
        public static int CountActiveAdminsLocked(SqlConnection connection, SqlTransaction transaction)
        {
            string sql = string.Format(CountActiveAdminsSql, "WITH (TABLOCKX)");
            using (SqlCommand command = new SqlCommand(sql, connection, transaction))
            {
                return Convert.ToInt32(command.ExecuteScalar());
            }
        }

        /// <summary>
        /// Active employees that do not have a login account yet, for the
        /// "Linked employee" ComboBox. Columns: EmployeeID, FullName.
        /// The employee already linked to includeUserId (the account being
        /// edited) is included too; pass 0 when adding a new account.
        /// </summary>
        public static DataTable GetEmployeesWithoutAccount(int includeUserId)
        {
            return Db.Query(@"
                SELECT e.EmployeeID, e.FirstName + ' ' + e.LastName AS FullName
                FROM dbo.Employees e
                LEFT JOIN dbo.Users u ON u.EmployeeID = e.EmployeeID
                WHERE (u.UserID IS NULL AND e.IsActive = 1) OR u.UserID = @UserID
                ORDER BY e.FirstName, e.LastName",
                Db.P("@UserID", includeUserId));
        }

        // ------------------------------------------------------------------
        // Writing
        // ------------------------------------------------------------------

        /// <summary>
        /// Adds an account and returns the new UserID. user.PasswordHash must
        /// already contain a hash made by PasswordHasher (see AuthService.CreateUser,
        /// which also checks the password policy).
        /// </summary>
        public static int Insert(User user)
        {
            CheckRole(user.Role);
            if (string.IsNullOrWhiteSpace(user.Username))
            {
                throw new BusinessRuleException("The username is required.");
            }
            if (string.IsNullOrWhiteSpace(user.PasswordHash))
            {
                throw new BusinessRuleException("A password is required for a new account.");
            }
            if (UsernameExists(user.Username, 0))
            {
                throw new BusinessRuleException("The username \"" + user.Username.Trim() + "\" is already taken.");
            }

            const string sql = @"
                INSERT INTO dbo.Users (Username, PasswordHash, Role, EmployeeID, IsActive)
                VALUES (@Username, @PasswordHash, @Role, @EmployeeID, @IsActive);
                SELECT CAST(SCOPE_IDENTITY() AS INT);";

            object newId = Db.Scalar(sql,
                Db.P("@Username", user.Username.Trim()),
                Db.P("@PasswordHash", user.PasswordHash),
                Db.P("@Role", user.Role),
                Db.P("@EmployeeID", user.EmployeeID),
                Db.P("@IsActive", user.IsActive));

            return Convert.ToInt32(newId);
        }

        /// <summary>
        /// Saves username, role, linked employee and active flag.
        /// The password is NOT changed here (see SetPassword).
        /// Returns the number of rows changed (0 or 1).
        /// </summary>
        public static int Update(User user)
        {
            CheckRole(user.Role);
            if (string.IsNullOrWhiteSpace(user.Username))
            {
                throw new BusinessRuleException("The username is required.");
            }
            if (UsernameExists(user.Username, user.UserID))
            {
                throw new BusinessRuleException("The username \"" + user.Username.Trim() + "\" is already taken.");
            }

            const string sql = @"
                UPDATE dbo.Users
                SET Username   = @Username,
                    Role       = @Role,
                    EmployeeID = @EmployeeID,
                    IsActive   = @IsActive
                WHERE UserID = @UserID";

            // Rule: the system must always keep at least one administrator who
            // can log in. The check and the UPDATE run in ONE transaction: count
            // the administrators (this also locks the table), make the change,
            // count again, and undo the change when nobody is left.
            using (SqlConnection connection = Db.Open())
            using (SqlTransaction transaction = connection.BeginTransaction())
            {
                int adminsBefore = CountActiveAdminsLocked(connection, transaction);

                int rows;
                using (SqlCommand command = new SqlCommand(sql, connection, transaction))
                {
                    command.Parameters.Add(Db.P("@Username", user.Username.Trim()));
                    command.Parameters.Add(Db.P("@Role", user.Role));
                    command.Parameters.Add(Db.P("@EmployeeID", user.EmployeeID));
                    command.Parameters.Add(Db.P("@IsActive", user.IsActive));
                    command.Parameters.Add(Db.P("@UserID", user.UserID));
                    rows = command.ExecuteNonQuery();
                }

                if (adminsBefore > 0 && CountActiveAdminsLocked(connection, transaction) == 0)
                {
                    transaction.Rollback();
                    throw new BusinessRuleException(
                        "This is the last active administrator. It cannot be deactivated or changed to the User role.");
                }

                transaction.Commit();
                return rows;
            }
        }

        /// <summary>Stores a new password hash (made by PasswordHasher) for an account.</summary>
        public static int SetPassword(int userId, string passwordHash)
        {
            if (string.IsNullOrWhiteSpace(passwordHash))
            {
                throw new BusinessRuleException("The password hash is empty.");
            }

            return Db.Execute("UPDATE dbo.Users SET PasswordHash = @PasswordHash WHERE UserID = @UserID",
                Db.P("@PasswordHash", passwordHash),
                Db.P("@UserID", userId));
        }

        /// <summary>
        /// Deletes an account. Not allowed for the account that is logged in
        /// right now and not allowed for the last active administrator.
        /// </summary>
        public static int Delete(int userId)
        {
            if (Session.IsLoggedIn && Session.CurrentUser.UserID == userId)
            {
                throw new BusinessRuleException("You cannot delete the account you are logged in with.");
            }

            // The same transaction pattern as in Update: delete, count the
            // administrators again, and undo the delete when nobody is left.
            using (SqlConnection connection = Db.Open())
            using (SqlTransaction transaction = connection.BeginTransaction())
            {
                int adminsBefore = CountActiveAdminsLocked(connection, transaction);

                int rows;
                using (SqlCommand command = new SqlCommand(
                    "DELETE FROM dbo.Users WHERE UserID = @UserID", connection, transaction))
                {
                    command.Parameters.Add(Db.P("@UserID", userId));
                    rows = command.ExecuteNonQuery();
                }

                if (adminsBefore > 0 && CountActiveAdminsLocked(connection, transaction) == 0)
                {
                    transaction.Rollback();
                    throw new BusinessRuleException("This is the last active administrator. It cannot be deleted.");
                }

                transaction.Commit();
                return rows;
            }
        }

        // ------------------------------------------------------------------
        // Login bookkeeping (used by AuthService)
        // ------------------------------------------------------------------

        /// <summary>
        /// Counts one more failed login. When the count reaches maxAttempts the
        /// account is locked for lockMinutes. The server clock (SYSDATETIME) is
        /// used so that every computer agrees on the time.
        /// </summary>
        public static void RegisterFailedLogin(int userId, int maxAttempts, int lockMinutes)
        {
            const string sql = @"
                UPDATE dbo.Users
                SET FailedLoginCount = FailedLoginCount + 1,
                    LockedUntil = CASE WHEN FailedLoginCount + 1 >= @MaxAttempts
                                       THEN DATEADD(MINUTE, @LockMinutes, SYSDATETIME())
                                       ELSE LockedUntil END
                WHERE UserID = @UserID";

            Db.Execute(sql,
                Db.P("@MaxAttempts", maxAttempts),
                Db.P("@LockMinutes", lockMinutes),
                Db.P("@UserID", userId));
        }

        /// <summary>After a correct login: reset the counter, remove the lock, remember the time.</summary>
        public static void RegisterSuccessfulLogin(int userId)
        {
            Db.Execute(@"
                UPDATE dbo.Users
                SET FailedLoginCount = 0, LockedUntil = NULL, LastLoginAt = SYSDATETIME()
                WHERE UserID = @UserID",
                Db.P("@UserID", userId));
        }

        /// <summary>Removes a lock and resets the failed-login counter ("Unlock" button).</summary>
        public static int ClearLockout(int userId)
        {
            return Db.Execute(
                "UPDATE dbo.Users SET FailedLoginCount = 0, LockedUntil = NULL WHERE UserID = @UserID",
                Db.P("@UserID", userId));
        }

        /// <summary>How many seconds the account stays locked (0 = not locked).</summary>
        public static int GetLockSecondsRemaining(int userId)
        {
            object seconds = Db.Scalar(@"
                SELECT DATEDIFF(SECOND, SYSDATETIME(), LockedUntil)
                FROM dbo.Users
                WHERE UserID = @UserID AND LockedUntil > SYSDATETIME()",
                Db.P("@UserID", userId));

            return seconds == null ? 0 : Math.Max(1, Convert.ToInt32(seconds));
        }

        private static void CheckRole(string role)
        {
            if (role != User.RoleAdmin && role != User.RoleUser)
            {
                throw new BusinessRuleException("The role must be Admin or User.");
            }
        }
    }
}

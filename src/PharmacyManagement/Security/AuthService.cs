using PharmacyManagement.Data;
using PharmacyManagement.Models;

namespace PharmacyManagement.Security
{
    /// <summary>The answer of a login or change-password attempt.</summary>
    public class AuthResult
    {
        public bool Success { get; set; }
        public User User { get; set; }          // filled after a successful login
        public string Message { get; set; }     // text that can be shown to the user
        public bool IsLocked { get; set; }      // true when the account is locked right now

        public static AuthResult Ok(User user, string message)
        {
            return new AuthResult { Success = true, User = user, Message = message };
        }

        public static AuthResult Fail(string message)
        {
            return new AuthResult { Success = false, Message = message };
        }
    }

    /// <summary>
    /// Login, lockout and password rules.
    /// - A wrong username and a wrong password give the same message, so the
    ///   login form does not tell which usernames exist.
    /// - After 5 wrong passwords in a row the account is locked for 5 minutes.
    ///   A username that does not exist gets the same "locked" answer after 5
    ///   attempts, otherwise the lock message itself would reveal the real names.
    /// - An account is refused when it, or its linked employee, is inactive.
    /// - Passwords need at least 8 characters with a letter and a digit.
    /// </summary>
    public static class AuthService
    {
        public const int MaxFailedAttempts = 5;
        public const int LockoutMinutes = 5;
        public const int MinPasswordLength = 8;

        private const string InvalidLoginMessage = "Invalid username or password.";

        // A valid hash of a random password. It is checked when the username does
        // not exist, so that an unknown user takes as long as a wrong password.
        private static readonly string DummyHash = PasswordHasher.Hash(Guid.NewGuid().ToString());

        /// <summary>Checks a username and password. Does not change Session; the login form does that.</summary>
        public static AuthResult Login(string username, string password)
        {
            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrEmpty(password))
            {
                return AuthResult.Fail("Please enter your username and password.");
            }

            User user = UserRepository.GetByUsername(username);
            if (user == null)
            {
                return FailUnknownUser(username, password);
            }

            // 1. A locked account is refused, even with the correct password.
            int secondsLocked = UserRepository.GetLockSecondsRemaining(user.UserID);
            if (secondsLocked > 0)
            {
                return Locked(LockedMessage(secondsLocked));
            }
            if (user.LockedUntil != null)
            {
                // The lock has expired: start counting from zero again.
                UserRepository.ClearLockout(user.UserID);
            }

            // 2. Wrong password: count it, and lock the account at the 5th failure.
            if (!PasswordHasher.Verify(password, user.PasswordHash))
            {
                return RegisterWrongPassword(user.UserID, InvalidLoginMessage);
            }

            // 3. Correct password, but the account was switched off by an administrator,
            //    or the employee it belongs to is no longer active (left the pharmacy).
            if (!user.IsActive || !user.EmployeeIsActive)
            {
                return AuthResult.Fail("This account is deactivated. Please contact an administrator.");
            }

            // 4. Success.
            UserRepository.RegisterSuccessfulLogin(user.UserID);
            return AuthResult.Ok(UserRepository.GetById(user.UserID), "Login successful.");
        }

        /// <summary>
        /// Checks the password policy. Returns true when the password is
        /// acceptable; otherwise error explains what is wrong.
        /// </summary>
        public static bool IsPasswordValid(string password, out string error)
        {
            error = null;

            if (string.IsNullOrEmpty(password) || password.Length < MinPasswordLength)
            {
                error = "The password must have at least " + MinPasswordLength + " characters.";
                return false;
            }

            bool hasLetter = false;
            bool hasDigit = false;
            foreach (char c in password)
            {
                if (char.IsLetter(c)) hasLetter = true;
                if (char.IsDigit(c)) hasDigit = true;
            }

            if (!hasLetter || !hasDigit)
            {
                error = "The password must contain at least one letter and one digit.";
                return false;
            }
            return true;
        }

        /// <summary>
        /// Creates a new account: checks the password policy, hashes the password
        /// and saves the user. Returns the new UserID.
        /// Throws BusinessRuleException when the password or username is not acceptable.
        /// </summary>
        public static int CreateUser(User user, string password)
        {
            string error;
            if (!IsPasswordValid(password, out error))
            {
                throw new BusinessRuleException(error);
            }

            user.PasswordHash = PasswordHasher.Hash(password);
            user.UserID = UserRepository.Insert(user);
            return user.UserID;
        }

        /// <summary>
        /// Lets an administrator give an account a new password (the old one is
        /// not needed). Also removes a lockout.
        /// Throws BusinessRuleException when the new password is too weak.
        /// </summary>
        public static void ResetPassword(int userId, string newPassword)
        {
            string error;
            if (!IsPasswordValid(newPassword, out error))
            {
                throw new BusinessRuleException(error);
            }
            if (UserRepository.SetPassword(userId, PasswordHasher.Hash(newPassword)) == 0)
            {
                throw new BusinessRuleException("The account no longer exists.");
            }
            UserRepository.ClearLockout(userId);
        }

        /// <summary>Lets a user change their own password after typing the current one.</summary>
        public static AuthResult ChangePassword(int userId, string currentPassword, string newPassword)
        {
            User user = UserRepository.GetById(userId);
            if (user == null)
            {
                return AuthResult.Fail("The account no longer exists.");
            }

            // Guessing the current password here is limited in the same way as on
            // the login form: 5 wrong attempts lock the account for 5 minutes.
            int secondsLocked = UserRepository.GetLockSecondsRemaining(userId);
            if (secondsLocked > 0)
            {
                return Locked(LockedMessage(secondsLocked));
            }
            if (user.LockedUntil != null)
            {
                UserRepository.ClearLockout(userId);    // an old lock has expired: count from zero
            }
            if (!PasswordHasher.Verify(currentPassword ?? "", user.PasswordHash))
            {
                return RegisterWrongPassword(userId, "The current password is not correct.");
            }
            UserRepository.ClearLockout(userId);        // correct password: forget earlier wrong attempts

            string error;
            if (!IsPasswordValid(newPassword, out error))
            {
                return AuthResult.Fail(error);
            }
            if (newPassword == currentPassword)
            {
                return AuthResult.Fail("The new password must be different from the current password.");
            }

            UserRepository.SetPassword(userId, PasswordHasher.Hash(newPassword));
            return AuthResult.Ok(user, "Your password has been changed.");
        }

        // Counts one wrong password for an existing account. Returns the "locked"
        // answer when this was the 5th one, otherwise the given message.
        private static AuthResult RegisterWrongPassword(int userId, string message)
        {
            UserRepository.RegisterFailedLogin(userId, MaxFailedAttempts, LockoutMinutes);

            int secondsLocked = UserRepository.GetLockSecondsRemaining(userId);
            if (secondsLocked > 0)
            {
                return Locked("Too many failed attempts. " + LockedMessage(secondsLocked));
            }
            return AuthResult.Fail(message);
        }

        private static AuthResult Locked(string message)
        {
            return new AuthResult { Success = false, IsLocked = true, Message = message };
        }

        // ------------------------------------------------------------------
        // Usernames that do not exist
        // ------------------------------------------------------------------
        // There is no row in the Users table to count their failures, so they are
        // counted here in memory. They get exactly the same answers as a real
        // account (4 x "invalid", then "locked for 5 minutes"). Limit of this
        // simple approach: the memory is empty again after the program restarts.

        private class UnknownUserAttempts
        {
            public int FailedCount;
            public DateTime? LockedUntil;
        }

        private static readonly Dictionary<string, UnknownUserAttempts> unknownUsers =
            new Dictionary<string, UnknownUserAttempts>(StringComparer.OrdinalIgnoreCase);

        private static AuthResult FailUnknownUser(string username, string password)
        {
            string key = username.Trim();
            DateTime now = DateTime.UtcNow;

            lock (unknownUsers)
            {
                if (unknownUsers.Count > 1000)
                {
                    unknownUsers.Clear();       // keep the memory small
                }

                UnknownUserAttempts attempts;
                if (!unknownUsers.TryGetValue(key, out attempts))
                {
                    attempts = new UnknownUserAttempts();
                    unknownUsers[key] = attempts;
                }

                // Still "locked": refuse, just like a real locked account.
                if (attempts.LockedUntil != null && attempts.LockedUntil > now)
                {
                    int seconds = (int)Math.Ceiling((attempts.LockedUntil.Value - now).TotalSeconds);
                    return Locked(LockedMessage(Math.Max(1, seconds)));
                }
                if (attempts.LockedUntil != null)
                {
                    attempts.LockedUntil = null;    // the lock has expired: count from zero
                    attempts.FailedCount = 0;
                }

                // Check a dummy hash, so an unknown user takes as long as a wrong password.
                PasswordHasher.Verify(password, DummyHash);

                attempts.FailedCount++;
                if (attempts.FailedCount >= MaxFailedAttempts)
                {
                    attempts.LockedUntil = now.AddMinutes(LockoutMinutes);
                    return Locked("Too many failed attempts. " + LockedMessage(LockoutMinutes * 60));
                }
                return AuthResult.Fail(InvalidLoginMessage);
            }
        }

        private static string LockedMessage(int secondsRemaining)
        {
            int minutes = (secondsRemaining + 59) / 60;     // round up to whole minutes
            return "This account is locked. Try again in " + minutes
                + (minutes == 1 ? " minute." : " minutes.");
        }
    }
}

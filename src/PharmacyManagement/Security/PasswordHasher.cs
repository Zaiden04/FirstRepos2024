using System.Security.Cryptography;

namespace PharmacyManagement.Security
{
    /// <summary>
    /// Turns a password into a salted hash and checks a password against it.
    /// The database only ever contains the hash, never the password itself.
    ///
    /// Algorithm: PBKDF2 with SHA-256, 100000 iterations, a random 16-byte
    /// salt and a 32-byte result.
    /// Stored text: PBKDF2$100000$saltBase64$hashBase64
    /// </summary>
    public static class PasswordHasher
    {
        private const string Prefix = "PBKDF2";
        private const int Iterations = 100000;
        private const int SaltSize = 16;    // bytes
        private const int HashSize = 32;    // bytes

        /// <summary>Creates the text that is stored in Users.PasswordHash.</summary>
        public static string Hash(string password)
        {
            if (password == null)
            {
                throw new ArgumentNullException(nameof(password));
            }

            // A new random salt every time: the same password never gives the same hash twice.
            byte[] salt = RandomNumberGenerator.GetBytes(SaltSize);
            byte[] hash = Rfc2898DeriveBytes.Pbkdf2(password, salt, Iterations, HashAlgorithmName.SHA256, HashSize);

            return Prefix + "$" + Iterations + "$" + Convert.ToBase64String(salt) + "$" + Convert.ToBase64String(hash);
        }

        /// <summary>
        /// Returns true when the password matches the stored hash.
        /// Returns false (never throws) when the stored text is damaged.
        /// </summary>
        public static bool Verify(string password, string stored)
        {
            if (password == null || string.IsNullOrEmpty(stored))
            {
                return false;
            }

            try
            {
                string[] parts = stored.Split('$');
                if (parts.Length != 4 || parts[0] != Prefix)
                {
                    return false;
                }

                int iterations;
                if (!int.TryParse(parts[1], out iterations) || iterations < 1 || iterations > 10000000)
                {
                    return false;
                }

                byte[] salt = Convert.FromBase64String(parts[2]);
                byte[] expectedHash = Convert.FromBase64String(parts[3]);
                if (salt.Length == 0 || expectedHash.Length == 0)
                {
                    return false;
                }

                // Hash the typed password with the same salt and compare the results.
                byte[] actualHash = Rfc2898DeriveBytes.Pbkdf2(password, salt, iterations, HashAlgorithmName.SHA256, expectedHash.Length);

                // FixedTimeEquals always takes the same time, which hides how many bytes matched.
                return CryptographicOperations.FixedTimeEquals(actualHash, expectedHash);
            }
            catch (FormatException)
            {
                return false;   // the salt or hash was not valid Base64
            }
            catch (ArgumentException)
            {
                return false;
            }
        }
    }
}

using System;
using System.Security.Cryptography;

namespace SimpleStripeApp
{
    /// <summary>
    /// Secure password hashing with a per-user random salt using PBKDF2
    /// (Rfc2898DeriveBytes, HMAC-SHA1). Plain-text passwords are never stored.
    ///
    /// Stored format (single NVARCHAR column):
    ///     PBKDF2$<iterations>$<base64 salt>$<base64 hash>
    /// </summary>
    public static class PasswordHelper
    {
        private const int SaltSize = 16;       // 128-bit salt
        private const int HashSize = 32;       // 256-bit derived key
        private const int Iterations = 100000; // work factor
        private const string Prefix = "PBKDF2";

        /// <summary>Creates a salted hash string for storage.</summary>
        public static string HashPassword(string password)
        {
            if (password == null) throw new ArgumentNullException("password");

            byte[] salt = new byte[SaltSize];
            using (var rng = new RNGCryptoServiceProvider())
            {
                rng.GetBytes(salt);
            }

            byte[] hash;
            using (var pbkdf2 = new Rfc2898DeriveBytes(password, salt, Iterations))
            {
                hash = pbkdf2.GetBytes(HashSize);
            }

            return string.Format("{0}${1}${2}${3}",
                Prefix,
                Iterations,
                Convert.ToBase64String(salt),
                Convert.ToBase64String(hash));
        }

        /// <summary>
        /// Verifies a password against a stored hash in constant time.
        /// Returns false for any malformed stored value.
        /// </summary>
        public static bool VerifyPassword(string password, string storedHash)
        {
            if (password == null || string.IsNullOrEmpty(storedHash)) return false;

            string[] parts = storedHash.Split('$');
            if (parts.Length != 4 || parts[0] != Prefix) return false;

            int iterations;
            if (!int.TryParse(parts[1], out iterations) || iterations <= 0) return false;

            byte[] salt;
            byte[] expectedHash;
            try
            {
                salt = Convert.FromBase64String(parts[2]);
                expectedHash = Convert.FromBase64String(parts[3]);
            }
            catch (FormatException)
            {
                return false;
            }

            byte[] actualHash;
            using (var pbkdf2 = new Rfc2898DeriveBytes(password, salt, iterations))
            {
                actualHash = pbkdf2.GetBytes(expectedHash.Length);
            }

            return FixedTimeEquals(actualHash, expectedHash);
        }

        /// <summary>Constant-time byte array comparison (avoids timing attacks).</summary>
        private static bool FixedTimeEquals(byte[] a, byte[] b)
        {
            if (a == null || b == null || a.Length != b.Length) return false;
            int diff = 0;
            for (int i = 0; i < a.Length; i++)
            {
                diff |= a[i] ^ b[i];
            }
            return diff == 0;
        }
    }
}

using System;
using System.Security.Cryptography;
using System.Text;

namespace Secure_App
{
    public class User
    {
        public string Username { get; set; } = string.Empty;
        private string HashedPassword { get; set; } = string.Empty;

        // Register user with a plain text password (hashed internally)
        public void Register(string password)
        {
            if (string.IsNullOrWhiteSpace(password))
                throw new ArgumentException("Password cannot be empty.");

            HashedPassword = HashPassword(password);
        }

        // Authenticate by comparing hashed password
        public bool Authenticate(string password)
        {
            if (string.IsNullOrWhiteSpace(password))
                return false;

            string hashed = HashPassword(password);
            return hashed == HashedPassword;
        }

        // SHA-256 hashing function
        private static string HashPassword(string password)
        {
            using (SHA256 sha256 = SHA256.Create())
            {
                byte[] bytes = Encoding.UTF8.GetBytes(password);
                byte[] hash = sha256.ComputeHash(bytes);

                // Convert byte array to hex string
                StringBuilder builder = new StringBuilder();
                foreach (var b in hash)
                {
                    builder.Append(b.ToString("x2"));
                }
                return builder.ToString();
            }
        }
    }
}

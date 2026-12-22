using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Security.Cryptography;

namespace TypingImprovementProgram.Algorithms.UserManagement
{
    // This class is used to both hash passwords and to verify the hashed passwords for both login/signup and the change username/password functions in the SettingsPage.
    internal class PasswordHasher
    {
        private const int SaltSize = 16;
        private const int HashSize = 32;
        private const int Iterations = 600_000;

        public static string HashPassword(string enteredPassword)
        {
            byte[] salt = RandomNumberGenerator.GetBytes(SaltSize);
            byte[] hash = Rfc2898DeriveBytes.Pbkdf2(enteredPassword, salt, Iterations, HashAlgorithmName.SHA256, HashSize);

            return $"{Convert.ToBase64String(salt)}:{Convert.ToBase64String(hash)}";
        }
    
        public static bool VerifyPassword(string enteredPassword, string storedHash)
        {
            string[] hashParts = storedHash.Split(':');

            if (hashParts.Length != 2)
            {
                return false;
            }

            byte[] salt = Convert.FromBase64String(hashParts[0]);
            byte[] expectedHash = Convert.FromBase64String(hashParts[1]);

            if (salt.Length != SaltSize || expectedHash.Length != HashSize)
            {
                return false;
            }

            byte[] enteredHash = Rfc2898DeriveBytes.Pbkdf2(enteredPassword, salt, Iterations, HashAlgorithmName.SHA256, HashSize);

            return CryptographicOperations.FixedTimeEquals(expectedHash, enteredHash);
        }
    }
}

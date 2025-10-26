using FitnessTracker.Core.Interfaces.Services;

namespace FitnessTracker.Core.Services
{
    /// <summary>
    /// Service for securely hashing and verifying passwords using the BCrypt algorithm.
    /// Implements <see cref="IPasswordHasher"/> to provide password security operations.
    /// </summary>
    public class PasswordHasher : IPasswordHasher
    {
        /// <summary>
        /// Hashes a plain text password using BCrypt with automatic salt generation.
        /// The resulting hash includes the salt and algorithm parameters for verification.
        /// </summary>
        /// <returns>A BCrypt hashed password string including salt and cost parameters.</returns>
        public string HashPassword(string password)
        {
            return BCrypt.Net.BCrypt.HashPassword(password);
        }

        /// <summary>
        /// Verifies that a plain text password matches the provided BCrypt hash.
        /// Securely compares the password against the hash using timing-attack resistant methods.
        /// </summary>
        /// <returns>True if the password matches the hash, false otherwise.</returns>
        public bool VerifyPassword(string password, string hashedPassword)
        {
            return BCrypt.Net.BCrypt.Verify(password, hashedPassword);
        }
    }
}
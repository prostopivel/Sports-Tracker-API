namespace FitnessTracker.Core.Interfaces.Services
{
    /// <summary>
    /// Defines the contract for secure password hashing and verification operations.
    /// Implementations of this interface provide cryptographic functions for password security.
    /// </summary>
    public interface IPasswordHasher
    {
        /// <summary>
        /// Hashes a plain text password using a secure cryptographic algorithm.
        /// The implementation should include salting and appropriate work factors to prevent brute-force attacks.
        /// </summary>
        /// <returns>A secure hash representation of the password including salt and algorithm parameters.</returns>
        string HashPassword(string password);

        /// <summary>
        /// Verifies that a plain text password matches the provided hash.
        /// The implementation should use constant-time comparison to prevent timing attacks.
        /// </summary>
        /// <returns>True if the password matches the hash, false otherwise.</returns>
        bool VerifyPassword(string password, string hashedPassword);
    }
}
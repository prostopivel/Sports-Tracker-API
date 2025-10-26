using FitnessTracker.Core.Entities;

namespace FitnessTracker.Core.Interfaces.Services
{
    /// <summary>
    /// Defines the contract for JWT (JSON Web Token) generation services.
    /// Implementations of this interface are responsible for creating secure JWT tokens
    /// for user authentication and authorization.
    /// </summary>
    public interface IJwtService
    {
        /// <summary>
        /// Generates a JWT token for the specified user.
        /// The token should include user claims, expiration, and be cryptographically signed.
        /// </summary>
        /// <returns>A signed JWT token string that can be used for authentication.</returns>
        string GenerateToken(User user);
    }
}
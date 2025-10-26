using Microsoft.IdentityModel.Tokens;

namespace FitnessTracker.Core.Interfaces.Services
{
    /// <summary>
    /// Defines the contract for providing signing credentials for token generation and validation.
    /// Implementations of this interface are responsible for creating secure signing credentials
    /// used in JWT token creation and verification processes.
    /// </summary>
    public interface ISigningCredentialsProvider
    {
        /// <summary>
        /// Creates and returns signing credentials for cryptographic operations.
        /// The implementation should provide appropriate security key and algorithm
        /// for signing and verifying tokens.
        /// </summary>
        /// <returns>
        /// <see cref="SigningCredentials"/> configured with a security key and signing algorithm.
        /// </returns>
        SigningCredentials GetSigningCredentials();
    }
}
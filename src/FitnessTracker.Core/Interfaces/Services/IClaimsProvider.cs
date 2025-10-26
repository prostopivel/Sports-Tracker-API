using FitnessTracker.Core.Entities;
using System.Security.Claims;

namespace FitnessTracker.Core.Interfaces.Services
{
    /// <summary>
    /// Defines the contract for generating security claims from user entities.
    /// Implementations of this interface create claim sets used for authentication and authorization.
    /// </summary>
    public interface IClaimsProvider
    {
        /// <summary>
        /// Generates a collection of security claims for the specified user.
        /// The claims represent user identity information used in token-based authentication.
        /// </summary>
        /// <returns>A collection of claims representing the user's identity and permissions.</returns>
        IEnumerable<Claim> GetClaims(User user);
    }
}
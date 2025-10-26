using FitnessTracker.Core.Entities;
using FitnessTracker.Core.Interfaces.Services;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace FitnessTracker.Infrastructure.Services
{
    /// <summary>
    /// Provides JWT claims generation for user authentication.
    /// Implements <see cref="IClaimsProvider"/> to create claims from <see cref="User"/> entities.
    /// </summary>
    public class UserClaimsProvider : IClaimsProvider
    {
        /// <summary>
        /// Generates a collection of claims for the specified user.
        /// Creates the following claims:
        /// </summary>
        /// <returns>An array of claims containing user identity information.</returns>
        public IEnumerable<Claim> GetClaims(User user)
        {
            return
            [
                new Claim(ClaimTypes.NameIdentifier, user.Id),
                new Claim(ClaimTypes.Email, user.Email),
                new Claim(ClaimTypes.Name, user.Username),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
            ];
        }
    }
}
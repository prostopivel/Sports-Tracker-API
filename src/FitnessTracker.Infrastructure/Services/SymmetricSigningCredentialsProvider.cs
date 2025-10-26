using FitnessTracker.Core.Interfaces.Services;
using FitnessTracker.Shared.Models;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System.Text;

namespace FitnessTracker.Infrastructure.Services
{
    /// <summary>
    /// Provides symmetric signing credentials for JWT token generation.
    /// Implements <see cref="ISigningCredentialsProvider"/> using HMAC-SHA256 algorithm.
    /// </summary>
    public class SymmetricSigningCredentialsProvider : ISigningCredentialsProvider
    {
        private readonly JwtSettings _jwtSettings;

        /// <summary>
        /// Initializes a new instance of the <see cref="SymmetricSigningCredentialsProvider"/> class.
        /// </summary>
        public SymmetricSigningCredentialsProvider(IOptions<JwtSettings> jwtSettings)
        {
            _jwtSettings = jwtSettings.Value;
        }

        /// <summary>
        /// Creates signing credentials using the symmetric security key from JWT settings.
        /// Uses <see cref="SecurityAlgorithms.HmacSha256"/> as the signing algorithm.
        /// </summary>
        /// <returns>Signing credentials configured for JWT token signing.</returns>
        public SigningCredentials GetSigningCredentials()
        {
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwtSettings.Secret));
            return new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
        }
    }
}
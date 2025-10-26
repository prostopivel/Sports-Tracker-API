using FitnessTracker.Core.Entities;
using FitnessTracker.Core.Interfaces.Services;
using FitnessTracker.Shared.Models;
using Microsoft.Extensions.Options;
using System.IdentityModel.Tokens.Jwt;

namespace FitnessTracker.Infrastructure.Services
{
    /// <summary>
    /// Service for generating JWT tokens for user authentication.
    /// Implements <see cref="IJwtService"/> to create signed JWT tokens.
    /// </summary>
    public class JwtService : IJwtService
    {
        private readonly JwtSettings _jwtSettings;
        private readonly IClaimsProvider _claimsProvider;
        private readonly ISigningCredentialsProvider _credentialsProvider;
        private readonly JwtSecurityTokenHandler _tokenHandler;

        /// <summary>
        /// Initializes a new instance of the <see cref="JwtService"/> class.
        /// </summary>
        public JwtService(
            IOptions<JwtSettings> jwtSettings,
            IClaimsProvider claimsProvider,
            ISigningCredentialsProvider credentialsProvider)
        {
            _jwtSettings = jwtSettings.Value;
            _claimsProvider = claimsProvider;
            _credentialsProvider = credentialsProvider;
            _tokenHandler = new JwtSecurityTokenHandler();
        }

        /// <summary>
        /// Generates a JWT token for the specified user.
        /// The token includes claims from the claims provider and is signed using the credentials provider.
        /// </summary>
        /// <returns>A signed JWT token as a string.</returns>
        public string GenerateToken(User user)
        {
            var claims = _claimsProvider.GetClaims(user);
            var credentials = _credentialsProvider.GetSigningCredentials();

            var token = new JwtSecurityToken(
                issuer: _jwtSettings.Issuer,
                audience: _jwtSettings.Audience,
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(_jwtSettings.ExpireMinutes),
                signingCredentials: credentials);

            return _tokenHandler.WriteToken(token);
        }
    }
}
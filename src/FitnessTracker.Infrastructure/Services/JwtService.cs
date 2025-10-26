using FitnessTracker.Core.Entities;
using FitnessTracker.Core.Interfaces.Services;
using FitnessTracker.Shared.Models;
using Microsoft.Extensions.Options;
using System.IdentityModel.Tokens.Jwt;

namespace FitnessTracker.Infrastructure.Services
{
    public class JwtService : IJwtService
    {
        private readonly JwtSettings _jwtSettings;
        private readonly IClaimsProvider _claimsProvider;
        private readonly ISigningCredentialsProvider _credentialsProvider;
        private readonly JwtSecurityTokenHandler _tokenHandler;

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

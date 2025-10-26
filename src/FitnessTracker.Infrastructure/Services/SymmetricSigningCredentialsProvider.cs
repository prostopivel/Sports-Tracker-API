using FitnessTracker.Core.Interfaces.Services;
using FitnessTracker.Shared.Models;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System.Text;

namespace FitnessTracker.Infrastructure.Services
{
    public class SymmetricSigningCredentialsProvider : ISigningCredentialsProvider
    {
        private readonly JwtSettings _jwtSettings;

        public SymmetricSigningCredentialsProvider(IOptions<JwtSettings> jwtSettings)
        {
            _jwtSettings = jwtSettings.Value;
        }

        public SigningCredentials GetSigningCredentials()
        {
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwtSettings.Secret));
            return new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
        }
    }
}

using FitnessTracker.Core.Entities;
using FitnessTracker.Core.Interfaces.Services;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace FitnessTracker.Infrastructure.Services
{
    public class UserClaimsProvider : IClaimsProvider
    {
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

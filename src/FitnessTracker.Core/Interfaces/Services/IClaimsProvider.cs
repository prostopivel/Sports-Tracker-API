using FitnessTracker.Core.Entities;
using System.Security.Claims;

namespace FitnessTracker.Core.Interfaces.Services
{
    public interface IClaimsProvider
    {
        IEnumerable<Claim> GetClaims(User user);
    }
}

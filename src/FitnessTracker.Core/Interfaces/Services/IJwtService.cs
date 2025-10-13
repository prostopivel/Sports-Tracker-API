using FitnessTracker.Core.Entities;

namespace FitnessTracker.Core.Interfaces.Services
{
    public interface IJwtService
    {
        string GenerateToken(User user);
    }
}

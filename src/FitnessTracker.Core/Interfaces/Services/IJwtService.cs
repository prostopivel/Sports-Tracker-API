using FitnessTracker.Core.Entities;

namespace FitnessTracker.Core.Interfaces.Services
{
    public interface IJwtService
    {
        string GenerateToken(User user);
        bool ValidateToken(string token);
        string? GetUserIdFromToken(string token);
        string? GetEmailFromToken(string token);
    }
}

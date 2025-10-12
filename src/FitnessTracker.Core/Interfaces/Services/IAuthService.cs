using FitnessTracker.Shared.DTOs;

namespace FitnessTracker.Core.Interfaces.Services
{
    public interface IAuthService
    {
        Task<AuthResult> LoginAsync(string email, string password);
        Task<AuthResult> RegisterAsync(string username, string email, string password);
    }
}

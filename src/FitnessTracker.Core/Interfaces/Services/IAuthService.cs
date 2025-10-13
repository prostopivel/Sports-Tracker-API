using FitnessTracker.Shared.DTOs;

namespace FitnessTracker.Core.Interfaces.Services
{
    public interface IAuthService
    {
        Task<Result<string>> LoginAsync(string email, string password);
        Task<Result<string>> RegisterAsync(string username, string email, string password);
    }
}

namespace FitnessTracker.Core.Interfaces.Services
{
    public interface IAuthService
    {
        Task<string> LoginAsync(string email, string password, CancellationToken cancellationToken = default);
        Task<string> RegisterAsync(string username, string email, string password, CancellationToken cancellationToken = default);
    }
}

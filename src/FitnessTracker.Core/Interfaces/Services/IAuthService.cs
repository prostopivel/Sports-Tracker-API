namespace FitnessTracker.Core.Interfaces.Services
{
    /// <summary>
    /// Defines the contract for user authentication and registration operations.
    /// Implementations of this interface handle user identity management including login and signup processes.
    /// </summary>
    public interface IAuthService
    {
        /// <summary>
        /// Authenticates a user with email and password credentials.
        /// Validates user credentials and returns an authentication token upon success.
        /// </summary>
        /// <returns>An authentication token (JWT) for the authenticated user.</returns>
        Task<string> LoginAsync(string email, string password, CancellationToken cancellationToken = default);

        /// <summary>
        /// Registers a new user with the provided credentials.
        /// Creates a new user account and returns an authentication token for immediate access.
        /// </summary>
        /// <returns>An authentication token (JWT) for the newly registered user.</returns>
        Task<string> RegisterAsync(string username, string email, string password, CancellationToken cancellationToken = default);
    }
}
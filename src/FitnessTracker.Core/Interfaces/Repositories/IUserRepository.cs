using FitnessTracker.Core.Entities;

namespace FitnessTracker.Core.Interfaces.Repositories
{
    /// <summary>
    /// Defines the contract for user data access operations.
    /// Implementations of this interface provide basic CRUD operations and user-specific queries for user entities.
    /// </summary>
    public interface IUserRepository
    {
        /// <summary>
        /// Adds a new user to the data store.
        /// </summary>
        Task AddAsync(User user, CancellationToken cancellationToken = default);

        /// <summary>
        /// Retrieves a user by their email address.
        /// </summary>
        /// <returns>The user entity if found.</returns>
        Task<User> GetByEmailAsync(string email, CancellationToken cancellationToken = default);

        /// <summary>
        /// Checks if an email address is unique in the data store.
        /// </summary>
        /// <returns>True if the email is unique (not found in the data store), false otherwise.</returns>
        Task<bool> IsEmailUniqueAsync(string email, CancellationToken cancellationToken = default);
    }
}
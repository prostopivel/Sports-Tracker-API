using FitnessTracker.Core.Entities;
using System.Linq.Expressions;

namespace FitnessTracker.Core.Interfaces.Repositories
{
    /// <summary>
    /// Defines the contract for workout data access operations.
    /// Implementations of this interface provide CRUD operations and advanced querying capabilities for workout entities.
    /// </summary>
    public interface IWorkoutRepository
    {
        /// <summary>
        /// Retrieves a paginated and filtered list of workouts for a specific user.
        /// Supports advanced filtering, sorting, and pagination for efficient data retrieval.
        /// </summary>
        /// <returns>A collection of user workouts matching the specified criteria.</returns>
        Task<IEnumerable<Workout>> GetUserWorkoutsAsync(string userId,
            int pageNumber = 1, int pageSize = 10,
            Expression<Func<Workout, bool>>? filtration = null,
            Expression<Func<Workout, object>>? sortingBy = null,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// Retrieves a specific workout by its unique identifier.
        /// </summary>
        /// <returns>The workout entity if found.</returns>
        Task<Workout> GetAsync(string id, CancellationToken cancellationToken = default);

        /// <summary>
        /// Adds a new workout to the data store.
        /// </summary>
        /// <returns>The added workout entity, potentially with generated values.</returns>
        Task<Workout> AddAsync(Workout workout, CancellationToken cancellationToken = default);

        /// <summary>
        /// Updates an existing workout in the data store.
        /// </summary>
        /// <returns>The updated workout entity.</returns>
        Task<Workout> UpdateAsync(Workout workout, CancellationToken cancellationToken = default);

        /// <summary>
        /// Deletes a workout from the data store by its unique identifier.
        /// </summary>
        Task DeleteAsync(string id, CancellationToken cancellationToken = default);
    }
}
using FitnessTracker.Core.Entities;
using System.Linq.Expressions;

namespace FitnessTracker.Core.Interfaces.Services
{
    /// <summary>
    /// Defines the contract for workout management operations with user-based access control.
    /// Provides methods for retrieving, creating, updating, and deleting workouts with ownership validation.
    /// </summary>
    public interface IWorkoutService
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
        /// Retrieves a specific workout for a user with access control validation.
        /// Ensures that the requesting user has permission to access the specified workout.
        /// </summary>
        /// <returns>The workout entity if found and accessible to the user.</returns>
        Task<Workout> GetForUserAsync(string workoutId, string userId, CancellationToken cancellationToken = default);

        /// <summary>
        /// Adds a new workout for a user with access control validation.
        /// Verifies that the workout is being created for the correct user account.
        /// </summary>
        /// <returns>The added workout entity.</returns>
        Task<Workout> AddForUserAsync(Workout workout, string userId, CancellationToken cancellationToken = default);

        /// <summary>
        /// Updates an existing workout for a user with access control validation.
        /// Ensures that only the owner of the workout can modify it.
        /// </summary>
        /// <returns>The updated workout entity.</returns>
        Task<Workout> UpdateForUserAsync(Workout workout, string userId, CancellationToken cancellationToken = default);

        /// <summary>
        /// Deletes a workout for a user with access control validation.
        /// Verifies that the workout belongs to the specified user before deletion.
        /// </summary>
        Task DeleteForUserAsync(string workoutId, string userId, CancellationToken cancellationToken = default);
    }
}
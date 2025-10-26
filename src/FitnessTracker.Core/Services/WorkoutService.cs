using FitnessTracker.Core.Entities;
using FitnessTracker.Core.Exceptions;
using FitnessTracker.Core.Interfaces.Repositories;
using FitnessTracker.Core.Interfaces.Services;
using System.Linq.Expressions;

namespace FitnessTracker.Core.Services
{
    /// <summary>
    /// Service for managing workout operations with user-based access control.
    /// Implements <see cref="IWorkoutService"/> to provide business logic for workout management.
    /// </summary>
    public class WorkoutService : IWorkoutService
    {
        private readonly IWorkoutRepository _workoutRepository;

        /// <summary>
        /// Initializes a new instance of the <see cref="WorkoutService"/> class.
        /// </summary>
        public WorkoutService(IWorkoutRepository workoutRepository)
        {
            _workoutRepository = workoutRepository;
        }

        /// <summary>
        /// Retrieves a paginated and filtered list of workouts for a specific user.
        /// Delegates to the repository with the provided filtering, sorting, and pagination parameters.
        /// </summary>
        /// <returns>A collection of user workouts matching the criteria.</returns>
        public async Task<IEnumerable<Workout>> GetUserWorkoutsAsync(string userId,
            int pageNumber = 1,
            int pageSize = 10,
            Expression<Func<Workout, bool>>? filtration = null,
            Expression<Func<Workout, object>>? sortingBy = null,
            CancellationToken cancellationToken = default)
        {
            return await _workoutRepository.GetUserWorkoutsAsync(userId,
                pageNumber,
                pageSize,
                filtration,
                sortingBy,
                cancellationToken);
        }

        /// <summary>
        /// Retrieves a specific workout for a user with access control validation.
        /// Verifies that the workout belongs to the specified user before returning.
        /// </summary>
        /// <returns>The workout entity if found and accessible.</returns>
        /// <exception cref="AccessDeniedException"/>
        public async Task<Workout> GetForUserAsync(string workoutId,
            string userId,
            CancellationToken cancellationToken = default)
        {
            var workout = await _workoutRepository.GetAsync(workoutId, cancellationToken);

            if (workout.UserId != userId)
            {
                throw new AccessDeniedException("Access to workout denied");
            }

            return workout;
        }

        /// <summary>
        /// Adds a new workout for a user with access control validation.
        /// Verifies that the workout is being created for the correct user.
        /// </summary>
        /// <returns>The added workout entity.</returns>
        /// <exception cref="AccessDeniedException"/>
        public async Task<Workout> AddForUserAsync(Workout workout,
            string userId,
            CancellationToken cancellationToken = default)
        {
            if (workout.UserId != userId)
            {
                throw new AccessDeniedException("Access to workout denied");
            }

            return await _workoutRepository.AddAsync(workout, cancellationToken);
        }

        /// <summary>
        /// Updates an existing workout for a user with access control validation.
        /// Verifies that the workout belongs to the specified user before updating.
        /// </summary>
        /// <returns>The updated workout entity.</returns>
        /// <exception cref="AccessDeniedException"/>
        public async Task<Workout> UpdateForUserAsync(Workout workout,
            string userId,
            CancellationToken cancellationToken = default)
        {
            if (workout.UserId != userId)
            {
                throw new AccessDeniedException("Access to workout denied");
            }

            return await _workoutRepository.UpdateAsync(workout, cancellationToken);
        }

        /// <summary>
        /// Deletes a workout for a user with access control validation.
        /// Verifies that the workout belongs to the specified user before deletion.
        /// </summary>
        /// <exception cref="AccessDeniedException"/>
        public async Task DeleteForUserAsync(string workoutId,
            string userId,
            CancellationToken cancellationToken = default)
        {
            var workout = await _workoutRepository.GetAsync(workoutId, cancellationToken);

            if (workout.UserId != userId)
            {
                throw new AccessDeniedException("Access to workout denied");
            }

            await _workoutRepository.DeleteAsync(workoutId, cancellationToken);
        }
    }
}
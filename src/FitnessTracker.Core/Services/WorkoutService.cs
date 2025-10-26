using FitnessTracker.Core.Entities;
using FitnessTracker.Core.Exceptions;
using FitnessTracker.Core.Interfaces.Repositories;
using FitnessTracker.Core.Interfaces.Services;
using System.Linq.Expressions;

namespace FitnessTracker.Core.Services
{
    public class WorkoutService : IWorkoutService
    {
        private readonly IWorkoutRepository _workoutRepository;

        public WorkoutService(IWorkoutRepository workoutRepository)
        {
            _workoutRepository = workoutRepository;
        }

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
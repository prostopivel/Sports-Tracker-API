using FitnessTracker.Core.Entities;
using FitnessTracker.Core.Interfaces.Repositories;
using FitnessTracker.Core.Interfaces.Services;
using FitnessTracker.Shared.DTOs;

namespace FitnessTracker.Core.Services
{
    public class WorkoutService : IWorkoutService
    {
        private readonly IWorkoutRepository _workoutRepository;

        public WorkoutService(IWorkoutRepository workoutRepository)
        {
            _workoutRepository = workoutRepository;
        }

        public async Task<Result<IEnumerable<Workout>>> GetUserWorkoutsAsync(string userId)
        {
            return await _workoutRepository.GetUserWorkoutsAsync(userId);
        }

        public async Task<Result<Workout>> GetForUserAsync(string workoutId, string userId)
        {
            var workoutResult = await _workoutRepository.GetAsync(workoutId);

            if (workoutResult?.Value?.UserId != userId)
            {
                return (Result<Workout>)Result.Failure("Access to workout denied");
            }

            return workoutResult;
        }

        public async Task<Result<Workout>> AddForUserAsync(Workout workout, string userId)
        {
            if (workout?.UserId != userId)
            {
                return (Result<Workout>)Result.Failure("Access to workout denied");
            }

            return await _workoutRepository.AddAsync(workout);
        }

        public async Task<Result<Workout>> UpdateForUserAsync(Workout workout, string userId)
        {
            if (workout?.UserId != userId)
            {
                return (Result<Workout>)Result.Failure("Access to workout denied");
            }

            return await _workoutRepository.UpdateAsync(workout);
        }

        public async Task<Result<bool>> DeleteForUserAsync(string workoutId, string userId)
        {
            var workoutResult = await _workoutRepository.GetAsync(workoutId);

            if (workoutResult?.Value?.UserId != userId)
            {
                return (Result<bool>)Result.Failure("Access to workout denied");
            }

            return await _workoutRepository.DeleteAsync(workoutId);
        }
    }
}

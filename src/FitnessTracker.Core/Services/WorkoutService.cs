using FitnessTracker.Core.Entities;
using FitnessTracker.Core.Interfaces.Repositories;
using FitnessTracker.Core.Interfaces.Services;

namespace FitnessTracker.Core.Services
{
    public class WorkoutService : IWorkoutService
    {
        private readonly IWorkoutRepository _workoutRepository;

        public WorkoutService(IWorkoutRepository workoutRepository)
        {
            _workoutRepository = workoutRepository;
        }

        public async Task<Workout?> GetAsync(string id)
        {
            return await _workoutRepository.GetAsync(id);
        }

        public async Task<IEnumerable<Workout>> GetUserWorkoutsAsync(string userId)
        {
            return await _workoutRepository.GetUserWorkoutsAsync(userId);
        }

        public async Task<bool> AddAsync(Workout workout)
        {
            return await _workoutRepository.AddAsync(workout);
        }

        public async Task<bool> UpdateAsync(Workout workout)
        {
            return await _workoutRepository.UpdateAsync(workout);
        }

        public async Task<bool> DeleteAsync(string id)
        {
            return await _workoutRepository.DeleteAsync(id);
        }
    }
}

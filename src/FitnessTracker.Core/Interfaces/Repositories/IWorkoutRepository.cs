using FitnessTracker.Core.Entities;

namespace FitnessTracker.Core.Interfaces.Repositories
{
    public interface IWorkoutRepository
    {
        public Task<IEnumerable<Workout>> GetUserWorkoutsAsync(string userId);
        public Task<Workout?> GetAsync(string id);
        Task<Workout?> GetWithExercisesAsync(string id);
        public Task AddAsync(Workout workout);
        public Task<bool> UpdateAsync(Workout workout);
        public Task<bool> DeleteAsync(string id);
        Task<bool> ExistsAsync(string id);

    }
}

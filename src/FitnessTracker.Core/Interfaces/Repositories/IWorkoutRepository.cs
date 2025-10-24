using FitnessTracker.Core.Entities;

namespace FitnessTracker.Core.Interfaces.Repositories
{
    public interface IWorkoutRepository
    {
        Task<IEnumerable<Workout>> GetUserWorkoutsAsync(string userId);
        Task<Workout> GetAsync(string id);
        Task<Workout> AddAsync(Workout workout);
        Task<Workout> UpdateAsync(Workout workout);
        Task DeleteAsync(string id);
    }
}

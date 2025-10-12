using FitnessTracker.Core.Entities;

namespace FitnessTracker.Core.Interfaces.Services
{
    public interface IWorkoutService
    {
        Task<IEnumerable<Workout>> GetUserWorkoutsAsync(string userId);
        Task<Workout?> GetAsync(string id);
        Task<bool> AddAsync(Workout workout);
        Task<bool> UpdateAsync(Workout workout);
        Task<bool> DeleteAsync(string id);
    }
}

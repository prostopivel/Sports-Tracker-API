using FitnessTracker.Core.Entities;

namespace FitnessTracker.Core.Interfaces.Services
{
    public interface IWorkoutService
    {
        Task<IEnumerable<Workout>> GetUserWorkoutsAsync(string userId);
        Task<Workout> GetForUserAsync(string workoutId, string userId);
        Task<Workout> AddForUserAsync(Workout workout, string userId);
        Task<Workout> UpdateForUserAsync(Workout workout, string userId);
        Task DeleteForUserAsync(string workoutId, string userId);
    }
}

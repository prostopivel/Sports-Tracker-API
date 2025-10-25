using FitnessTracker.Core.Entities;

namespace FitnessTracker.Core.Interfaces.Services
{
    public interface IWorkoutService
    {
        Task<IEnumerable<Workout>> GetUserWorkoutsAsync(string userId, CancellationToken cancellationToken = default);
        Task<Workout> GetForUserAsync(string workoutId, string userId, CancellationToken cancellationToken = default);
        Task<Workout> AddForUserAsync(Workout workout, string userId, CancellationToken cancellationToken = default);
        Task<Workout> UpdateForUserAsync(Workout workout, string userId, CancellationToken cancellationToken = default);
        Task DeleteForUserAsync(string workoutId, string userId, CancellationToken cancellationToken = default);
    }
}

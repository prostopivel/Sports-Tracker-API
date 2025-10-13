using FitnessTracker.Core.Entities;
using FitnessTracker.Shared.DTOs;

namespace FitnessTracker.Core.Interfaces.Services
{
    public interface IWorkoutService
    {
        Task<Result<IEnumerable<Workout>>> GetUserWorkoutsAsync(string userId);
        Task<Result<Workout>> GetForUserAsync(string workoutId, string userId);
        Task<Result<Workout>> AddForUserAsync(Workout workout, string userId);
        Task<Result<Workout>> UpdateForUserAsync(Workout workout, string userId);
        Task<Result<bool>> DeleteForUserAsync(string workoutId, string userId);
    }
}

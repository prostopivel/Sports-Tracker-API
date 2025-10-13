using FitnessTracker.Core.Entities;
using FitnessTracker.Shared.DTOs;

namespace FitnessTracker.Core.Interfaces.Repositories
{
    public interface IWorkoutRepository
    {
        Task<Result<IEnumerable<Workout>>> GetUserWorkoutsAsync(string userId);
        Task<Result<Workout>> GetAsync(string id);
        Task<Result<Workout>> AddAsync(Workout workout);
        Task<Result<Workout>> UpdateAsync(Workout workout);
        Task<Result<bool>> DeleteAsync(string id);
    }
}

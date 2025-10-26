using FitnessTracker.Core.Entities;
using System.Linq.Expressions;

namespace FitnessTracker.Core.Interfaces.Services
{
    public interface IWorkoutService
    {
        Task<IEnumerable<Workout>> GetUserWorkoutsAsync(string userId,
            int pageNumber = 1, int pageSize = 10,
            Expression<Func<Workout, bool>>? filtration = null,
            Expression<Func<Workout, object>>? sortingBy = null,
            CancellationToken cancellationToken = default);
        Task<Workout> GetForUserAsync(string workoutId, string userId, CancellationToken cancellationToken = default);
        Task<Workout> AddForUserAsync(Workout workout, string userId, CancellationToken cancellationToken = default);
        Task<Workout> UpdateForUserAsync(Workout workout, string userId, CancellationToken cancellationToken = default);
        Task DeleteForUserAsync(string workoutId, string userId, CancellationToken cancellationToken = default);
    }
}

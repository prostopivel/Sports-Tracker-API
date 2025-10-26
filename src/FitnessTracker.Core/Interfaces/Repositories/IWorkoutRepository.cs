using FitnessTracker.Core.Entities;
using System.Linq.Expressions;

namespace FitnessTracker.Core.Interfaces.Repositories
{
    public interface IWorkoutRepository
    {
        Task<IEnumerable<Workout>> GetUserWorkoutsAsync(string userId,
            int pageNumber = 1, int pageSize = 10,
            Expression<Func<Workout, bool>>? filtration = null,
            Expression<Func<Workout, object>>? sortingBy = null,
            CancellationToken cancellationToken = default);
        Task<Workout> GetAsync(string id, CancellationToken cancellationToken = default);
        Task<Workout> AddAsync(Workout workout, CancellationToken cancellationToken = default);
        Task<Workout> UpdateAsync(Workout workout, CancellationToken cancellationToken = default);
        Task DeleteAsync(string id, CancellationToken cancellationToken = default);
    }
}

using FitnessTracker.Core.Entities;

namespace FitnessTracker.Core.Interfaces.Repositories
{
    public interface IWorkoutRepository
    {
        Task<IEnumerable<Workout>> GetUserWorkoutsAsync(string userId, CancellationToken cancellationToken = default);
        Task<Workout> GetAsync(string id, CancellationToken cancellationToken = default);
        Task<Workout> AddAsync(Workout workout, CancellationToken cancellationToken = default);
        Task<Workout> UpdateAsync(Workout workout, CancellationToken cancellationToken = default);
        Task DeleteAsync(string id, CancellationToken cancellationToken = default);
    }
}

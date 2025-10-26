using FitnessTracker.Core.Entities;
using FitnessTracker.Core.Exceptions;
using FitnessTracker.Core.Interfaces.Repositories;
using FitnessTracker.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System.Linq.Expressions;

namespace FitnessTracker.Infrastructure.Repositories
{
    /// <summary>
    /// Repository for managing Workout entities in the database.
    /// Implements <see cref="IWorkoutRepository"/> to provide data access operations for workouts.
    /// </summary>
    public class WorkoutRepository : IWorkoutRepository
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<WorkoutRepository> _logger;

        /// <summary>
        /// Initializes a new instance of the <see cref="WorkoutRepository"/> class.
        /// </summary>
        public WorkoutRepository(ApplicationDbContext context,
            ILogger<WorkoutRepository> logger)
        {
            _context = context;
            _logger = logger;
        }

        /// <summary>
        /// Retrieves a paginated and filtered list of workouts for a specific user.
        /// Supports filtering, sorting, and pagination with default values.
        /// </summary>
        /// <returns>A collection of user workouts matching the criteria.</returns>
        /// <exception cref="DataAccessException"/>
        public async Task<IEnumerable<Workout>> GetUserWorkoutsAsync(string userId,
            int pageNumber = 1,
            int pageSize = 10,
            Expression<Func<Workout, bool>>? filtration = null,
            Expression<Func<Workout, object>>? sortingBy = null,
            CancellationToken cancellationToken = default)
        {
            filtration ??= w => true;
            sortingBy ??= w => w.WorkoutDate;

            try
            {
                var workouts = await _context.Workouts
                    .Where(w => w.UserId == userId)
                    .Where(filtration)
                    .AsNoTracking()
                    .OrderByDescending(sortingBy)
                    .Skip((pageNumber - 1) * pageSize)
                    .Take(pageSize)
                    .ToListAsync(cancellationToken);

                return workouts;
            }
            catch (AppException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to get workouts for user {UserId}", userId);
                throw new DataAccessException($"Failed to get user workouts: {ex.Message}");
            }
        }

        /// <summary>
        /// Retrieves a specific workout by its ID.
        /// Uses AsNoTracking for read-only operations.
        /// </summary>
        /// <returns>The workout entity if found.</returns>
        /// <exception cref="NotFoundException"/>
        /// <exception cref="DataAccessException"/>
        public async Task<Workout> GetAsync(string id,
            CancellationToken cancellationToken = default)
        {
            try
            {
                var workout = await _context.Workouts
                    .AsNoTracking()
                    .FirstOrDefaultAsync(w => w.Id == id, cancellationToken);

                return workout
                    ?? throw new NotFoundException("Workout", id);
            }
            catch (AppException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to get workout {WorkoutId}", id);
                throw new DataAccessException($"Failed to get workout: {ex.Message}");
            }
        }

        /// <summary>
        /// Adds a new workout to the database.
        /// Checks for existing workout with the same ID before adding.
        /// </summary>
        /// <returns>The added workout entity.</returns>
        /// <exception cref="ConflictException"/>
        /// <exception cref="DataAccessException"/>
        public async Task<Workout> AddAsync(Workout workout,
            CancellationToken cancellationToken = default)
        {
            try
            {
                if (await ExistsAsync(workout.Id, cancellationToken))
                {
                    throw new ConflictException($"Workout with ID '{workout.Id}' already exists");
                }

                await _context.Workouts.AddAsync(workout, cancellationToken);
                await _context.SaveChangesAsync(cancellationToken);

                return workout;
            }
            catch (AppException)
            {
                throw;
            }
            catch (DbUpdateException ex)
            {
                _logger.LogError(ex, "Database update error while adding workout {WorkoutId}", workout?.Id);
                throw new DataAccessException($"Failed to add workout to database: {ex.InnerException?.Message ?? ex.Message}");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to add workout {WorkoutId}", workout?.Id);
                throw new DataAccessException($"Failed to add workout: {ex.Message}");
            }
        }

        /// <summary>
        /// Updates an existing workout in the database.
        /// Preserves the existing progress photos collection during update.
        /// </summary>
        /// <returns>The updated workout entity.</returns>
        /// <exception cref="NotFoundException"/>
        /// <exception cref="DataAccessException"/>
        public async Task<Workout> UpdateAsync(Workout workout,
            CancellationToken cancellationToken = default)
        {
            try
            {
                var existingWorkout = await _context.Workouts
                    .FirstOrDefaultAsync(w => w.Id == workout.Id, cancellationToken)
                    ?? throw new NotFoundException("Workout", workout.Id);

                workout.ProgressPhotos = existingWorkout.ProgressPhotos;

                _context.Entry(existingWorkout).CurrentValues.SetValues(workout);
                await _context.SaveChangesAsync(cancellationToken);

                return existingWorkout;
            }
            catch (AppException)
            {
                throw;
            }
            catch (DbUpdateException ex)
            {
                _logger.LogError(ex, "Database update error while updating workout {WorkoutId}", workout?.Id);
                throw new DataAccessException($"Failed to update workout in database: {ex.InnerException?.Message ?? ex.Message}");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to update workout {WorkoutId}", workout?.Id);
                throw new DataAccessException($"Failed to update workout: {ex.Message}");
            }
        }

        /// <summary>
        /// Deletes a workout from the database by its ID.
        /// </summary>
        /// <exception cref="NotFoundException"/>
        /// <exception cref="DataAccessException"/>
        public async Task DeleteAsync(string id,
            CancellationToken cancellationToken = default)
        {
            try
            {
                var entity = await _context.Workouts.FindAsync([id], cancellationToken)
                    ?? throw new NotFoundException("Workout", id);

                _context.Workouts.Remove(entity);
                await _context.SaveChangesAsync(cancellationToken);
            }
            catch (AppException)
            {
                throw;
            }
            catch (DbUpdateException ex)
            {
                _logger.LogError(ex, "Database update error while deleting workout {WorkoutId}", id);
                throw new DataAccessException($"Failed to delete workout from database: {ex.InnerException?.Message ?? ex.Message}");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to delete workout {WorkoutId}", id);
                throw new DataAccessException($"Failed to delete workout: {ex.Message}");
            }
        }

        private async Task<bool> ExistsAsync(string id,
            CancellationToken cancellationToken = default)
        {
            return await _context.Workouts
                .AsNoTracking()
                .AnyAsync(w => w.Id == id, cancellationToken);
        }
    }
}
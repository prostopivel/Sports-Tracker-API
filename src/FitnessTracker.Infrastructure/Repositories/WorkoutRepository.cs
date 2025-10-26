using FitnessTracker.Core.Entities;
using FitnessTracker.Core.Exceptions;
using FitnessTracker.Core.Interfaces.Repositories;
using FitnessTracker.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Linq.Expressions;

namespace FitnessTracker.Infrastructure.Repositories
{
    public class WorkoutRepository : IWorkoutRepository
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<WorkoutRepository> _logger;

        public WorkoutRepository(ApplicationDbContext context,
            ILogger<WorkoutRepository> logger)
        {
            _context = context;
            _logger = logger;
        }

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
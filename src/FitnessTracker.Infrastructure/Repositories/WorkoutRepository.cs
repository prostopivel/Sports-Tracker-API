using FitnessTracker.Core.Entities;
using FitnessTracker.Core.Exceptions;
using FitnessTracker.Core.Interfaces.Repositories;
using FitnessTracker.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System.ComponentModel.DataAnnotations;

namespace FitnessTracker.Infrastructure.Repositories
{
    public class WorkoutRepository : IWorkoutRepository
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<WorkoutRepository> _logger;

        public WorkoutRepository(ApplicationDbContext context, ILogger<WorkoutRepository> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<IEnumerable<Workout>> GetUserWorkoutsAsync(string userId)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(userId))
                {
                    throw new Core.Exceptions.ValidationException("User ID is required");
                }

                var workouts = await _context.Workouts
                    .Where(w => w.UserId == userId)
                    .AsNoTracking()
                    .OrderByDescending(w => w.WorkoutDate)
                    .ToListAsync();

                return workouts;
            }
            catch (Exception ex) when (ex is not AppException)
            {
                _logger.LogError(ex, "Failed to get workouts for user {UserId}", userId);
                throw new DataAccessException($"Failed to get user workouts: {ex.Message}");
            }
        }

        public async Task<Workout> GetAsync(string id)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(id))
                {
                    throw new Core.Exceptions.ValidationException("Workout ID is required");
                }

                var workout = await _context.Workouts
                    .AsNoTracking()
                    .FirstOrDefaultAsync(w => w.Id == id);

                return workout
                    ?? throw new NotFoundException("Workout", id);
            }
            catch (Exception ex) when (ex is not AppException)
            {
                _logger.LogError(ex, "Failed to get workout {WorkoutId}", id);
                throw new DataAccessException($"Failed to get workout: {ex.Message}");
            }
        }

        public async Task<Workout> AddAsync(Workout workout)
        {
            try
            {
                if (workout == null)
                {
                    throw new Core.Exceptions.ValidationException("Workout cannot be null");
                }

                if (string.IsNullOrWhiteSpace(workout.Id))
                {
                    throw new Core.Exceptions.ValidationException("Workout ID is required");
                }

                if (await ExistsAsync(workout.Id))
                {
                    throw new ConflictException($"Workout with ID '{workout.Id}' already exists");
                }

                await _context.Workouts.AddAsync(workout);
                await _context.SaveChangesAsync();

                _logger.LogInformation("Workout {WorkoutId} added successfully", workout.Id);
                return workout;
            }
            catch (DbUpdateException ex)
            {
                _logger.LogError(ex, "Database update error while adding workout {WorkoutId}", workout?.Id);
                throw new DataAccessException($"Failed to add workout to database: {ex.InnerException?.Message ?? ex.Message}");
            }
            catch (Exception ex) when (ex is not AppException)
            {
                _logger.LogError(ex, "Failed to add workout {WorkoutId}", workout?.Id);
                throw new DataAccessException($"Failed to add workout: {ex.Message}");
            }
        }

        public async Task<Workout> UpdateAsync(Workout workout)
        {
            try
            {
                if (workout == null)
                {
                    throw new Core.Exceptions.ValidationException("Workout cannot be null");
                }

                if (string.IsNullOrWhiteSpace(workout.Id))
                {
                    throw new Core.Exceptions.ValidationException("Workout ID is required");
                }

                var existingWorkout = await _context.Workouts
                    .FirstOrDefaultAsync(w => w.Id == workout.Id);

                if (existingWorkout == null)
                {
                    throw new NotFoundException("Workout", workout.Id);
                }

                // Temporarily: updating photos in the Workout is not possible
                workout.ProgressPhotos = existingWorkout.ProgressPhotos;

                _context.Entry(existingWorkout).CurrentValues.SetValues(workout);
                await _context.SaveChangesAsync();

                _logger.LogInformation("Workout {WorkoutId} updated successfully", workout.Id);
                return existingWorkout;
            }
            catch (DbUpdateException ex)
            {
                _logger.LogError(ex, "Database update error while updating workout {WorkoutId}", workout?.Id);
                throw new DataAccessException($"Failed to update workout in database: {ex.InnerException?.Message ?? ex.Message}");
            }
            catch (Exception ex) when (ex is not AppException)
            {
                _logger.LogError(ex, "Failed to update workout {WorkoutId}", workout?.Id);
                throw new DataAccessException($"Failed to update workout: {ex.Message}");
            }
        }

        public async Task DeleteAsync(string id)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(id))
                {
                    throw new Core.Exceptions.ValidationException("Workout ID is required");
                }

                var entity = await _context.Workouts.FindAsync(id);
                if (entity == null)
                {
                    throw new NotFoundException("Workout", id);
                }

                _context.Workouts.Remove(entity);
                await _context.SaveChangesAsync();

                _logger.LogInformation("Workout {WorkoutId} deleted successfully", id);
            }
            catch (DbUpdateException ex)
            {
                _logger.LogError(ex, "Database update error while deleting workout {WorkoutId}", id);
                throw new DataAccessException($"Failed to delete workout from database: {ex.InnerException?.Message ?? ex.Message}");
            }
            catch (Exception ex) when (ex is not AppException)
            {
                _logger.LogError(ex, "Failed to delete workout {WorkoutId}", id);
                throw new DataAccessException($"Failed to delete workout: {ex.Message}");
            }
        }

        private async Task<bool> ExistsAsync(string id)
        {
            if (string.IsNullOrWhiteSpace(id))
            {
                return false;
            }

            return await _context.Workouts
                .AsNoTracking()
                .AnyAsync(w => w.Id == id);
        }
    }
}
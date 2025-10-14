using FitnessTracker.Core.Entities;
using FitnessTracker.Core.Interfaces.Repositories;
using FitnessTracker.Infrastructure.Data;
using FitnessTracker.Shared.DTOs;
using Microsoft.EntityFrameworkCore;

namespace FitnessTracker.Infrastructure.Repositories
{
    public class WorkoutRepository : IWorkoutRepository
    {
        private readonly ApplicationDbContext _context;

        public WorkoutRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<Result<IEnumerable<Workout>>> GetUserWorkoutsAsync(string userId)
        {
            try
            {
                IEnumerable<Workout> workouts = await _context.Workouts
                    .Where(w => w.UserId == userId)
                    .AsNoTracking()
                    .OrderByDescending(w => w.WorkoutDate)
                    .ToListAsync();

                return Result<IEnumerable<Workout>>.Success(workouts);
            }
            catch (Exception ex)
            {
                return Result<IEnumerable<Workout>>.Failure($"Failed to get user workouts: {ex.Message}");
            }
        }

        public async Task<Result<Workout>> GetAsync(string id)
        {
            try
            {
                var workout = await _context.Workouts
                    .AsNoTracking()
                    .FirstOrDefaultAsync(w => w.Id == id);

                if (workout == null)
                    return Result<Workout>.Failure("Workout not found");

                return Result<Workout>.Success(workout);
            }
            catch (Exception ex)
            {
                return Result<Workout>.Failure($"Failed to get workout: {ex.Message}");
            }
        }

        public async Task<Result<Workout>> AddAsync(Workout workout)
        {
            try
            {
                if (await ExistsAsync(workout.Id))
                {
                    return Result<Workout>.Failure("Workout with this ID already exists");
                }

                await _context.Workouts.AddAsync(workout);
                await _context.SaveChangesAsync();
                return Result<Workout>.Success(workout);
            }
            catch (Exception ex)
            {
                return Result<Workout>.Failure($"Failed to add workout: {ex.Message}");
            }
        }

        public async Task<Result<Workout>> UpdateAsync(Workout workout)
        {
            try
            {
                var existingWorkout = await _context.Workouts.FindAsync(workout.Id);
                if (existingWorkout == null)
                {
                    return Result<Workout>.Failure("Workout not found for update");
                }

                //Temporarily: updating photos in the Workout is not possible
                workout.ProgressPhotos = existingWorkout.ProgressPhotos;

                _context.Entry(existingWorkout).CurrentValues.SetValues(workout);
                await _context.SaveChangesAsync();
                return Result<Workout>.Success(existingWorkout);
            }
            catch (Exception ex)
            {
                return Result<Workout>.Failure($"Failed to update workout: {ex.Message}");
            }
        }

        public async Task<Result<bool>> DeleteAsync(string id)
        {
            try
            {
                var entity = await _context.Workouts.FindAsync(id);
                if (entity == null)
                {
                    return Result<bool>.Failure("Workout not found for deletion");
                }

                _context.Workouts.Remove(entity);
                await _context.SaveChangesAsync();
                return Result<bool>.Success(true);
            }
            catch (Exception ex)
            {
                return Result<bool>.Failure($"Failed to delete workout: {ex.Message}");
            }
        }

        private async Task<bool> ExistsAsync(string id)
        {
            return await _context.Workouts
                .AsNoTracking()
                .AnyAsync(w => w.Id == id);
        }
    }
}

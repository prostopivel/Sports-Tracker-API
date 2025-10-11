using FitnessTracker.Core.Entities;
using FitnessTracker.Core.Interfaces.Repositories;
using FitnessTracker.Infrastructure.Data;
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

        public async Task<IEnumerable<Workout>> GetUserWorkoutsAsync(string userId)
        {
            return await _context.Workouts
                .Where(w => w.UserId == userId)
                .AsNoTracking()
                .OrderByDescending(w => w.WorkoutDate)
                .ToListAsync();
        }

        public async Task<Workout?> GetAsync(string id)
        {
            return await _context.Workouts
                .AsNoTracking()
                .FirstOrDefaultAsync(w => w.Id == id);
        }

        public async Task<Workout?> GetWithExercisesAsync(string id)
        {
            return await _context.Workouts
                .AsNoTracking()
                .FirstOrDefaultAsync(w => w.Id == id);
        }

        public async Task AddAsync(Workout workout)
        {
            await _context.Workouts.AddAsync(workout);
            await _context.SaveChangesAsync();
        }

        public async Task<bool> UpdateAsync(Workout workout)
        {
            var existingWorkout = await _context.Workouts.FindAsync(workout.Id);
            if (existingWorkout == null)
            {
                return false;
            }

            _context.Entry(existingWorkout).CurrentValues.SetValues(workout);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteAsync(string id)
        {
            var entity = await _context.Workouts.FindAsync(id);
            if (entity == null)
            {
                return false;
            }

            _context.Workouts.Remove(entity);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> ExistsAsync(string id)
        {
            return await _context.Workouts
                .AsNoTracking()
                .AnyAsync(w => w.Id == id);
        }
    }
}

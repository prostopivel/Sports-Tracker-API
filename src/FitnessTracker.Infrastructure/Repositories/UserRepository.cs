using FitnessTracker.Core.Entities;
using FitnessTracker.Core.Exceptions;
using FitnessTracker.Core.Interfaces.Repositories;
using FitnessTracker.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace FitnessTracker.Infrastructure.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<WorkoutRepository> _logger;

        public UserRepository(ApplicationDbContext context,
            ILogger<WorkoutRepository> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<User> GetByEmailAsync(string email)
        {
            try
            {
                var user = await _context.Users
                    .AsNoTracking()
                    .FirstOrDefaultAsync(user => user.Email == email);

                return user
                    ?? throw new NotFoundException("User", email);
            }
            catch (Exception ex) when (ex is not AppException)
            {
                _logger.LogError(ex, "Failed to get user {Email}", email);
                throw new DataAccessException($"Failed to get user: {ex.Message}");
            }
        }

        public async Task AddAsync(User user)
        {
            try
            {
                await _context.Users.AddAsync(user);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException ex)
            {
                _logger.LogError(ex, "Database update error while adding user {UserId}", user?.Id);
                throw new DataAccessException($"Failed to add user to database: {ex.InnerException?.Message ?? ex.Message}");
            }
            catch (Exception ex) when (ex is not AppException)
            {
                _logger.LogError(ex, "Failed to add user {UserId}", user?.Id);
                throw new DataAccessException($"Failed to add user: {ex.Message}");
            }
        }

        public async Task<bool> IsEmailUniqueAsync(string email)
        {
            return !await _context.Users
                .AsNoTracking()
                .AnyAsync(user => user.Email == email);
        }
    }
}

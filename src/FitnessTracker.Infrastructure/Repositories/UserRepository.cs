using FitnessTracker.Core.Entities;
using FitnessTracker.Core.Exceptions;
using FitnessTracker.Core.Interfaces.Repositories;
using FitnessTracker.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace FitnessTracker.Infrastructure.Repositories
{
    /// <summary>
    /// Repository for managing User entities in the database.
    /// Implements <see cref="IUserRepository"/> to provide data access operations for users.
    /// </summary>
    public class UserRepository : IUserRepository
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<WorkoutRepository> _logger;

        /// <summary>
        /// Initializes a new instance of the <see cref="UserRepository"/> class.
        /// </summary>
        public UserRepository(ApplicationDbContext context,
            ILogger<WorkoutRepository> logger)
        {
            _context = context;
            _logger = logger;
        }

        /// <summary>
        /// Retrieves a user by their email address.
        /// Uses AsNoTracking for read-only operations.
        /// </summary>
        /// <returns>The user entity if found.</returns>
        /// <exception cref="UnauthorizedException"/>
        /// <exception cref="DataAccessException"/>
        public async Task<User> GetByEmailAsync(string email,
            CancellationToken cancellationToken = default)
        {
            try
            {
                var user = await _context.Users
                    .AsNoTracking()
                    .FirstOrDefaultAsync(user => user.Email == email, cancellationToken);

                return user
                    ?? throw new UnauthorizedException($"User with email '{email}' not found");
            }
            catch (AppException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to get user {Email}", email);
                throw new DataAccessException($"Failed to get user: {ex.Message}");
            }
        }

        /// <summary>
        /// Adds a new user to the database.
        /// </summary>
        /// <exception cref="DataAccessException"/>
        public async Task AddAsync(User user,
            CancellationToken cancellationToken = default)
        {
            try
            {
                await _context.Users.AddAsync(user, cancellationToken);
                await _context.SaveChangesAsync(cancellationToken);
            }
            catch (AppException)
            {
                throw;
            }
            catch (DbUpdateException ex)
            {
                _logger.LogError(ex, "Database update error while adding user {UserId}", user?.Id);
                throw new DataAccessException($"Failed to add user to database: {ex.InnerException?.Message ?? ex.Message}");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to add user {UserId}", user?.Id);
                throw new DataAccessException($"Failed to add user: {ex.Message}");
            }
        }

        /// <summary>
        /// Checks if an email address is unique in the database.
        /// Uses AsNoTracking for efficient existence checks.
        /// </summary>
        /// <returns>True if email is unique, false if already exists.</returns>
        public async Task<bool> IsEmailUniqueAsync(string email,
            CancellationToken cancellationToken = default)
        {
            return !await _context.Users
                .AsNoTracking()
                .AnyAsync(user => user.Email == email, cancellationToken);
        }
    }
}
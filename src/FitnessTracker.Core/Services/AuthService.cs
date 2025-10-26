using FitnessTracker.Core.Entities;
using FitnessTracker.Core.Exceptions;
using FitnessTracker.Core.Interfaces.Repositories;
using FitnessTracker.Core.Interfaces.Services;

namespace FitnessTracker.Core.Services
{
    /// <summary>
    /// Service for handling user authentication and registration operations.
    /// Implements <see cref="IAuthService"/> to provide user identity management.
    /// </summary>
    public class AuthService : IAuthService
    {
        private readonly IUserRepository _userRepository;
        private readonly IJwtService _jwtService;
        private readonly IPasswordHasher _passwordHasher;

        /// <summary>
        /// Initializes a new instance of the <see cref="AuthService"/> class.
        /// </summary>
        public AuthService(
            IUserRepository userRepository,
            IJwtService jwtService,
            IPasswordHasher passwordHasher)
        {
            _userRepository = userRepository;
            _jwtService = jwtService;
            _passwordHasher = passwordHasher;
        }

        /// <summary>
        /// Authenticates a user with email and password credentials.
        /// Verifies user existence and password validity, then generates a JWT token.
        /// </summary>
        /// <returns>A JWT token for the authenticated user.</returns>
        /// <exception cref="UnauthorizedException"/>
        public async Task<string> LoginAsync(string email,
            string password,
            CancellationToken cancellationToken = default)
        {
            var user = await _userRepository.GetByEmailAsync(email, cancellationToken);
            if (user == null || !_passwordHasher.VerifyPassword(password, user.PasswordHash))
            {
                throw new UnauthorizedException("Invalid credentials");
            }

            return _jwtService.GenerateToken(user);
        }

        /// <summary>
        /// Registers a new user with the provided credentials.
        /// Validates email uniqueness, hashes password, creates user, and generates JWT token.
        /// </summary>
        /// <returns>A JWT token for the newly registered user.</returns>
        /// <exception cref="ConflictException"/>
        public async Task<string> RegisterAsync(string username,
            string email,
            string password,
            CancellationToken cancellationToken = default)
        {
            if (!await _userRepository.IsEmailUniqueAsync(email, cancellationToken))
            {
                throw new ConflictException("User with this email already exists");
            }

            var passwordHash = _passwordHasher.HashPassword(password);
            var user = new User()
            {
                CreatedAt = DateTime.UtcNow,
                Username = username,
                Email = email,
                PasswordHash = passwordHash,
            };

            await _userRepository.AddAsync(user, cancellationToken);

            return _jwtService.GenerateToken(user);
        }
    }
}
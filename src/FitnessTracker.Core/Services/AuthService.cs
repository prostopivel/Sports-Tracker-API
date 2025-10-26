using FitnessTracker.Core.Entities;
using FitnessTracker.Core.Exceptions;
using FitnessTracker.Core.Interfaces.Repositories;
using FitnessTracker.Core.Interfaces.Services;

namespace FitnessTracker.Core.Services
{
    public class AuthService : IAuthService
    {
        private readonly IUserRepository _userRepository;
        private readonly IJwtService _jwtService;
        private readonly IPasswordHasher _passwordHasher;

        public AuthService(
            IUserRepository userRepository,
            IJwtService jwtService,
            IPasswordHasher passwordHasher)
        {
            _userRepository = userRepository;
            _jwtService = jwtService;
            _passwordHasher = passwordHasher;
        }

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
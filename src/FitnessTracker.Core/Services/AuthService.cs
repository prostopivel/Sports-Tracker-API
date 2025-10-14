using FitnessTracker.Core.Entities;
using FitnessTracker.Core.Interfaces.Repositories;
using FitnessTracker.Core.Interfaces.Services;
using FitnessTracker.Shared.DTOs;

namespace FitnessTracker.Core.Services
{
    public class AuthService : IAuthService
    {
        private readonly IUserRepository _userRepository;
        private readonly IJwtService _jwtService;
        private readonly IPasswordHasher _passwordHasher;

        public AuthService(IUserRepository userRepository, IJwtService jwtService, IPasswordHasher passwordHasher)
        {
            _userRepository = userRepository;
            _jwtService = jwtService;
            _passwordHasher = passwordHasher;
        }

        public async Task<Result<string>> LoginAsync(string email, string password)
        {
            var user = await _userRepository.GetByEmailAsync(email);
            if (user == null || !_passwordHasher.VerifyPassword(password, user.PasswordHash))
            {
                return Result<string>.Failure("Invalid credentials");
            }

            var token = _jwtService.GenerateToken(user);
            return Result<string>.Success(token);
        }

        public async Task<Result<string>> RegisterAsync(string username, string email, string password)
        {
            if (!await _userRepository.IsEmailUniqueAsync(email))
            {
                return Result<string>.Failure("User already exists");
            }

            var passworHash = _passwordHasher.HashPassword(password);
            var user = new User()
            {
                CreatedAt = DateTime.UtcNow,
                Username = username,
                Email = email,
                PasswordHash = passworHash,
            };

            await _userRepository.AddAsync(user);

            var token = _jwtService.GenerateToken(user);
            return Result<string>.Success(token);
        }
    }
}

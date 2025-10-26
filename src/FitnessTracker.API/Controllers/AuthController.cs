using FitnessTracker.API.DTOs.Auth;
using FitnessTracker.API.Extensions;
using FitnessTracker.Core.Interfaces.Services;
using FluentValidation;
using Microsoft.AspNetCore.Mvc;

namespace FitnessTracker.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : BaseApiController
    {
        private readonly IAuthService _authService;
        private readonly IValidator<RegisterRequestDto> _registerValidator;
        private readonly IValidator<LoginRequestDto> _loginValidator;

        public AuthController(IAuthService authService,
            IValidator<RegisterRequestDto> registerValidator,
            IValidator<LoginRequestDto> loginValidator)
        {
            _authService = authService;
            _registerValidator = registerValidator;
            _loginValidator = loginValidator;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterRequestDto request,
            CancellationToken cancellationToken)
        {
            await _registerValidator.ValidateRequestAsync(request, cancellationToken);

            var result = await _authService.RegisterAsync(
                request.Username,
                request.Email,
                request.Password,
                cancellationToken);

            return Ok(result);
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequestDto request,
            CancellationToken cancellationToken)
        {
            await _loginValidator.ValidateRequestAsync(request, cancellationToken);

            var result = await _authService.LoginAsync(
                request.Email,
                request.Password,
                cancellationToken);

            return Ok(result);
        }
    }
}

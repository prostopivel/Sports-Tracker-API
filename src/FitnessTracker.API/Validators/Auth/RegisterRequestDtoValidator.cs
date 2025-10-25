using FitnessTracker.API.DTOs.Auth;
using FluentValidation;

namespace FitnessTracker.API.Validators.Auth
{
    public class RegisterRequestDtoValidator : AbstractValidator<RegisterRequestDto>
    {
        private const int MIN_USERNAME_LENGTH = 3;
        private const int MAX_USERNAME_LENGTH = 50;
        private const int MAX_EMAIL_LENGTH = 100;
        private const int MIN_PASSWORD_LENGTH = 3;

        public RegisterRequestDtoValidator()
        {
            RuleFor(x => x.Username)
                .NotEmpty().WithMessage("Username is required")
                .Length(MIN_USERNAME_LENGTH, MAX_USERNAME_LENGTH)
                    .WithMessage($"Username must be between {MIN_USERNAME_LENGTH} and {MAX_USERNAME_LENGTH} characters");

            RuleFor(x => x.Email)
                .NotEmpty().WithMessage("Email is required")
                .EmailAddress().WithMessage("Invalid email format")
                .MaximumLength(MAX_EMAIL_LENGTH)
                    .WithMessage($"Email cannot exceed {MAX_EMAIL_LENGTH} characters");

            RuleFor(x => x.Password)
                .NotEmpty().WithMessage("Password is required")
                .MinimumLength(MIN_PASSWORD_LENGTH)
                    .WithMessage($"Password must be at least {MIN_PASSWORD_LENGTH} characters")
                .Matches(@"[A-Z]").WithMessage("Password must contain at least one uppercase letter")
                .Matches(@"[a-z]").WithMessage("Password must contain at least one lowercase letter")
                .Matches(@"\d").WithMessage("Password must contain at least one number");
        }
    }
}

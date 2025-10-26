using FitnessTracker.API.DTOs.Auth;
using FluentValidation;

namespace FitnessTracker.API.Validators.Auth
{
    /// <summary>
    /// Validator for <see cref="LoginRequestDto"/> objects using FluentValidation.
    /// Defines validation rules for user login operations including email format and password presence.
    /// </summary>
    public class LoginRequestDtoValidator : AbstractValidator<LoginRequestDto>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="LoginRequestDtoValidator"/> class.
        /// Configures validation rules for user login credentials including email validity and password requirement.
        /// </summary>
        public LoginRequestDtoValidator()
        {
            RuleFor(x => x.Email)
                .NotEmpty().WithMessage("Email is required")
                .EmailAddress().WithMessage("Invalid email format");

            RuleFor(x => x.Password)
                .NotEmpty().WithMessage("Password is required");
        }
    }
}
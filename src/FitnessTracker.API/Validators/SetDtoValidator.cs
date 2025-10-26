using FitnessTracker.Application.DTOs;
using FluentValidation;

namespace FitnessTracker.API.Validators
{
    /// <summary>
    /// Validator for <see cref="SetDto"/> objects using FluentValidation.
    /// Defines validation rules for exercise set data including repetitions and weight.
    /// </summary>
    public class SetDtoValidator : AbstractValidator<SetDto>
    {
        private const int MIN_REPS = 0;
        private const int MIN_WEIGHT = 0;

        /// <summary>
        /// Initializes a new instance of the <see cref="SetDtoValidator"/> class.
        /// Configures validation rules for set data including reps and weight constraints.
        /// </summary>
        public SetDtoValidator()
        {
            RuleFor(x => x.Reps)
                .NotEmpty().WithMessage("Reps is required")
                .GreaterThan(MIN_REPS)
                    .WithMessage($"Reps must be more than {MIN_REPS}");

            RuleFor(x => x.Weight)
                .NotEmpty().WithMessage("Weight is required")
                .GreaterThan(MIN_WEIGHT)
                    .WithMessage($"Weight must be more than {MIN_WEIGHT}");
        }
    }
}
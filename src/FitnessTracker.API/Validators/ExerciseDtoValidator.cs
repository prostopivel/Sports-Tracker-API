using FitnessTracker.Application.DTOs;
using FluentValidation;

namespace FitnessTracker.API.Validators
{
    /// <summary>
    /// Validator for <see cref="ExerciseDto"/> objects using FluentValidation.
    /// Defines validation rules for exercise data including name constraints and set collection validation.
    /// </summary>
    public class ExerciseDtoValidator : AbstractValidator<ExerciseDto>
    {
        private const int MIN_NAME_LENGTH = 3;
        private const int MAX_NAME_LENGTH = 50;

        /// <summary>
        /// Initializes a new instance of the <see cref="ExerciseDtoValidator"/> class.
        /// Configures validation rules for exercise data including name validation and nested set validation.
        /// </summary>
        public ExerciseDtoValidator()
        {
            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("Name is required")
                .Length(MIN_NAME_LENGTH, MAX_NAME_LENGTH)
                    .WithMessage($"Name must be between {MIN_NAME_LENGTH} and {MAX_NAME_LENGTH} characters");

            RuleFor(x => x.Sets)
                .NotNull().WithMessage("Sets is required");
            RuleForEach(x => x.Sets)
                .NotNull().WithMessage("Set is required")
                .SetValidator(new SetDtoValidator());
        }
    }
}
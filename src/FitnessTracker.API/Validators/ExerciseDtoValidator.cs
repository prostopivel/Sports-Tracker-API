using FitnessTracker.Application.DTOs;
using FluentValidation;

namespace FitnessTracker.API.Validators
{
    public class ExerciseDtoValidator : AbstractValidator<ExerciseDto>
    {
        private const int MIN_NAME_LENGTH = 3;
        private const int MAX_NAME_LENGTH = 50;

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

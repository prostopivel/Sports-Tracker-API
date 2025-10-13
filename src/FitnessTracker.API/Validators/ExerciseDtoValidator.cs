using FitnessTracker.API.DTOs;
using FluentValidation;

namespace FitnessTracker.API.Validators
{
    public class ExerciseDtoValidator : AbstractValidator<ExerciseDto>
    {
        public ExerciseDtoValidator()
        {
            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("Name is required")
                .Length(3, 50).WithMessage("Name must be between 3 and 50 characters");

            RuleFor(x => x.Sets)
                .NotNull().WithMessage("Sets is required");
            RuleForEach(x => x.Sets)
                .NotNull().WithMessage("Set is required")
                .SetValidator(new SetDtoValidator());
        }
    }
}

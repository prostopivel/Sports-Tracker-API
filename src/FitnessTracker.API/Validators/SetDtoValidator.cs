using FitnessTracker.API.DTOs;
using FluentValidation;

namespace FitnessTracker.API.Validators
{
    public class SetDtoValidator : AbstractValidator<SetDto>
    {
        public SetDtoValidator()
        {
            RuleFor(x => x.Reps)
                .NotEmpty().WithMessage("Reps is required")
                .GreaterThan(0).WithMessage("Reps must be more than 0");

            RuleFor(x => x.Weight)
                .NotEmpty().WithMessage("Weight is required")
                .GreaterThan(0).WithMessage("Weight must be more than 0");
        }
    }
}

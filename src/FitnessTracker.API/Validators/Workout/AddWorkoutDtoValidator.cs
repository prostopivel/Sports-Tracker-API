using FitnessTracker.API.DTOs.Requests.Workout;
using FluentValidation;

namespace FitnessTracker.API.Validators.Workout
{
    public class AddWorkoutDtoValidator : AbstractValidator<AddWorkoutDto>
    {
        public AddWorkoutDtoValidator()
        {
            RuleFor(x => x.Title)
                .NotEmpty().WithMessage("Title is required")
                .Length(3, 50).WithMessage("Title must be between 3 and 50 characters");

            RuleFor(x => x.Type)
                .IsInEnum().WithMessage("Type must be WorkoutType");

            RuleFor(x => x.Exercises)
                .NotNull().WithMessage("Exercises is required");
            RuleForEach(x => x.Exercises)
                .NotNull().WithMessage("Exercise is required")
                .SetValidator(new ExerciseDtoValidator());

            RuleFor(x => x.Duration)
                .NotEmpty().WithMessage("Duration is required")
                .GreaterThan(TimeSpan.Zero).WithMessage("Duration must be grater than 0");

            RuleFor(x => x.CaloriesBurned)
                .NotEmpty().WithMessage("CaloriesBurned is required")
                .GreaterThan(0).WithMessage("CaloriesBurned must be grater than 0");

            RuleFor(x => x.ProgressPhotos)
                .NotNull().WithMessage("ProgressPhotos is required");

            RuleFor(x => x.WorkoutDate)
                .NotEmpty().WithMessage("WorkoutDate is required")
                .LessThanOrEqualTo(DateTime.UtcNow).WithMessage("WorkoutDate must be less than now");
        }
    }
}

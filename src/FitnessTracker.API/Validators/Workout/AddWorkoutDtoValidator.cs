using FitnessTracker.Application.DTOs;
using FluentValidation;

namespace FitnessTracker.API.Validators.Workout
{
    /// <summary>
    /// Validator for <see cref="AddWorkoutDto"/> objects using FluentValidation.
    /// Defines comprehensive validation rules for workout creation operations including progress photos and temporal constraints.
    /// </summary>
    public class AddWorkoutDtoValidator : AbstractValidator<AddWorkoutDto>
    {
        private const int MIN_TITLE_LENGTH = 3;
        private const int MAX_TITLE_LENGTH = 50;
        private const int MIN_CALORIES_BURNED = 0;
        private readonly TimeSpan MinDuration = TimeSpan.FromMinutes(1);

        /// <summary>
        /// Initializes a new instance of the <see cref="AddWorkoutDtoValidator"/> class.
        /// Configures validation rules for workout creation data including progress photos, exercises, and fitness metrics.
        /// </summary>
        public AddWorkoutDtoValidator()
        {
            RuleFor(x => x.Title)
                .NotEmpty().WithMessage("Title is required")
                .Length(MIN_TITLE_LENGTH, MAX_TITLE_LENGTH)
                    .WithMessage($"Title must be between {MIN_TITLE_LENGTH} and {MAX_TITLE_LENGTH} characters");

            RuleFor(x => x.Type)
                .IsInEnum().WithMessage("Type must be WorkoutType");

            RuleFor(x => x.Exercises)
                .NotNull().WithMessage("Exercises is required");
            RuleForEach(x => x.Exercises)
                .NotNull().WithMessage("Exercise is required")
                .SetValidator(new ExerciseDtoValidator());

            RuleFor(x => x.Duration)
                .NotEmpty().WithMessage("Duration is required")
                .GreaterThanOrEqualTo(MinDuration)
                    .WithMessage($"Duration must be greater than or equal to {MinDuration}");

            RuleFor(x => x.CaloriesBurned)
                .NotEmpty().WithMessage("CaloriesBurned is required")
                .GreaterThan(MIN_CALORIES_BURNED)
                    .WithMessage($"CaloriesBurned must be greater than {MIN_CALORIES_BURNED}");

            RuleFor(x => x.ProgressPhotos)
                .NotNull().WithMessage("ProgressPhotos is required");

            RuleFor(x => x.WorkoutDate)
                .NotEmpty().WithMessage("WorkoutDate is required")
                .LessThanOrEqualTo(DateTime.UtcNow).WithMessage("WorkoutDate must be less than or equal to current time");
        }
    }
}
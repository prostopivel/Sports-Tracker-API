using FitnessTracker.Core.Entities.Enums;

namespace FitnessTracker.Application.DTOs
{
    public record UpdateWorkoutDto(
        string Id,
        string UserId,
        string Title,
        WorkoutType Type,
        List<ExerciseDto> Exercises,
        TimeSpan Duration,
        int CaloriesBurned,
        DateTime WorkoutDate);
}

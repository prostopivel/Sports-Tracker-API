using FitnessTracker.Core.Entities.Enums;

namespace FitnessTracker.API.DTOs.Responses.Workout
{
    public record GetWorkoutDto(
        string Title,
        WorkoutType Type,
        List<ExerciseDto> Exercises,
        TimeSpan Duration,
        int CaloriesBurned,
        List<string> ProgressPhotos,
        DateTime WorkoutDate);
}

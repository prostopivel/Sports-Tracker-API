using FitnessTracker.Core.Entities.Enums;

namespace FitnessTracker.API.DTOs.Requests.Workout
{
    public record AddWorkoutDto(
        string Title,
        WorkoutType Type,
        List<ExerciseDto> Exercises,
        TimeSpan Duration,
        int CaloriesBurned,
        List<string> ProgressPhotos,
        DateTime WorkoutDate);
}

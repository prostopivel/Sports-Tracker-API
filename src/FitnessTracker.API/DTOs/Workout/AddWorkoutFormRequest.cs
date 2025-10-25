using FitnessTracker.Core.Entities.Enums;

namespace FitnessTracker.API.DTOs.Workout
{
    public record AddWorkoutFormRequest(
        string Title,
        WorkoutType Type,
        string ExercisesJson,
        string Duration,
        int CaloriesBurned,
        DateTime WorkoutDate,
        List<IFormFile> ProgressPhotos);
}

using FitnessTracker.Core.Entities.Enums;

namespace FitnessTracker.API.DTOs.Requests.Workout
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

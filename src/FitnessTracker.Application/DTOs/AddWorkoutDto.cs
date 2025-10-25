using FitnessTracker.Core.Entities.Enums;
using Microsoft.AspNetCore.Http;

namespace FitnessTracker.Application.DTOs
{
    public record AddWorkoutDto(
        string Title,
        WorkoutType Type,
        List<ExerciseDto> Exercises,
        TimeSpan Duration,
        int CaloriesBurned,
        List<IFormFile> ProgressPhotos,
        DateTime WorkoutDate);
}

using FitnessTracker.API.DTOs;
using FitnessTracker.API.DTOs.Requests.Workout;
using System.Text.Json;

namespace FitnessTracker.API.Extensions
{
    public static class AddWorkoutFormRequestExtensions
    {
        private static readonly JsonSerializerOptions _jsonOptions;

        static AddWorkoutFormRequestExtensions()
        {
            _jsonOptions = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true,
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase
            };
        }

        public static AddWorkoutDto ConvertToAddWorkoutDto(this AddWorkoutFormRequest formRequest)
        {
            if (formRequest == null)
            {
                throw new Core.Exceptions.ValidationException("Request cannot be empty");
            }

            List<ExerciseDto> exercises;

            try
            {
                exercises = JsonSerializer.Deserialize<List<ExerciseDto>>(
                    formRequest.ExercisesJson, _jsonOptions) ?? [];
            }
            catch (JsonException ex)
            {
                throw new Core.Exceptions.ValidationException($"Invalid ExercisesJson format: {ex.Message}");
            }

            if (exercises.Count == 0)
            {
                throw new Core.Exceptions.ValidationException("Exercises cannot be empty");
            }

            if (!TimeSpan.TryParse(formRequest.Duration, out var duration))
            {
                throw new Core.Exceptions.ValidationException("Invalid duration format");
            }

            var addWorkoutDto = new AddWorkoutDto(
                formRequest.Title,
                formRequest.Type,
                exercises,
                duration,
                formRequest.CaloriesBurned,
                formRequest.ProgressPhotos,
                formRequest.WorkoutDate
            );

            return addWorkoutDto;
        }
    }
}

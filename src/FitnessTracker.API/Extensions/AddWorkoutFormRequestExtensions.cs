using FitnessTracker.Application.DTOs;
using System.Text.Json;
using FitnessTracker.API.DTOs.Workout;

namespace FitnessTracker.API.Extensions
{
    /// <summary>
    /// Extension methods for <see cref="AddWorkoutFormRequest"/> to convert form data to application DTOs.
    /// Handles JSON deserialization and validation for complex form data containing workout information.
    /// </summary>
    public static class AddWorkoutFormRequestExtensions
    {
        private static readonly JsonSerializerOptions _jsonOptions;

        /// <summary>
        /// Static constructor that initializes JSON serialization options.
        /// </summary>
        static AddWorkoutFormRequestExtensions()
        {
            _jsonOptions = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true,
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase
            };
        }

        /// <summary>
        /// Converts an <see cref="AddWorkoutFormRequest"/> to an <see cref="AddWorkoutDto"/>.
        /// Performs JSON deserialization of exercises and validation of form data.
        /// </summary>
        /// <returns>A validated <see cref="AddWorkoutDto"/> ready for application processing.</returns>
        /// <exception cref="Core.Exceptions.ValidationException"/>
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
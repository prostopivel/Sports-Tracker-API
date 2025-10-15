using FitnessTracker.API.DTOs.Requests.Workout;
using FitnessTracker.Core.Entities;
using FitnessTracker.IntegrationTests.Utilities;

namespace FitnessTracker.IntegrationTests.Helpers
{
    public static class TestDataFactory
    {
        public static Workout CreateTestWorkout(string userId, string? id = null)
        {
            return new Workout
            {
                Id = id ?? Guid.NewGuid().ToString(),
                UserId = userId,
                CreatedAt = TestConstants.Workouts.Workout1.TestCreatedAt,
                Title = TestConstants.Workouts.Workout1.TestTitle,
                Type = TestConstants.Workouts.Workout1.TestType,
                Exercises = TestConstants.Workouts.Workout1.TestExercise,
                Duration = TestConstants.Workouts.Workout1.TestDuration,
                CaloriesBurned = TestConstants.Workouts.Workout1.TestCaloriesBurned,
                ProgressPhotos = [.. TestConstants.Workouts.Workout1.TestProgressPhotos.Select(f => f.FileName)],
                WorkoutDate = TestConstants.Workouts.Workout1.TestWorkoutDate
            };
        }

        public static User CreateTestUser(string? email = null)
        {
            return new User
            {
                Id = Guid.NewGuid().ToString(),
                Username = TestConstants.Users.TestUsername,
                Email = email ?? TestConstants.Users.TestEmail,
                PasswordHash = TestConstants.Users.TestPassword,
                CreatedAt = TestConstants.Users.TestCreatedAt
            };
        }
    }
}

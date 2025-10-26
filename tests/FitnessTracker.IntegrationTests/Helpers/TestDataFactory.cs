using FitnessTracker.API.DTOs.Auth;
using FitnessTracker.Core.Entities;
using FitnessTracker.IntegrationTests.Utilities;

namespace FitnessTracker.IntegrationTests.Helpers
{
    internal static class TestDataFactory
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

        public static Workout CreateTestWorkout2(string userId, string? id = null)
        {
            return new Workout
            {
                Id = id ?? Guid.NewGuid().ToString(),
                UserId = userId,
                CreatedAt = TestConstants.Workouts.Workout2.TestCreatedAt,
                Title = TestConstants.Workouts.Workout2.TestTitle,
                Type = TestConstants.Workouts.Workout2.TestType,
                Exercises = TestConstants.Workouts.Workout2.TestExercise,
                Duration = TestConstants.Workouts.Workout2.TestDuration,
                CaloriesBurned = TestConstants.Workouts.Workout2.TestCaloriesBurned,
                ProgressPhotos = [.. TestConstants.Workouts.Workout2.TestProgressPhotos.Select(f => f.FileName)],
                WorkoutDate = TestConstants.Workouts.Workout2.TestWorkoutDate
            };
        }

        public static Workout CreateTestWorkout3(string userId, string? id = null)
        {
            return new Workout
            {
                Id = id ?? Guid.NewGuid().ToString(),
                UserId = userId,
                CreatedAt = TestConstants.Workouts.Workout3.TestCreatedAt,
                Title = TestConstants.Workouts.Workout3.TestTitle,
                Type = TestConstants.Workouts.Workout3.TestType,
                Exercises = TestConstants.Workouts.Workout3.TestExercise,
                Duration = TestConstants.Workouts.Workout3.TestDuration,
                CaloriesBurned = TestConstants.Workouts.Workout3.TestCaloriesBurned,
                ProgressPhotos = [.. TestConstants.Workouts.Workout3.TestProgressPhotos.Select(f => f.FileName)],
                WorkoutDate = TestConstants.Workouts.Workout3.TestWorkoutDate
            };
        }

        public static LoginRequestDto CreateTestLoginRequestDto(string uniqueValue)
        {
            var loginRequest = new LoginRequestDto(
                uniqueValue + TestConstants.Users.TestEmail,
                TestConstants.Users.TestPassword + uniqueValue);

            return loginRequest;
        }

        public static RegisterRequestDto CreateTestRegisterRequestDto(string uniqueValue)
        {
            var registerRequest = new RegisterRequestDto(
                TestConstants.Users.TestUsername + uniqueValue,
                uniqueValue + TestConstants.Users.TestEmail,
                TestConstants.Users.TestPassword + uniqueValue);

            return registerRequest;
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

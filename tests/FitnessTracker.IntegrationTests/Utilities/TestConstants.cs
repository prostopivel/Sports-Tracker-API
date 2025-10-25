using FitnessTracker.Application.DTOs;
using FitnessTracker.Core.Entities;
using FitnessTracker.Core.Entities.Enums;
using FitnessTracker.IntegrationTests.Helpers;
using Microsoft.AspNetCore.Http;

namespace FitnessTracker.IntegrationTests.Utilities
{
    public static class TestConstants
    {
        public static class Users
        {
            public const string TestUsername = "testuser";
            public const string TestPassword = "Password123";
            public const string TestEmail = "test@test.com";
            public static readonly DateTime TestCreatedAt = DateTime.UtcNow;
        }

        public static class Workouts
        {
            public static class Workout1
            {
                public const string TestTitle = "Test Workout";
                public const WorkoutType TestType = WorkoutType.Strength;
                public const int TestCaloriesBurned = 400;
                public static readonly DateTime TestCreatedAt = DateTime.UtcNow;
                public static readonly DateTime TestWorkoutDate = DateTime.UtcNow.AddDays(-1);
                public static readonly List<Exercise> TestExercise =
                    [
                        new()
                        {
                            Name = "Bench Press",
                            Sets =
                                [
                                    new() { Reps = 10, Weight = 60 },
                                    new() { Reps = 8, Weight = 70 },
                                    new() { Reps = 6, Weight = 80 }
                                ]
                        },
                        new()
                        {
                            Name = "Squat",
                            Sets =
                                [
                                    new() { Reps = 8, Weight = 100 },
                                    new() { Reps = 6, Weight = 120 }
                                ]
                        }
                    ];
                public static readonly TimeSpan TestDuration = TimeSpan.FromMinutes(60);
                public static List<IFormFile> TestProgressPhotos =>
                    TestFileHelper.CreateTestImageFiles(1);
            }

            public static class Workout2
            {
                public const string TestTitle = "Example Workout";
                public const WorkoutType TestType = WorkoutType.Cardio;
                public const int TestCaloriesBurned = 300;
                public static readonly DateTime TestCreatedAt = DateTime.UtcNow;
                public static readonly DateTime TestWorkoutDate = DateTime.UtcNow.AddDays(-1);
                public static readonly List<Exercise> TestExercise =
                    [
                        new()
                        {
                            Name = "Squat",
                            Sets =
                                [
                                    new() { Reps = 10, Weight = 120 },
                                    new() { Reps = 8, Weight = 140 },
                                    new() { Reps = 8, Weight = 140 }
                                ]
                        }
                    ];
                public static readonly TimeSpan TestDuration = TimeSpan.FromMinutes(40);
                public static List<IFormFile> TestProgressPhotos =>
                    TestFileHelper.CreateTestImageFiles(2);
            }

            public static class WorkoutDto
            {
                public static readonly List<ExerciseDto> TestExercise =
                    [
                        new ExerciseDto(
                            "Bench Press",
                            [
                                new(10, 60),
                                new(8, 70),
                                new(6, 80)
                            ])
                    ];
            }
        }

        public static class Jwt
        {
            public const string TestSecret = "TestSecretKeyThatIsLongEnoughForTesting12345";
            public const string TestIssuer = "test-issuer";
            public const string TestAudience = "test-audience";
        }
    }
}
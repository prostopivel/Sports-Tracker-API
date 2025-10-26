using FitnessTracker.API.DTOs.Workout;
using FitnessTracker.Application.DTOs;
using FitnessTracker.Core.DTOs;
using FitnessTracker.Core.Entities;
using FitnessTracker.Core.Entities.Enums;
using FitnessTracker.IntegrationTests.Helpers;
using FitnessTracker.IntegrationTests.Utilities;
using FluentAssertions;
using System.Net;
using System.Text.Json;
using Xunit;

namespace FitnessTracker.IntegrationTests.Controllers
{
    public class WorkoutsControllerTests : BaseIntegrationTest
    {
        public WorkoutsControllerTests(IntegrationTestWebAppFactory factory)
            : base(factory)
        {
        }

        [Fact]
        public async Task GetUserWorkouts_WhenAuthenticated_ReturnsUserWorkouts()
        {
            // Arrange
            var userId = await RegisterAndLoginAsync(Guid.NewGuid().ToString());

            var workout1 = TestDataFactory.CreateTestWorkout(userId);
            var workout2 = TestDataFactory.CreateTestWorkout2(userId);
            var workout3 = TestDataFactory.CreateTestWorkout3(userId);

            DbContext.Workouts.AddRange(workout1, workout2, workout3);
            await DbContext.SaveChangesAsync();

            // Act
            var response = await Client.GetAsync("/api/workouts");

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.OK);

            var workouts = await DeserializeResponse<List<GetWorkoutDto>>(response);
            workouts.Should().NotBeNull();
            workouts.Should().HaveCount(3);
            workouts[0].Title.Should().Be("Test Workout");
            workouts[1].Title.Should().Be("Example Workout");
            workouts[2].Title.Should().Be("Cool Workout");
        }

        [Fact]
        public async Task GetUserWorkouts_WithPagination_ReturnsFirstPage()
        {
            // Arrange
            var userId = await RegisterAndLoginAsync(Guid.NewGuid().ToString());

            var workout1 = TestDataFactory.CreateTestWorkout(userId);
            var workout2 = TestDataFactory.CreateTestWorkout2(userId);
            var workout3 = TestDataFactory.CreateTestWorkout3(userId);

            DbContext.Workouts.AddRange(workout1, workout2, workout3);
            await DbContext.SaveChangesAsync();

            var queryParams = new AdvancedGetWorkoutDto
            {
                PageNumber = 1,
                PageSize = 2,
                SortingType = SortingType.None,
                Filters = null
            };

            var query = QueryStringBuilder.ToQueryString(queryParams);

            // Act
            var response = await Client.GetAsync($"/api/workouts?{query}");

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.OK);

            var workouts = await DeserializeResponse<List<GetWorkoutDto>>(response);
            workouts.Should().NotBeNull();
            workouts.Should().HaveCount(2);
        }

        [Fact]
        public async Task GetUserWorkouts_WithSortingByCalories_ReturnsSortedWorkouts()
        {
            // Arrange
            var userId = await RegisterAndLoginAsync(Guid.NewGuid().ToString());

            var workout1 = TestDataFactory.CreateTestWorkout(userId);  // 400 CaloriesBurned
            var workout2 = TestDataFactory.CreateTestWorkout2(userId); // 300 CaloriesBurned
            var workout3 = TestDataFactory.CreateTestWorkout3(userId); // 200 CaloriesBurned

            DbContext.Workouts.AddRange(workout1, workout2, workout3);
            await DbContext.SaveChangesAsync();

            var queryParams = new AdvancedGetWorkoutDto
            {
                PageNumber = 1,
                PageSize = 10,
                SortingType = SortingType.CaloriesBurned,
                Filters = null
            };

            var query = QueryStringBuilder.ToQueryString(queryParams);

            // Act
            var response = await Client.GetAsync($"/api/workouts?{query}");

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.OK);

            var workouts = await DeserializeResponse<List<GetWorkoutDto>>(response);
            workouts.Should().NotBeNull();
            workouts.Should().HaveCount(3);

            workouts[0].CaloriesBurned.Should().Be(400); // Workout3
            workouts[1].CaloriesBurned.Should().Be(300); // Workout2
            workouts[2].CaloriesBurned.Should().Be(200); // Workout1
        }

        [Fact]
        public async Task GetUserWorkouts_WithTypeAndDurationFilters_ReturnsFilteredWorkouts()
        {
            // Arrange
            var userId = await RegisterAndLoginAsync(Guid.NewGuid().ToString());

            var workout1 = TestDataFactory.CreateTestWorkout(userId);  // Strength, 45 min
            var workout2 = TestDataFactory.CreateTestWorkout2(userId); // Cardio, 25 min
            var workout3 = TestDataFactory.CreateTestWorkout3(userId); // Strength, 40 min

            DbContext.Workouts.AddRange(workout1, workout2, workout3);
            await DbContext.SaveChangesAsync();

            var queryParams = new AdvancedGetWorkoutDto
            {
                PageNumber = 1,
                PageSize = 10,
                SortingType = SortingType.None,
                Filters = new FiltersDto
                {
                    WorkoutType = WorkoutType.Strength,
                    MinDuration = TimeSpan.FromMinutes(20),
                    MaxDuration = TimeSpan.FromMinutes(40)
                }
            };

            var query = QueryStringBuilder.ToQueryString(queryParams);

            // Act
            var response = await Client.GetAsync($"/api/workouts?{query}");

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.OK);

            var workouts = await DeserializeResponse<List<GetWorkoutDto>>(response);
            workouts.Should().NotBeNull();
            workouts.Should().HaveCount(1);

            var resultWorkout = workouts[0];
            resultWorkout.Type.Should().Be(WorkoutType.Strength);
            resultWorkout.Duration.Should().Be(TimeSpan.FromMinutes(40));
            resultWorkout.Title.Should().Be("Cool Workout");
        }

        [Fact]
        public async Task GetUserWorkouts_WithFiltersAndSorting_ReturnsFilteredAndSortedWorkouts()
        {
            // Arrange
            var userId = await RegisterAndLoginAsync(Guid.NewGuid().ToString());

            var workout1 = TestDataFactory.CreateTestWorkout(userId);  //Strength, 400 cal, y
            var workout2 = TestDataFactory.CreateTestWorkout2(userId); //Cardio, 300 cal, y
            var workout3 = TestDataFactory.CreateTestWorkout3(userId); //Strength, 200 cal, day before y

            DbContext.Workouts.AddRange(workout1, workout2, workout3);
            await DbContext.SaveChangesAsync();

            var queryParams = new AdvancedGetWorkoutDto
            {
                PageNumber = 1,
                PageSize = 10,
                SortingType = SortingType.WorkoutDate,
                Filters = new FiltersDto
                {
                    WorkoutType = WorkoutType.Strength,
                    MinCalories = 150,
                    MaxCalories = 450
                }
            };

            var query = QueryStringBuilder.ToQueryString(queryParams);

            // Act
            var response = await Client.GetAsync($"/api/workouts?{query}");

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.OK);

            var workouts = await DeserializeResponse<List<GetWorkoutDto>>(response);
            workouts.Should().NotBeNull();
            workouts.Should().HaveCount(2); // Workout1, Workout3

            workouts[0].Title.Should().Be("Test Workout"); // Workout1
            workouts[1].Title.Should().Be("Cool Workout"); // Workout3

            workouts.Should().OnlyContain(w => w.Type == WorkoutType.Strength);
            workouts.Should().OnlyContain(w => w.CaloriesBurned >= 150 && w.CaloriesBurned <= 450);
        }

        [Fact]
        public async Task GetUserWorkouts_WhenNotAuthenticated_ReturnsUnauthorized()
        {
            // Arrange

            // Act
            var response = await Client.GetAsync("/api/workouts");

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        }

        [Fact]
        public async Task GetWorkout_WithValidId_ReturnsWorkout()
        {
            // Arrange
            var userId = await RegisterAndLoginAsync(Guid.NewGuid().ToString());

            var workout = TestDataFactory.CreateTestWorkout(userId);

            DbContext.Workouts.Add(workout);
            await DbContext.SaveChangesAsync();

            // Act
            var response = await Client.GetAsync($"/api/workouts/{workout.Id}");

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.OK);

            var result = await DeserializeResponse<GetWorkoutDto>(response);
            result.Should().NotBeNull();
            result.Title.Should().Be("Test Workout");
            result.Type.Should().Be(WorkoutType.Strength);
        }

        [Fact]
        public async Task GetWorkout_WithNonExistentId_ReturnsNotFound()
        {
            // Arrange
            await RegisterAndLoginAsync(Guid.NewGuid().ToString());

            // Act
            var response = await Client.GetAsync($"/api/workouts/nonexistent-id");

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.NotFound);
        }

        [Fact]
        public async Task AddWorkout_WithValidDataAndPhotos_ReturnsOk()
        {
            // Arrange
            await RegisterAndLoginAsync(Guid.NewGuid().ToString());

            var formData = CreateWorkoutFormData(
                title: TestConstants.Workouts.Workout1.TestTitle,
                type: TestConstants.Workouts.Workout1.TestType,
                exercises: TestConstants.Workouts.WorkoutDto.TestExercise,
                duration: TestConstants.Workouts.Workout1.TestDuration,
                caloriesBurned: TestConstants.Workouts.Workout1.TestCaloriesBurned,
                workoutDate: TestConstants.Workouts.Workout1.TestWorkoutDate,
                progressPhotos: TestFileHelper.CreateTestImageFiles(2)
            );

            // Act
            var response = await Client.PostAsync("/api/workouts", formData);

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.OK);

            var workout = await DeserializeResponse<GetWorkoutDto>(response);
            workout.Should().NotBeNull();
            workout.Title.Should().Be(TestConstants.Workouts.Workout1.TestTitle);
            workout.ProgressPhotos.Should().NotBeEmpty();
            workout.ProgressPhotos.Count.Should().Be(2);
        }

        [Fact]
        public async Task AddWorkout_WithInvalidData_ReturnsBadRequest()
        {
            // Arrange
            await RegisterAndLoginAsync(Guid.NewGuid().ToString());

            var exercises = TestConstants.Workouts.Workout1.TestExercise;

            var formData = new MultipartFormDataContent
            {
                { new StringContent(TestConstants.Workouts.Workout1.TestTitle), nameof(Workout.Title) },
                { new StringContent(TestConstants.Workouts.Workout1.TestType.ToString()), nameof(Workout.Type) },
                { new StringContent(JsonSerializer.Serialize(exercises, JsonOptions)), nameof(AddWorkoutFormRequest.ExercisesJson) },
                { new StringContent(TestConstants.Workouts.Workout1.TestDuration.ToString()), nameof(Workout.Duration) },
                { new StringContent(TestConstants.Workouts.Workout1.TestCaloriesBurned.ToString()), nameof(Workout.CaloriesBurned) },
                { new StringContent(TestConstants.Workouts.Workout1.TestWorkoutDate.ToString()), nameof(Workout.WorkoutDate) }
            };

            // Act
            var response = await Client.PostAsync("/api/workouts", formData);

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        }

        [Fact]
        public async Task UpdateWorkout_WithValidData_ReturnsUpdatedWorkout()
        {
            // Arrange
            var userId = await RegisterAndLoginAsync(Guid.NewGuid().ToString());

            var workout = TestDataFactory.CreateTestWorkout(userId);
            workout.Id = Guid.NewGuid().ToString();

            DbContext.Workouts.Add(workout);
            await DbContext.SaveChangesAsync();

            var updateRequest = new UpdateWorkoutDto(
                workout.Id,
                userId,
                TestConstants.Workouts.Workout2.TestTitle,
                TestConstants.Workouts.Workout2.TestType,
                TestConstants.Workouts.WorkoutDto.TestExercise,
                TestConstants.Workouts.Workout2.TestDuration,
                TestConstants.Workouts.Workout2.TestCaloriesBurned,
                TestConstants.Workouts.Workout2.TestWorkoutDate
            );

            // Act
            var response = await Client.PutAsync("/api/workouts", CreateJsonContent(updateRequest));

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.OK);

            var result = await DeserializeResponse<GetWorkoutDto>(response);
            result.Should().NotBeNull();
            result.Title.Should().Be(TestConstants.Workouts.Workout2.TestTitle);
            result.Type.Should().Be(TestConstants.Workouts.Workout2.TestType);
        }

        [Fact]
        public async Task DeleteWorkout_WithValidId_ReturnsNoContent()
        {
            // Arrange
            var userId = await RegisterAndLoginAsync(Guid.NewGuid().ToString());
            var workout = TestDataFactory.CreateTestWorkout(userId);

            DbContext.Workouts.Add(workout);
            await DbContext.SaveChangesAsync();

            // Act
            var response = await Client.DeleteAsync($"/api/workouts/{workout.Id}");

            // Assert
            DbContext.ChangeTracker.Clear();

            var deletedWorkout = await DbContext.Workouts.FindAsync(workout.Id);

            response.StatusCode.Should().Be(HttpStatusCode.NoContent);
            deletedWorkout.Should().BeNull();
        }
    }
}

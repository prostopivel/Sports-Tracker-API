using FitnessTracker.API.DTOs;
using FitnessTracker.API.DTOs.Requests.Workout;
using FitnessTracker.Core.Entities;
using FitnessTracker.Core.Entities.Enums;
using FitnessTracker.Infrastructure.Data;
using FitnessTracker.IntegrationTests.Utilities;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using Xunit;

namespace FitnessTracker.IntegrationTests
{
    public abstract class BaseIntegrationTest : IClassFixture<IntegrationTestWebAppFactory>
    {
        protected readonly IntegrationTestWebAppFactory Factory;
        protected readonly HttpClient Client;
        protected readonly ApplicationDbContext DbContext;
        protected readonly JsonSerializerOptions JsonOptions;

        protected BaseIntegrationTest(IntegrationTestWebAppFactory factory)
        {
            Factory = factory;
            Client = factory.CreateClient();

            var scope = factory.Services.CreateScope();
            DbContext = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

            JsonOptions = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true,
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase
            };
        }

        protected StringContent CreateJsonContent<T>(T data)
        {
            var json = JsonSerializer.Serialize(data, JsonOptions);
            return new StringContent(json, Encoding.UTF8, "application/json");
        }

        protected async Task<T?> DeserializeResponse<T>(HttpResponseMessage response)
        {
            var content = await response.Content.ReadAsStringAsync();
            return JsonSerializer.Deserialize<T>(content, JsonOptions);
        }

        protected async Task AuthenticateAsync(string email = "test@test.com", string password = "Test123!")
        {
            var loginRequest = new
            {
                Email = email,
                Password = password
            };

            var response = await Client.PostAsync("/api/auth/login", CreateJsonContent(loginRequest));
            response.EnsureSuccessStatusCode();

            var token = await response.Content.ReadAsStringAsync();
            token = token.Trim('"');

            Client.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", token);
        }

        protected async Task<string> RegisterAndLoginAsync()
        {
            var registerRequest = new
            {
                Username = TestConstants.Users.TestUsername,
                Email = TestConstants.Users.TestEmail,
                Password = TestConstants.Users.TestPassword
            };

            var response = await Client.PostAsync("/api/auth/register", CreateJsonContent(registerRequest));
            response.EnsureSuccessStatusCode();

            await AuthenticateAsync(registerRequest.Email, registerRequest.Password);

            var user = await DbContext.Users.FirstOrDefaultAsync(u => u.Email == registerRequest.Email);
            return user?.Id ?? string.Empty;
        }

        protected MultipartFormDataContent CreateWorkoutFormData(
            string title,
            WorkoutType type,
            List<ExerciseDto> exercises,
            TimeSpan duration,
            int caloriesBurned,
            DateTime workoutDate,
            List<IFormFile> progressPhotos)
        {
            var formData = new MultipartFormDataContent
            {
                { new StringContent(title), nameof(AddWorkoutFormRequest.Title) },
                { new StringContent(type.ToString()), nameof(AddWorkoutFormRequest.Type) },
                { new StringContent(JsonSerializer.Serialize(exercises, JsonOptions)), nameof(AddWorkoutFormRequest.ExercisesJson) },
                { new StringContent(duration.ToString()), nameof(AddWorkoutFormRequest.Duration) },
                { new StringContent(caloriesBurned.ToString()), nameof(AddWorkoutFormRequest.CaloriesBurned) },
                { new StringContent(workoutDate.ToString("O")), nameof(AddWorkoutFormRequest.WorkoutDate) }
            };

            foreach (var photo in progressPhotos)
            {
                var fileContent = new StreamContent(photo.OpenReadStream());
                fileContent.Headers.ContentType = new MediaTypeHeaderValue(photo.ContentType);
                formData.Add(fileContent, nameof(AddWorkoutFormRequest.ProgressPhotos), photo.FileName);
            }

            return formData;
        }

        protected MultipartFormDataContent CreateWorkoutFormData(AddWorkoutFormRequest request)
        {
            var formData = new MultipartFormDataContent
            {
                { new StringContent(request.Title), nameof(AddWorkoutFormRequest.Title) },
                { new StringContent(request.Type.ToString()), nameof(AddWorkoutFormRequest.Type) },
                { new StringContent(request.ExercisesJson), nameof(AddWorkoutFormRequest.ExercisesJson) },
                { new StringContent(request.Duration), nameof(AddWorkoutFormRequest.Duration) },
                { new StringContent(request.CaloriesBurned.ToString()), nameof(AddWorkoutFormRequest.CaloriesBurned) },
                { new StringContent(request.WorkoutDate.ToString("O")), nameof(AddWorkoutFormRequest.WorkoutDate) }
            };

            foreach (var photo in request.ProgressPhotos)
            {
                var fileContent = new StreamContent(photo.OpenReadStream());
                fileContent.Headers.ContentType = new MediaTypeHeaderValue(photo.ContentType);
                formData.Add(fileContent, nameof(AddWorkoutFormRequest.ProgressPhotos), photo.FileName);
            }

            return formData;
        }
    }
}

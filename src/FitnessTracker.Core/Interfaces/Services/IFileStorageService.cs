using FitnessTracker.Shared.DTOs;
using Microsoft.AspNetCore.Http;

namespace FitnessTracker.Core.Interfaces.Services
{
    public interface IFileStorageService
    {
        Result<Stream> GetPhoto(string photoUrl, string userId);
        Task<Result<IEnumerable<string>>> SaveWorkoutPhotosAsync(string userId, string workoutId, IEnumerable<IFormFile> photos);
        Result<string> CreateWorkoutDirectory(string userId, string workoutId);
        Result DeleteWorkoutDirectory(string userId, string workoutId);
    }
}

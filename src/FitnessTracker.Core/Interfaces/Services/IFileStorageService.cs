using FitnessTracker.Shared.DTOs;
using Microsoft.AspNetCore.Http;

namespace FitnessTracker.Core.Interfaces.Services
{
    public interface IFileStorageService
    {
        Result<string> GetPhotoPath(string photoUrl, string userId);
        Task<Result<IEnumerable<string>>> SaveWorkoutPhotosAsync(string userId, IEnumerable<IFormFile> photos);
        Result DeleteWorkoutDirectory(string userId, IEnumerable<string> photoUrls);
    }
}

using Microsoft.AspNetCore.Http;

namespace FitnessTracker.Core.Interfaces.Services
{
    public interface IFileStorageService
    {
        string GetPhotoPath(string photoUrl, string userId);
        Task<IEnumerable<string>> SaveWorkoutPhotosAsync(string userId, IEnumerable<IFormFile> photos, CancellationToken cancellationToken = default);
        void DeleteWorkoutPhotos(string userId, IEnumerable<string> photoUrls);
    }
}

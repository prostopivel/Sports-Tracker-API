using Microsoft.AspNetCore.Http;

namespace FitnessTracker.Core.Interfaces.Services
{
    /// <summary>
    /// Defines the contract for file storage operations, specifically for managing workout photos.
    /// Implementations of this interface handle file upload, retrieval, and deletion with proper security measures.
    /// </summary>
    public interface IFileStorageService
    {
        /// <summary>
        /// Retrieves the physical file path for a photo URL belonging to a specific user.
        /// Validates that the user has access to the photo and that the file exists.
        /// </summary>
        /// <returns>The full physical path to the photo file.</returns>
        string GetPhotoPath(string photoUrl, string userId);

        /// <summary>
        /// Saves multiple workout photos for a user with validation and security checks.
        /// Validates file types, sizes, and generates secure file names before storage.
        /// </summary>
        /// <returns>A collection of URLs for the saved photos that can be used for retrieval.</returns>
        Task<IEnumerable<string>> SaveWorkoutPhotosAsync(string userId, IEnumerable<IFormFile> photos, CancellationToken cancellationToken = default);

        /// <summary>
        /// Deletes multiple workout photos for a user.
        /// Ensures that only photos belonging to the specified user are deleted.
        /// </summary>
        void DeleteWorkoutPhotos(string userId, IEnumerable<string> photoUrls);
    }
}
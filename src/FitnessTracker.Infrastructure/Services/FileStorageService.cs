using FitnessTracker.Core.Exceptions;
using FitnessTracker.Core.Interfaces.Services;
using FitnessTracker.Shared.DTOs;
using FitnessTracker.Shared.Helpers;
using FitnessTracker.Shared.Models;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace FitnessTracker.Infrastructure.Services
{
    /// <summary>
    /// Service for managing file storage operations, including saving, retrieving, and deleting workout photos.
    /// Implements <see cref="IFileStorageService"/> to handle file operations with security validation and rollback support.
    /// </summary>
    public class FileStorageService : IFileStorageService
    {
        private const string DEFAULT_UPLOADS_DIRECTORY = "uploads";
        private const string DEFAULT_USERS_DIRECTORY = "users";
        private const string DEFAULT_WORKOUTS_DIRECTORY = "workouts";

        private readonly FileStorageSettings _fileStorageSettings;
        private readonly ILogger<FileStorageService> _logger;

        /// <summary>
        /// Initializes a new instance of the <see cref="FileStorageService"/> class.
        /// Sets up the upload directory and ensures it exists.
        /// </summary>
        public FileStorageService(
            IWebHostEnvironment environment,
            IOptions<FileStorageSettings> fileStorageSettings,
            ILogger<FileStorageService> logger)
        {
            _fileStorageSettings = fileStorageSettings.Value;
            _logger = logger;

            _fileStorageSettings.UploadPath = string.IsNullOrEmpty(_fileStorageSettings.UploadPath)
                ? Path.Combine(environment.WebRootPath, DEFAULT_UPLOADS_DIRECTORY, DEFAULT_USERS_DIRECTORY)
                : _fileStorageSettings.UploadPath;

            Directory.CreateDirectory(_fileStorageSettings.UploadPath);
        }

        /// <summary>
        /// Retrieves the full physical file path for a photo URL belonging to a specific user.
        /// Validates path security and file existence.
        /// </summary>
        /// <returns>The full physical path to the photo file.</returns>
        /// <exception cref="InvalidPhotoUrlException"/>
        /// <exception cref="AccessDeniedException"/>
        /// <exception cref="PhotoNotFoundException"/>
        public string GetPhotoPath(string photoUrl, string userId)
        {
            var fileName = ExtractFileNameFromUrl(photoUrl);
            if (string.IsNullOrEmpty(fileName))
            {
                throw new InvalidPhotoUrlException();
            }

            var userDirectory = Path.Combine(_fileStorageSettings.UploadPath, userId);
            var fullPath = Path.Combine(userDirectory, DEFAULT_WORKOUTS_DIRECTORY, fileName);

            if (!fullPath.StartsWith(Path.GetFullPath(userDirectory)))
            {
                throw new AccessDeniedException();
            }

            if (!File.Exists(fullPath))
            {
                throw new PhotoNotFoundException();
            }

            return fullPath;
        }

        /// <summary>
        /// Saves multiple workout photos for a user with validation and automatic rollback on failure.
        /// Validates file size, extensions, and generates secure file names.
        /// </summary>
        /// <returns>A collection of URLs for the saved photos.</returns>
        /// <exception cref="ValidationException"/>
        /// <exception cref="InvalidPhotoExtensionException"/>
        /// <exception cref="AccessDeniedException"/>
        /// <exception cref="FileStorageException"/>
        public async Task<IEnumerable<string>> SaveWorkoutPhotosAsync(
            string userId,
            IEnumerable<IFormFile> photos,
            CancellationToken cancellationToken = default)
        {
            if (photos == null || !photos.Any())
            {
                return [];
            }

            var workoutUrls = GetWorkoutUrls(userId, photos);
            var savedUrls = new List<string>();
            var savedFiles = new List<string>();

            try
            {
                foreach (var photo in workoutUrls)
                {
                    if (photo.File.Length == 0)
                    {
                        throw new InvalidPhotoUrlException();
                    }

                    var fileName = ExtractFileNameFromUrl(photo.Url);
                    if (string.IsNullOrEmpty(fileName))
                    {
                        throw new InvalidPhotoUrlException();
                    }

                    var fileExt = Path.GetExtension(fileName);
                    if (!AppConstants.AllowedContentExtensionsWithType.ContainsKey(fileExt))
                    {
                        throw new InvalidPhotoExtensionException(fileExt);
                    }

                    var userDirectory = Path.Combine(_fileStorageSettings.UploadPath, userId);
                    var fullPath = Path.Combine(userDirectory, DEFAULT_WORKOUTS_DIRECTORY, fileName);

                    if (!fullPath.StartsWith(Path.GetFullPath(userDirectory)))
                    {
                        throw new AccessDeniedException();
                    }

                    var directory = Path.GetDirectoryName(fullPath);
                    if (!Directory.Exists(directory))
                    {
                        Directory.CreateDirectory(directory!);
                    }

                    using var stream = new FileStream(fullPath, FileMode.Create);
                    await photo.File.CopyToAsync(stream, cancellationToken);

                    savedUrls.Add(photo.Url);
                    savedFiles.Add(fullPath);
                }

                return savedUrls;
            }
            catch (Exception)
            {
                RollbackSavedFiles(savedFiles);
                throw;
            }
        }

        /// <summary>
        /// Deletes multiple workout photos for a user with security validation and error handling.
        /// </summary>
        /// <exception cref="AccessDeniedException"/>
        /// <exception cref="FileStorageException"/>
        public void DeleteWorkoutPhotos(string userId, IEnumerable<string> photoUrls)
        {
            if (photoUrls == null || !photoUrls.Any())
            {
                return;
            }

            foreach (var photoUrl in photoUrls)
            {
                try
                {
                    var fileName = ExtractFileNameFromUrl(photoUrl);
                    if (string.IsNullOrEmpty(fileName))
                    {
                        _logger.LogWarning("Invalid photo URL during deletion: {PhotoUrl}", photoUrl);
                        continue;
                    }

                    var userDirectory = Path.Combine(_fileStorageSettings.UploadPath, userId);
                    var fullPath = Path.Combine(userDirectory, DEFAULT_WORKOUTS_DIRECTORY, fileName);

                    if (!fullPath.StartsWith(Path.GetFullPath(userDirectory)))
                    {
                        _logger.LogWarning("Access denied for photo deletion: User {UserId}, Path {Path}", userId, fullPath);
                        throw new AccessDeniedException();
                    }

                    if (File.Exists(fullPath))
                    {
                        File.Delete(fullPath);
                        _logger.LogInformation("Deleted photo: {Path}", fullPath);
                    }
                }
                catch (AppException)
                {
                    throw;
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Failed to delete photo {PhotoUrl} for user {UserId}", photoUrl, userId);
                    throw new FileStorageException($"Failed to delete photo: {ex.Message}");
                }
            }
        }

        #region Internal implementation

        private IEnumerable<FileWithUrlDto> GetWorkoutUrls(string userId, IEnumerable<IFormFile> photos)
        {
            if (string.IsNullOrWhiteSpace(userId))
            {
                throw new ValidationException("User ID is required");
            }

            if (photos == null)
            {
                throw new ValidationException("Photos collection cannot be null");
            }

            CreateWorkoutDirectory(userId);

            var savedUrls = new List<FileWithUrlDto>();

            foreach (var photo in photos)
            {
                if (photo == null)
                {
                    _logger.LogWarning("Null photo encountered in collection");
                    continue;
                }

                ValidateFile(photo);

                var fileName = GenerateFileName(photo.FileName);
                var relativePath = Path.Combine(DEFAULT_USERS_DIRECTORY, userId, DEFAULT_WORKOUTS_DIRECTORY, fileName);
                var fileUrl = GenerateFileUrl(relativePath);

                savedUrls.Add(new FileWithUrlDto(fileUrl, photo));
            }

            if (savedUrls.Count == 0)
            {
                throw new ValidationException("No valid photos found to upload");
            }

            return savedUrls;
        }

        private void CreateWorkoutDirectory(string userId)
        {
            try
            {
                var path = Path.Combine(_fileStorageSettings.UploadPath, userId, DEFAULT_WORKOUTS_DIRECTORY);

                if (!Directory.Exists(path))
                {
                    Directory.CreateDirectory(path);
                    _logger.LogInformation("Created workout directory for user {UserId}", userId);
                }
            }
            catch (AppException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to create directory for user {UserId}", userId);
                throw new FileStorageException($"Failed to create directory for user {userId}: {ex.Message}");
            }
        }

        private void ValidateFile(IFormFile file)
        {
            if (file.Length == 0)
            {
                throw new ValidationException($"File {file.FileName} is empty");
            }

            if (file.Length > _fileStorageSettings.MaxFileSize)
            {
                var maxSizeMb = _fileStorageSettings.MaxFileSize / AppConstants.MEGABYTE_SIZE;
                throw new ValidationException($"File {file.FileName} exceeds maximum size of {maxSizeMb}MB");
            }

            var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
            if (!_fileStorageSettings.AllowedExtensions.Contains(extension))
            {
                throw new ValidationException(
                    $"File {file.FileName} has invalid extension. Allowed: {string.Join(", ", _fileStorageSettings.AllowedExtensions)}");
            }
        }

        private void RollbackSavedFiles(List<string> savedFiles)
        {
            _logger.LogWarning("Rolling back {Count} saved files due to error", savedFiles.Count);

            foreach (var filePath in savedFiles)
            {
                try
                {
                    if (File.Exists(filePath))
                    {
                        File.Delete(filePath);
                        _logger.LogInformation("Rolled back file: {FilePath}", filePath);
                    }
                }
                catch (AppException)
                {
                    throw;
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Failed to delete file during rollback: {FilePath}", filePath);
                }
            }
        }

        private string GenerateFileName(string originalFileName)
        {
            var extension = Path.GetExtension(originalFileName).ToLowerInvariant();
            return $"progress_{Guid.NewGuid()}{extension}";
        }

        private string GenerateFileUrl(string relativePath)
        {
            var normalizedPath = relativePath.Replace("\\", "/");
            return $"{_fileStorageSettings.BaseUrl?.TrimEnd('/')}/{normalizedPath.TrimStart('/')}";
        }

        private string? ExtractFileNameFromUrl(string photoUrl)
        {
            if (string.IsNullOrEmpty(photoUrl))
            {
                return null;
            }

            try
            {
                var uri = new Uri(photoUrl);
                return Path.GetFileName(uri.AbsolutePath);
            }
            catch (AppException)
            {
                throw;
            }
            catch (UriFormatException)
            {
                return Path.GetFileName(photoUrl.TrimStart('/'));
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Failed to extract filename from URL: {PhotoUrl}", photoUrl);
                return null;
            }
        }

        #endregion
    }
}
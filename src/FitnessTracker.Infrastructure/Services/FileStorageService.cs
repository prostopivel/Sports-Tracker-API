using FitnessTracker.Core.Interfaces.Services;
using FitnessTracker.Shared.DTOs;
using FitnessTracker.Shared.Models;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Options;

namespace FitnessTracker.Infrastructure.Services
{
    public class FileStorageService : IFileStorageService
    {
        private readonly string _defautPath;
        private readonly FileStorageSettings _fileStorageSettings;

        public FileStorageService(IWebHostEnvironment environment,
            IOptions<FileStorageSettings> fileStorageSettings)
        {
            _fileStorageSettings = fileStorageSettings.Value;
            _defautPath = Path.Combine(environment.WebRootPath, "uploads", "users");

            Directory.CreateDirectory(_defautPath);
        }

        public Result<Stream> GetPhoto(string photoUrl, string userId)
        {
            Stream? stream = null;
            try
            {
                var fileName = ExtractFileNameFromUrl(photoUrl);
                if (string.IsNullOrEmpty(fileName))
                {
                    return (Result<Stream>)Result.Failure("Invalid photo URL");
                }

                var userDirectory = Path.Combine(_defautPath, userId);
                var workoutId = ExtractWorkoutIdFromUrl(photoUrl);

                if (string.IsNullOrEmpty(workoutId))
                {
                    return (Result<Stream>)Result.Failure("Invalid photo URL format");
                }

                var fullPath = Path.Combine(_defautPath, userId, "workouts", workoutId, fileName);

                if (!fullPath.StartsWith(userDirectory))
                {
                    return (Result<Stream>)Result.Failure("Access denied");
                }

                if (!File.Exists(fullPath))
                {
                    return (Result<Stream>)Result.Failure("Photo not found");
                }

                stream = new FileStream(fullPath, FileMode.Open, FileAccess.Read);
                return Result.Success(stream);
            }
            catch (Exception ex)
            {
                return (Result<Stream>)Result.Failure($"Failed to get photo: {ex.Message}");
            }
            finally
            {
                stream?.Dispose();
            }
        }

        public async Task<Result<IEnumerable<string>>> SaveWorkoutPhotosAsync(
            string userId,
            string workoutId,
            IEnumerable<IFormFile> photos)
        {
            if (photos == null || !photos.Any())
            {
                return Result.Success((IEnumerable<string>)[]);
            }

            var savedUrls = new List<string>();
            var createResult = CreateWorkoutDirectory(userId, workoutId);

            if (!createResult.IsSuccess)
            {
                return (Result<IEnumerable<string>>)Result.Failure(createResult.Error);
            }

            foreach (var photo in photos)
            {
                if (photo == null || photo.Length == 0)
                {
                    continue;
                }

                var validationResult = ValidateFile(photo);
                if (!validationResult.IsSuccess)
                {
                    return (Result<IEnumerable<string>>)Result.Failure($"File {photo.FileName}: {validationResult.Error}");
                }

                try
                {
                    var fileName = GenerateFileName(photo.FileName);
                    var relativePath = Path.Combine("users", userId, "workouts", workoutId, fileName);
                    var fullPath = Path.Combine(_defautPath, userId, "workouts", workoutId, fileName);

                    using (var stream = new FileStream(fullPath, FileMode.Create))
                    {
                        await photo.CopyToAsync(stream);
                    }

                    var fileUrl = GenerateFileUrl(relativePath);
                    savedUrls.Add(fileUrl);
                }
                catch (Exception ex)
                {
                    return (Result<IEnumerable<string>>)Result.Failure($"Failed to save {photo.FileName}: {ex.Message}");
                }
            }

            return Result.Success((IEnumerable<string>)savedUrls);
        }

        public Result<string> CreateWorkoutDirectory(string userId, string workoutId)
        {
            var path = Path.Combine(_defautPath, userId, "workouts", workoutId);
            Directory.CreateDirectory(path);

            return Result.Success(path);
        }

        public Result DeleteWorkoutDirectory(string userId, string workoutId)
        {
            var path = Path.Combine(_defautPath, userId, "workouts", workoutId);

            if (Directory.Exists(path))
            {
                Directory.Delete(path, true);
            }

            return Result.Success();
        }

        #region Internal implementation

        private string GenerateFileName(string originalFileName)
        {
            var extension = Path.GetExtension(originalFileName).ToLowerInvariant();
            return $"progress_{Guid.NewGuid()}.{extension}";
        }

        private string GenerateFileUrl(string relativePath)
        {
            var normalizedPath = relativePath.Replace("\\", "/");
            return $"{_fileStorageSettings.BaseUrl}/api/media/{normalizedPath}";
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
            catch
            {
                return Path.GetFileName(photoUrl);
            }
        }

        private string? ExtractWorkoutIdFromUrl(string photoUrl)
        {
            if (string.IsNullOrEmpty(photoUrl))
            {
                return null;
            }

            try
            {
                var uri = new Uri(photoUrl);
                var segments = uri.AbsolutePath.Split('/');

                var workoutsIndex = Array.IndexOf(segments, "workouts");
                if (workoutsIndex >= 0 && workoutsIndex + 1 < segments.Length)
                {
                    return segments[workoutsIndex + 1];
                }
            }
            catch
            {
            }

            return null;
        }

        private Result ValidateFile(IFormFile file)
        {
            if (file.Length > _fileStorageSettings.MaxFileSize)
            {
                return Result.Failure($"File size exceeds {_fileStorageSettings.MaxFileSize / 1024 / 1024}MB");
            }

            var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
            if (!_fileStorageSettings.AllowedExtensions.Contains(extension))
            {
                return Result.Failure($"Allowed extensions: {string.Join(", ", _fileStorageSettings.AllowedExtensions)}");
            }

            return Result.Success(file);
        }

        #endregion
    }
}
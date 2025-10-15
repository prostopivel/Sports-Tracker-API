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
        private readonly FileStorageSettings _fileStorageSettings;

        public FileStorageService(IWebHostEnvironment environment,
            IOptions<FileStorageSettings> fileStorageSettings)
        {
            _fileStorageSettings = fileStorageSettings.Value;
            _fileStorageSettings.UploadPath = string.IsNullOrEmpty(_fileStorageSettings.UploadPath)
                ? Path.Combine(environment.WebRootPath, "uploads", "users")
                : _fileStorageSettings.UploadPath;

            Directory.CreateDirectory(_fileStorageSettings.UploadPath);
        }

        public Result<string> GetPhotoPath(string photoUrl, string userId)
        {
            try
            {
                var fileName = ExtractFileNameFromUrl(photoUrl);
                if (string.IsNullOrEmpty(fileName))
                {
                    return Result<string>.Failure("Invalid photo URL");
                }

                var userDirectory = Path.Combine(_fileStorageSettings.UploadPath, userId);
                var fullPath = Path.Combine(_fileStorageSettings.UploadPath, userId, "workouts", fileName);

                if (!fullPath.StartsWith(userDirectory))
                {
                    return Result<string>.Failure("Access denied");
                }

                if (!File.Exists(fullPath))
                {
                    return Result<string>.Failure("Photo not found");
                }

                return Result<string>.Success(fullPath);
            }
            catch (Exception ex)
            {
                return Result<string>.Failure($"Failed to get photo: {ex.Message}");
            }
        }

        public async Task<Result<IEnumerable<string>>> SaveWorkoutPhotosAsync(
            string userId,
            IEnumerable<IFormFile> photos)
        {
            if (photos == null || !photos.Any())
            {
                return Result<IEnumerable<string>>.Success((IEnumerable<string>)[]);
            }

            var workoutUrls = GetWorkoutUrls(userId, photos);

            if (!workoutUrls.IsSuccess || workoutUrls.Value == null)
            {
                return Result<IEnumerable<string>>.Failure(workoutUrls.Error);
            }

            foreach (var photo in workoutUrls.Value)
            {
                try
                {
                    var fileName = ExtractFileNameFromUrl(photo.Url);
                    if (string.IsNullOrEmpty(fileName))
                    {
                        return Result<IEnumerable<string>>.Failure("Invalid photo URL");
                    }

                    var userDirectory = Path.Combine(_fileStorageSettings.UploadPath, userId);

                    var fullPath = Path.Combine(_fileStorageSettings.UploadPath, userId, "workouts", fileName);

                    if (!fullPath.StartsWith(userDirectory))
                    {
                        return Result<IEnumerable<string>>.Failure("Access denied");
                    }

                    using var stream = new FileStream(fullPath, FileMode.Create);
                    await photo.File.CopyToAsync(stream);
                }
                catch (Exception ex)
                {
                    return Result<IEnumerable<string>>.Failure($"Failed to save {photo.File.FileName}: {ex.Message}");
                }
            }

            return Result<IEnumerable<string>>.Success(workoutUrls.Value.Select(w => w.Url));
        }

        public Result DeleteWorkoutDirectory(string userId, IEnumerable<string> photoUrls)
        {
            foreach (var photoUrl in photoUrls)
            {
                var fileName = ExtractFileNameFromUrl(photoUrl);

                if (string.IsNullOrEmpty(fileName))
                {
                    return Result.Failure("Invalid photo URL");
                }

                var userDirectory = Path.Combine(_fileStorageSettings.UploadPath, userId);

                var fullPath = Path.Combine(_fileStorageSettings.UploadPath, userId, "workouts", fileName);

                if (!fullPath.StartsWith(userDirectory))
                {
                    return Result.Failure("Access denied");
                }

                if (File.Exists(fullPath))
                {
                    File.Delete(fullPath);
                }
            }

            return Result.Success();
        }

        #region Internal implementation

        private Result<IEnumerable<FileWithUrlDto>> GetWorkoutUrls(string userId, IEnumerable<IFormFile> photos)
        {
            var creatingResult = CreateWorkoutDirectory(userId);
            if (!creatingResult.IsSuccess)
            {
                return Result<IEnumerable<FileWithUrlDto>>.Failure(creatingResult.Error);
            }

            var savedUrls = new List<FileWithUrlDto>();

            foreach (var photo in photos)
            {
                if (photo == null || photo.Length == 0)
                {
                    continue;
                }

                var validationResult = ValidateFile(photo);

                if (!validationResult.IsSuccess)
                {
                    return Result<IEnumerable<FileWithUrlDto>>.Failure($"File {photo}: {validationResult.Error}");
                }

                var fileName = GenerateFileName(photo.FileName);
                var relativePath = Path.Combine("users", userId, "workouts", fileName);

                var fileUrl = GenerateFileUrl(relativePath);
                savedUrls.Add(new FileWithUrlDto(fileUrl, photo));
            }

            return Result<IEnumerable<FileWithUrlDto>>.Success(savedUrls as IEnumerable<FileWithUrlDto>);
        }

        private Result<string> CreateWorkoutDirectory(string userId)
        {
            var path = Path.Combine(_fileStorageSettings.UploadPath, userId, "workouts");
            if (Directory.Exists(path))
            {
                return Result<string>.Success(path);
            }

            Directory.CreateDirectory(path);

            return Result<string>.Success(path);
        }

        private string GenerateFileName(string originalFileName)
        {
            var extension = Path.GetExtension(originalFileName).ToLowerInvariant();
            return $"progress_{Guid.NewGuid()}{extension}";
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

            return Result.Success();
        }

        #endregion
    }
}
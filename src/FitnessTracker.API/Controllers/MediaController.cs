using FitnessTracker.Core.Interfaces.Services;
using FitnessTracker.Shared.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Mvc;

namespace FitnessTracker.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class MediaController : BaseApiController
    {
        private readonly IFileStorageService _fileStorageService;

        public MediaController(IFileStorageService fileStorageService)
        {
            _fileStorageService = fileStorageService;
        }

        [HttpGet("photos")]
        [Authorize]
        public IActionResult GetPhoto([FromQuery] string photoUrl)
        {
            if (string.IsNullOrEmpty(photoUrl))
            {
                return BadRequest(Result.Failure("Photo URL is required"));
            }

            var result = _fileStorageService.GetPhoto(photoUrl, CurrentUserId);

            if (result.IsSuccess)
            {
                var stream = result.Value;
                var fileName = Path.GetFileName(photoUrl);
                var contentType = GetContentType(fileName);

                if (stream == null)
                {
                    return NotFound(Result.Failure("File not found"));
                }

                return File(stream, contentType, fileName, enableRangeProcessing: true);
            }


            if (result.Error?.Contains("not found", StringComparison.OrdinalIgnoreCase) == true)
            {
                return NotFound(result.Error);
            }

            if (result.Error?.Contains("access denied", StringComparison.OrdinalIgnoreCase) == true)
            {
                return Forbid(result.Error);
            }

            return BadRequest(result.Error);
        }

        [HttpPost("workouts/{workoutId}/photos")]
        [Authorize]
        public async Task<IActionResult> UploadWorkoutPhotos(
            string workoutId,
            [FromForm] IEnumerable<IFormFile> photos)
        {
            if (photos == null || !photos.Any())
            {
                return BadRequest(Result.Failure("No photos provided"));
            }

            var result = await _fileStorageService.SaveWorkoutPhotosAsync(CurrentUserId, workoutId, photos);

            if (result.IsSuccess)
            {
                return Ok(result.Value);
            }

            return BadRequest(result);
        }

        [HttpDelete("workouts/{workoutId}/photos")]
        [Authorize]
        public IActionResult DeleteWorkoutPhotos(string workoutId)
        {
            var result = _fileStorageService.DeleteWorkoutDirectory(CurrentUserId, workoutId);

            if (result.IsSuccess)
            {
                return Ok(result);
            }

            return BadRequest(result.Error);
        }

        #region Internal implementation

        private string GetContentType(string fileName)
        {
            var extension = Path.GetExtension(fileName).ToLowerInvariant();
            return extension switch
            {
                ".jpg" or ".jpeg" => "image/jpeg",
                ".png" => "image/png",
                ".gif" => "image/gif",
                ".bmp" => "image/bmp",
                ".webp" => "image/webp",
                _ => "application/octet-stream"
            };
        }

        #endregion
    }
}
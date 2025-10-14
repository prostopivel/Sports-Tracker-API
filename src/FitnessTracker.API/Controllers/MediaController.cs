using FitnessTracker.Core.Interfaces.Services;
using FitnessTracker.Shared.DTOs;
using Microsoft.AspNetCore.Authorization;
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
                return BadRequest("Photo URL is required");
            }

            var result = _fileStorageService.GetPhotoPath(photoUrl, CurrentUserId);

            if (result.IsSuccess && result.Value != null)
            {
                var filePath = result.Value;
                var fileName = Path.GetFileName(photoUrl);
                var contentType = GetContentType(fileName);

                return PhysicalFile(filePath, contentType, fileName, enableRangeProcessing: true);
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
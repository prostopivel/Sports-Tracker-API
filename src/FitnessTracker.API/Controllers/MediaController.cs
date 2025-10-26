using FitnessTracker.Core.Interfaces.Services;
using FitnessTracker.Shared.Helpers;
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
            var result = _fileStorageService.GetPhotoPath(photoUrl, CurrentUserId);

            var filePath = result;
            var fileName = Path.GetFileName(photoUrl);
            var contentType = GetContentType(fileName);

            return PhysicalFile(filePath, contentType, fileName, enableRangeProcessing: true);
        }

        #region Internal implementation

        private string GetContentType(string fileName)
        {
            var extension = Path.GetExtension(fileName).ToLowerInvariant();
            return AppConstants.AllowedContentExtensionsWithType[extension];
        }

        #endregion
    }
}
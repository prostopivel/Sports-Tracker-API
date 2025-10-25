using FitnessTracker.Shared.Helpers;

namespace FitnessTracker.Shared.Models
{
    public class FileStorageSettings
    {
        public const string SECTION_NAME = "FileStorageSettings";

        private const string DEFAULT_UPLOAD_PATH = "";
        private const string DEFAULT_BASE_URL = "http://localhost:7006";
        private const long DEFAULT_MAX_FILE_SIZE = 10 * AppConstants.MEGABYTE_SIZE;

        public string UploadPath { get; set; } = DEFAULT_UPLOAD_PATH;
        public string BaseUrl { get; set; } = DEFAULT_BASE_URL;
        public long MaxFileSize { get; set; } = DEFAULT_MAX_FILE_SIZE;
        public string[] AllowedExtensions { get; set; } = [.. AppConstants.AllowedContentExtensionsWithType.Keys];
    }
}

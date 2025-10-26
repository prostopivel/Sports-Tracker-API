using FitnessTracker.Shared.Helpers;

namespace FitnessTracker.Shared.Models
{
    /// <summary>
    /// Represents configuration settings for file storage operations.
    /// This class is typically bound to the <see cref="SECTION_NAME"/> section in app configuration files.
    /// </summary>
    public class FileStorageSettings
    {
        public const string SECTION_NAME = "FileStorageSettings";

        private const string DEFAULT_UPLOAD_PATH = "";
        private const string DEFAULT_BASE_URL = "http://localhost:7006";
        private const long DEFAULT_MAX_FILE_SIZE = 10 * AppConstants.MEGABYTE_SIZE;

        /// <summary>
        /// The local file system path where uploaded files will be stored.
        /// </summary>
        public string UploadPath { get; set; } = DEFAULT_UPLOAD_PATH;

        /// <summary>
        /// The base URL used for generating public access links to stored files.
        /// </summary>
        public string BaseUrl { get; set; } = DEFAULT_BASE_URL;

        /// <summary>
        /// The maximum allowed file size in bytes for uploads.
        /// </summary>
        public long MaxFileSize { get; set; } = DEFAULT_MAX_FILE_SIZE;

        /// <summary>
        /// Array of allowed file extensions for uploads.
        /// </summary>
        public string[] AllowedExtensions { get; set; } = [.. AppConstants.AllowedContentExtensionsWithType.Keys];
    }
}
namespace FitnessTracker.Shared.Models
{
    public class FileStorageSettings
    {
        public const string SectionName = "FileStorageSettings";

        public string UploadPath { get; set; } = string.Empty;
        public string BaseUrl { get; set; } = string.Empty;
        public long MaxFileSize { get; set; } = 10 * 1024 * 1024;
        public string[] AllowedExtensions { get; set; } = [".jpg", ".jpeg", ".png", ".gif", ".bmp"];
    }
}

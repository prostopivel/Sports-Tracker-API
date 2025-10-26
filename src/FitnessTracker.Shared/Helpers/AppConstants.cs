namespace FitnessTracker.Shared.Helpers
{
    /// <summary>
    /// Provides application-wide constants and shared configuration values.
    /// </summary>
    public class AppConstants
    {
        /// <summary>
        /// The size of one megabyte in bytes: <c>1048576</c> (<c>1024 * 1024</c>)
        /// </summary>
        public const long MEGABYTE_SIZE = 1024 * 1024;

        /// <summary>
        /// A read-only dictionary mapping allowed file extensions to their corresponding MIME types.
        /// </list>
        /// </summary>
        public static readonly IReadOnlyDictionary<string, string> AllowedContentExtensionsWithType = new Dictionary<string, string>
        {
            [".jpg"] = "image/jpeg",
            [".jpeg"] = "image/jpeg",
            [".png"] = "image/png",
            [".gif"] = "image/gif",
            [".bmp"] = "image/bmp",
        };
    }
}
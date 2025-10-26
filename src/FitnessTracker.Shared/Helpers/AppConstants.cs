namespace FitnessTracker.Shared.Helpers
{
    public class AppConstants
    {
        public const long MEGABYTE_SIZE = 1024 * 1024;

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

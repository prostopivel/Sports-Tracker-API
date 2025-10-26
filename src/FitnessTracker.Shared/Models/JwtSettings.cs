namespace FitnessTracker.Shared.Models
{
    public class JwtSettings
    {
        public const string SECTION_NAME = "JwtSettings";

        private const int DEFAULT_EXPIRE_MINUTES = 60;

        public string Secret { get; set; } = string.Empty;
        public string Issuer { get; set; } = string.Empty;
        public string Audience { get; set; } = string.Empty;
        public int ExpireMinutes { get; set; } = DEFAULT_EXPIRE_MINUTES;
    }
}

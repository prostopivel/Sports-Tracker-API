namespace FitnessTracker.Shared.Models
{
    public class DatabaseSettings
    {
        public const string SectionName = "DatabaseSettings";

        public string ConnectionString { get; set; } = string.Empty;
        public int CommandTimeout { get; set; } = 30;
        public bool EnableRetryOnFailure { get; set; } = true;
        public int MaxRetrySecondsDelay { get; set; } = 5;
        public int MaxRetryCount { get; set; } = 1;
    }
}

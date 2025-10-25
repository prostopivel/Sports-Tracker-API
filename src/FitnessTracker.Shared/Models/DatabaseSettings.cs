namespace FitnessTracker.Shared.Models
{
    public class DatabaseSettings
    {
        public const string SECTION_NAME = "DatabaseSettings";

        private const string DEFAULT_CONNECTION_STRING = "";
        private const int DEFAULT_COMMAND_TIMEOUT = 30;
        private const bool DEFAULT_ENABLE_RETRY_ON_FAILGURE = true;
        private const int DEFAULT_MAX_RETRY_SECONDS_DELAY = 5;
        private const int DEFAULT_MAX_RETRY_COUNT = 1;

        public string ConnectionString { get; set; } = DEFAULT_CONNECTION_STRING;
        public int CommandTimeout { get; set; } = DEFAULT_COMMAND_TIMEOUT;
        public bool EnableRetryOnFailure { get; set; } = DEFAULT_ENABLE_RETRY_ON_FAILGURE;
        public int MaxRetrySecondsDelay { get; set; } = DEFAULT_MAX_RETRY_SECONDS_DELAY;
        public int MaxRetryCount { get; set; } = DEFAULT_MAX_RETRY_COUNT;
    }
}

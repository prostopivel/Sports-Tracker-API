namespace FitnessTracker.Shared.Models
{
    /// <summary>
    /// Represents configuration settings for database connectivity and resilience.
    /// This class is typically bound to the <see cref="SECTION_NAME"/> section in app configuration files.
    /// </summary>
    public class DatabaseSettings
    {
        public const string SECTION_NAME = "DatabaseSettings";

        private const string DEFAULT_CONNECTION_STRING = "";
        private const int DEFAULT_COMMAND_TIMEOUT = 30;
        private const bool DEFAULT_ENABLE_RETRY_ON_FAILURE = true;
        private const int DEFAULT_MAX_RETRY_SECONDS_DELAY = 5;
        private const int DEFAULT_MAX_RETRY_COUNT = 1;

        /// <summary>
        /// The connection string used to connect to the database.
        /// </summary>
        public string ConnectionString { get; set; } = DEFAULT_CONNECTION_STRING;

        /// <summary>
        /// The maximum time in seconds to wait for a command to execute.
        /// </summary>
        public int CommandTimeout { get; set; } = DEFAULT_COMMAND_TIMEOUT;

        /// <summary>
        /// Indicates whether to enable automatic retry logic for transient database failures.
        /// </summary>
        public bool EnableRetryOnFailure { get; set; } = DEFAULT_ENABLE_RETRY_ON_FAILURE;

        /// <summary>
        /// The maximum delay in seconds between retry attempts for failed database operations.
        /// </summary>
        public int MaxRetrySecondsDelay { get; set; } = DEFAULT_MAX_RETRY_SECONDS_DELAY;

        /// <summary>
        /// The maximum number of retry attempts for failed database operations.
        /// </summary>
        public int MaxRetryCount { get; set; } = DEFAULT_MAX_RETRY_COUNT;
    }
}
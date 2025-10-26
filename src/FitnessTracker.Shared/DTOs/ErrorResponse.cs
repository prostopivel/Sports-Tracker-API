namespace FitnessTracker.Shared.DTOs
{
    /// <summary>
    /// Represents a standardized error response structure for API operations.
    /// </summary>
    public class ErrorResponse
    {
        /// <summary>
        /// A human-readable description of the error that occurred.
        /// </summary>
        public string Error { get; set; } = string.Empty;

        /// <summary>
        /// A machine-readable error code that identifies the specific error type.
        /// </summary>
        public string Code { get; set; } = string.Empty;

        /// <summary>
        /// Optional additional information about the error, such as validation errors or stack traces (in development).
        /// </summary>
        public object? Details { get; set; }
    }
}
using System.Net;

namespace FitnessTracker.Core.Exceptions
{
    /// <summary>
    /// Base class for all application-specific exceptions.
    /// Provides a consistent structure for exception handling with HTTP status codes and error messages.
    /// </summary>
    public abstract class AppException : Exception
    {
        /// <summary>
        /// Gets the HTTP status code associated with this exception.
        /// Used to determine the appropriate HTTP response status when the exception is caught.
        /// </summary>
        public HttpStatusCode StatusCode { get; }

        /// <summary>
        /// Initializes a new instance of the <see cref="AppException"/> class with a specified error message and status code.
        /// </summary>
        protected AppException(string message, HttpStatusCode statusCode)
            : base(message)
        {
            StatusCode = statusCode;
        }
    }
}
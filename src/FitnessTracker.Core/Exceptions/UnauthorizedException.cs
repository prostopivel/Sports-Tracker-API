using System.Net;

namespace FitnessTracker.Core.Exceptions
{
    /// <summary>
    /// Represents authorization and authentication failures in the application.
    /// This exception is thrown when a user is not authenticated or lacks proper credentials to access a resource.
    /// </summary>
    public class UnauthorizedException : AppException
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="UnauthorizedException"/> class with a specified error message.
        /// </summary>
        public UnauthorizedException(string message)
            : base(message, HttpStatusCode.Unauthorized)
        { }
    }
}
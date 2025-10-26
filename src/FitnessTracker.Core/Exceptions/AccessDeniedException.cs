using System.Net;

namespace FitnessTracker.Core.Exceptions
{
    /// <summary>
    /// Represents errors that occur when a user attempts to access resources they are not authorized to use.
    /// This exception is thrown when a user has valid authentication but lacks the necessary permissions for the requested operation.
    /// </summary>
    public class AccessDeniedException : AppException
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="AccessDeniedException"/> class with a default error message.
        /// </summary>
        public AccessDeniedException()
            : base("Access denied", HttpStatusCode.Forbidden)
        { }

        /// <summary>
        /// Initializes a new instance of the <see cref="AccessDeniedException"/> class with a specified error message.
        /// </summary>
        public AccessDeniedException(string message)
            : base(message, HttpStatusCode.Forbidden)
        { }
    }
}
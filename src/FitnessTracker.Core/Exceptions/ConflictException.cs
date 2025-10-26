using System.Net;

namespace FitnessTracker.Core.Exceptions
{
    /// <summary>
    /// Represents errors that occur due to resource conflicts or duplicate data.
    /// This exception is thrown when an operation cannot be completed due to conflicts with the current state of the resource.
    /// </summary>
    public class ConflictException : AppException
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="ConflictException"/> class with a specified error message.
        /// </summary>
        public ConflictException(string message)
            : base(message, HttpStatusCode.Conflict)
        { }
    }
}
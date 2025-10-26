using System.Net;

namespace FitnessTracker.Core.Exceptions
{
    /// <summary>
    /// Represents errors that occur when an invalid or malformed photo URL is provided.
    /// This exception is thrown when photo URL processing fails due to format issues or invalid structure.
    /// </summary>
    public class InvalidPhotoUrlException : AppException
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="InvalidPhotoUrlException"/> class with a default error message.
        /// </summary>
        public InvalidPhotoUrlException()
            : base("Invalid photo URL", HttpStatusCode.BadRequest)
        { }
    }
}
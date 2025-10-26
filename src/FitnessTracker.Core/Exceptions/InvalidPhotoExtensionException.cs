using System.Net;

namespace FitnessTracker.Core.Exceptions
{
    /// <summary>
    /// Represents errors that occur when a photo file has an invalid or unsupported file extension.
    /// This exception is thrown during file upload when the file extension is not in the list of allowed types.
    /// </summary>
    public class InvalidPhotoExtensionException : AppException
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="InvalidPhotoExtensionException"/> class with a formatted error message.
        /// </summary>
        public InvalidPhotoExtensionException(string ext)
            : base($"Invalid photo extension: {ext}", HttpStatusCode.BadRequest)
        { }
    }
}
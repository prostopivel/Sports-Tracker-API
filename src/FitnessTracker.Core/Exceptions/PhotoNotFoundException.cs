using System.Net;

namespace FitnessTracker.Core.Exceptions
{
    /// <summary>
    /// Represents errors that occur when a requested photo cannot be found in the storage system.
    /// This exception is thrown when attempting to access, retrieve, or manipulate a photo that does not exist.
    /// </summary>
    public class PhotoNotFoundException : AppException
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="PhotoNotFoundException"/> class with a default error message.
        /// </summary>
        public PhotoNotFoundException()
            : base("Photo not found", HttpStatusCode.NotFound)
        { }
    }
}
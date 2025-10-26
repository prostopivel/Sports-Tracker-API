using System.Net;

namespace FitnessTracker.Core.Exceptions
{
    /// <summary>
    /// Represents errors that occur during file storage operations.
    /// This exception is thrown when file system operations fail due to I/O errors, permissions issues, or storage system problems.
    /// </summary>
    public class FileStorageException : AppException
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="FileStorageException"/> class with a specified error message.
        /// </summary>
        public FileStorageException(string message)
            : base(message, HttpStatusCode.InternalServerError)
        { }
    }
}
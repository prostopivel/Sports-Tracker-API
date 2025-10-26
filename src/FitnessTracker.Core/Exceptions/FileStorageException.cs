using System.Net;

namespace FitnessTracker.Core.Exceptions
{
    public class FileStorageException : AppException
    {
        public FileStorageException(string message)
            : base(message, HttpStatusCode.InternalServerError)
        { }
    }
}

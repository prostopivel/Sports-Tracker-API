using System.Net;

namespace FitnessTracker.Core.Exceptions
{
    public class InvalidPhotoExtensionException : AppException
    {
        public InvalidPhotoExtensionException(string ext)
            : base($"Invalid photo extension: {ext}", HttpStatusCode.BadRequest)
        { }
    }
}

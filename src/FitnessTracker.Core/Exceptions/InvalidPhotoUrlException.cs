using System.Net;

namespace FitnessTracker.Core.Exceptions
{
    public class InvalidPhotoUrlException : AppException
    {
        public InvalidPhotoUrlException()
            : base("Invalid photo URL", HttpStatusCode.BadRequest)
        { }
    }
}

using System.Net;

namespace FitnessTracker.Core.Exceptions
{
    public class PhotoNotFoundException : AppException
    {
        public PhotoNotFoundException()
            : base("Photo not found", HttpStatusCode.NotFound)
        { }
    }
}

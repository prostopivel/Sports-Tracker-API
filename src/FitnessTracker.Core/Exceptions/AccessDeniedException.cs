using System.Net;

namespace FitnessTracker.Core.Exceptions
{
    public class AccessDeniedException : AppException
    {
        public AccessDeniedException()
            : base("Access denied", HttpStatusCode.Forbidden)
        { }

        public AccessDeniedException(string message)
            : base(message, HttpStatusCode.Forbidden)
        { }
    }
}

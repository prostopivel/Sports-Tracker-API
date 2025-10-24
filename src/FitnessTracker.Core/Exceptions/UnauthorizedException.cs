using System.Net;

namespace FitnessTracker.Core.Exceptions
{
    public class UnauthorizedException : AppException
    {
        public UnauthorizedException(string message)
            : base(message, HttpStatusCode.Unauthorized)
        { }
    }
}

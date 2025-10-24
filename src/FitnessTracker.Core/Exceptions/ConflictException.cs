using System.Net;

namespace FitnessTracker.Core.Exceptions
{
    public class ConflictException : AppException
    {
        public ConflictException(string message)
            : base(message, HttpStatusCode.Conflict)
        { }
    }
}

using System.Net;

namespace FitnessTracker.Core.Exceptions
{
    public class DataAccessException : AppException
    {
        public DataAccessException(string message)
            : base(message, HttpStatusCode.InternalServerError)
        { }
    }
}

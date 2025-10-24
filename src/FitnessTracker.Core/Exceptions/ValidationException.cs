using System.Net;

namespace FitnessTracker.Core.Exceptions
{
    public class ValidationException : AppException
    {
        public object? Errors { get; set; }

        public ValidationException(string message)
            : base(message, HttpStatusCode.BadRequest)
        { }

        public ValidationException(string message, object errors)
            : base(message, HttpStatusCode.BadRequest)
        {
            Errors = errors;
        }
    }
}

using System.Net;

namespace FitnessTracker.Core.Exceptions
{
    /// <summary>
    /// Represents errors that occur during database access and data persistence operations.
    /// This exception is thrown when database operations fail due to connection issues, query errors, or data access layer problems.
    /// </summary>
    public class DataAccessException : AppException
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="DataAccessException"/> class with a specified error message.
        /// </summary>
        public DataAccessException(string message)
            : base(message, HttpStatusCode.InternalServerError)
        { }
    }
}
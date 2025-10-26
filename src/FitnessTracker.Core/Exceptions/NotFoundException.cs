using System.Net;

namespace FitnessTracker.Core.Exceptions
{
    /// <summary>
    /// Represents errors that occur when a requested resource cannot be found in the system.
    /// This exception is thrown when attempting to access, retrieve, or manipulate an entity that does not exist.
    /// </summary>
    public class NotFoundException : AppException
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="NotFoundException"/> class with a formatted error message.
        /// </summary>
        public NotFoundException(string resourceName, string id)
            : base($"{resourceName} with id '{id}' not found", HttpStatusCode.NotFound)
        { }
    }
}
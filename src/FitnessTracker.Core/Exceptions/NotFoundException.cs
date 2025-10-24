using System.Net;

namespace FitnessTracker.Core.Exceptions
{
    public class NotFoundException : AppException
    {
        public NotFoundException(string resourceName, string id)
            : base($"{resourceName} with id '{id}' not found", HttpStatusCode.NotFound)
        { }
    }
}

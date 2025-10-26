using System.Net;

namespace FitnessTracker.Core.Exceptions
{
    /// <summary>
    /// Represents validation errors that occur during request processing.
    /// This exception is thrown when input data fails business rule or data annotation validation.
    /// </summary>
    public class ValidationException : AppException
    {
        /// <summary>
        /// Gets or sets the detailed validation errors.
        /// Typically contains a collection of field-specific error messages or validation failures.
        /// </summary>
        public object? Errors { get; set; }

        /// <summary>
        /// Initializes a new instance of the <see cref="ValidationException"/> class with a specified error message.
        /// </summary>
        public ValidationException(string message)
            : base(message, HttpStatusCode.BadRequest)
        { }

        /// <summary>
        /// Initializes a new instance of the <see cref="ValidationException"/> class with a specified error message and detailed errors.
        /// </summary>
        public ValidationException(string message, object errors)
            : base(message, HttpStatusCode.BadRequest)
        {
            Errors = errors;
        }
    }
}
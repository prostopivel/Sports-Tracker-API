using FluentValidation;

namespace FitnessTracker.API.Extensions
{
    /// <summary>
    /// Extension methods for <see cref="IValidator{T}"/> to simplify request validation and error handling.
    /// Provides a convenient way to validate request objects and throw standardized validation exceptions.
    /// </summary>
    public static class IValidatorExtensions
    {
        /// <summary>
        /// Validates a request object and throws a <see cref="Core.Exceptions.ValidationException"/> if validation fails.
        /// Transforms FluentValidation errors into a structured format for API responses.
        /// </summary>
        /// <exception cref="Core.Exceptions.ValidationException"/>
        public static async Task ValidateRequestAsync<T>(this IValidator<T> validator,
            T request,
            CancellationToken cancellationToken = default)
        {
            var validationResult = await validator.ValidateAsync(request, cancellationToken);
            if (!validationResult.IsValid)
            {
                var errors = validationResult.Errors.Select(e => new
                {
                    field = e.PropertyName,
                    message = e.ErrorMessage
                });
                throw new Core.Exceptions.ValidationException("Validation failed", errors);
            }
        }
    }
}
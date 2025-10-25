using FluentValidation;

namespace FitnessTracker.API.Extensions
{
    public static class IValidatorExtensions
    {
        public static async Task ValidateRequestAsync<T>(this IValidator<T> validator, T request)
        {
            var validationResult = await validator.ValidateAsync(request);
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

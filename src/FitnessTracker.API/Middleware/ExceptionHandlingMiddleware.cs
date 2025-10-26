using FitnessTracker.Core.Exceptions;
using FitnessTracker.Shared.DTOs;
using System.Net;
using System.Text.Json;

namespace FitnessTracker.API.Middleware
{
    /// <summary>
    /// Global exception handling middleware that catches and processes all unhandled exceptions in the API.
    /// Provides consistent error responses and appropriate HTTP status codes for different exception types.
    /// </summary>
    public class ExceptionHandlingMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<ExceptionHandlingMiddleware> _logger;
        private readonly IHostEnvironment _env;
        private readonly JsonSerializerOptions _jsonOptions;

        /// <summary>
        /// Initializes a new instance of the <see cref="ExceptionHandlingMiddleware"/> class.
        /// </summary>
        public ExceptionHandlingMiddleware(
            RequestDelegate next,
            ILogger<ExceptionHandlingMiddleware> logger,
            IHostEnvironment env)
        {
            _next = next;
            _logger = logger;
            _env = env;

            _jsonOptions = new JsonSerializerOptions
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            };
        }

        /// <summary>
        /// Processes HTTP requests and catches any unhandled exceptions.
        /// </summary>
        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (Exception ex)
            {
                await HandleExceptionAsync(context, ex);
            }
        }

        /// <summary>
        /// Handles exceptions by mapping them to appropriate HTTP responses with structured error information.
        /// </summary>
        private async Task HandleExceptionAsync(HttpContext context, Exception exception)
        {
            context.Response.ContentType = "application/json";

            ErrorResponse response;

            switch (exception)
            {
                case OperationCanceledException or TaskCanceledException:
                    context.Response.StatusCode = (int)HttpStatusCode.RequestTimeout;
                    response = new ErrorResponse
                    {
                        Error = "Request was cancelled",
                        Code = "REQUEST_CANCELLED",
                        Details = _env.IsDevelopment()
                            ? new { reason = exception.Message }
                            : null
                    };
                    _logger.LogInformation("Request was cancelled by the client");
                    break;

                case ValidationException validationEx:
                    context.Response.StatusCode = (int)HttpStatusCode.BadRequest;
                    response = new ErrorResponse
                    {
                        Error = validationEx.Message,
                        Code = "VALIDATION_ERROR",
                        Details = validationEx.Errors
                    };
                    _logger.LogWarning(validationEx, "Validation error occurred");
                    break;

                case NotFoundException notFoundEx:
                    context.Response.StatusCode = (int)HttpStatusCode.NotFound;
                    response = new ErrorResponse
                    {
                        Error = notFoundEx.Message,
                        Code = "NOT_FOUND"
                    };
                    _logger.LogWarning(notFoundEx, "Resource not found");
                    break;

                case UnauthorizedException unauthorizedEx:
                    context.Response.StatusCode = (int)HttpStatusCode.Unauthorized;
                    response = new ErrorResponse
                    {
                        Error = unauthorizedEx.Message,
                        Code = "UNAUTHORIZED"
                    };
                    _logger.LogWarning(unauthorizedEx, "Unauthorized access attempt");
                    break;

                case AccessDeniedException accessDeniedEx:
                    context.Response.StatusCode = (int)HttpStatusCode.Forbidden;
                    response = new ErrorResponse
                    {
                        Error = accessDeniedEx.Message,
                        Code = "ACCESS_DENIED"
                    };
                    _logger.LogWarning(accessDeniedEx, "Access denied");
                    break;

                case ConflictException conflictEx:
                    context.Response.StatusCode = (int)HttpStatusCode.Conflict;
                    response = new ErrorResponse
                    {
                        Error = conflictEx.Message,
                        Code = "CONFLICT"
                    };
                    _logger.LogWarning(conflictEx, "Conflict detected");
                    break;

                case InvalidPhotoUrlException invalidPhotoEx:
                    context.Response.StatusCode = (int)HttpStatusCode.BadRequest;
                    response = new ErrorResponse
                    {
                        Error = invalidPhotoEx.Message,
                        Code = "INVALID_PHOTO_URL"
                    };
                    _logger.LogWarning(invalidPhotoEx, "Invalid photo URL");
                    break;

                case PhotoNotFoundException photoNotFoundEx:
                    context.Response.StatusCode = (int)HttpStatusCode.NotFound;
                    response = new ErrorResponse
                    {
                        Error = photoNotFoundEx.Message,
                        Code = "PHOTO_NOT_FOUND"
                    };
                    _logger.LogWarning(photoNotFoundEx, "Photo not found");
                    break;

                case FileStorageException fileStorageEx:
                    context.Response.StatusCode = (int)HttpStatusCode.InternalServerError;
                    response = new ErrorResponse
                    {
                        Error = "File storage error occurred",
                        Code = "FILE_STORAGE_ERROR"
                    };
                    _logger.LogError(fileStorageEx, "File storage error");
                    break;

                case DataAccessException dataAccessEx:
                    context.Response.StatusCode = (int)HttpStatusCode.InternalServerError;
                    response = new ErrorResponse
                    {
                        Error = "Database error occurred",
                        Code = "DATABASE_ERROR"
                    };
                    _logger.LogError(dataAccessEx, "Data access error");
                    break;

                case AppException appEx:
                    context.Response.StatusCode = (int)appEx.StatusCode;
                    response = new ErrorResponse
                    {
                        Error = appEx.Message,
                        Code = "APPLICATION_ERROR"
                    };
                    _logger.LogWarning(appEx, "Application exception occurred");
                    break;

                default:
                    context.Response.StatusCode = (int)HttpStatusCode.InternalServerError;
                    response = new ErrorResponse
                    {
                        Error = _env.IsDevelopment()
                            ? exception.Message
                            : "An internal server error occurred",
                        Code = "INTERNAL_ERROR"
                    };
                    _logger.LogError(exception, "Unhandled exception occurred");
                    break;
            }

            if (_env.IsDevelopment() && context.Response.StatusCode >= 500)
            {
                response.Details = new
                {
                    stackTrace = exception.StackTrace,
                    exceptionType = exception.GetType().Name,
                    innerException = exception.InnerException?.Message
                };
            }

            var jsonResponse = JsonSerializer.Serialize(response, _jsonOptions);
            await context.Response.WriteAsync(jsonResponse);
        }
    }
}
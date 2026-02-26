using EmployeeApi.Exceptions;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeApi.Middleware
{
    public class GlobalExceptionMiddleware : IExceptionHandler
    {
        private readonly ILogger<GlobalExceptionMiddleware> _logger;
        public GlobalExceptionMiddleware(ILogger<GlobalExceptionMiddleware> logger)
        {
            _logger = logger;
        }
        public async ValueTask<bool> TryHandleAsync(
         HttpContext httpContext,
         Exception exception,
         CancellationToken cancellationToken)
        {
            var (statusCode, title, detail) = exception switch
            {
                BusinessException e=>(e.StatusCode, "Business Error", e.Message),
                 ArgumentException e=> (StatusCodes.Status400BadRequest, "Bad Request", e.Message),
                _ => (StatusCodes.Status500InternalServerError, "Internal Server Error", "An unhandled exception occurred")
            };

            _logger.LogError(exception, "An unhandled exception occurred:{Message}", exception.Message);
            ProblemDetails problemDetails = new ProblemDetails
            {
                Status = statusCode,
                Title = title,
                Detail = detail
            };

            httpContext.Response.StatusCode = problemDetails.Status.Value;

            await httpContext.Response
                .WriteAsJsonAsync(problemDetails, cancellationToken);

            return true; 
        }
    }
}

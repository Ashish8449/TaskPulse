using System.Net;
using System.Text.Json;
using TaskPulse.Application.Common.Exceptions;
using ValidationException = TaskPulse.Application.Common.Exceptions.ValidationException;

namespace TaskPulse.Api.Middleware;

public class ExceptionHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionHandlingMiddleware> _logger;

    public ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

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

    private async Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        context.Response.ContentType = "application/json";

        object payload;

        switch (exception)
        {
            case ValidationException validationEx:
                context.Response.StatusCode = (int)HttpStatusCode.BadRequest;
                payload = new { title = "Validation failed", status = 400, errors = validationEx.Errors };
                break;

            case NotFoundException notFoundEx:
                context.Response.StatusCode = (int)HttpStatusCode.NotFound;
                payload = new { title = notFoundEx.Message, status = 404 };
                break;

            case AuthenticationException authEx:
                context.Response.StatusCode = (int)HttpStatusCode.Unauthorized;
                payload = new { title = authEx.Message, status = 401 };
                break;

            case ForbiddenAccessException:
                context.Response.StatusCode = (int)HttpStatusCode.Forbidden;
                payload = new { title = "Forbidden", status = 403 };
                break;

            case IdentityOperationException identityEx:
                context.Response.StatusCode = (int)HttpStatusCode.BadRequest;
                payload = new { title = "Request failed", status = 400, errors = identityEx.Errors };
                break;

            default:
                _logger.LogError(exception, "Unhandled exception");
                context.Response.StatusCode = (int)HttpStatusCode.InternalServerError;
                payload = new { title = "An unexpected error occurred.", status = 500 };
                break;
        }

        await context.Response.WriteAsync(JsonSerializer.Serialize(payload));
    }
}

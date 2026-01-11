using System.Net;
using System.Text.Json;
using TodoApi.Exceptions;

namespace TodoApi.Middleware;

public class ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
{
    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await next(context);
        }
        catch (Exception ex)
        {
            await HandleExceptionAsync(context, ex);
        }
    }

    private async Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        context.Response.ContentType = "application/json";

        var response = exception switch
        {
            TodoNotFoundException notFoundEx => new
            {
                StatusCode = (int)HttpStatusCode.NotFound,
                notFoundEx.Message
            },
            TodoValidationException validationEx => new
            {
                StatusCode = (int)HttpStatusCode.BadRequest,
                validationEx.Message
            },
            _ => new
            {
                StatusCode = (int)HttpStatusCode.InternalServerError,
                Message = "An error occurred while processing your request"
            }
        };

        context.Response.StatusCode = response.StatusCode;

        if (response.StatusCode == (int)HttpStatusCode.InternalServerError)
        {
            logger.LogError(exception, "An unhandled exception occurred");
        }
        else
        {
            logger.LogWarning(exception, "Exception handled: {Message}", exception.Message);
        }

        var jsonResponse = JsonSerializer.Serialize(new { message = response.Message });
        await context.Response.WriteAsync(jsonResponse);
    }
}
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace SmartMess.Configuration.Middlewares;

/// <summary>Turns every exception into a problem response with a stable code and a message for the user.</summary>
public class GlobalExceptionHandlerMiddleware(RequestDelegate next, ILogger<GlobalExceptionHandlerMiddleware> logger)
{
    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await next(context);
        }
        catch (Exception) when (context.RequestAborted.IsCancellationRequested)
        {
            logger.LogInformation("The client closed the request {Path}", context.Request.Path);
        }
        catch (Exception exception) when (!context.Response.HasStarted)
        {
            await HandleAsync(context, exception);
        }
    }

    private async Task HandleAsync(HttpContext context, Exception exception)
    {
        var (status, code, message) = exception switch
        {
            AppException e => (e.Status, e.Code, e.Message),
            DbUpdateException { InnerException: SqlException { Number: 2601 or 2627 } } => (409, "duplicate", "This record already exists."),
            BadHttpRequestException e => (e.StatusCode, "invalid", "The request could not be read."),
            _ => (500, "server_error", "Something went wrong. Please try again."),
        };
        if (status >= 500) logger.LogError(exception, "Unhandled error on {Method} {Path}", context.Request.Method, context.Request.Path);

        context.Response.Clear();
        context.Response.StatusCode = status;
        await context.Response.WriteAsJsonAsync(
            new ProblemDetails { Status = status, Title = message, Extensions = { ["code"] = code } },
            (System.Text.Json.JsonSerializerOptions?)null, "application/problem+json");
    }
}

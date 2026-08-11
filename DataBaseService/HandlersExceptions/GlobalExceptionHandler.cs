using DataBaseService.Models.Response;
using Microsoft.AspNetCore.Diagnostics;

namespace DataBaseService.HandlersExceptions;

public class GlobalExceptionHandler : IExceptionHandler
{
    private readonly ILogger<GlobalExceptionHandler> _logger;

    public GlobalExceptionHandler(ILogger<GlobalExceptionHandler> logger)
    {
        _logger = logger;
    }

    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken)
    {
        _logger.LogError(
            exception,
            "An error occurred while processing the request."
        );

        if (exception is GameNotFoundException)
        {
            httpContext.Response.StatusCode =
                StatusCodes.Status404NotFound;

            await httpContext.Response.WriteAsJsonAsync(
                new Response<object>
                {
                    Message = exception.Message,
                    Data = null
                },
                cancellationToken
            );

            return true;
        }

        if (exception is InvalidGameException)
        {
            httpContext.Response.StatusCode =
                StatusCodes.Status400BadRequest;

            await httpContext.Response.WriteAsJsonAsync(
                new Response<object>
                {
                    Message = exception.Message,
                    Data = null
                },
                cancellationToken
            );

            return true;
        }

        httpContext.Response.StatusCode =
            StatusCodes.Status500InternalServerError;

        await httpContext.Response.WriteAsJsonAsync(
            new Response<object>
            {
                Message = "Internal server error.",
                Data = null
            },
            cancellationToken
        );

        return true;
    }
}
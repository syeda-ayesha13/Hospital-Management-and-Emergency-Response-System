using Microsoft.AspNetCore.Mvc;

namespace ERS.Middleware;

/// <summary>
/// Turns exceptions into RFC 7807 ProblemDetails responses. Unknown exceptions become a generic 500
/// (details go to the log only, never to the client).
/// </summary>
public sealed class ExceptionHandlingMiddleware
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
        catch (OperationCanceledException) when (context.RequestAborted.IsCancellationRequested)
        {
            // the client went away; nothing to send
        }
        catch (Exception ex) when (!context.Response.HasStarted)
        {
            var problem = ToProblem(ex, context);
            if (problem.Status == StatusCodes.Status500InternalServerError)
            {
                _logger.LogError(ex, "Unhandled exception for {Method} {Path}", context.Request.Method, context.Request.Path);
            }

            context.Response.Clear();
            context.Response.StatusCode = problem.Status ?? StatusCodes.Status500InternalServerError;
            await context.Response.WriteAsJsonAsync(
                problem, problem.GetType(), options: null,
                contentType: "application/problem+json", cancellationToken: context.RequestAborted);
        }
    }

    private static ProblemDetails ToProblem(Exception ex, HttpContext context)
    {
        var path = context.Request.Path.ToString();
        return ex switch
        {
            ValidationFailedException v => new ValidationProblemDetails(v.Errors.ToDictionary(e => e.Key, e => e.Value))
            {
                Status = StatusCodes.Status400BadRequest,
                Title = "One or more validation errors occurred.",
                Instance = path
            },
            NotFoundException n => new ProblemDetails
            {
                Status = StatusCodes.Status404NotFound, Title = "Not found.", Detail = n.Message, Instance = path
            },
            ConflictException c => new ProblemDetails
            {
                Status = StatusCodes.Status409Conflict, Title = "Conflict.", Detail = c.Message, Instance = path
            },
            UnauthorizedException u => new ProblemDetails
            {
                Status = StatusCodes.Status401Unauthorized, Title = "Unauthorized.", Detail = u.Message, Instance = path
            },

            ForbiddenException f => new ProblemDetails
            {
                Status = StatusCodes.Status403Forbidden,
                Title = "Forbidden.",
                Detail = f.Message,
                Instance = path
            },
            _ => new ProblemDetails
            {
                Status = StatusCodes.Status500InternalServerError,
                Title = "An unexpected error occurred.",
                Instance = path
            }
        };
    }
}

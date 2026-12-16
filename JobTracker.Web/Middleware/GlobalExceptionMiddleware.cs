using JobTracker.Application.Exceptions;

namespace JobTracker.Web.Middleware;

public class GlobalExceptionMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<GlobalExceptionMiddleware> _logger;
    private readonly IHostEnvironment _env;

    public GlobalExceptionMiddleware(
        RequestDelegate next,
        ILogger<GlobalExceptionMiddleware> logger,
        IHostEnvironment env)
    {
        _next = next;
        _logger = logger;
        _env = env;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (NotFoundException ex)
        {
            _logger.LogWarning(ex, "Resource not found: {Message}", ex.Message);
            if (!PrepareResponse(context)) throw;
            context.Response.Redirect("/Home/NotFound");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unhandled exception: {Message}", ex.Message);

            // Headers already sent: nothing safe can be written, let the server abort the request.
            if (!PrepareResponse(context)) throw;

            if (_env.IsDevelopment())
            {
                context.Response.StatusCode = StatusCodes.Status500InternalServerError;
                context.Response.ContentType = "text/plain";
                await context.Response.WriteAsync(
                    $"EXCEPTION: {ex.GetType().Name}\n\n" +
                    $"MESSAGE: {ex.Message}\n\n" +
                    $"STACK TRACE:\n{ex.StackTrace}\n\n" +
                    $"INNER EXCEPTION: {ex.InnerException?.Message}");
                return;
            }

            context.Response.Redirect("/Home/Error");
        }
    }

    // Clears anything the failed request already put on the response,
    // including a Content-Encoding header that would break the error page.
    private static bool PrepareResponse(HttpContext context)
    {
        if (context.Response.HasStarted) return false;
        context.Response.Clear();
        context.Response.Headers.Remove("Content-Encoding");
        return true;
    }
}
using System.Diagnostics;

namespace Restaurants.API.Middlewares;

public class RequestTimeLoggingMiddleware(ILogger<RequestTimeLoggingMiddleware> logger) : IMiddleware
{
    
    public async Task InvokeAsync(HttpContext context, RequestDelegate next)
    {
        var stopwatch = Stopwatch.StartNew();
        await next(context);
        stopwatch.Stop();

        var elapsedMilliseconds = stopwatch.ElapsedMilliseconds;
        var requestMethod = context.Request.Method;
        var requestPath = context.Request.Path;

        if (elapsedMilliseconds > 1000)
        {
            logger.LogWarning("Request to [{RequestMethod}] {RequestPath} took {ElapsedMilliseconds} ms", requestMethod, requestPath, elapsedMilliseconds);
        }
    }
}
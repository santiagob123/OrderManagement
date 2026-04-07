using Serilog;
using System.Diagnostics;

namespace OrderManagement.API.Middleware;

public class RequestTimingMiddleware
{
    private readonly RequestDelegate _next;

    public RequestTimingMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        var stopwatch = Stopwatch.StartNew();

        // Pasa la request al siguiente middleware
        await _next(context);

        stopwatch.Stop();

        var method = context.Request.Method;
        var path = context.Request.Path;
        var statusCode = context.Response.StatusCode;
        var elapsed = stopwatch.ElapsedMilliseconds;

        // Loguea según el tiempo de respuesta
        if (elapsed > 500)
            Log.Warning("SLOW REQUEST {Method} {Path} → {StatusCode} en {Elapsed}ms",
                method, path, statusCode, elapsed);
        else
            Log.Information("REQUEST {Method} {Path} → {StatusCode} en {Elapsed}ms",
                method, path, statusCode, elapsed);
    }
}

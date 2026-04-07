using MediatR;
using Microsoft.Extensions.Logging;
using System.Diagnostics;

namespace OrderManagement.Application.Behaviors;

public class LoggingBehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse>
    where TRequest : IRequest<TResponse>
{
    private readonly ILogger<LoggingBehavior<TRequest, TResponse>> _logger;

    public LoggingBehavior(ILogger<LoggingBehavior<TRequest, TResponse>> logger)
    {
        _logger = logger;
    }

    public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken cancellationToken)
    {
        _logger.LogInformation("Manejando {RequestName}", typeof(TRequest).Name);
        var timer = Stopwatch.StartNew();

        var response = await next();

        timer.Stop();
        _logger.LogInformation("Finalizado {RequestName} en {ElapsedMilliseconds}ms", typeof(TRequest).Name, timer.ElapsedMilliseconds);

        return response;
    }
}

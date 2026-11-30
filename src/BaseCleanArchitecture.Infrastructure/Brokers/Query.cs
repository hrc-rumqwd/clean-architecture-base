using BaseCleanArchitecture.Application.Abstractions;
using Microsoft.Extensions.Logging;

namespace BaseCleanArchitecture.Infrastructure.Brokers;

public class BaseQueryHandler<TQuery> : IQueryHandler<TQuery>
    where TQuery : IQuery
{
    protected readonly ILogger<BaseQueryHandler<TQuery>> _logger;

    public BaseQueryHandler(ILogger<BaseQueryHandler<TQuery>> logger)
    {
        _logger = logger;
    }

    public async Task Handle(TQuery request, CancellationToken cancellationToken)
    {
        _logger.LogInformation($"[${nameof(BaseQueryHandler<TQuery>)}]: Begin handling.");
        await HandleAsync(request, cancellationToken);
        _logger.LogInformation($"[${nameof(BaseQueryHandler<TQuery>)}]: Handled.");
    }

    public virtual Task HandleAsync(TQuery command, CancellationToken cancellationToken)
    {
        return Task.CompletedTask;
    }
}

public class BaseQueryHandler<TQuery, TQueryResult> : IQueryHandler<TQuery, TQueryResult>
    where TQuery : IQuery<TQueryResult>
{
    protected readonly ILogger _logger;

    public BaseQueryHandler(ILogger logger)
    {
        _logger = logger;
    }

    public async Task<TQueryResult> Handle(TQuery query, CancellationToken cancellationToken)
    {
        _logger.LogInformation("Begin handling.");
        var result = await HandleAsync(query, cancellationToken);
        _logger.LogInformation("Handled.");

        return result;
    }

    public virtual Task<TQueryResult> HandleAsync(TQuery query, CancellationToken cancellationToken)
    {
        _logger.LogInformation($"[${nameof(BaseQueryHandler<TQuery, TQueryResult>)}]: Method ${nameof(HandleAsync)} is not implemented.");
        throw new NotImplementedException();
    }
}

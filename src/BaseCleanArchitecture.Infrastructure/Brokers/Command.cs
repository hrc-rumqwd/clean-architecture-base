using BaseCleanArchitecture.Application.Abstractions;
using Microsoft.Extensions.Logging;

namespace BaseCleanArchitecture.Infrastructure.Brokers;

public class BaseCommandHandler<TCommand> : ICommandHandler<TCommand>
    where TCommand : ICommand
{
    protected readonly ILogger<BaseCommandHandler<TCommand>> _logger;

    public BaseCommandHandler(ILogger<BaseCommandHandler<TCommand>> logger)
    {
        _logger = logger;
    }

    public async Task Handle(TCommand request, CancellationToken cancellationToken)
    {
        _logger.LogInformation($"[${nameof(BaseCommandHandler<TCommand>)}]: Begin handling.");
        await HandleAsync(request, cancellationToken);
        _logger.LogInformation($"[${nameof(BaseCommandHandler<TCommand>)}]: Handled.");
    }

    public virtual Task HandleAsync(TCommand command, CancellationToken cancellationToken)
    {
        return Task.CompletedTask;
    }
}

public class BaseCommandHandler<TCommand, TCommandResult> : ICommandHandler<TCommand, TCommandResult>
    where TCommand : ICommand<TCommandResult>
{
    protected readonly ILogger _logger;

    public BaseCommandHandler(ILogger logger)
    {
        _logger = logger;
    }

    public async Task<TCommandResult> Handle(TCommand request, CancellationToken cancellationToken)
    {
        _logger.LogInformation("Begin handling.");
        var result = await HandleAsync(request, cancellationToken);
        _logger.LogInformation("Handled.");

        return result;
    }

    public virtual Task<TCommandResult> HandleAsync(TCommand command, CancellationToken cancellationToken)
    {
        _logger.LogInformation($"Method ${nameof(HandleAsync)} is not implemented.");
        throw new NotImplementedException();
    }
}

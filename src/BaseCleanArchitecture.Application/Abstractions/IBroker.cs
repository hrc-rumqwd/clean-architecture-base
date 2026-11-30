using MediatR;

namespace BaseCleanArchitecture.Application.Abstractions
{
    public interface IBroker
    {
        Task CommandAsync(ICommand command);
        Task CommandAsync(ICommand command, CancellationToken cancellationToken);
        Task<TCommandResult> CommandAsync<TCommandResult>(ICommand<TCommandResult> command);
        Task<TCommandResult> CommandAsync<TCommandResult>(ICommand<TCommandResult> command, CancellationToken cancellationToken);


        Task QueryAsync(IQuery query);
        Task QueryAsync(IQuery query, CancellationToken cancellationToken);
        Task<TQueryResult> QueryAsync<TQueryResult>(IQuery<TQueryResult> query);
        Task<TQueryResult> QueryAsync<TQueryResult>(IQuery<TQueryResult> query, CancellationToken cancellationToken);

        Task PublishAsync(INotification notification);
    }
}

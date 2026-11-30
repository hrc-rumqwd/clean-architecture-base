using BaseCleanArchitecture.Application.Abstractions;
using MediatR;

namespace BaseCleanArchitecture.Infrastructure.Brokers
{

    public class Broker : IBroker
    {
        private readonly IMediator _mediator;

        public Broker(IMediator mediator)
        {
            _mediator = mediator;
        }

        public async Task CommandAsync(ICommand command)
        {
            await _mediator.Send(command);
        }

        public async Task CommandAsync(ICommand command, CancellationToken cancellationToken)
        {
            await _mediator.Send(command, cancellationToken);
        }

        public async Task<TCommandResult> CommandAsync<TCommandResult>(ICommand<TCommandResult> command)
        {
            return await _mediator.Send(command);
        }

        public async Task<TCommandResult> CommandAsync<TCommandResult>(ICommand<TCommandResult> command, CancellationToken cancellationToken)
        {
            return await _mediator.Send(command, cancellationToken);
        }

        public async Task PublishAsync(INotification notification)
        {
            await _mediator.Publish(notification);
        }

        public async Task QueryAsync(IQuery query)
        {
            await _mediator.Send(query);
        }

        public async Task QueryAsync(IQuery query, CancellationToken cancellationToken)
        {
            await _mediator.Send(query, cancellationToken);
        }

        public async Task<TQueryResult> QueryAsync<TQueryResult>(IQuery<TQueryResult> query)
        {
            return await _mediator.Send(query);
        }

        public async Task<TQueryResult> QueryAsync<TQueryResult>(IQuery<TQueryResult> query, CancellationToken cancellationToken)
        {
            return await _mediator.Send(query, cancellationToken);
        }
    }
}

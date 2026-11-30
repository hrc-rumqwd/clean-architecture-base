using MediatR;

namespace BaseCleanArchitecture.Application.Abstractions
{
    public interface IQuery : IRequest { }

    public interface IQuery<TQueryResult> : IRequest<TQueryResult> { }

    public interface IQueryHandler<in TQuery> : IRequestHandler<TQuery> where TQuery : IQuery { }

    public interface IQueryHandler<in TQuery, TQueryResult> : IRequestHandler<TQuery, TQueryResult> where TQuery : IQuery<TQueryResult> { }
}

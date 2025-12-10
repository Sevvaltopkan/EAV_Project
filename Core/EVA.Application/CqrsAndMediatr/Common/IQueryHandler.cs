using MediatR;

namespace EVA.Application.CqrsAndMediatr.Common
{
    public interface IQueryHandler<TQuery, TResponse> : IRequestHandler<TQuery, TResponse>
        where TQuery : IQuery<TResponse>
    {
    }
}


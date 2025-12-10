using MediatR;

namespace EVA.Application.CqrsAndMediatr.Common
{
    public interface IQuery<TResponse> : IRequest<TResponse>
    {
    }
}


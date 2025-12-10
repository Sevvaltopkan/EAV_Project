using MediatR;

namespace EVA.Application.CqrsAndMediatr.Common
{
    public interface ICommand<TResponse> : IRequest<TResponse>
    {
    }

    public interface ICommand : IRequest
    {
    }
}


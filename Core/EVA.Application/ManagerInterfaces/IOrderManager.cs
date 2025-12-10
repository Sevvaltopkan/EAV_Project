using EVA.Application.DTOClasses;
using EVA.Domain.Entities;

namespace EVA.Application.ManagerInterfaces
{
    public interface IOrderManager : IManager<OrderDto, Order>
    {
    }
}


using AutoMapper;
using EVA.Application.DTOClasses;
using EVA.Application.ManagerInterfaces;
using EVA.Contract.RepositoryInterfaces;
using EVA.Domain.Entities;

namespace EVA.InnerInfrastructure.ManagerConcretes
{
    public class OrderManager(IOrderRepository repository, IMapper mapper) 
        : BaseManager<OrderDto, Order>(repository, mapper), IOrderManager
    {
        private readonly IOrderRepository _repository = repository;
    }
}


using AutoMapper;
using EVA.Application.DTOClasses;
using EVA.Application.ManagerInterfaces;
using EVA.Contract.RepositoryInterfaces;
using EVA.Domain.Entities;

namespace EVA.InnerInfrastructure.ManagerConcretes
{
    public class OrderDetailManager(IOrderDetailRepository repository, IMapper mapper) 
        : BaseManager<OrderDetailDto, OrderDetail>(repository, mapper), IOrderDetailManager
    {
        private readonly IOrderDetailRepository _repository = repository;
    }
}


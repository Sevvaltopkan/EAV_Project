using AutoMapper;
using EVA.Application.DTOClasses;
using EVA.Application.ManagerInterfaces;
using EVA.Contract.RepositoryInterfaces;
using EVA.Domain.Entities;

namespace EVA.InnerInfrastructure.ManagerConcretes
{
    public class ProductManager(IProductRepository repository, IMapper mapper) 
        : BaseManager<ProductDto, Product>(repository, mapper), IProductManager
    {
        private readonly IProductRepository _repository = repository;
    }
}


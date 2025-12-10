using AutoMapper;
using EVA.Application.DTOClasses;
using EVA.Application.ManagerInterfaces;
using EVA.Contract.RepositoryInterfaces;
using EVA.Domain.Entities;

namespace EVA.InnerInfrastructure.ManagerConcretes
{
    public class ProductAttributeValueManager : BaseManager<ProductAttributeValueDto, ProductAttributeValue>, IProductAttributeValueManager
    {
        private readonly IProductAttributeValueRepository _repository;

        public ProductAttributeValueManager(IProductAttributeValueRepository repository, IMapper mapper) 
            : base(repository, mapper)
        {
            _repository = repository;
        }

        public async Task<List<ProductAttributeValueDto>> GetByProductIdAsync(int productId)
        {
            var values = _repository.Where(x => x.ProductId == productId && 
                                               x.Status != Domain.Enums.DataStatus.Deleted).ToList();
            return _mapper.Map<List<ProductAttributeValueDto>>(values);
        }
    }
}


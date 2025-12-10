using AutoMapper;
using EVA.Application.DTOClasses;
using EVA.Application.ManagerInterfaces;
using EVA.Contract.RepositoryInterfaces;

namespace EVA.InnerInfrastructure.ManagerConcretes
{
    public class AttributeManager : BaseManager<AttributeDto, EVA.Domain.Entities.Attribute>, IAttributeManager
    {
        private readonly IAttributeRepository _repository;

        public AttributeManager(IAttributeRepository repository, IMapper mapper) 
            : base(repository, mapper)
        {
            _repository = repository;
        }

        public async Task<List<AttributeDto>> GetByCategoryIdAsync(int categoryId)
        {
            var attributes = _repository.Where(x => x.CategoryId == categoryId && 
                                                    x.Status != Domain.Enums.DataStatus.Deleted).ToList();
            return _mapper.Map<List<AttributeDto>>(attributes);
        }
    }
}


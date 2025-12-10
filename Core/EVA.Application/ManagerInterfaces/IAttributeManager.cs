using EVA.Application.DTOClasses;

namespace EVA.Application.ManagerInterfaces
{
    public interface IAttributeManager : IManager<AttributeDto, EVA.Domain.Entities.Attribute>
    {
        Task<List<AttributeDto>> GetByCategoryIdAsync(int categoryId);
    }
}


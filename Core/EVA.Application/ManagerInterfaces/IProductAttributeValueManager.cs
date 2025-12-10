using EVA.Application.DTOClasses;
using EVA.Domain.Entities;

namespace EVA.Application.ManagerInterfaces
{
    public interface IProductAttributeValueManager : IManager<ProductAttributeValueDto, ProductAttributeValue>
    {
        Task<List<ProductAttributeValueDto>> GetByProductIdAsync(int productId);
    }
}


using EVA.Contract.RepositoryInterfaces;
using EVA.Domain.Entities;
using EVA.Persistence.ContextClasses;

namespace EVA.Persistence.RepositoryConcretes
{
    public class ProductAttributeValueRepository(AppDbContext context) : BaseRepository<ProductAttributeValue>(context), IProductAttributeValueRepository
    {
    }
}


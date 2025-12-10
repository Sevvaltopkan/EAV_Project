using EVA.Contract.RepositoryInterfaces;
using EVA.Persistence.ContextClasses;

namespace EVA.Persistence.RepositoryConcretes
{
    public class AttributeRepository(AppDbContext context) : BaseRepository<EVA.Domain.Entities.Attribute>(context), IAttributeRepository
    {
    }
}


using EVA.Contract.RepositoryInterfaces;
using EVA.Domain.Entities;
using EVA.Persistence.ContextClasses;

namespace EVA.Persistence.RepositoryConcretes
{
    public class CategoryRepository(AppDbContext context) : BaseRepository<Category>(context), ICategoryRepository
    {
    }
}


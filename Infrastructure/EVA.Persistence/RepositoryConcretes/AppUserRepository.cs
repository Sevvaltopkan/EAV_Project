using EVA.Contract.RepositoryInterfaces;
using EVA.Domain.Entities;
using EVA.Persistence.ContextClasses;

namespace EVA.Persistence.RepositoryConcretes
{
    public class AppUserRepository(AppDbContext context) : BaseRepository<AppUser>(context), IAppUserRepository
    {
    }
}


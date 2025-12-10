using EVA.Contract.RepositoryInterfaces;
using EVA.Domain.Entities;
using EVA.Persistence.ContextClasses;

namespace EVA.Persistence.RepositoryConcretes
{
    public class AppUserProfileRepository(AppDbContext context) : BaseRepository<AppUserProfile>(context), IAppUserProfileRepository
    {
    }
}


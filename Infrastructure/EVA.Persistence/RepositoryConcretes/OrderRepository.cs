using EVA.Contract.RepositoryInterfaces;
using EVA.Domain.Entities;
using EVA.Persistence.ContextClasses;

namespace EVA.Persistence.RepositoryConcretes
{
    public class OrderRepository(AppDbContext context) : BaseRepository<Order>(context), IOrderRepository
    {
    }
}


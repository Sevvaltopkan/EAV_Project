using EVA.Contract.RepositoryInterfaces;
using EVA.Domain.Entities;
using EVA.Persistence.ContextClasses;

namespace EVA.Persistence.RepositoryConcretes
{
    public class OrderDetailRepository(AppDbContext context) : BaseRepository<OrderDetail>(context), IOrderDetailRepository
    {
    }
}


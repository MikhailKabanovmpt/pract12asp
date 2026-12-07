using OnlineStoreApi.Models;

namespace OnlineStoreApi.Repositories;

public interface ICartRepository : IRepository<Cart>
{
    Task<bool> UserHasCartAsync(int userId, int excludeId = 0);
}

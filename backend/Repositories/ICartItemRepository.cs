using OnlineStoreApi.Models;

namespace OnlineStoreApi.Repositories;

public interface ICartItemRepository : IRepository<CartItem>
{
    Task<bool> IsDuplicateAsync(int cartId, int productId, int excludeId = 0);
}

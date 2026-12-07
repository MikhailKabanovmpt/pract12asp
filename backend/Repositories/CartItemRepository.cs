using Microsoft.EntityFrameworkCore;
using OnlineStoreApi.Data;
using OnlineStoreApi.Models;

namespace OnlineStoreApi.Repositories;

public class CartItemRepository : Repository<CartItem>, ICartItemRepository
{
    public CartItemRepository(OnlineStoreApiContext context) : base(context)
    {
    }

    protected override IQueryable<CartItem> Query() => Set.Include(i => i.Product);

    public Task<bool> IsDuplicateAsync(int cartId, int productId, int excludeId = 0)
        => Set.AnyAsync(i => i.CartId == cartId && i.ProductId == productId && i.Id != excludeId);
}

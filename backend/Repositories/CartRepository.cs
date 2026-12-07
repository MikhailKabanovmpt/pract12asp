using Microsoft.EntityFrameworkCore;
using OnlineStoreApi.Data;
using OnlineStoreApi.Models;

namespace OnlineStoreApi.Repositories;

public class CartRepository : Repository<Cart>, ICartRepository
{
    public CartRepository(OnlineStoreApiContext context) : base(context)
    {
    }

    protected override IQueryable<Cart> Query() => Set.Include(c => c.Items).ThenInclude(i => i.Product);

    public Task<bool> UserHasCartAsync(int userId, int excludeId = 0)
        => Set.AnyAsync(c => c.UserId == userId && c.Id != excludeId);
}

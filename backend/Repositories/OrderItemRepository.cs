using Microsoft.EntityFrameworkCore;
using OnlineStoreApi.Data;
using OnlineStoreApi.Models;

namespace OnlineStoreApi.Repositories;

public class OrderItemRepository : Repository<OrderItem>, IOrderItemRepository
{
    public OrderItemRepository(OnlineStoreApiContext context) : base(context)
    {
    }

    protected override IQueryable<OrderItem> Query() => Set.Include(i => i.Product);
}

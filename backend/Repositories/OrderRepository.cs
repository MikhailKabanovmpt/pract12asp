using Microsoft.EntityFrameworkCore;
using OnlineStoreApi.Data;
using OnlineStoreApi.Models;

namespace OnlineStoreApi.Repositories;

public class OrderRepository : Repository<Order>, IOrderRepository
{
    public OrderRepository(OnlineStoreApiContext context) : base(context)
    {
    }

    protected override IQueryable<Order> Query() => Set.Include(o => o.Items).ThenInclude(i => i.Product);
}

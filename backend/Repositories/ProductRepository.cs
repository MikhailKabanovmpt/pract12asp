using Microsoft.EntityFrameworkCore;
using OnlineStoreApi.Data;
using OnlineStoreApi.Models;

namespace OnlineStoreApi.Repositories;

public class ProductRepository : Repository<Product>, IProductRepository
{
    public ProductRepository(OnlineStoreApiContext context) : base(context)
    {
    }

    protected override IQueryable<Product> Query() => Set.Include(p => p.Category);
}

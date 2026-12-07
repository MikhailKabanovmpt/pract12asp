using Microsoft.EntityFrameworkCore;
using OnlineStoreApi.Data;
using OnlineStoreApi.Models;

namespace OnlineStoreApi.Repositories;

public class CategoryRepository : Repository<Category>, ICategoryRepository
{
    public CategoryRepository(OnlineStoreApiContext context) : base(context)
    {
    }

    public Task<bool> NameExistsAsync(string name, int excludeId = 0)
        => Set.AnyAsync(c => c.Name == name && c.Id != excludeId);
}

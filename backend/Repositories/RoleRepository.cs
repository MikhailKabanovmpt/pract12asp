using Microsoft.EntityFrameworkCore;
using OnlineStoreApi.Data;
using OnlineStoreApi.Models;

namespace OnlineStoreApi.Repositories;

public class RoleRepository : Repository<Role>, IRoleRepository
{
    public RoleRepository(OnlineStoreApiContext context) : base(context)
    {
    }

    public Task<bool> NameExistsAsync(string name, int excludeId = 0)
        => Set.AnyAsync(r => r.Name == name && r.Id != excludeId);

    public Task<Role?> GetByNameAsync(string name)
        => Set.FirstOrDefaultAsync(r => r.Name == name);
}

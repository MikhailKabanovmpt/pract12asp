using OnlineStoreApi.Models;

namespace OnlineStoreApi.Repositories;

public interface IRoleRepository : IRepository<Role>
{
    Task<bool> NameExistsAsync(string name, int excludeId = 0);
    Task<Role?> GetByNameAsync(string name);
}

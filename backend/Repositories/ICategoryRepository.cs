using OnlineStoreApi.Models;

namespace OnlineStoreApi.Repositories;

public interface ICategoryRepository : IRepository<Category>
{
    Task<bool> NameExistsAsync(string name, int excludeId = 0);
}

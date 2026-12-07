using OnlineStoreApi.Common;

namespace OnlineStoreApi.Repositories;

public interface IRepository<T> where T : class, IEntity
{
    Task<List<T>> GetPageAsync(int page, int pageSize);
    Task<int> CountAsync();
    Task<T?> GetByIdAsync(int id);
    Task<bool> ExistsAsync(int id);
    void Add(T entity);
    void Remove(T entity);

   
    Task SaveChangesAsync();
}

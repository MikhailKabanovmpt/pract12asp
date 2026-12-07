using Microsoft.EntityFrameworkCore;
using OnlineStoreApi.Common;
using OnlineStoreApi.Data;

namespace OnlineStoreApi.Repositories;

public abstract class Repository<T> : IRepository<T> where T : class, IEntity
{
    protected readonly OnlineStoreApiContext Context;
    protected readonly DbSet<T> Set;

    protected Repository(OnlineStoreApiContext context)
    {
        Context = context;
        Set = context.Set<T>();
    }

  
    protected virtual IQueryable<T> Query() => Set;

    public async Task<List<T>> GetPageAsync(int page, int pageSize)
    {
        return await Query()
            .AsNoTracking()
            .OrderBy(e => e.Id)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();
    }

    public Task<int> CountAsync() => Set.CountAsync();

    public Task<T?> GetByIdAsync(int id) => Query().FirstOrDefaultAsync(e => e.Id == id);

    public Task<bool> ExistsAsync(int id) => Set.AnyAsync(e => e.Id == id);

    public void Add(T entity) => Set.Add(entity);

    public void Remove(T entity) => Set.Remove(entity);

    public async Task SaveChangesAsync()
    {
        try
        {
            await Context.SaveChangesAsync();
        }
        catch (DbUpdateException ex)   
        {
            throw new DataConflictException("Не удалось сохранить изменения: конфликт данных.", ex);
        }
    }
}

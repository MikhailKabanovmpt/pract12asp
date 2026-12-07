using Microsoft.EntityFrameworkCore;
using OnlineStoreApi.Data;
using OnlineStoreApi.Models;

namespace OnlineStoreApi.Repositories;

public class UserRepository : Repository<User>, IUserRepository
{
    public UserRepository(OnlineStoreApiContext context) : base(context)
    {
    }

    protected override IQueryable<User> Query() => Set.Include(u => u.Role);

    public Task<bool> LoginExistsAsync(string login, int excludeId = 0)
        => Set.AnyAsync(u => u.Login == login && u.Id != excludeId);

    public Task<User?> GetByLoginAsync(string login)
        => Query().FirstOrDefaultAsync(u => u.Login == login);

    public Task<bool> IsActiveAsync(int id)
        => Set.AnyAsync(u => u.Id == id && u.IsActive);
}

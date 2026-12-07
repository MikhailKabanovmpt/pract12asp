using OnlineStoreApi.Models;

namespace OnlineStoreApi.Repositories;

public interface IUserRepository : IRepository<User>
{
    Task<bool> LoginExistsAsync(string login, int excludeId = 0);
    Task<User?> GetByLoginAsync(string login);
    Task<bool> IsActiveAsync(int id);
}

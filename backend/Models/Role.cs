using OnlineStoreApi.Common;

namespace OnlineStoreApi.Models;

public class Role : IEntity
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;

    public List<User> Users { get; set; } = new();
}

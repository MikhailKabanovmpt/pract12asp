using OnlineStoreApi.Common;

namespace OnlineStoreApi.Models;

public class Category : IEntity
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;
    public string? Description { get; set; }
    public List<Product> Products { get; set; } = new();
}

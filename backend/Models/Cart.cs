using OnlineStoreApi.Common;

namespace OnlineStoreApi.Models;

public class Cart : IEntity
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public DateTime CreatedAt { get; set; }

    public User User { get; set; } = null!;
    public List<CartItem> Items { get; set; } = new();
}

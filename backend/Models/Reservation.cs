using OnlineStoreApi.Common;

namespace OnlineStoreApi.Models;

public class Reservation : IEntity
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public int ProductId { get; set; }
    public int Quantity { get; set; }
    public DateTime ReservedAt { get; set; }
    public DateTime? ReleasedAt { get; set; }

    public User User { get; set; } = null!;
    public Product Product { get; set; } = null!;
}

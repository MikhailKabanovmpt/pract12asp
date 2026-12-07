using OnlineStoreApi.Common;

namespace OnlineStoreApi.Models;

public class OrderItem : IEntity
{
    public int Id { get; set; }
    public int OrderId { get; set; }
    public int ProductId { get; set; }
    public int Quantity { get; set; }
    public decimal PriceAtPurchase { get; set; }

    public Order Order { get; set; } = null!;
    public Product Product { get; set; } = null!;
}

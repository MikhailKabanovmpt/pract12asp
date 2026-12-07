using OnlineStoreApi.Common;

namespace OnlineStoreApi.Dtos;

public class OrderItemDto : IHasId
{
    public int Id { get; set; }
    public int OrderId { get; set; }
    public int ProductId { get; set; }
    public int Quantity { get; set; }
    public decimal PriceAtPurchase { get; set; }

  
    public ProductShortDto? Product { get; set; }
}

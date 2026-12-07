using OnlineStoreApi.Common;

namespace OnlineStoreApi.Dtos;

public class CartItemDto : IHasId
{
    public int Id { get; set; }
    public int CartId { get; set; }
    public int ProductId { get; set; }
    public int Quantity { get; set; }

  
    public ProductShortDto? Product { get; set; }
}

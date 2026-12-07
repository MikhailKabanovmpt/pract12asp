using OnlineStoreApi.Common;

namespace OnlineStoreApi.Dtos;

public class CartDto : IHasId
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public DateTime CreatedAt { get; set; }

 
    public List<CartItemDto> Items { get; set; } = new();
}

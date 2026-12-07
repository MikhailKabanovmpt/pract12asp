using OnlineStoreApi.Common;

namespace OnlineStoreApi.Dtos;

public class OrderDto : IHasId
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public DateTime OrderDate { get; set; }
    public string Status { get; set; } = null!;
    public decimal TotalAmount { get; set; }

    
    public List<OrderItemDto> Items { get; set; } = new();
}

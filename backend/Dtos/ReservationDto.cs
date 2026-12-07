using OnlineStoreApi.Common;

namespace OnlineStoreApi.Dtos;

public class ReservationDto : IHasId
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public int ProductId { get; set; }
    public int Quantity { get; set; }
    public DateTime ReservedAt { get; set; }
    public DateTime? ReleasedAt { get; set; }
    public bool IsActive { get; set; }

  
    public ProductShortDto? Product { get; set; }
}

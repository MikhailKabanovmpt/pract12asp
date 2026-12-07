using System.ComponentModel.DataAnnotations;

namespace OnlineStoreApi.Dtos;

public class PatchOrderItemDto
{
    [Range(1, int.MaxValue)]
    public int? OrderId { get; set; }

    [Range(1, int.MaxValue)]
    public int? ProductId { get; set; }

    [Range(1, int.MaxValue)]
    public int? Quantity { get; set; }

    [Range(0, 99999999.99)]
    public decimal? PriceAtPurchase { get; set; }
}

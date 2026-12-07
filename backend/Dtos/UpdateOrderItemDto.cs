using System.ComponentModel.DataAnnotations;

namespace OnlineStoreApi.Dtos;

public class UpdateOrderItemDto
{
    [Required]
    [Range(1, int.MaxValue)]
    public int? OrderId { get; set; }

    [Required]
    [Range(1, int.MaxValue)]
    public int? ProductId { get; set; }

    [Required]
    [Range(1, int.MaxValue)]
    public int? Quantity { get; set; }

    [Required]
    [Range(0, 99999999.99)]
    public decimal? PriceAtPurchase { get; set; }
}

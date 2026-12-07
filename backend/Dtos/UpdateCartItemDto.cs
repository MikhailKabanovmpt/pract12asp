using System.ComponentModel.DataAnnotations;

namespace OnlineStoreApi.Dtos;

public class UpdateCartItemDto
{
    [Required]
    [Range(1, int.MaxValue)]
    public int? CartId { get; set; }

    [Required]
    [Range(1, int.MaxValue)]
    public int? ProductId { get; set; }

    [Required]
    [Range(1, int.MaxValue)]
    public int? Quantity { get; set; }
}

using System.ComponentModel.DataAnnotations;

namespace OnlineStoreApi.Dtos;

public class UpdateOrderDto
{
    [Required]
    [Range(1, int.MaxValue)]
    public int? UserId { get; set; }

    [Required]
    [StringLength(50, MinimumLength = 1)]
    public string Status { get; set; } = null!;

    [Required]
    [Range(0, 9999999999.99)]
    public decimal? TotalAmount { get; set; }
}

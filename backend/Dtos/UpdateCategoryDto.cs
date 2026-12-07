using System.ComponentModel.DataAnnotations;

namespace OnlineStoreApi.Dtos;

public class UpdateCategoryDto
{
    [Required]
    [StringLength(100, MinimumLength = 1)]
    public string Name { get; set; } = null!;

    [Required]
    [StringLength(255)]
    public string? Description { get; set; }
}

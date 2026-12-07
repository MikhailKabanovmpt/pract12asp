using System.ComponentModel.DataAnnotations;

namespace OnlineStoreApi.Dtos;

public class CreateCategoryDto
{
    [Required]
    [StringLength(100, MinimumLength = 1)]
    public string Name { get; set; } = null!;

    [StringLength(255)]
    public string? Description { get; set; }
}

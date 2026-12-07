using System.ComponentModel.DataAnnotations;

namespace OnlineStoreApi.Dtos;

public class PatchCategoryDto
{
    [StringLength(100, MinimumLength = 1)]
    public string? Name { get; set; }

    [StringLength(255)]
    public string? Description { get; set; }
}

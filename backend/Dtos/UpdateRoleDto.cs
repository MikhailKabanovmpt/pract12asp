using System.ComponentModel.DataAnnotations;

namespace OnlineStoreApi.Dtos;

public class UpdateRoleDto
{
    [Required]
    [StringLength(50, MinimumLength = 1)]
    public string Name { get; set; } = null!;
}

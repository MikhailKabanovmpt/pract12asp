using System.ComponentModel.DataAnnotations;

namespace OnlineStoreApi.Dtos;

public class CreateRoleDto
{
    [Required]
    [StringLength(50, MinimumLength = 1)]
    public string Name { get; set; } = null!;
}

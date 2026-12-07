using System.ComponentModel.DataAnnotations;

namespace OnlineStoreApi.Dtos;

public class UpdateUserDto
{
    [Required]
    [StringLength(50, MinimumLength = 1)]
    public string Login { get; set; } = null!;

    [Required]
    [StringLength(100, MinimumLength = 6)]
    public string Password { get; set; } = null!;

    [Required]
    [Range(1, int.MaxValue)]
    public int? RoleId { get; set; }
}

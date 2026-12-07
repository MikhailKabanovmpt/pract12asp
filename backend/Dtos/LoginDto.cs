using System.ComponentModel.DataAnnotations;

namespace OnlineStoreApi.Dtos;

public class LoginDto
{
    [Required]
    [StringLength(50, MinimumLength = 1)]
    public string Login { get; set; } = null!;

    [Required]
    [StringLength(100, MinimumLength = 1)]
    public string Password { get; set; } = null!;
}

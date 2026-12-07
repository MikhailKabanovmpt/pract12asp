using System.ComponentModel.DataAnnotations;

namespace OnlineStoreApi.Dtos;

public class PatchUserDto
{
    [StringLength(50, MinimumLength = 1)]
    public string? Login { get; set; }

    [StringLength(100, MinimumLength = 6)]
    public string? Password { get; set; }

    [Range(1, int.MaxValue)]
    public int? RoleId { get; set; }

   
    public bool? IsActive { get; set; }
}

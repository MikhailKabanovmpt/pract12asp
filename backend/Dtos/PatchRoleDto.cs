using System.ComponentModel.DataAnnotations;

namespace OnlineStoreApi.Dtos;

public class PatchRoleDto
{
    [StringLength(50, MinimumLength = 1)]
    public string? Name { get; set; }
}

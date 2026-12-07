using OnlineStoreApi.Common;

namespace OnlineStoreApi.Dtos;

public class UserDto : IHasId
{
    public int Id { get; set; }
    public string Login { get; set; } = null!;
    public int RoleId { get; set; }
    public DateTime CreatedAt { get; set; }
    public bool IsActive { get; set; }

   
    public RoleDto? Role { get; set; }
}

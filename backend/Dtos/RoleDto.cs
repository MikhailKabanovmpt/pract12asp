using OnlineStoreApi.Common;

namespace OnlineStoreApi.Dtos;

public class RoleDto : IHasId
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;
}

using OnlineStoreApi.Common;

namespace OnlineStoreApi.Dtos;

public class CategoryDto : IHasId
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;
    public string? Description { get; set; }
}

using OnlineStoreApi.Common;

namespace OnlineStoreApi.Dtos;

public class ProductDto : IHasId
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;
    public string? Description { get; set; }
    public decimal Price { get; set; }
    public int Stock { get; set; }
    public int CategoryId { get; set; }
    public DateTime CreatedAt { get; set; }

  
    public CategoryDto? Category { get; set; }
}

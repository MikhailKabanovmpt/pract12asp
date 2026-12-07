namespace OnlineStoreApi.Dtos;


public class ProductShortDto
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;
    public decimal Price { get; set; }
}

namespace OnlineStoreApi.Dtos;


public class ProductV2Dto
{
    public ProductInfoV2Dto Product { get; set; } = null!;
    public PricingV2Dto Pricing { get; set; } = null!;
    public AvailabilityV2Dto Availability { get; set; } = null!;
}

public class ProductInfoV2Dto
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;
    public string? Description { get; set; }
    public DateTime CreatedAt { get; set; }
    public ProductCategoryV2Dto? Category { get; set; }
}

public class ProductCategoryV2Dto
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;
}

public class PricingV2Dto
{
    public decimal Value { get; set; }
    public string Currency { get; set; } = ProductV2Defaults.Currency;
}

public class AvailabilityV2Dto
{
    public bool InStock { get; set; }
    public int Quantity { get; set; }
}


public class ProductsPageV2Dto
{
    public List<ProductV2Dto> Items { get; set; } = new();
    public PaginationV2Dto Pagination { get; set; } = null!;
}

public class PaginationV2Dto
{
    public int Page { get; set; }
    public int PageSize { get; set; }
    public int TotalCount { get; set; }
    public int TotalPages { get; set; }
    public bool HasNext { get; set; }
}

public static class ProductV2Defaults
{

    public const string Currency = "RUB";
}

using OnlineStoreApi.Dtos;

namespace OnlineStoreApi.Mapping;


public static class ProductV2Mapper
{
    public static ProductV2Dto ToV2(this ProductDto source) => new()
    {
        Product = new ProductInfoV2Dto
        {
            Id = source.Id,
            Name = source.Name,
            Description = source.Description,
            CreatedAt = source.CreatedAt,
            Category = source.Category == null
                ? null
                : new ProductCategoryV2Dto { Id = source.Category.Id, Name = source.Category.Name }
        },
        Pricing = new PricingV2Dto
        {
            Value = source.Price,
            Currency = ProductV2Defaults.Currency
        },
        Availability = new AvailabilityV2Dto
        {
            InStock = source.Stock > 0,
            Quantity = source.Stock
        }
    };

    public static ProductsPageV2Dto ToV2Page(IEnumerable<ProductDto> items, int page, int pageSize, int totalCount)
    {
        var size = Math.Max(1, pageSize);
        var totalPages = (int)Math.Ceiling(totalCount / (double)size);

        return new ProductsPageV2Dto
        {
            Items = items.Select(ToV2).ToList(),
            Pagination = new PaginationV2Dto
            {
                Page = page,
                PageSize = pageSize,
                TotalCount = totalCount,
                TotalPages = totalPages,
                HasNext = page < totalPages
            }
        };
    }
}

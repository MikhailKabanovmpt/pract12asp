using OnlineStoreApi.Dtos;

namespace OnlineStoreApi.Services;

public interface IProductService : ICrudService<ProductDto, CreateProductDto, UpdateProductDto, PatchProductDto>
{
}

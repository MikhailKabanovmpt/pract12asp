using AutoMapper;
using OnlineStoreApi.Common;
using OnlineStoreApi.Dtos;
using OnlineStoreApi.Models;
using OnlineStoreApi.Repositories;

namespace OnlineStoreApi.Services;

public class ProductService : CrudService<Product, ProductDto, CreateProductDto, UpdateProductDto, PatchProductDto>, IProductService
{
    private readonly ICategoryRepository _categories;

    public ProductService(IProductRepository products, ICategoryRepository categories, IMapper mapper)
        : base(products, mapper)
    {
        _categories = categories;
    }

    protected override string DeleteConflictMessage =>
        "Товар нельзя удалить: он используется в корзинах, заказах или резервах.";

    protected override async Task<ServiceResult?> ValidateCreateAsync(CreateProductDto dto)
    {
        if (!await _categories.ExistsAsync(dto.CategoryId))
            return ServiceResult.Invalid($"Категория с Id = {dto.CategoryId} не существует.");
        return null;
    }

    protected override async Task<ServiceResult?> ValidateUpdateAsync(int id, UpdateProductDto dto)
    {
        if (!await _categories.ExistsAsync(dto.CategoryId!.Value))
            return ServiceResult.Invalid($"Категория с Id = {dto.CategoryId} не существует.");
        return null;
    }

    protected override async Task<ServiceResult?> ValidatePatchAsync(int id, Product entity, PatchProductDto dto)
    {
        if (dto.CategoryId != null && !await _categories.ExistsAsync(dto.CategoryId.Value))
            return ServiceResult.Invalid($"Категория с Id = {dto.CategoryId} не существует.");
        return null;
    }

    protected override void PrepareNew(Product entity, CreateProductDto dto)
    {
        entity.CreatedAt = DateTime.UtcNow;
    }
}

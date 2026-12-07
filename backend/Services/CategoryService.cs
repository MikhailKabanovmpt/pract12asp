using AutoMapper;
using OnlineStoreApi.Common;
using OnlineStoreApi.Dtos;
using OnlineStoreApi.Models;
using OnlineStoreApi.Repositories;

namespace OnlineStoreApi.Services;

public class CategoryService : CrudService<Category, CategoryDto, CreateCategoryDto, UpdateCategoryDto, PatchCategoryDto>, ICategoryService
{
    private const string DuplicateMessage = "Категория с таким названием уже существует.";
    private readonly ICategoryRepository _categories;

    public CategoryService(ICategoryRepository categories, IMapper mapper) : base(categories, mapper)
    {
        _categories = categories;
    }

    protected override string DeleteConflictMessage => "Категорию нельзя удалить: её товары используются в корзинах, заказах или резервах.";

    protected override async Task<ServiceResult?> ValidateCreateAsync(CreateCategoryDto dto)
    {
        if (await _categories.NameExistsAsync(dto.Name))
            return ServiceResult.Conflict(DuplicateMessage);
        return null;
    }

    protected override async Task<ServiceResult?> ValidateUpdateAsync(int id, UpdateCategoryDto dto)
    {
        if (await _categories.NameExistsAsync(dto.Name, id))
            return ServiceResult.Conflict(DuplicateMessage);
        return null;
    }

    protected override async Task<ServiceResult?> ValidatePatchAsync(int id, Category entity, PatchCategoryDto dto)
    {
        if (dto.Name != null && await _categories.NameExistsAsync(dto.Name, id))
            return ServiceResult.Conflict(DuplicateMessage);
        return null;
    }
}

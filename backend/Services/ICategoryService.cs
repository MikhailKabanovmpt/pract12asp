using OnlineStoreApi.Dtos;

namespace OnlineStoreApi.Services;

public interface ICategoryService : ICrudService<CategoryDto, CreateCategoryDto, UpdateCategoryDto, PatchCategoryDto>
{
}

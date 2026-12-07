using OnlineStoreApi.Common;

namespace OnlineStoreApi.Services;


public interface ICrudService<TDto, TCreate, TUpdate, TPatch>
{
    Task<PagedResult<TDto>> GetPageAsync(int page, int pageSize);
    Task<ServiceResult<TDto>> GetByIdAsync(int id);
    Task<ServiceResult<TDto>> CreateAsync(TCreate dto);
    Task<ServiceResult> UpdateAsync(int id, TUpdate dto);
    Task<ServiceResult> PatchAsync(int id, TPatch dto);
    Task<ServiceResult> DeleteAsync(int id);
}

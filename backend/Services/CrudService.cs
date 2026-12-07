using AutoMapper;
using OnlineStoreApi.Common;
using OnlineStoreApi.Repositories;

namespace OnlineStoreApi.Services;


public abstract class CrudService<TEntity, TDto, TCreate, TUpdate, TPatch>
    : ICrudService<TDto, TCreate, TUpdate, TPatch>
    where TEntity : class, IEntity
    where TDto : IHasId
{
    protected readonly IRepository<TEntity> Repository;
    protected readonly IMapper Mapper;

    protected CrudService(IRepository<TEntity> repository, IMapper mapper)
    {
        Repository = repository;
        Mapper = mapper;
    }

    
    protected virtual Task<ServiceResult?> ValidateCreateAsync(TCreate dto) => NoError;
    protected virtual Task<ServiceResult?> ValidateUpdateAsync(int id, TUpdate dto) => NoError;
    protected virtual Task<ServiceResult?> ValidatePatchAsync(int id, TEntity entity, TPatch dto) => NoError;
    protected virtual void PrepareNew(TEntity entity, TCreate dto) { }
    protected virtual void PrepareUpdate(TEntity entity, TUpdate dto) { }
    protected virtual void PreparePatch(TEntity entity, TPatch dto) { }
    protected virtual string DeleteConflictMessage => "Запись нельзя удалить: на неё есть ссылки из других данных.";

    protected static Task<ServiceResult?> NoError => Task.FromResult<ServiceResult?>(null);

    
    public async Task<PagedResult<TDto>> GetPageAsync(int page, int pageSize)
    {
        if (page < 1) page = 1;
        if (pageSize < 1) pageSize = 10;
        if (pageSize > 100) pageSize = 100;

        var items = await Repository.GetPageAsync(page, pageSize);
        var total = await Repository.CountAsync();

        return new PagedResult<TDto>(Mapper.Map<List<TDto>>(items), total);
    }

    public async Task<ServiceResult<TDto>> GetByIdAsync(int id)
    {
        var entity = await Repository.GetByIdAsync(id);
        if (entity == null)
        {
            return ServiceResult<TDto>.Fail(ServiceResult.NotFound());
        }

        return ServiceResult<TDto>.Success(Mapper.Map<TDto>(entity));
    }

    public async Task<ServiceResult<TDto>> CreateAsync(TCreate dto)
    {
        var error = await ValidateCreateAsync(dto);
        if (error != null)
        {
            return ServiceResult<TDto>.Fail(error);
        }

        var entity = Mapper.Map<TEntity>(dto);
        PrepareNew(entity, dto);
        Repository.Add(entity);

        var saved = await SaveAsync("Не удалось создать запись: конфликт данных.");
        if (!saved.IsSuccess)
        {
            return ServiceResult<TDto>.Fail(saved);
        }

        
        var created = await Repository.GetByIdAsync(entity.Id);
        return ServiceResult<TDto>.Success(Mapper.Map<TDto>(created!));
    }

    public async Task<ServiceResult> UpdateAsync(int id, TUpdate dto)
    {
        var entity = await Repository.GetByIdAsync(id);
        if (entity == null)
        {
            return ServiceResult.NotFound();
        }

        var error = await ValidateUpdateAsync(id, dto);
        if (error != null)
        {
            return error;
        }

        Mapper.Map(dto, entity);
        PrepareUpdate(entity, dto);

        return await SaveAsync("Не удалось обновить запись: конфликт данных.");
    }

    public async Task<ServiceResult> PatchAsync(int id, TPatch dto)
    {
        var entity = await Repository.GetByIdAsync(id);
        if (entity == null)
        {
            return ServiceResult.NotFound();
        }

        var error = await ValidatePatchAsync(id, entity, dto);
        if (error != null)
        {
            return error;
        }

        Mapper.Map(dto, entity);  
        PreparePatch(entity, dto);

        return await SaveAsync("Не удалось обновить запись: конфликт данных.");
    }

    public async Task<ServiceResult> DeleteAsync(int id)
    {
        var entity = await Repository.GetByIdAsync(id);
        if (entity == null)
        {
            return ServiceResult.NotFound();
        }

        Repository.Remove(entity);
        return await SaveAsync(DeleteConflictMessage);
    }

    private async Task<ServiceResult> SaveAsync(string conflictMessage)
    {
        try
        {
            await Repository.SaveChangesAsync();
            return ServiceResult.Success();
        }
        catch (DataConflictException)
        {
            return ServiceResult.Conflict(conflictMessage);
        }
    }
}

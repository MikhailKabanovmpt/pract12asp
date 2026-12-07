using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OnlineStoreApi.Auth;
using OnlineStoreApi.Common;
using OnlineStoreApi.Services;

namespace OnlineStoreApi.Controllers;


[ApiController]
public abstract class CrudController<TDto, TCreate, TUpdate, TPatch> : ApiControllerBase
    where TDto : IHasId
{
    private static readonly Task<int?> NoOwner = Task.FromResult<int?>(null);

    private readonly ICrudService<TDto, TCreate, TUpdate, TPatch> _service;

    protected CrudController(ICrudService<TDto, TCreate, TUpdate, TPatch> service)
    {
        _service = service;
    }

  
    protected virtual Task<int?> OwnerOfAsync(TDto dto) => NoOwner;
    protected virtual Task<int?> OwnerOfCreateAsync(TCreate dto) => NoOwner;
    protected virtual Task<int?> OwnerOfUpdateAsync(TUpdate dto) => NoOwner;
    protected virtual Task<int?> OwnerOfPatchAsync(TPatch dto) => NoOwner;

    
    private async Task<bool> CanAccessAsync(int? ownerId)
    {
        if (ownerId == null)
        {
            return true;
        }

        var authorization = HttpContext.RequestServices.GetRequiredService<IAuthorizationService>();
        var result = await authorization.AuthorizeAsync(User, new ResourceOwner(ownerId.Value), AuthPolicies.OwnerOrAdmin);
        return result.Succeeded;
    }

    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public virtual async Task<ActionResult<List<TDto>>> GetAll([FromQuery] int page = 1, [FromQuery] int pageSize = 10)
    {
        var result = await _service.GetPageAsync(page, pageSize);
        Response.Headers["X-Total-Count"] = result.TotalCount.ToString();
        return Ok(result.Items);
    }

    [HttpGet("{id:int}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public virtual async Task<ActionResult<TDto>> GetById(int id)
    {
        var result = await _service.GetByIdAsync(id);
        if (!result.IsSuccess)
        {
            return Failure(result);
        }

        if (!await CanAccessAsync(await OwnerOfAsync(result.Value!)))
        {
            return Forbid();
        }

        return Ok(result.Value);
    }

    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public virtual async Task<ActionResult<TDto>> Create(TCreate dto)
    {
        if (!await CanAccessAsync(await OwnerOfCreateAsync(dto)))
        {
            return Forbid();
        }

        var result = await _service.CreateAsync(dto);
        if (!result.IsSuccess)
        {
            return Failure(result);
        }

        return CreatedAtAction(nameof(GetById), new { id = result.Value!.Id }, result.Value);
    }

    [HttpPut("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public virtual async Task<IActionResult> Update(int id, TUpdate dto)
    {
        var existing = await _service.GetByIdAsync(id);
        if (!existing.IsSuccess)
        {
            return Failure(existing);
        }

      
        if (!await CanAccessAsync(await OwnerOfAsync(existing.Value!)) ||
            !await CanAccessAsync(await OwnerOfUpdateAsync(dto)))
        {
            return Forbid();
        }

        var result = await _service.UpdateAsync(id, dto);
        return result.IsSuccess ? NoContent() : Failure(result);
    }

    [HttpPatch("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public virtual async Task<IActionResult> Patch(int id, TPatch dto)
    {
        var existing = await _service.GetByIdAsync(id);
        if (!existing.IsSuccess)
        {
            return Failure(existing);
        }

        if (!await CanAccessAsync(await OwnerOfAsync(existing.Value!)) ||
            !await CanAccessAsync(await OwnerOfPatchAsync(dto)))
        {
            return Forbid();
        }

        var result = await _service.PatchAsync(id, dto);
        return result.IsSuccess ? NoContent() : Failure(result);
    }

    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public virtual async Task<IActionResult> Delete(int id)
    {
        var existing = await _service.GetByIdAsync(id);
        if (!existing.IsSuccess)
        {
            return Failure(existing);
        }

        if (!await CanAccessAsync(await OwnerOfAsync(existing.Value!)))
        {
            return Forbid();
        }

        var result = await _service.DeleteAsync(id);
        return result.IsSuccess ? NoContent() : Failure(result);
    }
}

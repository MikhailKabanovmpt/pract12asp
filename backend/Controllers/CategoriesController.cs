using Asp.Versioning;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OnlineStoreApi.Auth;
using OnlineStoreApi.Dtos;
using OnlineStoreApi.Services;

namespace OnlineStoreApi.Controllers;


[ApiController]
[ApiVersionNeutral]
[Route("api/categories")]
[Authorize(Policy = AuthPolicies.AdminOnly)]
public class CategoriesController : CrudController<CategoryDto, CreateCategoryDto, UpdateCategoryDto, PatchCategoryDto>
{
    public CategoriesController(ICategoryService service) : base(service)
    {
    }

    [AllowAnonymous]
    public override Task<ActionResult<List<CategoryDto>>> GetAll([FromQuery] int page = 1, [FromQuery] int pageSize = 10)
        => base.GetAll(page, pageSize);

    [AllowAnonymous]
    public override Task<ActionResult<CategoryDto>> GetById(int id)
        => base.GetById(id);
}

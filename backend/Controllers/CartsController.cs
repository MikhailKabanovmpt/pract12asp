using Asp.Versioning;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OnlineStoreApi.Auth;
using OnlineStoreApi.Dtos;
using OnlineStoreApi.Services;

namespace OnlineStoreApi.Controllers;


[ApiController]
[ApiVersionNeutral]
[Route("api/carts")]
[Authorize]
public class CartsController : CrudController<CartDto, CreateCartDto, UpdateCartDto, PatchCartDto>
{
    public CartsController(ICartService service) : base(service)
    {
    }

    protected override Task<int?> OwnerOfAsync(CartDto dto) => Task.FromResult<int?>(dto.UserId);
    protected override Task<int?> OwnerOfCreateAsync(CreateCartDto dto) => Task.FromResult<int?>(dto.UserId);
    protected override Task<int?> OwnerOfUpdateAsync(UpdateCartDto dto) => Task.FromResult<int?>(dto.UserId);
    protected override Task<int?> OwnerOfPatchAsync(PatchCartDto dto) => Task.FromResult<int?>(dto.UserId);

    [Authorize(Policy = AuthPolicies.AdminOnly)]
    public override Task<ActionResult<List<CartDto>>> GetAll([FromQuery] int page = 1, [FromQuery] int pageSize = 10)
        => base.GetAll(page, pageSize);
}

using Asp.Versioning;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OnlineStoreApi.Auth;
using OnlineStoreApi.Dtos;
using OnlineStoreApi.Services;

namespace OnlineStoreApi.Controllers;


[ApiController]
[ApiVersionNeutral]
[Route("api/cart-items")]
[Authorize]
public class CartItemsController : CrudController<CartItemDto, CreateCartItemDto, UpdateCartItemDto, PatchCartItemDto>
{
    private readonly ICartService _carts;

    public CartItemsController(ICartItemService service, ICartService carts) : base(service)
    {
        _carts = carts;
    }

    protected override Task<int?> OwnerOfAsync(CartItemDto dto) => OwnerOfCartAsync(dto.CartId);
    protected override Task<int?> OwnerOfCreateAsync(CreateCartItemDto dto) => OwnerOfCartAsync(dto.CartId);
    protected override Task<int?> OwnerOfUpdateAsync(UpdateCartItemDto dto) => OwnerOfCartAsync(dto.CartId);
    protected override Task<int?> OwnerOfPatchAsync(PatchCartItemDto dto) => OwnerOfCartAsync(dto.CartId);

    [Authorize(Policy = AuthPolicies.AdminOnly)]
    public override Task<ActionResult<List<CartItemDto>>> GetAll([FromQuery] int page = 1, [FromQuery] int pageSize = 10)
        => base.GetAll(page, pageSize);

    private async Task<int?> OwnerOfCartAsync(int? cartId)
    {
        if (cartId == null)
        {
            return null;
        }

        var cart = await _carts.GetByIdAsync(cartId.Value);
        return cart.IsSuccess ? cart.Value!.UserId : null;
    }
}

using Asp.Versioning;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OnlineStoreApi.Auth;
using OnlineStoreApi.Dtos;
using OnlineStoreApi.Services;

namespace OnlineStoreApi.Controllers;


[ApiController]
[ApiVersionNeutral]
[Route("api/orders")]
[Authorize]
public class OrdersController : CrudController<OrderDto, CreateOrderDto, UpdateOrderDto, PatchOrderDto>
{
    public OrdersController(IOrderService service) : base(service)
    {
    }

    protected override Task<int?> OwnerOfAsync(OrderDto dto) => Task.FromResult<int?>(dto.UserId);
    protected override Task<int?> OwnerOfCreateAsync(CreateOrderDto dto) => Task.FromResult<int?>(dto.UserId);

    [Authorize(Policy = AuthPolicies.AdminOnly)]
    public override Task<ActionResult<List<OrderDto>>> GetAll([FromQuery] int page = 1, [FromQuery] int pageSize = 10)
        => base.GetAll(page, pageSize);

    [Authorize(Policy = AuthPolicies.AdminOnly)]
    public override Task<IActionResult> Update(int id, UpdateOrderDto dto)
        => base.Update(id, dto);

    [Authorize(Policy = AuthPolicies.AdminOnly)]
    public override Task<IActionResult> Patch(int id, PatchOrderDto dto)
        => base.Patch(id, dto);

    [Authorize(Policy = AuthPolicies.AdminOnly)]
    public override Task<IActionResult> Delete(int id)
        => base.Delete(id);
}

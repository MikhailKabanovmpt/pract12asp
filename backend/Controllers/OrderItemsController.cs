using Asp.Versioning;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OnlineStoreApi.Auth;
using OnlineStoreApi.Dtos;
using OnlineStoreApi.Services;

namespace OnlineStoreApi.Controllers;


[ApiController]
[ApiVersionNeutral]
[Route("api/order-items")]
[Authorize(Policy = AuthPolicies.AdminOnly)]
public class OrderItemsController : CrudController<OrderItemDto, CreateOrderItemDto, UpdateOrderItemDto, PatchOrderItemDto>
{
    public OrderItemsController(IOrderItemService service) : base(service)
    {
    }
}

using AutoMapper;
using OnlineStoreApi.Common;
using OnlineStoreApi.Dtos;
using OnlineStoreApi.Models;
using OnlineStoreApi.Repositories;

namespace OnlineStoreApi.Services;

public class OrderService : CrudService<Order, OrderDto, CreateOrderDto, UpdateOrderDto, PatchOrderDto>, IOrderService
{
    private readonly IUserRepository _users;

    public OrderService(IOrderRepository orders, IUserRepository users, IMapper mapper) : base(orders, mapper)
    {
        _users = users;
    }

    protected override async Task<ServiceResult?> ValidateCreateAsync(CreateOrderDto dto)
    {
        if (!await _users.ExistsAsync(dto.UserId))
            return ServiceResult.Invalid($"Пользователь с Id = {dto.UserId} не существует.");
        return null;
    }

    protected override async Task<ServiceResult?> ValidateUpdateAsync(int id, UpdateOrderDto dto)
    {
        if (!await _users.ExistsAsync(dto.UserId!.Value))
            return ServiceResult.Invalid($"Пользователь с Id = {dto.UserId} не существует.");
        return null;
    }

    protected override async Task<ServiceResult?> ValidatePatchAsync(int id, Order entity, PatchOrderDto dto)
    {
        if (dto.UserId != null && !await _users.ExistsAsync(dto.UserId.Value))
            return ServiceResult.Invalid($"Пользователь с Id = {dto.UserId} не существует.");
        return null;
    }

    protected override void PrepareNew(Order entity, CreateOrderDto dto)
    {
        entity.OrderDate = DateTime.UtcNow;
    }
}

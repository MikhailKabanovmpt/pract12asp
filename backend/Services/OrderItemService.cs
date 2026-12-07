using AutoMapper;
using OnlineStoreApi.Common;
using OnlineStoreApi.Dtos;
using OnlineStoreApi.Models;
using OnlineStoreApi.Repositories;

namespace OnlineStoreApi.Services;

public class OrderItemService : CrudService<OrderItem, OrderItemDto, CreateOrderItemDto, UpdateOrderItemDto, PatchOrderItemDto>, IOrderItemService
{
    private readonly IOrderRepository _orders;
    private readonly IProductRepository _products;

    public OrderItemService(IOrderItemRepository items, IOrderRepository orders, IProductRepository products, IMapper mapper)
        : base(items, mapper)
    {
        _orders = orders;
        _products = products;
    }

    protected override async Task<ServiceResult?> ValidateCreateAsync(CreateOrderItemDto dto)
    {
        if (!await _orders.ExistsAsync(dto.OrderId))
            return ServiceResult.Invalid($"Заказ с Id = {dto.OrderId} не существует.");
        if (!await _products.ExistsAsync(dto.ProductId))
            return ServiceResult.Invalid($"Товар с Id = {dto.ProductId} не существует.");
        return null;
    }

    protected override async Task<ServiceResult?> ValidateUpdateAsync(int id, UpdateOrderItemDto dto)
    {
        if (!await _orders.ExistsAsync(dto.OrderId!.Value))
            return ServiceResult.Invalid($"Заказ с Id = {dto.OrderId} не существует.");
        if (!await _products.ExistsAsync(dto.ProductId!.Value))
            return ServiceResult.Invalid($"Товар с Id = {dto.ProductId} не существует.");
        return null;
    }

    protected override async Task<ServiceResult?> ValidatePatchAsync(int id, OrderItem entity, PatchOrderItemDto dto)
    {
        if (dto.OrderId != null && !await _orders.ExistsAsync(dto.OrderId.Value))
            return ServiceResult.Invalid($"Заказ с Id = {dto.OrderId} не существует.");
        if (dto.ProductId != null && !await _products.ExistsAsync(dto.ProductId.Value))
            return ServiceResult.Invalid($"Товар с Id = {dto.ProductId} не существует.");
        return null;
    }
}

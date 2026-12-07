using AutoMapper;
using OnlineStoreApi.Common;
using OnlineStoreApi.Dtos;
using OnlineStoreApi.Models;
using OnlineStoreApi.Repositories;

namespace OnlineStoreApi.Services;

public class CartItemService : CrudService<CartItem, CartItemDto, CreateCartItemDto, UpdateCartItemDto, PatchCartItemDto>, ICartItemService
{
    private const string DuplicateMessage = "Этот товар уже есть в корзине.";
    private readonly ICartItemRepository _items;
    private readonly ICartRepository _carts;
    private readonly IProductRepository _products;

    public CartItemService(ICartItemRepository items, ICartRepository carts, IProductRepository products, IMapper mapper)
        : base(items, mapper)
    {
        _items = items;
        _carts = carts;
        _products = products;
    }

    protected override async Task<ServiceResult?> ValidateCreateAsync(CreateCartItemDto dto)
    {
        if (!await _carts.ExistsAsync(dto.CartId))
            return ServiceResult.Invalid($"Корзина с Id = {dto.CartId} не существует.");
        if (!await _products.ExistsAsync(dto.ProductId))
            return ServiceResult.Invalid($"Товар с Id = {dto.ProductId} не существует.");
        if (await _items.IsDuplicateAsync(dto.CartId, dto.ProductId))
            return ServiceResult.Conflict(DuplicateMessage);
        return null;
    }

    protected override async Task<ServiceResult?> ValidateUpdateAsync(int id, UpdateCartItemDto dto)
    {
        if (!await _carts.ExistsAsync(dto.CartId!.Value))
            return ServiceResult.Invalid($"Корзина с Id = {dto.CartId} не существует.");
        if (!await _products.ExistsAsync(dto.ProductId!.Value))
            return ServiceResult.Invalid($"Товар с Id = {dto.ProductId} не существует.");
        if (await _items.IsDuplicateAsync(dto.CartId.Value, dto.ProductId.Value, id))
            return ServiceResult.Conflict(DuplicateMessage);
        return null;
    }

    protected override async Task<ServiceResult?> ValidatePatchAsync(int id, CartItem entity, PatchCartItemDto dto)
    {
        if (dto.CartId != null && !await _carts.ExistsAsync(dto.CartId.Value))
            return ServiceResult.Invalid($"Корзина с Id = {dto.CartId} не существует.");
        if (dto.ProductId != null && !await _products.ExistsAsync(dto.ProductId.Value))
            return ServiceResult.Invalid($"Товар с Id = {dto.ProductId} не существует.");
        if ((dto.CartId != null || dto.ProductId != null)
            && await _items.IsDuplicateAsync(dto.CartId ?? entity.CartId, dto.ProductId ?? entity.ProductId, id))
            return ServiceResult.Conflict(DuplicateMessage);
        return null;
    }
}

using AutoMapper;
using OnlineStoreApi.Common;
using OnlineStoreApi.Dtos;
using OnlineStoreApi.Models;
using OnlineStoreApi.Repositories;

namespace OnlineStoreApi.Services;

public class CartService : CrudService<Cart, CartDto, CreateCartDto, UpdateCartDto, PatchCartDto>, ICartService
{
    private const string DuplicateMessage = "У этого пользователя уже есть корзина.";
    private readonly ICartRepository _carts;
    private readonly IUserRepository _users;

    public CartService(ICartRepository carts, IUserRepository users, IMapper mapper) : base(carts, mapper)
    {
        _carts = carts;
        _users = users;
    }

    protected override async Task<ServiceResult?> ValidateCreateAsync(CreateCartDto dto)
    {
        if (!await _users.ExistsAsync(dto.UserId))
            return ServiceResult.Invalid($"Пользователь с Id = {dto.UserId} не существует.");
        if (await _carts.UserHasCartAsync(dto.UserId))
            return ServiceResult.Conflict(DuplicateMessage);
        return null;
    }

    protected override async Task<ServiceResult?> ValidateUpdateAsync(int id, UpdateCartDto dto)
    {
        if (!await _users.ExistsAsync(dto.UserId!.Value))
            return ServiceResult.Invalid($"Пользователь с Id = {dto.UserId} не существует.");
        if (await _carts.UserHasCartAsync(dto.UserId.Value, id))
            return ServiceResult.Conflict(DuplicateMessage);
        return null;
    }

    protected override async Task<ServiceResult?> ValidatePatchAsync(int id, Cart entity, PatchCartDto dto)
    {
        if (dto.UserId != null)
        {
            if (!await _users.ExistsAsync(dto.UserId.Value))
                return ServiceResult.Invalid($"Пользователь с Id = {dto.UserId} не существует.");
            if (await _carts.UserHasCartAsync(dto.UserId.Value, id))
                return ServiceResult.Conflict(DuplicateMessage);
        }
        return null;
    }

    protected override void PrepareNew(Cart entity, CreateCartDto dto)
    {
        entity.CreatedAt = DateTime.UtcNow;
    }
}

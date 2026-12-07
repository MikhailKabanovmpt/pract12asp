using AutoMapper;
using Microsoft.AspNetCore.Identity;
using OnlineStoreApi.Common;
using OnlineStoreApi.Dtos;
using OnlineStoreApi.Models;
using OnlineStoreApi.Repositories;

namespace OnlineStoreApi.Services;

public class UserService : CrudService<User, UserDto, CreateUserDto, UpdateUserDto, PatchUserDto>, IUserService
{
    private const string DuplicateMessage = "Пользователь с таким логином уже существует.";
    private readonly IUserRepository _users;
    private readonly IRoleRepository _roles;
    private readonly IPasswordHasher<User> _hasher;

    public UserService(IUserRepository users, IRoleRepository roles, IPasswordHasher<User> hasher, IMapper mapper)
        : base(users, mapper)
    {
        _users = users;
        _roles = roles;
        _hasher = hasher;
    }

    protected override string DeleteConflictMessage => "Пользователя нельзя удалить: у него есть заказы или резервы.";

    protected override async Task<ServiceResult?> ValidateCreateAsync(CreateUserDto dto)
    {
        if (!await _roles.ExistsAsync(dto.RoleId))
            return ServiceResult.Invalid($"Роль с Id = {dto.RoleId} не существует.");
        if (await _users.LoginExistsAsync(dto.Login))
            return ServiceResult.Conflict(DuplicateMessage);
        return null;
    }

    protected override async Task<ServiceResult?> ValidateUpdateAsync(int id, UpdateUserDto dto)
    {
        if (!await _roles.ExistsAsync(dto.RoleId!.Value))
            return ServiceResult.Invalid($"Роль с Id = {dto.RoleId} не существует.");
        if (await _users.LoginExistsAsync(dto.Login, id))
            return ServiceResult.Conflict(DuplicateMessage);
        return null;
    }

    protected override async Task<ServiceResult?> ValidatePatchAsync(int id, User entity, PatchUserDto dto)
    {
        if (dto.RoleId != null && !await _roles.ExistsAsync(dto.RoleId.Value))
            return ServiceResult.Invalid($"Роль с Id = {dto.RoleId} не существует.");
        if (dto.Login != null && await _users.LoginExistsAsync(dto.Login, id))
            return ServiceResult.Conflict(DuplicateMessage);
        return null;
    }

    protected override void PrepareNew(User entity, CreateUserDto dto)
    {
        entity.PasswordHash = _hasher.HashPassword(entity, dto.Password);
        entity.CreatedAt = DateTime.UtcNow;
        entity.IsActive = true;
    }

    protected override void PrepareUpdate(User entity, UpdateUserDto dto)
    {
        entity.PasswordHash = _hasher.HashPassword(entity, dto.Password);
    }

    protected override void PreparePatch(User entity, PatchUserDto dto)
    {
        if (dto.Password != null)
            entity.PasswordHash = _hasher.HashPassword(entity, dto.Password);
    }
}

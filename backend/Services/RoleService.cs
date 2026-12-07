using AutoMapper;
using OnlineStoreApi.Common;
using OnlineStoreApi.Dtos;
using OnlineStoreApi.Models;
using OnlineStoreApi.Repositories;

namespace OnlineStoreApi.Services;

public class RoleService : CrudService<Role, RoleDto, CreateRoleDto, UpdateRoleDto, PatchRoleDto>, IRoleService
{
    private const string DuplicateMessage = "Роль с таким названием уже существует.";
    private readonly IRoleRepository _roles;

    public RoleService(IRoleRepository roles, IMapper mapper) : base(roles, mapper)
    {
        _roles = roles;
    }

    protected override string DeleteConflictMessage => "Роль нельзя удалить: она назначена пользователям.";

    protected override async Task<ServiceResult?> ValidateCreateAsync(CreateRoleDto dto)
    {
        if (await _roles.NameExistsAsync(dto.Name))
            return ServiceResult.Conflict(DuplicateMessage);
        return null;
    }

    protected override async Task<ServiceResult?> ValidateUpdateAsync(int id, UpdateRoleDto dto)
    {
        if (await _roles.NameExistsAsync(dto.Name, id))
            return ServiceResult.Conflict(DuplicateMessage);
        return null;
    }

    protected override async Task<ServiceResult?> ValidatePatchAsync(int id, Role entity, PatchRoleDto dto)
    {
        if (dto.Name != null && await _roles.NameExistsAsync(dto.Name, id))
            return ServiceResult.Conflict(DuplicateMessage);
        return null;
    }
}

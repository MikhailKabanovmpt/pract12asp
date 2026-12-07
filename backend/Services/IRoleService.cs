using OnlineStoreApi.Dtos;

namespace OnlineStoreApi.Services;

public interface IRoleService : ICrudService<RoleDto, CreateRoleDto, UpdateRoleDto, PatchRoleDto>
{
}

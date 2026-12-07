using Asp.Versioning;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OnlineStoreApi.Auth;
using OnlineStoreApi.Dtos;
using OnlineStoreApi.Services;

namespace OnlineStoreApi.Controllers;


[ApiController]
[ApiVersionNeutral]
[Route("api/users")]
[Authorize]
public class UsersController : CrudController<UserDto, CreateUserDto, UpdateUserDto, PatchUserDto>
{
    private readonly IUserService _users;

    public UsersController(IUserService service) : base(service)
    {
        _users = service;
    }

   
    protected override Task<int?> OwnerOfAsync(UserDto dto) => Task.FromResult<int?>(dto.Id);

    [Authorize(Policy = AuthPolicies.AdminOnly)]
    public override Task<ActionResult<List<UserDto>>> GetAll([FromQuery] int page = 1, [FromQuery] int pageSize = 10)
        => base.GetAll(page, pageSize);

    [Authorize(Policy = AuthPolicies.AdminOnly)]
    public override Task<ActionResult<UserDto>> Create(CreateUserDto dto)
        => base.Create(dto);

    [Authorize(Policy = AuthPolicies.AdminOnly)]
    public override Task<IActionResult> Delete(int id)
        => base.Delete(id);

    public override async Task<IActionResult> Update(int id, UpdateUserDto dto)
    {
       
        if (await IsPrivilegeChangeByNonAdminAsync(id, dto.RoleId, null))
        {
            return Forbid();
        }

        return await base.Update(id, dto);
    }

    public override async Task<IActionResult> Patch(int id, PatchUserDto dto)
    {
      
        if (await IsPrivilegeChangeByNonAdminAsync(id, dto.RoleId, dto.IsActive))
        {
            return Forbid();
        }

        return await base.Patch(id, dto);
    }

    private async Task<bool> IsPrivilegeChangeByNonAdminAsync(int id, int? newRoleId, bool? newIsActive)
    {
        if (User.IsInRole(AppRoles.Admin))
        {
            return false;
        }

        if (newIsActive != null)
        {
            return true;
        }

        if (newRoleId == null)
        {
            return false;
        }

        var current = await _users.GetByIdAsync(id);
        return current.IsSuccess && current.Value!.RoleId != newRoleId.Value;
    }
}

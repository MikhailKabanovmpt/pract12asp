using Asp.Versioning;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OnlineStoreApi.Auth;
using OnlineStoreApi.Dtos;
using OnlineStoreApi.Services;

namespace OnlineStoreApi.Controllers;

[ApiController]
[ApiVersionNeutral]
[Route("api/roles")]
[Authorize(Policy = AuthPolicies.AdminOnly)]
public class RolesController : CrudController<RoleDto, CreateRoleDto, UpdateRoleDto, PatchRoleDto>
{
    public RolesController(IRoleService service) : base(service)
    {
    }
}

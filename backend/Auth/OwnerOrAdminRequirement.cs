using Microsoft.AspNetCore.Authorization;

namespace OnlineStoreApi.Auth;

public class OwnerOrAdminRequirement : IAuthorizationRequirement
{
}

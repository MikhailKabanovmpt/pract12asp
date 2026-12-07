namespace OnlineStoreApi.Auth;

public static class AppRoles
{
    public const string Admin = "Admin";
    public const string User = "User";
}


public static class AppClaims
{
    public const string UserId = "sub";
    public const string Login = "unique_name";
    public const string Role = "role";
}

public static class AuthPolicies
{
 
    public const string AdminOnly = "AdminOnly";

    public const string OwnerOrAdmin = "OwnerOrAdmin";
}

public static class RateLimitPolicies
{
    public const string Login = "login";
}

public static class CorsPolicies
{
    public const string Frontend = "Frontend";
}

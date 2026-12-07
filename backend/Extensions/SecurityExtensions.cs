using System.Globalization;
using System.Text;
using System.Threading.RateLimiting;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.IdentityModel.Tokens;
using OnlineStoreApi.Auth;
using OnlineStoreApi.Repositories;
using OnlineStoreApi.Settings;

namespace OnlineStoreApi.Extensions;

public static class SecurityExtensions
{
   
    public static IServiceCollection AddJwtAuthentication(this IServiceCollection services, IConfiguration configuration)
    {
        var section = configuration.GetSection(JwtSettings.SectionName);
        var jwt = section.Get<JwtSettings>()
                  ?? throw new InvalidOperationException("В конфигурации нет секции Jwt.");

        if (string.IsNullOrWhiteSpace(jwt.SecretKey) || Encoding.UTF8.GetByteCount(jwt.SecretKey) < 32)
        {
            throw new InvalidOperationException("Jwt:SecretKey должен быть не короче 32 байт.");
        }

        services.Configure<JwtSettings>(section);

        services
            .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer(options =>
            {
                
                options.MapInboundClaims = false;

                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidIssuer = jwt.Issuer,
                    ValidateAudience = true,
                    ValidAudience = jwt.Audience,
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwt.SecretKey)),
                    ValidateLifetime = true,
                    ClockSkew = TimeSpan.Zero,
                    NameClaimType = AppClaims.Login,
                    RoleClaimType = AppClaims.Role
                };

                options.Events = new JwtBearerEvents
                {
                   
                    OnTokenValidated = async context =>
                    {
                        var sub = context.Principal?.FindFirst(AppClaims.UserId)?.Value;
                        var users = context.HttpContext.RequestServices.GetRequiredService<IUserRepository>();

                        if (!int.TryParse(sub, out var userId) || !await users.IsActiveAsync(userId))
                        {
                            context.Fail("Пользователь не найден или отключён.");
                        }
                    }
                };
            });

        return services;
    }

   
    public static IServiceCollection AddAppAuthorization(this IServiceCollection services)
    {
        services.AddSingleton<IAuthorizationHandler, OwnerOrAdminHandler>();

        services.AddAuthorization(options =>
        {
            options.AddPolicy(AuthPolicies.AdminOnly, policy => policy
                .RequireAuthenticatedUser()
                .RequireRole(AppRoles.Admin));

            options.AddPolicy(AuthPolicies.OwnerOrAdmin, policy => policy
                .RequireAuthenticatedUser()
                .AddRequirements(new OwnerOrAdminRequirement()));
        });

        return services;
    }

   
    public static IServiceCollection AddFrontendCors(this IServiceCollection services, IConfiguration configuration)
    {
        var origins = configuration.GetSection("Cors:AllowedOrigins").Get<string[]>() ?? Array.Empty<string>();

        if (origins.Length == 0 || origins.Any(o => o.Trim() == "*"))
        {
            throw new InvalidOperationException(
                "Cors:AllowedOrigins должен содержать конкретные origin-ы фронтенда (например, http://localhost:5173), без '*'.");
        }

        services.AddCors(options =>
        {
            options.AddPolicy(CorsPolicies.Frontend, policy => policy
                .WithOrigins(origins)
                .WithHeaders("Authorization", "Content-Type")
                .WithMethods("GET", "POST", "PUT", "PATCH", "DELETE")
              
                .WithExposedHeaders("X-Total-Count", "Retry-After", "api-supported-versions", "api-deprecated-versions"));
        });

        return services;
    }

    
    public static IServiceCollection AddLoginRateLimiting(this IServiceCollection services, IConfiguration configuration)
    {
        var permitLimit = configuration.GetValue("RateLimiting:Login:PermitLimit", 5);
        var windowSeconds = configuration.GetValue("RateLimiting:Login:WindowSeconds", 60);

        services.AddRateLimiter(options =>
        {
            options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;

            options.AddPolicy(RateLimitPolicies.Login, httpContext =>
                RateLimitPartition.GetFixedWindowLimiter(
                    partitionKey: httpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown",
                    factory: _ => new FixedWindowRateLimiterOptions
                    {
                        PermitLimit = permitLimit,
                        Window = TimeSpan.FromSeconds(windowSeconds),
                        QueueLimit = 0,
                        AutoReplenishment = true
                    }));

            options.OnRejected = async (context, cancellationToken) =>
            {
                var response = context.HttpContext.Response;
                response.StatusCode = StatusCodes.Status429TooManyRequests;

                var retryAfterSeconds = windowSeconds;
                if (context.Lease.TryGetMetadata(MetadataName.RetryAfter, out var retryAfter))
                {
                    retryAfterSeconds = (int)Math.Ceiling(retryAfter.TotalSeconds);
                }

                response.Headers.RetryAfter = retryAfterSeconds.ToString(CultureInfo.InvariantCulture);
                await response.WriteAsJsonAsync(new
                {
                    error = "Слишком много попыток входа. Повторите позже.",
                    retryAfterSeconds
                }, cancellationToken);
            };
        });

        return services;
    }
}

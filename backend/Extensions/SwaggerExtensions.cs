using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.OpenApi.Models;
using OnlineStoreApi.Swagger;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace OnlineStoreApi.Extensions;

public static class SwaggerExtensions
{
    public const string SchemeName = "Bearer";
    public const string DocumentName = "online-store";


    public static IServiceCollection AddSwaggerWithJwt(this IServiceCollection services)
    {
        services.AddSwaggerGen(options =>
        {
            options.SwaggerDoc(DocumentName, new OpenApiInfo
            {
                Title = "Online Store API",
                Version = "1.0 / 2.0",
                Description = "Версия API передаётся параметром ?api-version=1.0 или ?api-version=2.0."
            });

            
            options.DocInclusionPredicate((_, _) => true);

         
            options.ResolveConflictingActions(VersionConflictResolver.Resolve);

            
            options.OperationFilter<ApiVersionDropdownOperationFilter>();

            options.AddSecurityDefinition(SchemeName, new OpenApiSecurityScheme
            {
                Name = "Authorization",
                Type = SecuritySchemeType.Http,
                Scheme = "bearer",
                BearerFormat = "JWT",
                In = ParameterLocation.Header,
                Description = "Вставьте JWT, полученный из POST /api/auth/login (слово Bearer писать не нужно)."
            });

           
            options.OperationFilter<AuthorizeOperationFilter>();
        });

        return services;
    }
}

public class AuthorizeOperationFilter : IOperationFilter
{
    public void Apply(OpenApiOperation operation, OperationFilterContext context)
    {
        var metadata = context.ApiDescription.ActionDescriptor.EndpointMetadata;

        if (metadata.OfType<EnableRateLimitingAttribute>().Any())
        {
            operation.Responses.TryAdd("429", new OpenApiResponse { Description = "Too Many Requests" });
        }

        var allowsAnonymous = metadata.OfType<IAllowAnonymous>().Any();
        var requiresAuthorization = metadata.OfType<IAuthorizeData>().Any();
        if (!requiresAuthorization || allowsAnonymous)
        {
            return;
        }

        operation.Responses.TryAdd("401", new OpenApiResponse { Description = "Unauthorized" });
        operation.Responses.TryAdd("403", new OpenApiResponse { Description = "Forbidden" });

        operation.Security = new List<OpenApiSecurityRequirement>
        {
            new()
            {
                [new OpenApiSecurityScheme
                {
                    Reference = new OpenApiReference
                    {
                        Type = ReferenceType.SecurityScheme,
                        Id = SwaggerExtensions.SchemeName
                    }
                }] = Array.Empty<string>()
            }
        };
    }
}

using Asp.Versioning.ApiExplorer;
using Microsoft.AspNetCore.Mvc.ApiExplorer;
using Microsoft.OpenApi.Any;
using Microsoft.OpenApi.Models;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace OnlineStoreApi.Swagger;


public class ApiVersionDropdownOperationFilter : IOperationFilter
{
    public const string ParameterName = "api-version";

    private readonly IApiVersionDescriptionProvider _versions;
    private readonly IApiDescriptionGroupCollectionProvider _descriptions;

    public ApiVersionDropdownOperationFilter(
        IApiVersionDescriptionProvider versions,
        IApiDescriptionGroupCollectionProvider descriptions)
    {
        _versions = versions;
        _descriptions = descriptions;
    }

    public void Apply(OpenApiOperation operation, OperationFilterContext context)
    {
        var existing = operation.Parameters?
            .FirstOrDefault(p => p.In == ParameterLocation.Query && p.Name == ParameterName);
        if (existing == null)
        {
            return; 
        }

        
        var current = context.ApiDescription;
        var variants = _descriptions.ApiDescriptionGroups.Items
            .SelectMany(g => g.Items)
            .Where(d => string.Equals(d.HttpMethod, current.HttpMethod, StringComparison.OrdinalIgnoreCase)
                        && string.Equals(d.RelativePath, current.RelativePath, StringComparison.OrdinalIgnoreCase))
            .Select(d => new
            {
                Version = _versions.ApiVersionDescriptions
                    .FirstOrDefault(v => v.GroupName == d.GroupName)?.ApiVersion.ToString(),
                ResponseType = d.SupportedResponseTypes
                    .FirstOrDefault(r => r.StatusCode == StatusCodes.Status200OK)?.Type
            })
            .Where(v => v.Version != null)
            .ToList();

        var supported = variants.Select(v => v.Version!).Distinct().OrderBy(v => v, StringComparer.Ordinal).ToList();
        if (supported.Count == 0)
        {
            supported = _versions.ApiVersionDescriptions.Select(v => v.ApiVersion.ToString()).ToList();
        }

        operation.Parameters!.Remove(existing);
        operation.Parameters.Insert(0, new OpenApiParameter
        {
            Name = ParameterName,
            In = ParameterLocation.Query,
            Required = true,
            Description = "Версия API. Выберите из списка (без параметра API вернёт 400).",
            Schema = new OpenApiSchema
            {
                Type = "string",
                Enum = supported.Select(v => (IOpenApiAny)new OpenApiString(v)).ToList(),
                Default = new OpenApiString(supported[0])
            }
        });

        DescribeResponseDifferences(operation, context, variants.Select(v => (v.Version!, v.ResponseType)).ToList());
    }

    private static void DescribeResponseDifferences(
        OpenApiOperation operation,
        OperationFilterContext context,
        List<(string Version, Type? Type)> variants)
    {
        var typed = variants.Where(v => v.Type != null && v.Type != typeof(void)).ToList();
        if (typed.Select(v => v.Type).Distinct().Count() < 2)
        {
            return;
        }

        if (!operation.Responses.TryGetValue("200", out var ok) || ok.Content == null || ok.Content.Count == 0)
        {
            return;
        }

        var schemas = typed
            .GroupBy(v => v.Type!)
            .Select(g => context.SchemaGenerator.GenerateSchema(g.Key, context.SchemaRepository))
            .ToList();

        foreach (var media in ok.Content.Values)
        {
            media.Schema = new OpenApiSchema { OneOf = schemas };
        }

        ok.Description = "OK. " + string.Join("; ", typed
            .OrderBy(v => v.Version, StringComparer.Ordinal)
            .Select(v => $"api-version={v.Version} → {FriendlyName(v.Type!)}"));
    }

    private static string FriendlyName(Type type)
    {
        if (!type.IsGenericType)
        {
            return type.Name;
        }

        var name = type.Name[..type.Name.IndexOf('`')];
        return $"{name}<{string.Join(", ", type.GetGenericArguments().Select(FriendlyName))}>";
    }
}
